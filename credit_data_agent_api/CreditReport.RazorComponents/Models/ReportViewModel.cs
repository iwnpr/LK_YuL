using CreditReport.XmlModels.XMLClasses.CreditReportLast;
using System.Collections;
using System.Reflection;

namespace CreditReport.RazorComponents.Models
{
    /// <summary>
    /// Модель для отрисовки страниц на вьюхах
    /// </summary>
    public class ReportViewModel
    {
        private MainPartType? _mainPart;

        /// <summary>
        /// Границы светофора
        /// </summary>
        public required LightOptions LightOptions { get; set; }
        
        /// <summary>
        /// Уровни кредитоспособности
        /// </summary>
        public required CreditworthinessOptions CreditworthinessOptions { get; set; }

        /// <summary>
        /// Титульная часть кредитной истории
        /// </summary>
        public TitlePartType? TitlePart { get; set; }

        /// <summary>
        /// Основная часть КО
        /// </summary>
        public MainPartType? MainPart
        {
            get => _mainPart;
            set
            {
                _mainPart = value;
                MainPartHasData = HasData(value);
            }
        }

        /// <summary>
        /// Содержит ли данные основная часть КО <see cref="MainPart"/> 
        /// </summary>
        public bool MainPartHasData { get; private set; }
        
        /// <summary>
        /// Информационная часть КО
        /// </summary>
        public InformationalPartType? InfoPart { get; set; }
        /// <summary>
        /// Закрытая часть КО
        /// </summary>
        public AdditionalPartType? PrivatePart { get; set; }
        
        /// <summary>
        /// Создать модель для отрисовки кредитного отчета
        /// </summary>
        public static ReportViewModel Create(
            ReportLast reportLast,
            LightOptions lightOptions,
            CreditworthinessOptions creditworthinessOptions)
        {
            ReportViewModel viewModel = new()
            {
                TitlePart = reportLast?.TitlePart,
                MainPart = reportLast?.MainPart,
                InfoPart = reportLast?.InformationalPart,
                PrivatePart = reportLast?.AdditionalPart,
                LightOptions = lightOptions,
                CreditworthinessOptions = creditworthinessOptions
            };

            return viewModel;
        }
        
        private static bool HasData(MainPartType? mainPart)
        {
            if (mainPart is null)
                return false;

            return typeof(MainPartType)
                .GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(p => p.CanRead)
                .Select(p => p.GetValue(mainPart))
                .Any(value => value switch
                {
                    null => false,
                    ICollection collection => collection.Count > 0,
                    _ => true
                });
        }
    }
}
