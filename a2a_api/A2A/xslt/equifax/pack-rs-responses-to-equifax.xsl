<?xml version="1.0" encoding="windows-1251"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output version="1.0" encoding="utf-8" method="xml" indent="no" omit-xml-declaration="yes"/>
  <xsl:template match="/">
    <bki_response datetime="{/root/@datetime}" version="3.0">
      <xsl:if test="/root/external-data/@partnerid">
        <xsl:attribute name="partnerid"><xsl:value-of select="/root/external-data/@partnerid"/></xsl:attribute>
      </xsl:if>
      <xsl:if test="/root/external-data/@package_rec_count">
        <xsl:attribute name="package_rec_count"><xsl:value-of select="/root/external-data/@package_rec_count"/></xsl:attribute>
      </xsl:if>
      <xsl:if test="/root/external-data/@package_id">
        <xsl:attribute name="package_id"><xsl:value-of select="/root/external-data/@package_id"/></xsl:attribute>
      </xsl:if>
      <xsl:for-each select="/root/RESPONSE">
        <xsl:variable name="position" select="position()"/>
        <xsl:variable name="report_type">
          <xsl:choose>
            <xsl:when test="parent::root/external-data/request-external-data[$position]/@report_type">
              <xsl:value-of select="parent::root/external-data/request-external-data[$position]/@report_type"/>
            </xsl:when>
            <xsl:otherwise>0</xsl:otherwise>
          </xsl:choose>
        </xsl:variable>
        <response num="{HEADER/Request/RequestAttributes/@id}" report_type="{$report_type}">
          <xsl:choose>
            <xsl:when test="(BODY/Error) or (@error)">
              <xsl:choose>
                <xsl:when test="(BODY/Error/@Code &gt; -15) and (BODY/Error/@Code &lt; -10)">
                  <responsecode>13</responsecode>
                  <responsestring>Неопознанный номер сертификата.</responsestring>
                </xsl:when>
                <xsl:otherwise>
                  <responsecode>100</responsecode>
                  <responsestring>Неопознанная ошибка при формировании ответа.</responsestring>
                </xsl:otherwise>
              </xsl:choose>
            </xsl:when>
            <xsl:otherwise>
              <xsl:choose>
                <xsl:when test="BODY/Ratings/EquifaxRating/base_part/credit">
                  <responsecode>1</responsecode>
                  <responsestring>Заемщик найден.</responsestring>
                </xsl:when>
                <xsl:otherwise>
                  <responsecode>3</responsecode>
                  <responsestring>Заемщик не найден.</responsestring>
                </xsl:otherwise>
              </xsl:choose>
            </xsl:otherwise>
          </xsl:choose>
          <title_part>
            <private>
              <xsl:choose>
                <xsl:when test="BODY/Ratings/EquifaxRating/title_part/private/*">
                  <xsl:copy-of select="BODY/Ratings/EquifaxRating/title_part/private/*"/>
                </xsl:when>
                <xsl:otherwise>
                  <xsl:copy-of select="parent::root/external-data/request-external-data[$position]/private/*"/>
                </xsl:otherwise>
              </xsl:choose>  
            </private>
            <xsl:copy-of select="parent::root/external-data/request-external-data[$position]/addr_reg"/>
            <xsl:copy-of select="parent::root/external-data/request-external-data[$position]/addr_fact"/>
          </title_part>  
          
          <xsl:copy-of select="BODY/Ratings/EquifaxRating/base_part"/>
          
          <!--<xsl:choose>
            <xsl:when test="//root/external-data/@partnerid = '014'">
              <xsl:for-each select="BODY/Ratings/EquifaxRating/base_part">
                <xsl:call-template name="copy-with-changes"/>
              </xsl:for-each>
            </xsl:when>
            <xsl:otherwise>
              <xsl:copy-of select="BODY/Ratings/EquifaxRating/base_part"/>
            </xsl:otherwise>
          </xsl:choose>-->
        </response>
      </xsl:for-each>
    </bki_response>
  </xsl:template>
  
  
  <!--
  <xsl:template name="copy-with-changes">
    <xsl:element name="{name()}">
      <xsl:for-each select="@*">
        <xsl:attribute name="{name()}"><xsl:value-of select="."/></xsl:attribute>
      </xsl:for-each>
      <xsl:choose>
        <xsl:when test="count(*) = 0">
          <xsl:if test="text()">
            <xsl:choose>
              <xsl:when test="name() = 'cred_currency'">
                <xsl:choose>
                  <xsl:when test="text() = '810'">RUR</xsl:when>
                  <xsl:when test="text() = '032'">ARS</xsl:when>
                  <xsl:when test="text() = '036'">AUD</xsl:when>
                  <xsl:when test="text() = '040'">ATS</xsl:when>
                  <xsl:when test="text() = '056'">BEF</xsl:when>
                  <xsl:when test="text() = '124'">CAD</xsl:when>
                  <xsl:when test="text() = '156'">CNY</xsl:when>
                  <xsl:when test="text() = '191'">HRK</xsl:when>
                  <xsl:when test="text() = '196'">CYP</xsl:when>
                  <xsl:when test="text() = '203'">CZK</xsl:when>
                  <xsl:when test="text() = '208'">DKK</xsl:when>
                  <xsl:when test="text() = '233'">EEK</xsl:when>
                  <xsl:when test="text() = '246'">FIM</xsl:when>
                  <xsl:when test="text() = '250'">FRF</xsl:when>
                  <xsl:when test="text() = '276'">DEM</xsl:when>
                  <xsl:when test="text() = '280'">ДЕМ</xsl:when>
                  <xsl:when test="text() = '348'">HUF</xsl:when>
                  <xsl:when test="text() = '352'">ISK</xsl:when>
                  <xsl:when test="text() = '356'">INR</xsl:when>
                  <xsl:when test="text() = '364'">IRR</xsl:when>
                  <xsl:when test="text() = '380'">ITL</xsl:when>
                  <xsl:when test="text() = '392'">JPY</xsl:when>
                  <xsl:when test="text() = '398'">KZT</xsl:when>
                  <xsl:when test="text() = '410'">KRW</xsl:when>
                  <xsl:when test="text() = '417'">KGS</xsl:when>
                  <xsl:when test="text() = '428'">LVL</xsl:when>
                  <xsl:when test="text() = '430'">LRD</xsl:when>
                  <xsl:when test="text() = '440'">LTL</xsl:when>
                  <xsl:when test="text() = '496'">MNT</xsl:when>
                  <xsl:when test="text() = '528'">NLG</xsl:when>
                  <xsl:when test="text() = '554'">NZD</xsl:when>
                  <xsl:when test="text() = '578'">NOK</xsl:when>
                  <xsl:when test="text() = '616'">PLZ</xsl:when>
                  <xsl:when test="text() = '620'">PTE</xsl:when>
                  <xsl:when test="text() = '702'">SGD</xsl:when>
                  <xsl:when test="text() = '703'">SKK</xsl:when>
                  <xsl:when test="text() = '705'">SIT</xsl:when>
                  <xsl:when test="text() = '710'">ZAR</xsl:when>
                  <xsl:when test="text() = '724'">ESP</xsl:when>
                  <xsl:when test="text() = '752'">SEK</xsl:when>
                  <xsl:when test="text() = '756'">CHF</xsl:when>
                  <xsl:when test="text() = '764'">THB</xsl:when>
                  <xsl:when test="text() = '788'">TND</xsl:when>
                  <xsl:when test="text() = '826'">GBP</xsl:when>
                  <xsl:when test="text() = '840'">USD</xsl:when>
                  <xsl:when test="text() = '860'">UZS</xsl:when>
                  <xsl:when test="text() = '944'">AZN</xsl:when>
                  <xsl:when test="text() = '949'">TRY</xsl:when>
                  <xsl:when test="text() = '950'">XAF</xsl:when>
                  <xsl:when test="text() = '952'">XOF</xsl:when>
                  <xsl:when test="text() = '954'">ЭКЮ</xsl:when>
                  <xsl:when test="text() = '974'">BYR</xsl:when>
                  <xsl:when test="text() = '976'">CDF</xsl:when>
                  <xsl:when test="text() = '978'">EUR</xsl:when>
                  <xsl:when test="text() = '980'">UAH</xsl:when>
                  <xsl:when test="text() = '985'">PLN</xsl:when>
                  <xsl:otherwise>RUR</xsl:otherwise>
                </xsl:choose>
              </xsl:when>
              <xsl:otherwise>
                <xsl:value-of select="text()"/>
              </xsl:otherwise>
            </xsl:choose>
          </xsl:if>
        </xsl:when>
        <xsl:otherwise>
          <xsl:for-each select="*">
            <xsl:call-template name="copy-with-changes"/>
          </xsl:for-each>
        </xsl:otherwise>
      </xsl:choose>
    </xsl:element>
  </xsl:template>
  -->
  
</xsl:stylesheet>
