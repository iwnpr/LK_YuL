<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:msxsl="urn:schemas-microsoft-com:xslt" xmlns:soap="http://www.w3.org/2003/05/soap-envelope" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xmlns:cs="cs" exclude-result-prefixes="#default msxsl soap xsi cs">
	<xsl:output version="1.0" method="xml" indent="yes" omit-xml-declaration="no"/>
	<xsl:include href="scoring.xsl"/>
	<!--<xsl:include href="s1-scoring.xsl"/>-->
	<xsl:include href="rating.xsl"/>
	<xsl:include href="debt-rating.xsl"/>
	<xsl:include href="debt-rating-string.xsl"/>
	<xsl:include href="pre-scoring-rating-by-address-string.xsl"/>
	<xsl:include href="old-ratings.xsl"/>
	<xsl:include href="currency.xsl"/>

  <xsl:include href="../verification.xsl"/>
  <xsl:include href="../old-format-verification.xsl"/>

  <msxsl:script language="CSharp" implements-prefix="cs"><![CDATA[
		public string strInjection(string original, string injection)
		{
			if (string.IsNullOrEmpty(injection))
				return original;

			System.Collections.Generic.List<string> array = new System.Collections.Generic.List<string>();

			foreach (string group in original.Split(';'))
				if (!string.IsNullOrEmpty(group))
					array.Add(group);

			array.Add(injection.Replace(";", string.Empty));

			array.Sort();

			string result = string.Empty;

			foreach (string group in array)
				result += string.Format("{0};", group);

			return result;
		}
	]]></msxsl:script>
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
		<!--тестовые кейсы для Сбербанка-->
		<xsl:variable name="test-case-str">
			<xsl:value-of select="concat(/result/REQUEST/BODY/NaturalPersonSubject/Title/@LastName, /result/REQUEST/BODY/NaturalPersonSubject/Title/@FirstName, /result/REQUEST/BODY/NaturalPersonSubject/Title/@MiddleName, /result/REQUEST/BODY/NaturalPersonSubject/@BirthDate, /result/REQUEST/BODY/NaturalPersonSubject/IdentificationDocument/@DocSer, /result/REQUEST/BODY/NaturalPersonSubject/IdentificationDocument/@DocNum)"/>
		</xsl:variable>
		<xsl:variable name="test-case" select="translate($test-case-str, 'АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЬЫЪЭЮЯABCDEFGHIGKLMNOPQRSTUVWXYZ', 'абвгдеёжзийклмнопрстуфхцчшщьыъэюяabcdefghigklmnopqrstuvwxyz')"/>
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
    
			<xsl:for-each select="/result/subtask-result[@name='credit-score-for-subject-by-user'][not(//Pdf) or (string(//Pdf) = '')]">
  			<error subtask-id="credit-score-for-subject-by-user" sub-type="by-id">external-source-error</error>
      </xsl:for-each>
      
			<xsl:for-each select="/result/subtask-result[@name='credit-report-for-subject-by-user'][not(//CreditReportForSubjectByUserCheck) and (not(//Pdf) or (string(//Pdf) = ''))]">
  			<error subtask-id="credit-report-for-subject-by-user" sub-type="by-id">external-source-error</error>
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
					<EmployerRatingString><xsl:value-of select="@value"/></EmployerRatingString>
				</xsl:if>
			</xsl:for-each>
						
			<xsl:variable name="np-string-rating">
				<xsl:variable name="sRet" select="/result/subtask-result[@name='prescoring-np-string-rating' and ((@sub-id='negative-ext') or not(@sub-id))]/Envelope/Body/*[name()='ProcessRequestXmlResult']/Response/sRet"/>
				<!-- Исполнительное производство -->
				<xsl:variable name="sIP">
					<xsl:if test="(/result/REQUEST/BODY/RequestAttributes/ResponseCapabilities/@getRating3 = 'true' or /result/REQUEST/BODY/RequestAttributes/ResponseCapabilities/@getRating3 = '1') and /result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem')]/BailiffsServiceDebtInfo">
						<xsl:variable name="debts-count">
							<xsl:value-of select="/result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem')]/BailiffsServiceDebtInfo/Debts/@Count"/>
						</xsl:variable>
						<xsl:variable name="debts-amount">
							<xsl:value-of select="/result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem')]/BailiffsServiceDebtInfo/Debts/@Amount"/>
						</xsl:variable>
						<xsl:variable name="debts-cancellation">
							<xsl:value-of select="count(/result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem')]/BailiffsServiceDebtInfo/Debts/Debt/ExecutoryProcessCancellations)"/>
						</xsl:variable>
						<xsl:if test="($debts-count &gt; 0) or ($debts-amount &gt; 0) or ($debts-cancellation &gt; 0)">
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
						<xsl:if test="string(number($debts-amount)) = 'NaN'">
							<xsl:value-of select="'3.6,62;'"/>
						</xsl:if>
					</xsl:if>
          <xsl:if test="(/result/REQUEST/BODY/RequestAttributes/ResponseCapabilities/@getRating3 = 'true' or /result/REQUEST/BODY/RequestAttributes/ResponseCapabilities/@getRating3 = '1') and /result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem')]/error">
            <xsl:value-of select="'3.6,62;'"/>
          </xsl:if>
				</xsl:variable>
				<xsl:value-of select="cs:strInjection(string($sRet), string($sIP))"/>
				<!--<xsl:value-of select="/result/subtask-result[@name='prescoring-np-string-rating' and @sub-id='credit-history']/soap:Envelope/soap:Body/*[name()='ProcessRequestXmlResult']/Response/DebtRating"/>-->
				<xsl:if test="/result/subtask-result[@name='prescoring-np-string-rating' and @sub-id='credit-history' and @is-requested='true' and ((not(@access) or (@access='granted')))]">
					<xsl:choose>
						<xsl:when test="$test-case = 'костылевандрейюрьевич23.10.19786548201504'">
							<xsl:value-of select="'10.1,1;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'валиевафаизафаритовна22.12.19897989164976'">
							<xsl:value-of select="'10.1,0;10.2,1;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'коржевалексейвалентинович25.09.19756549350507'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,1;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'уманьалександрвладимирович10.10.19783258680455'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,1;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'маматовданильгалиевич18.03.19842054504974'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,1;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'сакунмихаилгригорьевич26.11.19859854654415'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,6;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'мельниковалександрандреевич07.04.19763216987135'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,1;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'поченковавикториялеонидовна20.10.19866985987135'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,2;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'смирновалександрвладимирович17.02.19792451804798'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,1;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'галактионоввячеславюрьевич17.04.19846987354687'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,2;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'шестаковолеггеннадьевич25.07.19803256401879'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,1;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'комароваольгаалександровна27.09.19811354647950'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,1;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'блынскаятатьянавладимировна05.10.19698080879879'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,6;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'смирноваоксанаалександровна17.08.19756546546879'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,1;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'карелинаалевтинасеменовна05.01.19738974987654'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,2;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'поправкониколайниколаевич10.10.19888946123456'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,1;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'брусовгеннадийвалентинович02.04.19771012741258'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,2;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'никитинанадеждавалентиновна10.10.19702105963258'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,1;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'пузановаклавдиягригорьевна27.08.19681515978321'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,1;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'фоменкоалександрвладимирович10.07.19774877216574'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,6;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'братандмитриймихайлович11.11.19758874123549'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,1;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'смирновлеонидвитальевич15.05.19707457987954'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,2;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'голевалександрвячеславович10.08.19702125258741'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,1;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'башкироваекатеринаюрьевна18.10.19852025254544'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,2;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'калининмихаилвалентинович30.03.19822054789543'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,1;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'джусоевиванигоревич31.01.19884689321618'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,1;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'баркаеввладимирвитальевич30.05.19744568135478'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,6;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'клементьевиванборисович18.12.19783068305748'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,1;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'андрийченконатальявладимировна19.10.19782048362456'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,2;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'паткинсергейюрьевич21.02.19847844245145'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,1;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'левшаковалексейвикторович18.02.19775201568266'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,2;14.4,0;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'скуратовалилияартуровна19.11.19768552245715'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,1;15.1,0;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'станилевичольгаанатольевна18.10.19803659356267'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,1;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'горбуновсергейвладимирович25.05.19691346362657'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,6;15.2,0;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'бутусовиванолегович12.09.19779764654625'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,1;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'чуваковсемёнвладимирович14.10.19702839235626'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,2;15.3,0;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'годинаиннаигоревна27.09.19856325456866'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,1;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'максимовсергейфедорович05.12.19772014585666'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,2;15.4,0;'"/>
						</xsl:when>
						<xsl:when test="$test-case = 'александренкосергейалексеевич07.09.19839821265277'">
							<xsl:value-of select="'10.1,0;10.2,0;10.3,0;10.4,0;11.1,0;11.2,0;11.3,0;11.4,0;12.1,0;12.2,0;12.3,0;12.4,0;13.1,0;13.2,0;13.3,0;13.4,0;14.1,0;14.2,0;14.3,0;14.4,0;15.1,0;15.2,0;15.3,0;15.4,1;'"/>
						</xsl:when>
						<xsl:otherwise>
							<xsl:call-template name="build-debt-rating-string"/>
						</xsl:otherwise>
					</xsl:choose>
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
			<xsl:for-each select="/result/subtask-result[(@name='fbs-debt-request' or @name='fsspLP' or @name='fsspNP' or @name='historicalFssp' or @name='historicalFsspWithFines' or @name='fsspCetelem') and @is-requested='true']/BailiffsServiceDebtInfo">
				<xsl:copy-of select="."/>
			</xsl:for-each>
			<xsl:for-each select="/result/subtask-result[@name='tax-service-debt-request']/TaxServiceDebtInfo">
				<xsl:copy-of select="."/>
			</xsl:for-each>
			<xsl:for-each select="/result/subtask-result[(@name='credit-report-for-subject-by-user') and (@is-requested='true')]//Pdf">
				<CreditReportForSubjectByUser type="0">
					<xsl:copy-of select="."/>
				</CreditReportForSubjectByUser>
			</xsl:for-each>
			<xsl:for-each select="/result/subtask-result[(@name='credit-report-with-score-for-subject-by-user') and (@is-requested='true')]//Pdf">
				<CreditReportForSubjectByUser type="0">
					<xsl:copy-of select="."/>
				</CreditReportForSubjectByUser>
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
		</xsl:variable>
		<RESPONSE version="02.00">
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
				<xsl:for-each select="//error[@sub-type and (ancestor::subtask-result/@is-requested = 'true')]|msxsl:node-set($unprocessed-messages)/error">
					<Error>
						<xsl:call-template name="build-message">
							<xsl:with-param name="subtask-id" select="concat(parent::subtask-result/@name, @subtask-id)"/>
							<xsl:with-param name="lang" select="$lang"/>
						</xsl:call-template>
					</Error>
				</xsl:for-each>
				<xsl:copy-of select="/result/subtask-result[@name='credit-report-for-user']/RESPONSE/BODY/Error"/>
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
</xsl:stylesheet>
