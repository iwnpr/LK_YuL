<?xml version="1.0" encoding="windows-1251"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
xmlns:msxsl="urn:schemas-microsoft-com:xslt"
xmlns:cs="cs"
exclude-result-prefixes="msxsl cs">
  <xsl:output version="1.0" encoding="windows-1251" method="xml" indent="yes"/>
  
  <msxsl:script language="CSharp" implements-prefix="cs">
    <![CDATA[
    
    public string getCurrentDate() {
    
    string datetime = DateTime.Now.ToString("dd.MM.yyyy");
    string result = datetime.Substring(0,10);
    return result;
    
    }
    
    public string getDatePlus3Months() {

    string datetime = DateTime.Now.AddMonths(3).ToString("dd.MM.yyyy");
    string result = datetime.Substring(0,10);
    return result;
    
    }

    ]]>
  </msxsl:script>

  <xsl:template match="/">
    <root>
      <external-data partnerid="{bki_request/@partnerid}">
      	<xsl:if test="bki_request/@package_rec_count">
      		<xsl:attribute name="package_rec_count"><xsl:value-of select="bki_request/@package_rec_count"/></xsl:attribute>
      	</xsl:if>
      	<xsl:if test="bki_request/@package_id">
      		<xsl:attribute name="package_id"><xsl:value-of select="bki_request/@package_id"/></xsl:attribute>
      	</xsl:if>
        <xsl:for-each select="bki_request/request">
          <request-external-data report_type="{type}">
            <xsl:copy-of select="*"/>
          </request-external-data>
        </xsl:for-each>
      </external-data>
      <xsl:for-each select="bki_request/request">
        <REQUEST version="03.00">
          <HEADER>
            <UserID UserType="0">
              <xsl:choose>
                <xsl:when test="//bki_request/@partnerid = '012'">20</xsl:when>
                <xsl:when test="//bki_request/@partnerid = '01J'">22</xsl:when>
                <xsl:when test="//bki_request/@partnerid = '014'">13</xsl:when>
                <xsl:when test="//bki_request/@partnerid = '030'">30</xsl:when>
                <xsl:when test="//bki_request/@partnerid = '050'">50</xsl:when>
                <xsl:when test="//bki_request/@partnerid = '42V'">204</xsl:when>
                <xsl:when test="//bki_request/@partnerid = '078'">78</xsl:when>
                <xsl:when test="//bki_request/@partnerid = '538'">538</xsl:when>
                <xsl:when test="//bki_request/@partnerid = '204'">204</xsl:when>
                <xsl:otherwise>0</xsl:otherwise>
              </xsl:choose>
            </UserID>
            <UserDescription>
              <xsl:choose>
                <xsl:when test="//bki_request/@partnerid = '012'">ООО «Хоум Кредит энд Финанс Банк»</xsl:when>
                <xsl:when test="//bki_request/@partnerid = '01J'">«Тинькофф Кредитные Системы» Банк (ЗАО)</xsl:when>
                <xsl:when test="//bki_request/@partnerid = '014'">Банк ВТБ 24 (ЗАО)</xsl:when>
                <xsl:when test="//bki_request/@partnerid = '030'">ЗАО «МТЦ»</xsl:when>
                <xsl:when test="//bki_request/@partnerid = '050'">ЗАО «ФОРУС Банк»</xsl:when>
                <xsl:when test="//bki_request/@partnerid = '42V'">ООО «ОНЛАЙН ТЕХНОЛОГИИ»</xsl:when>
                <xsl:when test="//bki_request/@partnerid = '078'">ОАО «Первобанк»</xsl:when>
                <xsl:when test="//bki_request/@partnerid = '538'">АО «КОШЕЛЕВ-БАНК»</xsl:when>
                <xsl:when test="//bki_request/@partnerid = '204'">МФО «ХК ЭКСПРЕСС» (ООО)</xsl:when>
                <xsl:otherwise>Тестовый пользователь</xsl:otherwise>
              </xsl:choose>
            </UserDescription>
          </HEADER>
          <BODY>
            <RequestAttributes id="{@num}">
              <ResponseCapabilities CreditReportDetalization="3" SelfRequestInResponse="true" PreviousRequestsCountLimit="-1" getRating4="true"/>
              <!--<xsl:if test="application/cred_type">
                <Reason>
                  <xsl:attribute name="ID"><xsl:value-of select="application/cred_type"/></xsl:attribute>
                  <xsl:if test="application/cred_currency">
                    <xsl:attribute name="CurrencyCaption"><xsl:value-of select="application/cred_currency"/></xsl:attribute>
                  </xsl:if>
                  <xsl:if test="application/cred_sum">
                    <xsl:attribute name="CustomerClaimCreditLimit"><xsl:value-of select="application/cred_sum"/></xsl:attribute>
                  </xsl:if>
                </Reason>
              </xsl:if>-->
              <RequestPurpose>
                <xsl:attribute name="type">
                  <xsl:value-of select="'0'"/>
                </xsl:attribute>
              </RequestPurpose>
              <Consent type="{1}" RequestorResponsibility="{'true'}">
                <xsl:attribute name="IssueDate">
                  <xsl:value-of select="cs:getCurrentDate()" />
                </xsl:attribute>
                <xsl:attribute name="ExpiryDate">
                  <xsl:value-of select="cs:getDatePlus3Months()" />
                </xsl:attribute>
              </Consent>
            </RequestAttributes>
            <NaturalPersonSubject>
              <xsl:if test="private/pfno">
                <xsl:attribute name="PensionNumber"><xsl:value-of select="private/pfno"/></xsl:attribute>
              </xsl:if>
              <xsl:if test="private/inn">
                <xsl:attribute name="IndividualTaxpayerNumber"><xsl:value-of select="private/inn"/></xsl:attribute>
              </xsl:if>
              <xsl:if test="private/birthplace">
                <xsl:attribute name="BirthPlace"><xsl:value-of select="private/birthplace"/></xsl:attribute>
              </xsl:if>
              <xsl:attribute name="BirthDate"><xsl:value-of select="private/birthday"/></xsl:attribute>
              <xsl:if test="private/gender">
                <xsl:attribute name="Gender"><xsl:value-of select="private/gender"/></xsl:attribute>
              </xsl:if>
              <Title>
                <xsl:attribute name="LastName"><xsl:value-of select="private/lastname"/></xsl:attribute>
                <xsl:attribute name="FirstName"><xsl:value-of select="private/firstname"/></xsl:attribute>
                <xsl:if test="private/middlename">
                  <xsl:attribute name="MiddleName"><xsl:value-of select="private/middlename"/></xsl:attribute>
                </xsl:if>
              </Title>
              <IdentificationDocument>
                <xsl:attribute name="DocDelivInstName"><xsl:value-of select="normalize-space(private/doc/docplace)"/></xsl:attribute>
                <xsl:attribute name="DocDate"><xsl:value-of select="private/doc/docdate"/></xsl:attribute>
                <xsl:choose>
                  <xsl:when test="private/doc/doctype = 1">
                    <xsl:attribute name="DocSer"><xsl:value-of select="substring(private/doc/docno,1,4)"/></xsl:attribute>
                    <xsl:attribute name="DocNum"><xsl:value-of select="substring(private/doc/docno,5,6)"/></xsl:attribute>
                  </xsl:when>
                  <xsl:otherwise>
                    <xsl:attribute name="DocNum"><xsl:value-of select="private/doc/docno"/></xsl:attribute>
                  </xsl:otherwise>
                </xsl:choose>
                <xsl:attribute name="DocTypeID"><xsl:value-of select="private/doc/doctype"/></xsl:attribute>
              </IdentificationDocument>
              <!--
              <xsl:if test="(addr_reg/addr_reg_total != 'НЕТ ДАННЫХ') or (addr_reg/index != '000000')">
                <xsl:for-each select="addr_reg">
                  <xsl:call-template name="Address">
                    <xsl:with-param name="type" select="1"/>
                  </xsl:call-template>
                </xsl:for-each>
              </xsl:if>
              <xsl:if test="(addr_fact/addr_fact_total != 'НЕТ ДАННЫХ') or (addr_fact/index != '000000')">
                <xsl:for-each select="addr_fact">
                  <xsl:call-template name="Address">
                    <xsl:with-param name="type" select="2"/>
                  </xsl:call-template>
                </xsl:for-each>
              </xsl:if>
              -->
              <xsl:for-each select="application/private/phone_mobile|application/private/phone_home|application/private/phone_work">
                <xsl:call-template name="Phone">
                  <xsl:with-param name="type">
                    <xsl:choose>
                      <xsl:when test="name() = 'phone_mobile'">1</xsl:when>
                      <xsl:when test="name() = 'phone_home'">2</xsl:when>
                      <xsl:when test="name() = 'phone_work'">3</xsl:when>
                    </xsl:choose>
                  </xsl:with-param>
                </xsl:call-template>
              </xsl:for-each>
            </NaturalPersonSubject>
          </BODY>
        </REQUEST>
      </xsl:for-each>
    </root>
  </xsl:template>
  
  <xsl:template name="Address">
    <xsl:param name="type"/>
    <Address>
      <xsl:choose>
        <xsl:when test="$type = 1">
          <Caption ID="1" Text="Адрес регистрации"/>
        </xsl:when>
        <xsl:when test="$type = 2">
          <Caption ID="2" Text="Адрес фактического проживания"/>
        </xsl:when>
      </xsl:choose>
      <Region ID="-1">
        <xsl:attribute name="ID"><xsl:choose><xsl:when test="region = 1">22</xsl:when><xsl:when test="region = 3">23</xsl:when><xsl:when test="region = 4">24</xsl:when><xsl:when test="region = 5">25</xsl:when><xsl:when test="region = 7">26</xsl:when><xsl:when test="region = 8">27</xsl:when><xsl:when test="region = 10">28</xsl:when><xsl:when test="region = 11">29</xsl:when><xsl:when test="region = 12">30</xsl:when><xsl:when test="region = 14">31</xsl:when><xsl:when test="region = 15">32</xsl:when><xsl:when test="region = 17">33</xsl:when><xsl:when test="region = 18">34</xsl:when><xsl:when test="region = 19">35</xsl:when><xsl:when test="region = 20">36</xsl:when><xsl:when test="region = 22">52</xsl:when><xsl:when test="region = 24">37</xsl:when><xsl:when test="region = 25">38</xsl:when><xsl:when test="region = 26">6</xsl:when><xsl:when test="region = 27">39</xsl:when><xsl:when test="region = 28">69</xsl:when><xsl:when test="region = 29">40</xsl:when><xsl:when test="region = 30">41</xsl:when><xsl:when test="region = 32">42</xsl:when><xsl:when test="region = 33">43</xsl:when><xsl:when test="region = 34">44</xsl:when><xsl:when test="region = 36">63</xsl:when><xsl:when test="region = 37">45</xsl:when><xsl:when test="region = 38">46</xsl:when><xsl:when test="region = 40">78</xsl:when><xsl:when test="region = 41">47</xsl:when><xsl:when test="region = 42">48</xsl:when><xsl:when test="region = 44">49</xsl:when><xsl:when test="region = 45">77</xsl:when><xsl:when test="region = 46">50</xsl:when><xsl:when test="region = 47">51</xsl:when><xsl:when test="region = 49">53</xsl:when><xsl:when test="region = 50">54</xsl:when><xsl:when test="region = 52">55</xsl:when><xsl:when test="region = 53">56</xsl:when><xsl:when test="region = 54">57</xsl:when><xsl:when test="region = 56">58</xsl:when><xsl:when test="region = 57">59</xsl:when><xsl:when test="region = 58">60</xsl:when><xsl:when test="region = 60">61</xsl:when><xsl:when test="region = 61">62</xsl:when><xsl:when test="region = 63">64</xsl:when><xsl:when test="region = 64">65</xsl:when><xsl:when test="region = 65">66</xsl:when><xsl:when test="region = 66">67</xsl:when><xsl:when test="region = 68">68</xsl:when><xsl:when test="region = 69">70</xsl:when><xsl:when test="region = 70">71</xsl:when><xsl:when test="region = 71">72</xsl:when><xsl:when test="region = 73">73</xsl:when><xsl:when test="region = 75">74</xsl:when><xsl:when test="region = 76">75</xsl:when><xsl:when test="region = 77">87</xsl:when><xsl:when test="region = 78">76</xsl:when><xsl:when test="region = 79">1</xsl:when><xsl:when test="region = 80">2</xsl:when><xsl:when test="region = 81">3</xsl:when><xsl:when test="region = 82">5</xsl:when><xsl:when test="region = 83">7</xsl:when><xsl:when test="region = 84">22</xsl:when><xsl:when test="region = 85">8</xsl:when><xsl:when test="region = 86">10</xsl:when><xsl:when test="region = 87">11</xsl:when><xsl:when test="region = 88">12</xsl:when><xsl:when test="region = 89">13</xsl:when><xsl:when test="region = 90">15</xsl:when><xsl:when test="region = 91">9</xsl:when><xsl:when test="region = 92">16</xsl:when><xsl:when test="region = 93">17</xsl:when><xsl:when test="region = 94">18</xsl:when><xsl:when test="region = 95">19</xsl:when><xsl:when test="region = 96">20</xsl:when><xsl:when test="region = 97">21</xsl:when><xsl:when test="region = 98">14</xsl:when><xsl:when test="region = 99">79</xsl:when><xsl:when test="region = 0">-1</xsl:when><xsl:otherwise>-1</xsl:otherwise></xsl:choose></xsl:attribute>
      </Region>
      <xsl:choose>
        <xsl:when test="addr_reg_total|addr_fact_total">
          <StreetAddress>
            <Street Ext="">
              <xsl:attribute name="Caption"><xsl:value-of select="addr_reg_total|addr_fact_total"/></xsl:attribute>
            </Street>
          </StreetAddress>
        </xsl:when>
        <xsl:otherwise>
          <xsl:if test="district">
            <District Ext="">
              <xsl:attribute name="Caption"><xsl:value-of select="district"/></xsl:attribute>
            </District>
          </xsl:if>
          <City Ext="">
            <xsl:attribute name="Caption"><xsl:value-of select="city"/></xsl:attribute>
          </City>
          <StreetAddress>
            <xsl:attribute name="FlatNum"><xsl:value-of select="flat"/></xsl:attribute>
            <xsl:attribute name="HouseNum"><xsl:value-of select="house"/></xsl:attribute>
            <xsl:if test="street">
              <Street Ext="">
                <xsl:attribute name="Caption"><xsl:value-of select="street"/></xsl:attribute>
              </Street>
            </xsl:if>
          </StreetAddress>
        </xsl:otherwise>
      </xsl:choose>
    </Address>
  </xsl:template>
  
  <xsl:template name="Phone">
    <xsl:param name="type"/>
    <Phone>
      <xsl:attribute name="ID"><xsl:value-of select="$type"/></xsl:attribute>
      <xsl:attribute name="Number"><xsl:variable name="src" select="translate(text(), '-()+', '')"/><xsl:value-of select="substring($src, string-length($src)-9)"/></xsl:attribute>
    </Phone>
  </xsl:template>
</xsl:stylesheet>
