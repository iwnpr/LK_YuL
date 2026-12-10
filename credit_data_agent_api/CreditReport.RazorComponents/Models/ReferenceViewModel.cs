using CreditReport.XmlModels.XMLClasses;

namespace CreditReport.RazorComponents.Models;

/// <summary>
/// Модель для отрисовки справки об отсутствии кредитного отчета
/// </summary>
public class ReferenceViewModel
{
    /// <summary>
    /// Данные запроса
    /// </summary>
    public tREQUEST Request { get; set; }
    
    /// <summary>
    /// Создать модель для отрисовки справки
    /// </summary>
    public static ReferenceViewModel Create(
        tREQUEST request)
    {
        return new()
        {
            Request = request
        };
    }
}