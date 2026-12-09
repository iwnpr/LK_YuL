<?xml version="1.0" encoding="windows-1251"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:xs="http://www.w3.org/2001/XMLSchema" xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="msxsl">

  <xsl:output version="1.0" encoding="utf-8" method="html" indent="no" doctype-system="http://www.w3.org/TR/xhtml11/DTD/xhtml11.dtd" doctype-public="-//W3C//DTD XHTML 1.1//EN"/>

  <xsl:variable name="descr" select="/"/> 
  
  <xsl:variable name="lang-list" select="$descr/descr/list[@name='languages']"/> 
  
  <xsl:variable name="xsd">
    <xsl:variable name="schema" select="document(descr/@xsd)"/>
    <xsl:element name="{name(msxsl:node-set($schema)/*[1])}">
      <xsl:copy-of select="msxsl:node-set($schema)/*/*"/>
      <xsl:for-each select="msxsl:node-set($schema)/*/*[name()='xs:include']">
        <xsl:copy-of select="document(@schemaLocation)/*/*"/>
      </xsl:for-each>
    </xsl:element>
  </xsl:variable>

  <xsl:template match="/">
    
    <xsl:variable name="lang">
      <xsl:choose>
        <xsl:when test="(string(descr/@lang) != '') and (msxsl:node-set($lang-list)/r[c[text()=msxsl:node-set($descr)/descr/@lang]])"><xsl:value-of select="descr/@lang"/></xsl:when>
        <xsl:otherwise><xsl:value-of select="msxsl:node-set($lang-list)/r[1]/c[1]"/></xsl:otherwise>
      </xsl:choose>
    </xsl:variable>
    
    <html>
      <head>
        
        <meta http-equiv="X-UA-Compatible" content="IE=EmulateIE10" />
        
        <style id="styles" type="text/css">
          * {
          font-family: Arial;
          vertical-align: middle;
          }
          strong {
          vertical-align: baseline;
          }
          ul {
          list-style-type: disc;
          padding: 0;
          margin: 0;
          }
          ul, li {
          padding-left: 0;
          }
          li {
          font-weight: bold;
          margin-left: 1em;
          }
          table, tr, td, p {
          margin: 0px;
          padding: 0px;
          }
          p {
          display: block;
          }
          body, html {
          font-size: 11px;
          margin: 10px;
          min-width: 600px;
          }
          table, td , th {
          border-collapse: collapse;
          border: 0px none transparent;
          vertical-align: top;
          }

          table {
          margin-left: 20px;
          }
          table.e, table.list, tr, caption {
          page-break-inside: avoid;
          }

          table.e > tbody > tr > td {
          min-width: 15px;
          border-left: 1px solid transparent;
          }

          table.e > tbody > tr.space > td {
          border-bottom: 1px solid transparent;
          }


          table.e > tbody > tr > td.no-width {
          min-width: 0px;
          }


          table.e > tbody > tr.space-tr {
          height: 15px;
          }

          .elem {
          padding: 1px 5px 1px 5px;
          margin-left: -8px;
          margin-top: -10px;
          margin-bottom: 2px;
          border: solid 2px #6688AA;
          background-color: window;
          border-radius: 4px;
          }

          table.e > tbody > tr > td.line {
          border-left-color: #ddd;
          }

          table.e > tbody > tr > td.line.choice-vert {
          /*border-left-style: dotted;
          border-left-color: red;*/
          border-left-color: #c88;
          }

          table.e > tbody > tr > td.hor-line {
          border-bottom: solid 1px #ddd;
          }

          table.e > tbody > tr > td.hor-line.choice {
          /*border-bottom-style: dotted;
          border-bottom-color: red;*/
          border-bottom-color: #c88;
          }

          .hide {
          visibility: hidden;
          }
          .choice {
          border-color: #c88;
          border-style: solid;
          }
          .abs-pos {
          position: absolute;
          visibility: visible;
          }
          .txt, .type {
          margin-top: -9px;
          margin-bottom: 2px;
          padding: 1px 5px 1px 5px;
          border: solid 1px gray;
          background-color: window;
          border-radius: 4px;
          }
          .type {
          color: #006600;
          border-color: #006600;
          white-space: nowrap;
          }
          .value {
          font-weight: bold;
          }
          .descr-ref {
          color: gray;
          cursor: pointer;
          text-decoration: underline;
          }
          .descr-ref:hover {
          color: blue;
          }

          .node-ctrl {
          position: absolute;
          display: block;
          font-size: 0px;
          width: 7px;
          height: 7px;
          border: solid 1px black;
          margin-left: -21px;
          margin-top: -5px;
          background-color: window;
          cursor: pointer;
          border-radius: 2px;
          }

          .list-ctrl {
          position: absolute;
          display: block;
          font-size: 0px;
          width: 7px;
          height: 7px;
          border: solid 1px black;
          margin-left: -14px;
          margin-top: 2px;
          background-color: window;
          cursor: pointer;
          border-radius: 2px;
          }

          .node-collapse-space {
          position: absolute;
          width: 5px;
          height: 5px;
          border: 1px solid Window;
          z-index: 1;
          }

          table.node-collapse-ctrl {
          margin-left: 0px;
          margin-top: 0px;
          width: 7px;
          height: 7px;
          cursor: pointer;
          border: 1px solid Window;
          }

          table.node-collapse-ctrl td{
          height: 2px;
          width: 2px;
          }
          table.node-collapse-ctrl td.td-left-top {
          border-bottom: 1px solid black;
          border-right: 1px solid black;
          }
          table.node-collapse-ctrl td.td-bottom-right {
          border-top: 1px solid black;
          border-left: 1px solid black;
          }
          table.node-collapse-ctrl td.expanded {
          border-right-color: Window;
          border-left-color: Window;
          }

          .doc-title {
          margin: 10px 10px 20px 5px;
          border-bottom: solid 1px #446688;
          }

          .title-txt p {
          padding: 0px 5px 2px 5px;
          font-size: 18px;
          color: #446688;
          vertical-align: bottom;
          }

          .lang {
          text-align: right;
          vertical-align: bottom;
          padding-right: 10px;
          }

          .lang-caption {
          padding: 3px 15px 3px 3px;
          cursor: pointer;
          display: inline-block;
          }

          .lang-caption:hover {
          color: blue;
          }
          .lang-caption-text {
          text-decoration: underline;
          }

          .add {
          margin-top: 1px;
          border-top: 1px solid #CCCCCC;
          }

          .info {
          /*
          border-color: #0088FF;
          */
          color: #003366;
          border: 1px dotted Black;
          }

          .not-used, .not-found {
          color: red;
          }
          .no-info {
          color: #AAAAAA;
          }
          
          <xsl:for-each select="msxsl:node-set($lang-list)/r">
            .<xsl:value-of select="c[1]"/> {
              <xsl:if test="$lang != c[1]">display: none;</xsl:if>
            }
          </xsl:for-each>
          
          table.list {
            /*margin-bottom: 16px;*/
          }

          div.list-caption {
            text-align: left;
            padding-left: 4px;
            padding-top: 0;
            padding-bottom: 4px;
            font-size: 11px;
            font-weight: bold;
            color: #446688;
          }
          
          .list-caption {
            text-align: left;
            padding-bottom: 5px;
            font-size: 13px;
            font-weight: bold;
            color: #446688;
          }
          
          table.list th {
            vertical-align: middle;
            background-color: #DDEEFF;
            height: 18px;
          }
          table.list td {
            vertical-align: middle;
          }
          .list {
            border-collapse: collapse;
          }
          .list > tbody > tr > td, .list > tbody > tr > th {
            border: solid 1px #ddd;
            padding-left: 5px;
            padding-right: 5px;
          }
          sub {
            font-size: 9px;
          }
          b.l {
            padding-left: 15px;
          }
        </style>

        <xsl:if test="descr/@mode = 'edit'">
          <link rel="stylesheet" href="css/helper.css" type="text/css"/>
          <script src="jquery/jquery-2.1.0.min.js" type="text/javascript"></script>
          <script src="js/helper.js" type="text/javascript"></script>
        </xsl:if>

        <script id="scripts" type="text/javascript">
          var LangNames = [<xsl:for-each select="$descr/descr/list[@name='languages']/r"><xsl:if test="position() &gt; 1">, </xsl:if>'<xsl:value-of select="c[1]"/>'</xsl:for-each>];
          

          <![CDATA[

          function switchLanguage(lang) {
            //var elems = document.getElementsByTagName('P').concat(document.getElementsByTagName('DIV'));
            var elems = document.querySelectorAll("P,DIV");
            for (var i=0;i<elems.length;i++) {
              for (var j=0;j<LangNames.length;j++) {
                if (elems[i].className.substr(0, 2) == LangNames[j]) {
                  if (elems[i].className.substr(0, 2) == lang) {
                    elems[i].style.display = 'block';
                  } else {
                    elems[i].style.display = 'none';
                  }
                  break;
                }
              }
            }
            for (var j=0;j<LangNames.length;j++) {
              var elem = document.getElementById('lang-'+LangNames[j]);
              if (elem) {
                if (LangNames[j] == lang) {
                  elem.style.fontWeight = 'bold';
                } else {
                  elem.style.fontWeight = 'normal';
                }
              }
            }
          }

          function showList(listName) {
            var w = window.open('about:blank', '_blank', 'width=800, height=800, status=no, toolbar=yes, menubar=no, location=no, resizable=yes, scrollbars=yes');
            w.title = listName;
            var HTML = '<!DOCTYPE html>';
            var DataObj = document.getElementById(listName);
            var DataText = '';
            var CaptObj;
            var Capt = '';
            if (DataObj) {
              DataText = DataObj.outerHTML;
              if (DataObj.length > 0) CaptObj = DataObj.getElementsByTagName('CAPTION')[0];
            }
            if (CaptObj) {
              var CaptText = CaptObj.getElementsByTagName('P');
              for (var i=0;i<CaptText.length;i++) {
                if (CaptText[i].style.display != 'none') {
                  Capt = CaptText[i].innerText;
                  break;
                }
              }
            }
            
            HTML += 
              '<html><head><title>' +
              Capt + 
              '</title>' +
              document.getElementById('styles').outerHTML + 
              '</head><body>' + 
              DataText + 
              '</body></html>';
            w.document.write(HTML);
            
            var listCtrl = w.document.getElementById(listName).firstChild.firstChild.firstChild.firstChild;
            if (listCtrl.className == 'list-ctrl') listCtrl.style.display = 'none';
          }
          
          function nodeCtrlChange(elem, expand) {
            var tds = elem.getElementsByTagName('TD');
            if (expand) {
              tds[0].setAttribute('colspan', '2');
              tds[0].className = 'td-left-top expanded';
              tds[2].className = 'td-bottom-right expanded';
            } else {
              tds[0].removeAttribute('colspan');
              tds[0].className = 'td-left-top';
              tds[2].className = 'td-bottom-right';
            }            
          }
          
          function ShowChildren(elemCtrl, isList) {
            if (!isList) {
              var ChirdrenDiv = document.getElementById('ch-'+elemCtrl.id);
              if (ChirdrenDiv) {
                var childrenLine = elemCtrl.parentElement;
                if (ChirdrenDiv.style.display == 'none') {
                  ChirdrenDiv.style.display = '';
                  nodeCtrlChange(elemCtrl.lastChild, true);
                  if (childrenLine) childrenLine.style.borderLeftColor = '#ddd';
                } else {
                  ChirdrenDiv.style.display = 'none';
                  nodeCtrlChange(elemCtrl.lastChild, false);
                  if (childrenLine) childrenLine.style.borderLeftColor = 'transparent';
                }
              }
            } else {
              var listTable = elemCtrl.parentElement.parentElement.nextSibling;
              if (listTable.style.display == 'none') {
                listTable.style.display = '';
                nodeCtrlChange(elemCtrl.lastChild, true);
              } else {
                listTable.style.display = 'none';
                nodeCtrlChange(elemCtrl.lastChild, false);
              }
            }
          }
          
          ]]>

        </script>  

      </head>
      <body>

        <xsl:variable name="l" select="$descr/descr/list[@name='languages']"/>
        
        <div class="doc-title">
          <table style="width: 100%;">
            <tr>
              <td class="title-txt">
                <xsl:variable name="descr_node" select="$descr/descr/id[@name='schema-description']"/>
                <xsl:variable name="version" select="msxsl:node-set($xsd)/xs:schema/xs:element/xs:annotation/xs:documentation/version"/>
                <xsl:for-each select="$l/r">
                  <xsl:if test="$descr_node/d[@l=current()/c[1]]">
                    <p class="{c[1]}"><xsl:value-of select="$descr_node/d[@l=current()/c[1]]"/> (<xsl:value-of select="$descr/descr/id[@name='schema-version']/d[@l=current()/c[1]]"/><xsl:value-of select="concat(' ', $version)"/>)</p>
                  </xsl:if>
                </xsl:for-each>
              </td>
              <td class="lang">
                <xsl:for-each select="$l/r">
                  <span class="lang-caption"><span id="lang-{c[1]}" class="lang-caption-text" onclick="switchLanguage('{c[1]}');">
                    <xsl:if test="c[1] = $lang"><xsl:attribute name="style">font-weight: bold;</xsl:attribute></xsl:if>
                    <xsl:value-of select="c[2]"/>
                  </span></span>
                </xsl:for-each>
              </td>
            </tr>
          </table>
        </div>
        
        <div id="data-marker">
          <xsl:variable name="elems">
            <xsl:for-each select="msxsl:node-set($xsd)/xs:schema/xs:element[1]"><xsl:call-template name="findElements"><xsl:with-param name="level" select="0"/></xsl:call-template></xsl:for-each>
          </xsl:variable>

          <xsl:variable name="ordered-elems">
            <xsl:for-each select="msxsl:node-set($elems)/r[@level=1]"><xsl:call-template name="order-elems"/></xsl:for-each>
          </xsl:variable>
          
          <xsl:for-each select="msxsl:node-set($ordered-elems)"><xsl:call-template name="view-elems"/></xsl:for-each>
        </div>
        
        
        <xsl:if test="count($descr/descr/list[string(@invisible)='']) &gt; 0">
          <div class="doc-title">
            <table style="width: 100%;">
              <tr>
                <td class="title-txt">
                  <xsl:for-each select="$descr/descr/list[@name='serve-words']/r[6]/c[1]/d">
                    <xsl:variable name="w" select="current()"/>
                    <xsl:for-each select="$descr/descr/list[@name='languages']/r">
                      <xsl:if test="$w/@l = current()/c[1]">
                        <p class="{c[1]}"><xsl:value-of select="$w"/></p>
                      </xsl:if>
                    </xsl:for-each>
                  </xsl:for-each>
                </td>
              </tr>
            </table>
          </div>
        </xsl:if>

        <xsl:for-each select="$descr/descr/list[string(@invisible)='']">
          <xsl:variable name="dn" select="current()"/>

          <div id="{$dn/@name}">

            <table class="list">
              
              <caption>
                <div class="list-caption">
                  <div class="list-ctrl" onmousedown='ShowChildren(this, true);'><div class="node-collapse-space"></div><table class="node-collapse-ctrl"><tbody><tr><td colspan="2" class="td-left-top expanded"></td></tr><tr><td></td><td class="td-bottom-right expanded"></td></tr></tbody></table></div>
                  <xsl:for-each select="$descr/descr/list[@name='languages']/r">
                    <xsl:if test="$dn/d[@l=current()/c[1]]">
                      <nobr>
                        <p class="{c[1]}">
                	        <span id="{$dn/@id}" style="text-transform: capitalize;"><xsl:if test="$dn/@id"><xsl:value-of select="$descr/descr/list[@name='serve-words']/r[1]/c[1]/d[@l=current()/c[1]]"/><xsl:value-of select="concat(' №', $dn/@id, '. ')"/></xsl:if></span>
                          <span><xsl:value-of select="$dn/d[@l=current()/c[1]]"/></span>
                        </p>
                      </nobr>
                    </xsl:if>
                  </xsl:for-each>
                </div>
              </caption>
              
              <xsl:for-each select="$dn/h">
                <tr>
                  <xsl:for-each select="c">
                    <th class="list">
                      <xsl:variable name="dh" select="current()"/>
                      <xsl:for-each select="$l/r">
                        <xsl:if test="$dh/d[@l=current()/c[1]]">
                          <div class="{c[1]}"><xsl:copy-of select="$dh/d[@l=current()/c[1]]/node()"/></div>
                        </xsl:if>
                      </xsl:for-each>
                    </th>
                  </xsl:for-each>
                </tr>
              </xsl:for-each>
              <xsl:for-each select="$dn/r">
                <tr>
                  <xsl:for-each select="c">
                    <xsl:variable name="pos" select="position()"/>
                    <td class="list">
                      <xsl:variable name="dh" select="current()"/>
                      <xsl:if test="$dn/h[1]/c[$pos]/@centered">
                        <xsl:attribute name="style">text-align: center;</xsl:attribute>
                      </xsl:if>
                      <xsl:for-each select="$l/r">
                        <xsl:if test="$dh/d[(@l=current()/c[1]) or not(@l)]">
                          <div class="{c[1]}"><xsl:copy-of select="($dh/d[(@l=current()/c[1]) or not(@l)])[1]/node()"/></div>
                        </xsl:if>
                      </xsl:for-each>
                    </td>
                  </xsl:for-each>
                </tr>
              </xsl:for-each>
              <tr><td colspan="{count($dn/h[1]/c)}" style="height: 16px; visibility: hidden; border: 0px none transparent;"></td></tr>
            </table>
          </div>
          
        </xsl:for-each>

        <xsl:if test="descr/@mode = 'edit'">
          <script type="text/javascript">initEditor();</script>
        </xsl:if>

      </body>
    </html>
  </xsl:template>


  <xsl:template name="findElements">
    <xsl:param name="level"/>
    <xsl:param name="path"/>
    <xsl:param name="typeInfo"/>
    <xsl:param name="req-min-max"/>
    <xsl:param name="under-choice-param"/>

    <xsl:variable name="elemID">
      <xsl:choose>
        <xsl:when test="((name() = 'xs:attribute') or (name() = 'xs:element')) and (@name)">
          <xsl:value-of select="concat($path, '/', @name)"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="$path"/>
        </xsl:otherwise>
      </xsl:choose>
    </xsl:variable>
      
    <xsl:variable name="increment">
      <xsl:choose>
        <xsl:when test="((name() = 'xs:attribute') or (name() = 'xs:element')) and (@name)">
          <xsl:value-of select="1"/>
        </xsl:when>
        <xsl:otherwise>
          <xsl:value-of select="0"/>
        </xsl:otherwise>
      </xsl:choose>
    </xsl:variable>

    <xsl:variable name="req">
      <xsl:choose>
        <xsl:when test="@use = 'required'">1</xsl:when>
        <xsl:otherwise>
          <xsl:choose>
            <xsl:when test="name() = 'xs:attribute'">0</xsl:when>
            <xsl:otherwise>x</xsl:otherwise>
          </xsl:choose>
        </xsl:otherwise>
      </xsl:choose>
    </xsl:variable>
    
    <xsl:variable name="min">
      <xsl:choose>
        <xsl:when test="@minOccurs"><xsl:value-of select="@minOccurs"/></xsl:when>
        <xsl:otherwise>
          <xsl:choose>
            <xsl:when test="name() = 'xs:element'">1</xsl:when>
            <xsl:otherwise>x</xsl:otherwise>
          </xsl:choose>
        </xsl:otherwise>
      </xsl:choose>
    </xsl:variable>
    
    <xsl:variable name="max">
      <xsl:choose>
        <xsl:when test="@maxOccurs"><xsl:value-of select="@maxOccurs"/></xsl:when>
        <xsl:otherwise>
          <xsl:choose>
            <xsl:when test="name() = 'xs:element'">1</xsl:when>
            <xsl:otherwise>x</xsl:otherwise>
          </xsl:choose>
        </xsl:otherwise>
      </xsl:choose>
    </xsl:variable>

    <xsl:variable name="typeHtml">
      <xsl:if test="((name() = 'xs:attribute') or (name() = 'xs:element')) and (@name)">
        <xsl:copy-of select="$typeInfo"/>
      </xsl:if>
      <xsl:if test="name() = 'xs:enumeration'">
         <xsl:if test="position() = 1"><span>(</span><span class="value"><xsl:value-of select="@value"/></span></xsl:if>
         <xsl:if test="position() &gt; 1"><span>,</span><span class="value"><xsl:value-of select="@value"/></span></xsl:if>
         <xsl:if test="position() = last()"><span>)</span></xsl:if>
      </xsl:if>
      <xsl:if test="name() = 'xs:minLength'"><span>[</span><span><xsl:value-of select="@value"/></span><span>..</span><xsl:if test="count(../xs:maxLength) = 0"><span>]</span></xsl:if></xsl:if>
      <xsl:if test="name() = 'xs:maxLength'"><xsl:if test="count(../xs:minLength) = 0"><span>[..</span></xsl:if><span><xsl:value-of select="@value"/></span><span>]</span></xsl:if>
      <xsl:if test="name() = 'xs:pattern'"><span>"<xsl:value-of select="@value"/>"</span></xsl:if>
      <xsl:if test="(count(/xs:schema/*[@name=current()/@type])+count(/xs:schema/*[@name=current()/@base])) = 0">
        <xsl:variable name="elemType" select="normalize-space(substring-after(concat(@type, @base), 'xs:'))"/>
        <xsl:if test="$elemType != ''"><span class="value"><xsl:value-of select="$elemType"/></span></xsl:if>
      </xsl:if>
    </xsl:variable>

    <xsl:variable name="under-choice">
      <xsl:if test="name() != 'xs:element'">
        <xsl:if test="(name() = 'xs:choice') or ($under-choice-param = 'yes')">yes</xsl:if>
      </xsl:if>
    </xsl:variable>

    <xsl:variable name="choice-position">
      <xsl:if test="(name() = 'xs:element') and (parent::*[name() = 'xs:choice'])">
        <xsl:choose>
          <xsl:when test="position() = 1">first</xsl:when>
          <xsl:when test="position() = last()">last</xsl:when>
          <xsl:otherwise>intermediate</xsl:otherwise>
        </xsl:choose>
      </xsl:if>
    </xsl:variable>
    
    <xsl:for-each select="/xs:schema/*[@name=current()/@ref]">
      <xsl:call-template name="findElements">
        <xsl:with-param name="level" select="$level+$increment"/>
        <xsl:with-param name="path" select="$elemID"/>
        <xsl:with-param name="typeInfo" select="$typeHtml"/>
        <xsl:with-param name="req-min-max" select="concat($req, '-', $min, '-', $max)"/>
        <xsl:with-param name="under-choice-param" select="$under-choice-param"/>
      </xsl:call-template>
    </xsl:for-each>

    <xsl:for-each select="/xs:schema/*[@name=current()/@base]">
      <xsl:call-template name="findElements">
        <xsl:with-param name="level" select="$level+$increment"/>
        <xsl:with-param name="path" select="$elemID"/>
        <xsl:with-param name="typeInfo" select="$typeHtml"/>
        <xsl:with-param name="under-choice-param" select="$under-choice"/>
      </xsl:call-template>
    </xsl:for-each>

    <xsl:call-template name="dispathElem">
      <xsl:with-param name="level" select="$level+$increment"/>
      <xsl:with-param name="parent-path" select="$path"/>
      <xsl:with-param name="typeInfo" select="$typeHtml"/>
      <xsl:with-param name="req-min-max">
        <xsl:choose>
          <xsl:when test="$req-min-max">
            <xsl:value-of select="$req-min-max"/>
          </xsl:when>
          <xsl:otherwise>
            <xsl:value-of select="concat($req, '-', $min, '-', $max)"/>
          </xsl:otherwise>
        </xsl:choose>
      </xsl:with-param>
      <xsl:with-param name="elemID" select="substring-after($elemID, '/')"/>
      <xsl:with-param name="under-choice-param" select="$under-choice-param"/>
      <xsl:with-param name="choice-position" select="$choice-position"/>
    </xsl:call-template>

    <xsl:for-each select="/xs:schema/*[@name=current()/@type]">
      <xsl:call-template name="findElements">
        <xsl:with-param name="level" select="$level+$increment"/>
        <xsl:with-param name="path" select="$elemID"/>
        <xsl:with-param name="typeInfo" select="$typeHtml"/>
        <xsl:with-param name="under-choice-param" select="$under-choice"/>
      </xsl:call-template>
    </xsl:for-each>


    <xsl:for-each select="*">
      <xsl:call-template name="findElements">
        <xsl:with-param name="level" select="$level+$increment"/>
        <xsl:with-param name="path" select="$elemID"/>
        <xsl:with-param name="under-choice-param" select="$under-choice"/>
      </xsl:call-template>
    </xsl:for-each>

  </xsl:template>


  <xsl:template name="dispathElem">
    <xsl:param name="level"/>
    <xsl:param name="parent-path"/>
    <xsl:param name="elemID"/>
    <xsl:param name="typeInfo"/>
    <xsl:param name="req-min-max"/>
    <xsl:param name="under-choice-param"/>
    <xsl:param name="choice-position"/>

    <xsl:if test="((name() = 'xs:attribute') or (name() = 'xs:element')) and (@name)">
      <r level="{$level}" req-min-max="{$req-min-max}" path="{$elemID}" parent-path="{substring-after($parent-path, '/')}">

        <xsl:if test="string($choice-position) != ''">
          <xsl:attribute name="choice-position"><xsl:value-of select="$choice-position"/></xsl:attribute>
        </xsl:if>

        <xsl:variable name="descr-node" select="$descr/descr/id[((@name=(current()/@name)) and contains($elemID, concat(@path, current()/@name))) or ((@name=(current()/@name)) and not(@path))]"/>

        <xsl:variable name="is-element">
          <xsl:if test="name() = 'xs:attribute'">0</xsl:if>
          <xsl:if test="name() = 'xs:element'">1</xsl:if>
        </xsl:variable>
        
        <xsl:attribute name="name"><xsl:if test="name() = 'xs:attribute'">@</xsl:if><xsl:value-of select="@name"/></xsl:attribute>
        <xsl:attribute name="type"><xsl:value-of select="$is-element"/></xsl:attribute>
        <xsl:if test="string($under-choice-param) != ''"><xsl:attribute name="is-choice"><xsl:value-of select="$under-choice-param"/></xsl:attribute></xsl:if>

        <inclusion>
          <xsl:variable name="req" select="substring-before($req-min-max, '-')"/>
          <xsl:variable name="min" select="substring-before(substring-after($req-min-max, concat($req, '-')), '-')"/>
          <xsl:variable name="max" select="substring-after($req-min-max, concat($req, '-', $min, '-'))"/>

          <xsl:for-each select="$lang-list/r">
            <xsl:variable name="lang" select="current()/c[1]"/>
            <p class="{$lang}">
              <xsl:variable name="max-html">
                <xsl:choose>
                  <xsl:when test="$max = 'unbounded'"><xsl:copy-of select="$descr/descr/list[@name='serve-words']/r[4]/c[1]/d[@l=$lang]/node()"/></xsl:when>
                  <xsl:when test="$max &gt; 1"><xsl:copy-of select="$descr/descr/list[@name='serve-words']/r[5]/c[1]/d[@l=$lang]/node()"/><xsl:value-of select="$max"/></xsl:when>
                </xsl:choose>
              </xsl:variable>
              <xsl:variable name="inclusion">
                <xsl:choose>
                  <xsl:when test="($req = 1) or ($min &gt; 0)"><b><xsl:copy-of select="$descr/descr/list[@name='serve-words']/r[2]/c[1]/d[@l=$lang]/node()"/><xsl:copy-of select="$max-html"/></b></xsl:when>
                  <xsl:otherwise><xsl:copy-of select="$descr/descr/list[@name='serve-words']/r[3]/c[1]/d[@l=$lang]/node()"/><xsl:copy-of select="$max-html"/></xsl:otherwise>
                </xsl:choose>
              </xsl:variable>
              <xsl:choose>
                <xsl:when test="string($under-choice-param) != ''"><nobr><b><xsl:copy-of select="$descr/descr/list[@name='serve-words']/r[8]/c[1]/d[@l=$lang]/node()"/></b> (<xsl:copy-of select="$inclusion"/>)</nobr></xsl:when>
                <xsl:otherwise><xsl:copy-of select="$inclusion"/></xsl:otherwise>
              </xsl:choose>
            </p>
          </xsl:for-each>
        </inclusion>

        <xsl:if test="$descr-node">
          <description>
            <xsl:if test="count($descr-node) &gt; 1">
              <p class="ru" style="color: red;"><b>некорректное описание</b></p>
            </xsl:if>
            
            <xsl:for-each select="$lang-list/r">
              <xsl:variable name="lang" select="current()/c[1]"/>
              <xsl:choose>
                <xsl:when test="string($descr-node/d[@l=$lang]) != ''">
                  <p class="{$lang}"><xsl:copy-of select="$descr-node/d[@l=$lang]/node()"/></p>
                </xsl:when>
                <xsl:otherwise>
                  <p class="{$lang} no-info"><xsl:copy-of select="$descr/descr/list[@name='serve-words']/r[7]/c[1]/d[@l=$lang]/node()"/></p>
                </xsl:otherwise>
              </xsl:choose>
              <xsl:if test="$descr-node/add[@l=current()/c[1]]">
                <xsl:for-each select="$descr-node/add[@l=$lang]">
                  <p class="{$lang} add"><xsl:copy-of select="./node()"/></p>
                </xsl:for-each>
              </xsl:if>
            </xsl:for-each>
          </description>
        </xsl:if>

        <xsl:if test="not($descr-node)">
          <description>
            <xsl:for-each select="msxsl:node-set($descr)/descr/list[@name='serve-words']/r[9]/c[1]/d">
              <p class="{@l}" style="color: red;"><b><xsl:value-of select="."/></b></p>
            </xsl:for-each>
          </description>
        </xsl:if>


        <xsl:if test="$descr-node/@listId">
          <reference>
            <xsl:for-each select="$lang-list/r">
              <xsl:variable name="lang" select="current()/c[1]"/>
              <p class="{$lang}"><span class="descr-ref" onmousedown="showList('{$descr-node/@listId}');"><xsl:copy-of select="$descr/descr/list[@name='serve-words']/r[1]/c[1]/d[@l=$lang]/node()"/><xsl:value-of select="concat(' №', $descr/descr/list[@name=$descr-node/@listId]/@id)"/></span></p>
            </xsl:for-each>
          </reference>  
        </xsl:if>

        <xsl:if test="$descr/descr/@mode = 'edit'">
          <description-node>
            <xsl:copy-of select="$descr-node"/>
          </description-node>
        </xsl:if>
        
        
      </r>
    </xsl:if>

    <xsl:if test="string($typeInfo) != ''">
      <t path="{$elemID}"><xsl:copy-of select="$typeInfo"/></t>
    </xsl:if>

  </xsl:template>

  <xsl:template name="order-elems">
    <l>
      <xsl:attribute name="id"><xsl:value-of select="position()"/></xsl:attribute>
      <xsl:copy-of select="@*|*"/>

      <xsl:variable name="t">
        <xsl:copy-of select="following-sibling::t[@path = current()/@path]/*"/>
      </xsl:variable>
      <xsl:if test="string($t) != ''">
        <type-info>
          <xsl:variable name="t-1">
            <xsl:for-each select="msxsl:node-set($t)/*">
              <xsl:choose>
                <xsl:when test="@*"><xsl:copy-of select="."/></xsl:when>
                <xsl:otherwise><xsl:value-of select="."/></xsl:otherwise>
              </xsl:choose>
            </xsl:for-each>
          </xsl:variable>
          <xsl:for-each select="msxsl:node-set($t-1)/node()">
            <xsl:choose>
              <xsl:when test="name()!=''"><xsl:copy-of select="."/></xsl:when>
              <xsl:otherwise>
                <span>
                  <xsl:choose>
                    <xsl:when test="contains(., '..][..')"><xsl:value-of select="concat(substring-before(., '..][..'), '..', substring-after(., '..][..'))"/></xsl:when>
                    <xsl:otherwise><xsl:value-of select="."/></xsl:otherwise>
                  </xsl:choose>
                </span>
              </xsl:otherwise>
            </xsl:choose>
          </xsl:for-each>
        </type-info>
      </xsl:if>


      <xsl:for-each select="following-sibling::*[@parent-path = current()/@path]">
        <xsl:sort select="@type" data-type="number"/>
        <xsl:call-template name="order-elems"/>
      </xsl:for-each>
    </l>
  </xsl:template>

  <xsl:template name="view-elems">
    <xsl:for-each select="l">
      <table class="e">
        <tbody>
          <xsl:call-template name="view-elem-tr"><xsl:with-param name="type" select="'space'"/></xsl:call-template>
          <xsl:call-template name="view-elem-tr"><xsl:with-param name="type" select="'data'"/></xsl:call-template>
        </tbody>
      </table>

      <div class="children" id="ch-{translate(@path, '/', '-')}">
        <xsl:call-template name="view-elems"/>
      </div>  
        
    </xsl:for-each>
  </xsl:template>

  <xsl:template name="view-elem-tr">
    <xsl:param name="type"/>
    
      <xsl:variable name="under-choise"><xsl:if test="@is-choice = 'yes'"> choice</xsl:if></xsl:variable>
    
      <tr>
        <xsl:if test="$type = 'space'"><xsl:attribute name="class">space-tr</xsl:attribute></xsl:if>
        
        <xsl:for-each select="ancestor::l">
          <td>
            <xsl:attribute name="class">
              <xsl:if test="following-sibling::l">line</xsl:if>
              <xsl:if test="(@is-choice = 'yes') and (@choice-position != 'last')">  choice-vert</xsl:if>
            </xsl:attribute>
          </td>
        </xsl:for-each>

        <td>
          <xsl:attribute name="class">
            <xsl:if test="$type = 'space'">hor-line</xsl:if>
            <xsl:if test="(following-sibling::l) or (($type = 'space') and (parent::l))"> line</xsl:if>
            <xsl:value-of select="concat(' ', $under-choise)"/>
            <xsl:if test="(@choice-position = 'intermediate') or (($type = 'space') and (@choice-position = 'last')) or (($type = 'data') and (@choice-position = 'first'))"> choice-vert</xsl:if>
          </xsl:attribute>
        </td>

        <xsl:variable name="name-html">
          <xsl:choose>
            <xsl:when test="@type = 0"><xsl:value-of select="@name"/></xsl:when>
            <xsl:otherwise><b><xsl:value-of select="@name"/></b></xsl:otherwise>
          </xsl:choose>
        </xsl:variable>
        <td>
          <xsl:if test="l and ($type = 'data')">
            <xsl:attribute name="class">line</xsl:attribute>
            <div id="{translate(@path, '/', '-')}" class="node-ctrl" onmousedown="ShowChildren(this);"><div class="node-collapse-space"></div><table class="node-collapse-ctrl"><tbody><tr><td colspan="2" class="td-left-top expanded"></td></tr><tr><td></td><td class="td-bottom-right expanded"></td></tr></tbody></table></div>
          </xsl:if>
          <xsl:if test="$type = 'data'"><div class="elem abs-pos {$under-choise}"><xsl:copy-of select="$name-html"/></div><p class="hide"><xsl:copy-of select="$name-html"/></p></xsl:if>
        </td>

        <td><xsl:if test="$type = 'space'"><xsl:attribute name="class">hor-line</xsl:attribute></xsl:if></td>
        <td><xsl:if test="$type = 'data'"><div class="txt"><xsl:copy-of select="inclusion/*"/></div><!--<div class="descr-btm-spc"></div>--></xsl:if></td>
        
        <xsl:if test="type-info">
          <td><xsl:if test="$type = 'space'"><xsl:attribute name="class">hor-line</xsl:attribute></xsl:if></td>
          <td><xsl:if test="$type = 'data'"><div class="type"><xsl:copy-of select="type-info/*"/></div></xsl:if></td>
        </xsl:if>
        
        <xsl:if test="description/*">
          <td><xsl:if test="$type = 'space'"><xsl:attribute name="class">hor-line</xsl:attribute></xsl:if></td>
          <td><xsl:if test="$type = 'data'"><div class="txt info"><xsl:copy-of select="description/*"/></div></xsl:if></td>
        </xsl:if>

        <xsl:if test="reference">
          <td><xsl:if test="$type = 'space'"><xsl:attribute name="class">hor-line</xsl:attribute></xsl:if></td>
          <td><xsl:if test="$type = 'data'"><div class="txt"><xsl:copy-of select="reference/*"/></div></xsl:if></td>
        </xsl:if>

        <xsl:if test="$descr/descr/@mode = 'edit'">
          <td class="edit-ctrl hidden">
            <xsl:if test="$type = 'data'"><div class="edit-ctrl-image"><xmp style="display: none;"><xsl:copy-of select="description-node"/></xmp></div></xsl:if>
          </td>
        </xsl:if>
        
      </tr>
    
  </xsl:template>
  
</xsl:stylesheet>