<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0"  xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="#default msxsl">
  <xsl:output version="1.0" method="xml"/>


  <!--<xsl:template match="/">-->
    <xsl:template name="pre-scoring-rating-by-address-string">
    <xsl:param name="subject-type"/>

    <xsl:if test="($subject-type = 0) or ($subject-type = 4)">
      <xsl:for-each select="sRet2">
        <PreScoringRatingByAddressString>
          <xsl:value-of select="."/>
        </PreScoringRatingByAddressString>
      </xsl:for-each>
    </xsl:if>

    <xsl:if test="$subject-type = 3">
      <xsl:for-each select="sRet2">
        <xsl:variable name="groups">
          <xsl:call-template name="parse-string">
            <xsl:with-param name="source" select="."/>
          </xsl:call-template>
        </xsl:variable>

        <xsl:variable name="result-groups">
          <xsl:choose>
            <xsl:when test="msxsl:node-set($groups)/group[(@id = 7) and (@sub-id = 4)]">
            </xsl:when>
            <xsl:otherwise>
              <group id="7" sub-id="4" value="0">7.4,0;</group>
            </xsl:otherwise>
          </xsl:choose>
          <xsl:choose>
            <xsl:when test="msxsl:node-set($groups)/group[(@id = 7) and (@sub-id = 5)]">
            </xsl:when>
            <xsl:otherwise>
              <group id="7" sub-id="5" value="0">7.5,0;</group>
            </xsl:otherwise>
          </xsl:choose>
          <xsl:copy-of select="$groups"/>
        </xsl:variable>

        <PreScoringRatingByAddressString>
          <xsl:for-each select="msxsl:node-set($result-groups)/group[@id = '7' and ((@sub-id = '4') or (@sub-id = '5'))]">
            <xsl:sort select="@id" order="ascending" data-type="number"/>
            <xsl:sort select="@sub-id" order="ascending" data-type="number"/>
            <xsl:copy-of select="text()"/>
          </xsl:for-each>
        </PreScoringRatingByAddressString>
      </xsl:for-each>
    </xsl:if>

    <xsl:if test="$subject-type = 0">
      <xsl:for-each select="SumRating">
        <NumericRating>
          <xsl:value-of select="."/>
        </NumericRating>
      </xsl:for-each>
    </xsl:if>
  </xsl:template>



  <xsl:template name="parse-string">
    <xsl:param name="source"/>
    <xsl:variable name="s1" select="substring-before(string($source), ';')"/>
    <xsl:variable name="current" select="substring-after(string($source), ';')"/>

    <xsl:if test="string-length(string($s1)) &gt; '0'">
      <group>
        <xsl:attribute name="id">
          <xsl:value-of select="substring-before(string($s1), '.')"/>
        </xsl:attribute>
        <xsl:attribute name="sub-id">
          <xsl:value-of select="substring-after(substring-before(string($s1), ','), '.')"/>
        </xsl:attribute>
        <xsl:attribute name="value">
          <xsl:value-of select="substring-after(string($s1), ',')"/>
        </xsl:attribute>
        <xsl:value-of select="concat(string($s1), ';')"/>
      </group>
      <xsl:if test="string-length(string($current)) &gt; '5'">
        <xsl:call-template name="parse-string">
          <xsl:with-param name="source" select="string($current)"/>
        </xsl:call-template>
      </xsl:if>
    </xsl:if>
  </xsl:template>

</xsl:stylesheet>
