using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.IO.Compression;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace CreditReport.XmlModels.Extensions
{
    public static class StaticExtensions
    {
        /// <summary>
        /// Compresses a string and returns a deflate compressed, Base64 encoded string.
        /// </summary>
        /// <param name="uncompressedString">String to compress</param>
        public static string Compress(this string uncompressedString)
        {
            using var uncompressedStream = new MemoryStream(Encoding.UTF8.GetBytes(uncompressedString));
            using var compressedStream = new MemoryStream();
            // setting the leaveOpen parameter to true to ensure that compressedStream will not be closed when compressorStream is disposed
            // this allows compressorStream to close and flush its buffers to compressedStream and guarantees that compressedStream.ToArray() can be called afterward
            // although MSDN documentation states that ToArray() can be called on a closed MemoryStream, I don't want to rely on that very odd behavior should it ever change
            using (var compressorStream = new DeflateStream(compressedStream, CompressionLevel.Fastest, true))
            {
                uncompressedStream.CopyTo(compressorStream);
            }

            // call compressedStream.ToArray() after the enclosing DeflateStream has closed and flushed its buffer to compressedStream
            var compressedBytes = compressedStream.ToArray();

            return Convert.ToBase64String(compressedBytes);
        }

        /// <summary>
        /// Decompresses a deflate compressed, Base64 encoded string and returns an uncompressed string.
        /// </summary>
        /// <param name="compressedString">String to decompress.</param>
        public static string Decompress(this string compressedString)
        {
            byte[] decompressedBytes;

            var compressedStream = new MemoryStream(Convert.FromBase64String(compressedString));

            using (DeflateStream decompressorStream = new(compressedStream, CompressionMode.Decompress))
            {
                using var decompressedStream = new MemoryStream();
                decompressorStream.CopyTo(decompressedStream);

                decompressedBytes = decompressedStream.ToArray();
            }

            return Encoding.UTF8.GetString(decompressedBytes);
        }

        public static IEnumerable<TResult> LeftOuterJoin<TLeft, TRight, TKey, TResult>(
        this IEnumerable<TLeft> leftItems,
        IEnumerable<TRight> rightItems,
        Func<TLeft, TKey> leftKeySelector,
        Func<TRight, TKey> rightKeySelector,
        Func<TLeft, TRight, TResult> resultSelector) =>
            from left in leftItems
            join right in rightItems on leftKeySelector(left) equals rightKeySelector(right) into temp
            from right in temp.DefaultIfEmpty()
            select resultSelector(left, right);

        public static IEnumerable<TResult> RightOuterJoin<TLeft, TRight, TKey, TResult>(
            this IEnumerable<TLeft> leftItems,
            IEnumerable<TRight> rightItems,
            Func<TLeft, TKey> leftKeySelector,
            Func<TRight, TKey> rightKeySelector,
            Func<TLeft, TRight, TResult> resultSelector) => from right in rightItems
                                                            join left in leftItems on rightKeySelector(right) equals leftKeySelector(left) into temp
                                                            from left in temp.DefaultIfEmpty()
                                                            select resultSelector(left, right);

        public static IEnumerable<TResult> FullOuterJoinDistinct<TLeft, TRight, TKey, TResult>(
            this IEnumerable<TLeft> leftItems,
            IEnumerable<TRight> rightItems,
            Func<TLeft, TKey> leftKeySelector,
            Func<TRight, TKey> rightKeySelector,
            Func<TLeft, TRight, TResult> resultSelector) => leftItems.LeftOuterJoin(rightItems, leftKeySelector, rightKeySelector, resultSelector).Union(leftItems.RightOuterJoin(rightItems, leftKeySelector, rightKeySelector, resultSelector));

        public static string? ToDate(this string date) => DateTime.TryParse(date, out DateTime _date) ? _date.ToString("yyyy-MM-dd") : "-";

        public static string? ToRussianDate(this string date) => DateTime.TryParse(date, out DateTime _date) ? _date.ToString("dd.MM.yyyy") : "-";
        
        public static string? ToRussianDateTime(this string date) => DateTime.TryParse(date, out DateTime _date) ? _date.ToString("dd.MM.yyyy hh:mm:ss") : "-";

        public static string TryGetValueOrDefault(this Dictionary<string, string> dictionary, string? key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return "-";
            }

            if (dictionary.TryGetValue(key, out string? value))
            {
                return value;
            }

            return key;
        }

        public static T? Deserialize<T>(this XDocument? xml) where T : class
        {
            if (xml is null)
                return null;

            XmlSerializer? serializer = new(typeof(T));

            using var reader = xml.CreateReader();

            return serializer?.Deserialize(reader) as T;
        }

        /// <summary>
        /// Объединяет path и pathPrefix через splitter (default '/') 
        /// </summary>
        /// <param name="pathPrefix">Префикс пути</param>
        /// <param name="path">Путь</param>
        /// <param name="splitter">Разделитель</param>
        /// <returns>Объединенная строка пути</returns>
        public static string ConcatAddress(string? pathPrefix, string path, string? splitter = "/")
        {
            if (pathPrefix is null)
                return path;

            return $"{pathPrefix}{splitter}{path}";
        }

        public static async Task<XDocument> SerializeAsXDocumentAsync<T>(this T item) where T : class
        {
            XmlSerializer serializer = new XmlSerializer(typeof(T));

            XmlSerializerNamespaces ns = new();
            ns.Add("", "");

            using var ms = new MemoryStream();
            using var tw = XmlWriter.Create(ms, new() { Async = true, Indent = true });
            serializer?.Serialize(tw, item, ns);
            ms.Position = 0;

            return await XDocument.LoadAsync(ms, LoadOptions.None, CancellationToken.None);
        }

        /// <summary>
        /// Все свойства класса являются null
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <returns>true/false</returns>        
        public static bool IsAllPropertiesNull<T>([NotNullWhen(false)] this T obj)
        {
            if (obj is null)
                return true;

            Type? proptype;
            bool isList;

            foreach (var field in typeof(T).GetProperties())
            {
                var fieldValue = field.GetValue(obj);

                if (fieldValue is not null)
                {
                    proptype = field.GetValue(obj)?.GetType();
                    isList = typeof(IEnumerable).IsAssignableFrom(proptype) && proptype != typeof(string);

                    if (proptype is not null && isList)
                    {
                        var listCount = (field.GetValue(obj) as IList)?.Count;

                        if (listCount != 0)
                            return false;
                    }
                    else if (fieldValue is not null && !isList)
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}
