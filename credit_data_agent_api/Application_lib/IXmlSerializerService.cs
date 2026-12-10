using System.Xml;
using System.Xml.Linq;

namespace Application_lib
{
    /// <summary>
    /// Интерфейс для Сериализации/Десериализации xml
    /// </summary>
    public interface IXmlSerializerService
    {
        /// <summary>
        /// Десериализация из xDocument
        /// </summary>
        /// <typeparam name="T">Тип</typeparam>
        /// <param name="stream">Поток</param>
        /// <returns>Десериалиованный объект класса</returns>
        T? Deserialize<T>(XDocument? xml) where T : class;

        /// <summary>
        /// Десериализация из xDocument
        /// </summary>
        /// <typeparam name="T">Тип</typeparam>
        /// <param name="stream">Поток</param>
        /// <returns>Десериалиованный объект класса</returns>
        T? Deserialize<T>(XElement? xml) where T : class;

        /// <summary>
        /// Десериализация из потока
        /// </summary>
        /// <typeparam name="T">Тип</typeparam>
        /// <param name="stream">Поток</param>
        /// <returns>Десериалиованный объект класса</returns>
        T? Deserialize<T>(Stream? stream) where T : class;

        /// <summary>
        /// Десериализация из XmlReader
        /// </summary>
        /// <typeparam name="T">Тип</typeparam>
        /// <param name="reader">Поток</param>
        /// <returns>Десериалиованный объект класса</returns>
        T? Deserialize<T>(XmlReader? reader) where T : class;

        /// <summary>
        /// Сериализация в строку
        /// </summary>
        /// <typeparam name="T">Тип</typeparam>
        /// <param name="item">Обект класса</param>
        /// <returns>Класс в виде xml string</returns>
        Task<string> SerializeAsync<T>(T item) where T : class;

        /// <summary>
        /// Сериализация в строку
        /// </summary>
        /// <typeparam name="T">Тип</typeparam>
        /// <param name="item">Обект класса</param>
        /// <returns>Класс в виде xml string</returns>
        Stream SerializeAsStream<T>(T item) where T : class;

        /// <summary>
        /// Сериализация в строку
        /// </summary>
        /// <typeparam name="T">Тип</typeparam>
        /// <param name="item">Обект класса</param>
        /// <returns>Класс в виде xml string</returns>
        Task<XDocument> SerializeAsXDocumentAsync<T>(T item) where T : class;

        /// <summary>
        /// Сериализация в строку
        /// </summary>
        /// <typeparam name="T">Тип</typeparam>
        /// <param name="item">Обект класса</param>
        /// <returns>Класс в виде xml string</returns>
        Task<XElement> SerializeAsXElementAsync<T>(T item) where T : class;
    }
}
