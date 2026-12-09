<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:msxsl="urn:schemas-microsoft-com:xslt" xmlns:user="user" xmlns:js="js" exclude-result-prefixes="msxsl user js">
  <xsl:output version="1.0" method="xml"/>

  <xsl:decimal-format name="amount" decimal-separator='.' />

  <msxsl:script language="JScript" implements-prefix="js">
    
    <![CDATA[
    
    function codeToInt(code) {
      var alphabet = '0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ';
    
      var result = 0;
      for (var i = 0; i < code.length; i++) {
        var value = alphabet.indexOf(code.charAt(code.length - i - 1));
        result += Math.pow(alphabet.length, i) * value;
      }
      return result;      
    }
    
    function dateToStr(date) {
      var dd = new String(date.getDate());
      if (dd.length < 2) dd = '0'+ dd;
      var mm = new String(date.getMonth()+1);
      if (mm.length < 2) mm = '0'+ mm;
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
    
    ]]>
    
  </msxsl:script>
  
  
  
  <!--<xsl:template name="build-equifax-rating" match="/">-->
  <xsl:template name="build-equifax-rating">
    <xsl:param name="calculation-date"/>

    <xsl:variable name="report-date">
      <xsl:choose>
        <xsl:when test="$calculation-date"><xsl:value-of select="$calculation-date"/></xsl:when>
        <xsl:otherwise><xsl:value-of select="js:todayStr()"/></xsl:otherwise>
      </xsl:choose>
    </xsl:variable>

    <xsl:if test="//bureau-credit-report">
      <EquifaxRating>
        <title_part>
          <private>
            <xsl:variable name="title">
              <xsl:for-each select="//bureau-credit-report/Report/TitlePart/NaturalPersonSubject/Title">
                <xsl:sort data-type="number" order="descending" select="js:parseDateNumber(string(@ActualityDate))"/>
                <title lastname="{@LastName}" firstname="{@FirstName}" birthday="{parent::NaturalPersonSubject/@BirthDate}">
                  <xsl:if test="@MiddleName"><xsl:attribute name="middlename"><xsl:value-of select="@MiddleName"/></xsl:attribute></xsl:if>
                  <xsl:if test="parent::NaturalPersonSubject/@BirthPlace"><xsl:attribute name="birthplace"><xsl:value-of select="parent::NaturalPersonSubject/@BirthPlace"/></xsl:attribute></xsl:if>
                </title>
              </xsl:for-each>
              <xsl:for-each select="/result/REQUEST/BODY/NaturalPersonSubject/Title">
                <xsl:sort data-type="number" order="descending" select="js:parseDateNumber(string(@ActualityDate))"/>
                <title lastname="{@LastName}" firstname="{@FirstName}" birthday="{parent::NaturalPersonSubject/@BirthDate}">
                  <xsl:if test="@MiddleName"><xsl:attribute name="middlename"><xsl:value-of select="@MiddleName"/></xsl:attribute></xsl:if>
                  <xsl:if test="parent::NaturalPersonSubject/@BirthPlace"><xsl:attribute name="birthplace"><xsl:value-of select="parent::NaturalPersonSubject/@BirthPlace"/></xsl:attribute></xsl:if>
                </title>
              </xsl:for-each>
            </xsl:variable>
            <lastname><xsl:value-of select="msxsl:node-set($title)/title[1]/@lastname"/></lastname>
            <firstname><xsl:value-of select="msxsl:node-set($title)/title[1]/@firstname"/></firstname>
            <xsl:if test="msxsl:node-set($title)/title[1]/@middlename"><middlename><xsl:value-of select="msxsl:node-set($title)/title[1]/@middlename"/></middlename></xsl:if>
            <birthday><xsl:value-of select="msxsl:node-set($title)/title[1]/@birthday"/></birthday>
            <xsl:if test="msxsl:node-set($title)/title[1]/@birthplace"><birthplace><xsl:value-of select="msxsl:node-set($title)/title[1]/@birthplace"/></birthplace></xsl:if>
            <xsl:variable name="docs">
              <xsl:copy-of select="//bureau-credit-report/Report/TitlePart/NaturalPersonSubject/IdentificationDocument"/>
              <xsl:copy-of select="/result/REQUEST/BODY/NaturalPersonSubject/IdentificationDocument"/>
            </xsl:variable>
            <xsl:for-each select="msxsl:node-set($docs)/IdentificationDocument[@DocDate]">
              <xsl:sort data-type="number" order="descending" select="js:parseDateNumber(string(@DocDate))"/>
              <xsl:if test="not(preceding-sibling::IdentificationDocument[(@DocTypeID=current()/@DocTypeID) and (@DocSer=current()/@DocSer) and (@DocNum=current()/@DocNum)])">
                <doc>
                  <doctype><xsl:value-of select="@DocTypeID"/></doctype>
                  <docno><xsl:value-of select="translate(concat(@DocSer, @DocNum), ' ', '')"/></docno>
                  <docdate><xsl:value-of select="@DocDate"/></docdate>
                  <docplace><xsl:value-of select="@DocDelivInstName"/></docplace>
                </doc>
              </xsl:if>
            </xsl:for-each>
          </private>
        </title_part>
        <xsl:if test="//bureau-credit-report//ContractRecord">
          <base_part>
            <xsl:for-each select="//bureau-credit-report//ContractRecord/ContractData">
              <!--<xsl:sort data-type="number" order="descending" select="js:parseDateNumber(string(@OpenDate))"/>-->
              <xsl:variable name="position" select="position()"/>
              <credit>
                <cred_id><xsl:value-of select="js:codeToInt(string(//bureau-credit-report/Contracts/CBContractCode[$position]))"/></cred_id>
                <cred_first_load><xsl:value-of select="@OpenDate"/></cred_first_load>
                <cred_owner>
                  <xsl:choose>
                    <xsl:when test="parent::ContractRecord/@Ownership = 'true'">1</xsl:when>
                    <xsl:otherwise>0</xsl:otherwise>
                  </xsl:choose>
                </cred_owner>
                <cred_person_num>1</cred_person_num>
                <cred_person_status>0</cred_person_status>
                <cred_sum>
                  <xsl:choose>
                    <xsl:when test="(@TypeID = 4) and (StatementHistory/Statement[@Amount][js:strDateToInt(string(@Date)) &lt; js:strDateToInt(string($report-date))])">
                      <xsl:value-of select="format-number((StatementHistory/Statement[@Amount][js:strDateToInt(string(@Date)) &lt; js:strDateToInt(string($report-date))])[last()]/@Amount, '0.00', 'amount')"/>
                    </xsl:when>
                    <xsl:otherwise><xsl:value-of select="format-number(@ContractTotal, '0.00', 'amount')"/></xsl:otherwise>
                  </xsl:choose>
                </cred_sum>
                <cred_currency><xsl:value-of select="@CurrencyCaption"/></cred_currency>
                <cred_date><xsl:value-of select="@OpenDate"/></cred_date>
                <xsl:if test="@EstimatedCloseDate">
                  <cred_enddate><xsl:value-of select="@EstimatedCloseDate"/></cred_enddate>
                </xsl:if>
                <cred_sum_debt>
                  <xsl:choose>
                    <xsl:when test="js:strDateToInt(string(@RealCloseDate)) &lt; js:strDateToInt(string($report-date))"><xsl:value-of select="format-number(0, '0.00', 'amount')"/></xsl:when>
                    <xsl:when test="StatementHistory/Statement[@OutstandingPrincipleAmount][js:strDateToInt(string(@Date)) &lt; js:strDateToInt(string($report-date))]">
                      <xsl:value-of select="format-number((StatementHistory/Statement[@OutstandingPrincipleAmount][js:strDateToInt(string(@Date)) &lt; js:strDateToInt(string($report-date))])[last()]/@OutstandingPrincipleAmount, '0.00', 'amount')"/>
                    </xsl:when>
                    <xsl:otherwise><xsl:value-of select="format-number(0, '0.00', 'amount')"/></xsl:otherwise>
                  </xsl:choose>
                </cred_sum_debt>
                <xsl:if test="(@TypeID = 4) and ((js:strDateToInt(string(@RealCloseDate)) &gt; js:strDateToInt(string($report-date))) or (@StateID = 0))">
                  <!-- это карта и она активна на момент оценки -->
                  <xsl:variable name="cred_sum_limit">
                    <xsl:for-each select="(StatementHistory/Statement[@OutstandingPrincipleAmount][js:strDateToInt(string(@Date)) &lt; js:strDateToInt(string($report-date))])[last()]">
                      <xsl:choose>
                        <xsl:when test="@Amount"><xsl:value-of select="@Amount - @OutstandingPrincipleAmount"/></xsl:when>
                        <xsl:otherwise><xsl:value-of select="ancestor::ContractData/@ContractTotal - @OutstandingPrincipleAmount"/></xsl:otherwise>
                      </xsl:choose>
                    </xsl:for-each>
                  </xsl:variable>
                  <xsl:if test="(string(number($cred_sum_limit)) != 'NaN') and (number($cred_sum_limit) &gt;= 0)">
                    <cred_sum_limit><xsl:value-of select="format-number($cred_sum_limit, '0.00', 'amount')"/></cred_sum_limit>
                  </xsl:if>
                </xsl:if>
                <delay5>0</delay5>
                <delay30><xsl:choose><xsl:when test="@DebtCountFrom1To29"><xsl:value-of select="@DebtCountFrom1To29"/></xsl:when><xsl:otherwise>0</xsl:otherwise></xsl:choose></delay30>
                <delay60><xsl:choose><xsl:when test="@DebtCountFrom30To59"><xsl:value-of select="@DebtCountFrom30To59"/></xsl:when><xsl:otherwise>0</xsl:otherwise></xsl:choose></delay60>
                <delay90><xsl:choose><xsl:when test="@DebtCountFrom60To89"><xsl:value-of select="@DebtCountFrom60To89"/></xsl:when><xsl:otherwise>0</xsl:otherwise></xsl:choose></delay90>

                <xsl:variable name="delay_more">
                  <xsl:value-of select="@DebtCountFrom90To119 + @DebtCountMore120"/>
                </xsl:variable>
                <xsl:choose>
                  <xsl:when test="(string(number($delay_more)) != 'NaN') and (number($delay_more) &gt;= 0)">
                    <delay_more><xsl:value-of select="$delay_more"/></delay_more>
                  </xsl:when>
                  <xsl:otherwise>
                    <delay_more>0</delay_more>
                  </xsl:otherwise>
                </xsl:choose>
                <!--<delay_more><xsl:value-of select="@DebtCountFrom90To119 + @DebtCountMore120"/></delay_more>-->
                <cred_sum_overdue><xsl:choose><xsl:when test="@CurrentOverdueDebt"><xsl:value-of select="@CurrentOverdueDebt"/></xsl:when><xsl:otherwise>0</xsl:otherwise></xsl:choose></cred_sum_overdue>
                <!--<cred_sum_overdue><xsl:value-of select="@CurrentOverdueDebt"/></cred_sum_overdue>-->
                <cred_day_overdue>
                  <xsl:variable name="cred_day_overdue" select="(StatementHistory/Statement[js:strDateToInt(string(@Date)) &lt; js:strDateToInt(string($report-date))])[last()]/@OverdueAmountDurationID"/>
                  <xsl:choose>
                    <xsl:when test="$cred_day_overdue = '0'">0</xsl:when>
                    <xsl:when test="$cred_day_overdue = '1'">0</xsl:when>
                    <xsl:when test="$cred_day_overdue = 'A'">30</xsl:when>
                    <xsl:when test="string(number($cred_day_overdue)) != 'NaN'"><xsl:value-of select="number($cred_day_overdue) * 30"/></xsl:when>
                    <xsl:otherwise>0</xsl:otherwise>
                  </xsl:choose>
                </cred_day_overdue>
                <cred_prolong>0</cred_prolong>
                <xsl:if test="@RealCloseDate and (js:strDateToInt(string(@RealCloseDate)) &lt; js:strDateToInt(string($report-date)))">
                  <cred_enddate_fact><xsl:value-of select="@RealCloseDate"/></cred_enddate_fact>
                </xsl:if>
                <cred_collateral>0</cred_collateral>
                <cred_update>
                  <xsl:choose>
                    <xsl:when test="js:strDateToInt(string(@LastUpdatedDate)) &lt; js:strDateToInt(string($report-date))"><xsl:value-of select="@LastUpdatedDate"/></xsl:when>
                    <xsl:otherwise>
                      <xsl:choose>
                        <xsl:when test="StatementHistory/Statement[js:strDateToInt(string(@Date)) &lt; js:strDateToInt(string($report-date))]">
                          <xsl:value-of select="(StatementHistory/Statement[js:strDateToInt(string(@Date)) &lt; js:strDateToInt(string($report-date))])[last()]/@Date"/>
                        </xsl:when>
                        <xsl:otherwise><xsl:value-of select="@OpenDate"/></xsl:otherwise>
                      </xsl:choose>
                    </xsl:otherwise>
                  </xsl:choose>
                </cred_update>
                <cred_type>
                  <xsl:choose>
                    <xsl:when test="@TypeID = 4">04</xsl:when>
                    <xsl:otherwise>05</xsl:otherwise>
                  </xsl:choose>
                </cred_type>
                <cred_active>
                  <xsl:choose>
                    <xsl:when test="@StateID = 0">1</xsl:when>
                    <xsl:otherwise>0</xsl:otherwise>
                  </xsl:choose>
                </cred_active>
                <cred_sum_type>1</cred_sum_type>
              </credit>
            </xsl:for-each>
          </base_part>
        </xsl:if>
      </EquifaxRating>
    </xsl:if>

  </xsl:template>

</xsl:stylesheet>
