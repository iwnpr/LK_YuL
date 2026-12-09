<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:msxsl="urn:schemas-microsoft-com:xslt" xmlns:dr="dr" xmlns:js="js" exclude-result-prefixes="msxsl dr js">
  <xsl:output version="1.0" method="xml"/>

  <xsl:decimal-format name="ru" decimal-separator='.' grouping-separator=' '/>

  <msxsl:script language="JScript" implements-prefix="dr">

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

    function dateDiffInYears(value1, value2) {
      var dt1 = new Date(value1);
      var dt2 = new Date(value2);
      var result = -1
      if(value1 &lt;= value2)
      {
        while(true)
        {
          result ++;
          if(result &gt;= 100)
          {
            result = -1
            break;
          }
          
          dt2.setYear(dt2.getFullYear() - 1);
        
          if(dt2.valueOf() &lt; dt1.valueOf())
            break;            
        }
      }
      return result;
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

  </msxsl:script>

  <xsl:template name="build-debt-rating">
  <!--<xsl:template match="/">-->
    <xsl:param name="calculation-date"/>

    <xsl:variable name="report-date">
      <xsl:choose>
        <xsl:when test="$calculation-date">
          <xsl:value-of select="$calculation-date"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="dr:todayStr()"/>
        </xsl:otherwise>
      </xsl:choose>
    </xsl:variable>

    <xsl:variable name="report-date-int">
      <xsl:value-of select="dr:strDateToInt(string($report-date))"/>
    </xsl:variable>

    <xsl:variable name="currencys">
      <xsl:for-each select="//Report//CreditContractRecord/ContractData">
        <xsl:if test="not(preceding::ContractData[@CurrencyCaption = current()/@CurrencyCaption])">
          <currency name="{@CurrencyCaption}"/>
        </xsl:if>
      </xsl:for-each>
    </xsl:variable>

    <xsl:variable name="contracts">
      <contracts  report-date-int="{$report-date-int}" report-date="{$report-date}">
        <xsl:for-each select="//Report//CreditContractRecord">
          <contract open-date-int="{dr:strDateToInt(string(ContractData[1]/@OpenDate))}" open-date="{ContractData[1]/@OpenDate}" currency="{ContractData[1]/@CurrencyCaption}">
            <xsl:for-each select="./StatementHistory/Statement">
              <xsl:sort data-type="number" order="ascending" select="dr:strDateToInt(string(@Date))"/>
              <statement date-int="{dr:strDateToInt(string(@Date))}" date="{@Date}" amount="{@OverdueAmount}">
                <xsl:attribute name="overdue">
                  <xsl:choose>
                    <xsl:when test="@OverdueAmountDurationID = 'A'">1</xsl:when>
                    <xsl:when test="@OverdueAmountDurationID = '1'">0</xsl:when>
                    <xsl:when test="string(number(@OverdueAmountDurationID)) != 'NaN'">
                      <xsl:value-of select="number(@OverdueAmountDurationID)"/>
                    </xsl:when>
                    <xsl:otherwise>0</xsl:otherwise>
                  </xsl:choose>
                </xsl:attribute>
              </statement>
            </xsl:for-each>
          </contract>
        </xsl:for-each>
      </contracts>
    </xsl:variable>

    <xsl:variable name="summary">
      <summary>
        <xsl:copy-of select="msxsl:node-set($contracts)/contracts/@*"/>
        <xsl:for-each select="msxsl:node-set($contracts)/contracts/contract">
          <contract>
            <xsl:copy-of select="@*"/>
            <xsl:call-template name="debt-calculate">
              <xsl:with-param name="pos" select="number(1)"/>
              <xsl:with-param name="p" select="$report-date-int"/>
            </xsl:call-template>
          </contract>
        </xsl:for-each>
        <xsl:call-template name="summary"/>
      </summary>
    </xsl:variable>

    <xsl:if test="msxsl:node-set($summary)/*">
      <DebtRating>
        <xsl:for-each select="msxsl:node-set($currencys)/currency">
          <xsl:call-template name="outstanding-debt">
            <xsl:with-param name="curr" select="@name"/>
            <xsl:with-param name="summary" select="$summary"/>
          </xsl:call-template>
        </xsl:for-each>

        <xsl:for-each select="msxsl:node-set($currencys)/currency">
          <xsl:call-template name="overdue-count">
            <xsl:with-param name="curr" select="@name"/>
            <xsl:with-param name="summary" select="$summary"/>
          </xsl:call-template>
        </xsl:for-each>

        <xsl:copy-of select="msxsl:node-set($summary)/summary/TotalMonthlyPayment"/>
        <xsl:copy-of select="msxsl:node-set($summary)/summary/CreditCount"/>

      </DebtRating>
    </xsl:if>
  </xsl:template>





  <xsl:template name="outstanding-debt">
    <xsl:param name="curr"/>
    <xsl:param name="summary"/>

    <xsl:if test="msxsl:node-set($summary)//current-debt[@currency = $curr]">
      <xsl:variable name="overdue-types">
        <xsl:for-each select="msxsl:node-set($summary)//current-debt[@currency = $curr]">
          <xsl:if test="not(preceding::current-debt[(@currency = $curr) and (@overdue = current()/@overdue)])">
            <overdue type="{@overdue}"/>
          </xsl:if>
        </xsl:for-each>
      </xsl:variable>

      <xsl:for-each select="msxsl:node-set($overdue-types)/overdue">
        <OutstandingDebt type="{number(current()/@type)}">
          <Count>
            <xsl:value-of select="count(msxsl:node-set($summary)//current-debt[(@currency = $curr) and (number(@overdue) = number(current()/@type))])"/>
          </Count>
          <Sum Currency="{$curr}">
            <xsl:copy-of select="sum(msxsl:node-set($summary)//current-debt[(@currency = $curr) and (number(@overdue) = number(current()/@type))]/@amount)"/>
          </Sum>
        </OutstandingDebt>
      </xsl:for-each>
    </xsl:if>
  </xsl:template>
  
  


  <xsl:template name="overdue-count">
    <xsl:param name="curr"/>
    <xsl:param name="summary"/>

    <xsl:if test="msxsl:node-set($summary)//debt[@currency = $curr]">
      <xsl:variable name="overdue-types">
        <xsl:for-each select="msxsl:node-set($summary)//debt[@currency = $curr]">
          <xsl:if test="not(preceding::debt[(@currency = $curr) and (@overdue = current()/@overdue)])">
            <overdue type="{@overdue}"/>
          </xsl:if>
        </xsl:for-each>
      </xsl:variable>

      <xsl:variable name="periods">
        <xsl:for-each select="msxsl:node-set($summary)//debt[@currency = $curr]">
          <xsl:if test="not(preceding::debt[(@currency = $curr) and (@period = current()/@period)])">
            <period type="{@period}"/>
          </xsl:if>
        </xsl:for-each>
      </xsl:variable>


      <xsl:for-each select="msxsl:node-set($periods)/period">
        <xsl:sort data-type="number" order="ascending" select="@type"/>
        <xsl:variable name="p" select="number(current()/@type)"/>
        <xsl:for-each select="msxsl:node-set($overdue-types)/overdue">
          <xsl:sort data-type="number" order="ascending" select="@type"/>
          <xsl:variable name="d" select="number(current()/@type)"/>
          <xsl:if test="count(msxsl:node-set($summary)//debt[(@currency = $curr) and (number(@overdue) = $d) and (number(@period) = $p)]) &gt; 0">
            <OverdueCount period="{$p}" type="{number(current()/@type)}">
              <Count>
                <xsl:value-of select="count(msxsl:node-set($summary)//debt[(@currency = $curr) and (number(@overdue) = $d) and (number(@period) = $p)])"/>
              </Count>
              <Sum Currency="{$curr}">
                <!--<xsl:copy-of select="format-number(sum(msxsl:node-set($summary)//debt[(@currency = $curr) and (number(@overdue) = $d) and (number(@period) = $p)]/@amount), '0.##', 'ru')"/>-->
                <xsl:variable name="max-amount">
                  <xsl:for-each select="msxsl:node-set($summary)//debt[(@currency = $curr) and (number(@overdue) = $d) and (number(@period) = $p)]">
                    <xsl:sort data-type="number" order="descending" select="@amount"/>
                    <xsl:copy-of select="."/>
                  </xsl:for-each>
                </xsl:variable>
                <xsl:copy-of select="format-number(msxsl:node-set($max-amount)//debt[(@currency = $curr) and (number(@overdue) = $d) and (number(@period) = $p)][1]/@amount, '0.##', 'ru')"/>
              </Sum>
            </OverdueCount>
          </xsl:if>
        </xsl:for-each>
      </xsl:for-each>      
    </xsl:if>
  </xsl:template>


  
  
  <xsl:template name="debt-calculate">
    <xsl:param name="pos"/>
    <xsl:param name="p"/>

    <xsl:choose>
      <xsl:when test="./statement[number($pos)]">
        <xsl:choose>
          <xsl:when test="(./statement[number($pos)]/@overdue != 0) and (./statement[number($pos + 1)]/@overdue &lt;= ./statement[number($pos)]/@overdue) ">
            <debt id="{number($pos)}" currency="{./@currency}" period="{substring-before(format-number(dr:dateDiffInYears(number(./statement[number($pos)]/@date-int), number($p)), '0.00', 'ru'), '.')}">
                <xsl:copy-of select="./statement[number($pos)]/@*"/>
            </debt>
          </xsl:when>
        </xsl:choose>
        <xsl:call-template name="debt-calculate">
          <xsl:with-param name="pos" select="number($pos + 1)"/>
          <xsl:with-param name="p" select="$p"/>
        </xsl:call-template>
      </xsl:when>
      <xsl:otherwise>
        <xsl:choose>
          <xsl:when test="./statement[number($pos - 1)]/@overdue != 0">
            <current-debt id="{number($pos - 1)}" currency="{./@currency}" period="{substring-before(format-number((dr:dateDiffInMonths(number(./statement[number($pos - 1)]/@date-int), number($p)) div 12), '0.00', 'ru'), '.')}">
              <xsl:copy-of select="./statement[number($pos - 1)]/@*"/>
            </current-debt>
          </xsl:when>
        </xsl:choose>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

  
  
  <xsl:template name="summary">
    <xsl:for-each select="//Report/MainPart/Summary/CurrencyState">
      <TotalMonthlyPayment Currency="{./@Currency}">
        <xsl:value-of select="./@MonthlyPayment"/>
      </TotalMonthlyPayment>
    </xsl:for-each>
    <CreditCount>
      <xsl:value-of select="count(//Report/MainPart/CreditContractRecord)"/>
    </CreditCount>
  </xsl:template>

</xsl:stylesheet>
