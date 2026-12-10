using CreditReport.XmlModels.XMLClasses;
using CreditReport.XmlModels.XMLClasses.CreditReportLast;

namespace CreditReport.RazorComponents.Models;

/// <summary>
/// Модель для отрисовки скоринга
/// </summary>
public class ScoringViewModel
{
    /// <summary>
    /// Границы светофора
    /// </summary>
    public required LightOptions LightOptions { get; set; }
        
    /// <summary>
    /// Уровни кредитоспособности
    /// </summary>
    public required CreditworthinessOptions CreditworthinessOptions { get; set; }
    
    /// <summary>
    /// Скоринг
    /// </summary>
    public ScoringProcessResult? Scoring { get; set; }

    /// <summary>
    /// В кредитном отчете присутствуют договоры
    /// </summary>
    public bool HasContractRecords { get; set; }

    public static ScoringViewModel Create(
        ReportLast? reportLast,
        ScoringProcessResult? scoring,
        LightOptions lightOptions,
        CreditworthinessOptions creditworthinessOptions)
    {
        return new ScoringViewModel
        {
            HasContractRecords = reportLast?.MainPart?.CreditRecord?.Count != 0,
            Scoring = scoring,
            LightOptions = lightOptions,
            CreditworthinessOptions = creditworthinessOptions
        };
    }
}
