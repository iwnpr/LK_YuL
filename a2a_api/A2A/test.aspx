<%@ Page Language="C#" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<script runat="server">

</script>


<html xmlns="http://www.w3.org/1999/xhtml">
  <head>
    <title>Тест запроса к системе</title>
    <style type="text/css">
      html 
      {
        background-color: Window;
      }
      html * 
      {
        font-family: "Courier New";
        font-size: 12px;
        margin: 0px;
        padding: 0px;
      }
      #control 
      {
        background-color: ButtonFace;
        border: 2px solid #FCB923;
        position: absolute;
        top: 40px;
        left: 10%;
        right: 10%;
        bottom: 40px;
        min-width: 500px;
        min-height: 500px;
      }
      .label 
      {
        position: absolute;
        margin-top: -14px;
        font-family: Arial;
        font-size: 11px;
        font-weight: bold;
      }
      .text-box 
      {
        position: absolute;
        background-color: Window;
        overflow: auto;
        top: 0px;
        height: 100%;
        width: 100%;
      }      
      
      #option-box 
      {
        margin-left: 20px;
        margin-top: 10px;
      }

      .dev-line 
      {
	      position: absolute;
	      top: 28px;
	      left: 10px;
	      right: 10px;
	      height: 0px;
        border-bottom: solid 2px #FFBB22;
      }
      
      #option-box a
      {
        float: left;
        font-family: Arial;
        font-size: 11px;
        font-weight: bold;
        color: Navy;
        border-bottom: 1px dotted Navy;
        cursor: pointer;
        margin-right: 10px;
      }

      #option-box a:hover
      {
        color: red;
        border-bottom: 1px dotted red;
      }

      #address-box 
      {
        position: absolute;
        margin-left: -1px;
        top: 52px;
        left: 20px;
        right: 20px;
      }
      #address 
      {
        position: absolute;
        background-color: Window;
        width: 100%;
        height: 18px;
      }
      #request-box 
      {
        position: absolute;
        margin-left: -1px;
        top: 92px;
        left: 20px;
        right: 20px;
        height: 300px;
      }
      #send 
      {
        position: absolute;
        margin-left: -1px;
        left: 20px;
        top: 402px;
        height: 26px;
        width: 150px;
        font-family: Arial;
        font-size: 11px;
        font-weight: bold;
      }
      #request-time 
      {
        font-family: Arial;
        font-size: 11px;
        font-weight: bold;
        position: absolute;
        left: 190px;
        top: 409px;
      }
      
      #response-box 
      {
        position: absolute;
        margin-left: -1px;
        top: 450px;
        left: 20px;
        right: 20px;
        bottom: 20px;
      }

      #format-ctrl 
      {
        cursor: pointer;
        position: absolute;
        margin-top: -16px;
        font-family: Arial;
        font-size: 11px;
        font-weight: bold;
        color: Navy;
        border-bottom: 1px dotted Navy;
        right: 0px;
      }
      
      #format-ctrl:hover
      {
        color: red;
        border-bottom: 1px dotted red;
      }

    </style>
    <script type="text/jscript">
      var
        addresses = ['/A2A/request.ashx', '/A2A/equifax-request.ashx', '/A2A/request.ashx', '/A2A/upload.ashx?file-name=sale-register.xml', '/A2A/request.ashx', '/A2A/ccch-request.ashx'];
     
      var
        requests = [
          '<?xml version="1.0" encoding="utf-8"?>\n<REQUEST version="03.00">\n  <HEADER>\n    <UserID UserType="0">0</UserID>\n    <UserDescription>КБРС</UserDescription>\n  </HEADER>\n  <BODY>\n    <RequestAttributes id="22122">\n      <ResponseCapabilities CreditReportDetalization="3" getRating3="true" />\n      <Reason CustomerClaimCreditLimit="10000000.00" CurrencyID="810" CurrencyCaption="RUB" ID="5" Text="Заявка клиента на получение ипотечного кредита" />\n      <RequestPurpose type="0">Заключение и исполнение договора</RequestPurpose>\n    </RequestAttributes>\n    <NaturalPersonSubject Gender="2" BirthDate="13.12.1965" BirthPlace="город Медянск" MaritalStatus="8">\n      <Title LastName="Иванов" FirstName="Петр" MiddleName="Сергеевич" />\n      <IdentificationDocument DocTypeID="1" DocSer="4503" DocNum="866908" DocDate="01.11.2002" DocDelivInstName="Бызовским ОВД гор.Нижнекамска РТ" DocDelivInstCode="162020" />\n      <IdentificationDocument DocTypeID="1" DocSer="5588" DocNum="654321" DocDate="01.01.2001"/>\n      <Employer>\n        <Title>\n          <Name FullName="Закрытое акционерное общество «Банк Русский Стандарт»" ShortName="ЗАО «Банк Русский Стандарт»"/>\n          <IndividualTaxpayerNumber>7707056547</IndividualTaxpayerNumber>\n          <PrimaryStateRegistrationNumber>1027739210630</PrimaryStateRegistrationNumber>\n        </Title>\n        <Address>\n          <Caption ID="5" Text="Адрес места нахождения"/>\n          <Region ID="77"/>\n          <StreetAddress HouseNum="36">\n            <Street Caption="Ткацкая" Ext="ул"/>\n          </StreetAddress>\n        </Address>\n        <Phone ID="10" Text="Телефон на сайте" Number="4957480748"/>\n      </Employer>\n    </NaturalPersonSubject>\n  </BODY>\n</REQUEST>',
          '<?xml version="1.0" encoding="utf-8"?>\n<bki_request package_id="46163100051" package_rec_count="2" partnerid="000" version="3.0">\n  <request num="911386">\n    <private>\n      <lastname>Лямин</lastname>\n      <firstname>Виктор</firstname>\n      <middlename>Александрович</middlename>\n      <birthday>26.03.1969</birthday>\n      <birthplace>Г. КУШВА СВЕРДЛОВСКОЙ ОБЛАСТИ</birthplace>\n      <doc>\n        <doctype>1</doctype>\n        <docno>7361008202</docno>\n        <docdate>13.08.2002</docdate>\n        <docplace>КУШВИНСКИМ ГОВД СВЕРДЛОВСКОЙ ОБЛАСТИ</docplace>\n      </doc>\n    </private>\n    <addr_reg>\n      <index>153000</index>\n      <country>RU</country>\n      <region>37</region>\n      <city>Кохма</city>\n      <district>р-н Ивановский</district>\n      <street>Владимирская</street>\n      <house>33</house>\n      <flat>189</flat>\n    </addr_reg>\n    <addr_fact>\n      <index>000000</index>\n      <country>RU</country>\n      <region>37</region>\n      <city>Кохма</city>\n      <district>р-н Ивановский</district>\n      <street>Владимирская</street>\n      <house>33</house>\n      <flat>189</flat>\n    </addr_fact>\n    <type>2541</type>\n  </request>\n  <request num="911387">\n    <private>\n      <lastname>Лямин</lastname>\n      <firstname>Виктор</firstname>\n      <middlename>Александрович</middlename>\n      <birthday>26.03.1969</birthday>\n      <birthplace>Г. КУШВА СВЕРДЛОВСКОЙ ОБЛАСТИ</birthplace>\n      <doc>\n        <doctype>1</doctype>\n        <docno>7361008202</docno>\n        <docdate>13.08.2002</docdate>\n        <docplace>КУШВИНСКИМ ГОВД СВЕРДЛОВСКОЙ ОБЛАСТИ</docplace>\n      </doc>\n    </private>\n    <addr_reg>\n      <index>153000</index>\n      <country>RU</country>\n      <region>37</region>\n      <city>Кохма</city>\n      <district>р-н Ивановский</district>\n      <street>Владимирская</street>\n      <house>33</house>\n      <flat>189</flat>\n    </addr_reg>\n    <addr_fact>\n      <index>000000</index>\n      <country>RU</country>\n      <region>37</region>\n      <city>Кохма</city>\n      <district>р-н Ивановский</district>\n      <street>Владимирская</street>\n      <house>33</house>\n      <flat>189</flat>\n    </addr_fact>\n    <type>2541</type>\n  </request>\n</bki_request>',
          '<?xml version="1.0" encoding="utf-8"?>\n<REQUEST>\n  <HEADER>\n    <UserID>0</UserID>\n    <UserDescription>КБРС</UserDescription>\n  </HEADER>\n  <BODY>\n    <RequestAttributes id="22122">\n      <ResponseCapabilities CreditReportDetalization="3" getPaymentHistory="1" />\n    </RequestAttributes>\n    <Phone ID="1" Number="9063013871" />\n  </BODY>\n</REQUEST>',
          '<?xml version="1.0" encoding="utf-8"?>\n<operation-list version="01.02">\n  <header-info>\n    <owner-id>1</owner-id>\n    <owner-description>ЗАО «Банк Русский Стандарт»</owner-description>\n    <list-creation-date-time>30.05.2012 11:12:13</list-creation-date-time>\n    <list-id>0</list-id>\n  </header-info>\n  <operation application-date-time="23.05.2012 10:50:33" email="lazarev@rs-cb.ru" related-contract-id="Дог-3656/12-и" mobile-phone-number="9261111111" application-id="156789243" related-contract-date-time="25.05.2012 15:56:15" id="0" service-id="subscription-type-0001">\n    <payment-info payment-date-time="25.05.2012 16:12:43" payment-amount="1400.00"/>\n    <client-data birth-place="дер. Гадюкино Вологодской обл." birth-date="01.01.1971" client-id="12345678">\n      <name-info  surname="Иванов" name="Иван" patronymic="Иванович"/>\n      <document type-id="1" issue-code="712-000" number="4500" series="123456" issue-date="30.01.2000" issue-name="Гадюкинским РОВД"/>\n    </client-data>\n  </operation>\n</operation-list>',
          '<?xml version="1.0" encoding="utf-8"?>\n<monitoring/>',
          '<?xml version="1.0" encoding="utf-8"?>\n<TOCKKI version="1">\n  <THEADER>\n    <PackID>2</PackID>\n    <CreatePackDate>20.07.2005</CreatePackDate>\n    <RegNumBKI>0000000001</RegNumBKI>\n  </THEADER>\n  <TBODY>\n    <PARTLP ID="1" ChangeType="1">\n      <ChangeData>\n        <FullName>Общество с ограниченной ответственностью "БУКАРЕВ А.Е."</FullName>\n        <ShortName>ООО "БУКАРЕВ А.Е."</ShortName>\n        <FirmName>ООО "БУКАРЕВ А.Е."</FirmName>\n        <EngName>OOO "BUKAREV"</EngName>\n        <SignResident>1</SignResident>\n        <Address>Москва</Address>\n        <Phone>095 2233221</Phone>\n        <EGRN>1234567890123</EGRN>\n        <INN>1234567890</INN>\n      </ChangeData>\n    </PARTLP>\n    <PARTNP ID="2" ChangeType="3">\n      <KeyData>\n        <LName>ПЕТРОВ</LName>\n        <FName>АНДРЕЙ</FName>\n        <MName>ЕГОРОВИЧ</MName>\n        <BDate>24.10.1960</BDate>\n        <BPlace>АРХАНГЕЛЬСКАЯ ОБЛАСТЬ ГОРОД СЕВЕРОДВИНСК</BPlace>\n        <DocCode>1</DocCode>\n        <DocNum>2891104230</DocNum>\n        <DocDelivDate>24.10.2004</DocDelivDate>\n        <DocDelivPlace>81 О/М Г. СЕВЕРОДВИНСКА</DocDelivPlace>\n        <INN>312891104230</INN>\n        <Insurance>189312891104230</Insurance>\n      </KeyData>\n      <ChangeData>\n        <LName>ПЕТРОВ</LName>\n        <FName>АНДРЕЙ</FName>\n        <MName>ЕГОРОВИЧ</MName>\n        <BDate>24.10.1980</BDate>\n        <BPlace>АРХАНГЕЛЬСКАЯ ОБЛАСТЬ ГОРОД СЕВЕРОДВИНСК</BPlace>\n        <DocCode>1</DocCode>\n        <DocNum>3591104230</DocNum>\n        <DocDelivDate>24.10.2004</DocDelivDate>\n        <DocDelivPlace>81 О/М Г. СЕВЕРОДВИНСКА</DocDelivPlace>\n        <INN>312891104230</INN>\n        <Insurance>189312891104230</Insurance>\n      </ChangeData>\n    </PARTNP>\n  </TBODY>\n</TOCKKI>'
        ];

      function setRequest(type) {
        var index = 0;
        if (type == 'a2a') index = 0;
        if (type == 'equifax') index = 1;
        if (type == 'ph') index = 2;
        if (type == 'upload') index = 3;
        if (type == 'monitoring') index = 4;
        if (type == 'ccch') index = 5;

        var currPath = document.location.href.substring(0, document.location.href.indexOf(document.location.pathname));

        var addrElem = document.getElementById('address');
        if (addrElem) addrElem.value = currPath + addresses[index];

        var reqElem = document.getElementById('request');
        if (reqElem) reqElem.value = requests[index];

        var sendBtn = document.getElementById('send');
        if (sendBtn) sendBtn.focus();
      }

      var timeoutValue = 120000;

      var asyncRequestWithPrevAbort = {

        req: null,

        timeoutDispatcher: function () {
          this.callback('', 'время ожидания истекло', this);
          delete this;
        },

        stateDispatcher: function () {
          try {
            if (this.readyState == 4) {
              if (this.status == 200 || this.status == 304) {
                this.callback(this.responseText, '', this);
              } else {
                this.callback('', this.statusText + ' (' + this.responseText + ')', this);
              }
              delete this;
            }
          } catch (e) {
            try {
              delete this;
            } catch (e) { }
          }
        },

        send: function (url, data, callbackFunc) {

          // надо прервать предыдущий запрос и начать текущий
          if (this.req) {
            try {
              this.req.abort();
            } catch (e) { }
            this.req = null;
          }

          this.req = new XMLHttpRequest();
          if (this.req) {
            this.req.onreadystatechange = this.stateDispatcher;
            this.req.ontimeout = this.timeoutDispatcher;
            this.req.open('POST', url, true);
            //this.req.setRequestHeader('Content-Language', 'en');
            this.req.setRequestHeader('Content-Language', 'ru');
            this.req.setRequestHeader('Content-Type', 'text/xml; charset=utf-8');
            //this.req.setRequestHeader('Async-Request', 'true');
            this.req.callback = callbackFunc;
            this.req.timeout = timeoutValue;
            try {
              this.req.send(data);
            }
            catch (e) {
              callbackFunc('', e.message, this.req);
              delete this.req;
              this.req = null;
            }
          } else {
            callbackFunc('', 'ошибка при инициализации объекта XMLHttpRequest', null);
          }

        }
      }

      var eventId;
      var start;
      var requestContinue = false;

      function eventHandler() {
        if (eventId) {
          window.clearTimeout(eventId);
          eventId = null;
        }
        if (requestContinue) {
          eventId = window.setTimeout(eventHandler, 105);
        }
        var elem = document.getElementById('request-time');
        if (elem) {
          elem.innerText = 'Время выполнения: ' + (((new Date()).valueOf() - start.valueOf())/1000).toFixed(3) + ' сек';
        }
      }

      function handleResult(response, error, requestObj) {
        try {
          var responseElem = document.getElementById('response');
          if (error) {
            responseElem.innerText = 'Ошибка: ' + error + '.';
          } else {
            responseElem.innerText = response;
          }
        } catch (e) { }
        requestContinue = false;
        eventHandler();
      }

      function sendRequest() {
        try {
          var address = document.getElementById('address').value;
          var text = document.getElementById('request').value;
          asyncRequestWithPrevAbort.send(address, text, handleResult);
          document.getElementById('response').value = 'Выполнение запроса...';
          requestContinue = true;
          start = new Date();
          eventHandler();
        }
        catch (e) {
          alert('Ошибка при выполнении запроса!\n' + e.description);
        }
      }

      function insertFormattedXml(response, error, requestObj) {
        try {
          var responseElem = document.getElementById('response');
          if (error) {
            responseElem.innerText = 'Ошибка: ' + error + '.';
          } else {
            responseElem.innerText = response;
          }
        } catch (e) { }
      }

      function formatOutput() {
        try {
          var text = document.getElementById('response').value;
          asyncRequestWithPrevAbort.send(document.location.href.substring(0, document.location.href.indexOf(document.location.pathname)) + '/A2A/format-xml.ashx', text, insertFormattedXml);
        }
        catch (e) {
          alert('Ошибка при выполнении запроса!\n' + e.description);
        }
      }

    </script>
  </head>
  <body onload="setRequest('a2a');">
    <div id="control">
      <div class="dev-line"></div>
      <div id="option-box">
        <a id="a2a" onclick="setRequest(this.id);">Запрос по ФЛ</a>
        <a id="equifax" onclick="setRequest(this.id);">В формате Эквифакс</a>
        <a id="ph" onclick="setRequest(this.id);">Запрос платежной истории</a>
        <a id="upload" onclick="setRequest(this.id);">Загрузка файла</a>
        <a id="monitoring" onclick="setRequest(this.id);">Запрос мониторинга</a>
        <a id="ccch" onclick="setRequest(this.id);">Отправка титульных частей в ЦККИ</a>
        <a style="display: none;">Запрос в ФНС</a>
        <a style="display: none;" id="test" onclick="setRequest(this.id);">Тест задержки</a>
      </div>
      <div id="address-box">
        <label class="label" for="address">Адрес запроса</label>
        <input id="address"></input>
      </div>
      <div id="request-box">
        <label class="label" for="request">Текст запроса</label>
        <textarea id="request" class="text-box" wrap="off"></textarea>
      </div>
      <input type="button" id="send" value="Выполнить запрос" onclick="sendRequest();"/>
      <div id="request-time"></div>
      <div id="response-box">
        <a id="format-ctrl" onclick="formatOutput();">форматировать</a>
        <label class="label" for="request">Ответ</label>
        <textarea id="response" class="text-box" wrap="off"></textarea>
      </div>
    </div>
  </body>
</html>
