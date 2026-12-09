<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:msxsl="urn:schemas-microsoft-com:xslt" xmlns:user="user" xmlns:js="js" exclude-result-prefixes="msxsl user js">
  <xsl:output version="1.0" encoding="utf-8" method="xml" indent="yes" omit-xml-declaration="yes"/>

  <xsl:include href="currency.xsl"/>
  
  <xsl:decimal-format name="number" decimal-separator='.'/>
  
  <msxsl:script language="JScript" implements-prefix="js">
    
    function formatDate(dateStr) {
      return dateStr.substr(6, 4) + "-" + dateStr.substr(3, 2) + "-" + dateStr.substr(0, 2);
    }
    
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
    
  </msxsl:script>
  
  
  <!--<xsl:template name="build-s1-scoring">-->
  <xsl:template name="build-s1-scoring" match="/">
  <xsl:param name="calculation-date"/>
    
    <xsl:variable name="report-date">
      <xsl:choose>
        <xsl:when test="$calculation-date"><xsl:value-of select="$calculation-date"/></xsl:when>
        <!--<xsl:otherwise><xsl:value-of select="js:todayStr()"/></xsl:otherwise>-->
        <!--<xsl:otherwise>27.01.2012</xsl:otherwise>-->
        <xsl:otherwise>27.03.2014</xsl:otherwise>
      </xsl:choose>
    </xsl:variable>
    
    <xsl:variable name="s1-input">
      <StrategyOneRequest type="A">
        <Header>
          <InquiryCode><xsl:value-of select="//result/log-id"/></InquiryCode>
          <ProcessCode>RSCB2014</ProcessCode>
          <OrganizationCode>9999</OrganizationCode>
        </Header>
        <Body>
          <RecordNR>
            <CallNumber v="1" />
            <OrganizationCode v="9999"/>
            <Inq_Date v="{js:formatDate(string(//result/@response-datetime))}" />
            <Financial_Institute_code v="9999" />
            <C_B_Subject_Code v="{//bureau-credit-report/@CBSubjectCode}" />
            <Date_of_Birth v="{js:formatDate(string(//result/REQUEST/BODY/NaturalPersonSubject/@BirthDate))}"/>
            <xsl:if test="//subtask-result[@name='previous-requests']/result/AdditionalPart">
              <xsl:variable name="start-date" select="js:dateAddByMonths(js:strDateToInt(string($report-date)), -1)" />
              <Recent_Requests v="{count((//subtask-result[@name='previous-requests']/result/AdditionalPart)[1]/Request[(js:strDateToInt(string(@RequestDateTime)) &gt;= $start-date) and (js:strDateToInt(string(@RequestDateTime)) &lt;= js:strDateToInt(string($report-date)))] )}"/>
            </xsl:if>
            <xsl:for-each select="(//result/REQUEST/BODY/RequestAttributes/Reason)[1]">
              <REQ_Type_of_financing>
                <xsl:attribute name="v">
                  <xsl:choose>
                    <xsl:when test="(@ID = 4) or (@ID = 15)">C</xsl:when>
                    <xsl:otherwise>I</xsl:otherwise>
                  </xsl:choose>
                </xsl:attribute>
              </REQ_Type_of_financing>
            </xsl:for-each>
            <REQ_Phase v="RQ"/>
            <REQ_Role>
              <xsl:attribute name="v">
                <xsl:choose>
                  <xsl:when test="//result/REQUEST/BODY/LegalPersonSubject">B</xsl:when>
                  <xsl:otherwise>A</xsl:otherwise>
                </xsl:choose>
              </xsl:attribute>
            </REQ_Role>
            <Requested_Date v="{js:formatDate(string($report-date))}" />
            <xsl:for-each select="(//result/REQUEST/BODY/RequestAttributes/Reason)[1]">
              <xsl:if test="@CustomerClaimCreditLimit">
                <Application_Amount v="{format-number(js:calculateAmountInRubles(number(@CustomerClaimCreditLimit), string(@CurrencyCaption), string($report-date)), '0.####', 'number')}"/>
              </xsl:if>
              <xsl:if test="@CurrencyID">
                <REQ_Currency_code v="643"/>
              </xsl:if>
            </xsl:for-each>
            <xsl:variable name="start-date-t12" select="js:dateAddByMonths(js:strDateToInt(string($report-date)), -12)" />
            <NUM_REQ_T12 v="{count((//subtask-result[@name='previous-requests']/result/AdditionalPart)[1]/Request[(js:strDateToInt(string(@RequestDateTime)) &gt;= $start-date-t12) and (js:strDateToInt(string(@RequestDateTime)) &lt;= js:strDateToInt(string($report-date)))] )}"/>
            <xsl:variable name="start-date-t24" select="js:dateAddByMonths(js:strDateToInt(string($report-date)), -24)" />
            <NUM_REQ_T24 v="{count((//subtask-result[@name='previous-requests']/result/AdditionalPart)[1]/Request[(js:strDateToInt(string(@RequestDateTime)) &gt;= $start-date-t24) and (js:strDateToInt(string(@RequestDateTime)) &lt;= js:strDateToInt(string($report-date)))] )}"/>
            <xsl:variable name="start-date-t6" select="js:dateAddByMonths(js:strDateToInt(string($report-date)), -6)" />
            <NUM_REQ_T6 v="{count((//subtask-result[@name='previous-requests']/result/AdditionalPart)[1]/Request[(js:strDateToInt(string(@RequestDateTime)) &gt;= $start-date-t6) and (js:strDateToInt(string(@RequestDateTime)) &lt;= js:strDateToInt(string($report-date)))] )}"/>
            <NUM_REQ_T999 v="{count((//subtask-result[@name='previous-requests']/result/AdditionalPart)[1]/Request[js:strDateToInt(string(@RequestDateTime)) &lt;= js:strDateToInt(string($report-date))])}"/>
          </RecordNR>

          <xsl:if test="//bureau-credit-report/Report/MainPart/CreditContractRecord/ContractData[js:strDateToInt(string(@OpenDate)) &lt; js:strDateToInt(string($report-date))]">
            <RecordRR>

              <!-- выбираем все данные, которые были раньше даты отчета -->
              <xsl:variable name="contracts">
                <xsl:for-each select="//bureau-credit-report/Report/MainPart/CreditContractRecord/ContractData">
                  <xsl:variable name="position" select="position()"/>
                  <xsl:if test="js:strDateToInt(string(@OpenDate)) &lt; js:strDateToInt(string($report-date))">
                    <contract>
                      <xsl:attribute name="CBContractCode"><xsl:value-of select="(ancestor::bureau-credit-report)[1]/Contracts/CBContractCode[@ID=$position]"/></xsl:attribute>
                      <xsl:copy-of select="@*"/>
                      <xsl:for-each select="StatementHistory/Statement[js:strDateToInt(string(@Date)) &lt; js:strDateToInt(string($report-date))]">
                        <xsl:sort order="descending" data-type="number" select="js:strDateToInt(string(@Date))"/>
                        <statement>
                          <xsl:copy-of select="@*"/>
                          <xsl:attribute name="overdue">
                            <xsl:choose>
                              <xsl:when test="@OverdueAmountDurationID = 'A'">1</xsl:when>
                              <xsl:when test="@OverdueAmountDurationID = '1'">0</xsl:when>
                              <xsl:when test="string(number(@OverdueAmountDurationID)) != 'NaN'"><xsl:value-of select="number(@OverdueAmountDurationID)"/></xsl:when>
                              <xsl:otherwise>0</xsl:otherwise>
                            </xsl:choose>
                          </xsl:attribute>
                        </statement>
                      </xsl:for-each>
                    </contract>
                  </xsl:if>  
                </xsl:for-each>
              </xsl:variable>

              <!--<xsl:copy-of select="$contracts"/>-->
              
              <xsl:for-each select="msxsl:node-set($contracts)/contract">

                <xsl:variable name="currency" select="@CurrencyCaption"/>

                <Record>
                  <!--<Contract_Record_Number v="{$position}" />-->
                  
                  <Contract_Record_Number v="{position()}" />
                  
                  <CB_Contract_Code v="{@CBContractCode}" />
                  
                  <Category_Type>
                    <xsl:attribute name="v">
                      <xsl:choose>
                        <xsl:when test="(@TypeID = 4) or (@TypeID = 15)">C</xsl:when>
                        <!--<xsl:when test="StatementHistory/Statement[@Balance]">I</xsl:when>-->
                        <xsl:otherwise>I</xsl:otherwise>    
                      </xsl:choose>
                    </xsl:attribute>
                  </Category_Type>
                  
                  <Type_of_Contract>
                    <xsl:attribute name="v">
                      <xsl:choose>
                        <xsl:when test="@TypeID = 1">1</xsl:when>
                        <xsl:when test="@TypeID = 2">4</xsl:when>
                        <xsl:when test="@TypeID = 3">6</xsl:when>
                        <xsl:when test="@TypeID = 4">7</xsl:when>
                        <xsl:when test="@TypeID = 5">9</xsl:when>
                        <xsl:when test="@TypeID = 6">10</xsl:when>
                        <xsl:when test="@TypeID = 7">11</xsl:when>
                        <xsl:when test="@TypeID = 8">12</xsl:when>
                        <xsl:when test="@TypeID = 9">13</xsl:when>
                        <xsl:when test="@TypeID = 10">14</xsl:when>
                        <xsl:when test="@TypeID = 11">15</xsl:when>
                        <xsl:when test="@TypeID = 12">9</xsl:when>
                        <xsl:when test="@TypeID = 13">9</xsl:when>
                        <xsl:otherwise>9</xsl:otherwise>
                      </xsl:choose>
                    </xsl:attribute>
                  </Type_of_Contract>
                  
                  <Role>
                    <xsl:attribute name="v">
                      <xsl:choose>
                        <xsl:when test="@RelationID = 1">A</xsl:when>
                        <xsl:when test="@RelationID = 4">C</xsl:when>
                        <xsl:when test="@RelationID = 5">G</xsl:when>
                        <xsl:when test="@RelationID = 2">S</xsl:when>
                        <xsl:when test="@RelationID = 3">U</xsl:when>
                        <xsl:when test="@RelationID = 9">B</xsl:when>
                        <xsl:otherwise>A</xsl:otherwise>
                      </xsl:choose>
                    </xsl:attribute>
                  </Role>
                  
                  <Phase>
                    <xsl:attribute name="v">
                      <xsl:choose>
                        <xsl:when test="@StateID = 0">LV</xsl:when>
                        <xsl:when test="@StateID = 1">TM</xsl:when>
                        <xsl:otherwise>TM</xsl:otherwise>
                      </xsl:choose>
                    </xsl:attribute>
                  </Phase>
                  
                  <Start_Date v="{js:formatDate(string(@OpenDate))}"/>
                  
                  <xsl:if test="@RealCloseDate">
                    <Actual_end_date v="{js:formatDate(string(@RealCloseDate))}"/>
                  </xsl:if>
                  
                  <End_Date v="{js:formatDate(string(@EstimatedCloseDate))}"/>
                  
                  <xsl:if test="@MoneyBack">
                    <Reimboursement_by_Collateral v="{@MoneyBack}"/>
                  </xsl:if>
                  
                  <Financed_Amount v="{format-number(js:calculateAmountInRubles(number(@ContractTotal), string(@CurrencyCaption), string(@OpenDate)), '0.####', 'number')}" />
                  
                  <Currency_code v="643"/>
                  
                  <xsl:if test="statement[@Balance]">
                    <xsl:variable name="last" select="(statement[@Balance])[1]/@Balance"/>
                    <xsl:variable name="date" select="(statement[@Balance])[1]/@Date"/>
                    <xsl:variable name="before-last">
                      <xsl:choose>
                        <xsl:when test="(statement[@Balance])[2]/@Balance"><xsl:value-of select="(statement[@Balance])[2]/@Balance"/></xsl:when>
                        <xsl:otherwise>0</xsl:otherwise>
                      </xsl:choose>
                    </xsl:variable>
                    <Balance>
                      <xsl:attribute name="v">
                        <xsl:choose>
                          <xsl:when test="string($last) != ''"><xsl:value-of select="format-number(js:calculateAmountInRubles(number($last - $before-last), string(@CurrencyCaption), string($date)), '0.####', 'number')"/></xsl:when>
                          <xsl:otherwise>0</xsl:otherwise>
                        </xsl:choose>
                      </xsl:attribute>
                    </Balance>
                  </xsl:if>
                  
                  <Payment_Frequency v="3"/>

                  <xsl:for-each select="(statement[@OutstandingPrincipleAmount])[1]">
                    <Outstanding_Amount v="{format-number(js:calculateAmountInRubles(number(@OutstandingPrincipleAmount), string($currency), string(@Date)), '0.####', 'number')}"/>
                  </xsl:for-each>

                  <xsl:if test="statement[@OverdueAmountDurationID='1']">
                    <Date_of_last_payment v="{js:formatDate(string((statement[@OverdueAmountDurationID='1'])[1]/@Date))}"/>
                  </xsl:if>

                  <xsl:variable name="overdue-statements-by-length">
                    <xsl:for-each select="statement">
                      <xsl:sort data-type="number" order="descending" select="@overdue"/>
                      <xsl:copy-of select="."/>
                    </xsl:for-each>
                  </xsl:variable>
                  <Maximum_level_of_default v="{msxsl:node-set($overdue-statements-by-length)/statement[1]/@OverdueAmountDurationID}"/>

                  <xsl:variable name="overdue-statements-by-amount">
                    <xsl:for-each select="statement">
                      <xsl:sort data-type="number" order="descending" select="js:calculateAmountInRubles(number(@OverdueAmount), string($currency), string(@Date))"/>
                      <xsl:copy-of select="."/>
                    </xsl:for-each>
                  </xsl:variable>
                  <Maximum_unpaid_amount v="{format-number(js:calculateAmountInRubles(number(msxsl:node-set($overdue-statements-by-amount)/statement[1]/@OverdueAmount), string($currency), string(msxsl:node-set($overdue-statements-by-amount)/statement[1]/@Date)), '0.####', 'number')}"/>

                  <Date_Of_Last_Update>
                    <xsl:attribute name="v">
                      <xsl:choose>
                        <xsl:when test="js:strDateToInt(string(@LastUpdatedDate)) &lt; js:strDateToInt(string($report-date))"><xsl:value-of select="js:formatDate(string(@LastUpdatedDate))"/></xsl:when>
                        <xsl:when test="statement"><xsl:value-of select="js:formatDate(string(statement[1]/@Date))"/></xsl:when>
                        <xsl:otherwise><xsl:value-of select="js:formatDate(string(@OpenDate))"/></xsl:otherwise>
                      </xsl:choose>
                    </xsl:attribute>
                  </Date_Of_Last_Update>

                  <xsl:variable name="initial-date" select="$report-date"/>
                  <!--<xsl:variable name="initial-date" select="statement[1]/@Date"/>-->

                  <xsl:for-each select="statement">
                    <xsl:variable name="type" select="js:dateDiffInMonths(js:strDateToInt(string(@Date)), js:strDateToInt(string($initial-date)))"/>
                    <xsl:if test="$type &lt; 12">
                      <xsl:if test="not(preceding-sibling::statement[js:dateDiffInMonths(js:strDateToInt(string(@Date)), js:strDateToInt(string($initial-date))) = $type])">
                        <xsl:variable name="type-postfix"><xsl:if test="$type &gt; 0"><xsl:value-of select="concat('_', $type)"/></xsl:if></xsl:variable>
                        <xsl:element name="{concat('Past_Due_Amount_last_update_month', $type-postfix)}">
                          <xsl:attribute name="v"><xsl:value-of select="format-number(js:calculateAmountInRubles(number(@OverdueAmount), string($currency), string(@Date)), '0.####', 'number')"/></xsl:attribute>
                        </xsl:element>
                      </xsl:if>
                    </xsl:if>  
                  </xsl:for-each>
                  
                  <xsl:for-each select="statement">
                    <xsl:variable name="type" select="js:dateDiffInMonths(js:strDateToInt(string(@Date)), js:strDateToInt(string($initial-date)))"/>
                    <xsl:if test="$type &lt; 12">
                      <xsl:if test="not(preceding-sibling::statement[js:dateDiffInMonths(js:strDateToInt(string(@Date)), js:strDateToInt(string($initial-date))) = $type])">
                        <xsl:variable name="type-postfix"><xsl:if test="$type &gt; 0"><xsl:value-of select="concat('_', $type)"/></xsl:if></xsl:variable>
                        <xsl:element name="{concat('Manner_of_payment_last_update_month', $type-postfix)}">
                          <xsl:attribute name="v"><xsl:value-of select="@OverdueAmountDurationID"/></xsl:attribute>
                        </xsl:element>
                      </xsl:if>
                    </xsl:if>  
                  </xsl:for-each>
                  
                  <xsl:for-each select="statement">
                    <xsl:variable name="type" select="js:dateDiffInMonths(js:strDateToInt(string(@Date)), js:strDateToInt(string($initial-date)))"/>
                    <xsl:if test="($type &lt; 12) and (@OutstandingPrincipleAmount)">
                      <xsl:if test="not(preceding-sibling::statement[js:dateDiffInMonths(js:strDateToInt(string(@Date)), js:strDateToInt(string($initial-date))) = $type])">
                        <xsl:variable name="type-postfix"><xsl:if test="$type &gt; 0"><xsl:value-of select="concat('_', $type)"/></xsl:if></xsl:variable>
                        <xsl:element name="{concat('Outstanding_Principal_Amount_last_update_month', $type-postfix)}">
                          <xsl:attribute name="v"><xsl:value-of select="format-number(js:calculateAmountInRubles(number(@OutstandingPrincipleAmount), string($currency), string(@Date)), '0.####', 'number')"/></xsl:attribute>
                        </xsl:element>
                      </xsl:if>
                    </xsl:if>  
                  </xsl:for-each>

                  <xsl:if test="(@TypeID = 4) or (@TypeID = 15)">
                    <xsl:variable name="limit" select="@ContractTotal"/>

                    <xsl:for-each select="statement">
                      <xsl:variable name="type" select="js:dateDiffInMonths(js:strDateToInt(string(@Date)), js:strDateToInt(string($initial-date)))"/>
                      <xsl:if test="($type &lt; 3) and (@OutstandingPrincipleAmount)">
                        <xsl:variable name="s-limit">
                          <xsl:choose>
                            <xsl:when test="@Amount"><xsl:value-of select="@Amount"/></xsl:when>
                            <xsl:otherwise><xsl:value-of select="$limit"/></xsl:otherwise>
                          </xsl:choose>
                        </xsl:variable>

                        <xsl:if test="$s-limit &gt; 0">
                          <xsl:if test="not(preceding-sibling::statement[js:dateDiffInMonths(js:strDateToInt(string(@Date)), js:strDateToInt(string($initial-date))) = $type])">
                            <xsl:variable name="type-postfix"><xsl:if test="$type &gt; 0"><xsl:value-of select="concat('_', $type)"/></xsl:if></xsl:variable>
                            <xsl:element name="{concat('Credit_limit_for_cards_last_update_month', $type-postfix)}">
                              <xsl:attribute name="v"><xsl:value-of select="format-number(100 * @OutstandingPrincipleAmount div $s-limit, '0.####', 'number')"/></xsl:attribute>
                            </xsl:element>
                          </xsl:if>
                        </xsl:if>  
                      </xsl:if>  
                    </xsl:for-each>
                  </xsl:if>

                  <xsl:if test="msxsl:node-set($overdue-statements-by-amount)/statement[@OverdueAmount &gt; 0]">
                    <DAT_MAX_RSD v="{js:formatDate(string(msxsl:node-set($overdue-statements-by-amount)/statement[1]/@Date))}"/>
                  </xsl:if>  
                </Record>
              </xsl:for-each>

              <!--<xsl:for-each select="">
                
              </xsl:for-each>-->
              
            </RecordRR>
          </xsl:if>
          
        </Body>
      </StrategyOneRequest>
    </xsl:variable>

    <xsl:copy-of select="$s1-input"/>

  </xsl:template>

</xsl:stylesheet>
