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
    </style>
    <script type="text/jscript">
      var
        addresses = ['/A2A/request.ashx', '/A2A/request.ashx', '/test/delay.ashx'];
     
      var
        requests = [
          '<?xml version="1.0" encoding="utf-8"?>\n<REQUEST>\n  <HEADER>\n    <UserID>1</UserID>\n    <UserDescription>БРС</UserDescription>\n  </HEADER>\n  <BODY>\n    <RequestAttributes id="22122">\n      <ResponseCapabilities CreditReportDetalization="3" getPaymentHistory="1" />\n    </RequestAttributes>\n    <Phone ID="1" Number="9063013871" />\n  </BODY>\n</REQUEST>',
          '<?xml version="1.0" encoding="utf-8"?>\n<REQUEST>\n  <HEADER>\n    <UserID>1</UserID>\n    <UserDescription>БРС</UserDescription>\n  </HEADER>\n  <BODY>\n    <RequestAttributes id="22122">\n      <ResponseCapabilities CreditReportDetalization="3" getRating3="true" />\n      <Reason CustomerClaimCreditLimit="10000000.00" CurrencyID="810" CurrencyCaption="RUB" ID="5" Text="Заявка клиента на получение ипотечного кредита" />\n    </RequestAttributes>\n    <NaturalPersonSubject Gender="2" BirthDate="13.12.1965" BirthPlace="город Медянск" MaritalStatus="8">\n      <Title LastName="Иванов" FirstName="Петр" MiddleName="Сергеевич" />\n      <IdentificationDocument DocTypeID="1" DocSer="4503" DocNum="866908" DocDate="01.11.2002" DocDelivInstName="Бызовским ОВД гор.Нижнекамска РТ" DocDelivInstCode="162020" />\n      <IdentificationDocument DocTypeID="1" DocSer="5588" DocNum="654321" DocDate="01.01.2001"/>\n      <Employer>\n        <Title>\n          <Name FullName="Закрытое акционерное общество «Банк Русский Стандарт»" ShortName="ЗАО «Банк Русский Стандарт»"/>\n          <IndividualTaxpayerNumber>7707056547</IndividualTaxpayerNumber>\n          <PrimaryStateRegistrationNumber>1027739210630</PrimaryStateRegistrationNumber>\n        </Title>\n        <Address>\n          <Caption ID="5" Text="Адрес места нахождения"/>\n          <Region ID="77"/>\n          <StreetAddress HouseNum="36">\n            <Street Caption="Ткацкая" Ext="ул"/>\n          </StreetAddress>\n        </Address>\n        <Phone ID="10" Text="Телефон на сайте" Number="4957480748"/>\n      </Employer>\n    </NaturalPersonSubject>\n  </BODY>\n</REQUEST>',
          ''
        ];

      function setRequest(type) {
        var index = 0;
        if (type == 'ph') index = 0;
        if (type == 'a2a') index = 1;
        if (type == 'test') index = 2;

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
                this.callback('', this.statusText, this);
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

    </script>
  </head>
  <body onload="setRequest('ph');">
    <div id="control">
      <div class="dev-line"></div>
      <div id="option-box">
        <a id="ph" onclick="setRequest(this.id);">Запрос платежной истории</a>
        <a id="a2a" onclick="setRequest(this.id);">Запрос по ФЛ</a>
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
        <label class="label" for="request">Ответ</label>
        <textarea id="response" class="text-box" wrap="off"></textarea>
      </div>
    </div>
  </body>
</html>
