using CAdESCOM;
using CAPICOM;
using Serilog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Formats.Asn1;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;

namespace CryptoLibrary
{
    public static class CryptoHelper
    {
        /// <summary>
        /// OID атрибута messageDigest (хэш подписываемых данных)
        /// </summary>
        private const string MessageDigestOid = "1.2.840.113549.1.9.4";

        /// <summary>
        /// OID расширения сертификата "Политики сертификата" (Certificate Policies)
        /// </summary>
        private const string CertificatePoliciesOid = "2.5.29.32";

        /// <summary>
        /// OID'ы политик класса СКЗИ (КС1/КС2/КС3), которые аккредитованные УЦ указывают
        /// только в квалифицированных сертификатах (УКЭП) согласно требованиям 63-ФЗ
        /// </summary>
        private static readonly HashSet<string> QualifiedCertificatePolicyOids = new HashSet<string>
        {
            "1.2.643.100.113.1",
            "1.2.643.100.113.2",
            "1.2.643.100.113.3",
        };

        /// <summary>
        /// OID атрибута ОГРН в Subject сертификата
        /// </summary>
        private const string OgrnOid = "1.2.643.100.1";

        /// <summary>
        /// OID атрибута ОГРНИП в Subject сертификата (для сертификатов ИП)
        /// </summary>
        private const string OgrnipOid = "1.2.643.100.5";

        static public ValidationResult ValidateBody(byte[] message, string certificateSerialNumber)
        {
            using (SqlConnection connectionServices = new SqlConnection(ConfigurationManager.ConnectionStrings["bureauUsers"].ConnectionString))
            {
                connectionServices.Open();

                ValidationResult result = new ValidationResult();

                using (SqlCommand command = connectionServices.CreateCommand())
                {
                    command.CommandText = @"Select legalPersonId from td_certificates where serialNumber=@serialNumber and Active=1";
                    command.Parameters.Add(new SqlParameter("@serialNumber", certificateSerialNumber));
                    result.UserId = command.ExecuteScalar()?.ToString();
                }

                var messageString = Encoding.UTF8.GetString(message).Replace(" ", "");

                foreach (var creditReportValue in ConfigurationManager.AppSettings["credit-report-attribute-values"].Split(';'))
                {
                    if (messageString.Contains($@"{ConfigurationManager.AppSettings["credit-report-attribute"]}=""{creditReportValue}"""))
                        result.IsCreditRequest = true;
                }

                if (!result.IsCreditRequest)
                {
                    result.CertificateCheckResult = true;
                    result.DecrytedBody = message;
                    return result;
                }

                if (!result.UserId.In(ConfigurationManager.AppSettings["credit-report-user-ids"].Split(';')))
                {
                    result.CertificateCheckResult = true;
                    result.DecrytedBody = message;
                    return result;
                }

                result.IsSignNeeded = true;

                if (string.IsNullOrEmpty(certificateSerialNumber))
                {
                    result.CertificateCheckResult = false;
                    return result;
                }
                var signCheckResult = CheckAttachedSignature(message);
                if (signCheckResult == null)
                {
                    result.CertificateCheckResult = false;
                    return result;
                }
                result.DecrytedBody = signCheckResult.DecodedBody;
                if (signCheckResult.CertificateCollection[0].SerialNumber == certificateSerialNumber.Replace("-", "").ToUpper())
                {
                    result.CertificateCheckResult = true;
                    return result;
                }

                using (SqlCommand command = connectionServices.CreateCommand())
                {
                    command.CommandText = @"Select 'OK' from td_certificates cert1 join td_certificates cert2
                                                                                       on cert1.legalPersonId = cert2.legalPersonId
                                                                                       where cert1.serialNumber=@serialNumber1 and cert2.serialNumber=@serialNumber2 and cert1.Active=1 and cert2.Active=1";
                    command.Parameters.Add(new SqlParameter("@serialNumber1", certificateSerialNumber));
                    string signCertificateSerial = String.Join("-", Regex.Split(signCheckResult.CertificateCollection[0].SerialNumber, @"(?<=\G.{2})")).ToLower().Trim('-');
                    command.Parameters.Add(new SqlParameter("@serialNumber2", signCertificateSerial));
                    if (command.ExecuteScalar()?.ToString() != "OK")
                    {
                        result.CertificateCheckResult = false;
                        return result;
                    }
                    result.CertificateCheckResult = true;
                    return result;
                }
            }
        }

        static CheckAttachedSignatureResult CheckAttachedSignature(byte[] signeddata)
        {
            try
            {
                var result = new CheckAttachedSignatureResult();
                SignedCms signedCms = new SignedCms();

                signedCms.Decode(signeddata);
                result.DecodedBody = signedCms.ContentInfo.Content;

                signedCms.CheckSignature(true);

                if (signedCms.Certificates.Count != 0)
                    result.CertificateCollection = signedCms.Certificates;
                else
                    return null;
                return result;
            }
            catch
            {
                //В случае ошибки возвращаем null, который обрабатывается уровнем выше. Возможно стоит переделать и обрабатывать исключение уровнем выше.
                return null;
            }
        }

        /// <summary>
        /// Определяет, является ли сертификат квалифицированным (УКЭП): по требованиям 63-ФЗ
        /// аккредитованные УЦ указывают в квалифицированных сертификатах класс СКЗИ
        /// (OID 1.2.643.100.113.1/.2/.3) в расширении Certificate Policies
        /// </summary>
        private static bool IsQualifiedCertificate(X509Certificate2 certificate)
        {
            try
            {
                var extension = certificate.Extensions[CertificatePoliciesOid];
                if (extension == null)
                    return false;

                var policies = new AsnReader(extension.RawData, AsnEncodingRules.DER).ReadSequence();
                while (policies.HasData)
                {
                    var policyInformation = policies.ReadSequence();
                    var policyOid = policyInformation.ReadObjectIdentifier();
                    if (QualifiedCertificatePolicyOids.Contains(policyOid))
                        return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Извлекает ОГРН (или ОГРНИП) из Subject сертификата
        /// </summary>
        private static string GetOgrn(X509Certificate2 certificate)
        {
            try
            {
                var rdnSequence = new AsnReader(certificate.SubjectName.RawData, AsnEncodingRules.DER).ReadSequence();
                while (rdnSequence.HasData)
                {
                    var relativeDistinguishedName = rdnSequence.ReadSetOf();
                    while (relativeDistinguishedName.HasData)
                    {
                        var attributeTypeAndValue = relativeDistinguishedName.ReadSequence();
                        var attributeOid = attributeTypeAndValue.ReadObjectIdentifier();
                        if (attributeOid != OgrnOid && attributeOid != OgrnipOid)
                            continue;

                        var valueTag = attributeTypeAndValue.PeekTag();
                        return attributeTypeAndValue.ReadCharacterString((UniversalTagNumber)valueTag.TagValue);
                    }
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        public static byte[] Decrypt(byte[] body)
        {
            EnvelopedCms envelopedCms = new EnvelopedCms();
            envelopedCms.Decode(body);
            envelopedCms.Decrypt();
            return envelopedCms.ContentInfo.Content;
        }

        public static Result<byte[]> RemoveSign(byte[] body, ILogger log)
        {
            SignedCms signedCms = new SignedCms();
            try
            {
                signedCms.Decode(body);
            }
            catch (Exception ex)
            {
                return Result<byte[]>.Failure("Ошибка снятия подписи " + ex.Message);
            }

            var signerCertificate = signedCms.SignerInfos[0].Certificate;
            if (signerCertificate != null)
            {
                var signatureType = IsQualifiedCertificate(signerCertificate) ? "УКЭП" : "УНЭП";
                var signerOgrn = GetOgrn(signerCertificate);
                log.Information("Файл КИ подписан с помощью {SignatureType}, ОГРН из сертификата подписи {SignerOgrn}, с серийным номером {SignCertificateSerialNumber}", 
                    signatureType, 
                    signerOgrn,
                    signerCertificate.SerialNumber);
            }

            var hashAttribute = (signedCms.SignerInfos[0].SignedAttributes?.Cast<CryptographicAttributeObject>())
                .FirstOrDefault(x => x.Oid?.Value == MessageDigestOid);

            if (hashAttribute == null)
            {
                return Result<byte[]>.Failure("Атрибут с хэшом в подписи отсутствует");
            }

            try
            {
                var seq = new AsnReader(hashAttribute.Values[0].RawData, AsnEncodingRules.DER).ReadOctetString();
                var dataHashFromSignature = BitConverter.ToString(seq).Replace("-", "").ToUpper();
                HashAlgorithmType hashAlgorithmType = signedCms.SignerInfos[0].SignatureAlgorithm.Value switch
                {
                    "1.2.643.7.1.1.1.1" => HashAlgorithmType.Gost_256,
                    "1.2.643.7.1.1.1.2" => HashAlgorithmType.Gost_512,
                    _ => throw new Exception($"Неизвестный алгоритм подписи {signedCms.SignerInfos[0].SignatureAlgorithm.Value}")
                };
                var dataHash = GetHash(signedCms.ContentInfo.Content, hashAlgorithmType);
                if (dataHashFromSignature != dataHash)
                {
                    return Result<byte[]>.Failure($"Хэш из атрибута подписи({dataHashFromSignature}) не равен хэшу подисанных данных({dataHash})");
                }
            }
            catch (Exception ex)
            {
                return Result<byte[]>.Failure("Ошибка получения хэша из атрибута подписи " + ex.Message);
            }

            try
            {
                //Получаем штамп времени
                var timeStampAttribute = signedCms.SignerInfos[0].UnsignedAttributes?.Cast<CryptographicAttributeObject>().Where(x => x.Oid?.Value == "1.2.840.113549.1.9.16.2.14").FirstOrDefault();
                if (timeStampAttribute == null || timeStampAttribute.Values.Count == 0 || timeStampAttribute.Values[0].RawData.Length == 0)
                {
                    return Result<byte[]>.Failure("В подписи отсутствует штамп доверенного времени");
                }

                //Получаем информацию из штампа времени
                TimeStampInfo timeStampInfo;
                try
                {
                    timeStampInfo = ExtractTimeStampInfo(timeStampAttribute.Values[0].RawData);
                }
                catch (Exception ex)
                {
                    return Result<byte[]>.Failure("В подписи произошла ошибка разбора штампа доверенного времени");
                }

                //Записываем дату из штампа времени в результат
                //Надо потом ее как-то обработать.
                //result.TrustedTime = timeStampInfo.TrustedTime;

                //Проверяем хэш в штампе времени
                var signatureHash = GetHash(signedCms.SignerInfos[0].GetSignature(), timeStampInfo.HashAlgorithmType);
                if (signatureHash != timeStampInfo.SignatureHash)
                {
                    return Result<byte[]>.Failure($"В подписи хэш в штампе доверенного времени ({signatureHash}) отличается от хэша подписи ({timeStampInfo.SignatureHash})");
                }

                //Проверяем дату в штампе времени
                if (timeStampInfo.TrustedTime.AddHours(24) < DateTime.Now)
                {
                    return Result<byte[]>.Failure($"В подписи дата в штампе времени ({timeStampInfo.TrustedTime}) отстает от текущей более чем на 24 часа");
                }
            }
            catch (Exception ex)
            {
                return Result<byte[]>.Failure("В подписи произошла ошибка разбора штампа доверенного времени");
            }

            return Result<byte[]>.Success(signedCms.ContentInfo.Content);
        }


        public static byte[] SignAttached(X509Certificate2 certificate, byte[] dataToSign)
        {
            ContentInfo contentInfo = new ContentInfo(dataToSign);
            SignedCms cms = new SignedCms(contentInfo, false);
            CmsSigner signer = new CmsSigner(certificate);
            cms.ComputeSignature(signer, false);
            return cms.Encode();
        }

        public static X509Certificate2 GetCertificateByThumbPrint(string thumbprint)
        {
            using (X509Store myStore = new X509Store(StoreName.My, StoreLocation.LocalMachine))
            {
                myStore.Open(OpenFlags.ReadOnly);
                X509Certificate2Collection certificates = myStore.Certificates
                    .Find(X509FindType.FindByThumbprint, thumbprint, false);

                if (certificates.Count != 1)
                    throw new Exception("Сертификат не найден");

                return certificates[0];
            }
        }

        public enum HashAlgorithmType
        {
            Gost_256,
            Gost_512
        }

        /// <summary>
        /// Полученние данных из метки времени
        /// </summary>
        private static TimeStampInfo ExtractTimeStampInfo(byte[] timeStampAttributeData)
        {
            var decodeResult = DecodeSignature(timeStampAttributeData);
            if (!decodeResult.IsSuccess)
            {
                throw new Exception("Ошибка снятия подписи с штампа доверенного времени " + decodeResult.Error);
            }
            var timeStampData = decodeResult.Value.ContentInfo.Content;
            try
            {
                return ReadTimeStampInfo(timeStampData);
            }
            catch (HashAlgorithmException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new Exception("Ошибка разбора данных из штампа доверенного времени", ex);
            }
        }

        private static TimeStampInfo ReadTimeStampInfo(byte[] timeStampData)
        {
            TimeStampInfo timeStampInfo = new TimeStampInfo();
            var sequence = new AsnReader(timeStampData, AsnEncodingRules.DER).ReadSequence();
            sequence.ReadInteger();
            sequence.ReadObjectIdentifier();
            var messageImprint = sequence.ReadSequence();
            var hashInfo = messageImprint.ReadSequence();
            var hashAlgorithmId = hashInfo.ReadObjectIdentifier();
            switch (hashAlgorithmId)
            {
                case "1.2.643.7.1.1.2.2":
                    timeStampInfo.HashAlgorithmType = HashAlgorithmType.Gost_256; break;
                case "1.2.643.7.1.1.2.3":
                    timeStampInfo.HashAlgorithmType = HashAlgorithmType.Gost_512; break;
                default:
                    throw new HashAlgorithmException($"Неизвестный алгоритм хэширования подписи в штампе времени ({hashAlgorithmId})");
            }
            var signaturehashData = messageImprint.ReadOctetString();
            timeStampInfo.SignatureHash = BitConverter.ToString(signaturehashData).Replace("-", "").ToUpper();
            var serialNumber = sequence.ReadInteger().ToString();
            timeStampInfo.TrustedTime = sequence.ReadGeneralizedTime();
            return timeStampInfo;
        }

        private class HashAlgorithmException : Exception
        {
            public HashAlgorithmException(string message) : base(message) { }
        }

        static string GetHash(byte[] dataBytes, HashAlgorithmType hashAlgorithmType)
        {
            CPHashedData hashedData = new CPHashedData();
            switch (hashAlgorithmType)
            {
                case HashAlgorithmType.Gost_256: { hashedData.Algorithm = (CAPICOM_HASH_ALGORITHM)CADESCOM_HASH_ALGORITHM.CADESCOM_HASH_ALGORITHM_CP_GOST_3411_2012_256; break; }
                case HashAlgorithmType.Gost_512: { hashedData.Algorithm = (CAPICOM_HASH_ALGORITHM)CADESCOM_HASH_ALGORITHM.CADESCOM_HASH_ALGORITHM_CP_GOST_3411_2012_512; break; }
                default: throw new Exception("Неизвестный алгоритм хэширования");
            }

            hashedData.DataEncoding = CADESCOM_CONTENT_ENCODING_TYPE.CADESCOM_BASE64_TO_BINARY;
            string base64Data = Convert.ToBase64String(dataBytes);
            hashedData.Hash(base64Data);
            return hashedData.Value.ToUpper();
        }

        public static Result<SignedCms> DecodeSignature(byte[] bytes)
        {
            var signedCms = new SignedCms();
            try
            {
                signedCms.Decode(bytes);
                return Result<SignedCms>.Success(signedCms);
            }
            catch (Exception ex)
            {
                return Result<SignedCms>.Failure(ex.Message);
            }
        }

        public class CheckAttachedSignatureResult
        {
            public X509Certificate2Collection CertificateCollection { get; set; }
            public byte[] DecodedBody { get; set; }
        }

        public class TimeStampInfo
        {
            public DateTimeOffset TrustedTime { get; set; }
            public HashAlgorithmType HashAlgorithmType { get; set; }
            public string? SignatureHash { get; set; }
        }

        public class ValidationResult
        {
            public bool IsCreditRequest = false;
            public bool IsSignNeeded = false;
            public byte[] DecrytedBody;
            public bool CertificateCheckResult;
            public string UserId;
        }

        public class ValidateSignatureResponse
        {
            public bool IsValid { get; set; }
            public string Error { get; set; }
            public DateTimeOffset? TrustedTime { get; set; }
        }
    }
}
