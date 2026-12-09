<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="msxsl"
>
  <xsl:output method="xml" indent="yes"/>

  <xsl:template name="convert-ch-to-old-format">
    <!-- <RESPONSE version="05.00"> -->

    <!-- <xsl:copy-of select="RESPONSE/HEADER"/> -->

    <!-- <BODY> -->
    <xsl:if test="/result/subtask-result/package/bureau-credit-report">
      <ReportOld>
        <TitlePart>
          <xsl:if test="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/TitlePart/NaturalPersonSubject">
            <NaturalPersonSubject>

              <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/TitlePart/NaturalPersonSubject/Title">
                <Title>
                  <xsl:copy-of select="@*[name()!='DateOfDocWChangedName']"/>
                </Title>
              </xsl:for-each>

              <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/TitlePart/NaturalPersonSubject/PersonalInformation">
                <PersonalInformation>
                  <xsl:copy-of select="@*[name()!='ForeignTaxpayerNumber' and name()!='PSRN' and name()!='ForeignRegNumber' and name()!='BirthCountryCode']"/>
                </PersonalInformation>
              </xsl:for-each>

              <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/TitlePart/NaturalPersonSubject/IdentificationDocument">
                <IdentificationDocument>
                  <xsl:attribute name="DocTypeID">
                    <xsl:choose>
                      <xsl:when test="@DocTypeID = '21'">
                        <xsl:value-of select ="'1'"/>
                      </xsl:when>
                      <xsl:when test="@DocTypeID = '22.1' or @DocTypeID = '22.2' or @DocTypeID = '22.3' or @DocTypeID = '22.3' or @DocTypeID = '28' or @DocTypeID = '38' or @DocTypeID = '999'">
                        <xsl:value-of select="'14'"/>
                      </xsl:when>
                      <xsl:when test="@DocTypeID = '23'">
                        <xsl:value-of select="'5'"/>
                      </xsl:when>
                      <xsl:when test="@DocTypeID = '24'">
                        <xsl:value-of select="'3'"/>
                      </xsl:when>
                      <xsl:when test="@DocTypeID = '25'">
                        <xsl:value-of select="'4'"/>
                      </xsl:when>
                      <xsl:when test="@DocTypeID = '26'">
                        <xsl:value-of select="'13'"/>
                      </xsl:when>
                      <xsl:when test="@DocTypeID = '27'">
                        <xsl:value-of select="'2'"/>
                      </xsl:when>
                      <xsl:when test="@DocTypeID = '31'">
                        <xsl:value-of select="'6'"/>
                      </xsl:when>
                      <xsl:when test="@DocTypeID = '32'">
                        <xsl:value-of select="'7'"/>
                      </xsl:when>
                      <xsl:when test="@DocTypeID = '35'">
                        <xsl:value-of select="'10'"/>
                      </xsl:when>
                      <xsl:when test="@DocTypeID = '37'">
                        <xsl:value-of select="'12'"/>
                      </xsl:when>
                    </xsl:choose>
                  </xsl:attribute>
                  <xsl:copy-of select="@*[name()!='DocTypeID' and 'DocEndDate' and name()!='DocCountryCode' and name()!='DocOtherCountryName']"/>
                </IdentificationDocument>
              </xsl:for-each>

              <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/ReportOld/TitlePart/NaturalPersonSubject">
                <xsl:copy-of select="./*"></xsl:copy-of>
              </xsl:for-each>

            </NaturalPersonSubject>
          </xsl:if>

          <xsl:if test="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/TitlePart/LegalPersonSubject">
            <LegalPersonSubject>
              <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/TitlePart/LegalPersonSubject/Title">
                <Title>
                  <xsl:copy-of select="@*"/>
                  <xsl:copy-of select="Name"/>
                  <xsl:copy-of select="IndividualTaxpayerNumber"/>
                  <xsl:copy-of select="PrimaryStateRegistrationNumber"/>
                  <xsl:copy-of select="ForeignID"/>
                </Title>
              </xsl:for-each>
              <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/TitlePart/LegalPersonSubject/RestructuredTitle">
                <RestructuredTitle>
                  <xsl:copy-of select="@*"/>
                  <xsl:copy-of select="Name"/>
                  <xsl:copy-of select="IndividualTaxpayerNumber"/>
                  <xsl:copy-of select="PrimaryStateRegistrationNumber"/>
                  <xsl:copy-of select="ForeignID"/>
                </RestructuredTitle>
              </xsl:for-each>
              <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/TitlePart/LegalPersonSubject/AddressInfo">
                <xsl:call-template name="form-address" />
              </xsl:for-each>
              <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/TitlePart/LegalPersonSubject/AddressOld">
                <Address>
                  <xsl:copy-of select="@*|node()"/>
                </Address>
              </xsl:for-each>
              <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/TitlePart/LegalPersonSubject/Phone">
                <Phone>
                  <xsl:copy-of select="@*|node()"/>
                </Phone>
              </xsl:for-each>

              <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/ReportOld/TitlePart/LegalPersonSubject">
                <xsl:copy-of select="./*"></xsl:copy-of>
              </xsl:for-each>

            </LegalPersonSubject>
          </xsl:if>

        </TitlePart>

        <MainPart>
          <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/MainPart/AddressInfo">
            <xsl:call-template name="form-address" />
          </xsl:for-each>
          <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/MainPart/AddressOld">
            <Address>
              <xsl:copy-of select="@*|node()"/>
            </Address>
          </xsl:for-each>
          <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/MainPart/IndividualEntrepreneur">
            <IndividualEntrepreneur>
              <xsl:copy-of select="@*[name()!='ForeignRegNumber']"/>
            </IndividualEntrepreneur>
          </xsl:for-each>
          <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/MainPart/Incapacity">
            <Incapacity>
              <xsl:copy-of select="@*|node()"/>
            </Incapacity>
          </xsl:for-each>
          <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/MainPart/Bankruptcy">
            <Bankruptcy>
              <!--сначала добавляем атрибуты (поэтому разбор не по порядку) - иначе ошибка xslt-->
              <xsl:attribute name="Status">
                <xsl:choose>
                  <xsl:when test="@StageCode = '1' or @StageCode = '2' or @StageCode = '3' or @StageCode = '4' or @StageCode = '6' or @StageCode = '8' or @StageCode = '11' or @StageCode = '12' or @StageCode = '13'">
                    <xsl:value-of select="1"/>
                  </xsl:when>
                  <xsl:when test="@StageCode = '7' or @StageCode = '9'">
                    <xsl:value-of select="2"/>
                  </xsl:when>
                  <xsl:when test="@StageCode = '10'">
                    <xsl:value-of select="3"/>
                  </xsl:when>
                  <xsl:when test="@StageCode = '5' or @StageCode = '14'">
                    <xsl:value-of select="10"/>
                  </xsl:when>
                </xsl:choose>
              </xsl:attribute>
              <xsl:if test="@ActualityDate">
                <xsl:attribute name="ActualityDate">
                  <xsl:value-of select="@ActualityDate"/>
                </xsl:attribute>
              </xsl:if>
              <xsl:if test="@CreationDate">
                <xsl:attribute name="CreationDate">
                  <xsl:value-of select="@CreationDate"/>
                </xsl:attribute>
              </xsl:if>
              <xsl:if test="@OwnerID">
                <xsl:attribute name="OwnerID">
                  <xsl:value-of select="@OwnerID"/>
                </xsl:attribute>
              </xsl:if>
              <xsl:if test="@CaseDate">
                <EFRSBData>
                  <xsl:attribute name="Date">
                    <xsl:value-of select="@CaseDate"/>
                  </xsl:attribute>
                </EFRSBData>
              </xsl:if>
              <!--в случае неправомерных действий эти данные некуда добавить в старый формат-->
            </Bankruptcy>
          </xsl:for-each>
          <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/MainPart/BankruptcyOld">
            <Bankruptcy>
              <xsl:copy-of select="@*|node()"/>
            </Bankruptcy>
          </xsl:for-each>
          <!--CompletionOfSettlements, CreditRating, CreditScore отсутствуют в старом формате-->

          <xsl:variable name="all-new-contr">
            <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/MainPart/CreditContractRecord">
              <!--сначала только кредитные договоры - только заемщик. вся логика построена на том, что порядок следования тегов - самая актуальная запись первая, ниже менее актуальные. От Натальи А: ORDER BY credit_info_date DESC -->
              <xsl:if test="CreditDeal[1]/@ParticipationCode = '1'">
                <CreditContractRecord>
                  <xsl:for-each select="CreditDeal">
                    <xsl:variable name="position-of-credit-deal">
                      <xsl:value-of select="position()"/>
                    </xsl:variable>
                    <ContractData>
                      <xsl:attribute name="CreditContractUID">
                        <xsl:value-of select="../@CreditContractUID"/>
                      </xsl:attribute>
                      <xsl:attribute name="RelationID">
                        <xsl:value-of select="'1'"/>
                      </xsl:attribute>
                      <xsl:attribute name="ContractTotal">
                        <xsl:value-of select="../CreditSum[position() = $position-of-credit-deal]/@ContractTotal"/>
                      </xsl:attribute>
                      <xsl:attribute name="ContractTotalAmount">
                        <xsl:value-of select="../CreditTotalSum[position() = $position-of-credit-deal]/@ContractTotalPercents"/>
                      </xsl:attribute>
                      <xsl:attribute name="OpenDate">
                        <xsl:value-of select="@OpenDate"/>
                      </xsl:attribute>
                      <xsl:attribute name="EstimatedCloseDate">
                        <xsl:value-of select="@EstimatedCloseDate"/>
                      </xsl:attribute>
                      <xsl:attribute name="CurrencyID">
                        <!--указаны только эти валюты, так как иных нет в БД-->
                        <xsl:choose>
                          <xsl:when test="../CreditSum[position() = $position-of-credit-deal]/@Currency = 'RUR'">
                            <xsl:value-of select="'810'"/>
                          </xsl:when>
                          <xsl:when test="../CreditSum[position() = $position-of-credit-deal]/@Currency = 'RUB'">
                            <xsl:value-of select="'643'"/>
                          </xsl:when>
                          <xsl:when test="../CreditSum[position() = $position-of-credit-deal]/@Currency = 'USD'">
                            <xsl:value-of select="'840'"/>
                          </xsl:when>
                          <xsl:when test="../CreditSum[position() = $position-of-credit-deal]/@Currency = 'EUR'">
                            <xsl:value-of select="'978'"/>
                          </xsl:when>
                        </xsl:choose>
                      </xsl:attribute>
                      <xsl:attribute name="CurrencyCaption">
                        <xsl:value-of select="../CreditSum[position() = $position-of-credit-deal]/@Currency"/>
                      </xsl:attribute>
                      <xsl:if test="@CreditTypeCode or @PaymentCard='1'">
                        <xsl:attribute name="TypeID">
                          <xsl:choose>
                            <xsl:when test="@PaymentCard = '1'">
                              <xsl:value-of select="'7'"/>
                            </xsl:when>
                            <xsl:when test="@CreditTypeCode = '1'">
                              <xsl:value-of select="'9'"/>
                            </xsl:when>
                            <xsl:when test="@CreditTypeCode = '2'">
                              <xsl:value-of select="'6'"/>
                            </xsl:when>
                            <xsl:when test="@CreditTypeCode = '3'">
                              <xsl:value-of select="'100'"/>
                            </xsl:when>
                            <xsl:when test="@CreditTypeCode = '4' or @CreditTypeCode = '5' or @CreditTypeCode = '6'">
                              <xsl:value-of select="'16'"/>
                            </xsl:when>
                            <xsl:when test="@CreditTypeCode = '7' or @CreditTypeCode = '8' or @CreditTypeCode = '99'">
                              <xsl:value-of select="'50'"/>
                            </xsl:when>
                          </xsl:choose>
                        </xsl:attribute>
                      </xsl:if>
                      <xsl:attribute name="StateID">
                        <xsl:choose>
                          <xsl:when test="../ObligationTerm/@TerminationReasonCode = '4'">
                            <xsl:value-of select="'12'"/>
                          </xsl:when>
                          <xsl:when test="../ObligationTerm/@TerminationDate">
                            <xsl:value-of select="'13'"/>
                          </xsl:when>
                          <xsl:otherwise>
                            <xsl:value-of select="'0'"/>
                          </xsl:otherwise>
                        </xsl:choose>
                      </xsl:attribute>
                      <xsl:if test="../ObligationTerm/@TerminationDate">
                        <xsl:attribute name="RealCloseDate">
                          <xsl:value-of select="../ObligationTerm/@TerminationDate"/>
                        </xsl:attribute>
                      </xsl:if>
                      <xsl:if test="../CreditContractChange/@ChangeCode = '2' or ../CreditContractChange/@ChangeCode = '3'">
                        <xsl:attribute name="Changes">
                          <xsl:choose>
                            <xsl:when test="../CreditContractChange/@ChangeCode = '2'">
                              <xsl:choose>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '1'">
                                  <xsl:value-of select="'Урегулирование проблемной задолженности, безработный'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '2'">
                                  <xsl:value-of select="'Урегулирование проблемной задолженности, инвалидность I группы'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '3'">
                                  <xsl:value-of select="'Урегулирование проблемной задолженности, инвалидность II группы'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '4'">
                                  <xsl:value-of select="'Урегулирование проблемной задолженности, нетрудоспособность более 2 месяцев подряд'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '5'">
                                  <xsl:value-of select="'Урегулирование проблемной задолженности, снижение среднемесячного дохода более чем на 30 процентов и превышение платежей более чем на 50 процентов от среднемесячного дохода'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '6'">
                                  <xsl:value-of select="'Урегулирование проблемной задолженности, увеличение количества лиц на иждивении, под опекой или попечительством со снижением среднемесячного дохода'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '7'">
                                  <xsl:value-of select="'Урегулирование проблемной задолженности, чрезвычайное и непредотвратимое обстоятельство, непреодолимая сила'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '8'">
                                  <xsl:value-of select="'Урегулирование проблемной задолженности, призыв на военную службу, военные сборы'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '99'">
                                  <xsl:value-of select="'Урегулирование проблемной задолженности, иная причина '"/>
                                </xsl:when>
                              </xsl:choose>
                            </xsl:when>
                            <xsl:when test="../CreditContractChange/@ChangeCode = '3'">
                              <xsl:choose>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '1'">
                                  <xsl:value-of select="'Прочие изменения, изменения валюты договора'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '2'">
                                  <xsl:value-of select="'Прочие изменения, увеличение расходного лимита'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '3'">
                                  <xsl:value-of select="'Прочие изменения, уменьшение расходного лимита'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '4'">
                                  <xsl:value-of select="'Прочие изменения, льготная процентная ставка'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '5'">
                                  <xsl:value-of select="'Прочие изменения, пониженная процентная ставка при заключении договора страхования'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '6'">
                                  <xsl:value-of select="'Прочие изменения, субсидированная процентная ставка'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '7'">
                                  <xsl:value-of select="'Прочие изменения, увеличение процентной ставки'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '8'">
                                  <xsl:value-of select="'Прочие изменения, уменьшение процентной ставки'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '9'">
                                  <xsl:value-of select="'Прочие изменения, принято решение о неначислении процентов'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '10'">
                                  <xsl:value-of select="'Прочие изменения, уменьшение срока'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '11'">
                                  <xsl:value-of select="'Прочие изменения, увеличение срока'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '12'">
                                  <xsl:value-of select="'Прочие изменения, изменение периодичности оплатыы'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '13'">
                                  <xsl:value-of select="'Прочие изменения, изменение даты платежа по основному долгу'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '14'">
                                  <xsl:value-of select="'Прочие изменения, изменение даты платежа по процентам'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '15'">
                                  <xsl:value-of select="'Прочие изменения, отсрочка платежа'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '16'">
                                  <xsl:value-of select="'Прочие изменения, приостановление обязанности вносить платежи'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '17'">
                                  <xsl:value-of select="'Прочие изменения, временное снижение размера платежей'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '18'">
                                  <xsl:value-of select="'Прочие изменения, замена обеспечения'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '19'">
                                  <xsl:value-of select="'Прочие изменения, прощение штрафов'"/>
                                </xsl:when>
                                <xsl:when test="../CreditContractChange/@SpecialChangeCode = '99'">
                                  <xsl:value-of select="'Прочие изменения, иные изменения договора'"/>
                                </xsl:when>
                              </xsl:choose>
                            </xsl:when>
                          </xsl:choose>
                        </xsl:attribute>
                        <xsl:attribute name="ChangesDate">
                          <xsl:value-of select="../CreditContractChange/@ChangesDate"/>
                        </xsl:attribute>
                        <xsl:attribute name="ChangesId">
                          <xsl:choose>
                            <xsl:when test="../CreditContractChange/@SpecialChangeCode = '99'">
                              <xsl:value-of select="'10'"/>
                            </xsl:when>
                            <xsl:otherwise>
                              <xsl:value-of select="'1'"/>
                            </xsl:otherwise>
                          </xsl:choose>
                        </xsl:attribute>
                      </xsl:if>
                      <xsl:if test="../@LastUpdateInfoDate">
                        <xsl:attribute name="LastUpdatedDate">
                          <xsl:value-of select="../@LastUpdateInfoDate"/>
                        </xsl:attribute>
                      </xsl:if>
                      <xsl:attribute name="ActualityDate">
                        <xsl:value-of select="@ActualityDate"/>
                      </xsl:attribute>
                      <xsl:attribute name="OwnerID">
                        <xsl:value-of select="../@OwnerID"/>
                      </xsl:attribute>
                    </ContractData>
                  </xsl:for-each>
                  <xsl:if test="Pledge">
                    <xsl:for-each select="Pledge">
                      <PledgeContract>
                        <xsl:attribute name="ActualityDate">
                          <xsl:value-of select="@ActualityDate"/>
                        </xsl:attribute>
                        <PledgeData>
                          <PledgeSubject>
                            <xsl:attribute name="id">
                              <xsl:if test="contains(@PledgeSubjectCode, '1.')">
                                <xsl:value-of select="'0'"/>
                              </xsl:if>
                              <xsl:if test="contains(@PledgeSubjectCode, '2.') or contains(@PledgeSubjectCode, '4.') or contains(@PledgeSubjectCode, '6.') or contains(@PledgeSubjectCode, '7.')">
                                <xsl:value-of select="'1'"/>
                              </xsl:if>
                              <xsl:if test="contains(@PledgeSubjectCode, '3.') or contains(@PledgeSubjectCode, '5.')">
                                <xsl:value-of select="'2'"/>
                              </xsl:if>
                              <xsl:if test="contains(@PledgeSubjectCode, '8.') or contains(@PledgeSubjectCode, '9.')">
                                <xsl:value-of select="'7'"/>
                              </xsl:if>
                              <xsl:if test="contains(@PledgeSubjectCode, '10.') or contains(@PledgeSubjectCode, '11.') or contains(@PledgeSubjectCode, '12.') or contains(@PledgeSubjectCode, '13.') or contains(@PledgeSubjectCode, '19.') or contains(@PledgeSubjectCode, '20.')">
                                <xsl:value-of select="'10'"/>
                              </xsl:if>
                              <xsl:if test="contains(@PledgeSubjectCode, '14.') or contains(@PledgeSubjectCode, '15.') or contains(@PledgeSubjectCode, '16.') or contains(@PledgeSubjectCode, '17.') or contains(@PledgeSubjectCode, '18.')">
                                <xsl:value-of select="'5'"/>
                              </xsl:if>
                            </xsl:attribute>
                            <PledgeExpirationDate>
                              <xsl:value-of select="@PledgeExpirationDate"/>
                            </PledgeExpirationDate>
                            <PledgeEstimateAmount>
                              <xsl:value-of select="@PledgeEstimateAmount"/>
                            </PledgeEstimateAmount>
                            <PledgeEstimateDate>
                              <xsl:value-of select="@PledgeEstimateDate"/>
                            </PledgeEstimateDate>
                            <PledgeComment>
                              <xsl:if test="@PledgeSubjectId">
                                <xsl:value-of select="'Код предмета залога '"/>
                                <xsl:value-of select="@PledgeSubjectId"/>
                              </xsl:if>
                              <xsl:if test="@PledgeCurrency">
                                <xsl:value-of select="', валюта стоимости предмета залога '"/>
                                <xsl:value-of select="@PledgeCurrency"/>
                              </xsl:if>
                              <!--<xsl:if test="@AnotherEncumbranceOfThePledgeSubject = '1'">
                                <xsl:value-of select="', есть иное обременение этого залога '"/>
                              </xsl:if>-->
                              <xsl:if test="@PledgeSubjectCostType = '1'">
                                <xsl:value-of select="', вид стоимости предмета залога - рыночная '"/>
                              </xsl:if>
                              <xsl:if test="@PledgeSubjectCostType = '2'">
                                <xsl:value-of select="', вид стоимости предмета залога - кадастровая '"/>
                              </xsl:if>
                              <xsl:if test="@PledgeSubjectCostType = '3'">
                                <xsl:value-of select="', вид стоимости предмета залога - ликвидационная '"/>
                              </xsl:if>
                              <xsl:if test="@PledgeSubjectCostType = '4'">
                                <xsl:value-of select="', вид стоимости предмета залога - инвестиционная '"/>
                              </xsl:if>
                              <xsl:if test="@PledgeSubjectCostType = '99'">
                                <xsl:value-of select="', вид стоимости предмета залога - иная '"/>
                              </xsl:if>
                              <xsl:if test="@PledgeTerminationDate">
                                <xsl:value-of select="', дата фактического прекращения залога '"/>
                                <xsl:value-of select="@PledgeTerminationDate"/>
                              </xsl:if>
                              <xsl:if test="@PledgeAllObligationsSum">
                                <xsl:value-of select="', сумма обязательств по всем договорам, исполнение которых обеспечено предметом залога '"/>
                                <xsl:value-of select="@PledgeAllObligationsSum"/>
                              </xsl:if>
                              <xsl:if test="@PledgeContractsNumber">
                                <xsl:value-of select="', количество договоров, исполнение обязательств по которым обеспечено предметом залога '"/>
                                <xsl:value-of select="@PledgeContractsNumber"/>
                              </xsl:if>
                              <xsl:if test="@PledgeTerminationReason = '1'">
                                <xsl:value-of select="', обеспечивающее обязательство прекращено в связи с надлежащим исполнением основного обязательства'"/>
                              </xsl:if>
                              <xsl:if test="@PledgeTerminationReason = '2'">
                                <xsl:value-of select="', обеспечивающее обязательство прекращено в счет погашения требований кредитора по основному обязательству'"/>
                              </xsl:if>
                              <xsl:if test="@PledgeTerminationReason = '3'">
                                <xsl:value-of select="', залог прекращен в связи с гибелью или утратой заложенного имущества'"/>
                              </xsl:if>
                              <xsl:if test="@PledgeTerminationReason = '99'">
                                <xsl:value-of select="', обеспечивающее обязательство прекращено на ином основании'"/>
                              </xsl:if>
                            </PledgeComment>
                          </PledgeSubject>
                        </PledgeData>
                      </PledgeContract>
                    </xsl:for-each>
                  </xsl:if>
                  <xsl:if test="Litigation">
                    <xsl:for-each select="Litigation">
                      <DisputeCourtInfo>
                        <xsl:attribute name="ActualityDate">
                          <xsl:value-of select="@ActualityDate"/>
                        </xsl:attribute>
                        <CourtData>
                          <xsl:if test="@JudgementNumber">
                            <xsl:attribute name="CaseId">
                              <xsl:value-of select="@JudgementNumber"/>
                            </xsl:attribute>
                          </xsl:if>
                          <xsl:if test="@JudgementOperativePart">
                            <xsl:attribute name="Decision">
                              <xsl:value-of select="@JudgementOperativePart"/>
                            </xsl:attribute>
                          </xsl:if>
                          <xsl:if test="@JudgementDate">
                            <CourtDate>
                              <xsl:attribute name="ID">
                                <xsl:value-of select="'0'"/>
                              </xsl:attribute>
                              <xsl:attribute name="Date">
                                <xsl:value-of select="@JudgementDate"/>
                              </xsl:attribute>
                            </CourtDate>
                          </xsl:if>
                        </CourtData>
                      </DisputeCourtInfo>
                    </xsl:for-each>
                  </xsl:if>
                  <xsl:if test="CreditContractChange/@ChangeCode = '1'">
                    <xsl:for-each select="CreditContractChange[@ChangeCode = '1']">
                      <GracePeriodInfo>
                        <xsl:attribute name="ActualityDate">
                          <xsl:value-of select="@ActualityDate"/>
                        </xsl:attribute>
                        <xsl:attribute name="StartDate">
                          <xsl:value-of select="@ChangesStartDate"/>
                        </xsl:attribute>
                        <xsl:attribute name="EndDate">
                          <xsl:choose>
                            <xsl:when test="@ChangesTerminationDate">
                              <xsl:value-of select="@ChangesTerminationDate"/>
                            </xsl:when>
                            <xsl:when test="@ChangesExpirationDate">
                              <xsl:value-of select="@ChangesExpirationDate"/>
                            </xsl:when>
                          </xsl:choose>
                        </xsl:attribute>
                        <xsl:attribute name="Status">
                          <xsl:choose>
                            <xsl:when test="@ChangesTerminationDate">
                              <xsl:value-of select="'2'"/>
                            </xsl:when>
                            <xsl:when test="@ChangesExpirationDate">
                              <xsl:value-of select="'0'"/>
                            </xsl:when>
                          </xsl:choose>
                        </xsl:attribute>
                        <xsl:attribute name="Reason">
                          <xsl:choose>
                            <xsl:when test="@SpecialChangeCode = '1'">
                              <xsl:value-of select="'8'"/>
                            </xsl:when>
                            <xsl:when test="@SpecialChangeCode = '2'">
                              <xsl:value-of select="'6'"/>
                            </xsl:when>
                            <xsl:when test="@SpecialChangeCode = '3'">
                              <xsl:value-of select="'5'"/>
                            </xsl:when>
                            <xsl:when test="@SpecialChangeCode = '4'">
                              <xsl:value-of select="'7'"/>
                            </xsl:when>
                            <xsl:when test="@SpecialChangeCode = '5' or @SpecialChangeCode = '6'">
                              <xsl:value-of select="'10'"/>
                            </xsl:when>
                          </xsl:choose>
                        </xsl:attribute>
                      </GracePeriodInfo>
                    </xsl:for-each>
                  </xsl:if>
                  <!--используем MakingPayment-->
                  <xsl:if test="MakingPayment">
                    <StatementHistory>
                      <xsl:variable name="all-credit-debts">
                        <xsl:for-each select="CreditDebt">
                          <credit-debt>
                            <xsl:copy-of select="@*"/>
                          </credit-debt>
                        </xsl:for-each>
                      </xsl:variable>
                      <xsl:variable name="all-credit-overdue-debts">
                        <xsl:for-each select="CreditOverdueDebt">
                          <credit-overdue-debt>
                            <xsl:copy-of select="@*"/>
                          </credit-overdue-debt>
                        </xsl:for-each>
                      </xsl:variable>
                      <xsl:for-each select="MakingPayment">
                        <xsl:variable name="date-for-event">
                          <xsl:value-of select="@LastPaymentDate"/>
                        </xsl:variable>
                        <xsl:variable name="payment-id">
                          <xsl:value-of select="@PaymentId"/>
                        </xsl:variable>
                        <xsl:variable name="curr-credit-debt">
                          <credit-debt>
                            <xsl:copy-of select="msxsl:node-set($all-credit-debts)/credit-debt[@PaymentId = $payment-id]/@*"/>
                          </credit-debt>
                        </xsl:variable>
                        <xsl:variable name="corresp-credit-debt-id">
                          <xsl:value-of select="msxsl:node-set($curr-credit-debt)/credit-debt/@CreditDebtId"/>
                        </xsl:variable>
                        <Statement>
                          <xsl:attribute name="Date">
                            <xsl:value-of select="$date-for-event"/>
                          </xsl:attribute>
                          <!--ставим только частичное погашение-->
                          <xsl:attribute name="Type">
                            <xsl:value-of select="'0'"/>
                          </xsl:attribute>
                          <!--UtilizationSum - cумма используемых средств - для кредитной линии - непонятно, где в новом формате-->
                          <xsl:if test="@AllPaymentsSumPrincipal and @AllPaymentsSumInterest and @AllPaymentsSumOther">
                            <xsl:attribute name="Balance">
                              <xsl:value-of select="@AllPaymentsSumPrincipal + @AllPaymentsSumInterest + @AllPaymentsSumOther"/>
                            </xsl:attribute>
                          </xsl:if>
                          <xsl:if test="msxsl:node-set($curr-credit-debt)/credit-debt/@DebtSumPrincipal">
                            <xsl:attribute name="OutstandingPrincipleAmount">
                              <xsl:value-of select="msxsl:node-set($curr-credit-debt)/credit-debt/@DebtSumPrincipal"/>
                            </xsl:attribute>
                          </xsl:if>
                          <!--здесь берем первый, т.к. порядок следования тегов - самая актуальная запись первая-->
                          <xsl:if test="../PaymentConditions[1]/@NextPrincipalPaymentSum and ../PaymentConditions[1]/@NextInterestPaymentSum">
                            <xsl:attribute name="NextPayment">
                              <xsl:value-of select="../PaymentConditions[1]/@NextPrincipalPaymentSum + ../PaymentConditions[1]/@NextInterestPaymentSum"/>
                            </xsl:attribute>
                          </xsl:if>
                          <xsl:if test="@LastPaymentSum">
                            <xsl:attribute name="Amount">
                              <xsl:value-of select="@LastPaymentSum"/>
                            </xsl:attribute>
                          </xsl:if>
                          <xsl:attribute name="OverdueAmount">
                            <xsl:value-of select="msxsl:node-set($all-credit-overdue-debts)/credit-overdue-debt[@CreditDebtId = $corresp-credit-debt-id]/@OverdueDebtSum"/>
                          </xsl:attribute>
                          <!--отдавать будем только в 4 типе, так как с ним передают 99% договоров-->
                          <xsl:attribute name="OverdueAmountDurationType">
                            <xsl:value-of select="'4'"/>
                          </xsl:attribute>
                          <xsl:attribute name="OverdueAmountDurationID">
                            <xsl:choose>
                              <xsl:when test="@DurationOfOverdue = 0">
                                <xsl:value-of select="'1'"/>
                              </xsl:when>
                              <xsl:when test="@DurationOfOverdue &lt; 30">
                                <xsl:value-of select="'A'"/>
                              </xsl:when>
                              <xsl:when test="@DurationOfOverdue >= 30 and  @DurationOfOverdue &lt; 60">
                                <xsl:value-of select="'2'"/>
                              </xsl:when>
                              <xsl:when test="@DurationOfOverdue >= 60 and  @DurationOfOverdue &lt; 90">
                                <xsl:value-of select="'3'"/>
                              </xsl:when>
                              <xsl:when test="@DurationOfOverdue >= 90 and  @DurationOfOverdue &lt; 120">
                                <xsl:value-of select="'4'"/>
                              </xsl:when>
                              <xsl:when test="@DurationOfOverdue >= 120">
                                <xsl:value-of select="'5'"/>
                              </xsl:when>
                            </xsl:choose>
                          </xsl:attribute>
                          <!--Usage, CurrentLimit пропускаем, так как непонятно, где они в новом формате-->
                        </Statement>
                      </xsl:for-each>
                    </StatementHistory>
                  </xsl:if>
                  <xsl:for-each select="ProcessingTermination">
                    <ProcessingTermination>
                      <xsl:copy-of select="@*|node()"/>
                    </ProcessingTermination>
                  </xsl:for-each>
                </CreditContractRecord>
              </xsl:if>

              <xsl:if test="CreditDeal[1]/@ParticipationCode = '2'">
                <!--поручительства-->
                <SuretyContractRecord>
                  <xsl:for-each select="CreditDeal">
                    <xsl:variable name="position-of-credit-deal">
                      <xsl:value-of select="position()"/>
                    </xsl:variable>
                    <xsl:attribute name="SuretyContractUID">
                      <xsl:value-of select="../@CreditContractUID"/>
                    </xsl:attribute>
                    <xsl:attribute name="Date">
                      <xsl:value-of select="@OpenDate"/>
                    </xsl:attribute>
                    <xsl:attribute name="TypeID">
                      <xsl:value-of select="'2'"/>
                    </xsl:attribute>
                    <xsl:attribute name="Amount">
                      <xsl:value-of select="../CreditSum[position() = $position-of-credit-deal]/@ContractTotal"/>
                    </xsl:attribute>
                    <xsl:attribute name="CurrencyID">
                      <!--указаны только эти валюты, так как иных нет в БД-->
                      <xsl:choose>
                        <xsl:when test="../CreditSum[position() = $position-of-credit-deal]/@Currency = 'RUR'">
                          <xsl:value-of select="'810'"/>
                        </xsl:when>
                        <xsl:when test="../CreditSum[position() = $position-of-credit-deal]/@Currency = 'RUB'">
                          <xsl:value-of select="'643'"/>
                        </xsl:when>
                        <xsl:when test="../CreditSum[position() = $position-of-credit-deal]/@Currency = 'USD'">
                          <xsl:value-of select="'840'"/>
                        </xsl:when>
                        <xsl:when test="../CreditSum[position() = $position-of-credit-deal]/@Currency = 'EUR'">
                          <xsl:value-of select="'978'"/>
                        </xsl:when>
                      </xsl:choose>
                    </xsl:attribute>
                    <xsl:attribute name="CurrencyCaption">
                      <xsl:value-of select="../CreditSum[position() = $position-of-credit-deal]/@Currency"/>
                    </xsl:attribute>
                    <xsl:attribute name="ExpirationDate">
                      <xsl:value-of select="@EstimatedCloseDate"/>
                    </xsl:attribute>
                    <xsl:attribute name="ActualityDate">
                      <xsl:value-of select="@ActualityDate"/>
                    </xsl:attribute>
                    <xsl:attribute name="OwnerID">
                      <xsl:value-of select="../@OwnerID"/>
                    </xsl:attribute>
                  </xsl:for-each>
                  <xsl:for-each select="ProcessingTermination">
                    <ProcessingTermination>
                      <xsl:copy-of select="@*|node()"/>
                    </ProcessingTermination>
                  </xsl:for-each>
                </SuretyContractRecord>
              </xsl:if>

              <xsl:if test="CreditDeal[1]/@ParticipationCode = '3'">
                <!--независимая гарантия-->
                <BankGuaranteeRecord>
                  <xsl:for-each select="CreditDeal">
                    <xsl:variable name="position-of-credit-deal">
                      <xsl:value-of select="position()"/>
                    </xsl:variable>
                    <xsl:attribute name="BankGuaranteeUID">
                      <xsl:value-of select="../@CreditContractUID"/>
                    </xsl:attribute>
                    <xsl:attribute name="Date">
                      <xsl:value-of select="@OpenDate"/>
                    </xsl:attribute>
                    <!--для гарантии не указывается тип, поэтому ставим другой-->
                    <xsl:attribute name="TypeID">
                      <xsl:value-of select="'10'"/>
                    </xsl:attribute>
                    <xsl:attribute name="Amount">
                      <xsl:value-of select="../CreditSum[position() = $position-of-credit-deal]/@ContractTotal"/>
                    </xsl:attribute>
                    <xsl:attribute name="CurrencyID">
                      <!--указаны только эти валюты, так как иных нет в БД-->
                      <xsl:choose>
                        <xsl:when test="../CreditSum[position() = $position-of-credit-deal]/@Currency = 'RUR'">
                          <xsl:value-of select="'810'"/>
                        </xsl:when>
                        <xsl:when test="../CreditSum[position() = $position-of-credit-deal]/@Currency = 'RUB'">
                          <xsl:value-of select="'643'"/>
                        </xsl:when>
                        <xsl:when test="../CreditSum[position() = $position-of-credit-deal]/@Currency = 'USD'">
                          <xsl:value-of select="'840'"/>
                        </xsl:when>
                        <xsl:when test="../CreditSum[position() = $position-of-credit-deal]/@Currency = 'EUR'">
                          <xsl:value-of select="'978'"/>
                        </xsl:when>
                      </xsl:choose>
                    </xsl:attribute>
                    <xsl:attribute name="CurrencyCaption">
                      <xsl:value-of select="../CreditSum[position() = $position-of-credit-deal]/@Currency"/>
                    </xsl:attribute>
                    <xsl:attribute name="ExpirationDate">
                      <xsl:value-of select="@EstimatedCloseDate"/>
                    </xsl:attribute>
                    <xsl:attribute name="ActualityDate">
                      <xsl:value-of select="@ActualityDate"/>
                    </xsl:attribute>
                    <xsl:attribute name="OwnerID">
                      <xsl:value-of select="../@OwnerID"/>
                    </xsl:attribute>
                  </xsl:for-each>
                </BankGuaranteeRecord>
              </xsl:if>

            </xsl:for-each>
          </xsl:variable>

          <!--для всех старых кредитных договоров делаем объединение данных с новыми-->
          <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/MainPart/CreditContractRecordOld">

            <xsl:variable name="curr-uid">
              <xsl:value-of select="ContractData/@CreditContractUID"/>
            </xsl:variable>
            <CreditContractRecord>

              <xsl:variable name="all-contr-data-combined">
                <!--здесь добавляются старые ContractData-->
                <xsl:copy-of select="ContractData"/>
                <xsl:if test="$curr-uid != ''">
                  <xsl:copy-of select="msxsl:node-set($all-new-contr)/CreditContractRecord/ContractData[@CreditContractUID = $curr-uid]"/>
                </xsl:if>
              </xsl:variable>

              <xsl:variable name="all-contr-data-combined-and-w-attr">
                <xsl:for-each select="msxsl:node-set($all-contr-data-combined)/ContractData">
                  <ContractData>
                    <xsl:attribute name="act-date-for-sort">
                      <xsl:value-of select="concat(substring(./@ActualityDate, 7, 4), substring(./@ActualityDate, 4, 2), substring(./@ActualityDate, 1, 2))"/>
                    </xsl:attribute>
                    <xsl:copy-of select="./@*"/>
                  </ContractData>
                </xsl:for-each>
              </xsl:variable>

              <xsl:variable name="all-contr-data-combined-and-w-attr-and-sorted">
                <xsl:for-each select="msxsl:node-set($all-contr-data-combined-and-w-attr)/ContractData">
                  <xsl:sort data-type="number" order="descending" select="@act-date-for-sort"/>
                  <ContractData>
                    <xsl:copy-of select="./@*[name() != 'act-date-for-sort']"/>
                  </ContractData>
                </xsl:for-each>
              </xsl:variable>

              <!--здесь копируем все ContractData-->
              <xsl:copy-of select="msxsl:node-set($all-contr-data-combined-and-w-attr-and-sorted)/*"/>

              <!--здесь копируем все Statement плюс сортируем-->
              <StatementHistory>
                <xsl:variable name="statements">
                  <xsl:copy-of select="StatementHistory/Statement"/>
                  <xsl:if test="$curr-uid != ''">
                    <xsl:copy-of select="msxsl:node-set($all-new-contr)/CreditContractRecord[ContractData/@CreditContractUID = $curr-uid][1]/StatementHistory/Statement"/>
                  </xsl:if>
                </xsl:variable>

                <xsl:variable name="statements-w-date">
                  <xsl:for-each select="msxsl:node-set($statements)/Statement">
                    <Statement>
                      <xsl:attribute name="event-date-for-sort">
                        <xsl:value-of select="concat(substring(@Date, 7, 4), substring(@Date, 4, 2), substring(@Date, 1, 2))"/>
                      </xsl:attribute>
                      <xsl:copy-of select="./@*"/>
                    </Statement>
                  </xsl:for-each>
                </xsl:variable>

                <xsl:for-each select="msxsl:node-set($statements-w-date)/Statement">
                  <xsl:sort data-type="number" order="ascending" select="@event-date-for-sort"/>
                  <Statement>
                    <xsl:copy-of select="./@*[name() != 'event-date-for-sort']"/>
                  </Statement>
                </xsl:for-each>

              </StatementHistory>

              <!--копируем залоги старые новые-->
              <xsl:copy-of select="PledgeContract"/>
              <xsl:copy-of select="msxsl:node-set($all-new-contr)/CreditContractRecord[ContractData/@CreditContractUID = $curr-uid]/PledgeContract"/>

              <!--решения судов-->
              <xsl:copy-of select="DisputeCourtInfo"/>
              <xsl:copy-of select="msxsl:node-set($all-new-contr)/CreditContractRecord[ContractData/@CreditContractUID = $curr-uid]/DisputeCourtInfo"/>

              <!--льготные периоды-->
              <xsl:copy-of select="GracePeriodInfo"/>
              <xsl:copy-of select="msxsl:node-set($all-new-contr)/CreditContractRecord[ContractData/@CreditContractUID = $curr-uid]/GracePeriodInfo"/>

              <!--PaymentHistory пропускаем-->

              <!--информация о прекращении передачи-->
              <xsl:copy-of select="ProcessingTermination"/>
              <xsl:copy-of select="msxsl:node-set($all-new-contr)/CreditContractRecord[ContractData/@CreditContractUID = $curr-uid]/ProcessingTermination"/>

            </CreditContractRecord>
          </xsl:for-each>

          <xsl:variable name="old-contr-uids">
            <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/MainPart/CreditContractRecordOld">
              <xsl:if test="ContractData/@CreditContractUID">
                <uid>
                  <xsl:value-of select="ContractData/@CreditContractUID"/>
                </uid>
              </xsl:if>
            </xsl:for-each>
          </xsl:variable>

          <xsl:for-each select="msxsl:node-set($all-new-contr)/CreditContractRecord">
            <!--для всех новых договоров - в случае если нет сооответствующей старой записи - отдаем запись с договором-->

            <xsl:variable name="curr-uid">
              <xsl:value-of select="ContractData/@CreditContractUID"/>
            </xsl:variable>

            <xsl:variable name="is-uid-old">
              <xsl:value-of select="msxsl:node-set($old-contr-uids)/uid[./text() = $curr-uid]/text()"/>
            </xsl:variable>

            <xsl:if test="$is-uid-old = ''">
              <CreditContractRecord>
                <xsl:copy-of select="@*|node()"/>
              </CreditContractRecord>
            </xsl:if>

          </xsl:for-each>
          <!--новые долговые обязательства-->
          <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/MainPart/DebtCollectionRecord">
            <DebtObligationRecord>
              <ContractData>
                <xsl:if test="@JudgementDate">
                  <xsl:attribute name="Date">
                    <xsl:value-of select="@JudgementDate"/>
                  </xsl:attribute>
                </xsl:if>
                <xsl:attribute name="TypeID">
                  <xsl:choose>
                    <xsl:when test="@DebtCode = '1'">
                      <xsl:value-of select="'4'"/>
                    </xsl:when>
                    <xsl:when test="@DebtCode = '2'">
                      <xsl:value-of select="'0'"/>
                    </xsl:when>
                    <xsl:when test="@DebtCode = '3'">
                      <xsl:value-of select="'1'"/>
                    </xsl:when>
                    <xsl:when test="@DebtCode = '4'">
                      <xsl:value-of select="'2'"/>
                    </xsl:when>
                  </xsl:choose>
                </xsl:attribute>
                <!--суммы долговых обязательств в новом формате нет, поэтому ставим 0 (атрибут обязательный)-->
                <xsl:attribute name="Amount">
                  <xsl:value-of select ="'0'"/>
                </xsl:attribute>
                <!--валюта рубль - так как долга в других валютах быть не может-->
                <xsl:attribute name="CurrencyID">
                  <xsl:value-of select="'643'"/>
                </xsl:attribute>
                <xsl:attribute name="CurrencyCaption">
                  <xsl:value-of select="'RUB'"/>
                </xsl:attribute>
                <xsl:attribute name="ActualityDate">
                  <xsl:value-of select="@ActualityDate"/>
                </xsl:attribute>
                <xsl:attribute name="OwnerID">
                  <xsl:value-of select="@OwnerID"/>
                </xsl:attribute>
                <xsl:if test="@CourtName and @JudgementOperativePart">
                  <DebtObligationCourtInfo>
                    <xsl:attribute name="ActualityDate">
                      <xsl:value-of select="@ActualityDate"/>
                    </xsl:attribute>
                    <CourtData>
                      <xsl:attribute name="Name">
                        <xsl:value-of select="@CourtName"/>
                      </xsl:attribute>
                      <xsl:if test="@ExecutiveDocumentNum">
                        <xsl:attribute name="CaseId">
                          <xsl:value-of select="@ExecutiveDocumentNum"/>
                        </xsl:attribute>
                      </xsl:if>
                      <xsl:attribute name="Decision">
                        <xsl:value-of select="@JudgementOperativePart"/>
                      </xsl:attribute>
                      <CourtDate>
                        <xsl:attribute name="ID">
                          <xsl:value-of select="'0'"/>
                        </xsl:attribute>
                        <xsl:attribute name="Date">
                          <xsl:value-of select="@JudgementDate"/>
                        </xsl:attribute>
                      </CourtDate>
                    </CourtData>
                    <xsl:if test="@One-timeCollectionSum or @CollectedSum">
                      <StatementHistory>
                        <Statement>
                          <xsl:attribute name="Date">
                            <xsl:value-of select="@CalculationDate"/>
                          </xsl:attribute>
                          <xsl:attribute name="Type">
                            <xsl:value-of select="'0'"/>
                          </xsl:attribute>
                          <xsl:attribute name="Amount">
                            <xsl:choose>
                              <xsl:when test="@One-timeCollectionSum">
                                <xsl:value-of select="@One-timeCollectionSum"/>
                              </xsl:when>
                              <xsl:when test="@CollectedSum">
                                <xsl:value-of select="@CollectedSum"/>
                              </xsl:when>
                            </xsl:choose>
                          </xsl:attribute>
                        </Statement>
                      </StatementHistory>
                    </xsl:if>
                  </DebtObligationCourtInfo>
                </xsl:if>
              </ContractData>
            </DebtObligationRecord>
          </xsl:for-each>

          <!--копируем старые договоры + Summary-->
          <!--<xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/MainPart/CreditContractRecordOld">
          <CreditContractRecord>
            <xsl:copy-of select="@*|node()"/>
          </CreditContractRecord>
        </xsl:for-each>-->
          <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/MainPart/SuretyContractRecord">
            <SuretyContractRecord>
              <xsl:copy-of select="@*|node()"/>
            </SuretyContractRecord>
          </xsl:for-each>
          <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/MainPart/BankGuaranteeRecord">
            <BankGuaranteeRecord>
              <xsl:copy-of select="@*|node()"/>
            </BankGuaranteeRecord>
          </xsl:for-each>
          <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/MainPart/DebtObligationRecord">
            <DebtObligationRecord>
              <xsl:copy-of select="@*|node()"/>
            </DebtObligationRecord>
          </xsl:for-each>

          <!--закомментировано, так как нужно суммировать теги. просто берем значения из старого отчета-->
          <!--<xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/MainPart/Summary">
          <Summary>
            <xsl:copy-of select="@*|node()"/>
          </Summary>
        </xsl:for-each>-->

          <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/ReportOld/MainPart">
            <xsl:copy-of select="./*"></xsl:copy-of>
          </xsl:for-each>

        </MainPart>

        <xsl:if test="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/InformationalPart or /result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/InformationalPartOld">
          <InformationalPart>
            <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/InformationalPart/CreditApplication[not(CreditRefusal)]">
              <!--зявки заемщика-->
              <xsl:if test="@ParticipationCode = '1'">
                <CreditEvent>
                  <xsl:attribute name="StageID">
                    <xsl:value-of select="'0'"/>
                  </xsl:attribute>
                  <xsl:attribute name="EventDate">
                    <xsl:value-of select="@CreditApplicationDate"/>
                  </xsl:attribute>
                  <xsl:attribute name="RequestMethodID">
                    <xsl:choose>
                      <xsl:when test="@WayCode = '1'">
                        <xsl:value-of select="'0'"/>
                      </xsl:when>
                      <xsl:when test="@WayCode = '2'">
                        <xsl:value-of select="'1'"/>
                      </xsl:when>
                      <xsl:when test="@WayCode = '3' or @WayCode = '4' or @WayCode = '5'">
                        <xsl:value-of select="'2'"/>
                      </xsl:when>
                      <xsl:when test="@WayCode = '99'">
                        <xsl:value-of select="'10'"/>
                      </xsl:when>
                    </xsl:choose>
                  </xsl:attribute>
                  <xsl:if test="@CreditApplicationExpirationDate">
                    <xsl:attribute name="ApprovalExpirationDate">
                      <xsl:value-of select="@CreditApplicationExpirationDate"/>
                    </xsl:attribute>
                  </xsl:if>
                  <xsl:attribute name="ActualityDate">
                    <xsl:value-of select="@ActualityDate"/>
                  </xsl:attribute>
                  <xsl:attribute name="OwnerID">
                    <xsl:value-of select="@OwnerID"/>
                  </xsl:attribute>
                  <xsl:call-template name="form-SourceTypeID"/>
                </CreditEvent>
              </xsl:if>
              <!--зявки поручителя-->
              <xsl:if test="@ParticipationCode = '2'">
                <SuretyEvent>
                  <xsl:attribute name="StageID">
                    <xsl:value-of select="'0'"/>
                  </xsl:attribute>
                  <xsl:attribute name="EventDate">
                    <xsl:value-of select="@CreditApplicationDate"/>
                  </xsl:attribute>
                  <xsl:attribute name="ActualityDate">
                    <xsl:value-of select="@ActualityDate"/>
                  </xsl:attribute>
                  <xsl:attribute name="OwnerID">
                    <xsl:value-of select="@OwnerID"/>
                  </xsl:attribute>
                  <xsl:call-template name="form-SourceTypeID"/>
                </SuretyEvent>
              </xsl:if>
            </xsl:for-each>
            <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/InformationalPart/CreditApplication[(CreditRefusal)]">
              <RefusalEvent>
                <xsl:attribute name="StageID">
                  <xsl:value-of select="'3'"/>
                </xsl:attribute>
                <xsl:attribute name="EventDate">
                  <xsl:value-of select="CreditRefusal/@RefuseDate"/>
                </xsl:attribute>
                <xsl:attribute name="RefusalAmount">
                  <xsl:value-of select="@CreditApplicationSum"/>
                </xsl:attribute>
                <xsl:attribute name="RefusalAmount">
                  <xsl:value-of select="@CreditApplicationSum"/>
                </xsl:attribute>
                <xsl:attribute name="CurrencyID">
                  <xsl:choose>
                    <xsl:when test="@CreditApplicationCurrency = 'RUR'">
                      <xsl:value-of select="'810'"/>
                    </xsl:when>
                    <xsl:when test="@CreditApplicationCurrency = 'RUB'">
                      <xsl:value-of select="'643'"/>
                    </xsl:when>
                  </xsl:choose>
                </xsl:attribute>
                <xsl:attribute name="CurrencyCaption">
                  <xsl:value-of select="@CreditApplicationCurrency"/>
                </xsl:attribute>
                <xsl:attribute name="ActualityDate">
                  <xsl:value-of select="@ActualityDate"/>
                </xsl:attribute>
                <xsl:attribute name="OwnerID">
                  <xsl:value-of select="@OwnerID"/>
                </xsl:attribute>
                <xsl:call-template name="form-SourceTypeID"/>
                <xsl:if test="CreditRefusal/RefuseReasonCode">
                  <RefusalCause>
                    <xsl:attribute name="type">
                      <xsl:choose>
                        <xsl:when test="CreditRefusal/RefuseReasonCode = '1'">
                          <xsl:value-of select="'100'"/>
                        </xsl:when>
                        <xsl:when test="CreditRefusal/RefuseReasonCode = '2' or CreditRefusal/RefuseReasonCode = '6'">
                          <xsl:value-of select="'110'"/>
                        </xsl:when>
                        <xsl:when test="CreditRefusal/RefuseReasonCode = '3'">
                          <xsl:value-of select="'101'"/>
                        </xsl:when>
                        <xsl:when test="CreditRefusal/RefuseReasonCode = '4'">
                          <xsl:value-of select="'103'"/>
                        </xsl:when>
                        <xsl:when test="CreditRefusal/RefuseReasonCode = '5'">
                          <xsl:value-of select="'105'"/>
                        </xsl:when>
                      </xsl:choose>
                    </xsl:attribute>
                  </RefusalCause>
                </xsl:if>
              </RefusalEvent>
            </xsl:for-each>
            <!--закрытие договора для кредита-->
            <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/InformationalPart/CreditParticipation[@ObligationTerminated = '1' and @ParticipationCode = '1']">
              <CreditEvent>
                <xsl:attribute name="StageID">
                  <xsl:value-of select="'10'"/>
                </xsl:attribute>
                <xsl:attribute name="EventDate">
                  <xsl:value-of select="@ActualityDate"/>
                </xsl:attribute>
                <xsl:attribute name="ActualityDate">
                  <xsl:value-of select="@ActualityDate"/>
                </xsl:attribute>
                <xsl:attribute name="OwnerID">
                  <xsl:value-of select="@OwnerID"/>
                </xsl:attribute>
                <xsl:call-template name="form-SourceTypeID"/>
              </CreditEvent>
            </xsl:for-each>
            <!--закрытие договора для поручительства-->
            <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/InformationalPart/CreditParticipation[@ObligationTerminated = '1' and @ParticipationCode = '2']">
              <CreditEvent>
                <xsl:attribute name="StageID">
                  <xsl:value-of select="'10'"/>
                </xsl:attribute>
                <xsl:attribute name="EventDate">
                  <xsl:value-of select="@ActualityDate"/>
                </xsl:attribute>
                <xsl:attribute name="ActualityDate">
                  <xsl:value-of select="@ActualityDate"/>
                </xsl:attribute>
                <xsl:attribute name="OwnerID">
                  <xsl:value-of select="@OwnerID"/>
                </xsl:attribute>
              </CreditEvent>
            </xsl:for-each>
            <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/InformationalPart/CreditParticipation[@OverdueMore90Days = '1']">
              <DefaultEvent>
                <xsl:attribute name="StageID">
                  <xsl:value-of select="'7'"/>
                </xsl:attribute>
                <xsl:attribute name="ActualityDate">
                  <xsl:value-of select="@ActualityDate"/>
                </xsl:attribute>
                <xsl:attribute name="OwnerID">
                  <xsl:value-of select="@OwnerID"/>
                </xsl:attribute>
              </DefaultEvent>
            </xsl:for-each>

            <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/ReportOld/InformationalPart">
              <xsl:copy-of select="./*"></xsl:copy-of>
            </xsl:for-each>

          </InformationalPart>
        </xsl:if>

        <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/InformationalPartOld">
          <InformationalPart>
            <xsl:copy-of select="@*|node()"/>
          </InformationalPart>
        </xsl:for-each>

        <!--<xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/ReportSummary">
        <ReportSummary>
          <xsl:copy-of select="@*|node()"/>
        </ReportSummary>
      </xsl:for-each>-->

        <xsl:for-each select="/result/subtask-result[@name='credit-report-for-user']/package/bureau-credit-report/Report/ReportSummary">
          <ReportSummary>
            <SourceTypes>
              <xsl:variable name="sources">
                <xsl:for-each select="SourceTypes">
                  <xsl:copy-of select="./Source"></xsl:copy-of>
                </xsl:for-each>
              </xsl:variable>

              <xsl:for-each select="msxsl:node-set($sources)/Source">
                <xsl:sort data-type="number" order="ascending" select="@OwnerID"/>
                <xsl:copy-of select="."></xsl:copy-of>
              </xsl:for-each>

            </SourceTypes>
          </ReportSummary>

        </xsl:for-each>

      </ReportOld>
    </xsl:if>
    <!-- </BODY> -->

    <!-- </RESPONSE> -->
  </xsl:template>

  <xsl:template name="form-address">
    <Address>
      <xsl:copy-of select="@ActualityDate"/>
      <xsl:copy-of select="@CreationDate"/>
      <xsl:copy-of select="@OwnerID"/>
      <Caption>
        <xsl:attribute name="ID">
          <xsl:if test="@ActualAddressDif = '1'">
            <xsl:value-of select="2"/>
          </xsl:if>
          <xsl:if test="@ActualAddressDif = '0'">
            <xsl:value-of select="1"/>
          </xsl:if>
        </xsl:attribute>
      </Caption>
      <AddressString>
        <xsl:if test="Address/@PostCode">
          <xsl:value-of select="Address/@PostCode"/>
          <xsl:value-of select="', '"/>
        </xsl:if>
        <xsl:if test="Address/@OtherLocalityName">
          <xsl:value-of select="Address/@OtherLocalityName"/>
          <xsl:value-of select="', '"/>
        </xsl:if>
        <xsl:if test="Address/@Street">
          <xsl:value-of select="Address/@Street"/>
          <xsl:value-of select="', '"/>
        </xsl:if>
        <xsl:if test="Address/@HouseNum">
          <xsl:value-of select="Address/@HouseNum"/>
          <xsl:value-of select="', '"/>
        </xsl:if>
        <xsl:if test="Address/@Ownership">
          <xsl:value-of select="Address/@Ownership"/>
          <xsl:value-of select="', '"/>
        </xsl:if>
        <xsl:if test="Address/@Housing">
          <xsl:value-of select="Address/@Housing"/>
          <xsl:value-of select="', '"/>
        </xsl:if>
        <xsl:if test="Address/@Building">
          <xsl:value-of select="Address/@Building"/>
          <xsl:value-of select="', '"/>
        </xsl:if>
        <xsl:if test="Address/@FlatNum">
          <xsl:value-of select="Address/@FlatNum"/>
          <xsl:value-of select="', '"/>
        </xsl:if>
      </AddressString>
      <StreetAddress>
        <xsl:attribute name="HouseNum">
          <xsl:value-of select="Address/@HouseNum"/>
        </xsl:attribute>
        <xsl:attribute name="BuildingNum">
          <xsl:value-of select="Address/@Housing"/>
        </xsl:attribute>
        <xsl:attribute name="BuildingSymbol">
          <xsl:value-of select="Address/@Building"/>
        </xsl:attribute>
        <xsl:attribute name="FlatNum">
          <xsl:value-of select="Address/@FlatNum"/>
        </xsl:attribute>
      </StreetAddress>
    </Address>
  </xsl:template>

  <xsl:template name="form-SourceTypeID">
    <xsl:attribute name="SourceTypeID">
      <xsl:choose>
        <xsl:when test="@SourceCode = '1'">
          <xsl:value-of select="'0'"/>
        </xsl:when>
        <xsl:when test="@SourceCode = '2'">
          <xsl:value-of select="'1'"/>
        </xsl:when>
        <xsl:when test="@SourceCode = '3' or @SourceCode = '4'">
          <xsl:value-of select="'2'"/>
        </xsl:when>
        <xsl:when test="@SourceCode = '5' or @SourceCode = '6' or @SourceCode = '7' or @SourceCode = '8' or @SourceCode = '9' or @SourceCode = '10' or @SourceCode = '12' or @SourceCode = '13' or @SourceCode = '14' or @SourceCode = '15' or @SourceCode = '16' or @SourceCode = '99'">
          <xsl:value-of select="'10'"/>
        </xsl:when>
        <xsl:when test="@SourceCode = '11'">
          <xsl:value-of select="'5'"/>
        </xsl:when>
        <xsl:when test="@SourceCode = '17'">
          <xsl:value-of select="'3'"/>
        </xsl:when>
      </xsl:choose>
    </xsl:attribute>

  </xsl:template>

</xsl:stylesheet>
