<?xml version="1.0" encoding="windows-1251"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"> 
  <xsl:output version="1.0" method="xml"/>
  
  <xsl:template match="/">
    <package>
      <xsl:copy-of select="*/@*"/>
      <xsl:attribute name="user-id"><xsl:value-of select="package/internal-requests/root/REQUEST/HEADER/UserID"/></xsl:attribute>
      <request>
        <xsl:copy-of select="package/request/node()"/>
      </request>
      <response>
        <xsl:copy-of select="package/response/node()"/>
      </response>
      <debug>
        <xsl:for-each select="package/internal-responses/root/RESPONSE">
          <request><xsl:if test="HEADER/ResponseID"><xsl:attribute name="log-id"><xsl:value-of select="HEADER/ResponseID"/></xsl:attribute></xsl:if></request>
        </xsl:for-each>
      </debug>
    </package>
  </xsl:template>
  
</xsl:stylesheet>
