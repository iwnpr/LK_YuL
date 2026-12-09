<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:msxsl="urn:schemas-microsoft-com:xslt" xmlns:cs="cs" xmlns:js="js" exclude-result-prefixes="msxsl cs js">
  <xsl:output version="1.0" method="xml"/>
  
  <!-- Модуль для приведения курса валют -->
  
  <msxsl:script language="JScript" implements-prefix="js">
    
    <![CDATA[

    var rates = null;

    function getCurrencyRates() {
      var result = null;
      //return null;
      var source = 'http://10.10.0.222/utils/get-currency-rates.ashx';
      try {
        var winHttpReq = new ActiveXObject('WinHttp.WinHttpRequest.5.1');
        winHttpReq.open('GET', source, false);
        winHttpReq.SetTimeouts(1000, 3000, 3000, 10000);
        winHttpReq.send('');
        var doc = new ActiveXObject('Msxml2.DOMDocument.6.0');
        doc.loadXML(winHttpReq.responseText);
        var rates = doc.documentElement.text;
        rates = "result = " + rates.replace(new RegExp("\t", "g"), "").replace(RegExp("\n", "g"), " ");
        eval(rates);
      } catch (e) {
        var xxx = e.description;
      }
      
      
      return result;
    }

    function calculateAmountInRubles(amount, currency, date) {
      var result = amount;
      
      if ((currency == "") || (currency == null) || (currency == "RUR") || (currency == "RUB")) return amount;
      
      if (rates == null) 
      try {
        rates = getCurrencyRates();
      } catch (e) {
        return amount;
      }
      
      var year = null; 
      var month = null;
      
      year = parseInt(date.substr(6));
      month = parseInt(date.substr(3, 2));
      
      if (isNaN(year) || isNaN(month))
      {
        var d = new Date();
        year = d.getFullYear();
        month = d.getMonth() + 1;
      }

      if (rates != null) {
        // отступаем помесячно назад, пока не найдем существующий (но не более трех раз)
        for (var i = 0; i < 3; i++) {
          try {
            eval("result = amount * rates.y" + year.toString() + "m" + month.toString() + "." + currency + ";");
            break;
          } catch (e) {} 
          month--;
          if (month < 1) {
            month = 12;
            year--;
          }
        }
      }
      
      return result;
    }
    
    ]]>

  </msxsl:script>
  
  <!--<xsl:template name="rates" match="/">
    <root USD="{js:calculateAmountInRubles('10000', 'USD', '17.08.2015')}" RUR="{js:calculateAmountInRubles('10000', 'RUR', '11.06.2010')}" EUR="{js:calculateAmountInRubles('10000', 'EUR', '17.08.2015')}"/>
  </xsl:template>-->

</xsl:stylesheet>
