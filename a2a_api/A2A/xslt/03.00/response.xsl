<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:msxsl="urn:schemas-microsoft-com:xslt" xmlns:soap="http://www.w3.org/2003/05/soap-envelope" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xmlns:cs="cs" exclude-result-prefixes="#default msxsl soap xsi cs">
	<xsl:output version="1.0" method="xml" indent="yes" omit-xml-declaration="no"/>
	<xsl:include href="scoring.xsl"/>
	<xsl:include href="rating.xsl"/>
	<xsl:include href="debt-rating.xsl"/>
	<xsl:include href="debt-rating-string.xsl"/>
	<xsl:include href="pre-scoring-rating-by-address-string.xsl"/>
	<xsl:include href="old-ratings.xsl"/>
	<xsl:include href="currency.xsl"/>

  <xsl:include href="../verification.xsl"/>
  <xsl:include href="../old-format-verification.xsl"/>
  
	<xsl:variable name="ids">
		<xsl:copy-of select="document('../../data/data.xml')/*/*"/>
	</xsl:variable>
	<xsl:template match="*">
		<xsl:variable name="lang">
			<xsl:value-of select="@lang"/>
		</xsl:variable>
		<xsl:variable name="subject-type">
			<xsl:choose>
				<xsl:when test="/result/REQUEST/BODY/NaturalPersonSubject">0</xsl:when>
				<xsl:when test="/result/REQUEST/BODY/LegalPersonSubject">1</xsl:when>
				<xsl:when test="/result/REQUEST/BODY/Document">2</xsl:when>
				<xsl:when test="/result/REQUEST/BODY/Address">3</xsl:when>
				<xsl:when test="/result/REQUEST/BODY/Phone">4</xsl:when>
			</xsl:choose>
		</xsl:variable>
		<xsl:variable name="unprocessed-messages">
			<xsl:if test="(/result/REQUEST/BODY/RequestAttributes/ResponseCapabilities/@CreditReportDetalization &gt;= 0) and (/result/REQUEST/BODY/RequestAttributes/ResponseCapabilities/@CreditReportDetalization &lt; 3)">
				<!--
        <xsl:if test="(count(/result/subtask-result[@name='credit-report-for-user']/RESPONSE/BODY) + count(/result/subtask-result[@name='credit-report-for-user']/error)) + count(/result/subtask-result[@name='credit-report-for-user']/RESPONSE/BODY/Error) = 0">
          <error subtask-id="credit-report-for-user" sub-type="unknown-service-error"/>
        </xsl:if>
        -->
				<!--
        <xsl:if test="/result/subtask-result[@name='credit-report-for-user']/RESPONSE">
          <xsl:if test="count(/result/subtask-result[@name='credit-report-for-user']/RESPONSE/BODY/Error) = 0">
            <xsl:if test="(count(/result/subtask-result[@name='credit-report-for-user']/RESPONSE/BODY/Report) + /result/subtask-result[@name='credit-report-for-user']/RESPONSE/BODY/PreviousRequests/TotalCount/@TotalByAllTime)= 0">
              <warning sub-type="subject-not-found"/>
            </xsl:if>
          </xsl:if>
        </xsl:if>

        <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/RESPONSE/BODY/Error">
          <xsl:variable name="code" select="@Code"/>
          <error subtask-id="credit-report-for-user" sub-type="{msxsl:node-set($ids)/id[@code=$code]/@name}"/>
        </xsl:for-each>

        <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/RESPONSE/BODY/Warning">
          <xsl:variable name="code" select="@Code"/>
          <warning sub-type="{msxsl:node-set($ids)/id[@code=$code]/@name}"/>
        </xsl:for-each>
        -->
			</xsl:if>
			<xsl:if test="(/result/REQUEST/BODY/RequestAttributes/ResponseCapabilities/@getRating3 = 'true') or (/result/REQUEST/BODY/RequestAttributes/ResponseCapabilities/@getRating3 = '1')">
				<xsl:for-each select="/result/subtask-result[@name='prescoring-np-string-rating' and @sub-id='negative-ext']">
					<xsl:if test="count(Envelope/Body/*[name()='ProcessRequestXmlResult']/Response/*) = 0">
						<xsl:if test="(count(error) + count(warning))= 0">
							<error subtask-id="prescoring-np-string-rating" sub-type="unknown-service-error"/>
						</xsl:if>
					</xsl:if>
					<xsl:for-each select="Envelope/Body/*[name()='ProcessRequestXmlResult']/Response/Error">
						<error subtask-id="prescoring-np-string-rating" sub-type="by-id">external-source-error</error>
					</xsl:for-each>
				</xsl:for-each>
				<xsl:for-each select="/result/subtask-result[(@name='prescoring-lp-string-rating') and (@sub-id='rsb')]">
					<xsl:if test="count(soap:Envelope/soap:Body/*[name()='ProcessRequestXmlResult']/Response/*) = 0">
						<xsl:if test="(count(error) + count(warning))= 0">
							<error subtask-id="prescoring-lp-string-rating" sub-type="unknown-service-error"/>
						</xsl:if>
					</xsl:if>
					<xsl:for-each select="soap:Envelope/soap:Body/*[name()='ProcessRequestXmlResult']/Response/Error">
						<error subtask-id="prescoring-lp-string-rating" sub-type="by-id">external-source-error</error>
					</xsl:for-each>
				</xsl:for-each>
				
				
				<xsl:for-each select="/result/subtask-result[(@name='prescoring-lp-string-rating') and (@sub-id='rscb')]">
					<xsl:if test="string(.//EmployerRatingString/@value) = ''">
						<xsl:if test="(count(error) + count(warning))= 0">
							<error subtask-id="prescoring-lp-string-rating" sub-type="unknown-service-error"/>
						</xsl:if>
					</xsl:if>
					<xsl:for-each select=".//Error">
						<error subtask-id="prescoring-lp-string-rating" sub-type="by-id">external-source-error</error>
					</xsl:for-each>
				</xsl:for-each>
  			
			</xsl:if>
			<xsl:if test="(/result/REQUEST/BODY/RequestAttributes/ResponseCapabilities/@getVerificationService = 'true') or (/result/REQUEST/BODY/RequestAttributes/ResponseCapabilities/@getVerificationService = '1')">
				<xsl:for-each select="/result/subtask-result[@name='verification']">
					<xsl:for-each select="error">
						<xsl:if test="position() = last()">
							<error subtask-id="verification" sub-type="by-id">external-source-error</error>
						</xsl:if>
					</xsl:for-each>
				</xsl:for-each>
			</xsl:if>

      <!--в случае если есть ошибка в КО пользователя и сервис запрошен напрямую, отдаем ошибку типа db-connection вовне-->
      <xsl:if test="/result/subtask-result[@name='credit-report-for-user' and @is-requested='true']/Error">
        <error subtask-id="credit-report-for-user" sub-type="by-id">db-connection</error>
      </xsl:if>
      
      <xsl:for-each select="/result/subtask-result[@name='credit-score-for-subject-by-user'][not(//Pdf) or (string(//Pdf) = '')]">
  			<error subtask-id="credit-score-for-subject-by-user" sub-type="by-id">external-source-error</error>
      </xsl:for-each>
      
			<xsl:for-each select="/result/subtask-result[@name='credit-report-for-subject-by-user'][not(//CreditReportForSubjectByUserCheck) and (not(//Pdf) or (string(//Pdf) = ''))]">
  			<error subtask-id="credit-report-for-subject-by-user" sub-type="by-id">external-source-error</error>
      </xsl:for-each>
      
      <xsl:for-each select="/result/subtask-result[@name='credit-report-for-subject-from-nbch-by-user'][response/report/error]">
        <error subtask-id="credit-report-for-subject-from-nbch-by-user" sub-type="by-id">external-source-error</error>
      </xsl:for-each>
      
		</xsl:variable>
		<xsl:variable name="scoring-parameters">
			<xsl:if test="/result/REQUEST/BODY/RequestAttributes/ResponseCapabilities/@getScoringParameters = 'true'">
				<xsl:for-each select="(/result/subtask-result/bureau-credit-report)[1]">
					<xsl:call-template name="calculate-score-parameters">
						<xsl:with-param name="calculation-date" select="substring(//result/@response-datetime, 1, 10)"/>
					</xsl:call-template>
				</xsl:for-each>
			</xsl:if>
		</xsl:variable>
		<xsl:variable name="ratings">
			<!--<xsl:for-each select="/result/subtask-result[@name='debt-rating']/soap:Envelope/soap:Body/*[name()='ProcessRequestXmlResult']/DebtRating">
        <xsl:call-template name="copy-without-namespaces"/>
      </xsl:for-each>-->
			<!--<xsl:for-each select="/result/subtask-result[(@name='debt-rating') and (@status = 'successfull')]">
        <xsl:call-template name="build-debt-rating"/>
      </xsl:for-each>-->
			<xsl:for-each select="/result/subtask-result[(@name='debt-rating') and (not(@access) or (@access='granted'))]">
				<xsl:call-template name="build-debt-rating"/>
			</xsl:for-each>

			<xsl:choose>
				<xsl:when test="/result/subtask-result[@name='employer-rating']/soap:Envelope/soap:Body/*[name()='ProcessRequestXmlResult']/Response/Error">          
        </xsl:when>
				<xsl:when test="/result/subtask-result[@name='employer-rating']/soap:Envelope/soap:Body/*[name()='ProcessRequestXmlResult']/Response">
					<EmployerRating>
						<xsl:for-each select="/result/subtask-result[@name='employer-rating']/soap:Envelope/soap:Body/*[name()='ProcessRequestXmlResult']/Response/*">
							<xsl:call-template name="copy-without-namespaces"/>
						</xsl:for-each>
					</EmployerRating>
				</xsl:when>
			</xsl:choose>


      <xsl:variable name="lp-string-rating">
        <xsl:for-each select="/result/subtask-result[@name='prescoring-lp-string-rating']/soap:Envelope/soap:Body/*[name()='ProcessRequestXmlResult']/Response">
          <xsl:if test="($subject-type = 0) or ($subject-type = 1)">
            <xsl:for-each select="sRet">
              <EmployerRatingString>
                <xsl:value-of select="."/>
              </EmployerRatingString>
            </xsl:for-each>
          </xsl:if>
        </xsl:for-each>

        <xsl:for-each select="/result/subtask-result[@name='prescoring-lp-string-rating']/EmployerRatingString[string(@value)!='']">
          <xsl:if test="($subject-type = 0) or ($subject-type = 1)">
            <EmployerRatingString>
              <xsl:value-of select="@value"/>
            </EmployerRatingString>
          </xsl:if>
        </xsl:for-each>
      </xsl:variable>

      
      <xsl:variable name="le-fbs-debts-group">

        <xsl:if test="(/result/REQUEST/BODY/RequestAttributes/ResponseCapabilities/@getRating3 = 'true' or /result/REQUEST/BODY/RequestAttributes/ResponseCapabilities/@getRating3 = '1')">
          <xsl:for-each select="/result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem') and @sub-id='legal-entity']/BailiffsServiceDebtInfo">

            <xsl:variable name="debts-count">
              <xsl:value-of select="Debts/@Count"/>
            </xsl:variable>

            <xsl:variable name="debts-amount">
              <xsl:value-of select="Debts/@Amount"/>
            </xsl:variable>

            <xsl:variable name="debts-cancellation">
              <xsl:value-of select="count(Debts/Debt/ExecutoryProcessCancellations)"/>
            </xsl:variable>

            <!--<xsl:if test="($debts-count &gt; 0) or ($debts-amount &gt; 0) or ($debts-cancellation &gt; 0)">-->
            <!--условие убрано, т.к. на текущий момент данные ФССП от БРС не имеют информации о закрытии, ExecutoryProcessCancellations-->
            <xsl:if test="$debts-amount &gt; 0">
              <xsl:value-of select="'10.'"/>
              <xsl:choose>
                <xsl:when test="(($debts-count - $debts-cancellation) = 0) and ($debts-amount = 0)">
                  <xsl:value-of select="'0'"/>
                </xsl:when>
                <xsl:when test="($debts-amount &gt; 0) and ($debts-amount &lt;= 10000)">
                  <xsl:value-of select="'1'"/>
                </xsl:when>
                <xsl:when test="($debts-amount &gt; 10000) and ($debts-amount &lt;= 25000)">
                  <xsl:value-of select="'2'"/>
                </xsl:when>
                <xsl:when test="($debts-amount &gt; 25000) and ($debts-amount &lt;= 50000)">
                  <xsl:value-of select="'3'"/>
                </xsl:when>
                <xsl:when test="($debts-amount &gt; 50000)">
                  <xsl:value-of select="'4'"/>
                </xsl:when>
                <xsl:when test="(($debts-count - $debts-cancellation) &gt; 0) and ($debts-amount = 0)">
                  <xsl:value-of select="'5'"/>
                </xsl:when>
                <xsl:otherwise>
                  <xsl:value-of select="'6'"/>
                </xsl:otherwise>
              </xsl:choose>
              <xsl:value-of select="','"/>
              <xsl:choose>
                <xsl:when test="($debts-cancellation &gt; 0)">
                  <xsl:value-of select="'1'"/>
                </xsl:when>
                <xsl:otherwise>
                  <xsl:value-of select="'0'"/>
                </xsl:otherwise>
              </xsl:choose>
              <xsl:value-of select="';'"/>
            </xsl:if>

            <xsl:if test="$debts-count = 0">
              <xsl:value-of select="'10.0,0;'"/>
            </xsl:if>

            <xsl:if test="string(number($debts-count)) = 'NaN'">
              <xsl:value-of select="'10.6,2;'"/>
            </xsl:if>

          </xsl:for-each>

          <xsl:if test="/result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem') and @sub-id='legal-entity']/error">
            <xsl:value-of select="'10.6,2;'"/>
          </xsl:if>
        </xsl:if>

      </xsl:variable>

      <xsl:if test="$lp-string-rating != ''">
        <EmployerRatingString>
          <xsl:value-of select="substring-before($lp-string-rating, '11.')"/>
          <xsl:value-of select="$le-fbs-debts-group"/>
          <xsl:value-of select="'11.'"/>
          <xsl:value-of select="substring-after($lp-string-rating, '11.')"/>
        
          <!--доработка для Сбера 12.2022-->
          <xsl:if test="/result/REQUEST/HEADER/UserID = 0 or /result/REQUEST/HEADER/UserID = 9">
            <xsl:call-template name="groups-21-22" />
          </xsl:if>
      
        </EmployerRatingString>
      </xsl:if>

      <xsl:variable name="np-string-rating">
				<xsl:variable name="sRet" select="/result/subtask-result[@name='prescoring-np-string-rating' and ((@sub-id='negative-ext') or not(@sub-id))]/Envelope/Body/*[name()='ProcessRequestXmlResult']/Response/sRet"/>
				<!-- Исполнительное производство -->
				<xsl:variable name="sIP">
					<xsl:if test="(/result/REQUEST/BODY/RequestAttributes/ResponseCapabilities/@getRating3 = 'true' or /result/REQUEST/BODY/RequestAttributes/ResponseCapabilities/@getRating3 = '1') and /result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem') and @sub-id='person']/BailiffsServiceDebtInfo">
            <xsl:call-template name="get-values-np-str-rating" />
					</xsl:if>
          <xsl:if test="(/result/REQUEST/BODY/RequestAttributes/ResponseCapabilities/@getRating3 = 'true' or /result/REQUEST/BODY/RequestAttributes/ResponseCapabilities/@getRating3 = '1') and /result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem') and @sub-id='person']/error">
            <xsl:value-of select="'3.6,62;'"/>
          </xsl:if>
				</xsl:variable>

				<!--<xsl:value-of select="cs:strInjection(string($sRet), string($sIP))"/>-->

        <!--замена предыдущему механизму в комм выше. нужно внутрь строки рейтинга вставить значение для ФССП - группа 3.6. Т.к. это последнее значение перед гр 4, то проверяем, какая есть минимально следующая и вставляем. 9 гр есть всегда-->
        <xsl:if test="$sRet != ''">
          <xsl:choose>
            <xsl:when test="contains($sRet, '4.')">
              <xsl:value-of select="substring-before($sRet, '4.')"/>
              <xsl:value-of select="$sIP"/>
              <xsl:value-of select="'4.'"/>
              <xsl:value-of select="substring-after($sRet, '4.')"/>
            </xsl:when>
            <xsl:when test="contains($sRet, '5.')">
              <xsl:value-of select="substring-before($sRet, '5.')"/>
              <xsl:value-of select="$sIP"/>
              <xsl:value-of select="'5.'"/>
              <xsl:value-of select="substring-after($sRet, '5.')"/>
            </xsl:when>
            <xsl:when test="contains($sRet, '6.')">
              <xsl:value-of select="substring-before($sRet, '6.')"/>
              <xsl:value-of select="$sIP"/>
              <xsl:value-of select="'6.'"/>
              <xsl:value-of select="substring-after($sRet, '6.')"/>
            </xsl:when>
            <xsl:when test="contains($sRet, '7.')">
              <xsl:value-of select="substring-before($sRet, '7.')"/>
              <xsl:value-of select="$sIP"/>
              <xsl:value-of select="'7.'"/>
              <xsl:value-of select="substring-after($sRet, '7.')"/>
            </xsl:when>
            <xsl:when test="contains($sRet, '8.')">
              <xsl:value-of select="substring-before($sRet, '8.')"/>
              <xsl:value-of select="$sIP"/>
              <xsl:value-of select="'8.'"/>
              <xsl:value-of select="substring-after($sRet, '8.')"/>
            </xsl:when>
            <xsl:when test="contains($sRet, '9.')">
              <xsl:value-of select="substring-before($sRet, '9.')"/>
              <xsl:value-of select="$sIP"/>
              <xsl:value-of select="'9.'"/>
              <xsl:value-of select="substring-after($sRet, '9.')"/>
            </xsl:when>
          </xsl:choose>
        </xsl:if>

				<!--<xsl:value-of select="/result/subtask-result[@name='prescoring-np-string-rating' and @sub-id='credit-history']/soap:Envelope/soap:Body/*[name()='ProcessRequestXmlResult']/Response/DebtRating"/>-->
				<xsl:if test="/result/subtask-result[@name='prescoring-np-string-rating' and @sub-id='credit-history' and @is-requested='true' and ((not(@access) or (@access='granted')))]">
          <xsl:call-template name="build-debt-rating-string"/>
				</xsl:if>

        <!--доработка для Сбера 12.2022-->
        <xsl:if test="/result/REQUEST/HEADER/UserID = 0 or /result/REQUEST/HEADER/UserID = 9">
          <xsl:call-template name="groups-21-22" />
        </xsl:if>

			</xsl:variable>

			<xsl:if test="string($np-string-rating) != ''">
				<xsl:if test="($subject-type = 0) or ($subject-type = 2)">
					<PreScoringRatingByNameString>
						<xsl:value-of select="$np-string-rating"/>
					</PreScoringRatingByNameString>
				</xsl:if>
			</xsl:if>

			<xsl:for-each select="/result/subtask-result[(@name='prescoring-np-string-rating') and (@sub-id='negative-ext')]/Envelope/Body/*[name()='ProcessRequestXmlResult']/Response">
				<xsl:call-template name="pre-scoring-rating-by-address-string">
					<xsl:with-param name="subject-type" select="$subject-type"/>
				</xsl:call-template>
				<!--        <xsl:if test="($subject-type = 0) or ($subject-type = 3) or ($subject-type = 4)"><xsl:for-each select="sRet2"><PreScoringRatingByAddressString><xsl:value-of select="."/></PreScoringRatingByAddressString></xsl:for-each></xsl:if>
        <xsl:if test="$subject-type = 0"><xsl:for-each select="SumRating"><NumericRating><xsl:value-of select="."/></NumericRating></xsl:for-each></xsl:if>
-->
			</xsl:for-each>
<!--			<xsl:if test="(/result/subtask-result[(@name='verification') and (@status = 'successfull')]/soap:Envelope/soap:Body/*[name()='ProcessRequestXmlResult']/Response) and ((/result/REQUEST/BODY/RequestAttributes/ResponseCapabilities/@getVerificationService = 'true') or (/result/REQUEST/BODY/RequestAttributes/ResponseCapabilities/@getVerificationService = '1'))">
        <xsl:call-template name="build-verification-response"/>
			</xsl:if>-->
			<xsl:if test="/result/subtask-result[@name='verification']/SearchResult[1]">
        <xsl:call-template name="build-old-format-verification-response"/>
      </xsl:if>
			
			<xsl:if test="/result/subtask-result[@name='tax-service-request']/response/TaxServiceLPInfo|/result/subtask-result[@name='tax-service-request-ie']/response/TaxServiceIEInfo">
				<TaxServiceInfo>
					<xsl:for-each select="/result/subtask-result[(@name='tax-service-request') and (@sub-id='avk')]/response">
						<xsl:copy-of select="*[name()!='parameters']"/>
					</xsl:for-each>
					<xsl:for-each select="/result/subtask-result[(@name='tax-service-request-ie') and (@sub-id='avk')]/response">
						<xsl:copy-of select="*[name()!='parameters']"/>
					</xsl:for-each>
				</TaxServiceInfo>
			</xsl:if>
			<xsl:for-each select="/result/subtask-result[@name='payment-history']/PaymentHistoryRating">
				<xsl:copy-of select="."/>
			</xsl:for-each>
			<xsl:for-each select="/result/subtask-result[@name='fms-document-check']/MigrationServiceDocumentCheck">
				<xsl:copy-of select="."/>
			</xsl:for-each>
			<!--<xsl:for-each select="/result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem') and @is-requested='true']/BailiffsServiceDebtInfo">
				<xsl:copy-of select="."/>
			</xsl:for-each>-->
      <xsl:if test="/result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem') and @is-requested='true']/BailiffsServiceDebtInfo or /result/subtask-result[@name='fbs-debt-request-score' and @is-requested='true']/BailiffsServiceDebtInfo">
        <xsl:choose>
          <!--запрошен только ФССП без скора-->
          <xsl:when test="/result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem') and @is-requested='true']/BailiffsServiceDebtInfo and not(/result/subtask-result[@name='fbs-debt-request-score' and @is-requested='true']/BailiffsServiceDebtInfo)">
            <xsl:copy-of select="/result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem') and @is-requested='true']/BailiffsServiceDebtInfo"/>
          </xsl:when>
          <!--запрошен только скор-->
          <xsl:when test="not(/result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem') and @is-requested='true']/BailiffsServiceDebtInfo) and (/result/subtask-result[@name='fbs-debt-request-score' and @is-requested='true']/BailiffsServiceDebtInfo)">
            <xsl:copy-of select="/result/subtask-result[@name='fbs-debt-request-score' and @is-requested='true']/BailiffsServiceDebtInfo"/>
          </xsl:when>
          <!--запрошен ФССП и скор-->
          <xsl:when test="(/result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem') and @is-requested='true']/BailiffsServiceDebtInfo) and (/result/subtask-result[@name='fbs-debt-request-score' and @is-requested='true']/BailiffsServiceDebtInfo)">
            <BailiffsServiceDebtInfo>
              <xsl:copy-of select="/result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem') and @is-requested='true']/BailiffsServiceDebtInfo/Person"/>
              <xsl:copy-of select="/result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem') and @is-requested='true']/BailiffsServiceDebtInfo/Document"/>
              <xsl:copy-of select="/result/subtask-result[@name='fbs-debt-request-score' and @is-requested='true']/BailiffsServiceDebtInfo/Scores"/>
              <xsl:copy-of select="/result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem') and @is-requested='true']/BailiffsServiceDebtInfo/Debts"/>
              <xsl:copy-of select="/result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem') and @is-requested='true']/BailiffsServiceDebtInfo/Rating"/>
              <xsl:copy-of select="/result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem') and @is-requested='true']/BailiffsServiceDebtInfo/Error"/>
            </BailiffsServiceDebtInfo>
          </xsl:when>
        </xsl:choose>
      </xsl:if>
			<xsl:for-each select="/result/subtask-result[@name='tax-service-debt-request']/TaxServiceDebtInfo">
				<xsl:copy-of select="."/>
			</xsl:for-each>
			<xsl:for-each select="/result/subtask-result[(@name='credit-report-for-subject-by-user') and (@is-requested='true')]//Pdf">
				<CreditReportForSubjectByUser type="0">
					<xsl:copy-of select="."/>
				</CreditReportForSubjectByUser>
			</xsl:for-each>
			<xsl:for-each select="/result/subtask-result[@name='credit-report-for-financial-manager']//Pdf">
				<CreditReportForFinancialManager type="0">
				<xsl:copy-of select="."/>
				</CreditReportForFinancialManager>
			</xsl:for-each>
			<xsl:for-each select="/result/subtask-result[@name='credit-report-for-state-by-user']//Pdf">
				<CreditReportForState type="0">
				<xsl:copy-of select="."/>
				</CreditReportForState>
			</xsl:for-each>
			<xsl:for-each select="/result/subtask-result[(@name='credit-score-for-subject-by-user') and (@is-requested='true')]//Pdf">
				<CreditScoreForSubjectByUser>
					<Pdf>
            <xsl:attribute name="status">
              <xsl:choose>
                <xsl:when test=".//parent::*/ScoringData/@Score">1</xsl:when>
                <xsl:otherwise>0</xsl:otherwise>
              </xsl:choose>
            </xsl:attribute>
						<xsl:value-of select="."/>
					</Pdf>
				</CreditScoreForSubjectByUser>
			</xsl:for-each>      
			<xsl:for-each select="/result/subtask-result[@name='credit-report-for-subject-from-nbch-by-user']//pdf">
				<CreditReportForSubjectByUser type="1">
					<Pdf status="1">
						<xsl:value-of select="."/>
					</Pdf>
				</CreditReportForSubjectByUser>
			</xsl:for-each>
			<xsl:for-each select="/result/subtask-result[@name='credit-report-for-subject-from-equifax-by-user']//pdf">
				<CreditReportForSubjectByUser type="2">
					<Pdf status="1">
						<xsl:value-of select="."/>
					</Pdf>
				</CreditReportForSubjectByUser>
			</xsl:for-each>
			<xsl:copy-of select="/result/subtask-result[@name='credit-report-for-subject-by-user']//CreditReportForSubjectByUserCheck"/>
			<xsl:for-each select="/result/subtask-result[@name='credit-report-for-financial-manager']//CreditReportForSubjectByUserCheck">
				<CreditReportForFinancialManagerCheck>
				<xsl:attribute name="status">
					<xsl:value-of select="@status"/>
				</xsl:attribute>
				</CreditReportForFinancialManagerCheck>
			</xsl:for-each>
			<xsl:copy-of select="msxsl:node-set($scoring-parameters)/*[name()!='warning']"/>
			<xsl:choose>
				<xsl:when test="/result/subtask-result[@name='fraud-check']/soap:Envelope/soap:Body/*[name()='ProcessRequestXmlResult']/Response/Error">
        </xsl:when>
				<xsl:when test="/result/subtask-result[@name='fraud-check']/soap:Envelope/soap:Body/*[name()='ProcessRequestXmlResult']/Response">
					<FraudInfo>
						<xsl:for-each select="/result/subtask-result[@name='fraud-check']/soap:Envelope/soap:Body/*[name()='ProcessRequestXmlResult']/Response/EventGroups">
							<xsl:call-template name="copy-without-namespaces"/>
						</xsl:for-each>
					</FraudInfo>
				</xsl:when>
			</xsl:choose>
			<xsl:for-each select="/result/subtask-result[(@name='bureau-rating') and (@status = 'successfull')]">
				<xsl:call-template name="build-bureau-rating"/>
			</xsl:for-each>
			<xsl:if test="/result/subtask-result[(@name='equifax-rating') and (@status = 'successfull')]">
				<xsl:call-template name="build-equifax-rating"/>
			</xsl:if>
			<xsl:for-each select="/result/subtask-result[(@name='ubki-rating') and (@status = 'successfull')]">
				<UbkiRating>
					<xsl:copy-of select="./result/UbkiRating/*"/>
					<!--<xsl:copy-of select="."/>-->
				</UbkiRating>
			</xsl:for-each>
			<xsl:for-each select="/result/subtask-result[(@name='dispatch-bureau-account') and (@status = 'successfull')]">
				<BureauAccountDispatching>
					<xsl:if test="access-parameters/@user-id">
						<xsl:attribute name="UserId"><xsl:value-of select="access-parameters/@user-id"/></xsl:attribute>
					</xsl:if>
					<xsl:if test="access-parameters/@human-id">
						<xsl:attribute name="HumanId"><xsl:value-of select="access-parameters/@human-id"/></xsl:attribute>
					</xsl:if>
					<xsl:if test="access-parameters/@login">
						<xsl:attribute name="UserLogin"><xsl:value-of select="access-parameters/@login"/></xsl:attribute>
					</xsl:if>
					<xsl:attribute name="IsNewAccountCreated"><xsl:choose><xsl:when test="access-parameters/@new-user = 'true'">true</xsl:when><xsl:otherwise>false</xsl:otherwise></xsl:choose></xsl:attribute>
					<xsl:if test="access-parameters/sms-service/result/message/@id">
						<xsl:attribute name="SmsMessageId"><xsl:value-of select="access-parameters/sms-service/result/message/@id"/></xsl:attribute>
					</xsl:if>
					<xsl:for-each select=".//dba-error">
						<Error>
							<xsl:call-template name="build-simple-message">
								<xsl:with-param name="lang" select="$lang"/>
								<xsl:with-param name="type" select="concat('dba-', @id)"/>
							</xsl:call-template>
						</Error>
					</xsl:for-each>
					<xsl:for-each select=".//dba-warning">
						<Warning>
							<xsl:call-template name="build-simple-message">
								<xsl:with-param name="lang" select="$lang"/>
								<xsl:with-param name="type" select="concat('dba-', @id)"/>
							</xsl:call-template>
						</Warning>
					</xsl:for-each>
				</BureauAccountDispatching>
			</xsl:for-each>
			<xsl:for-each select="/result/subtask-result[(@name='pd-scoring') and (@status = 'successfull')]">
				<xsl:copy-of select="./scoring-process-result/ScoringData"/>
			</xsl:for-each>
			<!--заглушка-->
			<!--      <xsl:if test="/result/subtask-result[(@name='ubki-rating') and (@status = 'successfull')]">
				<UbkiRating>
				  <Subject Id="1" SubjectId="500006">
				    <Person Gender="Женский">ЛИТВИН ВАЛЕНТИНА ВАСИЛЬЕВНА</Person>
				    <IdentificationDocument DocDate="07.10.1998" DocDelivInstName="Печерским РУ ГУ МВД Украины в городе Киеве">CH 917761</IdentificationDocument>
				    <SubjectType Id="5">Физическое лицо</SubjectType>
				    <IdentificationNumber>2165404482</IdentificationNumber>
				    <Address>
				      <Caption ID="3" Text="Почтовый адрес" />
				      <AddressString>М.Київ, б-р Дружбы Народов, д.6, кв.15</AddressString>
				    </Address>
				    <Address>
				      <Caption ID="1" Text="Адрес регистрации" />
				      <AddressString>М.Київ, б-р Дружбы Народов, д.6, кв.15</AddressString>
				    </Address>
				    <Phone ID="1" Text="Мобильный телефон" Number="9167654321" />
				    <Phone ID="2" Text="Домашний телефон" Number="4951234567" />
				    <Phone ID="3" Text="Рабочий телефон" Number="4995672314" />
				    <EMail address="123@qwerty.ru" />
				    <LastUpdatedDate>08.09.2014</LastUpdatedDate>
				  </Subject>
				  <ContractRecord>
				    <ContractData Id="12" SubjectId="500006" ContractId="52991918" ContractNumber="2165404482" TypeID="5" ProductCode="12" TypeCaption="МТ БЕЗ пер взн-36" ContractTotal="209076" Amount="0" MontlyPaymentAmount="0" PercentDuration="9.990" CurrencyID="804" CurrentOverdueDebt="25751" DayCountOfCurrentOverdueDebt="2890" OpenDate="08.09.2006" EstimatedCloseDate="08.09.2008" RealCloseDate="12.12.2008" LastUpdatedDate="08.09.2014" />
				    <Transactions>
				      <Transaction Id="12" SubjectId="500006" ContractId="52991918" ContractNumber="2165404482" CreditBody="209076" DebitBody="0" CreditDelay="0" DebitDelay="0" PostingDate="08.09.2006" LastUpdatedDate="08.09.2014" />
				      <Transaction Id="327" SubjectId="500006" ContractId="52991918" ContractNumber="2165404482" CreditBody="0" DebitBody="7931" CreditDelay="100" DebitDelay="0" PostingDate="10.10.2006" LastUpdatedDate="08.09.2014" />
				      <Transaction Id="355" SubjectId="500006" ContractId="52991918" ContractNumber="2165404482" CreditBody="7931" DebitBody="7931" CreditDelay="9648" DebitDelay="7931" PostingDate="11.10.2006" LastUpdatedDate="08.09.2014" />
				      <Transaction Id="1832" SubjectId="500006" ContractId="52991918" ContractNumber="2165404482" CreditBody="0" DebitBody="0" CreditDelay="0" DebitDelay="1717" PostingDate="31.10.2006" LastUpdatedDate="08.09.2014" />
				      <Transaction Id="4028" SubjectId="500006" ContractId="52991918" ContractNumber="2165404482" CreditBody="0" DebitBody="7941" CreditDelay="9648" DebitDelay="0" PostingDate="09.11.2006" LastUpdatedDate="08.09.2014" />
				      <Transaction Id="45489" SubjectId="500006" ContractId="52991918" ContractNumber="2165404482" CreditBody="0" DebitBody="8062" CreditDelay="9648" DebitDelay="1707" PostingDate="11.12.2006" LastUpdatedDate="08.09.2014" />
				      <Transaction Id="128478" SubjectId="500006" ContractId="52991918" ContractNumber="2165404482" CreditBody="0" DebitBody="8077" CreditDelay="11365" DebitDelay="3303" PostingDate="10.01.2007" LastUpdatedDate="08.09.2014" />
				    </Transactions>
				  </ContractRecord>
				  <Requests>
				    <Request Id="10001" Date="08.09.2014 13:54:49" />
				    <Request Id="10002" Date="08.09.2014 14:21:55" />
				    <Request Id="10003" Date="08.09.2014 14:27:21" />
				    <Request Id="10004" Date="08.09.2014 14:30:08" />
				    <Request Id="10005" Date="08.09.2014 14:41:04" />
				    <Request Id="10006" Date="08.09.2014 15:11:50" />
				    <Request Id="10007" Date="08.09.2014 15:13:04" />
				    <Request Id="10008" Date="08.09.2014 15:24:17" />
				  </Requests>
				</UbkiRating>
      </xsl:if>
-->
		</xsl:variable>
		<RESPONSE version="03.00">
			<HEADER>
				<ResponseCreatorDescription>
					<xsl:call-template name="get-id">
						<xsl:with-param name="lang" select="$lang"/>
						<xsl:with-param name="id" select="'response-creator'"/>
					</xsl:call-template>
				</ResponseCreatorDescription>
				<ResponseDateTime>
					<xsl:value-of select="/result/@response-datetime"/>
				</ResponseDateTime>
				<ResponseID>
					<xsl:value-of select="/result/log-id"/>
				</ResponseID>
				<xsl:if test="(/result/REQUEST/BODY/RequestAttributes/ResponseCapabilities/@SelfRequestInResponse = 'true') or (/result/REQUEST/BODY/RequestAttributes/ResponseCapabilities/@SelfRequestInResponse = '1')">
					<Request>
						<xsl:copy-of select="/result/REQUEST/BODY/*"/>
					</Request>
				</xsl:if>
			</HEADER>
			<BODY>
				<xsl:if test="/result/REQUEST/BODY/RequestAttributes/ResponseCapabilities/@CreditReportDetalization != '3'">
					<xsl:copy-of select="/result/subtask-result[@name='credit-report-for-user' or @name='credit-report-for-subject']/descendant::Report"/>
        <!--<Error> в случае если все-таки отключим КО в 3 формате
				  <xsl:call-template name="build-message">
				  	<xsl:with-param name="subtask-id" select="concat('credit-report-for-user', @subtask-id)"/>
				  	<xsl:with-param name="lang" select="$lang"/>
				  </xsl:call-template>
          <xsl:value-of select="'С 1 ноября 2022 года кредитный отчет в формате 3.00 не предоставляется, запросите в формате 5.00'"/>
				</Error>-->
				</xsl:if>
				<xsl:if test="count(msxsl:node-set($ratings)/*) > 0">
					<Ratings>
						<xsl:copy-of select="msxsl:node-set($ratings)/*"/>
					</Ratings>
				</xsl:if>
				<xsl:copy-of select="/result/subtask-result[@name='credit-report-for-user']/RESPONSE/BODY/PreviousRequests"/>
				<xsl:if test="/result/REQUEST/BODY/RequestAttributes/ResponseCapabilities/@PreviousRequestsCountLimit &gt; -1">
					<xsl:copy-of select="/result/subtask-result[(@name='previous-requests') and (@is-requested='true')]/result/PreviousRequests"/>
				</xsl:if>
				<xsl:for-each select="//error[@sub-type and (ancestor::subtask-result/@is-requested = 'true')]|msxsl:node-set($unprocessed-messages)/error|/result/error">
					<Error>
						<xsl:call-template name="build-message">
							<xsl:with-param name="subtask-id" select="concat(parent::subtask-result/@name, @subtask-id)"/>
							<xsl:with-param name="lang" select="$lang"/>
						</xsl:call-template>
					</Error>
				</xsl:for-each>

				<xsl:for-each select="//warning[text()!='async-request']|msxsl:node-set($unprocessed-messages)/warning">
					<Warning>
						<xsl:call-template name="build-message">
							<xsl:with-param name="subtask-id" select="concat(parent::subtask-result/@name, @subtask-id)"/>
							<xsl:with-param name="lang" select="$lang"/>
						</xsl:call-template>
					</Warning>
				</xsl:for-each>
				<xsl:for-each select="/result/subtask-result[(@name='previous-requests') and (@is-requested='true')]/result[@limited&gt;0]">
					<Warning>
						<xsl:variable name="params">
							<p1>
								<xsl:value-of select="@limited"/>
							</p1>
						</xsl:variable>
						<xsl:call-template name="build-message-ex">
							<xsl:with-param name="lang" select="$lang"/>
							<xsl:with-param name="params" select="$params"/>
							<xsl:with-param name="subtask-id" select="'previous-requests-limited'"/>
						</xsl:call-template>
					</Warning>
				</xsl:for-each>
				<xsl:for-each select="/result/subtask-result[(@name='credit-report-for-user' or @name='credit-report-for-subject') and (@is-requested = 'true')]">
					<xsl:choose>
						<xsl:when test="descendant::Error[@Code='715']|descendant::Warning[@Code='-1']">
							<Warning Code="1">
								<xsl:call-template name="get-id">
									<xsl:with-param name="lang" select="$lang"/>
									<xsl:with-param name="id" select="'not-found'"/>
								</xsl:call-template>
							</Warning>
						</xsl:when>
						<xsl:when test="descendant::Error[@Code='-101']">
							<xsl:variable name="error">
								<error subtask-id="{@name}" sub-type="unknown-service-error"/>
							</xsl:variable>
							<xsl:for-each select="msxsl:node-set($error)/error">
								<Error>
									<xsl:call-template name="build-message">
										<xsl:with-param name="subtask-id" select="@subtask-id"/>
										<xsl:with-param name="lang" select="$lang"/>
									</xsl:call-template>
								</Error>
							</xsl:for-each>
						</xsl:when>
					</xsl:choose>
				</xsl:for-each>
				<xsl:for-each select="/result/subtask-result[(@name='request-of-credit-report-for-subject-by-user') and (@is-requested = 'true')]//internal-warning">
					<xsl:if test=".">
						<Warning Code="{@code}">
						<xsl:value-of select="."/>
						</Warning>
					</xsl:if>
				</xsl:for-each>
				<xsl:copy-of select="/result/subtask-result[@name='credit-report-for-user']/RESPONSE/BODY/Warning"/>
				<!--
        <s>************************************************************************************************************************</s>
        <s>************************************************************************************************************************</s>
        <s>************************************************************************************************************************</s>
        <result>
          <xsl:copy-of select="./*[name()!='REQUEST']"/>
        </result>
        <s>************************************************************************************************************************</s>
        <s>************************************************************************************************************************</s>
        <s>************************************************************************************************************************</s>
        -->
			</BODY>
		</RESPONSE>
	</xsl:template>
	<xsl:template name="build-message">
		<xsl:param name="lang"/>
		<xsl:param name="subtask-id"/>
		<xsl:param name="type"/>
		<xsl:variable name="sub-type">
			<xsl:choose>
				<xsl:when test="string($type) != ''">
					<xsl:value-of select="$type"/>
				</xsl:when>
				<xsl:otherwise>
					<xsl:value-of select="@sub-type"/>
				</xsl:otherwise>
			</xsl:choose>
		</xsl:variable>
		<xsl:variable name="msg">
			<xsl:variable name="text" select="text()"/>
			<xsl:choose>
				<xsl:when test="$sub-type = 'by-id'">
					<text>
						<xsl:call-template name="get-id">
							<xsl:with-param name="lang" select="$lang"/>
							<xsl:with-param name="id" select="$text"/>
						</xsl:call-template>
					</text>
					<code>
						<xsl:value-of select="msxsl:node-set($ids)/id[@name=$text]/@code"/>
					</code>
				</xsl:when>
				<xsl:otherwise>
					<text>
						<xsl:call-template name="get-id">
							<xsl:with-param name="lang" select="$lang"/>
							<xsl:with-param name="id" select="$sub-type"/>
						</xsl:call-template>
						<xsl:if test="($sub-type = 'xml-loading') or ($sub-type = 'xml-validation-error') or ($sub-type = 'xml-validation-warning')">
							<xsl:value-of select="concat(' (', $text, ')')"/>
						</xsl:if>
					</text>
					<code>
						<xsl:value-of select="msxsl:node-set($ids)/id[@name=$sub-type]/@code"/>
					</code>
				</xsl:otherwise>
			</xsl:choose>
		</xsl:variable>
		<xsl:choose>
			<xsl:when test="$subtask-id">
				<xsl:attribute name="Code"><xsl:value-of select="msxsl:node-set($ids)/id[@name=$subtask-id]/@error-code"/></xsl:attribute>
				<xsl:variable name="subtask-name">
					<xsl:call-template name="get-id">
						<xsl:with-param name="lang" select="$lang"/>
						<xsl:with-param name="id" select="$subtask-id"/>
					</xsl:call-template>
				</xsl:variable>
				<xsl:variable name="error-text">
					<xsl:call-template name="get-id">
						<xsl:with-param name="lang" select="$lang"/>
						<xsl:with-param name="id" select="'service-error-text'"/>
					</xsl:call-template>
				</xsl:variable>
				<xsl:value-of select="concat(substring-before($error-text, '{service}'), $subtask-name, substring-after($error-text, '{service}'), '. ', msxsl:node-set($msg)/text)"/>
			</xsl:when>
			<xsl:otherwise>
				<xsl:attribute name="Code"><xsl:value-of select="msxsl:node-set($msg)/code"/></xsl:attribute>
				<xsl:value-of select="msxsl:node-set($msg)/text"/>
			</xsl:otherwise>
		</xsl:choose>
	</xsl:template>
	<xsl:template name="build-message-ex">
		<xsl:param name="lang"/>
		<xsl:param name="params"/>
		<xsl:param name="subtask-id"/>
		<xsl:variable name="text">
			<xsl:call-template name="get-id">
				<xsl:with-param name="lang" select="$lang"/>
				<xsl:with-param name="id" select="$subtask-id"/>
			</xsl:call-template>
		</xsl:variable>
		<xsl:attribute name="Code"><xsl:value-of select="msxsl:node-set($ids)/id[@name=$subtask-id]/@code"/></xsl:attribute>
		<xsl:call-template name="insert-data">
			<xsl:with-param name="lang" select="$lang"/>
			<xsl:with-param name="text" select="$text"/>
			<xsl:with-param name="params" select="$params"/>
		</xsl:call-template>
	</xsl:template>
	<xsl:template name="build-simple-message">
		<xsl:param name="lang"/>
		<xsl:param name="type"/>
		<xsl:attribute name="Code"><xsl:value-of select="msxsl:node-set($ids)/id[@name=$type]/@error-code"/></xsl:attribute>
		<xsl:call-template name="get-id">
			<xsl:with-param name="lang" select="$lang"/>
			<xsl:with-param name="id" select="$type"/>
		</xsl:call-template>
	</xsl:template>
	<xsl:template name="insert-data">
		<xsl:param name="lang"/>
		<xsl:param name="text"/>
		<xsl:param name="params"/>
		<xsl:variable name="before" select="substring-before($text, '{')"/>
		<xsl:variable name="after" select="substring-after($text, '}')"/>
		<xsl:variable name="id" select="substring-after(substring-before($text, concat('}', $after)), concat($before, '{'))"/>
		<xsl:variable name="pure-text">
			<xsl:if test="not(contains($text, '{'))">
				<xsl:value-of select="$text"/>
			</xsl:if>
		</xsl:variable>
		<xsl:value-of disable-output-escaping="yes" select="$before"/>
		<xsl:copy-of select="msxsl:node-set($params)/*[name()=(concat('p', $id))]/text()"/>
		<xsl:if test="string($after) != ''">
			<xsl:call-template name="insert-data">
				<xsl:with-param name="lang" select="$lang"/>
				<xsl:with-param name="text" select="$after"/>
				<xsl:with-param name="params" select="$params"/>
			</xsl:call-template>
		</xsl:if>
		<xsl:value-of disable-output-escaping="yes" select="$pure-text"/>
	</xsl:template>
	<xsl:template name="get-id">
		<xsl:param name="id"/>
		<xsl:param name="lang"/>
		<xsl:variable name="values">
			<xsl:for-each select="msxsl:node-set($ids)/id[@name=$id]">
				<xsl:copy-of select="d[@l=$lang]"/>
				<xsl:copy-of select="d[@l='ru']"/>
				<xsl:copy-of select="d"/>
			</xsl:for-each>
		</xsl:variable>
		<xsl:value-of select="msxsl:node-set($values)/d[1]"/>
	</xsl:template>
	<xsl:template name="copy-without-namespaces">
		<xsl:element name="{name()}">
			<xsl:for-each select="@*">
				<xsl:attribute name="{name()}"><xsl:value-of select="."/></xsl:attribute>
			</xsl:for-each>
			<xsl:choose>
				<xsl:when test="count(*) = 0">
					<xsl:if test="text()">
						<xsl:value-of select="text()"/>
					</xsl:if>
				</xsl:when>
				<xsl:otherwise>
					<xsl:for-each select="*">
						<xsl:call-template name="copy-without-namespaces"/>
					</xsl:for-each>
				</xsl:otherwise>
			</xsl:choose>
		</xsl:element>
	</xsl:template>
  <xsl:template name="get-values-np-str-rating">
    <xsl:variable name="user-id">
      <xsl:value-of select="/result/REQUEST/HEADER/UserID"/>
    </xsl:variable>
    <xsl:variable name="debts-count">
      <xsl:value-of select="/result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem') and @sub-id='person']/BailiffsServiceDebtInfo/Debts/@Count"/>
    </xsl:variable>
    <xsl:variable name="debts-amount">
      <xsl:value-of select="/result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem') and @sub-id='person']/BailiffsServiceDebtInfo/Debts/@Amount"/>
    </xsl:variable>
    <xsl:variable name="debts-cancellation">
      <xsl:value-of select="count(/result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem') and @sub-id='person']/BailiffsServiceDebtInfo/Debts/Debt/ExecutoryProcessCancellations)"/>
    </xsl:variable>
    <!--для Сбера берется только актуальная информация ФССП-->
    <xsl:if test="($user-id != '1061') and (($debts-count &gt; 0 and $debts-amount &gt; 0) or ($debts-amount &gt; 0))">
      <xsl:value-of select="'3.6,'"/>
      <xsl:choose>
        <!--<xsl:when test="(($debts-count - $debts-cancellation) = 0) and ($debts-amount = 0)">-->
        <!--этот случай срабатывает только если $debts-cancellation &gt; 0-->
        <xsl:when test="($debts-amount = 0)">
          <xsl:value-of select="'0'"/>
        </xsl:when>
        <xsl:when test="($debts-amount &gt; 0) and ($debts-amount &lt;= 10000)">
          <xsl:value-of select="'1'"/>
        </xsl:when>
        <xsl:when test="($debts-amount &gt; 10000) and ($debts-amount &lt;= 25000)">
          <xsl:value-of select="'2'"/>
        </xsl:when>
        <xsl:when test="($debts-amount &gt; 25000) and ($debts-amount &lt;= 50000)">
          <xsl:value-of select="'3'"/>
        </xsl:when>
        <xsl:when test="($debts-amount &gt; 50000)">
          <xsl:value-of select="'4'"/>
        </xsl:when>
        <xsl:when test="(($debts-count - $debts-cancellation) &gt; 0) and ($debts-amount = 0)">
          <xsl:value-of select="'5'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'6'"/>
        </xsl:otherwise>
      </xsl:choose>
      <xsl:choose>
        <xsl:when test="($debts-cancellation &gt; 0)">
          <xsl:value-of select="'1'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'0'"/>
        </xsl:otherwise>
      </xsl:choose>
      <xsl:value-of select="';'"/>
    </xsl:if>
    <!--для Сетелема запрашиваем отдельный ресурс инспектора - эмуляция сайта ФССП. Высчитывание, соответственно, старое (когда работали по данным сайта ФССП)-->
    <xsl:if test="$user-id = '1061' and (($debts-count &gt; 0) or ($debts-amount &gt; 0) or ($debts-cancellation &gt; 0))">
      <xsl:value-of select="'3.6,'"/>
      <xsl:choose>
        <xsl:when test="(($debts-count - $debts-cancellation) = 0) and ($debts-amount = 0)">
          <xsl:value-of select="'0'"/>
        </xsl:when>
        <xsl:when test="($debts-amount &gt; 0) and ($debts-amount &lt;= 10000)">
          <xsl:value-of select="'1'"/>
        </xsl:when>
        <xsl:when test="($debts-amount &gt; 10000) and ($debts-amount &lt;= 25000)">
          <xsl:value-of select="'2'"/>
        </xsl:when>
        <xsl:when test="($debts-amount &gt; 25000) and ($debts-amount &lt;= 50000)">
          <xsl:value-of select="'3'"/>
        </xsl:when>
        <xsl:when test="($debts-amount &gt; 50000)">
          <xsl:value-of select="'4'"/>
        </xsl:when>
        <xsl:when test="(($debts-count - $debts-cancellation) &gt; 0) and ($debts-amount = 0)">
          <xsl:value-of select="'5'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'6'"/>
        </xsl:otherwise>
      </xsl:choose>
      <xsl:choose>
        <xsl:when test="($debts-cancellation &gt; 0)">
          <xsl:value-of select="'1'"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="'0'"/>
        </xsl:otherwise>
      </xsl:choose>
      <xsl:value-of select="';'"/>
    </xsl:if>
    <xsl:if test="string(number($debts-count)) = 'NaN'">
      <xsl:value-of select="'3.6,62;'"/>
    </xsl:if>
  </xsl:template>
  <xsl:template name="groups-21-22">
      <!--добавляем группу 21-->
      <xsl:if test="/result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem')]/BailiffsServiceDebtInfo/Debts/@Amount > 0 or /result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem')]/BailiffsServiceDebtInfo/Debts/@Count > 0">
        <xsl:value-of select="concat('21.1,', floor(/result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem')]/BailiffsServiceDebtInfo/Debts/@Amount))"/>
        <xsl:value-of select="';'"/>
        <xsl:value-of select="concat('21.2,', /result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem')]/BailiffsServiceDebtInfo/Debts/@Count)"/>
        <xsl:value-of select="';'"/>
      </xsl:if>

      <!--добавляем группу 22-->
      <!--используется for-each для сокращения пути в xsl:when-->
      <xsl:for-each select="/result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem') and @sub-id='emulate-site-fssp']/BailiffsServiceDebtInfo">
      <xsl:if test="Debts/@Amount > 0 or Debts/@Count > 0">
        <xsl:variable name="gr-22-1">
          <xsl:choose>
            <xsl:when test="Debts/Debt[Payments/Payment/@Amount = '0.00' and contains(ExecutiveDocuments/ExecutiveDocument/text(), 'кредит')]">
              <xsl:value-of select="'1'"/>
            </xsl:when>
            <xsl:otherwise>
              <xsl:value-of select="'0'"/>
            </xsl:otherwise>
          </xsl:choose>
        </xsl:variable>
        <xsl:variable name="gr-22-2">
          <xsl:choose>
            <xsl:when test="Debts/Debt[Payments/Payment/@Amount = '0.00' and contains(ExecutiveDocuments/ExecutiveDocument, 'налог')]">
              <xsl:value-of select="'1'"/>
            </xsl:when>
            <xsl:otherwise>
              <xsl:value-of select="'0'"/>
            </xsl:otherwise>
          </xsl:choose>
        </xsl:variable>
        <xsl:variable name="gr-22-3">
          <xsl:choose>
            <xsl:when test="Debts/Debt/ExecutoryProcessCancellations/ExecutoryProcessCancellation/@Reason = 'ст. 46 ч. 1 п. 3' or Debts/Debt/ExecutoryProcessCancellations/ExecutoryProcessCancellation/@Reason = 'ст. 46 ч. 1 п. 4'">
              <xsl:value-of select="'1'"/>
            </xsl:when>
          <xsl:otherwise>
            <xsl:value-of select="'0'"/>
          </xsl:otherwise>
          </xsl:choose>
        </xsl:variable>
        <xsl:variable name="gr-22-4">
          <xsl:choose>
            <xsl:when test="Debts/Debt/ExecutoryProcessCancellations/ExecutoryProcessCancellation/@Reason = 'ст. 47 ч. 1 п. 6' or Debts/Debt/ExecutoryProcessCancellations/ExecutoryProcessCancellation/@Reason = 'ст. 47 ч. 1 п. 7'">
              <xsl:value-of select="'1'"/>
            </xsl:when>
            <xsl:otherwise>
              <xsl:value-of select="'0'"/>
            </xsl:otherwise>
          </xsl:choose>
        </xsl:variable>
        <xsl:variable name="gr-22-5">
          <xsl:choose>
            <xsl:when test="Debts/Debt/Payments/Payment/@Fine">
              <xsl:value-of select="'1'"/>
            </xsl:when>
            <xsl:otherwise>
              <xsl:value-of select="'0'"/>
            </xsl:otherwise>
          </xsl:choose>
        </xsl:variable>
        <xsl:variable name="gr-22-6">
          <xsl:choose>
            <xsl:when test="$gr-22-1 = '0' and $gr-22-2 = '0' and $gr-22-3 = '0' and $gr-22-4 = '0' and $gr-22-5 = '0'">
              <xsl:value-of select="'1'"/>
            </xsl:when>
            <xsl:otherwise>
              <xsl:value-of select="'0'"/>
            </xsl:otherwise>
          </xsl:choose>
        </xsl:variable>
        <!--включаем в ответ группу 22-->
        <xsl:value-of select="concat('22.1,', $gr-22-1, ';', '22.2,', $gr-22-2, ';', '22.3,', $gr-22-3, ';', '22.4,', $gr-22-4, ';', '22.5,', $gr-22-5, ';', '22.6,', $gr-22-6, ';')"/>
      </xsl:if>
    </xsl:for-each>
  </xsl:template>
</xsl:stylesheet>
