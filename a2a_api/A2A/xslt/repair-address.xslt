<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="msxsl">
  <xsl:output method="xml" indent="yes"/>

  <xsl:template match="@* | node()">
    <xsl:copy>
      <xsl:apply-templates select="@* | node()"/>
    </xsl:copy>
  </xsl:template>

  <xsl:template match="Address">
    <xsl:copy>
      <xsl:apply-templates select="node()" mode="Address"/>
    </xsl:copy>
  </xsl:template>

  <xsl:template match="node()" mode="Address">
    <xsl:choose>
      <xsl:when test="(current()[@* != '']) or (current()/*)">
        <xsl:copy>
          <xsl:for-each select="@*">
            <xsl:if test="current() != ''">
              <xsl:copy-of select="."></xsl:copy-of>
            </xsl:if>
          </xsl:for-each>
          <xsl:apply-templates select="node()"  mode="Address"/>
        </xsl:copy>
      </xsl:when>
      <xsl:otherwise>
        <xsl:apply-templates select="node()"  mode="Address"/>
      </xsl:otherwise>
    </xsl:choose>
  </xsl:template>

</xsl:stylesheet>
