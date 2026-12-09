<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="msxsl">
  <xsl:output method="xml" indent="yes" encoding="utf-8" omit-xml-declaration="no"/>

  <xsl:template match="/">
    <request application-id="{//service[(@name='data-upload') and (@access-type='execute')]/parent::application/@id}" md5-hash="{//content-info/@md5-hash}" is-anti-fraud="{//content-info/@is-anti-fraud}">
      <upload>
        <user-info client-id="{//access-parameters/@legal-person-id}" certificate-id="{/data/@certificate-serial-number}" remote-address="{//access-parameters/@remote-host}"/>
        <package-info upload-id="{/data/@name}" upload-finish-datetime="{/data/@finished}" source-file-name="{/data/@source-file-name}" package-file-size="{/data/@file-size}" package-document-count="{count(//content-info/document)}" />
        <xsl:for-each select="//content-info/document">
          <document file-name="{@file-name}">
            <xsl:attribute name="format-type">
              <xsl:choose>
                <xsl:when test="@content-type = 'ctCHUpload'">rsb-batch</xsl:when>
                <xsl:when test="@content-type = 'ctCHUploadExt'">rsb-batch-ext</xsl:when>
		        <xsl:when test="@content-type = 'ctCHUploadExt4'">rsb-batch-ext-4</xsl:when>
		        <xsl:when test="@content-type = 'ctCHUploadExt5'">rsb-batch-ext-5</xsl:when>
		        <xsl:when test="@content-type = 'ctCHUploadUni'">rsb-batch-uni</xsl:when>
		        <xsl:when test="@content-type = 'ctCHUploadUF30'">rsb-batch-uf30</xsl:when>
		        <xsl:when test="@content-type = 'ctCHUploadUF41'">rsb-batch-uf41</xsl:when>
				<xsl:when test="@content-type = 'ctCHUploadUF50'">rsb-batch-uf50</xsl:when>
				<xsl:when test="@content-type = 'ctCHUploadUF51'">rsb-batch-uf51</xsl:when>
		        <xsl:when test="@content-type = 'ctCHUploadEqu4'">equ-batch-4</xsl:when>
		        <xsl:when test="@content-type = 'ctCHUploadEqu46300'">equ-batch-4-6300</xsl:when>
                <xsl:when test="@content-type = 'ctCHUploadOcb2'">ocb-batch-2</xsl:when>
		        <xsl:when test="@content-type = 'ctCHUploadOcb26300'">ocb-batch-2-6300</xsl:when>
		        <xsl:when test="@content-type = 'ctCHUploadNbch4'">nbch-batch-4</xsl:when>
                <xsl:when test="@content-type = 'ctExternalSalesRegistry'">sale-register</xsl:when>
                <xsl:when test="@content-type = 'ctMSExcelData'">manual</xsl:when>
                <xsl:when test="@content-type = 'ctMonitoringList'">monitoring-list</xsl:when>
                <xsl:otherwise>unknown</xsl:otherwise>
              </xsl:choose>
            </xsl:attribute>
            <xsl:if test="@file-size &gt;= 0">
              <xsl:attribute name="file-size">
                <xsl:value-of select="@file-size"/>
              </xsl:attribute>
            </xsl:if>
			<xsl:attribute name="reg-number-doc">
				  <xsl:value-of select="@reg-number-doc"/>
			</xsl:attribute>
			<xsl:attribute name="date-time-doc">
				 <xsl:value-of select="@date-time-doc"/>
			</xsl:attribute>
          </document>
        </xsl:for-each>
      </upload>
    </request>

  </xsl:template>

</xsl:stylesheet>
