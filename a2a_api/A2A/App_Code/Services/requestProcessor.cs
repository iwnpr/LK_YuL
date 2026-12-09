using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Xml.Linq;


public static class RequestProcessor
{
    public static XDocument queryRequest(string requestXmlString, string loginParametersString)
    {
        XDocument requestXml = XDocument.Parse(requestXmlString);
        requestXml.Root.Attribute("send-message")?.Remove();//fix, так как из-за ошибки в процедуре в БД лежит не оригинальный запрос, а модифицированный
        XDocument loginParameters = XDocument.Parse(loginParametersString);
        var request = SerializeHelper.Deserialize<tREQUEST>(requestXml.ToString());

        var services = new List<Service>();

        var userId = long.Parse(request.HEADER.UserID.Value);
        var externalId = request.HEADER.UserID.ExternalID;
        long naturalPersonUserId = 0;
        string certCheckingCaptionId = "";
        long certCheckingResult = 0;
        string access = null;
        string userType = "lp";


        using (SqlConnection connectionServices = new SqlConnection(ConfigurationManager.ConnectionStrings["bureauServices"].ConnectionString))
        {
            connectionServices.Open();

            string login = loginParameters.Root.Attribute("login")?.Value;
            string passwordHash = loginParameters.Root.Attribute("password-hash")?.Value;
            string certificateSerialNumber = loginParameters.Root.Attribute("certificate-serial-number")?.Value;
            string remoteHost = loginParameters.Root.Attribute("remote-host")?.Value;
            string lang = loginParameters.Root.Attribute("lang")?.Value;

            using (SqlCommand command = connectionServices.CreateCommand())
            {
                command.Parameters.Add(new SqlParameter("@certificateSerialNumber", certificateSerialNumber ?? ""));
                command.Parameters.Add(new SqlParameter("@legalPersonId", userId));
                command.Parameters.Add(new SqlParameter("@checkingResult", certCheckingResult));
                command.Parameters["@checkingResult"].Direction = ParameterDirection.Output;
                command.Parameters.Add(new SqlParameter("@checkingResultCaption", certCheckingCaptionId));
                command.Parameters["@checkingResultCaption"].Direction = ParameterDirection.Output;
                command.Parameters["@checkingResultCaption"].Size = 100;
                command.CommandText = "bureauUsers.dbo.pip_checkCertificate";
                command.CommandType = CommandType.StoredProcedure;
                command.ExecuteNonQuery();
                certCheckingResult = (long)command.Parameters["@checkingResult"].Value;
                certCheckingCaptionId = command.Parameters["@checkingResultCaption"].Value.ToString();
            }


            int subjectType = -1;
            if (request.BODY.NaturalPersonSubject != null)
                subjectType = 0;
            else if (request.BODY.LegalPersonSubject != null)
                subjectType = 1;
            else if (request.BODY.Document != null)
                subjectType = 2;
            else if (request.BODY.Address != null)
                subjectType = 3;
            else if (request.BODY.Phone != null)
                subjectType = 4;

            int creditReportDetalization = int.Parse(request.BODY.RequestAttributes.ResponseCapabilities?.CreditReportDetalization.GetXmlEnumAttribute() ?? "3"); ;

            bool getScoringParameters = request.BODY.RequestAttributes.ResponseCapabilities?.getScoringParameters ?? false;
            int getRating = int.Parse(request.BODY.RequestAttributes.ResponseCapabilities?.getRating.GetXmlEnumAttribute() ?? "0");
            bool getRating1 = request.BODY.RequestAttributes.ResponseCapabilities?.getRating1 ?? false;
            bool getRating2 = request.BODY.RequestAttributes.ResponseCapabilities?.getRating2 ?? false;
            bool getRating3 = request.BODY.RequestAttributes.ResponseCapabilities?.getRating3 ?? false;
            bool getRating4 = request.BODY.RequestAttributes.ResponseCapabilities?.getRating4 ?? false;
            bool getUbkiRating = false; //в новой схеме поля нет
            int buildScoring = 0;
            if (request.BODY.RequestAttributes.ResponseCapabilities?.buildScoringSpecified == true)
                buildScoring = int.Parse(request.BODY.RequestAttributes.ResponseCapabilities.buildScoring.GetXmlEnumAttribute());
            int getIdentification = 0;
            if (request.BODY.RequestAttributes.ResponseCapabilities?.getIdentificationSpecified == true)
                getIdentification = int.Parse(request.BODY.RequestAttributes.ResponseCapabilities.getIdentification.GetXmlEnumAttribute());
            int getExternalCreditReport = 0;
            if (request.BODY.RequestAttributes.ResponseCapabilities?.getExternalCreditReportSpecified == true)
                getExternalCreditReport = int.Parse(request.BODY.RequestAttributes.ResponseCapabilities.getExternalCreditReport.GetXmlEnumAttribute());
            var bailiffsServiceScores = request.BODY.RequestAttributes.ResponseCapabilities.BailiffsServiceScores?[0].Id;

            long.TryParse(externalId, out naturalPersonUserId);
            int previousRequestsCount = int.Parse(request.BODY.RequestAttributes.ResponseCapabilities?.PreviousRequestsCountLimit ?? "-1");

            if (certCheckingResult.In(0, -20))
            {
                #region Запрос кредитного отчета
                if ((creditReportDetalization < 3 && creditReportDetalization >= 0) || getScoringParameters || (getRating.In(1, 2, 3)) || getRating1 || (@getRating3 && subjectType.In(0, 1)) || @getRating4)
                {
                    var requestXmlCopy = requestXml;
                    if (!creditReportDetalization.In(0, 1, 2))
                    {
                        requestXmlCopy = new XDocument(requestXml);
                        requestXmlCopy.Root.Element("BODY").Element("RequestAttributes").Element("ResponseCapabilities").Attribute("CreditReportDetalization").Value = "0";

                    }
                    services.Add(new Service()
                    {
                        id = "credit-report-for-user",
                        isRequested = creditReportDetalization.In(0, 1, 2),
                        access = !subjectType.In(0, 1) || (subjectType == 0 && request.BODY.NaturalPersonSubject?.IdentificationDocument == null) ? "not-applicable" : null,
                        httpTimeoutMSec = userId == 9 ? "15000" : null,
                        requestData = requestXmlCopy.Root
                    });
                }
                #endregion

                #region Запрос кредитного рейтинга
                if (getRating1)
                    services.Add(new Service()
                    {
                        id = "debt-rating",
                        access = (subjectType == 0 && request.BODY.NaturalPersonSubject?.IdentificationDocument == null) ? "not-applicable" : null,
                        requestData = requestXml.Root
                    });
                #endregion

                #region  Запрос рейтинга работодателя
                if (@getRating2)
                {
                    string accessValue = null;
                    if (!subjectType.In(0, 1))
                        accessValue = "not-applicable";
                    if (subjectType == 0)
                        if ((request.BODY.NaturalPersonSubject?.Employer?.Length ?? 0) == 0)
                            accessValue = "not-applicable";
                        else
                            accessValue = "service-is-down";
                    services.Add(new Service()
                    {
                        id = "employer-rating",
                        access = accessValue,
                        requestData = requestXml.Root
                    });
                }
                #endregion

                #region  Запрос рейтинга для Сбера
                if (@getRating3)
                {
                    if (subjectType.In(0, 2, 3, 4))
                        services.Add(new Service()
                        {
                            id = "prescoring-np-string-rating",
                            subId = "negative-ext",
                            requestData = requestXml.Root
                        });
                    if (subjectType.In(0, 1))
                        services.Add(new Service()
                        {
                            id = "prescoring-np-string-rating",
                            subId = "credit-history",
                            requestData = requestXml.Root
                        });
                    if (!string.IsNullOrEmpty(request.BODY.LegalPersonSubject?.Title?.IndividualTaxpayerNumber))
                        services.Add(new Service()
                        {
                            id = "prescoring-lp-string-rating",
                            subId = "rscb",
                            requestData = requestXml.Root
                        });
                }
                #endregion

                #region  Запрос верификации
                bool getVerificationService = (request.BODY.RequestAttributes.ResponseCapabilities?.getVerificationService == true);
                if (getVerificationService)
                {
                    services.Add(new Service()
                    {
                        id = "verification",
                        subId = "common",
                        requestData = requestXml.Root
                    });
                    services.Add(new Service()
                    {
                        id = "verification",
                        subId = "search-results",
                        requestData = requestXml.Root
                    });
                }
                #endregion

                #region  Запрос в ФНС по ЮЛ
                string getTaxServiceLPInfo = request.BODY.RequestAttributes.ResponseCapabilities?.getTaxServiceLPInfo;
                if (!string.IsNullOrEmpty(getTaxServiceLPInfo))
                {

                    List<Tuple<char, XElement>> fnsRequests = new List<Tuple<char, XElement>>();
                    if (request.BODY.NaturalPersonSubject?.Employer?.Length > 0)
                        fnsRequests.Add(new Tuple<char, XElement>('1', requestXml.Root.Element("BODY").Element("NaturalPersonSubject").Elements("Employer").ElementAt(0).Element("Title")));
                    if (request.BODY.NaturalPersonSubject?.Employer?.Length > 1)
                        fnsRequests.Add(new Tuple<char, XElement>('2', requestXml.Root.Element("BODY").Element("NaturalPersonSubject").Elements("Employer").ElementAt(1).Element("Title")));
                    if (request.BODY.LegalPersonSubject?.Title != null)
                        fnsRequests.Add(new Tuple<char, XElement>('3', requestXml.Root.Element("BODY").Element("LegalPersonSubject").Element("Title")));
                    foreach (var fnsRequest in fnsRequests)
                    {
                        string fnsRequestCaps = "";
                        foreach (char getTaxServiceLPInfoChar in getTaxServiceLPInfo)
                        {
                            fnsRequestCaps += (getTaxServiceLPInfoChar == fnsRequest.Item1) || (getTaxServiceLPInfoChar == '4') ? "1" : "0";
                        }

                        if (fnsRequestCaps.Contains("1") && fnsRequest.Item2.Element("IndividualTaxpayerNumber")?.Value?.Length == 10)
                        {

                            var fnsLegalTitle = new XElement(fnsRequest.Item2);
                            fnsLegalTitle.Add(new XAttribute("caps", fnsRequestCaps));
                            fnsLegalTitle.Add(new XAttribute("user-id", userId.ToString()));
                            fnsLegalTitle.Add(new XAttribute("certificate-serial-number", certificateSerialNumber));
                            services.Add(new Service()
                            {
                                id = "tax-service-request",
                                subId = "avk",
                                requestData = fnsLegalTitle
                            });
                        }
                    }
                }
                #endregion

                #region  Запрос в ФНС по ИП
                string getTaxServiceIEInfo = request.BODY.RequestAttributes.ResponseCapabilities?.getTaxServiceIEInfo;
                if (!string.IsNullOrEmpty(getTaxServiceIEInfo))
                {
                    List<Tuple<char, tLegalTitle>> fnsRequests = new List<Tuple<char, tLegalTitle>>();
                    if (request.BODY.NaturalPersonSubject?.Employer?.Length > 0)
                        fnsRequests.Add(new Tuple<char, tLegalTitle>('1', request.BODY.NaturalPersonSubject.Employer[0].Title));
                    if (request.BODY.LegalPersonSubject?.Title != null)
                        fnsRequests.Add(new Tuple<char, tLegalTitle>('2', request.BODY.LegalPersonSubject?.Title));
                    string fnsRequestCaps1 = "";
                    string fnsRequestCaps2 = "";
                    foreach (char getTaxServiceIEInfoChar in getTaxServiceIEInfo)
                    {
                        fnsRequestCaps1 += (getTaxServiceIEInfoChar == '1') ? "1" : "0";
                        fnsRequestCaps2 += (getTaxServiceIEInfoChar == '2') ? "1" : "0";
                    }
                    if (fnsRequestCaps1.Contains("1") && !string.IsNullOrEmpty(request.BODY.NaturalPersonSubject?.IndividualTaxpayerNumber))
                    {
                        FnsIndividualTitle fnsIndividualTitle = new FnsIndividualTitle()
                        {
                            caps = fnsRequestCaps1,
                            BirthDate = request.BODY.NaturalPersonSubject?.BirthDate,
                            IndividualTaxpayerNumber = request.BODY.NaturalPersonSubject?.IndividualTaxpayerNumber,
                            userid = userId.ToString(),
                            certificateserialnumber = certificateSerialNumber,
                            Title = request.BODY.NaturalPersonSubject.Title[0],
                            IdentificationDocument = request.BODY.NaturalPersonSubject.IdentificationDocument[0]
                        };
                        services.Add(new Service()
                        {
                            id = "tax-service-request-ie",
                            subId = "avk",
                            requestData = XDocument.Parse(SerializeHelper.SerializeUtf8(fnsIndividualTitle)).Root
                        });
                    }
                    else if (fnsRequestCaps1.Contains("1"))
                    {
                        foreach (var fnsRequest in fnsRequests)
                        {
                            if ((fnsRequest.Item1 == '1' || fnsRequest.Item1 == '2') && !string.IsNullOrEmpty(fnsRequest.Item2.IndividualTaxpayerNumber))
                            {
                                FnsIndividualTitle fnsIndividualTitle = new FnsIndividualTitle()
                                {
                                    caps = fnsRequestCaps1,
                                    BirthDate = "01.01.1989",
                                    IndividualTaxpayerNumber = fnsRequest.Item2.IndividualTaxpayerNumber,
                                    userid = userId.ToString(),
                                    certificateserialnumber = certificateSerialNumber,
                                    Title = new tNaturalPersonTitle()
                                    {
                                        LastName = fnsRequest.Item2.Name.FullName,
                                        FirstName = fnsRequest.Item2.Name.FullName,
                                        MiddleName = fnsRequest.Item2.Name.FullName,
                                        isOldNameSpecified = false,
                                        actualityDateSpecified = false
                                    }
                                };

                                services.Add(new Service()
                                {
                                    id = "tax-service-request-ie",
                                    subId = "avk",
                                    requestData = XDocument.Parse(SerializeHelper.SerializeUtf8(fnsIndividualTitle)).Root
                                });
                            }
                        }
                    }

                    if (fnsRequestCaps2.Contains("1"))
                    {
                        foreach (var fnsRequest in fnsRequests)
                        {
                            if ((fnsRequest.Item1 == '1' || fnsRequest.Item1 == '2') && !string.IsNullOrEmpty(fnsRequest.Item2.IndividualTaxpayerNumber))
                            {
                                FnsIndividualTitle fnsIndividualTitle = new FnsIndividualTitle()
                                {
                                    caps = fnsRequestCaps2,
                                    BirthDate = "01.01.1989",
                                    IndividualTaxpayerNumber = fnsRequest.Item2.IndividualTaxpayerNumber,
                                    userid = userId.ToString(),
                                    certificateserialnumber = certificateSerialNumber,
                                    Title = new tNaturalPersonTitle()
                                    {
                                        LastName = fnsRequest.Item2.Name.FullName,
                                        FirstName = fnsRequest.Item2.Name.FullName,
                                        MiddleName = fnsRequest.Item2.Name.FullName,
                                        isOldNameSpecified = false,
                                        actualityDateSpecified = false
                                    }
                                };
                                services.Add(new Service()
                                {
                                    id = "tax-service-request-ie",
                                    subId = "fts",
                                    requestData = XDocument.Parse(SerializeHelper.SerializeUtf8(fnsIndividualTitle)).Root
                                });

                                services.Add(new Service()
                                {
                                    id = "tax-service-request-ie",
                                    subId = "avk",
                                    requestData = XDocument.Parse(SerializeHelper.SerializeUtf8(fnsIndividualTitle)).Root
                                });
                            }
                        }
                    }
                }
                #endregion

                #region  Запрос платежной истории
                if (request.BODY.RequestAttributes.ResponseCapabilities?.getPaymentHistory != null)
                {
                    var getPaymentHistory = request.BODY.RequestAttributes.ResponseCapabilities?.getPaymentHistory.GetXmlEnumAttribute();
                    if (getPaymentHistory.In("1", "2", "3", "4"))
                    {
                        services.Add(new Service()
                        {
                            id = "payment-history",
                            access = !subjectType.In(0, 4) || (subjectType == 0 && request.BODY.NaturalPersonSubject?.Phone == null) ? "not-applicable" : null,
                            requestData = requestXml.Root
                        });
                    }
                }
                #endregion

                #region  Запрос кредитного отчета для субъекта от пользователя
                if (creditReportDetalization.In(-100, -101))
                {
                    services.Add(new Service()
                    {
                        id = "credit-report-for-subject-by-user",
                        isRequested = true,
                        access = !subjectType.In(0, 1) ? "not-applicable" : access,
                        requestData = requestXml.Root
                    });
                }
                #endregion

                #region   Запрос кредитного скоринга для субъекта через агента
                if (buildScoring.In(-100))
                {
                    services.Add(new Service()
                    {
                        id = "credit-score-for-subject-by-user",
                        isRequested = true,
                        access = !subjectType.In(0, 1) ? "not-applicable" : access,
                        requestData = requestXml.Root
                    });
                }
                #endregion

                #region   Запрос сервиса создания учетных данных в ЛК Бюро и уведомления через СМС
                bool dispatchBureauAccount = (request.BODY.RequestAttributes.ResponseCapabilities?.dispatchBureauAccount == true);
                if (dispatchBureauAccount || getExternalCreditReport.In(1, 2, 3) || (creditReportDetalization.In(-100, -101, -102) && request.BODY.LegalPersonSubject == null))
                {
                    var copyRequestXml = new XDocument(requestXml);
                    AddAttribute(copyRequestXml.Root, "send-message", dispatchBureauAccount.ToString().ToLower());

                    services.Add(new Service()
                    {
                        id = "dispatch-bureau-account",
                        isRequested = dispatchBureauAccount,
                        access = !subjectType.In(0, 1) ? "not-applicable" : access,
                        requestData = copyRequestXml.Root
                    });
                }
                #endregion

                #region  Запрос сервиса ФМС
                var getMigrationServiceDocumentCheck = request.BODY.RequestAttributes.ResponseCapabilities?.getMigrationServiceDocumentCheck;
                if (getMigrationServiceDocumentCheck != null && getMigrationServiceDocumentCheck.In(tgetMigrationServiceDocumentCheck.Item1, tgetMigrationServiceDocumentCheck.Item2, tgetMigrationServiceDocumentCheck.@true))
                {
                    services.Add(new Service()
                    {
                        id = "fms-document-check",
                        access = !subjectType.In(0, 2) ? "not-applicable" : access,
                        requestData = requestXml.Root
                    });
                }
                #endregion

                #region  Запрос сервиса ФССП
                bool getBailiffsServiceDebtInf = (request.BODY.RequestAttributes.ResponseCapabilities?.getBailiffsServiceDebtInfo == true);
                if (getBailiffsServiceDebtInf || (subjectType == 0 && getRating3))
                {
                    services.Add(new Service()
                    {
                        id = "fbs-debt-request",
                        isRequested = getBailiffsServiceDebtInf,
                        subId = subjectType == 1 ? "legal-entity" : "person",
                        access = !subjectType.In(0, 1) ? "not-applicable" : access,
                        httpTimeoutMSec = userId == 9 ? "15000" : null,
                        requestData = requestXml.Root
                    });
                }

                if (getRating3 && (request.BODY.NaturalPersonSubject?.Employer?.FirstOrDefault()?.Title?.IndividualTaxpayerNumber?.Length == 10
                                    || request.BODY.LegalPersonSubject?.Title?.IndividualTaxpayerNumber?.Length == 10))
                {
                    var requestXmlCopy = new XDocument(requestXml);
                    requestXmlCopy.Root.Add(new XAttribute("mode", "legal-entity"));
                    services.Add(new Service()
                    {
                        id = "fbs-debt-request",
                        isRequested = getBailiffsServiceDebtInf,
                        subId = "legal-entity",
                        access = access,
                        httpTimeoutMSec = userId == 9 ? "15000" : null,
                        requestData = requestXmlCopy.Root
                    });
                }
                #endregion

                #region Запрос сервиса ФНС (долги)
                bool getTaxServiceDebtInfo = (request.BODY.RequestAttributes.ResponseCapabilities?.getTaxServiceDebtInfo == true);
                if (getTaxServiceDebtInfo)
                {
                    services.Add(new Service()
                    {
                        id = "tax-service-debt-request",
                        access = !subjectType.In(0) ? "not-applicable" : access,
                        requestData = requestXml.Root
                    });
                }
                #endregion

                #region Запрос сервиса антифрода
                bool getFraudInfo = (request.BODY.RequestAttributes.ResponseCapabilities?.getFraudInfo == true);
                if (getFraudInfo)
                {
                    services.Add(new Service()
                    {
                        id = "fraud-check",
                        access = !subjectType.In(0) ? "not-applicable" : access,
                        requestData = requestXml.Root
                    });
                }
                #endregion

                #region Запрос рейтинга Бюро
                if (getRating.In(1, 2, 3))
                {
                    services.Add(new Service()
                    {
                        id = "bureau-rating",
                        access = !subjectType.In(0) ? "not-applicable" : access,
                        requestData = requestXml.Root
                    });

                    var ratingPRXml = new XDocument(requestXml);
                    ratingPRXml.Root.Element("BODY").Element("RequestAttributes").Element("ResponseCapabilities").Attribute("CreditReportDetalization").Value = "-1";
                    services.Add(new Service()
                    {
                        id = "previous-requests",
                        isRequested = false,
                        requestData = ratingPRXml.Root
                    });
                }
                #endregion

                #region Запрос рейтинга в формате Эквифакс
                if (@getRating4)
                {
                    services.Add(new Service()
                    {
                        id = "equifax-rating",
                        access = !subjectType.In(0) ? "not-applicable" : access,
                        requestData = requestXml.Root
                    });
                }
                #endregion

                #region Запрос рейтинга украинского Бюро
                if (getUbkiRating)
                {
                    services.Add(new Service()
                    {
                        id = "ubki-rating",
                        access = !subjectType.In(0) ? "not-applicable" : access,
                        requestData = requestXml.Root
                    });
                }
                #endregion

                #region pd- скоринг
                if (buildScoring.In(1, 2, 3, 4, 5, 6, 7))
                {
                    services.Add(new Service()
                    {
                        id = "pd-scoring",
                        access = !subjectType.In(0) ? "not-applicable" : access,
                        requestData = requestXml.Root
                    });
                }
                #endregion

                #region сервис идентификации
                if (getIdentification.In(1, 2, 3, 4))
                {
                    services.Add(new Service()
                    {
                        id = "identification",
                        access = !subjectType.In(0, 1) ? "not-applicable" : access,
                        requestData = requestXml.Root
                    });
                }
                #endregion
            }
            #region Запрос кредитного отчета от субъекта
            if (creditReportDetalization == -1)
            {
                long ticketId = 0;
                userType = "np";
                using (SqlCommand command = connectionServices.CreateCommand())
                {
                    command.Parameters.Add(new SqlParameter("@serviceName", "credit-report-for-subject"));
                    command.Parameters.Add(new SqlParameter("@naturalPersonId", naturalPersonUserId));
                    command.Parameters.Add(new SqlParameter("@ticketId", ticketId));
                    command.Parameters["@ticketId"].Direction = ParameterDirection.Output;
                    command.Parameters.Add(new SqlParameter("@access", access));
                    command.Parameters["@access"].Direction = ParameterDirection.Output;
                    command.CommandText = "pip_verifyPaymentForService";
                    command.CommandType = CommandType.StoredProcedure;
                    command.ExecuteNonQuery();
                    ticketId = (long)command.Parameters["@ticketId"].Value;
                    access = command.Parameters["@access"].Value.ToString();
                }
                services.Add(new Service()
                {
                    id = "credit-report-for-subject",
                    access = !subjectType.In(0) ? "not-applicable" : access,
                    paymentTicketId = ticketId,
                    requestData = requestXml.Root
                });
            }
            #endregion

            #region Кредитный отчет внешних БКИ
            if (getExternalCreditReport.In(1, 3))
            {
                services.Add(new Service()
                {
                    id = "credit-report-for-subject-from-nbch-by-user",
                    isRequested = true,
                    access = !subjectType.In(0, 1) ? "not-applicable" : access,
                    requestData = requestXml.Root
                });
            }

            if (getExternalCreditReport.In(2, 3))
            {
                services.Add(new Service()
                {
                    id = "redit-report-for-subject-from-equifax-by-user",
                    isRequested = true,
                    access = !subjectType.In(0, 1) ? "not-applicable" : access,
                    requestData = requestXml.Root
                });
            }
            #endregion

            #region Запрос кредитного отчета для финансового управляющего
            if (creditReportDetalization.In(-1000, -1001))
            {
                services.Add(new Service()
                {
                    id = "credit-report-for-financial-manager",
                    isRequested = true,
                    access = !subjectType.In(0, 1) ? "not-applicable" : access,
                    requestData = requestXml.Root
                });
            }
            #endregion

            #region Запрос кредитного отчета для госорганов
            if (creditReportDetalization.In(-10001, -10002, -10003, -10004, -10005, -10006))
            {
                services.Add(new Service()
                {
                    id = "credit-report-for-state-by-user",
                    isRequested = creditReportDetalization.In(-10001, -10002, -10003, -10004, -10005, 10006/*???, но так в процедуре написано*/) ? true : false,
                    access = !subjectType.In(0, 1) ? "not-applicable" : access,
                    requestData = requestXml.Root
                });
            }
            #endregion

            #region Получение предыдущих запросов
            if (!creditReportDetalization.In(-1, -100, -101, -102) && previousRequestsCount > -1)
            {
                services.Add(new Service()
                {
                    id = "previous-requests",
                    requestData = requestXml.Root
                });
            }
            #endregion

            #region Запрос кредитного отчета от имени субъекта
            if (creditReportDetalization == -102)
            {
                services.Add(new Service()
                {
                    id = "credit-report-for-state-by-user",
                    isRequested = true,
                    access = !subjectType.In(0, 1) ? "not-applicable" : access,
                    requestData = requestXml.Root
                });
            }
            #endregion

            #region Запрос сервиса БРС
            if (bailiffsServiceScores == "1")
            {
                services.Add(new Service()
                {
                    id = "fbs-debt-request-score",
                    isRequested = true,
                    access = access,
                    requestData = requestXml.Root
                });
            }
            #endregion

            int count = services.Count;
            foreach (var service in services)
            {
                string serviceSettingsString = "";
                if (ConfigurationManager.AppSettings["use-service-settings-config"] == "true")
                    serviceSettingsString = ConfigurationManager.AppSettings[service.id];
                else
                {
                    using (SqlCommand command = connectionServices.CreateCommand())
                    {
                        command.CommandText = "SELECT TOP 1 settings FROM dbo.td_services WHERE serviceName = @serviceName";
                        command.Parameters.Add(new SqlParameter("@serviceName", service.id));
                        serviceSettingsString = command.ExecuteScalar()?.ToString();
                    }
                }
                var serviceSettings = XDocument.Parse(serviceSettingsString);

                long serviceUserId = userType == "lp" ? userId : naturalPersonUserId;
                string serviceUserType = service.isRequested ? userType : "ext";
                string serviceAccessString = null;

                using (SqlCommand command = connectionServices.CreateCommand())
                {
                    command.Parameters.Add(new SqlParameter("@serviceName", service.id));
                    command.Parameters.Add(new SqlParameter("@serviceSettings", serviceSettingsString));
                    command.Parameters["@serviceSettings"].SqlDbType = SqlDbType.Xml;
                    command.Parameters.Add(new SqlParameter("@certCheckingResult", certCheckingCaptionId ?? ""));
                    command.Parameters.Add(new SqlParameter("@userType", serviceUserType));
                    command.Parameters.Add(new SqlParameter("@userId", serviceUserId));
                    command.Parameters.Add(new SqlParameter("@result", serviceAccessString));
                    command.Parameters["@result"].SqlDbType = SqlDbType.Xml;
                    command.Parameters["@result"].Direction = ParameterDirection.Output;
                    command.Parameters["@result"].Size = 65536;
                    command.Parameters.Add(new SqlParameter("@login", login));
                    command.Parameters.Add(new SqlParameter("@passwordHash", passwordHash));
                    command.CommandText = "bureauUsers.dbo.pip_checkUserAccessForService";
                    command.CommandType = CommandType.StoredProcedure;
                    command.ExecuteNonQuery();
                    serviceAccessString = command.Parameters["@result"].Value.ToString();
                }

                var serviceAccess = XDocument.Parse(serviceAccessString);
                if (serviceAccess.Root.Attribute("access").Value == "granted")
                {
                    if (service.access == null)
                    {
                        if (!string.IsNullOrEmpty(service.subId))
                        {
                            service.subRequestElement = serviceSettings.Root.Elements("sub-request").Where(e => e.Attribute("sub-id") == null).FirstOrDefault();
                        }
                        if (service.subRequestElement == null)
                        {
                            service.subRequestElement = serviceSettings.Root.Elements("sub-request").Where(e => e.Attribute("sub-id")?.Value == service.subId).FirstOrDefault();
                        }


                        service.subRequest = service.subRequestElement?.ToString();
                        service.certificateUsage = service.subRequestElement?.Attribute("certificate-usage")?.Value;
                        service.certificateSerialNumber = service.subRequestElement?.Attribute("certificate-serial-number")?.Value ?? certificateSerialNumber;
                        service.httpAddress = service.subRequestElement?.Attribute("http-address")?.Value;
                        service.httpTimeoutMSec = service.httpTimeoutMSec ?? service.subRequestElement?.Attribute("http-timeout-in-msec")?.Value;
                        service.dataType = service.subRequestElement?.Attribute("data-type")?.Value;
                        service.inputEncoding = service.subRequestElement?.Attribute("input-encoding")?.Value;
                        service.outputEncoding = service.subRequestElement?.Attribute("output-encoding")?.Value;
                        service.requestData = ExtractServiceData(service.id, service.requestData, XElement.Parse(serviceAccessString), service.subId, connectionServices);
                    }
                }
                else
                {
                    service.access = "denied";
                }
            }

            var requestXmlModified = new XDocument(requestXml);
            requestXmlModified.Root.Element("BODY").Element("RequestAttributes")?.Attribute("id")?.Remove();
            requestXmlModified.Root.Element("BODY").Element("RequestAttributes")?.Element("Consent")?.Remove();

            string logid = "1";
            using (SqlCommand command = connectionServices.CreateCommand())
            {
                command.Parameters.Add(new SqlParameter("@userId", userId));
                command.Parameters.Add(new SqlParameter("@remoteHost", remoteHost));
                command.Parameters.Add(new SqlParameter("@certificateSerialNumber", certificateSerialNumber));
                command.Parameters.Add(new SqlParameter("@subjectType", subjectType));
                command.Parameters.Add(new SqlParameter("@loginParameters", loginParameters.Root.ToString()));
                command.Parameters.Add(new SqlParameter("@requestXml", requestXml.Root.ToString()));
                command.Parameters.Add(new SqlParameter("@requestXmlModified", requestXmlModified.Root.ToString()));
                command.CommandText = @"BEGIN TRY
                                                INSERT dbo.te_log(creationDatetime, userId, remoteHost, certificateSerialNumber, subjectType, parametersXml, requestXml, requestHash, requestVector)
                                            SELECT GETDATE(), @userId, @remoteHost, @certificateSerialNumber, @subjectType, @loginParameters, @requestXml, HASHBYTES('MD5', CAST(@requestXmlModified AS varchar(MAX))), NULL
                                                END TRY
                                            BEGIN CATCH
                                            INSERT[dbo].[_tempLog]([Loged], [xmlPack], data)
                                            SELECT GETDATE(), CAST('<r>' + ERROR_MESSAGE() + ' @userId ' + cast(@userId as varchar(max)) + ' ' + @certificateSerialNumber + '</r>' AS xml), CAST(null AS varchar(MAX))
                                            END CATCH
                                            SELECT @@IDENTITY";

                logid = command.ExecuteScalar()?.ToString();
            }

            foreach (var service in services)
            {
                service.requestData.Add(new XAttribute("log-id", logid));
            }

            XDocument accessParameters = new XDocument(new XElement("access-parameters"));
            AddAttribute(accessParameters.Root, "log-id", logid);
            AddAttribute(accessParameters.Root, "lang", lang);
            AddAttribute(accessParameters.Root, "certificate-checking-caption-id", certCheckingCaptionId);
            AddAttribute(accessParameters.Root, "service-count", services.Count.ToString());
            foreach (var service in services)
            {
                var xmlService = new XElement("service", service.requestData);
                AddAttribute(xmlService, "id", service.id);
                AddAttribute(xmlService, "sub-id", service.subId);
                AddAttribute(xmlService, "is-requested", service.isRequested ? "true" : null);
                AddAttribute(xmlService, "access", service.access);
                AddAttribute(xmlService, "http-address", service.httpAddress);
                AddAttribute(xmlService, "certificate-usage", service.certificateUsage);
                AddAttribute(xmlService, "certificate-serial-number", service.certificateSerialNumber);
                AddAttribute(xmlService, "http-timeout-in-msec", service.httpTimeoutMSec);
                AddAttribute(xmlService, "data-type", service.dataType);
                AddAttribute(xmlService, "input-encoding", service.inputEncoding);
                AddAttribute(xmlService, "output-encoding", service.outputEncoding);
                accessParameters.Root.Add(xmlService);
            }

            var paymentTicketIdList = services.Select(x => x.paymentTicketId).Distinct().ToList();

            using (SqlCommand command = connectionServices.CreateCommand())
            {
                command.Parameters.Add(new SqlParameter("@logId", logid));
                command.Parameters.Add(new SqlParameter("@accessParameters", accessParameters.Root.ToString()));

                var inCondition = "";
                int j = 1;
                foreach (var paymentTicketId in paymentTicketIdList)
                {
                    if (!string.IsNullOrEmpty(inCondition))
                        inCondition += ",";
                    inCondition += $"@paymentTicketId{j}";
                    command.Parameters.Add(new SqlParameter($"@paymentTicketId{j}", paymentTicketId));
                    j++;
                }

                command.CommandText = @"update dbo.te_log
                                                set serviceXml = @accessParameters
                                                where keyId = @logId ";
                if (paymentTicketIdList.Count > 0)
                    command.CommandText += $@" UPDATE dbo.te_tickets
                                                SET logId = @logId
                                                WHERE keyId IN ({inCondition})";
                command.ExecuteNonQuery();
            }
            return accessParameters;
        }
    }


    static XElement ExtractServiceData(string serviceName,
    XElement requestXml,
    XElement serviceParameters,
    string functionId,
    SqlConnection connection)
    {
        XElement result = null;
        string version = requestXml.Attribute("version")?.Value;
        XDocument requestDoc = null;

        #region credit-report-for-user
        if (serviceName == "credit-report-for-user")
        {
            result = new XElement(requestXml);

            result.Element("BODY").Element("RequestAttributes").Element("ResponseCapabilities").Attribute("getRating1")?.Remove();
            result.Element("BODY").Element("RequestAttributes").Element("ResponseCapabilities").Attribute("getRating2")?.Remove();
            result.Element("BODY").Element("RequestAttributes").Element("ResponseCapabilities").Attribute("getRating3")?.Remove();
            result.Element("BODY").Element("RequestAttributes").Element("ResponseCapabilities").Attribute("getRating4")?.Remove();
            result.Element("BODY").Element("RequestAttributes").Element("ResponseCapabilities").Attribute("getRating5")?.Remove();
            result.Element("BODY").Element("RequestAttributes").Element("ResponseCapabilities").Attribute("getTaxServiceLPInfo")?.Remove();
            result.Element("BODY").Element("RequestAttributes").Element("ResponseCapabilities").Attribute("getTaxServiceIEInfo")?.Remove();
            result.Element("BODY").Element("RequestAttributes").Element("ResponseCapabilities").Attribute("getVerificationService")?.Remove();
            result.Element("BODY").Element("RequestAttributes").Element("ResponseCapabilities").Attribute("getPaymentHistory")?.Remove();
            result.Element("BODY").Element("RequestAttributes").Element("ResponseCapabilities").Attribute("getMigrationServiceDocumentCheck")?.Remove();
            result.Element("BODY").Element("RequestAttributes").Element("ResponseCapabilities").Attribute("getBailiffsServiceDebtInfo")?.Remove();
            result.Element("BODY").Element("RequestAttributes").Element("ResponseCapabilities").Attribute("getTaxServiceDebtInfo")?.Remove();
            result.Element("BODY").Element("RequestAttributes").Element("ResponseCapabilities").Attribute("getExternalCreditReport")?.Remove();

            if (!string.IsNullOrEmpty(requestXml.Element("HEADER").Element("UserID")?.Attribute("ExternalID")?.Value) && !string.IsNullOrEmpty(requestXml.Element("HEADER").Element("UserID")?.Value))
            {
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.Parameters.Add(new SqlParameter("@providerId", string.IsNullOrEmpty(requestXml.Element("HEADER").Element("UserID")?.Value)));
                    command.Parameters.Add(new SqlParameter("@externalId", requestXml.Element("HEADER").Element("UserID")?.Attribute("ExternalID")?.Value));
                    command.CommandText = "select bureauUsers.dbo.fo_lpGetUserIdByProvider(@providerId, @externalId)";
                    string bureauId = command.ExecuteScalar()?.ToString();

                    if (!string.IsNullOrEmpty(bureauId))
                    {
                        requestXml.Element("HEADER").Element("UserID").Attribute("ExternalID").Value = bureauId;
                    }
                }
            }
        }
        #endregion

        #region debt-rating
        if (serviceName == "debt-rating")
        {
            result = new XElement(requestXml);
        }
        #endregion

        #region prescoring-np-string-rating
        if (serviceName == "prescoring-np-string-rating")
        {
            if (functionId == "credit-history")
            {
                result = new XElement(requestXml);
            }
            if (functionId == "negative-ext")
            {
                result = new XElement(requestXml);
                var parameters = serviceParameters?.Elements("parameters")?.Where(x => x.Attribute("sub-id")?.Value == functionId).FirstOrDefault();
                if (parameters == null)
                {
                    parameters = serviceParameters?.Elements("parameters")?.Where(x => x.Attribute("sub-id") == null).FirstOrDefault();
                }
                string loginExt = parameters?.Attribute("login")?.Value;
                string passwordExt = parameters?.Attribute("password")?.Value;
                string versionNegativeList = parameters?.Attribute("version-negative-list")?.Value ?? "1";
                if (!string.IsNullOrEmpty(loginExt) && !string.IsNullOrEmpty(passwordExt))
                {
                    AddAttribute(result, "login", loginExt);
                    AddAttribute(result, "password", passwordExt);
                    AddAttribute(result, "version-negative-list", versionNegativeList);
                }
            }

        }
        #endregion

        #region prescoring-np-string-rating(rsb)/employer-rating
        if ((serviceName == "prescoring-np-string-rating" && functionId == "rsb") || (serviceName == "employer-rating"))
        {
            var employerElement = requestXml.Element("BODY").Element("NaturalPersonSubject").Element("Employer");
            if (employerElement == null)
                employerElement = requestXml.Element("BODY").Element("LegalPersonSubject");
            var employer = SerializeHelper.Deserialize<tLegalPerson>(employerElement.ToString());
            var employerAddress = employer.Address?[0];
            var employerName = employer.Title.Name.FullName ?? employer.Title.Name.ShortName;
            var employerIndividualTaxpayerNumber = employer.Title.IndividualTaxpayerNumber;
            var employerPrimaryStateRegistrationNumber = employer.Title.PrimaryStateRegistrationNumber;
            var employerPhone = employer.Phone?[0].Number;

            string employerRegion = "";

            employerRegion = RegionDictionary.getName(employerAddress?.Region.ID);
            string employerDistrict = employerAddress?.District?.Caption;
            string employerDistrictExt = employerAddress?.District?.Ext;
            string employerCity = employerAddress?.City?.Caption;
            string employerCityExt = employerAddress?.City?.Ext;
            string employerSettlement = employerAddress?.Village?.Caption;
            string employerSettlementExt = employerAddress?.Village?.Ext;
            string employerStreet = employerAddress?.StreetAddress?.Street?.Caption;
            string employerStreetExt = employerAddress?.StreetAddress?.Street?.Ext;
            string employerHouse = employerAddress?.StreetAddress?.HouseNum;
            string employerKorpus = employerAddress?.StreetAddress?.BuildingNum;
            string employerStr = employerAddress?.StreetAddress?.BuildingSymbol;
            string employerOf = employerAddress?.StreetAddress?.FlatNum;
            if (serviceName == "employer-rating" && version == "02.00")
            {
                requestDoc = new XDocument(
                    new XElement("Company",
                        new XElement("Name", employerName)));
                if (!string.IsNullOrEmpty(employerCity) || !string.IsNullOrEmpty(employerRegion) || !string.IsNullOrEmpty(employerSettlement))
                {
                    var adsressElement = new XElement("Address");
                    requestDoc.Root.Add(adsressElement);
                    if (!string.IsNullOrEmpty(employerCity))
                    {
                        adsressElement.Add(new XElement("City", employerCity));
                    }
                    else if (!string.IsNullOrEmpty(employerRegion))
                    {
                        adsressElement.Add(new XElement("City", employerRegion));
                    }
                    if (!string.IsNullOrEmpty(employerSettlement))
                    {
                        adsressElement.Add(new XElement("City", employerSettlement));
                    }
                }
            }
            else
            {
                var envelope = new A2A.PrescoringXml.Envelope();
                envelope.Body = new A2A.PrescoringXml.EnvelopeBody();
                envelope.Body.Login = serviceParameters.Element("parameters")?.Attribute("login")?.Value;
                envelope.Body.Password = serviceParameters.Element("parameters")?.Attribute("Password")?.Value;
                if (serviceName == "prescoring-lp-string-rating")
                    envelope.Body.ResourceId = "17";
                else if (serviceName == "employer-rating" && string.IsNullOrEmpty(version))
                    envelope.Body.ResourceId = "175";
                else if (serviceName == "prescoring-lp-string-rating" && version == "02.00")
                    envelope.Body.ResourceId = "176";
                else
                    envelope.Body.ResourceId = "";
                envelope.Body.Request = new A2A.PrescoringXml.Request();
                envelope.Body.Request.Request1 = new A2A.PrescoringXml.Request1()
                {
                    CompanyName = employerName,
                    INN = employerIndividualTaxpayerNumber,
                    RegNum = employerPrimaryStateRegistrationNumber,
                    RegPhone = employerPhone,
                    Reg_Region = employerRegion,
                    Reg_District = employerDistrict,
                    Reg_DistrictExt = employerDistrictExt,
                    Reg_City = employerCity,
                    Reg_CityExt = employerCityExt,
                    Reg_Settlement = employerSettlement,
                    Reg_SettlementExt = employerSettlementExt,
                    Reg_Street = employerStreet,
                    Reg_StreetExt = employerStreetExt,
                    Reg_House = employerHouse,
                    Reg_Korpus = employerKorpus,
                    Reg_Str = employerStr,
                    Reg_Of = employerOf
                };
                requestDoc = XDocument.Parse(SerializeHelper.SerializeUtf8(envelope));
            }
        }
        #endregion

        #region prescoring-lp-string-rating(rscb)
        if (serviceName == "prescoring-lp-string-rating" && functionId == "rscb")
        {
            result = new XElement(requestXml);
        }
        #endregion

        #region verification
        if (serviceName == "verification")
        {
            result = new XElement(requestXml);
            string verificationServiceMode = serviceParameters.Element("parameters")?.Attribute("mode")?.Value;
            if (!string.IsNullOrEmpty(verificationServiceMode))
            {
                AddAttribute(result, "mode", verificationServiceMode);
            }
        }
        #endregion

        #region tax-service-request
        if (serviceName == "tax-service-request")
        {
            result = new XElement(requestXml);
            string checkMassReg = serviceParameters.Element("parameters")?.Attribute("check-mass-reg")?.Value;
            string oldResponseVersion = serviceParameters.Element("parameters")?.Attribute("check-mass-reg")?.Value;
            if (!string.IsNullOrEmpty(checkMassReg) && checkMassReg.In("1", "true"))
            {
                AddAttribute(result, "check-mass-reg", "true");
            }
            if (!string.IsNullOrEmpty(oldResponseVersion) && oldResponseVersion.In("1", "true"))
            {
                AddAttribute(result, "old-response-version", "true");
            }
        }
        #endregion

        #region tax-service-request-ie
        if (serviceName == "tax-service-request-ie")
        {
            result = new XElement(requestXml);
        }
        #endregion

        #region dispatch-bureau-account
        if (serviceName == "dispatch-bureau-account")
        {
            result = new XElement(requestXml);
        }
        #endregion

        #region credit-report-for-subject/credit-report-for-subject-by-user/credit-report-with-score-for-subject-by-user/credit-report-for-financial-manager/credit-report-for-state-by-user/request-of-credit-report-for-subject-by-user
        if (serviceName.In("credit-report-for-subject", "credit-report-for-subject-by-user", "credit-report-with-score-for-subject-by-user", "credit-report-for-financial-manager", "credit-report-for-state-by-user", "request-of-credit-report-for-subject-by-user"))
        {
            result = new XElement(requestXml);
            result.Element("HEADER").Element("UserID").Attribute("ExternalID")?.Remove();
            var useFacsimile = serviceParameters.Element("parameters")?.Attribute("use-facsimile")?.Value;
            if (!string.IsNullOrEmpty(useFacsimile))
            {
                AddAttribute(result, "use-facsimile", useFacsimile);
            }
        }
        #endregion

        #region previous-requests
        if (serviceName == "previous-requests")
        {
            result = new XElement(requestXml);
        }
        #endregion

        #region payment-history
        if (serviceName == "payment-history")
        {
            result = new XElement(requestXml);
        }
        #endregion

        #region fms-document-check
        if (serviceName == "fms-document-check")
        {
            result = new XElement(requestXml);
        }
        #endregion

        #region fbs-debt-request
        if (serviceName == "fbs-debt-request")
        {
            result = new XElement(requestXml);
        }
        #endregion

        #region tax-service-debt-request
        if (serviceName == "tax-service-debt-request")
        {
            result = new XElement(requestXml);
        }
        #endregion

        #region bureau-rating
        if (serviceName == "bureau-rating")
        {
            result = new XElement(requestXml);
        }
        #endregion

        #region equifax-rating
        if (serviceName == "equifax-rating")
        {
            result = new XElement(requestXml);
        }
        #endregion

        #region fraud-check
        if (serviceName == "fraud-check")
        {
            string lastName = requestXml.Element("BODY").Element("NaturalPersonSubject").Element("Title").Attribute("LastName")?.Value;
            string firstName = requestXml.Element("BODY").Element("NaturalPersonSubject").Element("Title").Attribute("FirstName")?.Value;
            string middleName = requestXml.Element("BODY").Element("NaturalPersonSubject").Element("Title").Attribute("MiddleName")?.Value;
            string birthDate = requestXml.Element("BODY").Element("NaturalPersonSubject").Attribute("BirthDate")?.Value;
            string docSer = requestXml.Element("BODY").Element("NaturalPersonSubject").Element("IdentificationDocument").Attribute("DocSer")?.Value.Replace(" ", "");
            string docNum = requestXml.Element("BODY").Element("NaturalPersonSubject").Element("IdentificationDocument").Attribute("DocNum")?.Value;

            var envelope = new A2A.FraudXml.Envelope();
            envelope.Body = new A2A.FraudXml.EnvelopeBody();

            var param = serviceParameters.Elements("parameters").Where(x => x.Attribute("sub-id").Value == functionId || x.Attribute("sub-id") == null).FirstOrDefault();

            envelope.Body.ResourceId = "37";
            envelope.Body.Login = param.Attribute("login").Value;
            envelope.Body.Password = param.Attribute("password").Value;
            envelope.Body.Request = new A2A.FraudXml.Request();
            envelope.Body.Request.Request1 = new A2A.FraudXml.Request1();
            envelope.Body.Request.Request1.Person = new A2A.FraudXml.RequestPerson()
            {
                LastName = lastName,
                FirstName = firstName,
                MiddleName = middleName,
                BirthDate = birthDate,
                DocSer = docSer,
                DocNum = docNum
            };

        }
        #endregion

        #region ubki-rating
        if (serviceName == "ubki-rating")
        {
            result = new XElement(requestXml);
        }
        #endregion

        #region pd-scoring
        if (serviceName == "pd-scoring")
        {
            result = new XElement(requestXml);
        }
        #endregion

        #region credit-score-for-subject-by-user
        if (serviceName == "credit-score-for-subject-by-user")
        {
            result = new XElement(requestXml);
        }
        #endregion

        #region identification
        if (serviceName == "identification")
        {
            result = new XElement(requestXml);
        }
        #endregion

        #region credit-report-for-subject-from-nbch-by-user
        if (serviceName == "credit-report-for-subject-from-nbch-by-user")
        {
            result = new XElement(requestXml);
        }
        #endregion

        #region credit-report-for-subject-from-equifax-by-user
        if (serviceName == "credit-report-for-subject-from-equifax-by-user")
        {
            result = new XElement(requestXml);
        }
        #endregion

        #region fbs-debt-request-score
        if (serviceName == "fbs-debt-request-score")
        {
            result = new XElement(requestXml);
        }
        #endregion

        if (result != null)
            requestDoc = XDocument.Parse(SerializeHelper.SerializeUtf8(result));
        //В SQL процедуре описка, из-за чего код ниже не работает
        //var addParameters = serviceParameters?.Elements("parameters")?.Where(x => x.Attribute("sub-id")?.Value == functionId).FirstOrDefault();
        //if (addParameters == null)
        //{
        //    addParameters = serviceParameters?.Elements("parameters")?.Where(x => x.Attribute("sub-id") == null).FirstOrDefault();
        //}
        //if (addParameters != null)
        //    requestDoc.Root.AddFirst(addParameters);
        return requestDoc.Root;

    }

    public class Service
    {
        public string id;
        public bool isRequested = true;
        public string subId;
        public string subRequest;
        public XElement subRequestElement;
        public string access;
        public long paymentTicketId;
        public string certificateUsage;
        public string certificateSerialNumber;
        public string httpAddress;
        public string httpTimeoutMSec;
        public string dataType;
        public string inputEncoding;
        public string outputEncoding;
        public XElement requestData;
    }

    static void AddAttribute(XElement xElement, string name, string value)
    {
        if (!string.IsNullOrEmpty(value))
        {
            if (xElement.Attribute(name) == null)
                xElement.Add(new XAttribute(name, value));
            else
                xElement.Attribute(name).Value = value;
        }
    }
}