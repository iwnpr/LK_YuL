using Application_lib;
using System.Xml.Linq;
using System.Xml.XPath;

namespace Services_lib
{
    /// <summary>
    /// Сервис расчета рейтинга
    /// </summary>
    public class ScoringService() : IScoringReportService
    {
        private readonly XDocument _currency = XDocument.Parse(@"<?xml version=""1.0"" encoding=""utf-8""?>
<soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"">
    <soap:Body>
        <GetCursOnDateXMLResponse xmlns=""http://web.cbr.ru/"">
            <GetCursOnDateXMLResult>
                <ValuteData OnDate=""20240320"" xmlns="""">
                    <ValuteCursOnDate>
                        <Vname>Австралийский доллар                                                                                                                                                                                                                                          </Vname>
                        <Vnom>1</Vnom>
                        <Vcurs>60.2132</Vcurs>
                        <Vcode>36</Vcode>
                        <VchCode>AUD</VchCode>
                        <VunitRate>60.2132</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Азербайджанский манат                                                                                                                                                                                                                                         </Vname>
                        <Vnom>1</Vnom>
                        <Vcurs>54.2496</Vcurs>
                        <Vcode>944</Vcode>
                        <VchCode>AZN</VchCode>
                        <VunitRate>54.2496</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Фунт стерлингов Соединенного королевства                                                                                                                                                                                                                      </Vname>
                        <Vnom>1</Vnom>
                        <Vcurs>117.4292</Vcurs>
                        <Vcode>826</Vcode>
                        <VchCode>GBP</VchCode>
                        <VunitRate>117.4292</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Армянский драм                                                                                                                                                                                                                                                </Vname>
                        <Vnom>100</Vnom>
                        <Vcurs>22.9831</Vcurs>
                        <Vcode>51</Vcode>
                        <VchCode>AMD</VchCode>
                        <VunitRate>0.229831</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Белорусский рубль                                                                                                                                                                                                                                             </Vname>
                        <Vnom>1</Vnom>
                        <Vcurs>28.5021</Vcurs>
                        <Vcode>933</Vcode>
                        <VchCode>BYN</VchCode>
                        <VunitRate>28.5021</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Болгарский лев                                                                                                                                                                                                                                                </Vname>
                        <Vnom>1</Vnom>
                        <Vcurs>51.3596</Vcurs>
                        <Vcode>975</Vcode>
                        <VchCode>BGN</VchCode>
                        <VunitRate>51.3596</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Бразильский реал                                                                                                                                                                                                                                              </Vname>
                        <Vnom>1</Vnom>
                        <Vcurs>18.4003</Vcurs>
                        <Vcode>986</Vcode>
                        <VchCode>BRL</VchCode>
                        <VunitRate>18.4003</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Венгерский форинт                                                                                                                                                                                                                                             </Vname>
                        <Vnom>100</Vnom>
                        <Vcurs>25.2524</Vcurs>
                        <Vcode>348</Vcode>
                        <VchCode>HUF</VchCode>
                        <VunitRate>0.252524</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Вьетнамский донг                                                                                                                                                                                                                                              </Vname>
                        <Vnom>10000</Vnom>
                        <Vcurs>38.4396</Vcurs>
                        <Vcode>704</Vcode>
                        <VchCode>VND</VchCode>
                        <VunitRate>0.00384396</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Гонконгский доллар                                                                                                                                                                                                                                            </Vname>
                        <Vnom>1</Vnom>
                        <Vcurs>11.8115</Vcurs>
                        <Vcode>344</Vcode>
                        <VchCode>HKD</VchCode>
                        <VunitRate>11.8115</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Грузинский лари                                                                                                                                                                                                                                               </Vname>
                        <Vnom>1</Vnom>
                        <Vcurs>34.0336</Vcurs>
                        <Vcode>981</Vcode>
                        <VchCode>GEL</VchCode>
                        <VunitRate>34.0336</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Датская крона                                                                                                                                                                                                                                                 </Vname>
                        <Vnom>1</Vnom>
                        <Vcurs>13.4701</Vcurs>
                        <Vcode>208</Vcode>
                        <VchCode>DKK</VchCode>
                        <VunitRate>13.4701</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Дирхам ОАЭ                                                                                                                                                                                                                                                    </Vname>
                        <Vnom>1</Vnom>
                        <Vcurs>25.1121</Vcurs>
                        <Vcode>784</Vcode>
                        <VchCode>AED</VchCode>
                        <VunitRate>25.1121</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Доллар США                                                                                                                                                                                                                                                    </Vname>
                        <Vnom>1</Vnom>
                        <Vcurs>92.2243</Vcurs>
                        <Vcode>840</Vcode>
                        <VchCode>USD</VchCode>
                        <VunitRate>92.2243</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Евро                                                                                                                                                                                                                                                          </Vname>
                        <Vnom>1</Vnom>
                        <Vcurs>100.1047</Vcurs>
                        <Vcode>978</Vcode>
                        <VchCode>EUR</VchCode>
                        <VunitRate>100.1047</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Египетский фунт                                                                                                                                                                                                                                               </Vname>
                        <Vnom>10</Vnom>
                        <Vcurs>19.5890</Vcurs>
                        <Vcode>818</Vcode>
                        <VchCode>EGP</VchCode>
                        <VunitRate>1.9589</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Индийская рупия                                                                                                                                                                                                                                               </Vname>
                        <Vnom>10</Vnom>
                        <Vcurs>11.1456</Vcurs>
                        <Vcode>356</Vcode>
                        <VchCode>INR</VchCode>
                        <VunitRate>1.11456</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Индонезийская рупия                                                                                                                                                                                                                                           </Vname>
                        <Vnom>10000</Vnom>
                        <Vcurs>58.8465</Vcurs>
                        <Vcode>360</Vcode>
                        <VchCode>IDR</VchCode>
                        <VunitRate>0.00588465</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Казахстанский тенге                                                                                                                                                                                                                                           </Vname>
                        <Vnom>100</Vnom>
                        <Vcurs>20.5262</Vcurs>
                        <Vcode>398</Vcode>
                        <VchCode>KZT</VchCode>
                        <VunitRate>0.205262</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Канадский доллар                                                                                                                                                                                                                                              </Vname>
                        <Vnom>1</Vnom>
                        <Vcurs>68.1075</Vcurs>
                        <Vcode>124</Vcode>
                        <VchCode>CAD</VchCode>
                        <VunitRate>68.1075</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Катарский риал                                                                                                                                                                                                                                                </Vname>
                        <Vnom>1</Vnom>
                        <Vcurs>25.3363</Vcurs>
                        <Vcode>634</Vcode>
                        <VchCode>QAR</VchCode>
                        <VunitRate>25.3363</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Киргизский сом                                                                                                                                                                                                                                                </Vname>
                        <Vnom>10</Vnom>
                        <Vcurs>10.3032</Vcurs>
                        <Vcode>417</Vcode>
                        <VchCode>KGS</VchCode>
                        <VunitRate>1.03032</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Китайский юань                                                                                                                                                                                                                                                </Vname>
                        <Vnom>1</Vnom>
                        <Vcurs>12.7729</Vcurs>
                        <Vcode>156</Vcode>
                        <VchCode>CNY</VchCode>
                        <VunitRate>12.7729</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Молдавский лей                                                                                                                                                                                                                                                </Vname>
                        <Vnom>10</Vnom>
                        <Vcurs>52.1681</Vcurs>
                        <Vcode>498</Vcode>
                        <VchCode>MDL</VchCode>
                        <VunitRate>5.21681</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Новозеландский доллар                                                                                                                                                                                                                                         </Vname>
                        <Vnom>1</Vnom>
                        <Vcurs>56.0170</Vcurs>
                        <Vcode>554</Vcode>
                        <VchCode>NZD</VchCode>
                        <VunitRate>56.017</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Норвежская крона                                                                                                                                                                                                                                              </Vname>
                        <Vnom>10</Vnom>
                        <Vcurs>86.9212</Vcurs>
                        <Vcode>578</Vcode>
                        <VchCode>NOK</VchCode>
                        <VunitRate>8.69212</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Польский злотый                                                                                                                                                                                                                                               </Vname>
                        <Vnom>1</Vnom>
                        <Vcurs>23.1336</Vcurs>
                        <Vcode>985</Vcode>
                        <VchCode>PLN</VchCode>
                        <VunitRate>23.1336</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Румынский лей                                                                                                                                                                                                                                                 </Vname>
                        <Vnom>1</Vnom>
                        <Vcurs>20.1095</Vcurs>
                        <Vcode>946</Vcode>
                        <VchCode>RON</VchCode>
                        <VunitRate>20.1095</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>СДР (специальные права заимствования)                                                                                                                                                                                                                         </Vname>
                        <Vnom>1</Vnom>
                        <Vcurs>122.8077</Vcurs>
                        <Vcode>960</Vcode>
                        <VchCode>XDR</VchCode>
                        <VunitRate>122.8077</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Сингапурский доллар                                                                                                                                                                                                                                           </Vname>
                        <Vnom>1</Vnom>
                        <Vcurs>68.8190</Vcurs>
                        <Vcode>702</Vcode>
                        <VchCode>SGD</VchCode>
                        <VunitRate>68.819</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Таджикский сомони                                                                                                                                                                                                                                             </Vname>
                        <Vnom>10</Vnom>
                        <Vcurs>84.1670</Vcurs>
                        <Vcode>972</Vcode>
                        <VchCode>TJS</VchCode>
                        <VunitRate>8.4167</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Таиландский бат                                                                                                                                                                                                                                               </Vname>
                        <Vnom>10</Vnom>
                        <Vcurs>25.6045</Vcurs>
                        <Vcode>764</Vcode>
                        <VchCode>THB</VchCode>
                        <VunitRate>2.56045</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Турецкая лира                                                                                                                                                                                                                                                 </Vname>
                        <Vnom>10</Vnom>
                        <Vcurs>28.5755</Vcurs>
                        <Vcode>949</Vcode>
                        <VchCode>TRY</VchCode>
                        <VunitRate>2.85755</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Новый туркменский манат                                                                                                                                                                                                                                       </Vname>
                        <Vnom>1</Vnom>
                        <Vcurs>26.3498</Vcurs>
                        <Vcode>934</Vcode>
                        <VchCode>TMT</VchCode>
                        <VunitRate>26.3498</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Узбекский сум                                                                                                                                                                                                                                                 </Vname>
                        <Vnom>10000</Vnom>
                        <Vcurs>73.4278</Vcurs>
                        <Vcode>860</Vcode>
                        <VchCode>UZS</VchCode>
                        <VunitRate>0.00734278</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Украинская гривна                                                                                                                                                                                                                                             </Vname>
                        <Vnom>10</Vnom>
                        <Vcurs>23.6628</Vcurs>
                        <Vcode>980</Vcode>
                        <VchCode>UAH</VchCode>
                        <VunitRate>2.36628</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Чешская крона                                                                                                                                                                                                                                                 </Vname>
                        <Vnom>10</Vnom>
                        <Vcurs>39.8498</Vcurs>
                        <Vcode>203</Vcode>
                        <VchCode>CZK</VchCode>
                        <VunitRate>3.98498</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Шведская крона                                                                                                                                                                                                                                                </Vname>
                        <Vnom>10</Vnom>
                        <Vcurs>88.7549</Vcurs>
                        <Vcode>752</Vcode>
                        <VchCode>SEK</VchCode>
                        <VunitRate>8.87549</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Швейцарский франк                                                                                                                                                                                                                                             </Vname>
                        <Vnom>1</Vnom>
                        <Vcurs>103.8562</Vcurs>
                        <Vcode>756</Vcode>
                        <VchCode>CHF</VchCode>
                        <VunitRate>103.8562</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Сербский динар                                                                                                                                                                                                                                                </Vname>
                        <Vnom>100</Vnom>
                        <Vcurs>85.5117</Vcurs>
                        <Vcode>941</Vcode>
                        <VchCode>RSD</VchCode>
                        <VunitRate>0.855117</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Южноафриканский рэнд                                                                                                                                                                                                                                          </Vname>
                        <Vnom>10</Vnom>
                        <Vcurs>48.5021</Vcurs>
                        <Vcode>710</Vcode>
                        <VchCode>ZAR</VchCode>
                        <VunitRate>4.85021</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Вон Республики Корея                                                                                                                                                                                                                                          </Vname>
                        <Vnom>1000</Vnom>
                        <Vcurs>68.8344</Vcurs>
                        <Vcode>410</Vcode>
                        <VchCode>KRW</VchCode>
                        <VunitRate>0.0688344</VunitRate>
                    </ValuteCursOnDate>
                    <ValuteCursOnDate>
                        <Vname>Японская иена                                                                                                                                                                                                                                                 </Vname>
                        <Vnom>100</Vnom>
                        <Vcurs>61.8125</Vcurs>
                        <Vcode>392</Vcode>
                        <VchCode>JPY</VchCode>
                        <VunitRate>0.618125</VunitRate>
                    </ValuteCursOnDate>
                </ValuteData>
            </GetCursOnDateXMLResult>
        </GetCursOnDateXMLResponse>
    </soap:Body>
</soap:Envelope>");

        /// <summary>
        /// Вычислить значение рейтинга
        /// </summary>
        /// <param name="_creditReport">Кредитный отчет</param>
        /// <returns>Рейтинг в формате xml</returns>
        public XElement CalculateScoreValue(XDocument _creditReport)
        {
            var m_30p_tot_exp = Task.Run(() => M_30p_to_tot_exp(_creditReport)); //max_ovd_amt_06m
            var cnt_cl_12m = Task.Run(() => Cnt_Cl_12M(_creditReport)); //all_ovd_cnt_ever
            var age = Task.Run(() => Age(_creditReport)); //age
            var max_ovd_amt_24m = Task.Run(() => MaxOvdAmt24M(_creditReport)); //cnt_30p_ever
            var time_since_last_120p = Task.Run(() => Time_Since_last_120p(_creditReport)); //cnt_retail_loans_ever
            var age_new_acc_cl_in_m = Task.Run(() => Age_New_Acc_Cl_in_m(_creditReport)); //cnt_act_loans_24m
            var sum_lim_cl_ever = Task.Run(() => Sum_Lim_Cl_Ever(_creditReport)); //max_od_24m
            var cnt_act_loans_3m = Task.Run(() => Cnt_Act_Loans_3M(_creditReport)); //contractdate_first
            var ratio_cnt_6p_ever_to_cnt_6p_06m = Task.Run(() => Ratio_cnt_6p_Ever_to_cnt_6p_06M(_creditReport)); //manner_a23_last
            Task.WaitAll(m_30p_tot_exp, cnt_cl_12m, age, max_ovd_amt_24m, time_since_last_120p, age_new_acc_cl_in_m, sum_lim_cl_ever, cnt_act_loans_3m, ratio_cnt_6p_ever_to_cnt_6p_06m);

            var basePoints = 570;
            var score = basePoints +
                m_30p_tot_exp.Result.Item2 +
                cnt_cl_12m.Result.Item2 +
                age.Result.Item2 +
                max_ovd_amt_24m.Result.Item2 +
                time_since_last_120p.Result.Item2 +
                age_new_acc_cl_in_m.Result.Item2 +
                sum_lim_cl_ever.Result.Item2 +
                cnt_act_loans_3m.Result.Item2 +
                ratio_cnt_6p_ever_to_cnt_6p_06m.Result.Item2;

            return
                new XElement("ScoringData", new XAttribute("Score", score),
                    new XElement("first-score-map",
                        new XElement("basepoints", basePoints),
                        new XElement("m_30p_tot_exp", m_30p_tot_exp.Result.Item2),
                        new XElement("cnt_cl_12m", cnt_cl_12m.Result.Item2),
                        new XElement("age", age.Result.Item2),
                        new XElement("max_ovd_amt_24m", max_ovd_amt_24m.Result.Item2),
                        new XElement("time_since_last_120p", time_since_last_120p.Result.Item2),
                        new XElement("age_new_acc_cl_in_m", age_new_acc_cl_in_m.Result.Item2),
                        new XElement("sum_lim_cl_ever", sum_lim_cl_ever.Result.Item2),
                        new XElement("cnt_act_loans_3m", cnt_act_loans_3m.Result.Item2),
                        new XElement("ratio_cnt_6p_ever_to_cnt_6p_06m", ratio_cnt_6p_ever_to_cnt_6p_06m.Result.Item2)));
        }

        /// <summary>
        /// Вычислить факторы влияющие на рейтинг
        /// </summary>
        /// <param name="_scoringReport"></param>
        /// <returns></returns>
        public XElement CalculateFactors(XDocument _scoringReport)
        {
            Dictionary<string, int> _paramaters = new Dictionary<string, int>();

            foreach (XElement node in _scoringReport?.XPathSelectElement("scoring-process-result/ScoringData")?.Descendants()?.Descendants() ?? Enumerable.Empty<XElement>())
            {
                if (!node.Name.ToString().Equals("basepoints"))
                {

                    if (node.Name.ToString().Equals("m_30p_tot_exp") ||
                        node.Name.ToString().Equals("time_since_last_120p") ||
                        node.Name.ToString().Equals("ratio_cnt_6p_ever_to_cnt_6p_06m"))
                    {
                        if (_paramaters.Any(x => x.Key.Equals("ovd_duration")))
                        {
                            var Value = _paramaters.FirstOrDefault(x => x.Key.Equals("ovd_duration")).Value;

                            _paramaters.Remove("ovd_duration");
                            _paramaters.Add("ovd_duration", Value + Math.Abs(int.Parse(node.Value)));
                        }
                        else
                        {
                            _paramaters.Add("ovd_duration", Math.Abs(int.Parse(node.Value)));
                        }
                    }

                    else if (node.Name.ToString().Equals("age") ||
                            node.Name.ToString().Equals("max_ovd_amt_24m"))
                    {
                        if (_paramaters.Any(x => x.Key.Equals("other")))
                        {
                            var Value = _paramaters.FirstOrDefault(x => x.Key.Equals("other")).Value;
                            _paramaters.Remove("other");
                            _paramaters.Add("other", Value + Math.Abs(int.Parse(node.Value)));
                        }
                        else
                        {
                            _paramaters.Add("other", Math.Abs(int.Parse(node.Value)));
                        }
                    }
                    else if (node.Name.ToString().Equals("cnt_cl_12m") ||
                            node.Name.ToString().Equals("age_new_acc_cl_in_m") ||
                            node.Name.ToString().Equals("sum_lim_cl_ever"))
                    {
                        if (_paramaters.Any(x => x.Key.Equals("loans_availability")))
                        {
                            var Value = _paramaters.FirstOrDefault(x => x.Key.Equals("loans_availability")).Value;
                            _paramaters.Remove("loans_availability");
                            _paramaters.Add("loans_availability", Value + Math.Abs(int.Parse(node.Value)));
                        }
                        else
                        {
                            _paramaters.Add("loans_availability", Math.Abs(int.Parse(node.Value)));
                        }
                    }
                    else if (node.Name.ToString().Equals("cnt_act_loans_3m"))
                        if (_paramaters.Any(x => x.Key.Equals("cnt_loans")))
                        {
                            var Value = _paramaters.FirstOrDefault(x => x.Key.Equals("cnt_loans")).Value;
                            _paramaters.Remove("cnt_loans");
                            _paramaters.Add("cnt_loans", Value + Math.Abs(int.Parse(node.Value)));
                        }
                        else
                        {
                            _paramaters.Add("cnt_loans", Math.Abs(int.Parse(node.Value)));
                        }

                }
            }

            int TotaScore = _paramaters.Sum(x => x.Value);

            var ThreeReasons = _paramaters.OrderByDescending(x => x.Value).Take(3).Select(x => new KeyValuePair<string, int>(x.Key, (int)((double)x.Value / TotaScore * 100)));

            string reasonresult = string.Empty;

            XElement Reason = new("Reasons");

            foreach (var item in ThreeReasons)
            {
                Reason.Add(new XElement("reason", new XAttribute("name", item.Key), item.Value));
            }

            return Reason;
        }

        /// <summary>
        /// Влияние возраста на рейтинг
        /// </summary>
        /// <param name="inputXml">Xml кредитного отчета</param>
        /// <returns></returns>
        static (int, int) Age(XDocument inputXml)
        {
            DateTime bday = DateTime.Parse(inputXml?.XPathSelectElement("//Title")?.Attribute("BirthDate")?.Value ?? DateTime.Now.ToString());
            DateTime now = DateTime.Today;

            int fullYears = now.Year - bday.Year;

            if (bday > now.AddYears(-fullYears)) fullYears--;

            if (fullYears < 25)
                return (fullYears, -40);
            else if (fullYears >= 25 && fullYears < 28)
                return (fullYears, -13);
            else if (fullYears >= 28 && fullYears < 33)
                return (fullYears, 13);
            else if (fullYears >= 33 && fullYears < 56)
                return (fullYears, 22);
            else
                return (fullYears, 34);
        }

        /// <summary>
        /// feature max_od_24m Максимальная просрочка за 24 месяца (исправлен)
        /// </summary>
        /// <param name="inputXml">Xml кредитного отчета</param>
        /// <returns></returns>  
        (double?, int) MaxOvdAmt24M(XDocument inputXml)
        {
            List<decimal> getOverdueAmount = [];
            var Ago24 = DateTime.Now.AddMonths(-24);
            double max = 0;
            double maxOverdueAmount = 0;
            string? currencyId;
            string? courseValue;

            if (!inputXml.Descendants("CreditContractRecord").Any())
                return (null, 36);

            foreach (var item in inputXml.Descendants("CreditContractRecord"))
            {
                var _statements = item.Descendants("Statement")
                                   .Where(x => DateTime.Parse(string.IsNullOrEmpty(x.Attribute("Date")?.Value) ? "01.01.1900" : x.Attribute("Date")!.Value) > Ago24);

                if (!_statements?.Any() ?? true)
                    continue;

                // Сумма просроченной задолженности
                maxOverdueAmount = item.Descendants("Statement")
                                   .Where(x => DateTime.Parse(string.IsNullOrEmpty(x.Attribute("Date")?.Value) ? "01.01.1900" : x.Attribute("Date")!.Value) > Ago24)
                                   .Max(x => double.Parse(string.IsNullOrEmpty(x.Attribute("OverdueAmount")?.Value) ? "0,00" : x.Attribute("OverdueAmount")!.Value!.Replace(".", ",")));

                // Буквенное обозначение валюты
                currencyId = item.Element("ContractData")?.Attribute("CurrencyCaption")?.Value ?? "RUR";

                // Значение курса валюты
                courseValue = _currency.Descendants("ValuteCursOnDate")?.FirstOrDefault(_item => _item.Element("VchCode")!.Value.Equals(currencyId))?.Element("VunitRate")?.Value ?? "1";

                maxOverdueAmount = GetValue(currencyId, maxOverdueAmount);

                if (max < maxOverdueAmount)
                    max = maxOverdueAmount;
            }

            if (max < 627.11)
                return (max, 36);
            else if (max >= 627.11 && max < 3935.64)
                return (max, 15);
            else if (max >= 3935.64 && max < 11181.97)
                return (max, -29);
            else
                return (max, -82);
        }

        /// <summary>
        /// Кол-во закрытых договоров за последние 12 месяцев (исправлен)
        /// </summary>
        /// <param name="inputXml">Xml кредитного отчета</param>
        /// <returns></returns> 
        (int?, int) Cnt_Cl_12M(XDocument inputXml)
        {
            if (!inputXml.Descendants("CreditContractRecord").Any())
                return (null, 20);

            var _count = inputXml?.Descendants("CreditContractRecord")
                .Where(x => x.Element("ContractData")?.Attribute("StateID")?.Value == "13" && DifferenceInMonths(DateTime.Parse(x.Element("ContractData")?.Attribute("RealCloseDate")?.Value ?? DateTime.Now.ToString())) <= 12).ToList().Count ?? 0;

            if (_count < 2)
                return (_count, 20);

            return (_count, -45);
        }

        /// <summary>
        /// Возраст самого нового заркытого аккаунта (договора) (исправлено)
        /// </summary>
        /// <returns></returns>
        (int?, int) Age_New_Acc_Cl_in_m(XDocument inputXml)
        {
            var _closed = inputXml?.Descendants("CreditContractRecord")?
                .Where(x => x.Element("ContractData")?.Attribute("StateID")?.Value == "13"
                    && !string.IsNullOrEmpty(x.Element("ContractData")?.Attribute("RealCloseDate")?.Value)
                    && !string.IsNullOrEmpty(x.Element("ContractData")?.Attribute("OpenDate")?.Value));

            if (!_closed?.Any() ?? true)
                return (null, 9);

            // TODO Обработка null события
            var time = DateTime.Parse(_closed.OrderByDescending(x => DateTime.Parse(x.Element("ContractData")!.Attribute("RealCloseDate")!.Value)).FirstOrDefault().Element("ContractData").Attribute("OpenDate").Value);

            var _contractAge = DifferenceInMonths(time);

            if (_contractAge < 34)
                return (_contractAge, 9);
            else if (_contractAge < 42)
                return (_contractAge, 17);

            return (_contractAge, 20);
        }

        /// <summary>
        /// Сумма всех закрытых лимитов (договоров) (исправлено)
        /// </summary>
        /// <param name="inputXml">Xml кредитного отчета</param>
        /// <returns></returns>
        (double?, int) Sum_Lim_Cl_Ever(XDocument inputXml)
        {
            double _sum = 0.0;

            if (!inputXml.Descendants("CreditContractRecord").Any())
                return (null, -36);

            foreach (var _contract in inputXml?.Descendants("CreditContractRecord") ?? Enumerable.Empty<XElement>())
            {
                if (_contract.Element("ContractData")?.Attribute("StateID")?.Value == "13")
                {
                    double _total = double.Parse(_contract.Element("ContractData")?.Attribute("ContractTotal")?.Value.Replace(".", ",") ?? "0,00");

                    // Буквенное обозначение валюты
                    var currencyId = _contract.Element("ContractData")?.Attribute("CurrencyCaption")?.Value ?? "RUR";

                    _total = GetValue(currencyId, _total);

                    _sum += _total;
                }
            }

            if (_sum < 4620.35)
                return (_sum, -36);
            else if (_sum < 17412.76)
                return (_sum, 16);

            return (_sum, 27);
        }

        /// <summary>
        /// Кол-во активных договоров за 3 месяца (исправлено)
        /// </summary>
        /// <param name="inputXml">Xml кредитного отчета</param>
        /// <returns></returns>
        (int?, int) Cnt_Act_Loans_3M(XDocument inputXml)
        {
            if (!inputXml.Descendants("CreditContractRecord").Any())
                return (null, 207);

            var _count = inputXml?
                                    .Descendants("CreditContractRecord")
                                    .Where(x =>

                                        // Статус активный или отсуствует
                                        (x.Element("ContractData")?.Attribute("StateID")?.Value == "0" || x.Element("ContractData")?.Attribute("StateID")?.Value is null) &&

                                        // Либо нет даты закрытия
                                        string.IsNullOrEmpty(x.Element("ContractData")?.Attribute("RealCloseDate")?.Value) ||

                                        // Либо закрыт не более 3 месяцев назад
                                        !(DifferenceInMonths(DateTime.Parse(x.Element("ContractData")?.Attribute("RealCloseDate")?.Value ?? DateTime.Now.ToString())) > 3)

                                    ).Count() ?? 0;

            if (_count < 1)
                return (_count, 207);
            else if (_count < 2)
                return (_count, -17);
            else if (_count < 3)
                return (_count, -96);

            return (_count, -139);
        }

        /// <summary>
        /// Время, прошедшее с последней просрочки 120+ (исправлено)
        /// </summary>
        /// <param name="inputXml">Xml кредитного отчета</param>
        /// <returns></returns>
        (int?, int) Time_Since_last_120p(XDocument inputXml)
        {
            if (!inputXml.Descendants("CreditContractRecord").Any())
                return (null, 40);

            var _statements = inputXml?
                .Descendants("Statement")?
                .Where(x => ((x?.Attribute("OverdueAmountDurationType")?.Value ?? "0") == "4" && (x?.Attribute("OverdueAmountDurationID")?.Value ?? "0") == "5") && !string.IsNullOrEmpty(x?.Attribute("Date")?.Value)).ToList();

            if (!_statements?.Any() ?? true)
                return (null, 40);

            DateTime? _date = _statements!.Max(x => DateTime.Parse(string.IsNullOrEmpty(x?.Attribute("Date")?.Value) ? DateTime.Now.ToString() : x.Attribute("Date")!.Value));

            var mountDiff = DifferenceInMonths(DateTime.Parse(_date.ToString()!));

            if (mountDiff < 107)
                return (mountDiff, -169);

            return (mountDiff, 40);
        }

        /// <summary>
        /// Отношение худшей просрочки за все время к худшей просрочке за 6 месяцев
        /// </summary>
        /// <param name="inputXml">Xml кредитного отчета</param>
        /// <returns></returns>
        (double?, int) Ratio_cnt_6p_Ever_to_cnt_6p_06M(XDocument inputXml)
        {
            var records = inputXml.Descendants("CreditContractRecord").ToList();
            double count;

            double ovdAllCount = 0;
            double ovd6MCount = 0;

            if (!inputXml.Descendants("CreditContractRecord").Any() ||
                !inputXml.Descendants("Statement").Where(x => (x?.Attribute("OverdueAmountDurationType")?.Value ?? "0") == "4" && (x?.Attribute("OverdueAmountDurationID")?.Value ?? "0") == "A").Any())
                return (null, 19);

            foreach (var item in records)
            {
                // Кол-во всех просрочек
                count = item.Descendants("Statement")
                    .Where(x => (
                    !string.IsNullOrEmpty(x.Attribute("Date")?.Value) &&
                    (x?.Attribute("OverdueAmountDurationType")?.Value ?? "0") == "4" &&
                    (x?.Attribute("OverdueAmountDurationID")?.Value ?? "0") == "A"))
                    .GroupBy(x => x.Attribute("Date")!.Value.Substring(3))
                    .Select(x => x.FirstOrDefault())
                    .Count();

                ovdAllCount += count;

                // Кол-во просрочек за 6М
                count = item.Descendants("Statement")
                    .Where(x =>
                         !string.IsNullOrEmpty(x.Attribute("Date")?.Value) &&
                        ((x?.Attribute("OverdueAmountDurationType")?.Value ?? "0") == "4" && (x?.Attribute("OverdueAmountDurationID")?.Value ?? "0") == "A") &&
                        DifferenceInMonths(DateTime.Parse(x.Attribute("Date")!.Value)) <= 6
                    )
                    .GroupBy(x => x.Attribute("Date")!.Value.Substring(3))
                    .Select(x => x.FirstOrDefault())
                    .Count();

                ovd6MCount += count;
            }


            if (ovdAllCount == 0)
                return (null, 19);

            var rel = ovdAllCount / ovd6MCount * 1.0;

            if (rel < 2)
                return (rel, -16);
            else if (rel < 9)
                return (rel, -12);

            return (rel, 19);
        }
        (double?, int) M_30p_to_tot_exp(XDocument inputXml)
        {
            var _openDates = inputXml?
                .Descendants("CreditContractRecord")?
                .Select(x => x.Element("ContractData")).ToList();

            if (_openDates?.Count == 0)
                return (null, 25);

            int _historyAge = DifferenceInMonths(_openDates!.Min(x => DateTime.Parse(string.IsNullOrEmpty(x?.Attribute("OpenDate")?.Value) ? DateTime.Now.ToString() : x.Attribute("OpenDate")!.Value)));

            bool _isNull = true;

            int? _statementsCount = 0;

            foreach (var _contract in inputXml?.Descendants("CreditContractRecord") ?? Enumerable.Empty<XElement>())
            {
                var _count = _contract.Descendants("Statement")
                    .Where(x => (x?.Attribute("OverdueAmountDurationType")?.Value ?? "0") == "4" && (x?.Attribute("OverdueAmountDurationID")?.Value ?? "0") == "2" && !string.IsNullOrEmpty(x?.Attribute("Date")?.Value))
                    .GroupBy(x => x.Attribute("Date")?.Value?.Substring(3))?
                    .Select(x => x.FirstOrDefault())?
                    .Count() +
                    _contract.Descendants("Statement")
                    .Where(x => (x?.Attribute("OverdueAmountDurationType")?.Value ?? "0") == "4" && (x?.Attribute("OverdueAmountDurationID")?.Value ?? "0") == "2" && string.IsNullOrEmpty(x?.Attribute("Date")?.Value))
                    .Count()
                    ;

                if (_count != 0)
                {
                    _isNull = false;
                    _statementsCount += _count;
                }
            }

            if (_isNull || _historyAge == 0)
                return (null, 25);

            var res = _statementsCount * 1.0 / _historyAge;

            if (res < 0.01)
                return (res, 25);
            else if (res < 0.02)
                return (res, -18);

            return (res, -51);
        }
        int DifferenceInMonths(DateTime _date)
        {
            var _today = DateTime.Now;

            return
                (_today.Year - _date.Year) * 12 + _today.Month - _date.Month + (_date.Day <= _today.Day ? 0 : -1);
        }
        double GetValue(string currencyId, double value)
        {
            var courseValue = _currency.Descendants("ValuteCursOnDate")?.FirstOrDefault(_item => _item.Element("VchCode")!.Value.Equals(currencyId))?.Element("VunitRate")?.Value ?? "1";

            return currencyId switch
            {
                "RUB" or "RUR" => value,
                _ => value * double.Parse(courseValue.Replace(".", ","))
            };

        }
    }
}