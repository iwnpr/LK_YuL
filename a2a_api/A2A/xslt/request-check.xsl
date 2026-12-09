<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:msxsl="urn:schemas-microsoft-com:xslt" xmlns:cs="cs" exclude-result-prefixes="msxsl cs">
	<xsl:output method="xml" indent="yes" encoding="utf-8" omit-xml-declaration="no"/>

	<xsl:template name="checking">

		<xsl:if test="string(REQUEST/@version)='05.00'">

			<xsl:variable name="credit-r">
				<xsl:value-of select="string(REQUEST/BODY/RequestAttributes/ResponseCapabilities/@CreditReportDetalization)"/>
			</xsl:variable>
			<xsl:variable name="consent-exists">
        <xsl:if test="REQUEST/BODY/RequestAttributes/Consent">
          <xsl:value-of select="'1'"/>
        </xsl:if>
			</xsl:variable>

			<!--проверка указания даты рождения-->
			<xsl:if test ="$credit-r != '3' and (REQUEST/BODY/NaturalPersonSubject) and not(REQUEST/BODY/NaturalPersonSubject/@BirthDate)">
				<result>
					<xsl:value-of select="'Дата рождения субъекта-ФЛ должна быть указана'"/>
				</result>
			</xsl:if>
			
			<xsl:if test="($credit-r = '0' or $credit-r = '1' or $credit-r = '2')">
				<!-- проверка реквизитов ЮЛ для случая запроса ЮЛ-->
				<!--<xsl:if test ="not(REQUEST/HEADER/UserNaturalPerson)">
					<xsl:if test ="not(REQUEST/HEADER/UserDescription/@UserPSRN) and not(REQUEST/HEADER/UserDescription/@UserRN)">
						<result>
							<xsl:value-of select="'ОГРН или Регистрационный номер Клиента (пользователя) должен быть указан'"/>
						</result>
					</xsl:if>
					<xsl:if test ="not(REQUEST/HEADER/UserDescription/@UserITN) and not(REQUEST/HEADER/UserDescription/@UserTN)">
						<result>
							<xsl:value-of select="'ИНН Клиента (пользователя) должен быть указан'"/>
						</result>
					</xsl:if>
				</xsl:if>-->

				<!--проверка указания даты запроса-->
				<!--<xsl:if test ="$credit-r != '3' and not(REQUEST/HEADER/RequestDate)">
					<result>
						<xsl:value-of select="'Дата запроса должна быть указана'"/>
					</result>
				</xsl:if>-->

				<!--проверка наличия самого блока Consent для всех случаев, когда $credit-r!=3 -->
				<xsl:if test ="($credit-r='-1' or $credit-r='-100' or $credit-r='-101')">
					<xsl:if test ="not(REQUEST/BODY/RequestAttributes/Consent)">
						<result>
							<xsl:value-of select="'Блок Информация о согласии субъекта (Consent) должен быть указан'"/>
						</result>
					</xsl:if>
				</xsl:if>

				<xsl:if test="$consent-exists=''">
					<result>
						<xsl:value-of select="'Запрошенный КО не может быть предоставлен без согласия субъекта КИ'"/>
					</result>
				</xsl:if>

				<xsl:if test="REQUEST/BODY/RequestAttributes/RequestPurpose/@type = '99'">
					<xsl:if test="REQUEST/BODY/RequestAttributes/RequestPurpose = ''">
						<result>
							<xsl:value-of select="'Для кода цели запроса 99 необходимо указать иную цели запроса в теге RequestPurpose'"/>
						</result>
					</xsl:if>
				</xsl:if>

				<xsl:if test="string(REQUEST/BODY/RequestAttributes/Consent/@RequestorResponsibility) = 'false'">
					<result>
						<xsl:value-of select="'Запрашивающий обязан быть ознакомлен с административной ответственностью, устанавливаемой статьями 5.53 и 14.29 КоАП'"/>
					</result>
				</xsl:if>

				<xsl:if test="$consent-exists = '1' and REQUEST/BODY/RequestAttributes/Consent/@Purpose = ''">
					<result>
						<xsl:value-of select="'Цель (цели) выдачи согласия обязательно указывать в случае наличия согласия'"/>
					</result>
				</xsl:if>

				<xsl:if test="$consent-exists = '1' and REQUEST/BODY/RequestAttributes/Consent/@Purpose = '99' and (REQUEST/BODY/RequestAttributes/Consent/@OtherPurposeAsText = '' or not(REQUEST/BODY/RequestAttributes/Consent/@OtherPurposeAsText))">
					<result>
						<xsl:value-of select="'Иная цель (цели) выдачи согласия обязательно указывать в случае согласия типа 99 - иное'"/>
					</result>
				</xsl:if>

				<xsl:if test="$consent-exists = '1' and (REQUEST/BODY/RequestAttributes/Consent/@IssueDate = '' or not(REQUEST/BODY/RequestAttributes/Consent/@IssueDate))">
					<result>
						<xsl:value-of select="'Дата выдачи согласия обязательна в случае наличия согласия'"/>
					</result>
				</xsl:if>

				<xsl:if test="$consent-exists = '1' and (REQUEST/BODY/RequestAttributes/Consent/@ConsentExpiration = '' or not(REQUEST/BODY/RequestAttributes/Consent/@ConsentExpiration))">
					<result>
						<xsl:value-of select="'Срок действия согласия обязателен в случае наличия согласия'"/>
					</result>
				</xsl:if>

				<xsl:if test="$consent-exists = '1' and (REQUEST/BODY/RequestAttributes/Consent/@ConsentEForm = '' or not(REQUEST/BODY/RequestAttributes/Consent/@ConsentEForm))">
					<result>
						<xsl:value-of select="'Признак получения согласия субъекта в электронной форме обязателен в случае наличия согласия (может быть true или false)'"/>
					</result>
				</xsl:if>

				<xsl:if test="$consent-exists = '1' and (REQUEST/BODY/RequestAttributes/Consent/@ConsentEForm = 'true') and (REQUEST/BODY/RequestAttributes/Consent/@HashCode = '' or not(REQUEST/BODY/RequestAttributes/Consent/@HashCode))">
					<result>
						<xsl:value-of select="'Хэш-код согласия субъекта, полученный пользователем кредитной истории, обязателен в случае наличия согласия в электронной форме'"/>
					</result>
				</xsl:if>

				<!--если срок согласия шесть месяцев и на текущую дату уже истек пока что проблема с датами с разными годами-->
				<!--<xsl:if test="$consent-exists = '1' and REQUEST/BODY/RequestAttributes/Consent/@ConsentExpiration = '1' and (concat(substring(REQUEST/BODY/RequestAttributes/Consent/@IssueDate, 7, 4), substring(REQUEST/BODY/RequestAttributes/Consent/@IssueDate, 4, 2), substring(REQUEST/BODY/RequestAttributes/Consent/@IssueDate, 1, 2)) + 600 - concat(substring(REQUEST/@curr-date, 7, 4), substring(REQUEST/@curr-date, 4, 2), substring(REQUEST/@curr-date, 1, 2))) &lt; 0">
          <result>
            -->
				<!--<xsl:value-of select="'Срок действия согласия истек'"/>-->
				<!--
          <xsl:value-of select="(concat(substring(REQUEST/BODY/RequestAttributes/Consent/@IssueDate, 7, 4), substring(REQUEST/BODY/RequestAttributes/Consent/@IssueDate, 4, 2), substring(REQUEST/BODY/RequestAttributes/Consent/@IssueDate, 1, 2)) + 600 - concat(substring(REQUEST/@curr-date, 7, 4), substring(REQUEST/@curr-date, 4, 2), substring(REQUEST/@curr-date, 1, 2)))"/>
          </result>
        </xsl:if>-->

				<!--если срок согласия один год и на текущую дату уже истек-->
				<!--
        <xsl:if test="$consent-exists = '1' and REQUEST/BODY/RequestAttributes/Consent/@ConsentExpiration = '2' and (concat(substring(REQUEST/BODY/RequestAttributes/Consent/@IssueDate, 7, 4), substring(REQUEST/BODY/RequestAttributes/Consent/@IssueDate, 4, 2), substring(REQUEST/BODY/RequestAttributes/Consent/@IssueDate, 1, 2)) + 1200 - concat(substring(REQUEST/@curr-date, 7, 4), substring(REQUEST/@curr-date, 4, 2), substring(REQUEST/@curr-date, 1, 2))) &lt; 0">
          <result>
            <xsl:value-of select="(concat(substring(REQUEST/BODY/RequestAttributes/Consent/@IssueDate, 7, 4), substring(REQUEST/BODY/RequestAttributes/Consent/@IssueDate, 4, 2), substring(REQUEST/BODY/RequestAttributes/Consent/@IssueDate, 1, 2)) + 1200 - concat(substring(REQUEST/@curr-date, 7, 4), substring(REQUEST/@curr-date, 4, 2), substring(REQUEST/@curr-date, 1, 2)))"/>
          </result>
        </xsl:if>-->

			</xsl:if>

		</xsl:if>

		<xsl:if test="string(REQUEST/@version)='03.00'">

			<xsl:variable name="credit-r">
				<xsl:value-of select="string(REQUEST/BODY/RequestAttributes/ResponseCapabilities/@CreditReportDetalization)"/>
			</xsl:variable>
			<xsl:variable name="ext-credit-r">
				<xsl:value-of select="string(REQUEST/BODY/RequestAttributes/ResponseCapabilities/@getExternalCreditReport)"/>
			</xsl:variable>
			<xsl:variable name="r-type">
				<xsl:value-of select="string(REQUEST/BODY/RequestAttributes/Consent/@type)"/>
			</xsl:variable>
			<xsl:variable name="r-purpose">
				<xsl:value-of select="string(REQUEST/BODY/RequestAttributes/RequestPurpose/@type)"/>
			</xsl:variable>
			<xsl:variable name="months-as-number">
				<!--Это число = 6 месяцев -->
				<xsl:value-of select="'600'"/>
			</xsl:variable>

			<!--проверка наличия самого блока Consent для всех случаев, когда $credit-r!=3 & $r-purpose!='3'-->
			<xsl:if test ="($credit-r='0' or $credit-r='1' or $credit-r='-1' or $credit-r='-100' or $credit-r='-101') and $r-purpose!='3'">
				<xsl:if test ="not(REQUEST/BODY/RequestAttributes/Consent)">
					<result>
						<xsl:value-of select="'Блок Информация о согласии субъекта (Consent) должен быть указан'"/>
					</result>
				</xsl:if>
			</xsl:if>

			<!--проверки указания дат выдачи и окончания действия согласия, если согласие есть, для CreditReportDetalization = 0, 1-->
			<xsl:if test="$r-type = '1' and ($credit-r = '0' or $credit-r = '1')">
				<xsl:choose>
					<xsl:when test="not(REQUEST/BODY/RequestAttributes/Consent/@IssueDate)">
						<result>
							<xsl:value-of select="'Дата выдачи согласия Consent/@IssueDate является обязательной в случае наличия согласия'"/>
						</result>
					</xsl:when>
					<xsl:otherwise>
						<xsl:if test="concat(substring(REQUEST/BODY/RequestAttributes/Consent/@IssueDate, 7, 4), substring(REQUEST/BODY/RequestAttributes/Consent/@IssueDate, 4, 2),substring(REQUEST/BODY/RequestAttributes/Consent/@IssueDate, 1, 2)) &gt; concat(substring(REQUEST/@curr-date, 7, 4), substring(REQUEST/@curr-date, 4, 2),substring(REQUEST/@curr-date, 1, 2))">
							<result>
								<xsl:value-of select="'Дата выдачи согласия Consent/@IssueDate не может быть в будущем'"/>
							</result>
						</xsl:if>
					</xsl:otherwise>
				</xsl:choose>
				<xsl:choose>
					<xsl:when test="not(REQUEST/BODY/RequestAttributes/Consent/@ExpiryDate)">
						<result>
							<xsl:value-of select="'Дата окончания действия согласия Consent/@ExpiryDate является обязательной в случае наличия согласия'"/>
						</result>
					</xsl:when>
					<xsl:otherwise>
						<xsl:if test="concat(substring(REQUEST/BODY/RequestAttributes/Consent/@ExpiryDate, 7, 4), substring(REQUEST/BODY/RequestAttributes/Consent/@ExpiryDate, 4, 2),substring(REQUEST/BODY/RequestAttributes/Consent/@ExpiryDate, 1, 2)) &lt; concat(substring(REQUEST/@curr-date, 7, 4), substring(REQUEST/@curr-date, 4, 2),substring(REQUEST/@curr-date, 1, 2))">
							<result>
								<xsl:value-of select="'Дата окончания действия согласия Consent/@ExpiryDate не может быть в прошлом'"/>
							</result>
						</xsl:if>
					</xsl:otherwise>
				</xsl:choose>
			</xsl:if>

			<xsl:if test="$r-type = '1'">
				<xsl:if test="$r-purpose = '0' and ($credit-r = '-1' or $credit-r = '-100' or $credit-r = '-101')">
					<result>
						<xsl:value-of select="'Несоответствие цели запроса (заключение и исполнение кредитного договора) и запрашиваемого типа кредитного отчета: CreditReportDetalization указывает на выдачу КО для субъекта'"/>
					</result>
				</xsl:if>
				<xsl:if test="($r-purpose = '1' or $r-purpose = '2' or $r-purpose = '10') and ($credit-r = '-1' or $credit-r = '-100' or $credit-r = '-101')">
					<result>
						<xsl:value-of select="'Несоответствие цели запроса и запрашиваемого типа кредитного отчета: CreditReportDetalization указывает на выдачу КО для субъекта, цель запроса отлична от выдачи КО для субъекта'"/>
					</result>
				</xsl:if>
				<xsl:if test="$r-purpose = '3' and (($credit-r = '0' or $credit-r = '1' or $credit-r = '2' or $credit-r = '3') and $ext-credit-r = '0')">
					<result>
						<xsl:value-of select="'Несоответствие цели запроса и запрашиваемого типа КО: CreditReportDetalization/getExternalCreditReport не указывает на выдачу КО для субъекта, цель запроса - выдача КО для субъекта'"/>
					</result>
				</xsl:if>
				<xsl:if test="($r-purpose = '1' or $r-purpose = '2' or $r-purpose = '10') and ($credit-r = '0' or $credit-r = '1')">
					<xsl:if test="concat(substring(REQUEST/BODY/RequestAttributes/Consent/@ExpiryDate, 7, 4), substring(REQUEST/BODY/RequestAttributes/Consent/@ExpiryDate, 4, 2),substring(REQUEST/BODY/RequestAttributes/Consent/@ExpiryDate, 1, 2)) - concat(substring(REQUEST/BODY/RequestAttributes/Consent/@IssueDate, 7, 4), substring(REQUEST/BODY/RequestAttributes/Consent/@IssueDate, 4, 2),substring(REQUEST/BODY/RequestAttributes/Consent/@IssueDate, 1, 2))  &gt; $months-as-number">
						<result>
							<xsl:value-of select="'Длительность указанного согласия Consent больше шести месяцев'"/>
						</result>
					</xsl:if>
				</xsl:if>
			</xsl:if>

			<xsl:if test="$r-type = '0' or $r-type = ''">
				<xsl:if test="$r-purpose = '0' and ($credit-r = '0' or $credit-r = '1')">
					<result>
						<xsl:value-of select="'Запрошенный КО не может быть предоставлен без согласия субъекта КИ'"/>
					</result>
				</xsl:if>
				<xsl:if test="$r-purpose = '0' and ($credit-r = '-1' or $credit-r = '-100' or $credit-r = '-101')">
					<result>
						<xsl:value-of select="'Несоответствие цели запроса и запрашиваемого типа кредитного отчета: CreditReportDetalization указывает на выдачу КО для субъекта, цель запроса отлична от выдачи КО для субъекта'"/>
					</result>
				</xsl:if>
				<xsl:if test="($r-purpose = '1' or $r-purpose = '2' or $r-purpose = '10') and ($credit-r = '0' or $credit-r = '1' or $credit-r = '2')">
					<result>
						<xsl:value-of select="'Запрошенный КО не может быть предоставлен без согласия субъекта КИ'"/>
					</result>
				</xsl:if>
				<xsl:if test="($r-purpose = '1' or $r-purpose = '2' or $r-purpose = '10') and ($credit-r = '-1' or $credit-r = '-100' or $credit-r = '-101')">
					<result>
						<xsl:value-of select="'Несоответствие цели запроса и запрашиваемого типа кредитного отчета: CreditReportDetalization указывает на выдачу КО для субъекта, цель запроса отлична от выдачи КО для субъекта'"/>
					</result>
				</xsl:if>
				<xsl:if test="$r-purpose = '3' and (($credit-r = '0' or $credit-r = '1' or $credit-r = '2' or $credit-r = '3') and $ext-credit-r = '0')">
					<result>
						<xsl:value-of select="'Несоответствие цели запроса и запрашиваемого типа КО: CreditReportDetalization/getExternalCreditReport не указывает на выдачу КО для субъекта, цель запроса - выдача КО для субъекта'"/>
					</result>
				</xsl:if>
			</xsl:if>

			<xsl:if test="$r-type != '0' and $r-type != '1' and (REQUEST/BODY/RequestAttributes/Consent)">
				<result>
					<xsl:value-of select="'Значение для атрибута Consent/@type не соответствует справочнику'"/>
				</result>
			</xsl:if>

			<!--запрашивающий ознакомлен с административной ответственностью-->
			<xsl:if test="$credit-r != '3'">
				<xsl:if test="string(REQUEST/BODY/RequestAttributes/Consent/@RequestorResponsibility) = 'false'">
					<result>
						<xsl:value-of select="'Запрашивающий обязан быть ознакомлен с административной ответственностью, устанавливаемой статьями 5.53 и 14.29 КоАП'"/>
					</result>
				</xsl:if>
			</xsl:if>

			<xsl:if test="$r-purpose='10'">
				<xsl:if test="string(REQUEST/BODY/RequestAttributes/RequestPurpose) = ''">
					<result>
						<xsl:value-of select="'Указание цели запроса RequestPurpose для типа запроса Иная цель обязательно'"/>
					</result>
				</xsl:if>
			</xsl:if>

		</xsl:if>

	</xsl:template>

	<xsl:template match="/">
		<xsl:variable name="errors">
			<xsl:call-template name="checking">
			</xsl:call-template>
		</xsl:variable>

		<xsl:if test="$errors = 'null' or $errors = ''">
			<result>
				<xsl:value-of select="'ok'"/>
			</result>
		</xsl:if>

		<xsl:if test="$errors != 'null' or $errors != ''">
			<xsl:copy-of select="msxsl:node-set($errors)/result[1]"/>
		</xsl:if>

	</xsl:template>

</xsl:stylesheet>
