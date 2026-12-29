<%@ Page language="c#" Codebehind="payment.aspx.cs" AutoEventWireup="True" Inherits="transactions.payment" %>
<%@ Register TagPrefix="uc1" TagName="Menu" Src="Menu.ascx" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML 
XMLNS:KESCO>
  <HEAD>
		<title>фин</title>
		<meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR">
		<meta content="C#" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
  </HEAD>
	<body MS_POSITIONING="GridLayout">
		<script language="javascript">
<!--

var p_srv='<%=System.Configuration.ConfigurationSettings.AppSettings["URI_person_srv"]%>';
var s_srv='<%=System.Configuration.ConfigurationSettings.AppSettings["URI_store_srv"]%>';
var d_srv='<%=System.Configuration.ConfigurationSettings.AppSettings["URI_doc_srv"]%>';
var r_srv='<%=System.Configuration.ConfigurationSettings.AppSettings["URI_resource_srv"]%>';

var p_urlForm='<%=System.Configuration.ConfigurationSettings.AppSettings["URI_person_form"]%>';
var p_url='<%=System.Configuration.ConfigurationSettings.AppSettings["URI_person_search"]%>';


function _deleteDocument()
{

	if (!confirm("¬ы уверены, что хотите удалить фин. операцию??")) return;
	if (vID = kescoParams_get('id'))
			id = vID[2];
	
	document.all["btnDelete"].disabled=true;
	
	
	var obj=wsdirect('srv.asmx','Delete',new Array('id',id));
	if (obj.error) alert(obj.errorMsg);
	
	window.opener = this;
	window.close();	
	
}

function _saveDocument()
	{
		id=0;
		//alert(wsdirectCollectValues("columnName","value", "dbType"));
		if (!checkNecessaryFields()) return;
		
		if (document.getElementById('п«айм').style.display == 'block' && !document.getElementById('пѕолучение').checked && !document.getElementById('пѕроцент').checked)
		{
			alert("Ќеобходимо выбрать тип операции по займу/кредиту.");
			return;
		}
		
		if (document.all["пѕлательщик—клад"].value == document.all["пѕолучатель—клад"].value && document.all["пѕолучатель—клад"].value!="")
		{
			alert("ѕроверьте заполнение счетов.");
			return;
		}
		
		if (document.all["пѕлательщик—клад"].value == document.all["пѕолучатель—клад"].value && document.all["пѕолучатель—клад"].value=="")
			if (!confirm("¬ы уверены, что хотите оставить счета организаций незаполнеными??"))
			{
				document.all["пѕлательщик—клад"].setFocus();
				return;
			}
				
		
		if (document.all["пƒокумент3"].value == "")
			if (!confirm('¬ы уверены, что хотите оставить "ƒокумент подтверждени€ оплаты" незаполненым??'))
			{
				document.all["пƒокумент3"].setFocus();
				return;
			}
		
		if (vID = kescoParams_get('id'))
			id = vID[2];
			
		document.all["btnSave"].disabled=true;
		
		var obj=wsdirect('srv.asmx','Save',new Array('id',id,'data',wsdirectCollectValues("columnName","value", "dbType")));
		if (obj.error) alert(obj.errorMsg);	
		else kescoWindow_navigate("payment.aspx?id="+obj.value+(dv = kescoParams_get('docview')?"&docView=yes":""));
		document.all["btnSave"].disabled=false;
	}
//-->
		</script>
		<form method="post" runat="server">
            <input id="п од“ипа“ранзакции" type="hidden" value="1" columnName=" од“ипа“ранзакции" dbType="8" runat =server/>
			<table width="100%">
				<tr>
					<td colSpan="3"><uc1:menu id="Menu1" runat="server"></uc1:menu><br>
						<br>
					</td>
				</tr>
				<tr>
					<td align="right" width="5%"><nobr>—лужебна€ записка</nobr></td>
                    <td width="30%" colspan="2"><INPUT id="пƒокумент1" style="WIDTH: 100%" type="hidden" name="пƒокумент" runat="server" dbType="8" columnName=" одƒокументаќсновани€" kescoType="select" allownulls="true" funcCount="Search" funcCaption="GetCaption"/></td>
				</tr>
				<tr>
					<td align="right" width="5%"><nobr>ƒокумент подтверждени€ оплаты</nobr></td>
                    <td width="30%" colspan="2"><INPUT id="пƒокумент3" style="WIDTH: 100%" type="hidden" name="пƒокумент" runat="server" dbType="8" columnName=" одƒокументаѕодтверждени€" kescoType="select" allownulls="true" funcCount="Search" funcCaption="GetCaption"/></td>
				</tr>

				<tr>
					<td align="right" width="5%"><nobr>ƒоговор</nobr></td>
                    <td width="30%" colspan="2"><INPUT id="пƒокумент4" style="WIDTH: 100%" type="hidden" name="пƒокумент" runat="server" dbType="8" columnName=" одƒокументаƒоговора" kescoType="select" allownulls="true" funcCount="Search" funcCaption="GetCaption"/></td>
				</tr>
				<tr>
					<td align="right" width="5%"><nobr>ѕриложение к договору</nobr></td>
                    <td width="30%" colspan="2"><INPUT id="пƒокумент5" style="WIDTH: 100%" type="hidden" name="пƒокумент" runat="server" dbType="8" columnName=" одƒокументаѕриложени€" kescoType="select" allownulls="true" funcCount="Search" funcCaption="GetCaption"/></td>
				</tr>
				<tr>
					<td colSpan="3"></td>
				</tr>
				<tr>
					<td colSpan="3">
                        <INPUT id="п–есурс" type="hidden" dbType="8" columnname=" од–есурса" name="п–есурс" runat ="server"/>
						<table id=п«айм style ="DISPLAY: none" runat =server>
							<tr>
								<td>
									<input id=пѕроцент type=radio onclick=clkRadio() name=btns>ќплата процентов
									<input id=пѕолучение type=radio onclick=clkRadio() name=btns>ѕолучение/возврат займа
								</td>
							</tr>
						</table>
						<table width="100%">
							<tr>
								<td align="right" width="125">ƒата</td>
                                <td colSpan="3"><INPUT id="пƒата" tabIndex="5" type="hidden" name="пƒќ" runat="server" dbType="4" kescoType="date" allownulls="false" caption="дата"/></td>
							</tr>
							<tr>
								<td align="right">—умма</td>
                                <td colSpan="3"><INPUT id="п—умма" tabIndex="2" type="hidden" name="п—умма" runat="server" dbType="9" kescoType="float" allownulls="false" caption="сумма"/></td>
							</tr>
							<tr>
								<td align="right">¬алюта</td>
                                <td><INPUT id="п¬алюта" tabIndex="3" type="hidden" name="п¬алюта" runat="server" dbType="8" kescoType="list"/></td>
								<td id="tdRubltext" style="DISPLAY: none" align="left">в рубл€х</td>
                                <td id="tdRubl" style="DISPLAY: none"><INPUT id="п—умма–уб" tabIndex="4" type="hidden" name="п—умма–уб" runat="server" dbType="9" kescoType="float" allownulls="false" caption="сумма в рубл€х"/><INPUT id="п оличество" type="hidden" runat="server" dbType="9" columnName=" оличество"/></td>
							</tr>
						</table>
					</td>
				</tr>
				<tr>
					<td></td>
					<td align="center">ѕлательщик</td>
					<td align="center">ѕолучатель</td>
				</tr>
				<tr>
					<td align="right">Ќазвание</td>
                    <td><INPUT id="пѕлательщик" style="WIDTH: 100%" type="hidden" name="пѕлательщик" runat="server" dbType="8" kescoType="select" allownulls="false" caption="плательщик" funcCount="Search" funcCaption="GetFullName"/></td>
                    <td><INPUT id="пѕолучатель" style="WIDTH: 100%" type="hidden" name="пѕолучатель" runat="server" dbType="8" kescoType="select" allownulls="false" caption="получатель" funcCount="Search" funcCaption="GetFullName"/></td>
				</tr>
				<tr>
					<td align="right">—чЄт</td>
                    <td><INPUT id="пѕлательщик—клад" style="WIDTH: 100%" type="hidden" name="пѕлательщик—клад" runat="server" dbType="8" kescoType="select" allownulls caption="счет получател€" funcCount="Search" funcCaption="GetCaption_Keeper1"/></td>
                    <td><INPUT id="пѕолучатель—клад" style="WIDTH: 100%" type="hidden" name="пѕолучатель—клад" runat="server" dbType="8" kescoType="select" allownulls caption="счет получател€" funcCount="Search" funcCaption="GetCaption_Keeper1"/></td>
				</tr>
				<tr>
					<td align="right">ѕроект</td>
                    <td><INPUT id="п редитѕроект" style="WIDTH: 100%" type="hidden" name="п редитѕроект" runat="server" dbType="8" kescoType="select" allownulls caption=" редитѕроект" funcCount="Search" funcCaption="GetCaption"/></td>
                    <td><INPUT id="пƒебетѕроект" style="WIDTH: 100%" type="hidden" name="пƒебетѕроект" runat="server" dbType="8" kescoType="select" allownulls caption="ƒебетѕроект" funcCount="Search" funcCaption="GetCaption"/></td>
				</tr>
				<tr>
					<td colSpan="3"></td>
				</tr>
				<tr>
					<td align="right">ѕримечани€</td>
                    <td colSpan="2"><input id="пѕримечание" style="WIDTH: 100%" type="hidden" runat="server" dbType="22" kescoType="text"/></td>
				</tr>
				<tr>
					<td align="right" colSpan="3"><KESCO:UTCZONE><span id="changed"  runat="server"></span></KESCO:UTCZONE></td>
				</tr>
			</table>
			
			<br>
			<TABLE width="100%">
				<TR>
					<TD style="WIDTH: 155px"><INPUT id="btnSave" style='BACKGROUND: url(/Styles/save.gif) buttonface no-repeat left center; HEIGHT: 25px' onclick="if(document.activeElement==this) _saveDocument();" type="button" value="  —охранить"></TD>
					<TD align=right><INPUT id="btnDelete" style='BACKGROUND: url(/Styles/delete.gif) buttonface no-repeat left center; HEIGHT: 25px' onclick="if(document.activeElement==this) _deleteDocument();" type="button" value="  ”далить"></TD>
				</TR>
			</TABLE>
		</form>
		<script language="javascript">
<!--

_helpURL = 'p_help.htm';

function clkRadio()
{
	if (document.getElementById('пѕолучение').checked)
		document.getElementById('п од“ипа“ранзакции').value = 6;
	else if (document.getElementById('пѕроцент').checked)
		document.getElementById('п од“ипа“ранзакции').value = 1;
}

function фильтрƒоговора()
{
	_retString = "";
	if (document.getElementById('пƒокумент4').value != "")
		_retString = "docid="+document.getElementById('пƒокумент4').value;
	if (document.getElementById('пƒата').value != "")
		_retString += "&personvalidat="+document.getElementById('пƒата').value;
	return _retString;
}

function показать—умма–убли()
{
	//alert(document.getElementById('п од“ипа“ранзакции').value);
	if(id = kescoParams_get('id'))
	{
		if (document.getElementById('п од“ипа“ранзакции').value==6)
			document.getElementById('пѕолучение').checked = true;
		else
			document.getElementById('пѕроцент').checked = true;
	}	
	
	if (document.getElementById('п¬алюта').value == '183')
	{
		document.getElementById('tdRubl').style.display = 'none';
		document.getElementById('tdRubltext').style.display = 'none';
		document.getElementById('п—умма–уб').allownulls = true;
	}
	else
	{
		document.getElementById('tdRubl').style.display = 'block';
		document.getElementById('tdRubltext').style.display = 'block';
		document.getElementById('п—умма–уб').allownulls = false;
	}
	
	changeCurs();
}

var currentCurs = 1;

function changeCurs()
{
	document.getElementById('п оличество').value = document.getElementById('п—умма').value;
	document.getElementById('п–есурс').value = document.getElementById('п¬алюта').value;
	if (document.getElementById('пƒата').value == "") return;
	wsdirect('srv.asmx','getCurs',new Array('valID',document.getElementById('п¬алюта').value, 'date', document.getElementById('пƒата').value), setCurs);
}

function setCurs(rez)
{
	if (rez.value == "")	return;
	
	currentCurs = rez.value;

	document.getElementById('п—умма–уб').setValue(parseFloat(document.getElementById('п—умма').value)* parseFloat(currentCurs));
}

function init()
{
	
	wsdirect(r_srv,'GetCurrencyList',null, fillCurrensy);

	
	document.getElementById('пѕлательщик—клад').getSearchParams = фильтр—кладаѕлательщика;
	document.getElementById('пѕолучатель—клад').getSearchParams = фильтр—кладаѕолучател€;

	document.getElementById('пѕолучатель').AfterValueChanged = заполнениеѕроектаѕолучател€;
	document.getElementById('пѕлательщик').AfterValueChanged = заполнениеѕроектаѕлательщика;
	document.getElementById('пѕолучатель').getSearchParams = фильтрƒоговора;
	document.getElementById('пѕлательщик').getSearchParams = фильтрƒоговора;

	document.getElementById('пѕолучатель—клад').AfterValueChanged = заполнениеѕолучател€;
	document.getElementById('пѕлательщик—клад').AfterValueChanged = заполнениеѕлательщика;

	document.getElementById('пƒокумент1').getSearchParams = фильтрƒокументаќсновани€;

	document.getElementById('пƒокумент3').getSearchParams = фильтрƒокументаќсновани€;
	document.getElementById('пƒокумент4').getSearchParams = фильтрƒокументаќсновани€;
	document.getElementById('пƒокумент5').getSearchParams = фильтрƒокументаќсновани€;

	//alert(document.getElementById('пƒокумент5').getSearchParams);

	document.getElementById('пƒокумент1').AfterValueChanged = заполнение“ранзакции;
	//document.getElementById('пƒокумент2').AfterValueChanged = заполнение“ранзакции;
	document.getElementById('пƒокумент3').AfterValueChanged = заполнение“ранзакции;
	document.getElementById('пƒокумент4').AfterValueChanged = заполнение“ранзакции;
	document.getElementById('пƒокумент5').AfterValueChanged = заполнение“ранзакции;

	document.getElementById('п¬алюта').AfterValueChanged = показать—умма–убли;
	document.getElementById('пƒата').AfterValueChanged = changeCurs;
	document.getElementById('п—умма').AfterValueChanged = changeCurs;
	
	

	d = new Date();
	if (id = kescoParams_get('id'))
	{
		document.getElementById('п¬алюта').setValue(document.getElementById('п¬алюта').value);
		document.getElementById('п од“ипа“ранзакции').value0 = document.getElementById('п од“ипа“ранзакции').value;
		document.getElementById('п–есурс').value0 = document.getElementById('п–есурс').value;
	}
	else
	{
		document.getElementById('п¬алюта').setValue(183);
		document.getElementById('пƒата').setValue(d.getDate()+'.'+(d.getMonth()+1)+'.'+d.getFullYear());
		
		//alert(kescoParams_get('docID'));
		var obj=null;
		if (obj = kescoParams_get('docID'))
			obj = obj[2];
		else if(obj = kescoParams_get('sourceDocID'))
			obj = obj[2];
		if (obj != null)
			//document.getElementById('пƒокумент1').setValue(obj[2]);
			getDocData(obj);
	}
	
	//alert(22);
	
	показать—умма–убли();
	
	//fillTypes();
	//alert(33);
	
}

function fillCurrensy(rez)
{
	if (rez.value == "") return;
	
	var data=new ActiveXObject("Msxml2.DOMDocument.3.0");
	data.loadXML(rez.value);

	node = data.firstChild;
	
	var str = new String();
	//CollectGarbage();
	for(i=0;i<node.childNodes.length;i++)
		str  += (str.length==0?"":";")+ node.childNodes[i].getAttribute("ID") + ";" + node.childNodes[i].getAttribute("Symbol");

	document.getElementById('п¬алюта').setList(str);
	if (document.getElementById('п¬алюта').value=="")
		document.getElementById('п¬алюта').setValue(183);
}


function заполнение“ранзакции(obj)
{
	//document.getElementById('п«айм').style.display = 'none';
	
	if (docID = kescoParams_get('docID'))
		docID = docID[2];
	else if(docID = kescoParams_get('sourceDocID'))
		docID = docID[2];
	
	if (docID == obj.value) return;
	if (document.getElementById('пѕолучатель').value != '' && document.getElementById('пѕлательщик').value != '') return;
	//if (document.getElementById(obj.id).value == "") return;
	if (obj.value == "") return;
	getDocData(obj.value);
}

function getDocData(id)
{
	wsdirect(d_srv,'getData',new Array('id',id), заполнить, id);
}

function заполнить(rez, obj)
{
	if (rez.value == "") return;
	
	
	//alert(rez.value);
	//var obj = null;
	if (obj == null)
	{
		if (obj = kescoParams_get('docID'))
			obj = obj[2];
		else if(obj = kescoParams_get('sourceDocID'))
			obj = obj[2];
	}
	if (obj !=null)
	{
		var r=wsdirect('srv.asmx','checkDocPodtverzhdenie',new Array('docID',obj));
		if (r.error) alert(r.errorMsg);
		
		if (r.value=="1") 
			if (!confirm("¬ системе уже содержитс€ фин. операци€ с таким документом подтверждени€ оплаты. —оздадим ещЄ одну фин. операцию??")) 
				{window.opener = this; window.close();}
	}
	
	if ((parseInt(rez.type) >=2300 && parseInt(rez.type) < 2314) || parseInt(rez.type) == 2340)
		docType = 'ƒоговора';
	else
		docType = rez.type;
	//alert(rez.value + '-->');
	switch(docType)
	{
		case '2294': //—лужебка на руб оплату
			dt = fillControlsFromBASE(rez.value,' одЋицаƒќ: одЋица1; одЋицаѕќ—Ћ≈: одЋица2; од¬алюты: од–есурса1;—умма:Money1; од—кладаѕосле: од—клада1');
			if (obj != null) document.getElementById('пƒокумент1').setValue(obj);
			if (document.getElementById('пƒокумент4').value == "") //ƒоговора
			{
				if(nd = dt.selectSingleNode('DATA/LINKDOCS/DOC[(@type >= "2300" and @type < "2314") or @type = "2340"]'))
					document.getElementById('пƒокумент4').setValue(nd.getAttribute("docID"));
			}
			
			if (document.getElementById('пƒокумент5').value == "") //ѕриложени€
			{
				if(nd = dt.selectSingleNode('DATA/LINKDOCS/DOC[@type = "2324"]'))
					document.getElementById('пƒокумент5').setValue(nd.getAttribute("docID"));
			}
			break;
		case '2295': //—лужебка на вал оплату
			dt = fillControlsFromBASE(rez.value,' одЋицаƒќ: одЋица1; одЋицаѕќ—Ћ≈: одЋица2; од¬алюты: од–есурса2;—умма:Money1; од—кладаѕосле: од—клада1');
			if (obj != null) document.getElementById('пƒокумент1').setValue(obj);
			if (document.getElementById('пƒокумент4').value == "") //ƒоговора
			{
				if(nd = dt.selectSingleNode('DATA/LINKDOCS/DOC[(@type >= "2300" and @type < "2314") or @type = "2340"]'))
					document.getElementById('пƒокумент4').setValue(nd.getAttribute("docID"));
			}
			
			if (document.getElementById('пƒокумент5').value == "") //ѕриложени€
			{
				if(nd = dt.selectSingleNode('DATA/LINKDOCS/DOC[@type = "2324"]'))
					document.getElementById('пƒокумент5').setValue(nd.getAttribute("docID"));
			}
			break;
		case '2066': //ѕлатЄжное поручение ?ƒата:ƒата4
			dt = fillControlsFromBASE(rez.value,'ƒата:ƒата2; одЋицаƒќ: одЋица1; одЋицаѕќ—Ћ≈: одЋица2; од¬алюты: од–есурса1;—умма:Money1; од—кладаѕосле: од—клада2; од—кладаƒќ: од—клада1;ѕримечание:Text300_1');
			fillControlsFromBASE(rez.value,' одЋицаƒќ: одЋица3',true);
			if (nd = dt.selectSingleNode('DATA/SIGNS/SIGN[@type = "1"]')) //существует подпись работа завершена....
				if (obj != null) document.getElementById('пƒокумент3').setValue(obj);
				
			
			if (document.getElementById('пƒокумент1').value == "") //—лужебные записки
			{
				if(nd = dt.selectSingleNode('DATA/LINKDOCS/DOC[@type = "2294" or @type = "2295" or @type="2327" or @type="2328" or @type="2329"]'))
					document.getElementById('пƒокумент1').setValue(nd.getAttribute("docID"));
			}
			
			if (document.getElementById('пƒокумент4').value == "") //ƒоговора
			{
				if(nd = dt.selectSingleNode('DATA/LINKDOCS/DOC[(@type >= "2300" and @type < "2314") or @type = "2340"]'))
				{
					
					if(nd.getAttribute("type") == '2313' || nd.getAttribute("type")== '2340')
					{
						document.getElementById('п«айм').style.display = 'block';
					}
					else 
						document.getElementById('п«айм').style.display = 'none';
					//alert(document.getElementById('п«айм').style.display);
					document.getElementById('пƒокумент4').setValue(nd.getAttribute("docID"));
					
				}
				
			}
			
			if (document.getElementById('пƒокумент5').value == "") //ѕриложени€
			{
				if(nd = dt.selectSingleNode('DATA/LINKDOCS/DOC[@type = "2324"]'))
					document.getElementById('пƒокумент5').setValue(nd.getAttribute("docID"));
			}
			break;
		case '2259': //SWIFT
			dt = fillControlsFromBASE(rez.value,'ƒата:ƒата2; одЋицаƒќ: одЋица1; одЋицаѕќ—Ћ≈: одЋица2; од¬алюты: од–есурса1;—умма:Money1; од—кладаѕосле: од—клада2; од—кладаƒќ: од—клада1;ѕримечание:Text1000_1');
			fillControlsFromBASE(rez.value,' одЋицаƒќ: одЋица3',true);
			if (nd = dt.selectSingleNode('DATA/SIGNS/SIGN[@type = "1"]')) //существует подпись работа завершена....
				if (obj != null) document.getElementById('пƒокумент3').setValue(obj);
			
			if (document.getElementById('пƒокумент1').value == "") //—лужебные записки
			{
				if(nd = dt.selectSingleNode('DATA/LINKDOCS/DOC[@type = "2294" or @type = "2295" or @type="2327" or @type="2328" or @type="2329"]'))
					document.getElementById('пƒокумент1').setValue(nd.getAttribute("docID"));
			}
			
			if (document.getElementById('пƒокумент4').value == "") //ƒоговора
			{
				if(nd = dt.selectSingleNode('DATA/LINKDOCS/DOC[(@type >= "2300" and @type < "2314") or @type = "2340"]'))
				{
					if(nd.getAttribute("type") == '2313' || nd.getAttribute("type")== '2340')
						document.getElementById('п«айм').style.display = 'block';
					else 
						document.getElementById('п«айм').style.display = 'none';
					document.getElementById('пƒокумент4').setValue(nd.getAttribute("docID"));
				}
			}
			if (document.getElementById('пƒокумент5').value == "") //ѕриложени€
			{
				if(nd = dt.selectSingleNode('DATA/LINKDOCS/DOC[@type = "2324"]'))
					document.getElementById('пƒокумент5').setValue(nd.getAttribute("docID"));
			}
			break;
		case '2339': //ћемориальный ордер
			dt = fillControlsFromBASE(rez.value,'ƒата:ƒатаƒокумента; од¬алюты: од–есурса1; одЋицаƒќ: одЋица1; одЋицаѕќ—Ћ≈: одЋица2;—умма:Money1; од—кладаƒќ: од—клада1; од—кладаѕќ—Ћ≈: од—клада2;ѕримечание:Text1000_1');
			if (nd = dt.selectSingleNode('DATA/SIGNS/SIGN[@type = "1"]')) //существует подпись работа завершена....
				if (obj != null) document.getElementById('пƒокумент3').setValue(obj);
				
			if (document.getElementById('пƒокумент4').value == "") //ƒоговора
			{
				if(nd = dt.selectSingleNode('DATA/LINKDOCS/DOC[(@type >= "2300" and @type < "2314") or @type = "2340"]'))
				{
					if(nd.getAttribute("type") == '2313' || nd.getAttribute("type")== '2340')
						document.getElementById('п«айм').style.display = 'block';
					else 
						document.getElementById('п«айм').style.display = 'none';
					document.getElementById('пƒокумент4').setValue(nd.getAttribute("docID"));
				}
			}
			if (document.getElementById('пƒокумент5').value == "") //ѕриложени€
			{
				if(nd = dt.selectSingleNode('DATA/LINKDOCS/DOC[@type = "2324"]'))
					document.getElementById('пƒокумент5').setValue(nd.getAttribute("docID"));
			}
			break;
		case 'ƒоговора':
			//alert(rez.type);
			if (rez.type == '2313'||rez.type == '2340') document.getElementById('п«айм').style.display = 'block';
			else document.getElementById('п«айм').style.display = 'none';
			fillControlsFromBASE(rez.value,' одЋицаƒќ: одЋица1; одЋицаѕосле: одЋица2');
			if (obj != null) document.getElementById('пƒокумент4').setValue(obj);
			break;
		default:
			break;
	}
}


function fillControlsFromBASE(xmlStruct, columnSubstitute, substOnly)
{
	//»м€из онтрола:XML»м€;»м€из онтрола:XML»м€......
	if (substOnly ==null) substOnly = false;
	var data=new ActiveXObject("Msxml2.DOMDocument.3.0");

	data.loadXML(xmlStruct);

	colection = document.all.tags("INPUT");
	for(i=0;i<colection.length;i++)
		if (attr = colection[i].getAttribute('columnname'))
		{
			if(arr = RegExp('(?:^|;)'+attr+':([^;]+)(?:;|$)','i').exec(columnSubstitute))
				attr = arr[1];
			else if (substOnly)
				continue;


			if (node = data.selectSingleNode('DATA/COLUMN[@name = "' + attr + '"]'))
				colection[i].setValue(node.getAttribute('value'));
		}
	return data;
}

function заполнениеѕолучател€()
{
	if (document.getElementById('пѕолучатель').value !="" || document.getElementById('пѕолучатель—клад').value == "") return;
	wsdirect(s_srv,'GetInfo',new Array('id',document.getElementById('пѕолучатель—клад').value),
		заполнитьќрганизацию,document.getElementById('пѕолучатель'));
}

function заполнениеѕлательщика()
{
	if (document.getElementById('пѕлательщик').value !="" || document.getElementById('пѕлательщик—клад').value == "") return;
	wsdirect(s_srv,'GetInfo',new Array('id',document.getElementById('пѕлательщик—клад').value),
		заполнитьќрганизацию,document.getElementById('пѕлательщик'));
}


function заполнениеѕроектаѕолучател€()
{
	if (document.getElementById('пѕолучатель').value == "")
	{
		document.getElementById('пƒебетѕроект').setValue("");
		document.getElementById('пѕолучатель—клад').setValue("");
		return;
	}
	wsdirect(p_srv,'GetInfo',new Array('id',document.getElementById('пѕолучатель').value),
		заполнитьѕроект,document.getElementById('пƒебетѕроект'));
}

function заполнениеѕроектаѕлательщика()
{
	
	if (document.getElementById('пѕлательщик').value == "")
	{
		document.getElementById('п редитѕроект').setValue("");
		document.getElementById('пѕлательщик—клад').setValue("");
		return;
	}
	wsdirect(p_srv,'GetInfo',new Array('id',document.getElementById('пѕлательщик').value),
		заполнитьѕроект,document.getElementById('п редитѕроект'));
}

function заполнитьѕроект(rez,obj)
{
	if (rez.bProject != null && rez.bProject != 0)
		obj.setValue(rez.bProject);
}

function заполнитьќрганизацию(rez, obj)
{
	if (rez.storeManager != null)
		obj.setValue(rez.storeManager);
}

function фильтрƒокументаќсновани€()
{
	
	var sString = new String();
	
	if (document.getElementById('пѕлательщик').value != "")
		sString += document.getElementById('пѕлательщик').value;
	if (document.getElementById('пѕолучатель').value != "")
	{
		if (sString.length == 0)
			sString += document.getElementById('пѕолучатель').value;
		else
			sString += "," + document.getElementById('пѕолучатель').value;
	}
	
	if (sString.length != 0) sString = "persons=" + sString + "A";
		
	switch (event.srcElement.id)
	{
		case "пƒокумент1btn":
			sString += "&types=2294,2295&выполнен=1";
			break;
		case "пƒокумент3btn":
			sString = "types=2098,2066,2259,2339&выполнен=1";
			if (document.getElementById('пѕлательщик').value != "")
				sString += "&persons="+document.getElementById('пѕлательщик').value;
			break;
		case "пƒокумент4btn":
			sString += "&types=2039SC";
			break;
		case "пƒокумент5btn":
			sString += "&types=2110SC";
			break;
		default:	
	}	
	return sString;
}

function фильтр—клада(obj)
{
	var sString = new String();
	
	if (obj.value != "")
		sString += "&storeManager="+ obj.value;
		
	if (document.getElementById('п¬алюта').value != "")
		sString += "&storeResource="+ document.getElementById('п¬алюта').value;
	
	
	return sString;
}

function фильтр—кладаѕлательщика()
{
	var sString = new String();
	
    sString = "storeKindType=1&storeActual=1";
    var dDate = new Date();
    var sDate = document.getElementById('пƒата').value;
    if (sDate != "" && sDate.length == 10) {
        dDate = new Date(sDate.substring(3, 5) + '/' + sDate.substring(0, 2) + '/' + sDate.substring(6));
    } else {
        dDate = new Date();
    }
        sString = "storeKindType=1&storeActual=" +
        dDate.getFullYear().toString() +
        ((dDate.getMonth().toString().length <= 1) ? '0' + (dDate.getMonth() + 1).toString() : (dDate.getMonth() + 1).toString()) +
        ((dDate.getDate().toString().length <= 1) ? '0' + dDate.getDate().toString() : dDate.getDate().toString());

    if (document.getElementById('пѕлательщик').value != "")
		sString += "&storeManager="+ document.getElementById('пѕлательщик').value;
		
	if (document.getElementById('п¬алюта').value != "")
		sString += "&storeResource="+ document.getElementById('п¬алюта').value;
	
	
	return sString;
}

function фильтр—кладаѕолучател€()
{
	var sString = new String();
	
    sString = "storeKindType=1&storeActual=1";
	
	if (document.getElementById('пѕолучатель').value != "")
		sString += "&storeManager="+ document.getElementById('пѕолучатель').value;
		
	if (document.getElementById('п¬алюта').value != "")
		sString += "&storeResource="+ document.getElementById('п¬алюта').value;
	
	return sString;
}
//-->
		</script>
	</body>
</HTML>
