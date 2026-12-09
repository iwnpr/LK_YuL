using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Xml.Serialization;


public static class SerializeHelper
{
    public static T Deserialize<T>(string xmlData)
    {
        using (TextReader reader = new StringReader(xmlData))
        {
            var serializer = new XmlSerializer(typeof(T));
            return (T)serializer.Deserialize(reader);
        }
    }

    public static T DeserializeFromStream<T>(Stream stream)
    {
        IFormatter formatter = new BinaryFormatter();
        stream.Seek(0, SeekOrigin.Begin);
        object o = formatter.Deserialize(stream);
        return (T)o;
    }

    public static string Serialize(object xmlObject, Encoding encoding)
    {
        using (var stringwriter = new ExtendedStringWriter(encoding))
        {
            var serializer = new XmlSerializer(xmlObject.GetType());
            serializer.Serialize(stringwriter, xmlObject);
            return stringwriter.ToString();
        }
    }

    public static string SerializeUtf8(object xmlObject) => Serialize(xmlObject, Encoding.UTF8);

    public static string Serialize(object xmlObject)
    {
        using (var stringwriter = new StringWriter())
        {
            var serializer = new XmlSerializer(xmlObject.GetType());
            serializer.Serialize(stringwriter, xmlObject);
            return stringwriter.ToString();
        }
    }

    public class ExtendedStringWriter : StringWriter
    {
        public override Encoding Encoding { get; }

        public ExtendedStringWriter(Encoding encoding)
        {
            Encoding = encoding;
        }
    }
}

