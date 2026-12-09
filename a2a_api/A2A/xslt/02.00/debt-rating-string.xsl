<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:msxsl="urn:schemas-microsoft-com:xslt" xmlns:drs="drs" xmlns:js="js" exclude-result-prefixes="msxsl drs js">
  <xsl:output version="1.0" method="xml"/>

  <xsl:decimal-format name="ru" decimal-separator='.' grouping-separator=' '/>

  <msxsl:script language="JScript" implements-prefix="drs">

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


  <xsl:template name="build-debt-rating-string">
  <!--<xsl:template match="/">-->
      <xsl:param name="calculation-date"/>

    <xsl:variable name="report-date">
      <xsl:choose>
        <xsl:when test="$calculation-date">
          <xsl:value-of select="$calculation-date"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="drs:todayStr()"/>
        </xsl:otherwise>
      </xsl:choose>
    </xsl:variable>

    <xsl:variable name="report-date-int">
      <xsl:value-of select="drs:strDateToInt(string($report-date))"/>
    </xsl:variable>

    <xsl:variable name="currencys">
      <xsl:for-each select="//Report//ContractRecord/ContractData">
        <xsl:if test="not(preceding::ContractData[@CurrencyCaption = current()/@CurrencyCaption])">
          <currency name="{@CurrencyCaption}"/>
        </xsl:if>
      </xsl:for-each>
    </xsl:variable>

    <xsl:variable name="contracts">
      <contracts  report-date-int="{$report-date-int}" report-date="{$report-date}">
        <xsl:for-each select="//Report//ContractData">
          <contract open-date-int="{drs:strDateToInt(string(@OpenDate))}" open-date="{@OpenDate}" currency="{@CurrencyCaption}">
            <xsl:for-each select="./StatementHistory/Statement">
              <xsl:sort data-type="number" order="ascending" select="drs:strDateToInt(string(@Date))"/>
              <statement date-int="{drs:strDateToInt(string(@Date))}" date="{@Date}" amount="{@OverdueAmount}">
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
            <xsl:call-template name="debt-calculate-string">
              <xsl:with-param name="pos" select="number(1)"/>
              <xsl:with-param name="p" select="$report-date-int"/>
            </xsl:call-template>
          </contract>
        </xsl:for-each>
        <xsl:call-template name="summary-string">
          <xsl:with-param name="date" select="$report-date"/>
        </xsl:call-template>
      </summary>
    </xsl:variable>

    <!--<a>
      <xsl:copy-of select="$summary"/>
    </a>-->

    <xsl:call-template name="debts-string">
      <xsl:with-param name="curr" select="$currencys"/>
      <xsl:with-param name="summary" select="$summary"/>
    </xsl:call-template>

  </xsl:template>




  <xsl:template name="debts-string">
    <xsl:param name="summary"/>

    <debt>
      <xsl:choose>
        <xsl:when test="msxsl:node-set($summary)//current-debt[number(@overdue) = 1]">
          <xsl:value-of select="'10.1,1;'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'10.1,0;'"/>
        </xsl:otherwise>
      </xsl:choose>
      <xsl:choose>
        <xsl:when test="msxsl:node-set($summary)//current-debt[number(@overdue) = 2]">
          <xsl:value-of select="'10.2,1;'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'10.2,0;'"/>
        </xsl:otherwise>
      </xsl:choose>
      <xsl:choose>
        <xsl:when test="msxsl:node-set($summary)//current-debt[number(@overdue) = 3]">
          <xsl:value-of select="'10.3,1;'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'10.3,0;'"/>
        </xsl:otherwise>
      </xsl:choose>
      <xsl:choose>
        <xsl:when test="msxsl:node-set($summary)//current-debt[number(@overdue) = 4]">
          <xsl:value-of select="'10.4,1;'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'10.4,0;'"/>
        </xsl:otherwise>
      </xsl:choose>


      <xsl:choose>
        <xsl:when test="msxsl:node-set($summary)//debt[(number(@overdue) = 1) and (number(@period) = 0)]">
          <xsl:value-of select="'11.1,1;'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'11.1,0;'"/>
        </xsl:otherwise>
      </xsl:choose>
      <xsl:choose>
        <xsl:when test="msxsl:node-set($summary)//debt[(number(@overdue) = 2) and (number(@period) = 0)]">
          <xsl:value-of select="'11.2,1;'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'11.2,0;'"/>
        </xsl:otherwise>
      </xsl:choose>
      <xsl:choose>
        <xsl:when test="msxsl:node-set($summary)//debt[(number(@overdue) = 3) and (number(@period) = 0)]">
          <xsl:value-of select="'11.3,1;'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'11.3,0;'"/>
        </xsl:otherwise>
      </xsl:choose>
      <xsl:choose>
        <xsl:when test="msxsl:node-set($summary)//debt[(number(@overdue) = 4) and (number(@period) = 0)]">
          <xsl:value-of select="'11.4,1;'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'11.4,0;'"/>
        </xsl:otherwise>
      </xsl:choose>


      <xsl:choose>
        <xsl:when test="msxsl:node-set($summary)//debt[(number(@overdue) = 1) and (number(@period) = 1)]">
          <xsl:value-of select="'12.1,1;'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'12.1,0;'"/>
        </xsl:otherwise>
      </xsl:choose>
      <xsl:choose>
        <xsl:when test="msxsl:node-set($summary)//debt[(number(@overdue) = 2) and (number(@period) = 1)]">
          <xsl:value-of select="'12.2,1;'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'12.2,0;'"/>
        </xsl:otherwise>
      </xsl:choose>
      <xsl:choose>
        <xsl:when test="msxsl:node-set($summary)//debt[(number(@overdue) = 3) and (number(@period) = 1)]">
          <xsl:value-of select="'12.3,1;'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'12.3,0;'"/>
        </xsl:otherwise>
      </xsl:choose>
      <xsl:choose>
        <xsl:when test="msxsl:node-set($summary)//debt[(number(@overdue) = 4) and (number(@period) = 1)]">
          <xsl:value-of select="'12.4,1;'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'12.4,0;'"/>
        </xsl:otherwise>
      </xsl:choose>


      <xsl:choose>
        <xsl:when test="msxsl:node-set($summary)//debt[(number(@overdue) = 1) and (number(@period) = 2)]">
          <xsl:value-of select="'13.1,1;'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'13.1,0;'"/>
        </xsl:otherwise>
      </xsl:choose>
      <xsl:choose>
        <xsl:when test="msxsl:node-set($summary)//debt[(number(@overdue) = 2) and (number(@period) = 2)]">
          <xsl:value-of select="'13.2,1;'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'13.2,0;'"/>
        </xsl:otherwise>
      </xsl:choose>
      <xsl:choose>
        <xsl:when test="msxsl:node-set($summary)//debt[(number(@overdue) = 3) and (number(@period) = 2)]">
          <xsl:value-of select="'13.3,1;'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'13.3,0;'"/>
        </xsl:otherwise>
      </xsl:choose>
      <xsl:choose>
        <xsl:when test="msxsl:node-set($summary)//debt[(number(@overdue) = 4) and (number(@period) = 2)]">
          <xsl:value-of select="'13.4,1;'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'13.4,0;'"/>
        </xsl:otherwise>
      </xsl:choose>


      <xsl:choose>
        <xsl:when test="msxsl:node-set($summary)//debt[(number(@overdue) = 1) and (number(@period) = 3)]">
          <xsl:value-of select="'14.1,1;'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'14.1,0;'"/>
        </xsl:otherwise>
      </xsl:choose>
      <xsl:choose>
        <xsl:when test="msxsl:node-set($summary)//debt[(number(@overdue) = 2) and (number(@period) = 3)]">
          <xsl:value-of select="'14.2,1;'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'14.2,0;'"/>
        </xsl:otherwise>
      </xsl:choose>
      <xsl:choose>
        <xsl:when test="msxsl:node-set($summary)//debt[(number(@overdue) = 3) and (number(@period) = 3)]">
          <xsl:value-of select="'14.3,1;'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'14.3,0;'"/>
        </xsl:otherwise>
      </xsl:choose>
      <xsl:choose>
        <xsl:when test="msxsl:node-set($summary)//debt[(number(@overdue) = 4) and (number(@period) = 3)]">
          <xsl:value-of select="'14.4,1;'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'14.4,0;'"/>
        </xsl:otherwise>
      </xsl:choose>


      <xsl:choose>
        <xsl:when test="msxsl:node-set($summary)//debt[(number(@overdue) = 1) and (number(@period) = 4)]">
          <xsl:value-of select="'15.1,1;'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'15.1,0;'"/>
        </xsl:otherwise>
      </xsl:choose>
      <xsl:choose>
        <xsl:when test="msxsl:node-set($summary)//debt[(number(@overdue) = 2) and (number(@period) = 4)]">
          <xsl:value-of select="'15.2,1;'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'15.2,0;'"/>
        </xsl:otherwise>
      </xsl:choose>
      <xsl:choose>
        <xsl:when test="msxsl:node-set($summary)//debt[(number(@overdue) = 3) and (number(@period) = 4)]">
          <xsl:value-of select="'15.3,1;'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'15.3,0;'"/>
        </xsl:otherwise>
      </xsl:choose>
      <xsl:choose>
        <xsl:when test="msxsl:node-set($summary)//debt[(number(@overdue) = 4) and (number(@period) = 4)]">
          <xsl:value-of select="'15.4,1;'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'15.4,0;'"/>
        </xsl:otherwise>
      </xsl:choose>

      <xsl:value-of select="'16.1,'"/>
      <xsl:call-template name="amount-code-string">
          <xsl:with-param name="amount" select="msxsl:node-set($summary)//monthly-payment"/>
        </xsl:call-template>
      <xsl:value-of select="';'"/>
      
    </debt>
  </xsl:template>



  <xsl:template name="debt-calculate-string">
    <xsl:param name="pos"/>
    <xsl:param name="p"/>

    <xsl:choose>
      <xsl:when test="./statement[number($pos)]">
        <xsl:choose>
          <xsl:when test="(./statement[number($pos)]/@overdue != 0) and (./statement[number($pos + 1)]/@overdue &lt;= ./statement[number($pos)]/@overdue) and (./statement[number($pos)]/@amount &gt; 5000) ">
            <debt id="{number($pos)}" currency="{./@currency}" period="{substring-before(format-number(drs:dateDiffInYears(number(./statement[number($pos)]/@date-int), number($p)), '0.00', 'ru'), '.')}">
              <xsl:copy-of select="./statement[number($pos)]/@*"/>
            </debt>
          </xsl:when>
        </xsl:choose>
        <xsl:call-template name="debt-calculate-string">
          <xsl:with-param name="pos" select="number($pos + 1)"/>
          <xsl:with-param name="p" select="$p"/>
        </xsl:call-template>
      </xsl:when>
      <xsl:otherwise>
        <xsl:choose>
          <xsl:when test="(./statement[number($pos - 1)]/@overdue != 0) and (./statement[number($pos - 1)]/@amount &gt; 5000)">
            <current-debt id="{number($pos - 1)}" currency="{./@currency}" period="{substring-before(format-number((drs:dateDiffInMonths(number(./statement[number($pos - 1)]/@date-int), number($p)) div 12), '0.00', 'ru'), '.')}">
              <xsl:copy-of select="./statement[number($pos - 1)]/@*"/>
            </current-debt>
          </xsl:when>
        </xsl:choose>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>



  <xsl:template name="summary-string">
    <xsl:param name="date"/>

    <xsl:variable name="MonthlyPayment">
      <xsl:for-each select="//Report/MainPart/Summary/CurrencyState">
        <TotalMonthlyPayment Currency="{./@Currency}" amount="{./@MonthlyPayment}">
          <xsl:choose>
            <xsl:when test="RUR">
              <xsl:value-of select="./@MonthlyPayment"/>
            </xsl:when>
            <xsl:when test="RUB">
              <xsl:value-of select="./@MonthlyPayment"/>
            </xsl:when>
            <xsl:otherwise>
              <xsl:value-of select="js:calculateAmountInRubles(number(./@MonthlyPayment), string(./@Currency), string($date))"/>
            </xsl:otherwise>
          </xsl:choose>
        </TotalMonthlyPayment>
      </xsl:for-each>
    </xsl:variable>

    <monthly-payment>
      <xsl:choose>
        <xsl:when test="msxsl:node-set($MonthlyPayment)/TotalMonthlyPayment">
          <xsl:value-of select="format-number(sum(msxsl:node-set($MonthlyPayment)/TotalMonthlyPayment), '0.##', 'ru')"/>      
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="0"/>
        </xsl:otherwise>
      </xsl:choose>
    </monthly-payment>
  </xsl:template>

  <xsl:template name="amount-code-string">
    <xsl:param name="amount"/>
    <xsl:choose>
      <xsl:when test="string(number($amount)) = 'NaN'">0</xsl:when>
      <xsl:when test="($amount &gt;= 0) and ($amount &lt; 10000)">1</xsl:when>
      <xsl:when test="($amount &gt;= 10000) and ($amount &lt; 20000)">2</xsl:when>
      <xsl:when test="($amount &gt;= 20000) and ($amount &lt; 30000)">3</xsl:when>
      <xsl:when test="($amount &gt;= 30000) and ($amount &lt; 40000)">4</xsl:when>
      <xsl:when test="($amount &gt;= 40000) and ($amount &lt; 50000)">5</xsl:when>
      <xsl:when test="($amount &gt;= 50000)">6</xsl:when>
      <xsl:otherwise>11</xsl:otherwise>
    </xsl:choose>
  </xsl:template>


</xsl:stylesheet>
