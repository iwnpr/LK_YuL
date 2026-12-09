<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:msxsl="urn:schemas-microsoft-com:xslt" xmlns:user="user" xmlns:js="js" exclude-result-prefixes="msxsl user js">
  <xsl:output version="1.0" method="xml"/>
  
  <xsl:decimal-format name="ru" decimal-separator='.' grouping-separator=' '/>

  <xsl:template name="build-bureau-rating">
    <xsl:param name="calculation-date"/>

    <xsl:variable name="report-date">
      <xsl:choose>
        <xsl:when test="$calculation-date"><xsl:value-of select="$calculation-date"/></xsl:when>
        <xsl:otherwise><xsl:value-of select="user:todayStr()"/></xsl:otherwise>
      </xsl:choose>
    </xsl:variable>
    
    <BureauRating>      
      
      <xsl:variable name="debts">
        <debts report-date="{$report-date}">
          <xsl:for-each select="//Report//MainPart/ContractRecord/ContractData[user:strDateToInt(string(@OpenDate)) &lt; user:strDateToInt(string($report-date))]">
            <xsl:sort data-type="number" order="ascending" select="user:strDateToInt(string(@OpenDate))"/>
            <credit state="{@StateID}" d="{@OpenDate}" start="{user:strDateToInt(string(@OpenDate))}" type="{@TypeID}">

              <xsl:attribute name="finish">
                <xsl:choose>
                  <xsl:when test="@RealCloseDate">
                    <xsl:value-of select="user:strDateToInt(string(@RealCloseDate))"/>
                  </xsl:when>
                  <xsl:otherwise>
                    <xsl:value-of select="user:strDateToInt(string($report-date))"/>
                  </xsl:otherwise>
                </xsl:choose>
              </xsl:attribute>

              <xsl:for-each select="StatementHistory/Statement[user:strDateToInt(string(@Date)) &lt; user:strDateToInt(string($report-date))]">
                <xsl:sort data-type="number" order="ascending" select="user:strDateToInt(string(@Date))"/>
                <debt d="{@Date}" date="{user:strDateToInt(string(@Date))}" s-value="{@OverdueAmountDurationID}">
                  <xsl:attribute name="value">
                    <xsl:choose>
                      <xsl:when test="@OverdueAmountDurationID = 'A'">1</xsl:when>
                      <xsl:when test="@OverdueAmountDurationID = '1'">0</xsl:when>
                      <xsl:when test="string(number(@OverdueAmountDurationID)) != 'NaN'">
                        <xsl:value-of select="number(@OverdueAmountDurationID)"/>
                      </xsl:when>
                      <xsl:otherwise>0</xsl:otherwise>
                    </xsl:choose>
                  </xsl:attribute>
                </debt>
              </xsl:for-each>
            </credit>
          </xsl:for-each>
        </debts>
      </xsl:variable>

      <xsl:variable name="credit-history-period">
        <period>
          <xsl:variable name="credit-starts">
            <xsl:for-each select="msxsl:node-set($debts)//credit">
              <xsl:sort order="ascending" data-type="number" select="@start"/>
              <credit start="{@start}"/>
            </xsl:for-each>
          </xsl:variable>

          <xsl:variable name="credit-finishes">
            <xsl:for-each select="msxsl:node-set($debts)//credit">
              <xsl:sort order="descending" data-type="number" select="@finish"/>
              <credit finish="{@finish}"/>
            </xsl:for-each>
          </xsl:variable>

          <xsl:attribute name="from"><xsl:value-of select="msxsl:node-set($credit-starts)/credit[1]/@start"/></xsl:attribute>
          <xsl:attribute name="to"><xsl:value-of select="msxsl:node-set($credit-finishes)/credit[1]/@finish"/></xsl:attribute>
        </period>
      </xsl:variable>

      <xsl:variable name="credit-history-rating">
        <xsl:if test="msxsl:node-set($debts)/debts/credit">
          
          <xsl:for-each select="msxsl:node-set($debts)/debts">
            <CountrySource ISO="643" Name="Россия"/>
            <NumberOfCotracts Bank="{count(credit)}"/>
            <xsl:for-each select="credit">
              <xsl:sort data-type="number" order="ascending" select="@type"/>
              <xsl:if test="not(preceding-sibling::credit[@type=current()/@type])">
                <CreditCount Type="{@type}" Count="{count(parent::debts/credit[@type=current()/@type])}"/>
              </xsl:if>
            </xsl:for-each>
            
            <xsl:variable name="ch-duration-in-months" select="user:dateDiffInMonths(number(msxsl:node-set($credit-history-period)/period/@from), number(msxsl:node-set($credit-history-period)/period/@to))"/>
            <xsl:if test="string(number($ch-duration-in-months)) != 'NaN'">
              <CreditHistoryDuration Month="{$ch-duration-in-months}"/>
            </xsl:if>

            <xsl:variable name="payments-missed-in-24m">
              <xsl:variable name="date" select="user:dateAddByMonths(user:strDateToInt(string($report-date)), -24)"/>
              <xsl:for-each select="msxsl:node-set($debts)/debts/credit/debt[@date &gt; $date]">
                <xsl:sort data-type="number" order="descending" select="@value"/>
                <xsl:copy-of select="."/>
              </xsl:for-each>
            </xsl:variable>

            <xsl:variable name="payments-missed-in-6m">
              <xsl:variable name="date" select="user:dateAddByMonths(user:strDateToInt(string($report-date)), -6)"/>
              <xsl:for-each select="msxsl:node-set($debts)/debts/credit/debt[@date &gt; $date]">
                <xsl:sort data-type="number" order="descending" select="@value"/>
                <xsl:copy-of select="."/>
              </xsl:for-each>
            </xsl:variable>

            <xsl:variable name="last-payments-missed">
              <xsl:variable name="last-debts">
                <xsl:for-each select="msxsl:node-set($debts)/debts/credit">
                  <xsl:copy-of select="debt[last()]"/>
                </xsl:for-each>
              </xsl:variable>
              <xsl:for-each select="msxsl:node-set($last-debts)/debt">
                <xsl:sort data-type="number" order="descending" select="@value"/>
                <xsl:copy-of select="."/>
              </xsl:for-each>
            </xsl:variable>


            <MissedPayments>
              <xsl:if test="string(msxsl:node-set($payments-missed-in-24m)/debt[1]/@s-value) != ''">
                <xsl:attribute name="Last24Month"><xsl:value-of select="msxsl:node-set($payments-missed-in-24m)/debt[1]/@s-value"/></xsl:attribute>
              </xsl:if>
              <xsl:if test="string(msxsl:node-set($payments-missed-in-6m)/debt[1]/@s-value) != ''">
                <xsl:attribute name="Last6Month"><xsl:value-of select="msxsl:node-set($payments-missed-in-6m)/debt[1]/@s-value"/></xsl:attribute>
              </xsl:if>
              <xsl:if test="string(msxsl:node-set($last-payments-missed)/debt[1]/@s-value) != ''">
                <xsl:attribute name="Currently"><xsl:value-of select="msxsl:node-set($last-payments-missed)/debt[1]/@s-value"/></xsl:attribute>
              </xsl:if>
            </MissedPayments>
            
          </xsl:for-each>
        </xsl:if>

        <!--<xsl:variable name="previous-requests-by-last-three-months" select="/result/subtask-result[@name='previous-requests']/result/PreviousRequests/TotalCount/@ByLastQuarterPeriod"/>-->
        
        <xsl:variable name="previous-requests-by-last-three-months">
          <xsl:variable name="requests">
            <xsl:variable name="date-before-3-months" select="user:dateAddByMonths(user:strDateToInt(string($report-date)), -3)"/>
            <xsl:for-each select="/result/subtask-result[(@name='previous-requests') and (result/AdditionalPart/Request)]/result/AdditionalPart/Request[(user:strDateToInt(substring-before(@RequestDateTime, ' ')) &gt; $date-before-3-months) and (user:strDateToInt(substring-before(@RequestDateTime, ' ')) &lt;= user:strDateToInt(string($report-date)))]">
              <request date="{@RequestDateTime}"/>  
            </xsl:for-each>
          </xsl:variable>
          <xsl:if test="msxsl:node-set($requests)/request"><xsl:value-of select="count(msxsl:node-set($requests)/request)"/></xsl:if>  
        </xsl:variable>
        
        <xsl:if test="(msxsl:node-set($debts)/debts/credit) or ($previous-requests-by-last-three-months &gt; 0)">
          <CreditReportParameters>
            <xsl:if test="msxsl:node-set($debts)/debts/credit">
              
              
              <xsl:variable name="monthly-payments">
                <xsl:for-each select="//Report//ContractData[user:strDateToInt(string(@OpenDate)) &lt; user:strDateToInt(string($report-date))]">
                  <xsl:variable name="currency" select="@CurrencyCaption"/>
                  <payment>
                    <xsl:if test="@StateID = 0">
                      <!-- Определяем инстолмент/неинстолмент -->
                      <xsl:choose>
                        <xsl:when test="StatementHistory/Statement[@Balance]">
                          <!-- инстолмент -->
                          <xsl:variable name="statements">
                            <xsl:for-each select="StatementHistory/Statement[(@OverdueAmountDurationID = '1') and (user:strDateToInt(string(@Date)) &lt; user:strDateToInt(string($report-date)))]">
                              <xsl:sort data-type="number" order="ascending" select="user:strDateToInt(string(@Date))"/>
                              <xsl:copy-of select="."/>
                            </xsl:for-each>
                          </xsl:variable>
                          <xsl:choose>
                            <xsl:when test="StatementHistory/Statement[(@NextPayment!=0) and (user:strDateToInt(string(@Date)) &lt; user:strDateToInt(string($report-date)))]">
                              <xsl:variable name="np-statements">
                                <xsl:for-each select="StatementHistory/Statement[((@OverdueAmountDurationID = '1') or (@OverdueAmountDurationID = '0')) and (@NextPayment!=0) and (user:strDateToInt(string(@Date)) &lt; user:strDateToInt(string($report-date)))]">
                                  <xsl:sort data-type="number" order="ascending" select="user:strDateToInt(string(@Date))"/>
                                  <xsl:copy-of select="."/>
                                </xsl:for-each>
                              </xsl:variable>
                              <xsl:attribute name="amount">
                                <xsl:choose>
                                  <xsl:when test="msxsl:node-set($np-statements)/Statement">
                                    <xsl:for-each select="msxsl:node-set($np-statements)/Statement[1]">
                                      <xsl:value-of select="js:calculateAmountInRubles(number(@NextPayment), string($currency), string(@Date))"/>
                                    </xsl:for-each>  
                                  </xsl:when>
                                  <xsl:otherwise>
                                    <xsl:for-each select="(StatementHistory/Statement[@NextPayment!=0])[1]">
                                      <xsl:value-of select="js:calculateAmountInRubles(number(@NextPayment), string($currency), string(@Date))"/>
                                    </xsl:for-each>
                                  </xsl:otherwise>
                                </xsl:choose>
                              </xsl:attribute>
                            </xsl:when>
                            <xsl:when test="msxsl:node-set($statements)/Statement[Balance!=0]">
                              <xsl:variable name="month-count" select="user:dateDiffInMonths(user:strDateToInt(string(msxsl:node-set($statements)/Statement[1]/@Date)), user:strDateToInt(string(msxsl:node-set($statements)/Statement[last()]/@Date))) + 1"/>
                              <xsl:attribute name="amount">
                                <xsl:for-each select="(msxsl:node-set($statements)/Statement[last()])[1]">
                                  <xsl:value-of select="js:calculateAmountInRubles(user:round(@Balance div $month-count), string($currency), string(@Date))"/>
                                </xsl:for-each>
                              </xsl:attribute>
                            </xsl:when>
                            <xsl:otherwise>
                              <xsl:attribute name="amount">
                                <xsl:value-of select="js:calculateAmountInRubles(user:round(@ContractTotal * 0.10), string($currency), string(@OpenDate))"/>
                              </xsl:attribute>
                            </xsl:otherwise>
                          </xsl:choose>
                        </xsl:when>
                        <xsl:otherwise>
                          <!-- неинстолмент -->
                          <xsl:variable name="card-limit">
                            <xsl:choose>
                              <xsl:when test="StatementHistory/Statement[(@Amount!=0) and (user:strDateToInt(string(@Date)) &lt; user:strDateToInt(string($report-date)))]">
                                <xsl:variable name="limits">
                                  <xsl:for-each select="StatementHistory/Statement[(@Amount!=0) and (user:strDateToInt(string(@Date)) &lt; user:strDateToInt(string($report-date)))]">
                                    <xsl:sort data-type="number" order="descending" select="user:strDateToInt(string(@Date))"/>
                                    <xsl:copy-of select="."/>
                                  </xsl:for-each>
                                </xsl:variable>
                                <xsl:value-of select="msxsl:node-set($limits)/Statement[1]/@Amount"/>
                              </xsl:when>
                              <xsl:otherwise>
                                <xsl:value-of select="@ContractTotal"/>
                              </xsl:otherwise>
                            </xsl:choose>
                          </xsl:variable>
                          <xsl:attribute name="amount"><xsl:value-of select="js:calculateAmountInRubles(user:round($card-limit * 0.05), string($currency), string($report-date))"/></xsl:attribute>
                        </xsl:otherwise>
                      </xsl:choose>
                    </xsl:if>
                  </payment>
                </xsl:for-each>
              </xsl:variable>

              <xsl:attribute name="MonthlyPayment"><xsl:call-template name="amount-code"><xsl:with-param name="amount" select="sum(msxsl:node-set($monthly-payments)/payment[@amount]/@amount)"/></xsl:call-template></xsl:attribute>

              <xsl:variable name="current-total-liabilities">
                <xsl:for-each select="//Report//ContractData[(user:strDateToInt(string(@OpenDate)) &lt; user:strDateToInt(string($report-date))) and ((@StateID = 0) or (user:strDateToInt(string(@RealCloseDate)) &gt; user:strDateToInt(string($report-date))))]">
                  <xsl:variable name="currency" select="@CurrencyCaption"/>
                  <payment>
                    <!-- Определяем инстолмент/неинстолмент -->
                    <xsl:choose>
                      <xsl:when test="StatementHistory/Statement[@Balance]">
                        <!-- инстолмент -->
                        <xsl:attribute name="amount"><xsl:value-of select="js:calculateAmountInRubles(number(@ContractTotal), string($currency), string($report-date))"/></xsl:attribute>
                      </xsl:when>
                      <xsl:otherwise>
                        <!-- неинстолмент -->
                        <xsl:attribute name="amount">
                          <xsl:choose>
                            <xsl:when test="StatementHistory/Statement[(@Amount!=0) and (user:strDateToInt(string(@Date)) &lt; user:strDateToInt(string($report-date)))]">
                              <xsl:variable name="limits">
                                <xsl:for-each select="StatementHistory/Statement[(@Amount!=0) and (user:strDateToInt(string(@Date)) &lt; user:strDateToInt(string($report-date)))]">
                                  <xsl:sort data-type="number" order="descending" select="user:strDateToInt(string(@Date))"/>
                                  <xsl:copy-of select="."/>
                                </xsl:for-each>
                              </xsl:variable>
                              <xsl:for-each select="(msxsl:node-set($limits)/Statement[1])[1]">
                                <xsl:value-of select="js:calculateAmountInRubles(number(@Amount), string($currency), string(@Date))"/>
                              </xsl:for-each>
                            </xsl:when>
                            <xsl:otherwise>
                              <xsl:value-of select="js:calculateAmountInRubles(number(@ContractTotal), string($currency), string($report-date))"/>
                            </xsl:otherwise>
                          </xsl:choose>
                        </xsl:attribute>
                      </xsl:otherwise>
                    </xsl:choose>
                  </payment>
                </xsl:for-each>
              </xsl:variable>
              
              <xsl:attribute name="CurrentTotalLiabilities"><xsl:call-template name="amount-code"><xsl:with-param name="amount" select="sum(msxsl:node-set($current-total-liabilities)/payment[@amount]/@amount)"/></xsl:call-template></xsl:attribute>

            </xsl:if>
            <xsl:if test="$previous-requests-by-last-three-months &gt; 0">
              <xsl:attribute name="PreviousRequests"><xsl:value-of select="$previous-requests-by-last-three-months"/></xsl:attribute>
            </xsl:if>
          </CreditReportParameters>
        </xsl:if>
        
      </xsl:variable>


      <xsl:variable name="fms">
        <xsl:if test="//Ratings/MigrationServiceDocumentCheck/DocumentStatus/@Id != -100">
          <DocumentCheckInfo>
            <xsl:attribute name="DocumentIsValid">
              <xsl:choose>
                <xsl:when test="//Ratings/MigrationServiceDocumentCheck/DocumentStatus/@Id = 1">
                  <xsl:value-of select="1"/>
                </xsl:when>
                <xsl:otherwise>
                  <xsl:value-of select="0"/>
                </xsl:otherwise>
              </xsl:choose>
            </xsl:attribute>
          </DocumentCheckInfo>
        </xsl:if>
      </xsl:variable>

      <xsl:variable name="fssp">
        <xsl:if test="//Ratings/BailiffsServiceDebtInfo">
          <BailiffInfo>
            <xsl:attribute name="HasDebt">
              <xsl:choose>
                <xsl:when test="count(//Ratings/BailiffsServiceDebtInfo/Debts/Debt[not(.//ExecutoryProcessCancellation)]) &gt; 0">
                  <xsl:value-of select="1"/>
                </xsl:when>
                <xsl:otherwise>
                  <xsl:value-of select="0"/>
                </xsl:otherwise>
              </xsl:choose>
            </xsl:attribute>
          </BailiffInfo>
        </xsl:if>
      </xsl:variable>

      <xsl:variable name="fns">
        <xsl:if test="//Ratings/TaxServiceDebtInfo/HasDebt">
          <TaxInfo>
            <xsl:attribute name="HasDebt">
              <xsl:choose>
                <xsl:when test="(//Ratings/TaxServiceDebtInfo/HasDebt = 1) or (//Ratings/TaxServiceDebtInfo/HasDebt = 'true')">
                  <xsl:value-of select="1"/>
                </xsl:when>
                <xsl:otherwise>
                  <xsl:value-of select="0"/>
                </xsl:otherwise>
              </xsl:choose>
            </xsl:attribute>
          </TaxInfo>
        </xsl:if>        
      </xsl:variable>

      <xsl:variable name="collection">
        <xsl:if test="//Ratings/CollectionAgencyReport">
          <CollectionAgencyInfo>
            <xsl:attribute name="IsExist">
              <xsl:choose>
                <xsl:when test="//Ratings/CollectionAgencyReport//ContractRecord">
                  <xsl:value-of select="1"/>
                </xsl:when>
                <xsl:otherwise>
                  <xsl:value-of select="0"/>
                </xsl:otherwise>
              </xsl:choose>              
            </xsl:attribute>
            <xsl:attribute name="HasDebt">
              <xsl:choose>
                <xsl:when test="//Ratings/CollectionAgencyReport//ContractRecord//Statement/@OverdueAmount &gt; 0">
                  <xsl:value-of select="1"/>
                </xsl:when>
                <xsl:otherwise>
                  <xsl:value-of select="0"/>
                </xsl:otherwise>
              </xsl:choose>
            </xsl:attribute>
          </CollectionAgencyInfo>          
        </xsl:if>        
      </xsl:variable>

      <xsl:variable name="employer">
        <xsl:if test="(//Ratings/EmployerRating/Company/Counts/Contract/@Active &gt; 0) and (//Ratings/EmployerRating/Company/Counts/Overdue/@Active3MPlus)">
          <xsl:variable name="contracts">
            <xsl:value-of select="//Ratings/EmployerRating/Company/Counts/Contract/@Active"/>
          </xsl:variable>
          <xsl:variable name="overdues">
            <xsl:value-of select="//Ratings/EmployerRating/Company/Counts/Overdue/@Active3MPlus"/>
          </xsl:variable>
          <EmployerInfo>
            <xsl:attribute name="OverduePart3MPlus">
              <xsl:value-of select="format-number(($overdues div $contracts), '0.00', 'ru')"/>
            </xsl:attribute>
          </EmployerInfo>
        </xsl:if>
      </xsl:variable>

      <xsl:variable name="fraud">
        <xsl:if test="//Ratings/FraudInfo">
          <FraudInfo>
            <xsl:attribute name="HasSignsOfFraud">
              <xsl:choose>
                <xsl:when test="//Ratings/FraudInfo/EventGroups//Event[@HasSignsOfFraud = 1]">
                  <xsl:value-of select="1"/>
                </xsl:when>
                <xsl:otherwise>
                  <xsl:value-of select="0"/>
                </xsl:otherwise>
              </xsl:choose>              
            </xsl:attribute>
          </FraudInfo>
        </xsl:if>
      </xsl:variable>

      <xsl:variable name="federal-services-rating">
        <xsl:copy-of select="$fms"/>
        <xsl:copy-of select="$fssp"/>
        <xsl:copy-of select="$fns"/>
      </xsl:variable>

      <xsl:variable name="additional-rating">
        <xsl:copy-of select="$collection"/>
        <xsl:copy-of select="$employer"/>
        <xsl:copy-of select="$fraud"/>
      </xsl:variable>

      <xsl:if test="msxsl:node-set($credit-history-rating)/*">
        <CreditHistoryRating>
          <xsl:copy-of select="$credit-history-rating"/>
        </CreditHistoryRating>
      </xsl:if>
      <xsl:if test="msxsl:node-set($federal-services-rating)/*">
        <FederalServicesRating>
          <xsl:copy-of select="$federal-services-rating"/>
        </FederalServicesRating>
      </xsl:if>
      <xsl:if test="msxsl:node-set($additional-rating)/*">
        <AdditionalRating>
          <xsl:copy-of select="$additional-rating"/>
        </AdditionalRating>
      </xsl:if>

    </BureauRating>
  </xsl:template>

  <xsl:template name="amount-code">
    <xsl:param name="amount"/>
    <xsl:choose>
      <xsl:when test="string(number($amount)) = 'NaN'">0</xsl:when>
      <xsl:when test="($amount &gt;= 0) and ($amount &lt; 5000)">1</xsl:when>
      <xsl:when test="($amount &gt;= 5000) and ($amount &lt; 20000)">2</xsl:when>
      <xsl:when test="($amount &gt;= 20000) and ($amount &lt; 30000)">3</xsl:when>
      <xsl:when test="($amount &gt;= 30000) and ($amount &lt; 50000)">4</xsl:when>
      <xsl:when test="($amount &gt;= 50000) and ($amount &lt; 75000)">5</xsl:when>
      <xsl:when test="($amount &gt;= 75000) and ($amount &lt; 100000)">6</xsl:when>
      <xsl:when test="($amount &gt;= 100000) and ($amount &lt; 150000)">7</xsl:when>
      <xsl:when test="($amount &gt;= 150000) and ($amount &lt; 300000)">8</xsl:when>
      <xsl:when test="($amount &gt;= 300000) and ($amount &lt; 500000)">9</xsl:when>
      <xsl:when test="($amount &gt;= 500000) and ($amount &lt; 1000000)">10</xsl:when>
      <xsl:otherwise>11</xsl:otherwise>
    </xsl:choose>
  </xsl:template>

</xsl:stylesheet>
