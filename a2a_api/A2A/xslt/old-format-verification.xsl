<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="msxsl">
  <xsl:output version="1.0" method="xml"/>

  <xsl:template name="build-old-format-verification-response">

    <xsl:variable name="groups">
      <xsl:for-each select="/result/subtask-result[(@name='verification') and (@sub-id='common') and (@is-requested='true')]/response[1]/relation">
        <group>
          <xsl:attribute name="id">
            <xsl:value-of select="substring-before(current()/@score-data, '.')"/>
          </xsl:attribute>
          <xsl:attribute name="sub-group">
            <xsl:value-of select="substring-before(substring-after(current()/@score-data, '.'), ' ')"/>
          </xsl:attribute>
          <xsl:attribute name="event-year">
            <xsl:value-of select="substring-after(substring-after(current()/@actuality-date, '.'), '.')"/>
          </xsl:attribute>
          <xsl:attribute name="module">
            <xsl:value-of select="current()/@id"/>
          </xsl:attribute>
          <xsl:attribute name="name">
            <xsl:value-of select="current()/@score-data"/>
          </xsl:attribute>
        </group>
      </xsl:for-each>
    </xsl:variable>

    <xsl:variable name="groups-without-duplicates">
      <xsl:for-each select="msxsl:node-set($groups)/group">
        <xsl:sort select="@id" order="ascending"/>
        <xsl:if test="not(preceding::group[@id=current()/@id])">
          <group id="{current()/@id}"/>
        </xsl:if>
      </xsl:for-each>
    </xsl:variable>

    <xsl:variable name="sub-group-without-duplicates">
      <xsl:for-each select="msxsl:node-set($groups)/group">
        <xsl:sort select="@id" order="ascending"/>
        <xsl:sort select="@sub-group" order="ascending"/>
        <xsl:if test="(not(preceding::group[@id=current()/@id])) or (not(preceding::group[@sub-group=current()/@sub-group]))">
          <group id="{current()/@id}" sub-group="{current()/@sub-group}"/>
        </xsl:if>
      </xsl:for-each>
    </xsl:variable>

    <xsl:variable name="ident">
      <xsl:choose>
        <xsl:when test="msxsl:node-set($groups)/group[substring(@module, 1, 1) = '1']">1</xsl:when>
        <xsl:otherwise>0</xsl:otherwise>
      </xsl:choose>
      <xsl:choose>
        <xsl:when test="msxsl:node-set($groups)/group[substring(@module, 2, 1) = '1']">1</xsl:when>
        <xsl:otherwise>0</xsl:otherwise>
      </xsl:choose>
      <xsl:choose>
        <xsl:when test="msxsl:node-set($groups)/group[substring(@module, 6, 1) = '1']">1</xsl:when>
        <xsl:otherwise>0</xsl:otherwise>
      </xsl:choose>
      <xsl:choose>
        <xsl:when test="msxsl:node-set($groups)/group[substring(@module, 5, 1) = '1']">1</xsl:when>
        <xsl:otherwise>0</xsl:otherwise>
      </xsl:choose>
      <xsl:choose>
        <xsl:when test="msxsl:node-set($groups)/group[substring(@module, 3, 1) = '1']">1</xsl:when>
        <xsl:otherwise>0</xsl:otherwise>
      </xsl:choose>
      <!--<xsl:choose>
        <xsl:when test="msxsl:node-set($groups)/group[substring(@module, 6, 1) = '1']">1</xsl:when>
        <xsl:otherwise>0</xsl:otherwise>
      </xsl:choose>-->
    </xsl:variable>

    <xsl:variable name="full-rating">
      <FullRating>
        <xsl:for-each select="msxsl:node-set($groups-without-duplicates)/group">
          <Group>
            <xsl:attribute name="ID">
              <xsl:value-of select="current()/@id"/>
            </xsl:attribute>
            <xsl:attribute name="Name">
              <xsl:value-of select="concat('группа ', current()/@id)"/>
            </xsl:attribute>
            <xsl:for-each select="msxsl:node-set($sub-group-without-duplicates)/group[@id = current()/@id]">
              <SubGroup>
                <xsl:attribute name="ID">
                  <xsl:value-of select="current()/@sub-group"/>
                </xsl:attribute>
                <xsl:attribute name="Name">
                  <xsl:value-of select="concat('подгруппа ', current()/@sub-group)"/>
                </xsl:attribute>
                <xsl:for-each select="msxsl:node-set($groups)/group[(@id = current()/@id) and (@sub-group = current()/@sub-group)]">
                  <Article>
                    <!--<xsl:attribute name="ID">
                      <xsl:value-of select="concat(current()/@id, current()/@sub-group)"/>
                    </xsl:attribute>-->
                    <xsl:attribute name="ID">
                      <xsl:value-of select="0"/>
                    </xsl:attribute>
                    <xsl:attribute name="EventYear">
                      <xsl:value-of select="current()/@event-year"/>
                    </xsl:attribute>
                    <xsl:attribute name="Module">
                      <xsl:value-of select="current()/@module"/>
                    </xsl:attribute>
                    <xsl:attribute name="Name">
                      <xsl:value-of select="current()/@name"/>
                    </xsl:attribute>
                  </Article>
                </xsl:for-each>
              </SubGroup>
            </xsl:for-each>
          </Group>
        </xsl:for-each>
        <Ident>
          <xsl:value-of select="$ident"/>
        </Ident>
      </FullRating>
    </xsl:variable>


    <PreScoringRating>
      <xsl:if test="/result/subtask-result[(@name='verification') and (@sub-id='common') and (@is-requested='true')]/response[1]">
        <xsl:if test="msxsl:node-set($full-rating)/*">
          <xsl:copy-of select="$full-rating"/>
        </xsl:if>
      </xsl:if>
      <xsl:copy-of select="/result/subtask-result[(@name='verification') and (@sub-id='search-results') and (@is-requested='true')]/SearchResult[1]"/>
    </PreScoringRating>
  </xsl:template>
</xsl:stylesheet>
