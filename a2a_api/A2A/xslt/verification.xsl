<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:soap="http://www.w3.org/2003/05/soap-envelope" xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="msxsl soap">
  <xsl:output version="1.0" method="xml"/>

  <xsl:variable name="verification-filter-1">
    <xsl:copy-of select="document('../data/verification.filter.1.xml')/filter/article"/>
  </xsl:variable>

  <xsl:template name="build-verification-response">
    <PreScoringRating>
      <xsl:for-each select="/result/subtask-result[(@name='verification') and (@sub-id='common')]/soap:Envelope/soap:Body/*[name()='ProcessRequestXmlResult']/Response">
        <xsl:if test="string(parent::*/parent::*/parent::*/parent::*/parameters/@filter-mode)!='1'">
          <xsl:for-each select="PreScoring">
            <xsl:for-each select="*">
              <xsl:call-template name="copy-without-namespaces-ex">
                <xsl:with-param name="exclude-attributes">
                  <attribute name="Name"/>
                </xsl:with-param>
              </xsl:call-template>
            </xsl:for-each>
          </xsl:for-each>
        </xsl:if>
      </xsl:for-each>
      <xsl:variable name="filter-mode" select="/result/subtask-result[(@name='verification') and (@sub-id='search-results')]/parameters/@filter-mode"/>
      <xsl:for-each select="/result/subtask-result[@name='verification'and @sub-id='search-results']/soap:Envelope/soap:Body/*[name()='ProcessRequestXmlResult']/Response">
        <xsl:for-each select="Result">
          <SearchResult>
            <xsl:choose>
              <xsl:when test="$filter-mode = 1">
                <xsl:for-each select="Record[CDate]">
                  <xsl:if test="msxsl:node-set($verification-filter-1)/article[@id=current()/Article]">
                    <Record>
                      <xsl:for-each select="baseid|inbaseid|H|D|P|A|I|CDate">
                        <xsl:call-template name="copy-without-namespaces-ex"/>
                      </xsl:for-each>
                    </Record>
                  </xsl:if>
                </xsl:for-each>
              </xsl:when>
              <xsl:otherwise>
                <xsl:for-each select="Record">
                  <xsl:call-template name="copy-without-namespaces-ex">
                    <xsl:with-param name="exclude-attributes"><attribute name="Name"/></xsl:with-param>
                    <xsl:with-param name="exclude-elements"><element name="St"/></xsl:with-param>
                  </xsl:call-template>
                </xsl:for-each>
              </xsl:otherwise>
            </xsl:choose>
            <xsl:for-each select="Request">
              <xsl:call-template name="copy-without-namespaces-ex"/>
            </xsl:for-each>
          </SearchResult>
        </xsl:for-each>
      </xsl:for-each>
    </PreScoringRating>
  </xsl:template>

  <xsl:template name="copy-without-namespaces-ex">
    <xsl:param name="exclude-elements"/>
    <xsl:param name="exclude-attributes"/>
    <xsl:element name="{name()}">
      <xsl:for-each select="@*">
        <xsl:variable name="name" select="name()"/>
        <xsl:if test="not(msxsl:node-set($exclude-attributes)/attribute[@name=$name])">
          <xsl:attribute name="{name()}">
            <xsl:value-of select="."/>
          </xsl:attribute>
        </xsl:if>
      </xsl:for-each>
      <xsl:choose>
        <xsl:when test="count(*) = 0">
          <xsl:if test="text()">
            <xsl:value-of select="text()"/>
          </xsl:if>
        </xsl:when>
        <xsl:otherwise>
          <xsl:for-each select="*">
            <xsl:variable name="name" select="name()"/>
            <xsl:if test="not(msxsl:node-set($exclude-elements)/element[@name=$name])">
              <xsl:call-template name="copy-without-namespaces-ex">
                <xsl:with-param name="exclude-elements"><xsl:copy-of select="msxsl:node-set($exclude-elements)/*"/></xsl:with-param>
                <xsl:with-param name="exclude-attributes"><xsl:copy-of select="msxsl:node-set($exclude-attributes)/*"/></xsl:with-param>
              </xsl:call-template>
            </xsl:if>
          </xsl:for-each>
        </xsl:otherwise>
      </xsl:choose>
    </xsl:element>
  </xsl:template>  
  
</xsl:stylesheet>
