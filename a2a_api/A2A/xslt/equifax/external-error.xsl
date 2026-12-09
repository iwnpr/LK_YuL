<?xml version="1.0" encoding="windows-1251"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"> 
  <xsl:output version="1.0" method="xml"/>
  <xsl:template match="/">
    <bki_response datetime="{/root/@datetime}" version="3.0">
      <xsl:if test="/root/external-data/@partnerid">
        <xsl:attribute name="partnerid"><xsl:value-of select="/root/external-data/@partnerid"/></xsl:attribute>
      </xsl:if>  
      <response num="-1" report_type="0">
        <responsecode>12</responsecode>
        <responsestring><xsl:value-of select="/root/@text"/></responsestring>
        <title_part/>
      </response>
    </bki_response>
  </xsl:template>
</xsl:stylesheet>
