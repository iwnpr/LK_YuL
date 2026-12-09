using System;
using System.IO;
using System.Text;
using System.Web;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;
// =============================================================================
// UploadUtils — чистые утилиты, не привязанные к конкретному endpoint'у.
//   GenerateRandomId — уникальный id пакета (timestamp + random).
//   TransformXml     — XSLT-трансформация с кэшем скомпилированного XSLT
//                      в HttpApplicationState.
// Перенесено из upload.ashx без изменений.
// =============================================================================

public class UploadUtils
{
    /// <summary>
    /// Генерирует уникальный id пакета вида yyyy-MM-dd_HH-mm-ss_RANDOM длиной в 50 символов.
    /// Префикс с датой/временем удобен для сортировки в файловой системе и при выборках из БД.
    /// </summary>
    /// <returns>Сгенерированный id, состоящий из даты и случайных букв/цифр.</returns>
    public static string GenerateRandomId()
    {
        return DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss_") +
               Guid.NewGuid().ToString("N").Substring(0, 30);
    }

    /// <summary>
    /// Применяет XSLT-трансформацию к XML-строке.
    /// Скомпилированный XSLT кэшируется в HttpApplicationState по имени файла,
    /// чтобы не перекомпилировать на каждый запрос (компиляция XSLT — дорогая операция).
    /// При ошибке трансформации в результирующий поток пишется элемент error с сообщением,
    /// исключение наружу не пробрасывается.
    /// </summary>
    /// <param name="application">HttpApplicationState текущего приложения — используется как кэш скомпилированных XSLT.</param>
    /// <param name="xmlToTransform">Входной XML в виде строки.</param>
    /// <param name="xsltFileName">Полный физический путь к файлу .xsl (получается через Server.MapPath). Также используется как ключ кэша.</param>
    /// <param name="encoding">Кодировка выходного потока. Обычно Encoding.UTF8.</param>
    /// <param name="language">Если непустой, проставляется в корневой элемент входного XML как атрибут lang. Если null или пусто — не проставляется.</param>
    /// <returns>MemoryStream с результатом трансформации (позиция = 0, готов к чтению).</returns>
    public static MemoryStream TransformXml(HttpApplicationState application, string xmlToTransform, string xsltFileName, Encoding encoding, string language)
    {
        MemoryStream resultStream = new MemoryStream();
        try
        {
            XmlDocument dataXML = new XmlDocument();
            dataXML.LoadXml(xmlToTransform);
            if (!string.IsNullOrEmpty(language)) dataXML.DocumentElement.SetAttribute("lang", language);

            MemoryStream buff = new MemoryStream();
            dataXML.Save(buff);
            buff.Position = 0;

            XPathDocument xPathDoc = new XPathDocument(buff);

            XslCompiledTransform dataXsl = (XslCompiledTransform)application[xsltFileName];
            if (dataXsl == null)
            {
                dataXsl = new XslCompiledTransform();
                dataXsl.Load(xsltFileName, new XsltSettings(true, true), new XmlUrlResolver());
                application.Add(xsltFileName, dataXsl);
            }

            StreamWriter stream = new StreamWriter(resultStream, encoding);

            dataXsl.Transform(xPathDoc, null, stream);
        }
        catch (Exception ex)
        {
            byte[] buffer = encoding.GetBytes("<error>" + ex.Message + "</error>");
            resultStream.Write(buffer, 0, buffer.Length);
        }

        resultStream.Position = 0;
        return resultStream;
    }
}