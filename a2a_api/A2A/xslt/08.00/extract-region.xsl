<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:msxsl="urn:schemas-microsoft-com:xslt" xmlns:user="user" exclude-result-prefixes="msxsl user">
  <xsl:output version="1.0" method="xml"/>

  <xsl:variable name="region-data"><xsl:copy-of select="document('region-data.xml')/data/*"/></xsl:variable>


  <xsl:template mode="extract-region-from-addresses" match="/">
    <xsl:param name="index"/>
    <xsl:variable name="i">
      <xsl:choose>
        <xsl:when test="$index"><xsl:value-of select="$index"/></xsl:when>
        <xsl:otherwise>1</xsl:otherwise>
      </xsl:choose>
    </xsl:variable>

    <xsl:if test="number($i) &lt;= count(a)">

      <xsl:variable name="region">
        <xsl:call-template name="extract-region-from-address">
          <xsl:with-param name="address-string" select="string(a[number($i)])"/>
        </xsl:call-template>
      </xsl:variable>

      <xsl:choose>
        <xsl:when test="string($region) != ''"><xsl:value-of select="$region"/></xsl:when>
        <xsl:otherwise>
          <xsl:apply-templates mode="extract-region-from-addresses" select=".">
            <xsl:with-param name="index" select="$i + 1"/>
          </xsl:apply-templates>
        </xsl:otherwise>
      </xsl:choose>

    </xsl:if>

  </xsl:template>
  
  <xsl:template name="extract-region-from-address">
    <xsl:param name="address-string"/>

    <xsl:variable name="splitted-address">
      <a>
        <xsl:call-template name="split-address">
          <xsl:with-param name="text" select="$address-string"/>
          <xsl:with-param name="splitter" select="','"/>
        </xsl:call-template>
      </a>
    </xsl:variable>

    <xsl:variable name="by-index">
      <xsl:variable name="index" select="string((msxsl:node-set($splitted-address)/a[1]/p[1]/w[1])[@index='true'])"/>
      <xsl:if test="$index != ''">
        <xsl:variable name="ir-3" select="msxsl:node-set($region-data)/index-keys/key[@length='3'][@value=substring($index, 1, 3)]/@id"/>
        <xsl:choose>
          <xsl:when test="string($ir-3) != ''"><xsl:value-of select="string($ir-3)"/></xsl:when>
          <xsl:otherwise>
            <xsl:variable name="ir-4" select="msxsl:node-set($region-data)/index-keys/key[@length='4'][@value=substring($index, 1, 4)]/@id"/>
            <xsl:choose>
              <xsl:when test="string($ir-4) != ''"><xsl:value-of select="string($ir-4)"/></xsl:when>
              <xsl:otherwise>
                <xsl:variable name="ir-5" select="msxsl:node-set($region-data)/index-keys/key[@length='5'][@value=substring($index, 1, 5)]/@id"/>
                <xsl:choose>
                  <xsl:when test="string($ir-5) != ''"><xsl:value-of select="string($ir-5)"/></xsl:when>
                  <xsl:otherwise>
                    <xsl:variable name="ir-6" select="msxsl:node-set($region-data)/index-keys/key[@length='6'][@value=$index]/@id"/>
                    <xsl:choose>
                      <xsl:when test="string($ir-6) != ''"><xsl:value-of select="string($ir-6)"/></xsl:when>
                    </xsl:choose>
                  </xsl:otherwise>
                </xsl:choose>
              </xsl:otherwise>
            </xsl:choose>
          </xsl:otherwise>
        </xsl:choose>
      </xsl:if>
    </xsl:variable>

    <xsl:choose>
      <xsl:when test="string($by-index) != ''">
        <xsl:value-of select="$by-index"/>
      </xsl:when>
      <xsl:otherwise>
        <xsl:variable name="keys">
          <xsl:for-each select="msxsl:node-set($splitted-address)/a/p[not(w[@index='true'])]">
            <xsl:if test="(position() = 1) or (position() = 2)">
              <key>
                <xsl:for-each select="w[text()!='']">
                  <xsl:if test="not(((position() = 1) or (position() = last())) and msxsl:node-set($region-data)/noises/noise[@value=current()/text()])">
                    <xsl:value-of select="text()"/><xsl:if test="position() != last()"><xsl:value-of select="' '"/></xsl:if>
                  </xsl:if>
                </xsl:for-each>
              </key>
            </xsl:if>
          </xsl:for-each>
        </xsl:variable>
        <xsl:variable name="key">
          <xsl:choose>
            <xsl:when test="string(msxsl:node-set($keys)/key[1]) != ''"><xsl:value-of select="normalize-space(string(msxsl:node-set($keys)/key[1]))"/></xsl:when>
            <xsl:otherwise><xsl:value-of select="normalize-space(string(msxsl:node-set($keys)/key[2]))"/></xsl:otherwise>
          </xsl:choose>
        </xsl:variable>
        <xsl:variable name="by-key" select="msxsl:node-set($region-data)/text-keys/key[@value=string($key)]/@id"/>
        <xsl:if test="string($by-key) != ''"><xsl:value-of select="string($by-key)"/></xsl:if>
      </xsl:otherwise>
    </xsl:choose>

  </xsl:template>

  <xsl:template name="split-address">
    <xsl:param name="text"/>
    <xsl:param name="splitter"/>

    <xsl:variable name="before">
      <xsl:choose>
        <xsl:when test="contains($text, $splitter)"><xsl:value-of select="substring-before($text, $splitter)"/></xsl:when>
        <xsl:otherwise><xsl:value-of select="$text"/></xsl:otherwise>
      </xsl:choose>  
    </xsl:variable>
    
    <xsl:variable name="after">
      <xsl:if test="contains($text, $splitter)"><xsl:value-of select="substring-after($text, $splitter)"/></xsl:if>
    </xsl:variable>
    
    <xsl:variable name="elem-name">
      <xsl:choose>
        <xsl:when test="$splitter = ','">p</xsl:when>
        <xsl:otherwise>w</xsl:otherwise>
      </xsl:choose>
    </xsl:variable>
    <xsl:element name="{$elem-name}">
      <xsl:choose>
        <xsl:when test="$elem-name = 'p'">
          <xsl:call-template name="split-address">
            <xsl:with-param name="text" select="normalize-space($before)"/>
            <xsl:with-param name="splitter" select="' '"/>
          </xsl:call-template>
        </xsl:when>
        <xsl:otherwise>
          <xsl:if test="translate($before, '123456789', '000000000') = '000000'"><xsl:attribute name="index">true</xsl:attribute></xsl:if>
          <xsl:value-of select="$before"/>    
        </xsl:otherwise>
      </xsl:choose>
    </xsl:element>
    <xsl:if test="string($after) != ''">
      <xsl:call-template name="split-address">
        <xsl:with-param name="text" select="$after"/>
        <xsl:with-param name="splitter" select="$splitter"/>
      </xsl:call-template>
    </xsl:if>
  </xsl:template>

</xsl:stylesheet>
