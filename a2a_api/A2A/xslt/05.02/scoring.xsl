<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:msxsl="urn:schemas-microsoft-com:xslt" xmlns:user="user" exclude-result-prefixes="msxsl user">
  <xsl:output version="1.0" method="xml"/>
  
  <xsl:decimal-format name="ru" decimal-separator='.' grouping-separator=' '/>

  <xsl:include href="extract-region.xsl"/>

  <xsl:variable name="models">
    <xsl:copy-of select="document('scoring-card.xml')/models/*"/>
  </xsl:variable>
  
  <msxsl:script language="JScript" implements-prefix="user">
    
    function dateToStr(date) {
      var dd = new String(date.getDate());
      if (dd.length &lt; 2) dd = '0'+ dd;
      var mm = new String(date.getMonth()+1);
      if (mm.length &lt; 2) mm = '0'+ mm;
      return dd + '.' + mm + '.' + date.getFullYear();
    }
    
    function todayStr() {
      return dateToStr(new Date());
    }
    
    function parseDateNumber(numStr) {
      if (numStr.substr(0, 1) == '0') { return parseInt(numStr.substr(1)); } else { return parseInt(numStr); }
    }

    function strDateToInt(dateStr) {
      var result;
      var d = new Date(parseInt(dateStr.substr(6, 4)), parseDateNumber(dateStr.substr(3, 2)) - 1, parseDateNumber(dateStr.substr(0, 2)));
      result = d.valueOf(); 
      return result;
    }
    
    function strDateToYearLimit(dateStr) {
      var result;
      var d = new Date(parseInt(dateStr.substr(6, 4)), parseDateNumber(dateStr.substr(3, 2)) - 1, parseDateNumber(dateStr.substr(0, 2)));
      d.setFullYear(d.getFullYear() - 2); // два года назад
      result = d.valueOf(); 
      return result;
    }    

    function strDateToMonthLimit(dateStr) {
      var result;
      var d = new Date(parseInt(dateStr.substr(6, 4)), parseDateNumber(dateStr.substr(3, 2)) - 1, parseDateNumber(dateStr.substr(0, 2)));
      d.setMonth(d.getMonth() - 6); // полгода назад
      result = d.valueOf(); 
      return result;
    }    
    
    function dateValueToStr(value) {
      return dateToStr(new Date(value));
    }
    
    function dateDiffInMonths(value1, value2) {
      var dt1 = new Date(value1);
      var dt2 = new Date(value2);
      var nYears = dt2.getFullYear() - dt1.getFullYear();  
      return dt2.getMonth() - dt1.getMonth() + (nYears!=0 ? nYears*12 : 0);      
    }
    
    function dateAddByMonths(value, months) {
      var dt = new Date(value);
      dt.setMonth(dt.getMonth() + months);
      return dt.valueOf();      
    }
    
    function round(value) {
      return Math.round(value);      
    }
    
    function normalizeAddress(value) {
      var result = value.toUpperCase().replace(new RegExp(';', 'g'), ',').replace(new RegExp('\\.', 'g'), ' ').replace(new RegExp('\\s{2,}', 'g'), ' ');      
      return result;
    }
    
    function monthlyPayment(total, percent, length) {
    	var result = 0;
    	try {
    		result = (percent * total / 12)/(1 - Math.pow((1 + percent/12), -1 * length));
      } catch (e) {}
    	
      return result;
    }
    
    function monthlyPaymentOfPrincipal(total, percent, length, number) {
    	var result = 0;
    	try {
    		result = monthlyPayment(total, percent, length) * Math.pow((1 + percent/12), -1 * length + number - 1);
      } catch (e) {}
      return result;
    }
    
    function outstandingPrincipal(total, percent, length, number) {
    	var result = total;
    	for (var i = 1; i &lt;= number; i++) {
    		result -= monthlyPaymentOfPrincipal(total, percent, length, i);
    	}
      return result;
    }    
    
    function defaultProbability(parametersSummary) {
      return 1 / (1 + Math.exp(-parametersSummary));
    }
  
  </msxsl:script>

  <xsl:template name="calculate-score-parameters">
    <xsl:param name="calculation-date"/>

    <xsl:variable name="report-date">
      <xsl:choose>
        <xsl:when test="$calculation-date"><xsl:value-of select="$calculation-date"/></xsl:when>
        <xsl:otherwise><xsl:value-of select="user:todayStr()"/></xsl:otherwise>
      </xsl:choose>
    </xsl:variable>
    
    <xsl:variable name="debts">
      <debts report-date="{$report-date}">
        <xsl:for-each select=".//Report//ContractData">
          <xsl:sort data-type="number" order="ascending" select="user:strDateToInt(string(@OpenDate))"/>
          <credit state="{@StateID}" d="{@OpenDate}" start="{user:strDateToInt(string(@OpenDate))}">
            
            <xsl:attribute name="finish">
              <xsl:choose>
                <xsl:when test="@RealCloseDate"><xsl:value-of select="user:strDateToInt(string(@RealCloseDate))"/></xsl:when>
                <xsl:otherwise><xsl:value-of select="user:strDateToInt(string($report-date))"/></xsl:otherwise>
              </xsl:choose>
            </xsl:attribute>
            
            <xsl:for-each select="StatementHistory/Statement">
              <xsl:sort data-type="number" order="ascending" select="user:strDateToInt(string(@Date))"/>
              <debt d="{@Date}" date="{user:strDateToInt(string(@Date))}">
                <xsl:attribute name="value">
                  <xsl:choose>
                    <xsl:when test="@OverdueAmountDurationID = 'A'">1</xsl:when>
                    <xsl:when test="@OverdueAmountDurationID = '1'">0</xsl:when>
                    <xsl:when test="string(number(@OverdueAmountDurationID)) != 'NaN'"><xsl:value-of select="number(@OverdueAmountDurationID)"/></xsl:when>
                    <xsl:otherwise>0</xsl:otherwise>
                  </xsl:choose>
                </xsl:attribute>
              </debt>
            </xsl:for-each>
          </credit>
        </xsl:for-each>
      </debts>
    </xsl:variable>
    
    <xsl:variable name="parameters">
      <xsl:if test=".//Report//ContractData">
        
        <BureauScoringData>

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
            
          <CreditReportParameters>

            <xsl:variable name="two-years-before" select="user:strDateToYearLimit(string(msxsl:node-set($debts)/debts/@report-date))"/>

            <xsl:attribute name="OperationalCreditRating">
              <xsl:variable name="op-cred-rate-period">
                <period>
                  <xsl:choose>
                    <xsl:when test="msxsl:node-set($debts)/debts/credit[@state='0']">
                      <xsl:attribute name="start"><xsl:value-of select="user:strDateToMonthLimit(string(msxsl:node-set($debts)/debts/@report-date))"/></xsl:attribute>
                      <xsl:attribute name="finish"><xsl:value-of select="user:strDateToInt(string(msxsl:node-set($debts)/debts/@report-date))"/></xsl:attribute>
                    </xsl:when>
                    <xsl:otherwise>
                      <xsl:variable name="credits">
                        <xsl:for-each select="msxsl:node-set($debts)/debts/credit">
                          <xsl:sort data-type="number" order="descending" select="@finish"/>
                          <xsl:if test="@finish &gt; $two-years-before">
                            <xsl:copy-of select="."/>
                          </xsl:if>
                        </xsl:for-each>
                      </xsl:variable>
                      <xsl:if test="msxsl:node-set($credits)/credit">
                        <xsl:variable name="op-cred-rate-date" select="msxsl:node-set($credits)/credit[1]/@finish"/>
                        <xsl:attribute name="start"><xsl:value-of select="user:strDateToMonthLimit(user:dateValueToStr(number($op-cred-rate-date)))"/></xsl:attribute>
                        <xsl:attribute name="finish"><xsl:value-of select="$op-cred-rate-date"/></xsl:attribute>
                      </xsl:if>
                    </xsl:otherwise>
                  </xsl:choose>
                </period>
              </xsl:variable>

              <xsl:choose>
                <xsl:when test="msxsl:node-set($op-cred-rate-period)/period/@start">
                  <xsl:variable name="debt-values">
                    <xsl:for-each select="msxsl:node-set($debts)//debt[(@date &gt;= msxsl:node-set($op-cred-rate-period)/period/@start) and (@date &lt;= msxsl:node-set($op-cred-rate-period)/period/@finish)]">
                      <xsl:sort order="descending" data-type="number" select="@value"/>
                      <d value="{@value}"/>
                    </xsl:for-each>
                  </xsl:variable>
                  <xsl:choose>
                    <xsl:when test="msxsl:node-set($debt-values)/d"><xsl:value-of select="(msxsl:node-set($debt-values)/d)[1]/@value"/></xsl:when>
                    <xsl:otherwise>0</xsl:otherwise>
                  </xsl:choose>
                </xsl:when>
                <xsl:otherwise>0</xsl:otherwise>
              </xsl:choose>
            </xsl:attribute>

            <xsl:variable name="last-two-years-debts">
              <xsl:variable name="start" select="user:strDateToYearLimit(string(msxsl:node-set($debts)/debts/@report-date))"/>
              <xsl:variable name="finish" select="user:strDateToInt(string(msxsl:node-set($debts)/debts/@report-date))"/>
              <xsl:for-each select="msxsl:node-set($debts)//debt[(@date &gt;= $start) and (@date &lt;= $finish) and (@value &gt; 0)]">
                <xsl:sort order="descending" data-type="number" select="@value"/>
                <xsl:copy-of select="."/>
              </xsl:for-each>
            </xsl:variable>

            <xsl:attribute name="LastTwoYearsMissedPayments"><xsl:value-of select="count(msxsl:node-set($last-two-years-debts)/debt)"/></xsl:attribute>

            <xsl:attribute name="LastTwoYearsMaxMissedContinuouslyPayments">
              <xsl:variable name="max-ovrd" select="(msxsl:node-set($last-two-years-debts)/debt)[1]/@value"/>
              <xsl:choose>
                <xsl:when test="$max-ovrd"><xsl:value-of select="$max-ovrd"/></xsl:when>
                <xsl:otherwise>0</xsl:otherwise>
              </xsl:choose>
            </xsl:attribute>


            <xsl:attribute name="CreditHistoryLength">
              <xsl:value-of select="user:dateDiffInMonths(number(msxsl:node-set($credit-history-period)/period/@from), number(msxsl:node-set($credit-history-period)/period/@to))"/>
            </xsl:attribute>

            <xsl:attribute name="MaxActiveCreditHistoryLength">
          
              <xsl:variable name="contract-points-0">
                <xsl:for-each select="msxsl:node-set($debts)//credit">
                  <point type="s" value="{@start}"/>
                  <point type="f" value="{@finish}"/>
                </xsl:for-each>
              </xsl:variable>

              <xsl:variable name="contract-points-1">
                <xsl:for-each select="msxsl:node-set($contract-points-0)/point">
                  <xsl:sort data-type="number" order="ascending" select="@value"/>
                  <xsl:copy-of select="."/>
                </xsl:for-each>
                <point type="end-point" />
              </xsl:variable>
          
              <xsl:variable name="contract-points-2">
                <xsl:for-each select="msxsl:node-set($contract-points-1)/point">
                  <xsl:variable name="s-count" select="count(preceding-sibling::point[@type='s'])"/>
                  <xsl:variable name="f-count" select="count(preceding-sibling::point[@type='f'])"/>
                  <xsl:if test="($s-count - $f-count) = 0">
                    <xsl:if test="$s-count &gt; 0">
                      <point type="f" value="{(preceding-sibling::point[@type='f'])[last()]/@value}"/>
                    </xsl:if>
                    <xsl:if test="following-sibling::point[@type='f']">
                      <point type="s" value="{@value}"/>
                    </xsl:if>
                  </xsl:if>
                </xsl:for-each>
              </xsl:variable>

              <xsl:variable name="periods-0">
                <xsl:for-each select="msxsl:node-set($contract-points-2)/point">
                  <xsl:if test="@type = 's'">
                    <period start="{@value}" s="{user:dateValueToStr(number(@value))}" f="{user:dateValueToStr(number((following-sibling::point[@type='f'])[1]/@value))}" finish="{(following-sibling::point[@type='f'])[1]/@value}"/>
                  </xsl:if>
                </xsl:for-each>
              </xsl:variable>

              <xsl:variable name="periods-1">
                <xsl:for-each select="msxsl:node-set($periods-0)/period">
                  <xsl:sort data-type="number" order="descending" select="@finish - @start"/>
                  <xsl:copy-of select="."/>
                </xsl:for-each>
              </xsl:variable>

              <xsl:value-of select="user:dateDiffInMonths(number(msxsl:node-set($periods-1)/period[1]/@start), number(msxsl:node-set($periods-1)/period[1]/@finish))"/>
          
            </xsl:attribute>
          
            <xsl:variable name="monthly-payments">
              <xsl:for-each select=".//Report//ContractData">
                <payment>
                  <xsl:if test="@StateID = 0">
                    <!-- Определяем инстолмент/неинстолмент -->
                    <xsl:choose>
                      <xsl:when test="StatementHistory/Statement[@Balance]">
                        <!-- инстолмент -->
                        <xsl:variable name="statements">
                          <xsl:for-each select="StatementHistory/Statement[@OverdueAmountDurationID = '1']">
                            <xsl:sort data-type="number" order="ascending" select="user:strDateToInt(string(@Date))"/>
                            <xsl:copy-of select="."/>
                          </xsl:for-each>
                        </xsl:variable>
                        <xsl:choose>
                          <xsl:when test="StatementHistory/Statement[@NextPayment!=0]">
                            <xsl:variable name="np-statements">
                              <xsl:for-each select="StatementHistory/Statement[((@OverdueAmountDurationID = '1') or (@OverdueAmountDurationID = '0')) and (@NextPayment!=0)]">
                                <xsl:sort data-type="number" order="ascending" select="user:strDateToInt(string(@Date))"/>
                                <xsl:copy-of select="."/>
                              </xsl:for-each>
                            </xsl:variable>
                            <xsl:attribute name="amount">
                              <xsl:choose>
                                <xsl:when test="msxsl:node-set($np-statements)/Statement"><xsl:value-of select="msxsl:node-set($np-statements)/Statement[1]/@NextPayment"/></xsl:when>
                                <xsl:otherwise><xsl:value-of select="(StatementHistory/Statement[@NextPayment!=0])[1]"/></xsl:otherwise>
                              </xsl:choose>
                            </xsl:attribute>
                          </xsl:when>
                          <xsl:when test="msxsl:node-set($statements)/Statement[Balance!=0]">
                            <xsl:variable name="month-count" select="user:dateDiffInMonths(user:strDateToInt(string(msxsl:node-set($statements)/Statement[1]/@Date)), user:strDateToInt(string(msxsl:node-set($statements)/Statement[last()]/@Date))) + 1"/>
                            <xsl:attribute name="amount"><xsl:value-of select="user:round(msxsl:node-set($statements)/Statement[last()]/@Balance div $month-count)"/></xsl:attribute>
                          </xsl:when>
                          <xsl:otherwise>
                            <xsl:attribute name="amount"><xsl:value-of select="user:round(@ContractTotal * 0.10)"/></xsl:attribute>
                          </xsl:otherwise>
                        </xsl:choose>
                      </xsl:when>
                      <xsl:otherwise>
                        <!-- неинстолмент -->
                        <xsl:variable name="card-limit">
                          <xsl:choose>
                            <xsl:when test="StatementHistory/Statement[@Amount!=0]">
                              <xsl:variable name="limits">
                                <xsl:for-each select="StatementHistory/Statement[@Amount!=0]">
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
                        <xsl:attribute name="amount"><xsl:value-of select="user:round($card-limit * 0.05)"/></xsl:attribute>
                      </xsl:otherwise>
                    </xsl:choose>
                  </xsl:if>
                </payment>
              </xsl:for-each>
            </xsl:variable>

            <xsl:attribute name="TotalMonthlyPaymentAmount">
              <xsl:value-of select="sum(msxsl:node-set($monthly-payments)/payment[@amount]/@amount)"/>
            </xsl:attribute>

            <!--<xsl:copy-of select="$monthly-payments"/>-->

          </CreditReportParameters>
          
          <xsl:variable name="max-current-overdue">
            <xsl:variable name="overdue-statements">
              <xsl:for-each select=".//ContractData[(user:strDateToInt(string(@OpenDate)) &lt; user:strDateToInt(string($report-date))) and ((@StateID='0') or (user:strDateToInt(string(@RealCloseDate)) &gt; user:strDateToInt(string($report-date))))]/StatementHistory/Statement[user:strDateToInt(string(@Date)) &lt;= user:strDateToInt(string($report-date))][last()]">
                <xsl:sort data-type="number" order="ascending" select="user:strDateToInt(string(@Date))"/>
                <debt>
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
            </xsl:variable>

            <xsl:variable name="overdues">
              <xsl:for-each select="msxsl:node-set($overdue-statements)/debt[@value!=0]">
                <xsl:sort data-type="number" select="@value" order="descending"/>
                <xsl:copy-of select="."/>
              </xsl:for-each>
            </xsl:variable>

            <xsl:choose>
              <xsl:when test="msxsl:node-set($overdues)/debt">
                <xsl:value-of select="msxsl:node-set($overdues)/debt[1]/@value"/>
              </xsl:when>
              <xsl:otherwise>0</xsl:otherwise>
            </xsl:choose>
          </xsl:variable>

          <xsl:if test="number($max-current-overdue) &lt; 2">

            <xsl:variable name="months-periods-before-request">
              <xsl:call-template name="build-year-before-date-by-months">
                <xsl:with-param name="iteration" select="12"/>
                <xsl:with-param name="finishDateStr" select="concat('01', substring($report-date, 3, 8))"/>
              </xsl:call-template>
            </xsl:variable>

            <xsl:variable name="pd-contracts">
              <xsl:for-each select=".//Report//ContractData">

                <xsl:variable name="is-installment">
                  <xsl:choose>
                    <xsl:when test="StatementHistory/Statement[@Balance]">true</xsl:when>
                    <xsl:when test="@TypeID != '4'">true</xsl:when>
                    <xsl:otherwise>false</xsl:otherwise>
                  </xsl:choose>
                </xsl:variable>

                <xsl:variable name="first-date">
                  <xsl:choose>
                    <xsl:when test="($is-installment != 'true') and ((StatementHistory/Statement[@OutstandingPrincipleAmount]) or (StatementHistory/Statement[@NextPayment]))">
                      <!-- по картам пытаемся вычислить дату активации -->
                      <xsl:variable name="activation-date" select="StatementHistory/Statement[(@OutstandingPrincipleAmount &gt; 0) or (@NextPayment &gt; 0)][1]/@Date"/>
                      <xsl:choose>
                        <xsl:when test="string($activation-date) != ''">
                          <xsl:value-of select="$activation-date"/>
                        </xsl:when>
                        <xsl:otherwise>
                          <xsl:value-of select="StatementHistory/Statement[last()]/@Date"/>
                        </xsl:otherwise>
                        <!-- не была использована -->
                      </xsl:choose>
                    </xsl:when>
                    <xsl:otherwise>
                      <xsl:value-of select="@OpenDate"/>
                    </xsl:otherwise>
                  </xsl:choose>
                </xsl:variable>

                <xsl:variable name="last-date">
                  <xsl:choose>
                    <xsl:when test="@RealCloseDate">
                      <xsl:value-of select="@RealCloseDate"/>
                    </xsl:when>
                    <xsl:otherwise>
                      <xsl:value-of select="$report-date"/>
                    </xsl:otherwise>
                  </xsl:choose>
                </xsl:variable>

                <xsl:if test="not((user:strDateToInt(string($last-date)) &lt; msxsl:node-set($months-periods-before-request)/period[last()]/@start) or (user:strDateToInt(string($first-date)) &gt; msxsl:node-set($months-periods-before-request)/period[1]/@finish))">
                  <contract id="{position()}" first-date="{$first-date}" last-date="{$last-date}" is-installment="{$is-installment}">
                    <xsl:variable name="contract-id" select="position()"/>

                    <xsl:variable name="statements">
                      <xsl:variable name="initial-amount">
                        <xsl:choose>
                          <xsl:when test="($is-installment != 'true') and not(StatementHistory/Statement[@Amount]) and (string(@ContractTotal) != '')">
                            <xsl:value-of select="@ContractTotal"/>
                          </xsl:when>
                          <xsl:when test="($is-installment != 'true') and (StatementHistory/Statement[@Amount])">0</xsl:when>
                          <xsl:when test="string(@ContractTotal) != ''">
                            <xsl:value-of select="@ContractTotal"/>
                          </xsl:when>
                          <xsl:otherwise>0</xsl:otherwise>
                        </xsl:choose>
                      </xsl:variable>

                      <statement contract-id="{$contract-id}" id="0" initial="true" date="{@OpenDate}" amount="{$initial-amount}"/>
                      <xsl:for-each select="StatementHistory/Statement">
                        <xsl:sort data-type="number" order="ascending" select="user:strDateToInt(string(@Date))"/>
                        <statement contract-id="{$contract-id}" id="{position()}" date="{@Date}">
                          <xsl:variable name="date" select="user:strDateToInt(string(@Date))"/>
                          <xsl:attribute name="period">
                            <xsl:variable name="period-id" select="msxsl:node-set($months-periods-before-request)/period[($date &gt;= @start) and ($date &lt; @finish)]/@id"/>
                            <xsl:choose>
                              <xsl:when test="string($period-id) != ''">
                                <xsl:value-of select="$period-id"/>
                              </xsl:when>
                              <xsl:otherwise>0</xsl:otherwise>
                            </xsl:choose>
                          </xsl:attribute>
                          <xsl:variable name="amount">
                            <xsl:if test="($is-installment != 'true') and (string(@Amount) != '')">
                              <xsl:value-of select="@Amount"/>
                            </xsl:if>
                            <xsl:if test="$is-installment = 'true'">
                              <xsl:value-of select="$initial-amount"/>
                            </xsl:if>
                          </xsl:variable>
                          <xsl:if test="string($amount) != ''">
                            <xsl:attribute name="amount">
                              <xsl:value-of select="$amount"/>
                            </xsl:attribute>
                          </xsl:if>
                        </statement>
                      </xsl:for-each>
                    </xsl:variable>

                    <xsl:for-each select="msxsl:node-set($statements)/statement[@period != 0]">
                      <xsl:if test="not(msxsl:node-set($statements)/statement[(@id &gt; current()/@id) and (@period = current()/@period)])">
                        <xsl:if test="user:strDateToInt(string(@date)) &gt;= user:strDateToInt(string($first-date))">
                          <statement>
                            <xsl:copy-of select="@*"/>
                            <xsl:if test="not(@amount)">
                              <xsl:attribute name="amount">
                                <xsl:value-of select="msxsl:node-set($statements)/statement[(@id &lt; current()/@id) and (@amount)][last()]/@amount"/>
                              </xsl:attribute>
                            </xsl:if>
                          </statement>
                        </xsl:if>
                      </xsl:if>
                    </xsl:for-each>

                  </contract>
                </xsl:if>


              </xsl:for-each>
            </xsl:variable>

            <xsl:variable name="segment-periods">
              <xsl:for-each select="msxsl:node-set($months-periods-before-request)/period">
                <period id="{@id}" amount="{sum(msxsl:node-set($pd-contracts)/contract/statement[@period = current()/@id]/@amount)}">
                  <xsl:copy-of select="@start-dt"/>
                  <xsl:copy-of select="@finish-dt"/>
                  <xsl:copy-of select="msxsl:node-set($pd-contracts)/contract/statement[@period = current()/@id]"/>
                </period>
              </xsl:for-each>
            </xsl:variable>

            <xsl:variable name="segment">
              <xsl:variable name="count" select="count(msxsl:node-set($segment-periods)/period[@amount &gt; 0]/@amount)"/>
              <xsl:choose>
                <xsl:when test="$count &gt; 5">
                  <xsl:variable name="amount" select="sum(msxsl:node-set($segment-periods)/period[statement]/@amount)"/>
                  <xsl:value-of select="$amount div $count"/>
                </xsl:when>
                <xsl:otherwise>less-then-6</xsl:otherwise>
              </xsl:choose>
            </xsl:variable>

            <xsl:if test="$segment != 'less-then-6'">

              <xsl:variable name="model-id" select="msxsl:node-set($models)/model[$segment&gt;@segment][last()]/@id" />

              <xsl:variable name="last-statements">

                <xsl:for-each select=".//ContractData[(user:strDateToInt(string(@OpenDate)) &lt; user:strDateToInt(string($report-date))) and ((@StateID='0') or (user:strDateToInt(string(@RealCloseDate)) &gt; user:strDateToInt(string($report-date))))]">
                  <xsl:variable name="last-statement">
                    <xsl:copy-of select="StatementHistory/Statement[user:strDateToInt(string(@Date)) &lt; user:strDateToInt(string($report-date))][last()]"/>
                  </xsl:variable>

                  <xsl:variable name="is-installment">
                    <xsl:choose>
                      <xsl:when test="StatementHistory/Statement[@Balance]">true</xsl:when>
                      <xsl:when test="@TypeID != '4'">true</xsl:when>
                      <xsl:otherwise>false</xsl:otherwise>
                    </xsl:choose>
                  </xsl:variable>

                  <xsl:variable name="limit">
                    <xsl:choose>
                      <xsl:when test="($is-installment != 'true') and (msxsl:node-set($last-statement)/Statement/@Amount)">
                        <xsl:value-of select="msxsl:node-set($last-statement)/Statement/@Amount"/>
                      </xsl:when>
                      <xsl:otherwise>
                        <xsl:value-of select="@ContractTotal"/>
                      </xsl:otherwise>
                    </xsl:choose>
                  </xsl:variable>

                  <xsl:variable name="average-installment-percent" select="0.25"/>

                  <xsl:variable name="installment-length">
                    <xsl:if test="($is-installment = 'true') and (@EstimatedCloseDate)">
                      <xsl:value-of select="user:dateDiffInMonths(user:strDateToInt(string(@OpenDate)), user:strDateToInt(string(@EstimatedCloseDate)))"/>
                    </xsl:if>
                  </xsl:variable>

                  <xsl:variable name="installment-payment">
                    <xsl:choose>
                      <xsl:when test="(number($limit) &gt; 0) and (number($installment-length) &gt; 0)">
                        <xsl:value-of select="user:monthlyPayment(number($limit), number($average-installment-percent), number($installment-length))"/>
                      </xsl:when>
                      <xsl:otherwise>0</xsl:otherwise>
                    </xsl:choose>
                  </xsl:variable>

                  <xsl:variable name="payment-number" select="user:dateDiffInMonths(user:strDateToInt(string(@OpenDate)), user:strDateToInt(string(msxsl:node-set($last-statement)/Statement/@Date)))"/>

                  <xsl:variable name="outstanding-principal-amount">
                    <xsl:choose>
                      <xsl:when test="msxsl:node-set($last-statement)/Statement/@OutstandingPrincipleAmount">
                        <xsl:value-of select="msxsl:node-set($last-statement)/Statement/@OutstandingPrincipleAmount"/>
                      </xsl:when>
                      <xsl:when test="$is-installment = 'true'">
                        <xsl:choose>
                          <xsl:when test="(number($limit) &gt; 0) and (number($installment-length) &gt; 0) and (number($payment-number) &gt; 0)">
                            <xsl:value-of select="user:outstandingPrincipal(number($limit), number($average-installment-percent), number($installment-length), number($payment-number))"/>
                          </xsl:when>
                          <xsl:otherwise>0</xsl:otherwise>
                        </xsl:choose>
                      </xsl:when>
                      <xsl:when test="$is-installment != 'true'">
                        <xsl:value-of select="msxsl:node-set($models)/model[number($model-id)]/default-values/parameter[@name='SUM_OUTSTAND_PRINCIPAL']/@value"/>
                      </xsl:when>
                    </xsl:choose>
                  </xsl:variable>

                  <xsl:variable name="payment-amount">
                    <xsl:choose>
                      <xsl:when test="msxsl:node-set($last-statement)/Statement/@NextPayment">
                        <xsl:value-of select="msxsl:node-set($last-statement)/Statement/@NextPayment"/>
                      </xsl:when>
                      <xsl:when test="$is-installment = 'true'">
                        <xsl:value-of select="$installment-payment"/>
                      </xsl:when>
                      <xsl:when test="$is-installment != 'true'">
                        <xsl:choose>
                          <xsl:when test="number($outstanding-principal-amount) &gt; 0">
                            <xsl:value-of select="0.05 * $outstanding-principal-amount"/>
                          </xsl:when>
                          <xsl:otherwise>0</xsl:otherwise>
                        </xsl:choose>
                      </xsl:when>
                    </xsl:choose>
                  </xsl:variable>

                  <statement open-date="{@OpenDate}" date="{msxsl:node-set($last-statement)/Statement/@Date}" is-installment="{$is-installment}" limit="{$limit}" payment-number="{$payment-number}" outstanding-principal-amount="{$outstanding-principal-amount}" payment-amount="{$payment-amount}" />

                </xsl:for-each>
              </xsl:variable>


              <!--<contracts>
                <xsl:copy-of select="$pd-contracts"/>
              </contracts>

              <periods>
                <xsl:copy-of select="$segment-periods"/>
              </periods>
          
              <segment>
                <xsl:attribute name="model-id"><xsl:value-of select="$model-id"/></xsl:attribute>
                <xsl:value-of select="$segment"/>
              </segment>
            
              <last-statements>
                <xsl:copy-of select="$last-statements"/>
              </last-statements>-->


              <!--
              <debug>
                <xsl:attribute name="segment"><xsl:value-of select="$segment"/></xsl:attribute>
            
                <xsl:attribute name="model-id"><xsl:value-of select="$model-id"/></xsl:attribute>

                <xsl:attribute name="age-param">
                  <xsl:call-template name="age-param">
                    <xsl:with-param name="report-date" select="$report-date"/>
                    <xsl:with-param name="model-id" select="$model-id"/>
                  </xsl:call-template>
                </xsl:attribute>
            
                <xsl:attribute name="idreg-param">
                  <xsl:call-template name="idreg-param">
                    <xsl:with-param name="model-id" select="$model-id"/>
                  </xsl:call-template>
                </xsl:attribute>

                <xsl:attribute name="max-overdue-12-param">
                  <xsl:call-template name="max-overdue-12-param">
                    <xsl:with-param name="report-date" select="$report-date"/>
                    <xsl:with-param name="model-id" select="$model-id"/>
                  </xsl:call-template>
                </xsl:attribute>

                <xsl:attribute name="ch-length-param">
                  <xsl:call-template name="ch-length-param">
                    <xsl:with-param name="report-date" select="$report-date"/>
                    <xsl:with-param name="credit-history-period" select="$credit-history-period"/>
                    <xsl:with-param name="model-id" select="$model-id"/>
                  </xsl:call-template>
                </xsl:attribute>

                <xsl:attribute name="overdue-param">
                  <xsl:call-template name="overdue-param">
                    <xsl:with-param name="max-current-overdue" select="$max-current-overdue"/>
                    <xsl:with-param name="model-id" select="$model-id"/>
                  </xsl:call-template>
                </xsl:attribute>

                <xsl:attribute name="idsalechannel-param">
                  <xsl:call-template name="idsalechannel-param">
                    <xsl:with-param name="model-id" select="$model-id"/>
                  </xsl:call-template>
                </xsl:attribute>

                <xsl:attribute name="sum-cred-param">
                  <xsl:call-template name="sum-cred-param">
                    <xsl:with-param name="model-id" select="$model-id"/>
                  </xsl:call-template>
                </xsl:attribute>

                <xsl:attribute name="sum-stm-param">
                  <xsl:call-template name="sum-stm-param">
                    <xsl:with-param name="model-id" select="$model-id"/>
                    <xsl:with-param name="last-statements" select="$last-statements"/>
                  </xsl:call-template>
                </xsl:attribute>

                <xsl:attribute name="sum-limit-param">
                  <xsl:call-template name="sum-limit-param">
                    <xsl:with-param name="model-id" select="$model-id"/>
                    <xsl:with-param name="last-statements" select="$last-statements"/>
                  </xsl:call-template>
                </xsl:attribute>

                <xsl:attribute name="sum-outstand-principal-dev-sum-limit-param">
                  <xsl:call-template name="sum-outstand-principal-dev-sum-limit-param">
                    <xsl:with-param name="model-id" select="$model-id"/>
                    <xsl:with-param name="last-statements" select="$last-statements"/>
                  </xsl:call-template>
                </xsl:attribute>

              </debug>-->

              <xsl:variable name="params">

                <xsl:variable name="consts">
                  <xsl:copy-of select="msxsl:node-set($models)/model[number($model-id)]/constants/const"/>
                </xsl:variable>

                <xsl:variable name="age-param">
                  <xsl:if test="msxsl:node-set($consts)/const[@name='AGE']">
                    <xsl:call-template name="age-param">
                      <xsl:with-param name="report-date" select="$report-date"/>
                      <xsl:with-param name="model-id" select="$model-id"/>
                    </xsl:call-template>
                  </xsl:if>
                </xsl:variable>

                <xsl:variable name="idreg-param">
                  <xsl:if test="msxsl:node-set($consts)/const[@name='IDREG']">
                    <xsl:call-template name="idreg-param">
                      <xsl:with-param name="model-id" select="$model-id"/>
                    </xsl:call-template>
                  </xsl:if>
                </xsl:variable>


                <xsl:variable name="max-overdue-12-param">
                  <xsl:if test="msxsl:node-set($consts)/const[@name='MAX_OVERDUE_12']">
                    <xsl:call-template name="max-overdue-12-param">
                      <xsl:with-param name="report-date" select="$report-date"/>
                      <xsl:with-param name="model-id" select="$model-id"/>
                    </xsl:call-template>
                  </xsl:if>
                </xsl:variable>


                <xsl:variable name="ch-length-param">
                  <xsl:if test="msxsl:node-set($consts)/const[@name='CH_LENGTH']">
                    <xsl:call-template name="ch-length-param">
                      <xsl:with-param name="report-date" select="$report-date"/>
                      <xsl:with-param name="credit-history-period" select="$credit-history-period"/>
                      <xsl:with-param name="model-id" select="$model-id"/>
                    </xsl:call-template>
                  </xsl:if>
                </xsl:variable>


                <xsl:variable name="overdue-param">
                  <xsl:if test="msxsl:node-set($consts)/const[@name='OVERDUE']">
                    <xsl:call-template name="overdue-param">
                      <xsl:with-param name="max-current-overdue" select="$max-current-overdue"/>
                      <xsl:with-param name="model-id" select="$model-id"/>
                    </xsl:call-template>
                  </xsl:if>
                </xsl:variable>


                <xsl:variable name="idsalechannel-param">
                  <xsl:if test="msxsl:node-set($consts)/const[@name='IDSALECHANNEL']">
                    <xsl:call-template name="idsalechannel-param">
                      <xsl:with-param name="model-id" select="$model-id"/>
                    </xsl:call-template>
                  </xsl:if>
                </xsl:variable>


                <xsl:variable name="sum-cred-param">
                  <xsl:if test="msxsl:node-set($consts)/const[@name='SUM_CRED']">
                    <xsl:call-template name="sum-cred-param">
                      <xsl:with-param name="model-id" select="$model-id"/>
                    </xsl:call-template>
                  </xsl:if>
                </xsl:variable>


                <xsl:variable name="sum-stm-param">
                  <xsl:if test="msxsl:node-set($consts)/const[@name='SUM_STM']">
                    <xsl:call-template name="sum-stm-param">
                      <xsl:with-param name="model-id" select="$model-id"/>
                      <xsl:with-param name="last-statements" select="$last-statements"/>
                    </xsl:call-template>
                  </xsl:if>
                </xsl:variable>


                <xsl:variable name="sum-limit-param">
                  <xsl:if test="msxsl:node-set($consts)/const[@name='SUM_LIMIT']">
                    <xsl:call-template name="sum-limit-param">
                      <xsl:with-param name="model-id" select="$model-id"/>
                      <xsl:with-param name="last-statements" select="$last-statements"/>
                    </xsl:call-template>
                  </xsl:if>
                </xsl:variable>


                <xsl:variable name="sum-outstand-principal-dev-sum-limit-param">
                  <xsl:if test="msxsl:node-set($consts)/const[@name='SUM_OUTSTAND_PRINCIPAL_DEV_SUM_LIMIT']">
                    <xsl:call-template name="sum-outstand-principal-dev-sum-limit-param">
                      <xsl:with-param name="model-id" select="$model-id"/>
                      <xsl:with-param name="last-statements" select="$last-statements"/>
                    </xsl:call-template>
                  </xsl:if>
                </xsl:variable>

                <xsl:for-each select="msxsl:node-set($consts)/const">
                  <param name="{@name}" const="{@value}">
                    <xsl:variable name="value">
                      <xsl:choose>
                        <xsl:when test="@name = 'Const.B0'">1</xsl:when>
                        <xsl:when test="@name = 'AGE'">
                          <xsl:value-of select="$age-param"/>
                        </xsl:when>
                        <xsl:when test="@name = 'SUM_CRED'">
                          <xsl:value-of select="$sum-cred-param"/>
                        </xsl:when>
                        <xsl:when test="@name = 'MAX_OVERDUE_12'">
                          <xsl:value-of select="$max-overdue-12-param"/>
                        </xsl:when>
                        <xsl:when test="@name = 'SUM_OUTSTAND_PRINCIPAL_DEV_SUM_LIMIT'">
                          <xsl:value-of select="$sum-outstand-principal-dev-sum-limit-param"/>
                        </xsl:when>
                        <xsl:when test="@name = 'CH_LENGTH'">
                          <xsl:value-of select="$ch-length-param"/>
                        </xsl:when>
                        <xsl:when test="@name = 'IDSALECHANNEL'">
                          <xsl:value-of select="$idsalechannel-param"/>
                        </xsl:when>
                        <xsl:when test="@name = 'SUM_LIMIT'">
                          <xsl:value-of select="$sum-limit-param"/>
                        </xsl:when>
                        <xsl:when test="@name = 'IDREG'">
                          <xsl:value-of select="$idreg-param"/>
                        </xsl:when>
                        <xsl:when test="@name = 'SUM_STM'">
                          <xsl:value-of select="$sum-stm-param"/>
                        </xsl:when>
                        <xsl:when test="@name = 'OVERDUE'">
                          <xsl:value-of select="$overdue-param"/>
                        </xsl:when>
                      </xsl:choose>
                    </xsl:variable>
                    <xsl:attribute name="value">
                      <xsl:value-of select="$value"/>
                    </xsl:attribute>
                    <xsl:attribute name="mul">
                      <xsl:value-of select="@value * $value"/>
                    </xsl:attribute>
                  </param>
                </xsl:for-each>
              </xsl:variable>


              <DefaultProbabilityParameters>

                <xsl:variable name="default-probability" select="user:defaultProbability(number(sum(msxsl:node-set($params)/param/@mul)))"/>
                <xsl:attribute name="DefaultProbabilityIfKeptLoanBurden"><xsl:value-of select="format-number($default-probability, '0.####', 'ru')"/></xsl:attribute>
                <xsl:attribute name="DefaultProbabilityIfIncreasedLoanBurden">
                  <xsl:variable name="value" select="$default-probability * 1.68"/>
                  <xsl:choose>
                    <xsl:when test="$value &gt; 1">1</xsl:when>
                    <xsl:otherwise><xsl:value-of select="format-number($value, '0.####', 'ru')"/></xsl:otherwise>
                  </xsl:choose>
                </xsl:attribute>
                <xsl:attribute name="DefaultProbabilityIfDecreasedLoanBurden"><xsl:value-of select="format-number($default-probability * 0.93, '0.####', 'ru')"/></xsl:attribute>
              
                <!--<params>
                  <xsl:attribute name="model"><xsl:value-of select="$model-id"/></xsl:attribute>
                  <xsl:copy-of select="$params"/>
                </params>
            
                <default-probability><xsl:value-of select="user:defaultProbability(number(sum(msxsl:node-set($params)/param/@mul)))"/></default-probability>-->

              
              </DefaultProbabilityParameters>

            </xsl:if>

          </xsl:if>

        </BureauScoringData>

      </xsl:if>
    </xsl:variable>

    <xsl:copy-of select="$parameters"/>
    
  </xsl:template>
  
  <xsl:template name="build-year-before-date-by-months">
    <xsl:param name="iteration"/>
    <xsl:param name="finishDateStr"/>
    <xsl:variable name="startDateStr" select="user:dateValueToStr(user:dateAddByMonths(user:strDateToInt(string($finishDateStr)), -1))"/>
    
    <xsl:if test="$iteration &gt; 0">
      <period id="{$iteration}" start="{user:strDateToInt(string($startDateStr))}" finish="{user:strDateToInt(string($finishDateStr))}"  start-dt="{$startDateStr}" finish-dt="{$finishDateStr}"/>
      <xsl:call-template name="build-year-before-date-by-months">
        <xsl:with-param name="iteration" select="$iteration - 1"/>
        <xsl:with-param name="finishDateStr" select="$startDateStr"/>
      </xsl:call-template>
    </xsl:if>
  </xsl:template>

  <xsl:template name="age-param">
    <xsl:param name="report-date"/>
    <xsl:param name="model-id"/>
    <xsl:variable name="age-in-years" select="format-number(user:dateDiffInMonths(user:strDateToInt(string(.//NaturalPersonSubject/@BirthDate)), user:strDateToInt(string($report-date))) div 12, '####', 'ru')"/>
    <xsl:variable name="code" select="msxsl:node-set($models)/model[number($model-id)]/references/parameter[@name='AGE']/reference[($age-in-years &gt; @from) and ($age-in-years &lt;= @to)]/@value"/>
    <xsl:value-of select="$code"/>
  </xsl:template>

  <xsl:template name="idreg-param">
    <xsl:param name="model-id"/>

    <xsl:variable name="region">
      <xsl:variable name="addresses">
        <xsl:variable name="addresses-0">
          <xsl:for-each select=".//Report/TitlePart/NaturalPersonSubject/Address[Caption[(@ID=2) or (@ID=1)]]">
            <xsl:sort order="descending" data-type="number" select="user:strDateToInt(string(@ActualityDate))"/>
            <a><xsl:value-of select="user:normalizeAddress(string(AddressString))"/></a>
          </xsl:for-each>
        </xsl:variable>
        <xsl:for-each select="msxsl:node-set($addresses-0)/a">
          <xsl:if test="not(preceding-sibling::a[text()=current()/text()])">
            <xsl:copy-of select="."/>
          </xsl:if>
        </xsl:for-each>
      </xsl:variable>
      
      <xsl:variable name="region-id"><xsl:apply-templates mode="extract-region-from-addresses" select="msxsl:node-set($addresses)"/></xsl:variable>
      
      <xsl:choose>
        <xsl:when test="string($region-id) != ''"><xsl:value-of select="$region-id"/></xsl:when>
        <xsl:otherwise>-1</xsl:otherwise>
      </xsl:choose>
    </xsl:variable>

    <xsl:variable name="code" select="msxsl:node-set($models)/model[number($model-id)]/references/parameter[@name='IDREG']/reference[($region &gt; @from) and ($region &lt;= @to)]/@value"/>

    <xsl:value-of select="$code"/>
  </xsl:template>

  <xsl:template name="max-overdue-12-param">
    <xsl:param name="report-date"/>
    <xsl:param name="model-id"/>

    <xsl:variable name="date-value-to" select="user:strDateToInt(concat('01', substring($report-date, 3, 8)))"/>
    <xsl:variable name="date-value-from" select="user:dateAddByMonths($date-value-to, -12)"/>

    <xsl:variable name="overdue-statements">
      <xsl:for-each select=".//StatementHistory/Statement[(user:strDateToInt(string(@Date)) &gt;= $date-value-from) and (user:strDateToInt(string(@Date)) &lt; $date-value-to)]">
        <xsl:sort data-type="number" order="ascending" select="user:strDateToInt(string(@Date))"/>
        <debt d="{@Date}" date="{user:strDateToInt(string(@Date))}">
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
    </xsl:variable>

    <xsl:variable name="overdues">
      <xsl:for-each select="msxsl:node-set($overdue-statements)/debt[@value!=0]">
        <xsl:sort data-type="number" select="@value" order="descending"/>
        <xsl:copy-of select="."/>
      </xsl:for-each>
    </xsl:variable>

    <xsl:variable name="overdue">
      <xsl:choose>
        <xsl:when test="msxsl:node-set($overdues)/debt"><xsl:value-of select="msxsl:node-set($overdues)/debt[1]/@value"/></xsl:when>
        <xsl:otherwise>0</xsl:otherwise>
      </xsl:choose>
    </xsl:variable>
    
    <xsl:variable name="code" select="msxsl:node-set($models)/model[number($model-id)]/references/parameter[@name='MAX_OVERDUE_12']/reference[($overdue &gt; @from) and ($overdue &lt;= @to)]/@value"/>
    <xsl:value-of select="$code"/>
  </xsl:template>

  <xsl:template name="ch-length-param">
    <xsl:param name="report-date"/>
    <xsl:param name="credit-history-period"/>
    <xsl:param name="model-id"/>
    <xsl:variable name="len" select="user:dateDiffInMonths(number(msxsl:node-set($credit-history-period)/period/@from), user:strDateToInt(string($report-date)))"/>
    <xsl:variable name="length">
      <xsl:choose>
        <xsl:when test="string(number($len)) != 'NaN'"><xsl:value-of select="$len"/></xsl:when>
        <xsl:otherwise>-1</xsl:otherwise>
      </xsl:choose>
    </xsl:variable>
    <xsl:variable name="code" select="msxsl:node-set($models)/model[number($model-id)]/references/parameter[@name='CH_LENGTH']/reference[($length &gt; @from) and ($length &lt;= @to)]/@value"/>
    <xsl:value-of select="$code"/>
  </xsl:template>

  <xsl:template name="overdue-param">
    <xsl:param name="model-id"/>
    <xsl:param name="max-current-overdue"/>

    <xsl:variable name="code" select="msxsl:node-set($models)/model[number($model-id)]/references/parameter[@name='OVERDUE']/reference[($max-current-overdue &gt; @from) and ($max-current-overdue &lt;= @to)]/@value"/>
    <xsl:value-of select="$code"/>
  </xsl:template>

  <xsl:template name="idsalechannel-param">
    <xsl:param name="model-id"/>
    <xsl:variable name="idsalechannel">
      <xsl:choose>
        <xsl:when test=".//REQUEST/BODY/RequestAttributes/Reason/SalesChannel/@type"><xsl:value-of select=".//REQUEST/BODY/RequestAttributes/Reason/SalesChannel/@type"/></xsl:when>
        <xsl:otherwise>-1</xsl:otherwise>
      </xsl:choose>
    </xsl:variable>  
    <xsl:variable name="code" select="msxsl:node-set($models)/model[number($model-id)]/references/parameter[@name='IDSALECHANNEL']/reference[($idsalechannel &gt; @from) and ($idsalechannel &lt;= @to)]/@value"/>
    <xsl:value-of select="$code"/>
  </xsl:template>

  <xsl:template name="sum-cred-param">
    <xsl:param name="model-id"/>
    <xsl:variable name="sum-cred">
      <xsl:variable name="value" select=".//REQUEST/BODY/RequestAttributes/Reason[((string(@CurrencyID) = '') and (string(@CurrencyCaption) = '')) or (@CurrencyID = '810') or (@CurrencyID = '643') or (@CurrencyCaption = 'RUR') or (@CurrencyCaption = 'RUB')]/@CustomerClaimCreditLimit"/>
      <xsl:choose>
        <xsl:when test="number($value) &gt; 0"><xsl:value-of select="$value"/></xsl:when>
        <xsl:otherwise>-1</xsl:otherwise> 
      </xsl:choose>
    </xsl:variable>
    <xsl:variable name="code" select="msxsl:node-set($models)/model[number($model-id)]/references/parameter[@name='SUM_CRED']/reference[($sum-cred &gt; @from) and ($sum-cred &lt;= @to)]/@value"/>
    <xsl:value-of select="$code"/>
  </xsl:template>

  <xsl:template name="sum-stm-param">
    <xsl:param name="model-id"/>
    <xsl:param name="last-statements"/>
    <xsl:variable name="sum-stm" select="sum(msxsl:node-set($last-statements)/statement/@payment-amount)"/>
    <xsl:variable name="code" select="msxsl:node-set($models)/model[number($model-id)]/references/parameter[@name='SUM_STM']/reference[($sum-stm &gt; @from) and ($sum-stm &lt;= @to)]/@value"/>
    <xsl:value-of select="$code"/>
  </xsl:template>

  <xsl:template name="sum-limit-param">
    <xsl:param name="model-id"/>
    <xsl:param name="last-statements"/>
    <xsl:variable name="sum-limit" select="sum(msxsl:node-set($last-statements)/statement/@limit)"/>
    <xsl:variable name="code" select="msxsl:node-set($models)/model[number($model-id)]/references/parameter[@name='SUM_LIMIT']/reference[($sum-limit &gt; @from) and ($sum-limit &lt;= @to)]/@value"/>
    <xsl:value-of select="$code"/>
  </xsl:template>

  <xsl:template name="sum-outstand-principal-dev-sum-limit-param">
    <xsl:param name="model-id"/>
    <xsl:param name="last-statements"/>
    <xsl:variable name="sum-limit" select="sum(msxsl:node-set($last-statements)/statement/@limit)"/>
    <xsl:variable name="sum-outstand-principal" select="sum(msxsl:node-set($last-statements)/statement/@outstanding-principal-amount)"/>

    <xsl:variable name="value">
      <xsl:choose>
        <xsl:when test="(number($sum-limit) &gt; 0) and (string(number($sum-outstand-principal)) != 'NaN')"><xsl:value-of select="$sum-outstand-principal div $sum-limit"/></xsl:when>
        <xsl:otherwise>-1</xsl:otherwise>
      </xsl:choose>
    </xsl:variable>
    <xsl:variable name="code" select="msxsl:node-set($models)/model[number($model-id)]/references/parameter[@name='SUM_OUTSTAND_PRINCIPAL_DEV_SUM_LIMIT']/reference[($value &gt; @from) and ($value &lt;= @to)]/@value"/>
    <xsl:value-of select="$code"/>
  </xsl:template>
  

</xsl:stylesheet>
