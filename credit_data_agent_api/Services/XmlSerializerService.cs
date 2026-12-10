using Application_lib;
using Microsoft.Extensions.Caching.Memory;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace Services_lib
{

    /// <summary>
    /// Класс реализующий интерфейс IXmlSerializerService
    /// </summary>
    public class XmlSerializerService(IMemoryCache memoryCache) : IXmlSerializerService
    {
        private readonly IMemoryCache _memoryCache = memoryCache;

        /// <summary>
        /// Десериализация из xDocument
        /// </summary>
        /// <typeparam name="T">Тип</typeparam>
        /// <param name="stream">Поток</param>
        /// <returns>Десериалиованный объект класса</returns>
        public T? Deserialize<T>(XElement? xml) where T : class
        {
            if (xml is null)
                return null;

            if (!_memoryCache.TryGetValue(typeof(T).Name, out XmlSerializer? serializer))
            {
                serializer = new XmlSerializer(typeof(T));
                _memoryCache.Set(typeof(T).Name, serializer, new MemoryCacheEntryOptions() { Priority = CacheItemPriority.NeverRemove });
            }

            using var reader = xml.CreateReader();
            return serializer!.Deserialize(reader) as T;
        }

        /// <summary>
        /// Десериализация из xDocument
        /// </summary>
        /// <typeparam name="T">Тип</typeparam>
        /// <param name="stream">Поток</param>
        /// <returns>Десериалиованный объект класса</returns>
        public T? Deserialize<T>(XDocument? xml) where T : class
        {
            if (xml is null)
                return null;

            if (!_memoryCache.TryGetValue(typeof(T).Name, out XmlSerializer? serializer))
            {
                serializer = new XmlSerializer(typeof(T));
                _memoryCache.Set(typeof(T).Name, serializer, new MemoryCacheEntryOptions() { Priority = CacheItemPriority.NeverRemove });
            }
            using var reader = xml.CreateReader();
            return serializer?.Deserialize(reader) as T;
        }

        /// <summary>
        /// Десериализация из потока
        /// </summary>
        /// <typeparam name="T">Тип</typeparam>
        /// <param name="stream">Поток</param>
        /// <returns>Десериалиованный объект класса</returns>
        public T? Deserialize<T>(Stream? stream) where T : class
        {
            if (stream is null)
                return null;

            if (!_memoryCache.TryGetValue(typeof(T).Name, out XmlSerializer? serializer))
            {
                serializer = new XmlSerializer(typeof(T));
                _memoryCache.Set(typeof(T).Name, serializer, new MemoryCacheEntryOptions() { Priority = CacheItemPriority.NeverRemove });
            }

            using var reader = XmlReader.Create(stream, new() { Async = true });
            return serializer?.Deserialize(reader) as T;
        }

        /// <summary>
        /// Десериализация из XmlReader
        /// </summary>
        /// <typeparam name="T">Тип</typeparam>
        /// <param name="reader">Поток</param>
        /// <returns>Десериалиованный объект класса</returns>
        public T? Deserialize<T>(XmlReader? reader) where T : class
        {
            if (reader is null)
                return null;

            if (!_memoryCache.TryGetValue(typeof(T).Name, out XmlSerializer? serializer))
            {
                serializer = new XmlSerializer(typeof(T));
                _memoryCache.Set(typeof(T).Name, serializer, new MemoryCacheEntryOptions() { Priority = CacheItemPriority.NeverRemove });
            }

            return serializer?.Deserialize(reader) as T;
        }

        /// <summary>
        /// Сериализация в строку
        /// </summary>
        /// <typeparam name="T">Тип</typeparam>
        /// <param name="item">Обект класса</param>
        /// <returns>string</returns>
        public async Task<string> SerializeAsync<T>(T item) where T : class
        {
            if (!_memoryCache.TryGetValue(typeof(T).Name, out XmlSerializer? serializer))
            {
                serializer = new XmlSerializer(typeof(T));
                _memoryCache.Set(typeof(T).Name, serializer, new MemoryCacheEntryOptions() { Priority = CacheItemPriority.NeverRemove });
            }

            XmlSerializerNamespaces ns = new();
            ns.Add("", "");

            using var ms = new MemoryStream();
            using var tw = XmlWriter.Create(ms, new() { Async = true, Indent = true });
            serializer?.Serialize(tw, item, ns);
            ms.Position = 0;
            using var sr = new StreamReader(ms);
            return await sr.ReadToEndAsync();
        }

        /// <summary>
        /// Сериализация в Stream
        /// </summary>
        /// <typeparam name="T">Тип</typeparam>
        /// <param name="item">Обект класса</param>
        /// <returns>Stream</returns>
        public Stream SerializeAsStream<T>(T item) where T : class
        {
            if (!_memoryCache.TryGetValue(typeof(T).Name, out XmlSerializer? serializer))
            {
                serializer = new XmlSerializer(typeof(T));
                _memoryCache.Set(typeof(T).Name, serializer, new MemoryCacheEntryOptions() { Priority = CacheItemPriority.NeverRemove });
            }

            XmlSerializerNamespaces ns = new();
            ns.Add("", "");

            var ms = new MemoryStream();
            using var tw = XmlWriter.Create(ms, new() { Async = true, Indent = true });
            serializer?.Serialize(tw, item, ns);
            ms.Position = 0;
            return ms;
        }

        /// <summary>
        /// Сериализация в XDocument
        /// </summary>
        /// <typeparam name="T">Тип</typeparam>
        /// <param name="item">Обект класса</param>
        /// <returns>XDocument</returns>
        public async Task<XDocument> SerializeAsXDocumentAsync<T>(T item) where T : class
        {
            if (!_memoryCache.TryGetValue(typeof(T).Name, out XmlSerializer? serializer))
            {
                serializer = new XmlSerializer(typeof(T));
                _memoryCache.Set(typeof(T).Name, serializer, new MemoryCacheEntryOptions() { Priority = CacheItemPriority.NeverRemove });
            }

            XmlSerializerNamespaces ns = new();
            ns.Add("", "");

            using var ms = new MemoryStream();
            using var tw = XmlWriter.Create(ms, new() { Async = true, Indent = true });
            serializer?.Serialize(tw, item, ns);
            ms.Position = 0;

            return await XDocument.LoadAsync(ms, LoadOptions.None, CancellationToken.None);
        }


        /// <summary>
        /// Сериализация в XDocument
        /// </summary>
        /// <typeparam name="T">Тип</typeparam>
        /// <param name="item">Обект класса</param>
        /// <returns>XDocument</returns>
        public async Task<XElement> SerializeAsXElementAsync<T>(T item) where T : class
        {
            if (!_memoryCache.TryGetValue(typeof(T).Name, out XmlSerializer? serializer))
            {
                serializer = new XmlSerializer(typeof(T));
                _memoryCache.Set(typeof(T).Name, serializer, new MemoryCacheEntryOptions() { Priority = CacheItemPriority.NeverRemove });
            }

            XmlSerializerNamespaces ns = new();
            ns.Add("", "");

            using var ms = new MemoryStream();
            using var tw = XmlWriter.Create(ms, new() { Async = true, Indent = true });
            serializer?.Serialize(tw, item, ns);
            ms.Position = 0;

            return await XElement.LoadAsync(ms, LoadOptions.None, CancellationToken.None);
        }

    }
}
