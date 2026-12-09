<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="msxsl">

  <xsl:output method="xml" indent="yes" encoding="utf-8" omit-xml-declaration="no"/>

  <xsl:variable name="ids"><xsl:copy-of select="document('../data/data.xml')/*/*"/></xsl:variable>

  <xsl:template match="/">

    <xsl:variable name="lang"><xsl:value-of select="*[1]/@lang"/></xsl:variable>

    <ccch-status>

      <xsl:for-each select="*[1]/@*">
        <xsl:attribute name="{name()}">
          <xsl:value-of select="."/>
        </xsl:attribute>
      </xsl:for-each>

      <xsl:copy-of select="*[1]/part"/>

      <xsl:for-each select="*[1]/messages/*">
        <error>
          <xsl:call-template name="build-message">
            <xsl:with-param name="subtask-id" select="concat(parent::subtask-result/@name, @subtask-id)"/>
            <xsl:with-param name="lang" select="$lang"/>
          </xsl:call-template>
        </error>
      </xsl:for-each>

    </ccch-status>

  </xsl:template>

  <xsl:template name="get-id">
    <xsl:param name="id"/>
    <xsl:param name="lang"/>
    <xsl:variable name="values">
      <xsl:for-each select ="msxsl:node-set($ids)/id[@name=$id]">
        <xsl:copy-of select="d[@l=$lang]"/>
        <xsl:copy-of select="d[@l='ru']"/>
        <xsl:copy-of select="d"/>
      </xsl:for-each>
    </xsl:variable>
    <xsl:value-of select="msxsl:node-set($values)/d[1]"/>
  </xsl:template>

  <xsl:template name="build-message">
    <xsl:param name="lang"/>
    <xsl:param name="subtask-id"/>
    
    <xsl:variable name="sub-type" select="@sub-type"/>

    <xsl:variable name="msg">
      <xsl:variable name="text" select="text()"/>
      <xsl:choose>
        <xsl:when test="$sub-type = 'by-id'">
          <text><xsl:call-template name="get-id"><xsl:with-param name="lang" select="$lang"/><xsl:with-param name="id" select="$text"/></xsl:call-template></text>
          <code><xsl:value-of select="msxsl:node-set($ids)/id[@name=$text]/@code"/></code>
        </xsl:when>
        <xsl:otherwise>
          <text>
            <xsl:call-template name="get-id"><xsl:with-param name="lang" select="$lang"/><xsl:with-param name="id" select="$sub-type"/></xsl:call-template>
            <xsl:if test="($sub-type = 'xml-loading') or ($sub-type = 'xml-validation-error') or ($sub-type = 'xml-validation-warning')"><xsl:value-of select="concat(' (', $text, ')')"/></xsl:if>
          </text>
          <code><xsl:value-of select="msxsl:node-set($ids)/id[@name=$sub-type]/@code"/></code>
        </xsl:otherwise>
      </xsl:choose>
    </xsl:variable>

    <xsl:choose>
      <xsl:when test="$subtask-id">
        <xsl:attribute name="code"><xsl:value-of select="msxsl:node-set($ids)/id[@name=$subtask-id]/@error-code"/></xsl:attribute>
        <xsl:variable name="subtask-name"><xsl:call-template name="get-id"><xsl:with-param name="lang" select="$lang"/><xsl:with-param name="id" select="$subtask-id"/></xsl:call-template></xsl:variable>
        <xsl:variable name="error-text"><xsl:call-template name="get-id"><xsl:with-param name="lang" select="$lang"/><xsl:with-param name="id" select="'service-error-text'"/></xsl:call-template></xsl:variable>
        <xsl:value-of select="concat(substring-before($error-text, '{service}'), $subtask-name, substring-after($error-text, '{service}'), '. ', msxsl:node-set($msg)/text)"/>
      </xsl:when>
      <xsl:otherwise>
        <xsl:attribute name="code"><xsl:value-of select="msxsl:node-set($msg)/code"/></xsl:attribute>
        <xsl:value-of select="msxsl:node-set($msg)/text"/>
      </xsl:otherwise>
    </xsl:choose>
    
  </xsl:template>
  
  
</xsl:stylesheet>
