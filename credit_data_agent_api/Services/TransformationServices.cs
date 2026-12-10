using Application_lib;
using Domain_lib;
using Domain_lib.APIModels;
using CreditReport.XmlModels.XMLClasses.CreditReportOld;
using EnumsNET;
using Microsoft.Extensions.Logging;
using System.Reflection.Metadata;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using CreditReport.XmlModels.Extensions;
using CreditReport.XmlModels.References;
using CreditReport.XmlModels.XMLClasses;
using CreditReport.XmlModels.XMLClasses.CreditReportLast;
using tUserLegalEntity = CreditReport.XmlModels.XMLClasses.tUserLegalEntity;

namespace Services_lib
{
    /// <inheritdoc/>
    public class TransformationServices : ITransformationServices
    {
        private static ILogger<TransformationServices> _logger = null!;
        private readonly IXmlSerializerService _xmlSerializer;
        private readonly References _references;

        public TransformationServices(ILogger<TransformationServices> logger, IXmlSerializerService xmlSerializer, References references)
        {
            _logger = logger;
            _xmlSerializer = xmlSerializer;
            _references = references;
        }

        public async Task<XDocument?> TransformationVersionXml(XDocument inputXml, int requestVersion) => await Task.Run(() =>
        {
            XDocument? xDocument = inputXml;
            //заменяем версию запроса и меняем DocTypeID
            if (requestVersion == 5)
            {
                xDocument?.Root?.Attribute("version")?.SetValue("03.00");
                foreach (var docTypeId in xDocument?.XPathSelectElements("//IdentificationDocument"))
                {
                    var oldDocType = docTypeId?.Attribute("DocTypeID");
                    if (oldDocType?.Value.Equals("22.1") == true || oldDocType?.Value.Equals("22.2") == true || oldDocType?.Value.Equals("22.3") == true)
                    {
                        oldDocType.Value = _references.GetOldDocIDByNewDocID(999).ToString();
                    }
                    else
                    {
                        oldDocType.Value = _references.GetOldDocIDByNewDocID(int.Parse(oldDocType?.Value ?? "999")).ToString();
                    }
                }
            }
            else
            {
                xDocument?.Root?.Attribute("version")?.SetValue("05.00");
                foreach (var docTypeId in xDocument?.XPathSelectElements("//IdentificationDocument") ?? Enumerable.Empty<XElement>())
                {
                    var oldDocType = docTypeId?.Attribute("DocTypeID");
                    oldDocType.Value = _references.GetNewDocIDByOldDocID(int.Parse(oldDocType?.Value ?? "14")).ToString();
                }
            }
            return xDocument;
        });

        public async Task<XDocument?> TranformationXmlOnService(XDocument? inputXml, string baseAddress, XSLTServiceRefEnum nameServicesName)
        {
            XDocument xDocument;
            using var client = new HttpClient();
            client.BaseAddress = new Uri($"{baseAddress}{(nameServicesName).AsString(EnumFormat.Description)}");
            client.Timeout = new TimeSpan(0, 0, 300);

            using var request = new HttpRequestMessage();
            request.Method = HttpMethod.Post;
            request.Content = new StringContent(inputXml.ToString(), Encoding.UTF8, "application/xml");

            try
            {
                using var response = await client.SendAsync(request);
                xDocument = XDocument.Parse(await response.Content.ReadAsStringAsync());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "При выполнении запроса к сервису {request} возникла ошибка.", nameServicesName.AsString(EnumFormat.Description));
                return null;
            }
            return xDocument;
        }

        public Task Transform_v6_to_v5(string requestVersion, RequestAggregate requestAggregate)
        {
            foreach (var _credit in requestAggregate.CreditReportXml?.Descendants("CreditContractRecord") ?? [])
            {
                if (_credit?.Descendants("FundingTransferInfo")?.FirstOrDefault()?.Attribute("TransferOfFundingDate") is not null)
                    _credit.Add(new XAttribute("TransferOfFundingDate", _credit.Descendants("FundingTransferInfo").First().Attribute("TransferOfFundingDate")!.Value));

                if (_credit?.Descendants("ObligationAccountingInfo")?.FirstOrDefault()?.Attribute("ObligationAccounting") is not null)
                    _credit.Add(new XAttribute("ObligationAccounting", _credit.Descendants("ObligationAccountingInfo").First().Attribute("ObligationAccounting")!.Value));

                if (!requestVersion.Equals("05.04"))
                {
                    if (_credit?.Attribute("CreditContractUID") is null)
                        _credit?.Add(new XAttribute("CreditContractUID", _credit?.Attribute("CreditContractNum")?.Value ?? "-"));

                    _credit?.Attribute("CreditContractNum")?.Remove();
                }

                _credit?.Descendants("FundingTransferInfo")?.Remove();
                _credit?.Descendants("ObligationAccountingInfo")?.Remove();
            }

            if (!requestVersion.Equals("05.04"))
            {
                foreach (var _address in requestAggregate.CreditReportXml?.Descendants("AddressInfo") ?? [])
                {
                    if (_address?.Attribute("ActualAddressDif") is null) _address?.Add(new XAttribute("ActualAddressDif", _address?.Attribute("IsActualAddress")?.Value ?? "0"));
                    _address?.Attribute("IsActualAddress")?.Remove();
                }
            }

            return Task.CompletedTask;
        }

        public async Task<XDocument> Transform_Response_to_v7(ReportOld report)
        {
            ReportLast _response = new() { TitlePart = new() };

            if (report?.TitlePart?.Item is tTitlePartNaturalPersonSubject _fl)
            {
                _response.TitlePart.FL_TitlePart =
                    new FL_TitlePartType()
                    {
                        FL_Name = _fl.Title?.Where(item => !item.isOldName)?.Select(item =>
                            new FL_NameType()
                            {
                                firstName = item.FirstName,
                                lastName = item.LastName,
                                middleName = item.MiddleName,
                                actualityDate = item.ActualityDate?.ToDate(),
                                creationDate = item.CreationDate?.ToDate(),
                                ownerId = item.OwnerID
                            }).ToList(),
                        FL_PrevName = _fl.Title?.Where(item => item.isOldName)?.Select(item =>
                           new FL_PrevNameType()
                           {
                               firstName = item.FirstName,
                               lastName = item.LastName,
                               middleName = item.MiddleName,
                               date = item.DateOfDocWChangedName?.ToDate(),
                               actualityDate = item.ActualityDate?.ToDate(),
                               creationDate = item.CreationDate?.ToDate(),
                               ownerId = item.OwnerID
                           }).ToList(),
                        FL_Birth = _fl.Title?.LeftOuterJoin(_fl.PersonalInformation,
                            t => new { ActualityDate = t.ActualityDate?.ToDate(), CreationDate = t.CreationDate?.ToDate(), t.OwnerID },
                            p => new { ActualityDate = p.ActualityDate?.ToDate(), CreationDate = p.CreationDate?.ToDate(), p.OwnerID },
                            (t, p) => new FL_BirthType()
                            {
                                actualityDate = t.ActualityDate?.ToDate(),
                                birthDate = t.BirthDate?.ToDate(),
                                birthPlace = p?.BirthPlace,
                                creationDate = t.CreationDate?.ToDate(),
                                ownerId = t.OwnerID,
                                countryCode = p?.BirthCountryCode
                            }
                            ).ToList(),
                        FL_Doc = _fl.IdentificationDocument?.Where(item => !item.isOldDocument)?.Select(item =>
                           new FL_DocType()
                           {
                               docCode = item.DocTypeID,
                               countryCode = item.DocCountryCode,
                               countryOther = item.DocOtherCountryName,
                               deptCode = item.DocDelivInstCode,
                               docIssuer = item.DocDelivInstName,
                               docNum = item.DocNum,
                               docSeries = item.DocSer,
                               issueDate = item.DocDate?.ToDate(),
                               endDate = item.DocEndDate?.ToDate(),
                               actualityDate = item.ActualityDate?.ToDate(),
                               creationDate = item.CreationDate?.ToDate(),
                               ownerId = item.OwnerID
                           }).ToList(),
                        FL_PrevDoc = _fl.IdentificationDocument?.Where(item => item.isOldDocument)?.Select(item =>
                           new FL_PrevDocType()
                           {
                               docCode = item.DocTypeID,
                               countryCode = item.DocCountryCode,
                               countryOther = item.DocOtherCountryName,
                               deptCode = item.DocDelivInstCode,
                               docIssuer = item.DocDelivInstName,
                               docNum = item.DocNum,
                               docSeries = item.DocSer,
                               issueDate = item.DocDate?.ToDate(),
                               endDate = item.DocEndDate?.ToDate(),
                               actualityDate = item.ActualityDate?.ToDate(),
                               creationDate = item.CreationDate?.ToDate(),
                               ownerId = item.OwnerID
                           }).ToList(),
                        FL_Social = _fl.PersonalInformation.Where(item => !string.IsNullOrEmpty(item.PensionNumber))?.Select(item =>
                            new FL_SocialType()
                            {
                                socialNum = item.PensionNumber,
                                actualityDate = item.ActualityDate?.ToDate(),
                                creationDate = item.CreationDate?.ToDate(),
                                ownerId = item.OwnerID
                            }).ToList(),
                        FL_Tax = _fl.PersonalInformation?.Where(item => !string.IsNullOrEmpty(item.ForeignTaxpayerNumber) || !string.IsNullOrEmpty(item.IndividualTaxpayerNumber))?.Select(item =>
                            new FL_TaxType()
                            {
                                regNum = item.PSRN ?? item.ForeignRegNumber,
                                TaxNum_group =
                                [
                                    new()
                                    {
                                        taxCode = !string.IsNullOrEmpty(item.IndividualTaxpayerNumber) ? "1" : "2",
                                        taxNum = item.IndividualTaxpayerNumber ?? item.ForeignTaxpayerNumber,
                                    }
                                ],
                                specialMode_0 = item.SpecialTaxMode is null ? null : item.SpecialTaxMode.Equals("0") ? string.Empty : null,
                                specialMode_1 = item.SpecialTaxMode is null ? null : item.SpecialTaxMode.Equals("1") ? string.Empty : null,
                                actualityDate = item.ActualityDate?.ToDate(),
                                creationDate = item.CreationDate?.ToDate(),
                                ownerId = item.OwnerID
                            }).ToList()
                    };
            }

            if (report?.TitlePart?.Item is tTitlePartLegalPersonSubject _ul)
            {
                var qwe = _ul.AddressInfo?.Join(_ul.Title ?? [], addr => new { addr.ActualityDate, addr.OwnerID }, title => new { title.ActualityDate, title.OwnerID }, (addr, title) => new { addr, title }).ToList();

                _response.TitlePart.UL_TitlePart =
                  new UL_TitlePartType()
                  {
                      UL_Name = _ul.Title?.Select(item =>
                          new UL_NameType()
                          {
                              fullName = item.Name?.FullName,
                              shortName = item.Name?.ShortName,
                              otherName = item.Name?.OtherName is null ? null : [item.Name!.OtherName],
                              actualityDate = item.ActualityDate?.ToDate(),
                              creationDate = item.CreationDate?.ToDate(),
                              ownerId = item.OwnerID
                          })?.DistinctBy(item => new
                          {
                              item.fullName,
                              item.shortName,
                              item.otherName,
                              item.actualityDate,
                              item.creationDate,
                              item.ownerId
                          }
                          ).ToList(),

                      UL_Address = (_ul.AddressInfo?.Select(item =>
                        new UL_AddressType()
                        {
                            actualityDate = item.ActualityDate?.ToDate(),
                            creationDate = item.CreationDate?.ToDate(),
                            ownerId = item.OwnerID,
                            countryCode = item.Address?.CountryCode,
                            countryOther = item.Address?.AnotherCountryName,
                            regStateNum = item.Address?.FiasNum,
                            locationCode = item.Address?.LocalityCode,
                            locationOther = item.Address?.OtherLocalityName,
                            street = item.Address?.Street,
                            house = item.Address?.HouseNum,
                            estate = item.Address?.Ownership,
                            block = item.Address?.Housing,
                            build = item.Address?.Building,
                            apart = item.Address?.FlatNum,
                            foreignerFact_0 = _ul.Title?.FirstOrDefault(t => t.OwnerID.Equals(item.OwnerID))?.IndividualTaxpayerNumber is not null || _ul.Title?.FirstOrDefault()?.PrimaryStateRegistrationNumber is not null ? string.Empty : null,
                            foreignerFact_1 = _ul.Title?.FirstOrDefault(t => t.OwnerID.Equals(item.OwnerID))?.ForeignID is not null || _ul.Title?.FirstOrDefault()?.ForeignRegNumber is not null ? string.Empty : null,
                        }) ?? [])
                        .Union(_ul.Phone?.Select(item =>
                                new UL_AddressType()
                                {
                                    actualityDate = item.ActualityDate?.ToDate(),
                                    creationDate = item.CreationDate?.ToDate(),
                                    ownerId = item.OwnerID,
                                    Phone_group = _ul.Phone?.Where(phone => phone.ActualityDate!.Equals(item.ActualityDate) && phone.OwnerID!.Equals(item.OwnerID))?.Select(phone =>
                                    new PhoneGroupType()
                                    {
                                        phoneComment = phone.Text,
                                        phone = phone.Number
                                    })?.ToList(),
                                }).ToList() ?? [])
                        .Union(_ul.EMail?.Select(item =>
                                new UL_AddressType()
                                {
                                    ownerId = item.OwnerID,
                                    email = _ul.EMail?.Where(email => email.OwnerID!.Equals(item.OwnerID))?.Select(email =>
                                    email.address ?? string.Empty)?.ToList()
                                }).ToList() ?? []).ToList(),

                      UL_AddressOld = _ul.AddressOld?.Select(item =>
                        new AddrOldType()
                        {
                            actualityDate = item.ActualityDate?.ToDate(),
                            creationDate = item.CreationDate?.ToDate(),
                            ownerId = item.OwnerID,
                            addressCode = item.Caption?.FirstOrDefault()?.ID,
                            address = item.AddressString
                        })?.ToList(),

                      UL_Reg = _ul.Title?.Select(item =>
                          new UL_RegType()
                          {
                              regNum = item.PrimaryStateRegistrationNumber ?? item.ForeignRegNumber,
                              lei = item.LEI,
                              actualityDate = item.ActualityDate?.ToDate(),
                              creationDate = item.CreationDate?.ToDate(),
                              ownerId = item.OwnerID
                          })?.DistinctBy(item => new
                          {
                              item.actualityDate,
                              item.creationDate,
                              item.regNum,
                              item.ownerId,
                              item.lei
                          }).ToList(),

                      UL_Tax = _ul.Title?.Where(title => !string.IsNullOrEmpty(title.IndividualTaxpayerNumber) || !string.IsNullOrEmpty(title.ForeignID)).Select(item =>
                          new UL_TaxType()
                          {
                              TaxNum_group = new() { taxNum = item.IndividualTaxpayerNumber ?? item.ForeignID, taxCode = item.IndividualTaxpayerNumber is null ? "2" : "1" },
                              actualityDate = item.ActualityDate?.ToDate(),
                              creationDate = item.CreationDate?.ToDate(),
                              ownerId = item.OwnerID
                          })?.DistinctBy(item => new
                          {
                              item.actualityDate,
                              item.creationDate,
                              item.TaxNum_group?.taxCode,
                              item.TaxNum_group?.taxNum,
                              item.ownerId,
                          }).ToList(),

                      UL_Reorg = _ul.RestructuredTitle?.Select(item =>
                          new UL_ReorgType()
                          {
                              actualityDate = item.ActualityDate?.ToDate(),
                              creationDate = item.CreationDate?.ToDate(),
                              ownerId = item.OwnerID,
                              fullName = item.Name?.FullName,
                              shortName = item.Name?.ShortName,
                              regNum = item.PrimaryStateRegistrationNumber ?? item.ForeignRegNumber
                          })?.ToList(),
                  };
            }

            tMainPart? _mainPart = report?.MainPart;

            tAdditionalPart? _additionalPart = report?.AdditionalPart;

            tInformationalPart? _infoPart = report?.InformationalPart;

            _response.MainPart = _mainPart is null ? null :
                new()
                {
                    AddrReg = _mainPart.AddressInfo?.Where(item => item.RegAddressCode is not null)?.Select(item =>
                        new AddrRegType()
                        {
                            actualityDate = item.ActualityDate?.ToDate(),
                            apart = item.Address?.FlatNum,
                            block = item.Address?.Housing,
                            build = item.Address?.Building,
                            code = item.RegAddressCode,
                            countryCode = item.Address?.CountryCode,
                            countryOther = item.Address?.AnotherCountryName,
                            creationDate = item.CreationDate?.ToDate(),
                            date = item.RegDate?.ToDate(),
                            dept = item.RegAuthorityName,
                            deptCode = item.RegAuthorityCode,
                            estate = item.Address?.Ownership,
                            house = item.Address?.HouseNum,
                            locationCode = item.Address?.LocalityCode,
                            locationOther = item.Address?.OtherLocalityName,
                            ownerId = item.OwnerID,
                            postCode = item.Address?.PostCode,
                            regStateNum = item.Address?.FiasNum,
                            street = item.Address?.Street,
                        })?.ToList(),

                    AddrFact = _mainPart.AddressInfo?.Where(item => item.RegAddressCode is null)?.Select(item =>
                        new AddrFactType()
                        {
                            actualityDate = item.ActualityDate?.ToDate(),
                            apart = item.Address?.FlatNum,
                            block = item.Address?.Housing,
                            build = item.Address?.Building,
                            countryCode = item.Address?.CountryCode,
                            countryOther = item.Address?.AnotherCountryName,
                            creationDate = item.CreationDate?.ToDate(),
                            estate = item.Address?.Ownership,
                            house = item.Address?.HouseNum,
                            locationCode = item.Address?.LocalityCode,
                            locationOther = item.Address?.OtherLocalityName,
                            ownerId = item.OwnerID,
                            postCode = item.Address?.PostCode,
                            regStateNum = item.Address?.FiasNum,
                            street = item.Address?.Street
                        }
                        )?.ToList(),

                    AddrOld = _mainPart.AddressOld?.Select(item =>
                        new AddrOldType()
                        {
                            actualityDate = item.ActualityDate?.ToDate(),
                            creationDate = item.CreationDate?.ToDate(),
                            ownerId = item.OwnerID,
                            addressCode = item.Caption?.FirstOrDefault()?.ID,
                            address = $"{item.AddressString}{(item.StreetAddress?.HouseNum is null ? string.Empty : $" д. {item.StreetAddress?.HouseNum},")}{(item.StreetAddress?.FlatNum is null ? string.Empty : $" кв. {item.StreetAddress?.FlatNum},")}"

                        })?.ToList(),

                    Bankruptcy = _mainPart.Bankruptcy?.Select(item =>
                        new BankruptcyType()
                        {
                            actualityDate = item.ActualityDate?.ToDate(),
                            creationDate = item.CreationDate?.ToDate(),
                            ownerId = item.OwnerID,
                            info = item.AdditionalInfo,
                            Date_group =
                            [
                                new()
                                {
                                    date = item.CaseDate?.ToDate(),
                                    link = item.PublicationLink,
                                    stage = item.StageCode
                                }
                            ],
                            fakeActDate = item.FictitiousBankruptcyDate?.ToDate(),
                            fakeActExist_0 = item.FictitiousBankruptcy is null ? null : item.FictitiousBankruptcy.Equals("0") ? string.Empty : null,
                            fakeActExist_1 = item.FictitiousBankruptcy is null ? null : item.FictitiousBankruptcy.Equals("1") ? string.Empty : null,
                            illegalActDate = item.IllegalActionsDate?.ToDate(),
                            illegalActExist_0 = item.IllegalActions is null ? null : item.IllegalActions.Equals("0") ? string.Empty : null,
                            illegalActExist_1 = item.IllegalActions is null ? null : item.IllegalActions.Equals("1") ? string.Empty : null,
                        })?.ToList(),

                    Contact = _mainPart.Phone?.GroupBy(p => new { p.OwnerID, p.ActualityDate, p.CreationDate })?.Select(item =>
                        new ContactType
                        {
                            actualityDate = item.Key.ActualityDate?.ToDate(),
                            creationDate = item.Key.CreationDate?.ToDate(),
                            ownerId = item.Key.OwnerID,
                            Phone_group = item.Select(item =>
                                new PhoneGroupType
                                {
                                    phoneComment = item.Text,
                                    phone = item.Number
                                })?.ToList()
                        })?.ToList()
                        .Union(_mainPart.EMail?.GroupBy(p => new { p.OwnerID })?.Select(item =>
                            new ContactType()
                            {
                                ownerId = item.Key.OwnerID,
                                email = item.Select(email => email.address ?? string.Empty)?.ToList() ?? []
                            }
                        ) ?? [])?.ToList(),

                    Capacity = _mainPart.Incapacity?.Select(item =>
                        new CapacityType()
                        {
                            actualityDate = item.ActualityDate?.ToDate(),
                            creationDate = item.CreationDate?.ToDate(),
                            ownerId = item.OwnerID,
                            code = item.Status,
                            Incapacity_group = (item.Status?.Equals("4") ?? false) || (item.Status?.Equals("3") ?? false)
                                ? new()
                                {
                                    incapacityDate = item.IncapacityCourtInfo.FirstOrDefault()?.CourtData?.CourtDate.FirstOrDefault()?.Date?.ToDate(),
                                    incapacityCourtName = item.IncapacityCourtInfo.FirstOrDefault()?.CourtData?.Name,
                                    incapacityDecisionNum = item.IncapacityCourtInfo.FirstOrDefault()?.CourtData?.CaseId
                                } : null,
                            LegalCapacity_group = item.Status?.Equals("5") ?? false
                                ? new()
                                {
                                    legalCapacityDate = item.IncapacityCourtInfo.FirstOrDefault()?.CourtData?.CourtDate.FirstOrDefault()?.Date?.ToDate(),
                                    legalCapacityCourtName = item.IncapacityCourtInfo.FirstOrDefault()?.CourtData?.Name,
                                    legalCapacityDecisionNum = item.IncapacityCourtInfo.FirstOrDefault()?.CourtData?.CaseId
                                } : null
                        }
                    )?.ToList(),

                    IndividualEntrepreneur = _mainPart.IndividualEntrepreneur.Select(item =>
                        new IndividualEntrepreneurType()
                        {
                            actualityDate = item.ActualityDate?.ToDate(),
                            creationDate = item.CreationDate?.ToDate(),
                            ownerId = item.OwnerID,
                            date = item.RegDate?.ToDate(),
                            regNum = item.ForeignRegNumber ?? item.PSRN
                        }
                    ).ToList(),

                    IndividualBorrowerRating = _mainPart.CreditRating?.Select(item =>
                        new IndividualBorrowerRatingType()
                        {
                            calcDate = item.CalculationDate?.ToDate(),
                            causeCode = item.NoCalculationReasonCode,
                            otherCause = string.IsNullOrEmpty(item.NoCalculationOtherReason) ? null : [item.NoCalculationOtherReason],
                            ratingValue = item.Value,
                            FactorCode_group = item.RatingFactor.Select(factor =>
                                new FactorCodeGroupType()
                                {
                                    factorCode = factor.FactorCode,
                                    factorPortion = factor.FactorShare
                                })?.ToList()
                        }
                    ).ToList(),

                    /*BankruptcyEnd = _mainPart.CompletionOfSettlements?.Select(item =>
                        new BankruptcyEndType()
                        {
                            actualityDate = item.ActualityDate?.ToDate(),
                            creationDate = item.CreationDate?.ToDate(),
                            ownerId = item.OwnerID,
                            completionDate = item.CompletionOfSettlementsDate?.ToDate(),
                            resumeDate = item.ObligationsRestorationDate?.ToDate(),
                            settlementDate = item.ObligationsExcemptionDate?.ToDate(),
                            settlementExist_0 = item.ObligationsExcemptionFlag is null ? null : item.ObligationsExcemptionFlag.Equals("0") ? string.Empty : null,
                            settlementExist_1 = item.ObligationsExcemptionFlag is null ? null : item.ObligationsExcemptionFlag.Equals("1") ? string.Empty : null,
                            bankruptcyEndFact_0 = !string.IsNullOrEmpty(item.ObligationsRestorationDate) ? string.Empty : null,
                            bankruptcyEndFact_1 = string.IsNullOrEmpty(item.ObligationsRestorationDate) ? string.Empty : null,
                        }
                    )?.ToList(),*/

                    CreditRecord = _mainPart.CreditContractRecord?.Where(item => !item.AMPQCB.Any())?.Select(item =>
                    {
                        var _legal = _additionalPart?.Sources?.SourceLegalEntity?.FirstOrDefault(s => s.ID.Equals(item.OwnerID));
                        var _acquirerLE = _additionalPart?.AcquirerLegalEntity?.FirstOrDefault(s => s.ID.Equals(item.OwnerID));
                        var _acquirerPE = _additionalPart?.AcquirerNaturalPersonEntity?.FirstOrDefault(s => s.ID.Equals(item.OwnerID));
                        var _serviceOrg = _additionalPart?.ServiceOrganization?.FirstOrDefault(s => s.ID.Equals(item.OwnerID));

                        return new CreditRecordType()
                        {
                            acquirerId = item.AcquirerID,
                            ownerId = item.OwnerID,
                            serviceOrganizationId = item.ServiceOrganizationID,
                            lastUpdateInfoDate = item.LastUpdateInfoDate?.ToDate(),

                            DealUid =
                                new()
                                {
                                    actualityDate = item.CreditDeal?.FirstOrDefault()?.ActualityDate?.ToDate(),
                                    uid = item.CreditContractUID,
                                    num = item.CreditContractNum,
                                    openDate = item.CreditDeal?.FirstOrDefault()?.OpenDate!.ToDate(),
                                    refUid = item.CreditDeal?.Where(deal => !string.IsNullOrEmpty(deal.PartialRightsTransferedUid))?.Select(deal => deal.PartialRightsTransferedUid!)?.Distinct()?.ToList()
                                },

                            Deal = item.CreditDeal?.Select(item =>
                                new DealType
                                {
                                    actualityDate = item.ActualityDate?.ToDate(),
                                    role = item.ParticipationCode,
                                    code = item.DealTypeCode,
                                    kindCode = item.CreditTypeCode,
                                    purposeCode = item.PurposeCode,
                                    consumerExist_0 = (item.ConsumerCredit ?? "100").Equals("0") ? string.Empty : null,
                                    consumerExist_1 = (item.ConsumerCredit ?? "100").Equals("1") ? string.Empty : null,
                                    cardExist_0 = (item.PaymentCard ?? "100").Equals("0") ? string.Empty : null,
                                    cardExist_1 = (item.PaymentCard ?? "100").Equals("1") ? string.Empty : null,
                                    novationExist_0 = (item.ContractNovation ?? "100").Equals("0") ? string.Empty : null,
                                    novationExist_1 = (item.ContractNovation ?? "100").Equals("1") ? string.Empty : null,
                                    monetarySourceExist_0 = (item.MonetaryObligationOfTheSource ?? "100").Equals("0") ? string.Empty : null,
                                    monetarySourceExist_1 = (item.MonetaryObligationOfTheSource ?? "100").Equals("1") ? string.Empty : null,
                                    monetarySubjectExist_0 = (item.MonetaryObligationOfTheSubject ?? "100").Equals("0") ? string.Empty : null,
                                    monetarySubjectExist_1 = (item.MonetaryObligationOfTheSubject ?? "100").Equals("1") ? string.Empty : null,
                                    endDate = item.EstimatedCloseDate?.ToDate(),
                                    creditorCode = item.CreditorType,
                                    //partialExist_0 = string.IsNullOrEmpty(item.PartialRightsTransferedUid) ? string.Empty : null,
                                    partialExist_1 = !string.IsNullOrEmpty(item.PartialRightsTransferedUid) ? string.Empty : null,
                                    transferUid = item.PartialRightsTransferedUid,
                                    creditLineExist_0 = (item.CreditLine ?? "100").Equals("0") ? string.Empty : null,
                                    creditLineExist_1 = (item.CreditLine ?? "100").Equals("1") ? string.Empty : null,
                                    creditLineCode = item.CreditLineType,
                                    floatRateExist_0 = (item.FloatingInterestRate ?? "100").Equals("0") ? string.Empty : null,
                                    floatRateExist_1 = (item.FloatingInterestRate ?? "100").Equals("1") ? string.Empty : null,
                                    partialTransferExist_0 = (item.PartialRightsTransfered ?? "100").Equals("0") ? string.Empty : null,
                                    partialTransferExist_1 = (item.PartialRightsTransfered ?? "100").Equals("1") ? string.Empty : null,
                                    startDate = item.ObligationDate?.ToDate(),
                                    //repaymentFact_0 = string.Empty,
                                    //partnerFinancingFact_0 = string.Empty,
                                    //transferFact_0 = string.Empty
                                }).ToList(),

                            Amount = item.CreditSum?.Select(item =>
                                new AmountType()
                                {
                                    actualityDate = item.ActualityDate?.ToDate(),
                                    calcDate = item.CalculationDate?.ToDate(),
                                    sum = item.ContractTotal,
                                    currency = item.Currency
                                }
                                ).ToList(),

                            AmountInfo = item.CreditSum?.Where(s => s.AmountOfSecuredObligation is not null ||
                                                s.SecuredObligationCurrency is not null || s.SecuredObligationType is not null || s.CalculationDate is not null || s.SecuredObligationUid is not null)?.Select(item =>
                                new AmountInfoType()
                                {
                                    actualityDate = item.ActualityDate?.ToDate(),
                                    securitySum = item.AmountOfSecuredObligation,
                                    securityCurrency = item.SecuredObligationCurrency,
                                    securityTypeCode = item.SecuredObligationType,
                                    calcDate = item.CalculationDate?.ToDate(),
                                    securityUid = item.SecuredObligationUid,
                                }
                                )?.ToList(),

                            JointDebtors = item.NumberOfJointDebtors is not null ?
                                new JointDebtorsType()
                                {
                                    actualityDate = item.CreditDeal?.FirstOrDefault()?.ActualityDate?.ToDate(),
                                    num = item.NumberOfJointDebtors
                                } : null,

                            PaymentTerms = item.PaymentConditions?.Select(item =>
                                new PaymentTermsType()
                                {
                                    actualityDate = item.ActualityDate?.ToDate(),
                                    mainPaySum = item.NextPrincipalPaymentSum,
                                    mainPayDate = item.NextPrincipalPaymentDate?.ToDate(),
                                    percentPaySum = item.NextInterestPaymentSum,
                                    percentPayDate = item.NextInterestPaymentDate?.ToDate(),
                                    freqCode = item.PaymentFrequencyCode,
                                    minCardPay = item.MinCardPaymentSum,
                                    graceDate = item.FreeOfChargePeriodStartDate?.ToDate(),
                                    graceEndDate = item.FreeOfChargePeriodEndDate?.ToDate(),
                                    percentEndDate = item.ExpirationInterestDate?.ToDate()
                                }).ToList(),

                            TotalCost = item.CreditTotalSum?.Select(item =>
                                new TotalCostType()
                                {
                                    actualityDate = item.ActualityDate?.ToDate(),
                                    calcDate = item.ContractTotalDate?.ToDate(),
                                    minCost = item.ContractTotalAmount,
                                    minPercentCost = item.ContractTotalPercents
                                }
                                    ).ToList(),

                            ContractChanges = item.CreditContractChange?.Select(item =>
                                new ContractChangesType()
                                {
                                    actualityDate = item.ActualityDate?.ToDate(),
                                    changeDate = item.ChangesDate?.ToDate(),
                                    code = item.ChangeCode,
                                    specialCode = item.SpecialChangeCode,
                                    otherDesc = item.OtherChange,
                                    startDate = item.ChangesStartDate?.ToDate(),
                                    endDate = item.ChangesExpirationDate?.ToDate(),
                                    actualEndDate = item.ChangesTerminationDate?.ToDate(),
                                    endCode = item.ChangesTerminationCode,
                                    currencyRate = item.CurrencyConversionRate
                                }).ToList(),

                            Fund = item.FundingTransferInfo?.Select(fund =>
                                new FundType()
                                {
                                    actualityDate = fund.ActualityDate?.ToDate(),
                                    date = fund.TransferOfFundingDate?.ToDate(),
                                    num = fund.TrancheNumber,
                                    startSum = item.CreditDebt?.FirstOrDefault()?.DebtSumOnFundingDate
                                }).ToList(),

                            Debt_group = item.CreditDebt?.Select(debt =>
                            {
                                var _due = item.CreditUrgentDebt.FirstOrDefault(_entity => _entity.CreditDebtId.Equals(debt.CreditDebtId));
                                var _overdue = item.CreditOverdueDebt.FirstOrDefault(_entity => _entity.CreditDebtId.Equals(debt.CreditDebtId));
                                var _payment = item.MakingPayment.FirstOrDefault(_entity => _entity.PaymentId.Equals(debt.PaymentId));
                                return new DebtGroupType()
                                {
                                    lastPayExist_0 = (debt.CalculationByLastPayment ?? "100").Equals("0") ? string.Empty : null,
                                    lastPayExist_1 = (debt.CalculationByLastPayment ?? "100").Equals("1") ? string.Empty : null,
                                    calcDate = debt.CalculationDate?.ToDate(),
                                    Debt =
                                       new()
                                       {
                                           debtSum = debt.DebtSum,
                                           debtMainSum = debt.DebtSumPrincipal,
                                           debtPercentSum = debt.DebtSumInterest,
                                           debtOtherSum = debt.DebtSumOther,
                                           graceUnconfExist_0 = (debt.UnconfirmedGracePeriod ?? "100").Equals("0") ? string.Empty : null,
                                           graceUnconfExist_1 = (debt.UnconfirmedGracePeriod ?? "100").Equals("1") ? string.Empty : null,
                                       },
                                    DebtDue = _due is not null ?
                                        new()
                                        {
                                            debtDueSum = _due.UrgentDebtSum,
                                            debtDueMainSum = _due.UrgentDebtSumPrincipal,
                                            debtDuePercentSum = _due.UrgentDebtSumInterest,
                                            debtDueOtherSum = _due.UrgentDebtSumOther,
                                            debtDueStartDate = _due.UrgentDebtDate?.ToDate()
                                        } : null,
                                    DebtOverdue = _overdue is not null ?
                                        new()
                                        {
                                            debtOverdueSum = _overdue.OverdueDebtSum,
                                            debtOverdueMainSum = _overdue.OverdueDebtSumPrincipal,
                                            debtOverduePercentSum = _overdue.OverdueDebtSumInterest,
                                            debtOverdueOtherSum = _overdue.OverdueDebtSumOther,
                                            debtOverdueStartDate = _overdue.OverdueDebtDate?.ToDate(),
                                            mainMissDate = _overdue.LastMissedPrincipalPaymentDate?.ToDate(),
                                            percentMissDate = _overdue.LastMissedInterestPaymentDate?.ToDate(),
                                            missDuration = _payment?.DurationOfOverdue
                                            //repaidMissDuration
                                        } : null,
                                    Payment = _payment is not null ?
                                        new PaymentType()
                                        {
                                            //calcDate = item.Calc    
                                            paymentSum = _payment.LastPaymentSum,
                                            paymentMainSum = _payment.LastPaymentSumPrincipal,
                                            paymentPercentSum = _payment.LastPaymentSumInterest,
                                            paymentOtherSum = _payment.LastPaymentSumOther,
                                            totalSum = _payment.AllPaymentsSum,
                                            totalMainSum = _payment.AllPaymentsSumPrincipal,
                                            totalPercentSum = _payment.AllPaymentsSumInterest,
                                            totalOtherSum = _payment.AllPaymentsSumOther,
                                            date = _payment.LastPaymentDate?.ToDate(),
                                            sizeCode = _payment.PaymentsSumObservanceCode,
                                            scheduleCode = _payment.PaymentsDeadlineObservanceCode,

                                            //lastMissPaySum =
                                            //paySum24 =
                                        } : null
                                };
                            }).ToList(),

                            MonthlyPayment = item.AMP.Any() ?
                                [
                                    new MonthlyPaymentType()
                                    {
                                        calcDate = item.AMP.FirstOrDefault()?.AMPCalculationDate?.ToDate(),
                                        sum = item.AMP.FirstOrDefault()?.AMPSum,
                                        //sumTotal =
                                    }
                                ] : null,

                            /*MonthlyPayment = item.AMP.Select(item =>
                                new MonthlyPaymentType()
                                {
                                    calcDate = item.AMPCalculationDate?.ToDate(),
                                    sum = item.AMPSum,
                                    //sumTotal =
                                }).ToList(),*/

                            NonMonetarySource = item.ObligationSrc?.Select(_item =>
                                new NonMonetarySourceType()
                                {
                                    actualityDate = item.CreditDeal?.FirstOrDefault()?.ActualityDate?.ToDate(),
                                    item = _item.SubjectObligation,
                                    code = _item.ProvidedPropertyCode,
                                    date = _item.PropertyTransferDate?.ToDate(),
                                    propertyId = _item.ProvidedPropertyId
                                }
                                ).ToList(),

                            NonMonetarySubject = item.ObligationSub?.Select(_item =>
                                new NonMonetarySubjectType()
                                {
                                    actualityDate = item.CreditDeal?.FirstOrDefault()?.ActualityDate?.ToDate(),
                                    item = _item.SubjectObligation,
                                    fulfillment = _item.ExecutionOrderOfObligation,
                                    fulfillmentFailExist_0 = (_item.ImproperExecutionOfObligation ?? "100").Equals("0") ? string.Empty : null,
                                    fulfillmentFailExist_1 = (_item.ImproperExecutionOfObligation ?? "100").Equals("1") ? string.Empty : null,
                                    code = _item.ReceivedPropertyCode
                                }
                                ).ToList(),

                            Collateral_group = item.Pledge?.Select(p =>
                                new CollateralGroupType()
                                {
                                    actualityDate = p.ActualityDate?.ToDate(),
                                    propertyId = p.PledgeSubjectId,
                                    Collateral =

                                            new()
                                            {
                                                code = p.PledgeSubjectCode,
                                                date = p.PledgeDate?.ToDate(),
                                                SumGroup =
                                                [
                                                    new()
                                                    {
                                                        sum = p.PledgeEstimateAmount,
                                                        currency = p.PledgeCurrency,
                                                        assessDate = p.PledgeEstimateDate?.ToDate(),
                                                        priceCode = p.PledgeSubjectCostType,
                                                    }
                                                ],
                                                collateralEndDate = p.PledgeExpirationDate?.ToDate(),
                                                collateralFactEndDate = p.PledgeTerminationDate?.ToDate(),
                                                endReason = p.PledgeTerminationReason,
                                                contractTotalSum = p.PledgeAllObligationsSum,
                                                contractCount = p.PledgeContractsNumber,
                                                //location = 
                                                //actualCost = 
                                                //calcDate = 
                                            }
                                        ,
                                    Insurance = item.PledgeInsurance.Where(i => i.ActualityDate!.ToDate().Equals(p.ActualityDate!.ToDate()) && i.PledgeSubjectId.Equals(p.PledgeSubjectId)).Select(i =>
                                        new InsuranceType()
                                        {
                                            franchiseExist_0 = (i.HasFranchise ?? "100").Equals("0") ? string.Empty : null,
                                            franchiseExist_1 = (i.HasFranchise ?? "100").Equals("1") ? string.Empty : null,
                                            startDate = i.PledgeInsuranceStartDate?.ToDate(),
                                            insuranceEndDate = i.PledgeInsuranceExpirationDate?.ToDate(),
                                            insuranceFactEndDate = i.PledgeInsuranceTerminationDate?.ToDate(),
                                            endCode = i.PledgeInsuranceTerminationReason
                                        }

                                    ).ToList()
                                }
                                ).ToList(),

                            Warranty = item.Surety?.Select(s =>
                                new WarrantyType()
                                {
                                    actualityDate = s.ActualityDate?.ToDate(),
                                    uid = s.SuretyContractUID,
                                    sum = s.SuretyAmount,
                                    currency = s.SuretyCurrency,
                                    openDate = s.SuretyContractDate?.ToDate(),
                                    endDate = s.SuretyExpirationDate?.ToDate(),
                                    factEndDate = s.SuretyTerminationDate?.ToDate(),
                                    endCode = s.SuretyTerminationReason
                                }
                                ).ToList(),

                            Guarantee = item.IndependentGuarantee?.Select(s =>
                                new GuaranteeType()
                                {
                                    actualityDate = s.ActualityDate?.ToDate(),
                                    uid = s.IndependentGuaranteeUID,
                                    sum = s.IndependentGuaranteeAmount,
                                    currency = s.IndependentGuaranteeCurrency,
                                    openDate = s.IndependentGuaranteeDate?.ToDate(),
                                    endDate = s.IndependentGuaranteeExpirationDate?.ToDate(),
                                    factEndDate = s.IndependentGuaranteeTerminationDate?.ToDate(),
                                    endCode = s.IndependentGuaranteeTerminationReason
                                }
                                ).ToList(),

                            ProvisionPayment = item.ObligationRepayment?.Select(item =>
                                new ProvisionPaymentType()
                                {
                                    actualityDate = item.ActualityDate?.ToDate(),
                                    code = item.PledgeCode,
                                    date = item.Date?.ToDate(),
                                    sum = item.Sum
                                }
                                ).ToList(),

                            WarrantyReturn = item.PaidSumReimbursement?.Select(item =>
                            new WarrantyReturnType
                            {
                                actualityDate = item.ActualityDate?.ToDate(),
                                sum = item.ReimbursementSum,
                                paidSum = item.SumPaidByPrincipal,
                                compliance_0 = (item.ObedienceOfReimbursementProcedure ?? "100").Equals("0") ? string.Empty : null,
                                compliance_1 = (item.ObedienceOfReimbursementProcedure ?? "100").Equals("1") ? string.Empty : null,
                                calcDate = item.СalculationDate?.ToDate()
                            }).ToList(),

                            ContractEnd = item.ObligationTerm?.Select(item =>
                                new ContractEndType()
                                {
                                    date = item.TerminationDate?.ToDate(),
                                    code = item.TerminationReasonCode
                                }
                                ).ToList(),

                            Court = item.Litigation?.Select(item =>
                                new CourtType()
                                {
                                    actualityDate = item.ActualityDate?.ToDate(),
                                    actExist_0 = (item.Judgement ?? "100").Equals("0") ? string.Empty : null,
                                    actExist_1 = (item.Judgement ?? "100").Equals("1") ? string.Empty : null,
                                    date = item.JudgementDate?.ToDate(),
                                    num = item.JudgementNumber,
                                    info = item.JudgementOperativePart,
                                    actResolutionOld = item.JudgementOperativePart,
                                    actStartExist_0 = (item.JudgementIntoForce ?? "100").Equals("0") ? string.Empty : null,
                                    actStartExist_1 = (item.JudgementIntoForce ?? "100").Equals("1") ? string.Empty : null,
                                })?.ToList(),

                            /*AvgPayment = item.AMPQCB?.Select(item =>
                                new AvgPaymentType()
                                {
                                    sum = item.AMPSum,
                                    calcDate = item.AMPCalculationDate?.ToDate(),
                                    currency = item.AMPCurrency,
                                    uid = item.CreditContractUID,
                                    bureauRegNum = item.QCBRegNumber,
                                    stopReceiveExist_0 = (item.InfoReceivedTerminated ?? "100").Equals("0") ? string.Empty : null,
                                    stopReceiveExist_1 = (item.InfoReceivedTerminated ?? "100").Equals("1") ? string.Empty : null,
                                }
                                ).ToList(),*/

                            SourceBankruptcy = item.SourceBankruptcy?.Select(item =>
                                new SourceBankruptcyType()
                                {
                                    actualityDate = item.ActualityDate?.ToDate(),
                                    debtSum = item.DebtSumAtStartDate?.ToDate(),
                                    startDate = item.StartDate?.ToDate(),
                                    debtEndSum = item.DebtSumAtTerminationDate?.ToDate(),
                                    endDate = item.TerminationDate?.ToDate(),
                                    debtLastPaySum = item.DebtSumAtLastPaymentDate?.ToDate(),
                                    lastPayDate = item.LastPaymentDate?.ToDate(),
                                    ownerChangeExist_0 = (item.CreditorRightsTransfered ?? "100").Equals("0") ? string.Empty : null,
                                    ownerChangeExist_1 = (item.CreditorRightsTransfered ?? "100").Equals("1") ? string.Empty : null,
                                    obligationEndExist_0 = (item.ObligationTerminated ?? "100").Equals("0") ? string.Empty : null,
                                    obligationEndExist_1 = (item.ObligationTerminated ?? "100").Equals("1") ? string.Empty : null,
                                    obligationEndCode = item.ObligationTerminationReasonCode,
                                    currency = item.DebtCurrency
                                }).ToList(),

                            SourceLiquidation = item.SourceLiquidation?.Select(item =>
                               new SourceLiquidationType()
                               {
                                   actualityDate = item.ActualityDate?.ToDate(),
                                   debtSum = item.DebtSumAtStartDate?.ToDate(),
                                   startDate = item.StartDate?.ToDate(),
                                   debtEndSum = item.DebtSumAtTerminationDate?.ToDate(),
                                   endDate = item.TerminationDate?.ToDate(),
                                   debtLastPaySum = item.DebtSumAtLastPaymentDate?.ToDate(),
                                   lastPayDate = item.LastPaymentDate?.ToDate(),
                                   ownerChangeExist_0 = (item.CreditorRightsTransfered ?? "100").Equals("0") ? string.Empty : null,
                                   ownerChangeExist_1 = (item.CreditorRightsTransfered ?? "100").Equals("1") ? string.Empty : null,
                                   obligationEndExist_0 = (item.ObligationTerminated ?? "100").Equals("0") ? string.Empty : null,
                                   obligationEndExist_1 = (item.ObligationTerminated ?? "100").Equals("1") ? string.Empty : null,
                                   obligationEndCode = item.ObligationTerminationReasonCode,
                                   currency = item.DebtCurrency
                               }).ToList(),

                            StopSend = item.ProcessingTermination?.Select(item =>
                                new StopSendType()
                                {
                                    code = item.Type,
                                    date = item.Date?.ToDate()
                                }
                                ).ToList(),

                            ConfidentionalPart =
                                    new()
                                    {
                                        AcquirerInfo = [new AcquirerInfoType
                                        {
                                            OrgAcquirer = _acquirerLE is not null 
                                                ? new OrgAcquirerType()
                                                {
                                                    code = _acquirerLE.AcquirerCode,
                                                    regRusExist_0 = (_acquirerLE?.RegisteredInRF ?? "100").Equals("0") ? string.Empty : null,
                                                    regRusExist_1 = (_acquirerLE?.RegisteredInRF ?? "100").Equals("1") ? string.Empty : null,
                                                    fullName = _acquirerLE?.Name?.FullName,
                                                    shortName = _acquirerLE?.Name?.ShortName,
                                                    otherName = _acquirerLE?.Name?.OtherName,
                                                    lei = _acquirerLE?.LEI,
                                                    regNum = _legal?.PSRN ?? _legal?.ForeignRegNumber,
                                                    TaxNum_group = [new TaxNumGroupType() { taxNum = _legal?.IndividualTaxpayerNumber ?? _legal?.ForeignTaxpayerNumber, taxCode = _legal?.IndividualTaxpayerNumber is null ? "2" : "1" }],
                                                    date = _acquirerLE?.AcquireDate?.ToDate()
                                                }
                                                : null,
                                            PersonAcquirer = _acquirerPE is not null 
                                                ? new PersonAcquirerType()
                                                {
                                                    lastName = _acquirerPE.Name?.LastName,
                                                    firstName = _acquirerPE.Name?.FirstName,
                                                    middleName = _acquirerPE.Name?.MiddleName,
                                                    birthDate = _acquirerPE.BirthDatePlace?.BirthDate?.ToDate(),
                                                    birthPlace = _acquirerPE.BirthDatePlace?.BirthPlace,
                                                    TaxNum_group = [new TaxNumGroupType() { taxNum = _acquirerPE?.IndividualTaxpayerNumber ?? _acquirerPE?.ForeignTaxpayerNumber, taxCode = _acquirerPE?.IndividualTaxpayerNumber is null ? "2" : "1" }],
                                                    socialNum = _acquirerPE?.PensionNumber,
                                                    docCode = _acquirerPE?.IdentificationDocument?.DocTypeID,
                                                    docOtherName = _acquirerPE?.IdentificationDocument?.DocOtherName,
                                                    docSeries = _acquirerPE?.IdentificationDocument?.DocSer,
                                                    docNum = _acquirerPE?.IdentificationDocument?.DocNum,
                                                    issueDate = _acquirerPE?.IdentificationDocument?.DocDate?.ToDate(),
                                                    docIssuer = _acquirerPE?.IdentificationDocument?.DocDelivInstName,
                                                    deptCode = _acquirerPE?.IdentificationDocument?.DocDelivInstCode,
                                                    date = _acquirerPE?.AcquireDate?.ToDate(),
                                                }
                                                : null,
                                            PrevOrgAcquirer = null,
                                            PrevPersonAcquirer = null
                                        }],
                                        ServiceOrg = _serviceOrg is not null ?
                                            new ServiceOrgType()
                                            {
                                                actualityDate = item.CreditDeal?.FirstOrDefault()?.ActualityDate?.ToDate(),
                                                regRusExist_0 = (_serviceOrg?.RegisteredInRF ?? "100").Equals("0") ? string.Empty : null,
                                                regRusExist_1 = (_serviceOrg?.RegisteredInRF ?? "100").Equals("1") ? string.Empty : null,
                                                fullName = _serviceOrg?.Name?.FullName,
                                                shortName = _serviceOrg?.Name?.ShortName,
                                                otherName = _serviceOrg?.Name?.OtherName,
                                                regNum = _legal?.PSRN ?? _legal?.ForeignRegNumber,
                                                TaxNum_group = [ new TaxNumGroupType 
                                                    { 
                                                        taxNum = _serviceOrg?.IndividualTaxpayerNumber ?? _serviceOrg?.ForeignTaxpayerNumber, 
                                                        taxCode = _serviceOrg?.IndividualTaxpayerNumber is null ? "2" : "1" }],
                                                date = _serviceOrg?.ContractStartDate?.ToDate(),
                                                endDate = _serviceOrg?.ContractExpirationDate?.ToDate(),
                                                issuerName = _serviceOrg?.IssuerName,
                                                issuerRegNum = _serviceOrg?.IndividualTaxpayerNumber ?? _serviceOrg?.ForeignRegNumber
                                            } : null,

                                        Accounting = item.ObligationAccountingInfo.Select(item =>
                                            new AccountingType()
                                            {
                                                actualityDate = item.ActualityDate?.ToDate(),
                                                exist_0 = (item.ObligationAccounting ?? "100").Equals("0") ? string.Empty : null,
                                                exist_1 = (item.ObligationAccounting ?? "100").Equals("1") ? string.Empty : null,
                                                sum = item.ObligationSumOffBalance,
                                                minInterest = item.InterestRate,
                                                supportExist_0 = (item.StateSupport ?? "100").Equals("0") ? string.Empty : null,
                                                supportExist_1 = (item.StateSupport ?? "100").Equals("1") ? string.Empty : null,
                                                supportInfo = item.StateSupportProgram
                                            }).ToList()
                                    }
                        };
                    }).ToList(),

                    Collection = _mainPart.DebtCollectionRecord?.Select(item =>
                        new CollectionType()
                        {
                            actualityDate = item.ActualityDate?.ToDate(),
                            ownerId = item.OwnerID,
                            code = item.DebtCode,
                            courtName = item.CourtName,
                            actNum = item.JudgementNum,
                            actDate = item.JudgementDate?.ToDate(),
                            //actResolution = item.JudgementOperativePart,
                            actResolutionOld = item.JudgementOperativePart,
                            execDocNum = item.ExecutiveDocumentNum,
                            endDate = item.TerminationDate?.ToDate(),
                            onceSum = (item.PaymentFrequencyCode?.Equals("7") ?? false) ? item.OnetimeCollectionSum : null,
                            periodSum = !(item.PaymentFrequencyCode?.Equals("7") ?? false) ? item.PeriodicCollectionSum : null,
                            totalSum = item.CollectedSum,
                            calcDate = item.CalculationDate?.ToDate(),
                            freqCode = item.PaymentFrequencyCode,
                            currency = item.DebtCollectionCurrency
                        }).ToList(),

                };

            _response.InformationalPart = _infoPart is null ? null :
                new InformationalPartType()
                {
                    Application = _infoPart.CreditApplication.Select(item =>
                    new ApplicationType()
                    {
                        actualityDate = item.ActualityDate?.ToDate(),
                        applicationCode = item.CreditApplicationMethodType,
                        applicationDate = item.CreditApplicationDate?.ToDate(),
                        approvalEndDate = item.CreditApplicationConsiderationDate?.ToDate(),
                        currency = item.CreditApplicationCurrency,
                        //loanSum = ,
                        num = item.CreditApplicationNum,
                        ownerId = item.OwnerID,
                        purposeCode = string.IsNullOrEmpty(item.CreditPurposeCode) ? null : [item.CreditPurposeCode ?? string.Empty],
                        role = item.ParticipationCode,
                        sourceCode = item.SourceCode,
                        stageCode = item.CreditApplicationConsiderationStatus,
                        stageDate = item.CreditApplicationConsiderationStatusDate?.ToDate(),
                        stageEndDate = item.CreditApplicationExpirationDate?.ToDate(),
                        sum = item.CreditApplicationSum,
                        uid = item.CreditApplicationUid,
                        wayCode = item.WayCode,
                        Reject = item.CreditRefusal is null
                        ? null
                        : new() { rejectDate = item.CreditRefusal?.RefuseDate?.ToDate(), rejectCode = item.CreditRefusal!.RefuseReasonCode }
                    }).ToList(),

                    Participation = _infoPart.CreditParticipation?.Select(item =>
                    new ParticipationType()
                    {
                        acquirerId = item.AcquirerID,
                        actualityDate = item.ActualityDate?.ToDate(),
                        fundDate = item.TransferOfFundingDate?.ToDate(),
                        kindCode = item.CreditTypeCode,
                        overdueExist_0 = item.OverdueMore90Days?.Equals(0) ?? true ? string.Empty : null,
                        overdueExist_1 = item.OverdueMore90Days?.Equals(1) ?? false ? string.Empty : null,
                        stopExist_0 = item.ObligationTerminated?.Equals(0) ?? true ? string.Empty : null,
                        stopExist_1 = item.ObligationTerminated?.Equals(1) ?? false ? string.Empty : null,
                        uid = item.CreditContractUID,
                        ownerId = item.OwnerID,
                        role = item.ParticipationCode
                    }).ToList()
                };

            _response.AdditionalPart = _additionalPart is not null
                ?
                new AdditionalPartType()
                {
                    OrgSource =
                        _additionalPart?.Sources?.SourceLegalEntity?.Select(_legal =>
                        new OrgSourceType()
                        {
                            ownerId = _legal.ID,
                            code = _legal?.Title?.LegalEntityCode,
                            regRusExist_0 = (_legal?.RegisteredInRF ?? "100").Equals("0") ? string.Empty : null,
                            regRusExist_1 = (_legal?.RegisteredInRF ?? "100").Equals("1") ? string.Empty : null,
                            fullName = _legal?.Title?.Name?.FullName,
                            shortName = _legal?.Title?.Name?.ShortName,
                            otherName = _legal?.Title?.Name?.OtherName,
                            lei = _legal?.LEI,
                            sourceDateStart = _legal?.SourceCreationDate?.ToDate(),
                            regNum = _legal?.Title?.PrimaryStateRegistrationNumber ?? _legal?.Title?.ForeignRegNumber,
                            TaxNum_group = [new TaxNumGroupType() { taxNum = _legal?.Title?.IndividualTaxpayerNumber ?? _legal?.Title?.ForeignID, taxCode = _legal?.Title?.IndividualTaxpayerNumber is null ? "2" : "1" }],
                            beginDateSourceBankruptcy = _legal?.BankruptcyDate?.ToDate(),
                            endDateSourceBankruptcy = _legal?.BankruptcyProceedingsTerminationDate?.ToDate(),
                            beginDateSourceLiquidation = _legal?.LiquidationStartDate?.ToDate(),
                            endDateSourceLiquidation = _legal?.LiquidationTerminationDate?.ToDate()
                        })?.ToList(),
                    //ArbitrationManagerSource = new(),
                    //PersonSource = new(),
                    RequestInfo = (_additionalPart?.ObligationInfoRequests?.Select(item =>
                        new RequestInfo()
                        {
                            requestKindCode = _references.Reference_132.FirstOrDefault(_value => _value.Value.Equals(item.CodeRequestedInfo)).Key ?? item.CodeRequestedInfo,
                            responseDate = item.InfoProvisionDate?.ToDate(),
                            requestDate = item.RequestDate?.ToDate(),
                            requestGoal_group = [new RequestGoalGroupType() { requestGoalCode = item.RequestPurposeCode, /*requestOtherGoal = item.*/}],
                            requestSum = !item.ObligationSum.Equals("-") ? item.ObligationSum : null,
                            requestCurrency = item.ObligationCurrency,
                            monitoringChangingFact_0 = string.Empty,
                            OrgCustomer =
                            new()
                            {
                                customerId = item.OwnerId,
                                regRusExist_1 = string.Empty,
                                code = item.UserCode,
                                fullName = item.FullName,
                                shortName = item.ShortName,
                                regNum = item.Psrn,
                                TaxNum_group = [new TaxNumGroupType() { taxCode = "1", taxNum = item.Itn }]
                            }
                        })?.ToList() ?? [])
                        .Union(_additionalPart?.ObligationInfoRequestsIE?.Select(item =>
                        new RequestInfo()
                        {
                            requestKindCode = item.CodeRequestedInfo,
                            responseDate = item.InfoProvisionDate?.ToDate(),
                            requestDate = item.RequestDate?.ToDate(),
                            requestGoal_group = [new RequestGoalGroupType() { requestGoalCode = item.RequestPurposeCode, /*requestOtherGoal = item.*/}],
                            requestSum = item.ObligationSum,
                            requestCurrency = item.ObligationCurrency,
                            monitoringChangingFact_0 = string.Empty,
                            PersonCustomer =
                            new()
                            {
                                lastName = item.Surname,
                                firstName = item.Name,
                                middleName = item.Patronymic,
                                birthDate = item.BirthDate?.ToDate(),
                                birthPlace = item.BirthPlace,
                                regNum = item.Psrn,
                                TaxNum_group = [new TaxNumGroupType() { taxCode = "1", taxNum = item.Itn }],
                                socialNum = item.Snils,
                                docCode = item.DCode,
                                docSeries = item.DSeries,
                                docNum = item.DNumber,
                                issueDate = item.DIssueDate?.ToDate(),
                                docIssuer = item.DAuthority
                            }
                        }).ToList() ?? []).ToList()

                } : null;

            _response.SourcesInfo = report?.ReportSummary?.SourceTypes?.Count > 0 ?
                    new SourcesInfoTypeSource()
                    {
                        Source = report?.ReportSummary?.SourceTypes.Select(item =>
                    new Source()
                    {
                        ownerId = item.OwnerID,
                        ownership = item.Ownership,
                        sourceCode = item.SourceTypeID
                    }).ToList()
                    } : null;

            return XDocument.Parse(await _xmlSerializer.SerializeAsync(_response));
        }

        public async Task<XDocument> Transform_v7_to_v6(ReportLast report)
        {
            ReportOld _response = new() { TitlePart = new() };

            var pi = (report.TitlePart?.FL_TitlePart?.FL_Birth?.Where(tax => tax.birthPlace is not null)?.Select(tax => new { tax.creationDate, tax.actualityDate, tax.ownerId }) ?? [])
                                .Union(report.TitlePart?.FL_TitlePart?.FL_Social?.Select(tax => new { tax.creationDate, tax.actualityDate, tax.ownerId }) ?? [])
                                .Union(report.TitlePart?.FL_TitlePart?.FL_Tax?.Select(tax => new { tax.creationDate, tax.actualityDate, tax.ownerId }) ?? [])?.ToList();

            _response.TitlePart = report.TitlePart?.FL_TitlePart is not null
                ?
                new tTitlePart()
                {
                    Item = new tTitlePartNaturalPersonSubject()
                    {
                        Title = report.TitlePart?.FL_TitlePart?.FL_Name?.Join(report.TitlePart?.FL_TitlePart?.FL_Birth ?? [], n => new { n.ownerId }, b => new { b.ownerId }, (n, b) =>
                                new tPersonTitle()
                                {
                                    LastName = n.lastName,
                                    FirstName = n.firstName,
                                    MiddleName = n.middleName,
                                    isOldName = false,
                                    DateOfDocWChangedName = null,
                                    BirthDate = b.birthDate?.ToRussianDate(),
                                    ActualityDate = n.actualityDate?.ToRussianDate(),
                                    CreationDate = n.creationDate?.ToRussianDate(),
                                    OwnerID = n.ownerId
                                })?.Union(report.TitlePart?.FL_TitlePart?.FL_PrevName?.Join(report.TitlePart?.FL_TitlePart?.FL_Birth ?? [], n => new { n.ownerId }, b => new { b.ownerId }, (n, b) =>
                                new tPersonTitle()
                                {
                                    LastName = n.lastName,
                                    FirstName = n.firstName,
                                    MiddleName = n.middleName,
                                    isOldName = true,
                                    DateOfDocWChangedName = n.date?.ToRussianDate(),
                                    BirthDate = b.birthDate?.ToRussianDate(),
                                    ActualityDate = n.actualityDate?.ToRussianDate(),
                                    CreationDate = n.creationDate?.ToRussianDate(),
                                    OwnerID = n.ownerId
                                }) ?? [])?.OrderByDescending(item => DateTime.Parse(item?.ActualityDate))?
                                .DistinctBy(tp =>
                                    new
                                    {
                                        tp.OwnerID,
                                        tp.CreationDate,
                                        tp.ActualityDate,
                                        tp.BirthDate,
                                        tp.isOldName,
                                        tp.DateOfDocWChangedName,
                                        tp.LastName
                                    }).ToList() ?? [],

                        PersonalInformation =
                                (report.TitlePart?.FL_TitlePart?.FL_Birth?.Where(_birth => _birth.birthDate is not null) ?? [])
                                .LeftOuterJoin(
                                    report.TitlePart?.FL_TitlePart?.FL_Social ?? [],
                                    _birth => new { _birth.actualityDate, _birth.ownerId },
                                    _social => new { _social.actualityDate, _social.ownerId },
                                    (_birth, _social) => new { _birth, _social })?
                                .LeftOuterJoin(
                                    report.TitlePart?.FL_TitlePart?.FL_Tax ?? [],
                                    _item => new { _item._birth.actualityDate, _item._birth.ownerId },
                                    _tax => new { _tax.actualityDate, _tax.ownerId },
                                    (_item, _tax) => new { _item._birth, _item._social, _tax })?
                                .Select(pi =>
                                {
                                    return
                                      new tPersonalInformation()
                                      {
                                          IndividualTaxpayerNumber = pi._tax is null ? null : pi._tax?.TaxNum_group?.Count == 0 ? null : pi._tax?.TaxNum_group?.FirstOrDefault()?.taxCode?.Equals("1") ?? false ? pi._tax.TaxNum_group?.FirstOrDefault()?.taxNum : null,
                                          ForeignRegNumber = pi._tax is null ? null : pi._tax?.TaxNum_group?.Count == 0 ? null : pi._tax?.TaxNum_group?.FirstOrDefault()?.taxCode?.Equals("2") ?? false ? pi._tax.TaxNum_group?.FirstOrDefault()?.taxNum : null,
                                          SpecialTaxMode = pi._tax?.specialMode_0 is not null ? "0" : pi._tax?.specialMode_1 is not null ? "1" : null,
                                          PSRN = pi._tax?.regNum,
                                          PensionNumber = pi._social?.socialNum,
                                          BirthPlace = pi._birth?.birthPlace,
                                          BirthCountryCode = pi._birth?.countryCode,
                                          ActualityDate = pi._birth?.actualityDate?.ToRussianDate(),
                                          CreationDate = pi._birth?.creationDate?.ToRussianDate(),
                                          OwnerID = pi._birth?.ownerId
                                      };
                                })?
                                .Where(pi => pi.PSRN is not null || pi.PensionNumber is not null ||
                                    pi.IndividualTaxpayerNumber is not null || pi.BirthCountryCode is not null ||
                                    pi.BirthCountryName is not null || pi.BirthPlace is not null ||
                                    pi.ForeignRegNumber is not null || pi.ForeignRegNumber is not null ||
                                    pi.ForeignTaxpayerNumber is not null || pi.SpecialTaxMode is not null)
                                .DistinctBy(pi => new
                                {
                                    pi.PensionNumber,
                                    pi.SpecialTaxMode,
                                    pi.PSRN,
                                    pi.IndividualTaxpayerNumber,
                                    pi.ActualityDate,
                                    pi.CreationDate,
                                    pi.BirthPlace,
                                    pi.BirthCountryCode,
                                    pi.BirthCountryName,
                                    pi.ForeignRegNumber,
                                    pi.ForeignTaxpayerNumber,
                                    pi.OwnerID,
                                })?.OrderByDescending(item => DateTime.Parse(item.ActualityDate!))?.ToList() ?? [],

                        IdentificationDocument = report.TitlePart?.FL_TitlePart?.FL_Doc?.Select(doc =>
                                new tNaturalPersonIdentificationDocumentInfo()
                                {
                                    DocTypeID = doc.docCode,
                                    DocSer = doc.docSeries,
                                    DocNum = doc.docNum,
                                    DocDate = doc.issueDate?.ToRussianDate(),
                                    DocDelivInstName = doc.docIssuer,
                                    DocDelivInstCode = doc.deptCode,
                                    isOldDocument = false,
                                    DocEndDate = doc.endDate?.ToRussianDate(),
                                    DocCountryCode = doc.countryCode,
                                    DocOtherCountryName = doc.docOtherName,
                                    ActualityDate = doc.actualityDate?.ToRussianDate(),
                                    CreationDate = doc.creationDate?.ToRussianDate(),
                                    DocTypeText = _references.GetNewDocumentName(doc.docCode!),
                                    OwnerID = doc.ownerId
                                })?.Union(report.TitlePart?.FL_TitlePart?.FL_PrevDoc?.Select(doc =>
                                new tNaturalPersonIdentificationDocumentInfo()
                                {
                                    DocTypeID = doc.docCode,
                                    DocSer = doc.docSeries,
                                    DocNum = doc.docNum,
                                    DocDate = doc.issueDate?.ToRussianDate(),
                                    DocDelivInstName = doc.docIssuer,
                                    DocDelivInstCode = doc.deptCode,
                                    isOldDocument = true,
                                    DocEndDate = doc.endDate?.ToRussianDate(),
                                    DocCountryCode = doc.countryCode,
                                    DocOtherCountryName = doc.docOtherName,
                                    ActualityDate = doc.actualityDate?.ToRussianDate(),
                                    CreationDate = doc.creationDate?.ToRussianDate(),
                                    DocTypeText = _references.GetNewDocumentName(doc.docCode),
                                    OwnerID = doc.ownerId
                                }) ?? [])?.OrderByDescending(item => DateTime.Parse(item.DocDate ?? item.ActualityDate))?.ToList() ?? [],

                    }
                }
                : new tTitlePart()
                {
                    Item = new tTitlePartLegalPersonSubject()
                    {
                        Title = report.TitlePart?.UL_TitlePart?.UL_Name?
                                .LeftOuterJoin(report.TitlePart?.UL_TitlePart?.UL_Tax ?? [], tp => new { tp.actualityDate, tp.creationDate, tp.ownerId }, tax => new { tax.actualityDate, tax.creationDate, tax.ownerId }, (tp, tax) => new { tp, tax })
                                .LeftOuterJoin(report.TitlePart?.UL_TitlePart?.UL_Reg ?? [], tp => new { tp.tp.actualityDate, tp.tp.creationDate, tp.tp.ownerId }, tax => new { tax.actualityDate, tax.creationDate, tax.ownerId }, (tp, tax) => new { tp, tax })
                                .Select(item =>
                        new tLegalTitleExt
                        {
                            ActualityDate = item.tp.tp.actualityDate?.ToRussianDate(),
                            OwnerID = item.tp.tp.ownerId,
                            CreationDate = item.tp.tp.creationDate?.ToRussianDate(),

                            Name = new()
                            {
                                FullName = item.tp.tp.fullName,
                                ShortName = item.tp.tp.shortName,
                                OtherName = item.tp.tp.otherName?.FirstOrDefault()
                            },
                            IndividualTaxpayerNumber = (item.tp.tax?.TaxNum_group?.taxCode?.Equals("1") ?? false) ? item.tp.tax.TaxNum_group.taxNum : null,
                            ForeignID = (item.tp.tax?.TaxNum_group?.taxCode?.Equals("2") ?? false) ? item.tp.tax.TaxNum_group.taxNum : null,
                            PrimaryStateRegistrationNumber = item.tax?.regNum,
                            LEI = item.tax?.lei
                        })?.ToList() ?? [],

                        RestructuredTitle = report.TitlePart?.UL_TitlePart?.UL_Reorg?.Select(item =>
                            new tTitlePartLegalPersonSubjectRestructuredTitle()
                            {
                                ActualityDate = item.actualityDate?.ToRussianDate(),
                                CreationDate = item.creationDate?.ToRussianDate(),
                                OwnerID = item.ownerId,
                                Name = new()
                                {
                                    FullName = item.fullName,
                                    ShortName = item.shortName,
                                },
                                PrimaryStateRegistrationNumber = item.regNum

                            })?.ToList() ?? [],

                        AddressInfo = report.TitlePart?.UL_TitlePart?.UL_Address?.Where(item => item.countryCode is not null)?.Select(item =>
                          new tLegalAddressInfo()
                          {
                              ActualityDate = item.actualityDate?.ToRussianDate(),
                              CreationDate = item.creationDate?.ToRussianDate(),
                              OwnerID = item.ownerId,
                              Address = new()
                              {
                                  CountryCode = item.countryCode,
                                  AnotherCountryName = item.countryOther,
                                  FiasNum = item.regStateNum,
                                  LocalityCode = item.locationCode,
                                  OtherLocalityName = item.locationOther,
                                  Street = item.street,
                                  HouseNum = item.house,
                                  Ownership = item.estate,
                                  Housing = item.block,
                                  Building = item.build,
                                  FlatNum = item.apart
                              }
                          })?.ToList() ?? [],

                        AddressOld = report.TitlePart?.UL_TitlePart?.UL_AddressOld?.Select(item =>
                          new tAddressInfoOld()
                          {
                              ActualityDate = item.actualityDate?.ToRussianDate(),
                              CreationDate = item.creationDate?.ToRussianDate(),
                              OwnerID = item.ownerId,
                              Caption = [new() { ID = item.addressCode }],
                              AddressString = item.address
                          })?.ToList() ?? [],


                        Phone = report.TitlePart?.UL_TitlePart?.UL_Address?.SelectMany(item => item.Phone_group ?? [], (a, p) => new { a, p })?.Select(phone =>
                            new tPhoneInfo()
                            {
                                ActualityDate = phone.a.actualityDate?.ToRussianDate(),
                                CreationDate = phone.a.creationDate?.ToRussianDate(),
                                OwnerID = phone.a.ownerId,
                                ID = "10",
                                Text = phone.p?.phoneComment,
                                Number = phone.p?.phone
                            })?.DistinctBy(item => new
                            {
                                item.ActualityDate,
                                item.CreationDate,
                                item.OwnerID,
                                item.ID,
                                item.Number
                            }).ToList() ?? [],

                        EMail = report.TitlePart?.UL_TitlePart?.UL_Address?.SelectMany(item => item.email ?? [], (a, p) => new { a.ownerId, p })?.Select(email =>
                            new tEMail()
                            {
                                OwnerID = email.ownerId,
                                address = email.p
                            })?.DistinctBy(item => new
                            {
                                item.address,
                                item.OwnerID
                            })?.ToList() ?? [],


                    }
                };

            _response.MainPart = report.MainPart is not null
                ?
                new()
                {
                    AddressInfo = (report.MainPart.AddrReg?.Select(item =>
                        new tAddressInfo()
                        {
                            ActualityDate = item.actualityDate?.ToRussianDate(),
                            RegAddressCode = item.code,
                            CreationDate = item.creationDate?.ToRussianDate(),
                            RegDate = item.date?.ToRussianDate(),
                            RegAuthorityName = item.dept,
                            RegAuthorityCode = item.deptCode,
                            OwnerID = item.ownerId,
                            IsActualAddress = "0",
                            Address = new()
                            {
                                FlatNum = item.apart,
                                CountryCode = item.countryCode,
                                AnotherCountryName = item.countryOther,
                                Housing = item.block,
                                Building = item.build,
                                Ownership = item.estate,
                                HouseNum = item.house,
                                LocalityCode = item.locationCode,
                                OtherLocalityName = item.locationOther,
                                PostCode = item.postCode,
                                FiasNum = item.regStateNum,
                                Street = item.street
                            }
                        })?.ToList() ?? []).Union(report.MainPart.AddrFact?.Select(item =>
                        new tAddressInfo()
                        {
                            ActualityDate = item.actualityDate?.ToRussianDate(),
                            CreationDate = item.creationDate?.ToRussianDate(),
                            OwnerID = item.ownerId,
                            IsActualAddress = "1",
                            Address = new()
                            {
                                FlatNum = item.apart,
                                CountryCode = item.countryCode,
                                AnotherCountryName = item.countryOther,
                                Housing = item.block,
                                Building = item.build,
                                Ownership = item.estate,
                                HouseNum = item.house,
                                LocalityCode = item.locationCode,
                                OtherLocalityName = item.locationOther,
                                PostCode = item.postCode,
                                FiasNum = item.regStateNum,
                                Street = item.street
                            }
                        })?.ToList() ?? []).ToList(),

                    AddressOld = report.MainPart.AddrOld?.Select(addr =>
                        new tAddressInfoOld()
                        {
                            ActualityDate = addr.actualityDate?.ToRussianDate(),
                            AddressString = addr.address,
                            OwnerID = addr.ownerId,
                            CreationDate = addr.creationDate?.ToRussianDate(),
                            Caption = [new() { ID = addr.addressCode }]
                        })?.ToList() ?? [],

                    EMail = report.MainPart.Contact?.SelectMany(item => item.email ?? [], (c, e) => new { c.ownerId, e })?.Select(item =>
                        new tEMail()
                        {
                            address = item.e,
                            OwnerID = item.ownerId
                        })?.DistinctBy(item => new { item.address, item.OwnerID })?.ToList() ?? [],

                    Phone = report.MainPart.Contact?.SelectMany(item => item.Phone_group ?? [], (c, phone) => new { actualityDate = c.actualityDate?.ToRussianDate(), creationDate = c.creationDate?.ToRussianDate(), c.ownerId, phone })?.Select(item =>
                            new tPhoneInfo()
                            {
                                ActualityDate = item.actualityDate?.ToRussianDate(),
                                CreationDate = item.creationDate?.ToRussianDate(),
                                Number = item.phone.phone,
                                ID = "10",//item.phone.phoneComment,
                                Text = item.phone.phoneComment,
                                OwnerID = item.ownerId
                            })?.DistinctBy(item => new { item.ActualityDate, item.CreationDate, item.Number, item.ID, item.Text, item.OwnerID })?.ToList() ?? [],

                    IndividualEntrepreneur = report.MainPart.IndividualEntrepreneur?.Select(item =>
                        new tIndividualEntrepreneurInfo()
                        {
                            PSRN = item.regNum,
                            RegDate = item.date?.ToRussianDate(),
                            ActualityDate = item.actualityDate?.ToRussianDate(),
                            CreationDate = item.creationDate?.ToRussianDate(),
                            OwnerID = item.ownerId
                        }
                    )?.ToList() ?? [],

                    Incapacity = report.MainPart.Capacity?.Select(item =>
                        new tMainPartIncapacity()
                        {
                            ActualityDate = item.actualityDate?.ToRussianDate(),
                            CreationDate = item.creationDate?.ToRussianDate(),
                            OwnerID = item.ownerId,
                            Status = item.code,
                            IncapacityCourtInfo = item.Incapacity_group is not null && item.Incapacity_group?.incapacityDate is not null ? [
                                new()
                                {
                                    CourtData = new()
                                    {
                                        Name = item.Incapacity_group?.incapacityCourtName,
                                        CaseId = item.Incapacity_group?.incapacityDecisionNum,
                                        CourtDate = !string.IsNullOrEmpty(item.Incapacity_group?.incapacityDate) ?
                                        [new() { Date = item.Incapacity_group?.incapacityDate?.ToRussianDate() }] : []
                                    }
                                }] : item.LegalCapacity_group is not null && item.LegalCapacity_group?.legalCapacityDate is not null ? [
                                new()
                                {
                                    CourtData = new()
                                    {
                                        Name = item.LegalCapacity_group?.legalCapacityCourtName,
                                        CaseId = item.LegalCapacity_group?.legalCapacityDecisionNum,
                                        CourtDate = !string.IsNullOrEmpty(item.LegalCapacity_group?.legalCapacityDate) ?
                                        [new() { Date = item.LegalCapacity_group?.legalCapacityDate?.ToRussianDate() }] : []
                                    }
                                }] : []
                        }
                    )?.ToList() ?? [],

                    Bankruptcy = report.MainPart.Bankruptcy?.SelectMany(item => item.Date_group ?? [], (_bank, _date) => new { _bank, _date }).Select(_group =>
                        new tMainPartBankruptcy()
                        {
                            ActualityDate = _group?._bank?.actualityDate?.ToRussianDate(),
                            OwnerID = _group?._bank?.ownerId,
                            CreationDate = _group?._bank?.creationDate?.ToRussianDate(),
                            IllegalActions = _group?._bank.illegalActExist_0 is not null ? "0" : _group?._bank.illegalActExist_1 is not null ? "1" : null,
                            FictitiousBankruptcy = _group?._bank.fakeActExist_0 is not null ? "0" : _group?._bank.fakeActExist_1 is not null ? "1" : null,
                            IllegalActionsDate = _group?._bank?.illegalActDate?.ToRussianDate(),
                            FictitiousBankruptcyDate = _group?._bank?.fakeActDate?.ToRussianDate(),
                            AdditionalInfo = _group?._bank?.info,
                            CaseDate = _group?._date?.date?.ToRussianDate(),
                            StageCode = _group?._date?.stage,
                            PublicationLink = _group?._date?.link
                        })?.DistinctBy(item => new
                        {
                            item.ActualityDate,
                            item.OwnerID,
                            item.CreationDate,
                            item.IllegalActions,
                            item.FictitiousBankruptcy,
                            item.IllegalActionsDate,
                            item.FictitiousBankruptcyDate,
                            item.AdditionalInfo,
                            item.CaseDate,
                            item.StageCode,
                            item.PublicationLink
                        })?.ToList() ?? [],

                    CompletionOfSettlements = report.MainPart.BankruptcyEnd?.Select(item =>
                        new tMainPartCompletionOfSettlements()
                        {
                            ActualityDate = item.actualityDate?.ToRussianDate(),
                            CreationDate = item.creationDate?.ToRussianDate(),
                            OwnerID = item.ownerId,
                            CompletionOfSettlementsDate = item.completionDate?.ToRussianDate(),
                            ObligationsRestorationDate = item.resumeDate?.ToRussianDate(),
                            ObligationsExcemptionDate = item.settlementDate?.ToRussianDate(),
                            ObligationsExcemptionFlag = item.settlementExist_0 is not null ? "0" : item.settlementExist_1 is not null ? "1" : null,
                        }
                    )?.ToList() ?? [],

                    DebtCollectionRecord = report.MainPart.Collection?.Select(item =>
                        new tMainPartDebtCollectionRecord
                        {
                            ActualityDate = item.actualityDate?.ToRussianDate(),
                            OwnerID = item.ownerId,
                            DebtCode = item.code,
                            CourtName = item.courtName,
                            JudgementNum = item.actNum,
                            JudgementDate = item.actDate?.ToRussianDate(),
                            JudgementOperativePart = item.actResolutionOld,
                            ExecutiveDocumentNum = item.execDocNum,
                            TerminationDate = item.endDate?.ToRussianDate(),
                            OnetimeCollectionSum = item.onceSum,
                            PeriodicCollectionSum = item.periodSum,
                            CollectedSum = item.totalSum,
                            CalculationDate = item.calcDate?.ToRussianDate(),
                            PaymentFrequencyCode = item.freqCode,
                            DebtCollectionCurrency = item.currency
                        }
                    ).ToList() ?? [],

                    CreditContractRecord = report.MainPart.CreditRecord?.Select(item =>
                    {

                        return
                            new tMainPartCreditContractRecord
                            {
                                AcquirerID = item.acquirerId,
                                OwnerID = item.ownerId,
                                ServiceOrganizationID = item.serviceOrganizationId,
                                LastUpdateInfoDate = item.lastUpdateInfoDate?.ToRussianDate(),
                                NumberOfJointDebtors = item.JointDebtors?.num,
                                CreditContractNum = item.DealUid?.num,
                                CreditContractUID = item.DealUid?.uid,


                                CreditDeal = item.Deal?.Select(_item =>
                                    new tCreditDeal
                                    {
                                        ActualityDate = _item.actualityDate?.ToRussianDate(),
                                        OpenDate = item.DealUid?.openDate?.ToRussianDate(),
                                        ParticipationCode = _item.role,
                                        DealTypeCode = _item.code,
                                        CreditTypeCode = _item.kindCode,
                                        PurposeCode = _item.purposeCode,
                                        ConsumerCredit = _item.consumerExist_0 is not null ? "0" : _item.consumerExist_1 is not null ? "1" : null,
                                        PaymentCard = _item.cardExist_0 is not null ? "0" : _item.cardExist_1 is not null ? "1" : null,
                                        ContractNovation = _item.novationExist_0 is not null ? "0" : _item.novationExist_1 is not null ? "1" : null,
                                        MonetaryObligationOfTheSource = _item.monetarySourceExist_0 is not null ? "0" : _item.monetarySourceExist_1 is not null ? "1" : null,
                                        EstimatedCloseDate = _item.endDate?.ToRussianDate(),
                                        CreditorType = _item.creditorCode,
                                        GettingPartialRights = _item.partialExist_0 is not null ? "0" : _item.partialExist_1 is not null ? "1" : null,
                                        PartialRightsTransferedUid = _item.transferUid,
                                        CreditLine = _item.creditLineExist_0 is not null ? "0" : _item.creditLineExist_1 is not null ? "1" : null,
                                        CreditLineType = _item.creditLineCode,
                                        FloatingInterestRate = _item.floatRateExist_0 is not null ? "0" : _item.floatRateExist_1 is not null ? "1" : null,
                                        PartialRightsTransfered = _item.partialTransferExist_0 is not null ? "0" : _item.partialTransferExist_1 is not null ? "1" : null,
                                        ObligationDate = _item.startDate?.ToRussianDate(),
                                        MonetaryObligationOfTheSubject = _item.monetarySubjectExist_0 is not null ? "0" : _item.monetarySubjectExist_1 is not null ? "1" : null,
                                    })?.ToList() ?? [],

                                CreditSum = item.Amount?.Select(amount =>
                                {
                                    var _info = item.AmountInfo?.Where(info => info.actualityDate!.ToRussianDate().Equals(amount.actualityDate!.ToRussianDate()))?.FirstOrDefault();

                                    return new tCreditSum()
                                    {
                                        ActualityDate = amount.actualityDate?.ToRussianDate(),
                                        CalculationDate = amount.calcDate?.ToRussianDate(),
                                        ContractTotal = amount.sum,
                                        Currency = amount.currency,
                                        AmountOfSecuredObligation = _info?.securitySum,
                                        SecuredObligationCurrency = _info?.securityCurrency,
                                        SecuredObligationType = _info?.securityTypeCode,
                                        SecuredObligationUid = _info?.securityUid,

                                    };
                                })?.ToList() ?? [],

                                PaymentConditions = item.PaymentTerms?.Select(item =>
                                    new tPaymentConditions()
                                    {
                                        ActualityDate = item.actualityDate?.ToRussianDate(),
                                        NextPrincipalPaymentSum = item.mainPaySum,
                                        NextPrincipalPaymentDate = item.mainPayDate?.ToRussianDate(),
                                        NextInterestPaymentSum = item.percentPaySum,
                                        NextInterestPaymentDate = item.percentPayDate?.ToRussianDate(),
                                        PaymentFrequencyCode = item.freqCode,
                                        MinCardPaymentSum = item.minCardPay,
                                        FreeOfChargePeriodStartDate = item.graceDate?.ToRussianDate(),
                                        FreeOfChargePeriodEndDate = item.graceEndDate?.ToRussianDate(),
                                        ExpirationInterestDate = item.percentEndDate?.ToRussianDate()
                                    })?.ToList() ?? [],

                                CreditTotalSum = item.TotalCost?.Select(item =>
                                    new tCreditTotalSum()
                                    {
                                        ActualityDate = item.actualityDate?.ToRussianDate(),
                                        ContractTotalDate = item.calcDate?.ToRussianDate(),
                                        ContractTotalAmount = item.minCost,
                                        ContractTotalPercents = item.minPercentCost
                                    })?.ToList() ?? [],

                                CreditContractChange = item.ContractChanges?.Select(item =>
                                    new tCreditContractChange()
                                    {
                                        ActualityDate = item.actualityDate?.ToRussianDate(),
                                        ChangesDate = item.changeDate?.ToRussianDate(),
                                        ChangeCode = item.code,
                                        SpecialChangeCode = item.specialCode,
                                        OtherChange = item.otherDesc,
                                        ChangesStartDate = item.startDate?.ToRussianDate(),
                                        ChangesExpirationDate = item.endDate?.ToRussianDate(),
                                        ChangesTerminationDate = item.actualEndDate?.ToRussianDate(),
                                        ChangesTerminationCode = item.endCode,
                                        CurrencyConversionRate = item.currencyRate
                                    })?.ToList() ?? [],

                                FundingTransferInfo = item.Fund?.Select(item =>
                                    new tFundingTransferInfo()
                                    {
                                        ActualityDate = item.actualityDate?.ToRussianDate(),
                                        TransferOfFundingDate = item.date?.ToRussianDate(),
                                        TrancheNumber = item.num,
                                    })?.ToList() ?? [],

                                AMP = item.MonthlyPayment?.Select(item =>
                                        new tMainPartCreditContractRecordAMP()
                                        {
                                            AMPCalculationDate = item.calcDate?.ToRussianDate(),
                                            AMPSum = item.sum,
                                        })?.ToList() ?? [],

                                ObligationSrc = item.NonMonetarySource?.Select(_item =>
                                    new tObligationSrc()
                                    {
                                        SubjectObligation = _item.item,
                                        ProvidedPropertyCode = _item.code,
                                        PropertyTransferDate = _item.date?.ToRussianDate(),
                                        ProvidedPropertyId = _item.propertyId
                                    }).ToList() ?? [],

                                ObligationSub = item.NonMonetarySubject?.Select(_item =>
                                    new tObligationSub()
                                    {
                                        SubjectObligation = _item.item,
                                        ExecutionOrderOfObligation = _item.fulfillment,
                                        ImproperExecutionOfObligation = _item.fulfillmentFailExist_0 is not null ? "0" : _item.fulfillmentFailExist_1 is not null ? "1" : null,
                                        ReceivedPropertyCode = _item.code
                                    }).ToList() ?? [],

                                Pledge = item.Collateral_group?.SelectMany(p => p.Collateral?.SumGroup ?? [], (p, s) => (p, s)).Select(_pledge =>
                                    new tPledge()
                                    {
                                        ActualityDate = _pledge.p.actualityDate?.ToRussianDate(),
                                        PledgeSubjectId = _pledge.p.propertyId,
                                        PledgeSubjectCode = _pledge.p.Collateral?.code,
                                        PledgeDate = _pledge.p.Collateral?.date?.ToRussianDate(),
                                        PledgeEstimateAmount = _pledge.s?.sum,
                                        PledgeCurrency = _pledge.s?.currency,
                                        PledgeEstimateDate = _pledge.s?.assessDate?.ToRussianDate(),
                                        PledgeSubjectCostType = _pledge.s?.priceCode,
                                        PledgeExpirationDate = _pledge.p.Collateral?.collateralEndDate?.ToRussianDate(),
                                        PledgeTerminationDate = _pledge.p.Collateral?.collateralFactEndDate?.ToRussianDate(),
                                        PledgeTerminationReason = _pledge.p.Collateral?.endReason,
                                        PledgeAllObligationsSum = _pledge.p.Collateral?.contractTotalSum,
                                        PledgeContractsNumber = _pledge.p.Collateral?.contractCount,
                                    })?.DistinctBy(item => new
                                    {
                                        item.ActualityDate,
                                        item.PledgeSubjectId,
                                        item.PledgeSubjectCode,
                                        item.PledgeDate,
                                        item.PledgeEstimateAmount,
                                        item.PledgeCurrency,
                                        item.PledgeEstimateDate,
                                        item.PledgeSubjectCostType,
                                        item.PledgeExpirationDate,
                                        item.PledgeTerminationDate,
                                        item.PledgeTerminationReason,
                                        item.PledgeAllObligationsSum,
                                        item.PledgeContractsNumber
                                    })?.ToList() ?? [],

                                PledgeInsurance = item.Collateral_group?.SelectMany(p => p.Insurance ?? [], (p, i) =>
                                    new tPledgeInsurance()
                                    {
                                        ActualityDate = p.actualityDate?.ToRussianDate(),
                                        PledgeSubjectId = p.propertyId,
                                        HasFranchise = i.franchiseExist_0 is not null ? "0" : i.franchiseExist_1 is not null ? "1" : null,
                                        PledgeInsuranceStartDate = i.startDate?.ToRussianDate(),
                                        PledgeInsuranceExpirationDate = i.insuranceEndDate?.ToRussianDate(),
                                        PledgeInsuranceTerminationDate = i.insuranceFactEndDate?.ToRussianDate(),
                                        PledgeInsuranceTerminationReason = i.endCode,
                                    })?.DistinctBy(item =>
                                    new
                                    {
                                        item.ActualityDate,
                                        item.PledgeSubjectId,
                                        item.HasFranchise,
                                        item.PledgeInsuranceStartDate,
                                        item.PledgeInsuranceExpirationDate,
                                        item.PledgeInsuranceTerminationDate,
                                        item.PledgeInsuranceTerminationReason
                                    })?.ToList() ?? [],

                                Surety = item.Warranty?.Select(s =>
                                    new tSurety()
                                    {
                                        ActualityDate = s.actualityDate?.ToRussianDate(),
                                        SuretyContractUID = s.uid,
                                        SuretyAmount = s.sum,
                                        SuretyCurrency = s.currency,
                                        SuretyContractDate = s.openDate?.ToRussianDate(),
                                        SuretyExpirationDate = s.endDate?.ToRussianDate(),
                                        SuretyTerminationDate = s.factEndDate?.ToRussianDate(),
                                        SuretyTerminationReason = s.endCode
                                    })?.ToList() ?? [],

                                IndependentGuarantee = item.Guarantee?.Select(s =>
                                    new tIndependentGuarantee()
                                    {
                                        ActualityDate = s.actualityDate?.ToRussianDate(),
                                        IndependentGuaranteeUID = s.uid,
                                        IndependentGuaranteeAmount = s.sum,
                                        IndependentGuaranteeCurrency = s.currency,
                                        IndependentGuaranteeDate = s.openDate?.ToRussianDate(),
                                        IndependentGuaranteeExpirationDate = s.endDate?.ToRussianDate(),
                                        IndependentGuaranteeTerminationDate = s.factEndDate?.ToRussianDate(),
                                        IndependentGuaranteeTerminationReason = s.endCode
                                    })?.ToList() ?? [],

                                ObligationRepayment = item.ProvisionPayment?.Select(item =>
                                    new tObligationRepayment()
                                    {
                                        ActualityDate = item.actualityDate?.ToRussianDate(),
                                        PledgeCode = item.code,
                                        Date = item.date?.ToRussianDate(),
                                        Sum = item.sum
                                    })?.ToList() ?? [],

                                PaidSumReimbursement = item.WarrantyReturn?.Select(item =>
                                new tPaidSumReimbursement
                                {
                                    ActualityDate = item.actualityDate?.ToRussianDate(),
                                    ReimbursementSum = item.sum,
                                    SumPaidByPrincipal = item.paidSum,
                                    ObedienceOfReimbursementProcedure = item.compliance_0 is not null ? "0" : item.compliance_1 is not null ? "1" : null,
                                    СalculationDate = item.calcDate?.ToRussianDate()
                                })?.ToList() ?? [],

                                ObligationTerm = item.ContractEnd?.Select(item =>
                                    new tMainPartCreditContractRecordObligationTerm()
                                    {
                                        TerminationDate = item.date?.ToRussianDate(),
                                        TerminationReasonCode = item.code,
                                    })?.ToList() ?? [],

                                Litigation = item.Court?.Select(item =>
                                        new tLitigation()
                                        {
                                            ActualityDate = item.actualityDate?.ToRussianDate(),
                                            Judgement = item.actExist_0 is not null ? "0" : item.actExist_1 is not null ? "1" : null,
                                            JudgementDate = item.date?.ToRussianDate(),
                                            JudgementNumber = item.num,
                                            JudgementOperativePart = item.info,
                                            JudgementIntoForce = item.actStartExist_0 is not null ? "0" : item.actStartExist_1 is not null ? "1" : null,
                                        })?.ToList() ?? [],

                                AMPQCB = item.AvgPayment?.Select(item =>
                                    new tAMPQCB()
                                    {
                                        AMPSum = item.sum,
                                        AMPCalculationDate = item.calcDate?.ToRussianDate(),
                                        AMPCurrency = item.currency,
                                        CreditContractUID = item.uid,
                                        QCBRegNumber = item.bureauRegNum,
                                        InfoReceivedTerminated = item.stopReceiveExist_0 is not null ? "0" : item.stopReceiveExist_1 is not null ? "1" : null,
                                    })?.ToList() ?? [],

                                SourceBankruptcy = item.SourceBankruptcy?.Select(item =>
                                    new tSourceLiquidation()
                                    {
                                        ActualityDate = item.actualityDate?.ToRussianDate(),
                                        DebtSumAtStartDate = item.debtSum,
                                        StartDate = item.startDate?.ToRussianDate(),
                                        DebtSumAtTerminationDate = item.debtEndSum,
                                        TerminationDate = item.endDate?.ToRussianDate(),
                                        DebtSumAtLastPaymentDate = item.debtLastPaySum,
                                        LastPaymentDate = item.lastPayDate?.ToRussianDate(),
                                        CreditorRightsTransfered = item.ownerChangeExist_0 is not null ? "0" : item.ownerChangeExist_1 is not null ? "1" : null,
                                        ObligationTerminated = item.obligationEndExist_0 is not null ? "0" : item.obligationEndExist_1 is not null ? "1" : null,
                                        ObligationTerminationReasonCode = item.obligationEndCode,
                                        DebtCurrency = item.currency
                                    })?.ToList() ?? [],

                                SourceLiquidation = item.SourceLiquidation?.Select(item =>
                                   new tSourceLiquidation()
                                   {
                                       ActualityDate = item.actualityDate?.ToRussianDate(),
                                       DebtSumAtStartDate = item.debtSum,
                                       StartDate = item.startDate?.ToRussianDate(),
                                       DebtSumAtTerminationDate = item.debtEndSum,
                                       TerminationDate = item.endDate?.ToRussianDate(),
                                       DebtSumAtLastPaymentDate = item.debtLastPaySum,
                                       LastPaymentDate = item.lastPayDate?.ToRussianDate(),
                                       CreditorRightsTransfered = item.ownerChangeExist_0 is not null ? "0" : item.ownerChangeExist_1 is not null ? "1" : null,
                                       ObligationTerminated = item.obligationEndExist_0 is not null ? "0" : item.obligationEndExist_1 is not null ? "1" : null,
                                       ObligationTerminationReasonCode = item.obligationEndCode,
                                       DebtCurrency = item.currency
                                   })?.ToList() ?? [],

                                ProcessingTermination = item.StopSend?.Select(item =>
                                    new tProcessingTermination()
                                    {
                                        Type = item.code,
                                        Date = item.date?.ToRussianDate()
                                    })?.ToList() ?? [],

                                ObligationAccountingInfo = item.ConfidentionalPart?.Accounting?.Select(item =>
                                    new tObligationAccountingInfo()
                                    {
                                        ObligationAccounting = item.exist_0 is not null ? "0" : item.exist_1 is not null ? "1" : null,
                                        InterestRate = item.minInterest,
                                        ObligationSumOffBalance = item.sum,
                                        StateSupport = item.supportExist_0 is not null ? "0" : item.supportExist_1 is not null ? "1" : null,
                                        StateSupportProgram = item.supportInfo,
                                        ActualityDate = item.actualityDate?.ToRussianDate()
                                    })?.ToList() ?? [],

                                CreditDebt = item.Debt_group?.Select((debt, index) =>
                                        new tCreditDebt()
                                        {
                                            PaymentId = (item.Debt_group.Count - index).ToString(),
                                            CreditDebtId = (item.Debt_group.Count - index).ToString(),
                                            CalculationByLastPayment = debt?.lastPayExist_0 is not null ? "0" : debt?.lastPayExist_1 is not null ? "1" : null,
                                            CalculationDate = debt?.calcDate?.ToRussianDate(),
                                            DebtSum = debt?.Debt?.debtSum,
                                            DebtSumPrincipal = debt?.Debt?.debtMainSum,
                                            DebtSumInterest = debt?.Debt?.debtPercentSum,
                                            DebtSumOther = debt?.Debt?.debtOtherSum,
                                            UnconfirmedGracePeriod = debt?.Debt?.graceUnconfExist_0 is not null ? "0" : debt?.Debt?.graceUnconfExist_1 is not null ? "1" : null,
                                            DebtSumOnFundingDate = item.Fund?.FirstOrDefault()?.startSum
                                        }
                                    )?.ToList() ?? [],

                                CreditUrgentDebt = item.Debt_group?.Select((debt, index) =>
                                        new tCreditUrgentDebt()
                                        {
                                            CreditDebtId = (item.Debt_group.Count - index).ToString(),
                                            CalculationByLastPayment = debt?.lastPayExist_0 is not null ? "0" : debt?.lastPayExist_1 is not null ? "1" : null,
                                            CalculationDate = debt?.calcDate?.ToRussianDate(),
                                            UrgentDebtSum = debt?.DebtDue?.debtDueSum,
                                            UrgentDebtSumPrincipal = debt?.DebtDue?.debtDueMainSum,
                                            UrgentDebtSumInterest = debt?.DebtDue?.debtDuePercentSum,
                                            UrgentDebtSumOther = debt?.DebtDue?.debtDueOtherSum,
                                            UrgentDebtDate = debt?.DebtDue?.debtDueStartDate?.ToRussianDate()
                                        }
                                    )?.ToList() ?? [],

                                CreditOverdueDebt = item.Debt_group?.Select((debt, index) =>
                                        new tCreditOverdueDebt()
                                        {
                                            CreditDebtId = (item.Debt_group.Count - index).ToString(),
                                            CalculationByLastPayment = debt?.lastPayExist_0 is not null ? "0" : debt?.lastPayExist_1 is not null ? "1" : null,
                                            CalculationDate = debt?.calcDate?.ToRussianDate(),
                                            OverdueDebtSum = debt?.DebtOverdue?.debtOverdueSum,
                                            OverdueDebtSumPrincipal = debt?.DebtOverdue?.debtOverdueMainSum,
                                            OverdueDebtSumInterest = debt?.DebtOverdue?.debtOverduePercentSum,
                                            OverdueDebtSumOther = debt?.DebtOverdue?.debtOverdueOtherSum,
                                            OverdueDebtDate = debt?.DebtOverdue?.debtOverdueStartDate?.ToRussianDate(),
                                            LastMissedPrincipalPaymentDate = debt?.DebtOverdue?.mainMissDate?.ToRussianDate(),
                                            LastMissedInterestPaymentDate = debt?.DebtOverdue?.percentMissDate?.ToRussianDate(),
                                        }
                                    )?.ToList() ?? [],

                                MakingPayment = item.Debt_group?.Select((debt, index) =>
                                        new tMakingPayment()
                                        {
                                            PaymentId = (item.Debt_group.Count - index).ToString(),
                                            LastPaymentSum = debt.Payment?.paymentSum,
                                            LastPaymentSumPrincipal = debt.Payment?.paymentMainSum,
                                            LastPaymentSumInterest = debt.Payment?.paymentPercentSum,
                                            LastPaymentSumOther = debt.Payment?.paymentOtherSum,
                                            AllPaymentsSum = debt.Payment?.totalSum,
                                            AllPaymentsSumPrincipal = debt.Payment?.totalMainSum,
                                            AllPaymentsSumInterest = debt.Payment?.totalPercentSum,
                                            AllPaymentsSumOther = debt.Payment?.totalOtherSum,
                                            LastPaymentDate = debt.Payment?.date?.ToRussianDate(),
                                            PaymentsSumObservanceCode = debt.Payment?.sizeCode,
                                            PaymentsDeadlineObservanceCode = debt.Payment?.scheduleCode,
                                            DurationOfOverdue = debt?.DebtOverdue?.missDuration
                                        }
                                    )?.ToList() ?? [],


                            };
                    }).ToList() ?? []

                }
                : null;

            _response.InformationalPart = report.InformationalPart is null ? null :
                new()
                {
                    CreditApplication = report.InformationalPart?.Application?.Select(app =>
                        new tInformationalPartCreditApplication()
                        {
                            ActualityDate = app.actualityDate?.ToRussianDate(),
                            CreditApplicationMethodType = app.applicationCode,
                            CreditApplicationDate = app.applicationDate?.ToRussianDate(),
                            CreditApplicationConsiderationDate = app.approvalEndDate?.ToRussianDate(),
                            CreditApplicationCurrency = app.currency,
                            CreditApplicationNum = app.num,
                            OwnerID = app.ownerId,
                            CreditPurposeCode = app.purposeCode?.FirstOrDefault(),
                            ParticipationCode = app.role,
                            SourceCode = app.sourceCode,
                            CreditApplicationConsiderationStatus = app.stageCode,
                            CreditApplicationConsiderationStatusDate = app.stageDate?.ToRussianDate(),
                            CreditApplicationExpirationDate = app.stageEndDate?.ToRussianDate(),
                            CreditApplicationSum = app.sum,
                            CreditApplicationUid = app.uid,
                            WayCode = app.wayCode ?? "99",
                            CreditRefusal = app.Reject is null
                        ? null
                        : new()
                        {
                            RefuseDate = app.Reject?.rejectDate?.ToRussianDate(),
                            RefuseReasonCode = app.Reject!.rejectCode ?? []
                        }
                        })?.ToList() ?? [],

                    CreditParticipation = report.InformationalPart?.Participation?.Select(app =>
                        new tInformationalPartCreditParticipation
                        {
                            AcquirerID = app.acquirerId,
                            ActualityDate = app.actualityDate?.ToRussianDate(),
                            TransferOfFundingDate = app.fundDate?.ToRussianDate(),
                            ParticipationCode = app.role,
                            //OverdueMore90Days = app.overdueExist_0 is not null ? "0" : app.overdueExist_1 is not null ? "1" : null,
                            OverdueMore90Days = app.overdueExist_1 is not null ? "1" : "0",
                            //ObligationTerminated = app.stopExist_0 is not null ? "0" : app.stopExist_1 is not null ? "1" : null,
                            ObligationTerminated = app.stopExist_1 is not null ? "1" : "0",
                            CreditContractUID = app.uid,
                            OwnerID = app.ownerId,
                            CreditTypeCode = app.kindCode,
                        })?.ToList() ?? []
                };

            _response.AdditionalPart = report.AdditionalPart is null ? null :
                new tAdditionalPart()
                {
                    Sources = new()
                    {
                        SourceLegalEntity = report.AdditionalPart?.OrgSource?.Select(_legal =>
                            new tSrcLegalEntity()
                            {
                                ID = _legal.ownerId,
                                Title = new()
                                {
                                    Name = new()
                                    {
                                        FullName = _legal?.fullName,
                                        ShortName = _legal?.shortName,
                                        OtherName = _legal?.otherName,
                                    },

                                    PrimaryStateRegistrationNumber = _legal?.regNum,
                                    IndividualTaxpayerNumber = _legal?.TaxNum_group?.FirstOrDefault()?.taxCode?.Equals("1") ?? false ? _legal?.TaxNum_group?.FirstOrDefault()?.taxNum : null,

                                },
                                SourceCode = _legal?.code,
                                RegisteredInRF = _legal?.regRusExist_0 is not null ? "0" : _legal?.regRusExist_1 is not null ? "1" : null,
                                LEI = _legal?.lei,
                                SourceCreationDate = _legal?.sourceDateStart?.ToRussianDate(),
                                BankruptcyDate = _legal?.beginDateSourceBankruptcy?.ToRussianDate(),
                                BankruptcyProceedingsTerminationDate = _legal?.endDateSourceBankruptcy?.ToRussianDate(),
                                LiquidationStartDate = _legal?.beginDateSourceLiquidation?.ToRussianDate(),
                                LiquidationTerminationDate = _legal?.endDateSourceLiquidation?.ToRussianDate()
                            }
                            ).ToList() ?? [],
                        SourceArbitrationManagerEntity = report?.AdditionalPart?.ArbitrationManagerSource?.Select(_legal =>
                        new tSrcArbitrationManagerEntity()
                        {
                            ApprovalDate = _legal.acceptDate,
                            ArbitrationManagerOrganizationAddress = _legal.sroAddress,
                            ArbitrationManagerOrganizationName = _legal.sroName,
                            ID = _legal.ownerId,
                            Name = new()
                            {
                                LastName = _legal.lastName,
                                FirstName = _legal.firstName,
                                MiddleName = _legal?.middleName,
                            },
                            BirthDatePlace = new()
                            {
                                BirthPlace = _legal.birthPlace,
                                BirthDate = _legal.birthDate
                            },
                            PensionNumber = _legal.socialNum,
                            ExpirationDate = _legal.terminationDate,
                            IndividualTaxpayerNumber = _legal.TaxNum_group?.FirstOrDefault()?.taxNum
                        }
                        ).ToList() ?? []
                    },
                    Request = report?.AdditionalPart?.RequestInfo?.Where(item => item.OrgCustomer?.customerId is not null)?.Select(item =>
                        new lRequest()
                        {
                            OwnerID = item.OrgCustomer?.customerId,
                            RequestDateTime = item.requestDate?.ToRussianDate(),
                            UseCreditHistory = "1"
                        }
                    )?.ToList() ?? [],
                    Requestors =
                        new()
                        {
                            UserLegalEntity = report.AdditionalPart?
                            .RequestInfo?
                            .Where(item => item.OrgCustomer?.customerId is not null)?
                            .DistinctBy(item => item.OrgCustomer?.customerId)?
                            .Select(item => item.OrgCustomer)
                            .Select(item =>
                            new tUserLegalEntity()
                            {
                                Title = new()
                                {
                                    Name = new()
                                    {
                                        FullName = item.fullName,
                                        ShortName = item.shortName
                                    },
                                    PrimaryStateRegistrationNumber = item.regNum,
                                    IndividualTaxpayerNumber = item.TaxNum_group?.FirstOrDefault()?.taxNum,
                                },
                                ID = item.customerId,
                            })?.ToList() ?? [],
                            //UserIndividualEntrepreneur = new(),

                        }
                };

            _response.ReportSummary = report.SourcesInfo is not null
                ?
                new tReportSummary()
                {
                    SourceTypes = report.SourcesInfo?.Source?.Select(item =>
                        new tSourceTypesSource()
                        {
                            OwnerID = item.ownerId,
                            Ownership = item.ownership,
                            SourceTypeID = item.sourceCode,
                            SourceTypeCaption = (item.sourceCode ?? "99") switch
                            {
                                "1" => "Заимодавец (кредитор) - кредитная организация",
                                "2" => "Заимодавец - микрофинансовая организация",
                                "3" => "Заимодавец - кредитный потребительский кооператив",
                                "17" => "Лицо,осуществляющее деятельность по возврату просроченной задолженности(коллекторская организация)",
                                "10" => "Организация - взыскатель платы за жилое помещение, коммунальные услуги или услуги связи",
                                "11" => "Федеральный орган исполнительной власти, уполномоченный на осуществление функций по обеспечению установленного порядка деятельности судов и исполнению судебных актов и актов других органов",
                                _ => "Иное лицо"
                            }
                        })?.ToList() ?? []
                }
                : null;

            _response?.MainPart?.Incapacity?
                .RemoveAll(item => new List<string>() { "3", "4", "5" }.Contains(item.Status ?? "")
                && item.IncapacityCourtInfo.Count == 0);

            return XDocument.Parse(await _xmlSerializer.SerializeAsync(_response));
        }

        public async Task Transform_v8_to_v9(RequestAggregate requestAggregate)
        {
            if (!(requestAggregate.CreditReportXml.Descendants("Bankruptcy").Any(x => x.Element("Date_group") is not null)))
                return;

            var package = _xmlSerializer.Deserialize<Package>(requestAggregate.CreditReportXml);

            if (package?.bureau_credit_report?.ReportLast?.MainPart is null)
                return;

            var bancruptcies = package.bureau_credit_report.ReportLast.MainPart.Bankruptcy?.ToList() ?? [];

            package.bureau_credit_report.ReportLast.MainPart.Bankruptcy = [];

            List <BankruptcyType> btypes = [];
            BankruptcyType btype;

            foreach (var item in bancruptcies)
            {
                btype = new()
                {
                    actualityDate = item.actualityDate,
                    creationDate = item.creationDate,
                    ownerId = item.ownerId,                    
                    illegalActExist_0 = item.illegalActExist_0,
                    illegalActExist_1 = item.illegalActExist_1,
                    fakeActExist_1 = item.fakeActExist_1,
                    fakeActDate = item.fakeActDate,
                    fakeActExist_0 = item.fakeActExist_0,
                    illegalActDate = item.illegalActDate,
                    info = item.info
                };

                if(item.Date_group?.Count != 0)
                {
                    foreach (var group in item?.Date_group ?? [])
                    {
                        btype.date = group.date;
                        btype.stage = group.stage;
                        btype.link = group.link;
                        btypes.Add(btype);
                    }
                }
                else
                {
                    btypes.Add(btype);
                }

                package?.bureau_credit_report?.ReportLast?.MainPart?.Bankruptcy.AddRange(btypes);
                btypes = [];
            }

            requestAggregate.SetCreditReportXml(await _xmlSerializer.SerializeAsXDocumentAsync(package));
        }

        public async Task Transform_v9_to_v8(RequestAggregate requestAggregate)
        {
            requestAggregate.CreditReportXml.Descendants("ProvisionPaymentOffset")?.Remove();
            RemoveFromXml(requestAggregate.CreditReportXml, "IndividualEntrepreneur", "endDate");
            RemoveFromXml(requestAggregate.CreditReportXml, "Bankruptcy", "num");
            RemoveFromXml(requestAggregate.CreditReportXml, "AmountInfo", "limitCurrency");
            RemoveFromXml(requestAggregate.CreditReportXml, "Fund", "currency");
            RemoveFromXml(requestAggregate.CreditReportXml, "Debt", "currency");
            RemoveFromXml(requestAggregate.CreditReportXml, "Payment", "payCurrency");
            RemoveFromXml(requestAggregate.CreditReportXml, "ProvisionPayment", "currency");
            RemoveFromXml(requestAggregate.CreditReportXml, "WarrantyReturn", "currency");
            RemoveFromXml(requestAggregate.CreditReportXml, "Court", "currency");
            RemoveFromXml(requestAggregate.CreditReportXml, "SourceBankruptcy", "transferDate");
            RemoveFromXml(requestAggregate.CreditReportXml, "SourceBankruptcy", "transferDebtSum");
            RemoveFromXml(requestAggregate.CreditReportXml, "SourceLiquidation", "transferDate");
            RemoveFromXml(requestAggregate.CreditReportXml, "SourceLiquidation", "transferDebtSum");
            RemoveFromXml(requestAggregate.CreditReportXml, "Collection", "debtSum");
            RemoveFromXml(requestAggregate.CreditReportXml, "Collection", "debtBalance");
            RemoveFromXml(requestAggregate.CreditReportXml, "Collection", "debtCurrency");
            RemoveFromXml(requestAggregate.CreditReportXml, "Accounting", "currency");
            RemoveFromXml(requestAggregate.CreditReportXml, "Application", "loanCurrency");
            RemoveFromXml(requestAggregate.CreditReportXml, "Application", "platformExist_0");
            RemoveFromXml(requestAggregate.CreditReportXml, "Application", "platformExist_1");

            var package = _xmlSerializer.Deserialize<Package>(requestAggregate.CreditReportXml);

            if (package?.bureau_credit_report?.ReportLast?.MainPart is null)
                return;

            var bancruptcies = package.bureau_credit_report.ReportLast.MainPart.Bankruptcy?.ToList() ?? [];

            package.bureau_credit_report.ReportLast.MainPart.Bankruptcy = [];

            foreach (var item in bancruptcies)
            {
                package?.bureau_credit_report?.ReportLast?.MainPart?.Bankruptcy.Add(new()
                {
                    actualityDate = item.actualityDate,
                    creationDate = item.creationDate,
                    ownerId = item.ownerId,
                    Date_group =
                    [
                        new()
                        {
                            date = item.date,
                            stage = item.stage,
                            link = item.link,
                        }
                    ],
                    illegalActExist_0 = item.illegalActExist_0,
                    illegalActExist_1 = item.illegalActExist_1,
                    fakeActExist_1 = item.fakeActExist_1,
                    fakeActDate = item.fakeActDate,
                    fakeActExist_0 = item.fakeActExist_0,
                    illegalActDate = item.illegalActDate,
                    info = item.info
                });
            }

            requestAggregate.SetCreditReportXml(await _xmlSerializer.SerializeAsXDocumentAsync(package));
        }

        public Task Transform_v10_to_v9(RequestAggregate requestAggregate)
        {
            var xml = requestAggregate.CreditReportXml;

            RemoveFromXml(xml, "Deal", "installmentCode");
            RemoveFromXml(xml, "PaymentTerms", "minPay");

            // xs:string -> xs:time
            NormalizeTimeElements(xml, "ProhibitionInfo", "prohibitionApplicationTime");
            NormalizeTimeElements(xml, "ProhibitionLiftingInfo", "liftingApplicationTime");

            // ConfidentionalPartType/sequence/choice maxOccurs="unbounded" -> maxOccurs="1"
            foreach (var confidentionalPart in xml.Descendants("ConfidentionalPart"))
            {
                var acquirers = confidentionalPart
                    .Elements()
                    .Where(e => e.Name.LocalName is "OrgAcquirer" or "PersonAcquirer")
                    .ToList();

                if (acquirers.Count <= 1)
                    continue;

                foreach (var extraAcquirer in acquirers.Skip(1))
                    extraAcquirer.Remove();                
            }

            return Task.CompletedTask;
        }

        public Task Transform_v11_to_v10(RequestAggregate requestAggregate)
        {
            var xml = requestAggregate.CreditReportXml;
            var elementsToRemove = new Dictionary<string, string[]>
            {
                ["MainPart"] = ["Contact", "ProbableFraudInfo", "ProbableFraudBureauInfo"],
                ["AcquirerInfo"] = ["PrevOrgAcquirer", "PrevPersonAcquirer"],
                ["Collateral"] = ["startDate", "actualPriceCode", "acquiredExist_0", "acquiredExist_1", "inhabitedExist_0", "inhabitedExist_1"],
                ["Court"] = ["rightLimitExist_0", "rightLimitExist_1"],
                ["AvgPayment"] = ["maxPercentCost", "date", "provisionInfoDate"],
                ["ServiceOrg"] = ["terminationDate"],
                ["Accounting"] = ["unaccountedSum", "unaccountedCurrency"]
            };

            foreach (var (parent, children) in elementsToRemove)
                foreach(var child in children)
                    RemoveFromXml(xml, parent, child);

            // OrgAcquirer и PersonAcquirer переносим на место родителя
            var acquirerInfos = xml
                .Descendants()
                .Where(x => x.Name.LocalName == "AcquirerInfo")
                .ToList();
            foreach (var acquirerInfo in acquirerInfos)
            {
                var acquirers = acquirerInfo
                    .Elements()
                    .Where(x => x.Name.LocalName is "OrgAcquirer" or "PersonAcquirer")
                    .Select(x => new XElement(x))
                    .ToList();

                acquirerInfo.ReplaceWith(acquirers);
            }

            return Task.CompletedTask;
        }

        public string TransformDocumentIdToLastVersion(string id) => id switch
        {
            "1" => "21",
            "2" => "27",
            "3" => "24",
            "4" => "25",
            "5" => "23",
            "6" => "31",
            "7" => "32",
            "8" => "35",
            "9" => "35",
            "10" => "35",
            "11" => "999",
            "12" => "37",
            "13" => "26",
            "14" => "999",
            _ => "999"
        };

        /// <summary>
        /// Удалить данные из xml у parent элемента
        /// </summary>
        /// <param name="xml">xml</param>
        /// <param name="parentElement">Родительский элемент</param>
        /// <param name="itemToRemove">Элемент который нужно удалить</param>
        /// <param name="isAttribute">Передать true, если атрибут</param>
        private void RemoveFromXml(XDocument xml, string parentElement, string itemToRemove, bool isAttribute = false)
        {
            if (isAttribute)
            {
                xml.Descendants(parentElement)
                   .Attributes(itemToRemove)
                   .Remove();
            }
            else
            {
                xml.Descendants(parentElement)
                   .Elements(itemToRemove)
                   .Remove();
            }
        }

        /// <summary>
        /// Нормализация xs:string -> xs:time
        /// </summary>
        /// <exception cref="InvalidOperationException">Если не удалось разобрать формат времени</exception>
        private static void NormalizeTimeElements(XDocument document, string parentName, string childName)
        {
            foreach (var parent in document.Descendants()
                         .Where(x => x.Name.LocalName == parentName))
            {
                foreach (var element in parent.Elements()
                             .Where(x => x.Name.LocalName == childName))
                {
                    var value = element.Value.Trim();

                    if (!TryNormalizeToXsTime(value, out var normalized))
                    {
                        throw new InvalidOperationException(
                            $"Неправильное значение времени в '{parentName}/{childName}': '{value}'");
                    }

                    element.Value = normalized;
                }
            }
        }

        private static readonly Regex XsTimeRegex = new(
            @"^(?<time>\d{2}:\d{2}:\d{2})(?<fraction>\.\d+)?(?<zone>Z|[+-]\d{2}:\d{2})?$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);
        private static bool TryNormalizeToXsTime(string value, out string normalized)
        {
            normalized = null!;

            value = value.Trim();

            var match = XsTimeRegex.Match(value);
            if (!match.Success)
                return false;

            try
            {
                _ = XmlConvert.ToDateTimeOffset(value);
                normalized = value;
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
