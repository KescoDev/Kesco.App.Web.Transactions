<%@ Page language="c#" Codebehind="search.aspx.cs" AutoEventWireup="True" Inherits="transactions.p_search" %>
<%@ Register TagPrefix="uc1" TagName="Menu" Src="Menu.ascx" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
  <HEAD>
		<title>Поиск оплат</title>
		<meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR">
		<meta content="C#" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
	
	<script language=javascript>
<!--
var r_srv='<%=System.Configuration.ConfigurationSettings.AppSettings["URI_resource_srv"]%>';
//-->
</script>

    <script src='/styles/js/jquery-1.12.4.min.js?v=<%=styles_cache %>' type='text/javascript'></script>
    <script src='/styles/json2.js?v=<%=styles_cache %>' type='text/javascript'></script>
    <script src='/styles/js/jquery.cookie.js?v=<%=styles_cache %>' type='text/javascript'></script>
    <script src='/styles/js/Kesco.js?v=<%=styles_cache %>' type='text/javascript'></script>

	<script language="JavaScript" src="/styles/script.js?v=<%=styles_cache %>" type="text/javascript"></script>		
	<script language="JavaScript" src="dateInterval.js?v=<%=styles_cache %>" type="text/javascript"></script>

<script type="text/javascript">
    
    try { { kescoDomain = '<%=domain%>'; } } catch (e) { { } }
    try { { Kesco.globals.settingsFormLocation = '<%=Kesco.Lib.Web.Config.Settings.settings_form_location%>'; } } catch (e) { { } }
    try { { Kesco.globals.settingsFormLocationAdv = '<%=Kesco.Lib.Web.Config.Settings.settings_form_location_adv%>'; } } catch (e) { { } }
    try { { Kesco.globals.version = '<%=version%>'; } } catch (e) { { } }
</script>

</HEAD>

	<body MS_POSITIONING="GridLayout">
		<parameter paramKey="TransactionColumns" value="1,2,3,6,9"/>
		<parameter paramKey="TransactionDateType" />
		<parameter paramKey="TransactionPageSize" value="20"/>
		<parameter paramKey="TransactionType" value="1"/>
		<parameter paramKey="TransactionSubDoc" value=""/>
		<parameter paramKey="TransactionDocument" />
		<parameter paramKey="TransactionValuta" />
		<parameter paramKey="TransactionPersonB" />
		<parameter paramKey="TransactionPersonA" />
		<parameter paramKey="TransactionStoreB" />
		<parameter paramKey="TransactionStoreA" />
		<parameter paramKey="TransactionCPMode" />
		<parameter paramKey="TransactionProjectB" />
		<parameter paramKey="TransactionProjectA" />
		<parameter paramKey="TransactionChange" />
		<parameter paramKey="TranKindAResident" value="true" />
		<parameter paramKey="TranKindBResident" value="true" />
		<parameter paramKey="TranAInDoc" value="true" />
		<parameter paramKey="TranBInDoc" value="true" />
		
		<table height="100%" width="100%">
			<tr height="5%">
				<td colSpan="4"><uc1:menu id="Menu1" runat="server"></uc1:menu><br><br></td></tr>
			<tr height="5%">
				<td><nobr><IMG onmouseover="javascript:this.style.cursor = 'hand'" title="Настройка колонок поиска" onclick="openColumns()" src="/styles/Tariffing.gif"> <IMG onmouseover="javascript:this.style.cursor = 'hand'" title="Управлениепоиска фильтром" onclick="openFilter()" src="/styles/FilterApply.gif"> <IMG onmouseover="javascript:this.style.cursor = 'hand'" title="Очистка фильтра" onclick="clearFilter()" src="/styles/delete.gif"> </nobr></td>
				<TD colSpan="2"><nobr><INPUT id="text" style="WIDTH: 425px; HEIGHT: 22px" type="hidden" size="65" kescoType="string"> <INPUT onclick="doSearch()" type="button" value="найти"></nobr></TD>
				<TD align="right">Количество записей на странице <INPUT id="пTransactionPageSize" style="WIDTH: 28px" type="hidden" kescoType="int"> </TD></tr>
			<TR height="5%">
				<td rowspan=2><IMG style="DISPLAY: none" onmouseover="javascript:this.style.cursor = 'hand'" title="Скрыть/показать критерии поиска" onclick="doShowFilter()" src="/styles/Tariffing.gif"></td>
				<TD id="filterString" style="FONT-WEIGHT: bold" colSpan="3"></TD></TR>
			<TR height="5%">
				<TD id="summString" colSpan="3"></TD></TR>
			<TR height="3%">
				<td vAlign="top" align="left" width="10%" colSpan="2">
					<table id="searchControls">
						<tr>
							<td rowSpan="2"><input id="cb_date" onclick="cbClick()" type="checkbox" style="DISPLAY: none" checked></td>
							<td><label>Дата:</label></td></tr>
						<tr>
							<td>
								<table id="fDate">
									<tr>
										<td><input disabled type="hidden" value="1" kescoType="list" list="1;за день;2;за неделю;3;за месяц;4;за квартал;5;за год;6;произвольно" dbType="8"></td>
										<td><input disabled onclick="datePrev()" type="button" value="<<"></td>
										<td style="DISPLAY: none"><label>с</label></td>
										<td width="70"><INPUT disabled type="hidden"  kescoType="date" dbType="4"></td>
										<td style="DISPLAY: none"><label>по</label></td>
										<td style="DISPLAY: none" width="70"><INPUT disabled type="hidden" kescoType="date" dbType="4"></td>
										<td align="left"><input disabled onclick="dateNext()" type="button" value=">>"></td></tr></table></td></tr>
						<tr>
							<td rowSpan="2"><input id="cb_TransactionType" onclick="cbClick()" type="checkbox"></td>
							<td>Тип транзакции:</td></tr>
						<tr>
							<td width="200"><input id="пTransactionType" disabled type="hidden" kescoType="list" ></td></tr>
						<tr>
							<td rowSpan="3"><input id="cb_TransactionSubDoc" onclick="cbClick()" type="checkbox"></td>
							<td>Документы подтверждения транзакции:</td></tr>
						<tr>
							<td width="200"><NOBR><input id="пTransactionSubDoc" disabled type="hidden" kescoType="list" style="WIDTH: 200px"><IMG onmouseover="javascript:this.style.cursor = 'hand'" title="Добавить тип..." onclick="addSubType()" src="/styles/new.gif"> НЕ<input id="пTransactionSubDoc_NOT" onclick="cbTransactionSubDoc()" type="checkbox"></NOBR></td></tr>
						<tr><td width="200" id="transactionSubDocSet"></td></tr>
						<tr>
							<td rowSpan="2"><input id="cb_TransactionDocument" onclick="cbClick()" type="checkbox"></td>
							<td><nobr><span id="TransactionDocument_caption">Документ:</span></nobr></td></tr>
						<tr>
							<td width="200"><INPUT id="пTransactionDocument" style="WIDTH: 100%" disabled type="hidden" size="41" runat="server" kescoType="select" dbType="8" allownulls columnName="КодДокумента" funcCount="Search" funcCaption="GetCaption" NAME="пTransactionDocument"></td></tr>
						<tr>
							<td rowSpan="2"><input id="cb_summ" onclick="cbClick()" type="checkbox"></td>
							<td><span id="summ_caption">Сумма:</span></td></tr>
						<tr>
							<td>
								<table>
									<tr>
										<td><label disabled>с</label></td>
										<td width="70"><INPUT id="пsumm_С" disabled type="hidden" kescoType="float" dbType="9"></td>
										<td><label disabled>по</label></td>
										<td width="70"><INPUT id="пsumm_ПО" disabled type="hidden" kescoType="float" dbType="9"></td></tr></table></td></tr>
						<tr>
							<td rowSpan="2"><input id="cb_TransactionValuta" onclick="cbClick()" type="checkbox"></td>
							<td><span id="TransactionValuta_caption">Валюта:</span></td></tr>
						<tr>
							<td align="left"><input id="пTransactionValuta" disabled type="hidden" kescoType="list" dbType="8"></td></tr>
						<tr>
							<td rowSpan="2"><input id="cb_TransactionPersonB" onclick="cbClick()" type="checkbox"></td>
							<td><span id=TransactionPersonB_caption>Плательщик:</span>
								<img id="SwapDown" style="cursor:hand;" alt="Поменять местами с получателем" src="/styles/ScrollDownEnabled.gif" onclick="swapPersons();"/>
							</td></tr>
						<tr>
							<td width="200">
								<input id="пTranBBank" name="пTranBBank" disabled type="hidden" kescoType="flag">является банком
								<INPUT id="пTransactionPersonB" style="WIDTH: 100%" disabled type="hidden" runat="server" kescoType="select" dbType="8" allownulls="false" funcCount="Search" funcCaption="GetFullName" caption="плательщик" NAME="пTransactionPersonB">
							</td>
						</tr>
						<tr>
							<td rowSpan="2" ><input id="cb_TranBInDoc" onclick="cbClick()" type="checkbox"></td>
						</tr>
						<tr>
							<td width="200" valign=top><input id="пTranBInDoc" disabled type="hidden" kescoType="flag">
								как деньгоотправитель</td>
						</tr>
						<tr>
							<td rowSpan="2"><input id="cb_TransactionStoreB" onclick="cbClick()" type="checkbox"></td>
							<td><span id=TransactionStoreB_caption>Счёт плательщика:</span></td></tr>
						<tr>
							<td width="200"><INPUT id="пTransactionStoreB" style="WIDTH: 100%" disabled type="hidden" runat="server" kescoType="select" dbType="8" allownulls="false" funcCount="Search" funcCaption="GetCaption" caption="Счёт плательщика" NAME="пTransactionStoreB"></td></tr>
						<tr>
							<td rowSpan="2"><input id="cb_TranKindBResident" onclick="cbClick()" type="checkbox"></td>
							<td><span id=TranKindBResident_caption>Признак плательщика:</span></td></tr>
						<tr>
							<td width="200"><input id="пTranKindBResident" disabled type="hidden" kescoType="flag">
								субъект валютного контроля</td>
						</tr>
						
						<%if (IsFinansist){%>
						<tr>
							<td rowSpan="2"><input id="cb_TransactionProjectB" onclick="cbClick()" type="checkbox"></td>
							<td>Кредит проект:</td></tr>
						<tr>
							<td>
								<table>
									<tr>
										<td><input id="ravno_TransactionProjectB" disabled onclick="r_Click()" type="radio" CHECKED name="kView">=</td>
										<td width="200" rowSpan="2"><INPUT id="пTransactionProjectB" style="WIDTH: 100%" disabled type="hidden" runat="server" kescoType="select" dbType="8" funcCount="Search" funcCaption="GetCaption" caption="КредитПроект" NAME="пTransactionProjectB"></td>
										<td vAlign="middle" rowSpan="2"><nobr><span style="WIDTH: 3px"></span><input id="пTransactionProjectB_" disabled type="hidden" value="1" kescoType="flag" state="8"></nobr></td>
										<td align="left" rowSpan="2"><nobr><label disabled>c
													подпр.</label></nobr></td></tr>
									<tr>
										<td style="FONT-FAMILY: Arial"><input id="nravno_TransactionProjectB" disabled onclick="r_Click()" type="radio" name="kView"><span style="FONT-FAMILY: Symbol">?</span></td></tr></table></td></tr>
										
						<%}%>
						<tr>
							<td rowSpan="2"><input id="cb_TransactionPersonA" onclick="cbClick()" type="checkbox"></td>
							<td><span id=TransactionPersonA_caption>Получатель:</span>
								<img id="SwapUp" style="cursor:hand;" alt="Поменять местами с плательщиком" src="/styles/ScrollUpEnabled.gif" onclick="swapPersons();"/>
							</td></tr>
						<tr>
							<td width="200">
								<input id="пTranABank" name="пTranABank" disabled type="hidden" kescoType="flag">является банком
								<INPUT id="пTransactionPersonA" style="WIDTH: 100%" disabled type="hidden" runat="server" kescoType="select" dbType="8" allownulls="false" funcCount="Search" funcCaption="GetFullName" caption="получатель" NAME="пTransactionPersonA">
							</td>
						</tr>
						<tr>
							<td rowSpan="2"><input id="cb_TranAInDoc" onclick="cbClick()" type="checkbox"></td>
							</tr>
						<tr>
							<td width="200"><input id="пTranAInDoc" disabled type="hidden" kescoType="flag">
								как деньгополучатель</td>
						</tr>
						<tr>
							<td rowSpan="2"><input id="cb_TransactionStoreA" onclick="cbClick()" type="checkbox"></td>
							<td><span id="TransactionStoreA_caption">Счёт получателя:</span></td></tr>
						<tr>
							<td width="200"><INPUT id="пTransactionStoreA" style="WIDTH: 100%" disabled type="hidden" runat="server" kescoType="select" dbType="8" allownulls="false" funcCount="Search" funcCaption="GetCaption" caption="Счёт получателя" NAME="пTransactionStoreA"></td></tr>
						
						<tr>
							<td rowSpan="2"><input id="cb_TranKindAResident" onclick="cbClick()" type="checkbox"></td>
							<td><span id=TranKindAResident_caption>Признак получателя:</span></td></tr>
						<tr>
							<td width="200"><input id="пTranKindAResident" disabled type="hidden" kescoType="flag">
								субъект валютного контроля</td>
						</tr>
						<%if (IsFinansist){%>
						<tr>
							<td rowSpan="2"><input id="cb_TransactionProjectA" onclick="cbClick()" type="checkbox"></td>
							<td>Дебет проект:</td></tr>
						<tr>
							<td>
								<table>
									<tr>
										<td><input id="ravno_TransactionProjectA" disabled onclick="r_Click()" type="radio" CHECKED name="dView">=</td>
										<td width="200" rowSpan="2"><INPUT id="пTransactionProjectA" style="WIDTH: 100%" disabled type="hidden" runat="server" kescoType="select" dbType="8" funcCount="Search" funcCaption="GetCaption" caption="ДебетПроект" NAME="пTransactionProjectA"></td>
										<td vAlign="middle" rowSpan="2"><nobr><span style="WIDTH: 3px"></span><input id="пTransactionProjectA_" disabled type="hidden" value="1" kescoType="flag" state="8"></nobr></td>
										<td align="left" rowSpan="2"><nobr><label disabled>c
													подпр.</label></nobr></td></tr>
									<tr>
										<td style="FONT-FAMILY: Arial"><input id="nravno_TransactionProjectA" disabled onclick="r_Click()" type="radio" name="dView"><span style="FONT-FAMILY: Symbol">?</span></td></tr></table></td></tr>
						<tr>
							<td rowSpan="2"><input id="cb_TransactionCPMode" onclick="cbClick()" type="checkbox"></td>
							<td>Режим выбора проектов:</td></tr>
						<tr>
							<td><input id="пTransactionCPMode" disabled type="hidden" kescoType="flag">
								ищем
								разные проекты</td></tr>
						<%}%>
						<tr>
							<td rowSpan="2"><input id="cb_TransactionChange" onclick="cbClick()" type="checkbox"></td>
							<td>Изменил:</td></tr>
						<tr>
							<td><INPUT id="пTransactionChange" style="WIDTH: 100%" disabled type="hidden" runat="server" kescoType="select" dbType="8" funcCount="Search" funcCaption="GetCaption" caption="Изменил оплату" NAME="пTransactionChange"></td></tr>
						<tr>
							<td rowSpan="2"><input id="cb_ChangeDate" onclick="cbClick()" type="checkbox"></td>
							<td>Изменено:</td></tr>
						<tr>
							<td>
								<table id="fChangeDate">
									<tr>
										<td><input disabled type="hidden" value="1" kescoType="list" list="1;за день;2;за неделю;3;за месяц;4;за квартал;5;за год;6;произвольно" dbType="8"></td>
										<td><input disabled onclick="datePrev()" type="button" value="<<"></td>
										<td style="DISPLAY: none"><label disabled>с</label></td>
										<td width="70"><INPUT disabled type="hidden" kescoType="date" dbType="4"></td>
										<td style="DISPLAY: none"><label disabled>по</label></td>
										<td style="DISPLAY: none" width="70"><INPUT disabled type="hidden" kescoType="date" dbType="4"></td>
										<td align="left"><input disabled onclick="dateNext()" type="button" value=">>"></td></tr></table></td></tr></table></td>
				<TD colSpan="2" rowSpan="2" width="100%"><IFRAME id="dg" src="dgSearch.aspx" frameBorder="no" width="100%" height="100%"></IFRAME></TD></TR>
			<tr>
				<td colSpan="2"></td></tr></table>
		
		<SCRIPT language="javascript">
<!--

var extendedQuery = '';
var summCurrencyString = '';


function cbTransactionSubDoc()
{
	val = kescoParams_get("TransactionSubDoc");
	val = val[2];
	_queryPReg = new RegExp(":N$","i");
	if (event.srcElement.checked && !_queryPReg.test(val))
		val = val+":N";
	else if(!event.srcElement.checked && _queryPReg.test(val))
		val = val.replace(_queryPReg,"");
		
	_tt = new RegExp("^[0-9]+N$","i");
	if (_tt.test(val)) {alert(val);val = "";}
	kescoParams_set("TransactionSubDoc",val);
	
}

function renderSubDocs()
{
	var td = document.getElementById("transactionSubDocSet");
	//alert(kescoParams_get("TransactionSubDoc"));
	//kescoParams_set("TransactionSubDoc","");
	val = kescoParams_get("TransactionSubDoc");
	val = val[2];
	document.getElementById("пTransactionSubDoc_NOT").checked = (val.split(':').length >1)
	val = val.split(':')[0];
	if (val == "") {td.innerHTML = ""; return;}
	obj = wsdirect('srv.asmx','renderSubDocs',new Array('vals',val));
	if (obj.error) alert(obj.errorMsg);
	td.innerHTML = obj.value;
	
}

function addSubType()
{
	if (document.getElementById("cb_TransactionSubDoc").checked ==false) return;
	if (document.getElementById("пTransactionSubDoc").value =="") return;
	var td = document.getElementById("transactionSubDocSet");
	var id= document.getElementById("пTransactionSubDoc").value;
	if (td.all(id)!=null) return;
	val = kescoParams_get("TransactionSubDoc");
	val = val[2];
	val = val.split(":")[0];
	val = val + (val.length ==0?"":",") + id;
	val = val + (document.getElementById("пTransactionSubDoc_NOT").checked?":N":"");
	kescoParams_set("TransactionSubDoc",val);
	renderSubDocs();
}

function deleteSubType(id)
{
	if (document.getElementById("cb_TransactionSubDoc").checked ==false) return;
	var td = document.getElementById("transactionSubDocSet");

	val = kescoParams_get("TransactionSubDoc");
	val = val[2];
	_queryPReg = new RegExp("(^|,)("+id+")(:N|,|$)","i");
		if (_queryPReg.test(val))
			val = val.replace(_queryPReg, function(a,b,c,d)
											{
												if (b == "," && d == ",")
													ret = ",";
												else if (d == ":N")
													ret = d;
												else
													ret = "";
												return ret;
											}
										);
	if (val == "N"||val == ":N") val = "";
	kescoParams_set("TransactionSubDoc",val);
	renderSubDocs();
}

function doShowFilter()
{
	if (searchControls.style.display == 'none')
		searchControls.style.display = 'block';
	else
		searchControls.style.display = 'none'
	//alert(searchControls.style.display);
}

function фильтрСклада()
{

	//alert(obj.id);
	//return;
	var sString = new String();
	
	if (event.srcElement.id.indexOf('TransactionStoreB') !=-1)
	{
		if (document.getElementById('cb_TransactionPersonB').checked)
			if (document.getElementById('пTransactionPersonB').value != "")
				sString += "&storeManager="+ document.getElementById('пTransactionPersonB').value;
	}
	else if (event.srcElement.id.indexOf('TransactionStoreA') !=-1)
	{
		if (document.getElementById('cb_TransactionPersonA').checked)
			if (document.getElementById('пTransactionPersonA').value != "")
				sString += "&storeManager="+ document.getElementById('пTransactionPersonA').value;
	}
	
	if (document.getElementById('cb_TransactionValuta').checked)
		if (document.getElementById('пTransactionValuta').value != "")
			sString += "&storeResource="+ document.getElementById('пTransactionValuta').value;
	return sString;
}

function r_Click()
{
	if (ctrl=document.getElementById('п'+event.srcElement.id.split('_')[1]))
		changeControlValue(ctrl);
}

function changeControlValue(obj)
{
	
		
	name = obj.id.substr(1).split('_')[0];
	switch(name)
	{
		case "date":
			kescoParams_set("TransactionDateType", obj.value);
			break;
		case "TransactionProjectB":case "TransactionProjectA":
			var par =obj.value;
			if (par.length !=0)
			{
				if (document.getElementById('nravno_'+name).checked) par += "N";
				if (document.getElementById('п'+name+'_').value == '1') par += "C"
			}
			kescoParams_set(name, par);
			break;
		default:
			kescoParams_set(name, obj.value);
			break;
	}
	
	if (document.changeFilter != null)
		document.changeFilter();
}

function setupControls()
{

	setControl("TranAInDoc");
	setControl("TranBInDoc");

	setControl("TranKindAResident");
	setControl("TranKindBResident");

	setControl("TransactionPersonB");
	setControl("TransactionPersonA");
	setControl("TransactionType");
	
	//setControl("TransactionExpensesType");
	setControl("TransactionValuta");
	
	setControl("TransactionDocument");
	
	
	setControl("TransactionStoreB");
	setControl("TransactionStoreA");
	
	setControl("TransactionChange");
	
	cbClick(document.getElementById("cb_date"));
	cbClick(document.getElementById("cb_ChangeDate"));
	cbClick(document.getElementById("cb_summ"));
	
	
	setControl("TransactionProjectB");
	setControl("TransactionProjectA");
	
	setControl("TransactionCPMode");
	setControl("TransactionDateType");
	
	document.getElementById('пsumm_С').AfterValueChanged = changeControlValue;
	document.getElementById('пsumm_ПО').AfterValueChanged = changeControlValue;
	
	document.getElementById('fDate_from').AfterValueChanged0 = document.getElementById('fDate_from').AfterValueChanged;
	document.getElementById('fDate_from').AfterValueChanged = function(){document.getElementById('fDate_from').AfterValueChanged0(document.getElementById('fDate_from')); changeControlValue(document.getElementById('fDate_from'));}
	
	document.getElementById('fDate_to').AfterValueChanged0 = document.getElementById('fDate_to').AfterValueChanged;
	document.getElementById('fDate_to').AfterValueChanged = function(){document.getElementById('fDate_to').AfterValueChanged0(document.getElementById('fDate_to')); changeControlValue(document.getElementById('fDate_to'));}

	document.getElementById('fChangeDate_from').AfterValueChanged0 = document.getElementById('fChangeDate_from').AfterValueChanged;
	document.getElementById('fChangeDate_from').AfterValueChanged = function(){document.getElementById('fChangeDate_from').AfterValueChanged0(document.getElementById('fChangeDate_from')); changeControlValue(document.getElementById('fChangeDate_from'));}
	
	document.getElementById('fChangeDate_to').AfterValueChanged0 = document.getElementById('fChangeDate_to').AfterValueChanged;
	document.getElementById('fChangeDate_to').AfterValueChanged = function(){document.getElementById('fChangeDate_to').AfterValueChanged0(document.getElementById('fChangeDate_to')); changeControlValue(document.getElementById('fChangeDate_to'));}

	
}

function setControl(name)
{
	vals = kescoParams_get(name);
	if (document.getElementById('п'+name) != null) document.getElementById('п'+name).AfterValueChanged = changeControlValue;
	//if (document.getElementById('п'+name+'_С')!=null) document.getElementById('п'+name+'_С').AfterValueChanged = changeControlValue;
	if (vals != null)
	{
		switch(name)
		{
			case "TransactionSubDoc":
				document.getElementById('п'+name).AfterValueChanged = null;
				document.getElementById("cb_"+name).checked=vals[0];
				document.getElementById("cb_"+name).disabled=(!vals[1]);
				cbClick(document.getElementById("cb_"+name));
				break;
			case "TransactionDateType":
			

				if (vals[2] != "")
					document.getElementById('fDate_type').setValue(vals[2]);
					document.getElementById('fDate_type').aa = document.getElementById('fDate_type').AfterValueChanged;
					document.getElementById('fDate_type').AfterValueChanged = function(){document.getElementById('fDate_type').aa(document.getElementById('fDate_type'));changeControlValue(document.getElementById('fDate_type'));}
					
					cRow = document.getElementById('fDate').rows[0];
					cRow.cells[1].firstChild.onclk = cRow.cells[1].firstChild.onclick;
					cRow.cells[1].firstChild.onclick = function(){document.getElementById('fDate').rows[0].cells[1].firstChild.onclk();doSearch();}
					
					cRow.cells[6].firstChild.onclk = cRow.cells[6].firstChild.onclick;
					cRow.cells[6].firstChild.onclick = function(){document.getElementById('fDate').rows[0].cells[6].firstChild.onclk();doSearch();}
					
				break;
			case "TransactionProjectB":case "TransactionProjectA":
				if (vals[2] != "")
				{
					r = new RegExp("^([0-9]+)([a-z]*)$","i");
					if (dd = r.exec(vals[2]))
					{
						document.getElementById('п'+name).setValue(dd[1]);
						if (dd[2].indexOf("N")!=-1) document.getElementById('nravno_'+name).checked = true;
						if (dd[2].indexOf("C")!=-1) document.getElementById('п'+name+'_').setValue(1); else document.getElementById('п'+name+'_').setValue(0);
					}
				}
				
				document.getElementById('п'+name+'_').AfterValueChanged = changeControlValue;
				document.getElementById("cb_"+name).checked=vals[0];
				cbClick(document.getElementById("cb_"+name));
				document.getElementById("cb_"+name).disabled=(!vals[1]);
				break;
			default:
				if (vals[2] != "")
					document.getElementById('п'+name).setValue(vals[2]);
				document.getElementById("cb_"+name).checked=vals[0];
				document.getElementById("cb_"+name).disabled=(!vals[1]);
				cbClick(document.getElementById("cb_"+name));
				break;
		}
	}
}

function cbClick(cbControl)
{

	if (event !=null && event.srcElement!=null && event.srcElement.tagName == "INPUT")
		cbControl = event.srcElement;
		
	if (cbControl == null) return;
	
	row = cbControl.parentElement.parentElement;
	table = row.parentElement.parentElement;
	
	var chk = cbControl.checked;
	//alert(cbControl.id+"-->"+cbControl.disabled);
	if (cbControl.disabled) chk=false;
	
	arr = table.rows[row.rowIndex+1].cells[0].all.tags("INPUT");
	for(i=0;i<arr.length;i++)
		if (arr[i].type!="checkbox")
		{
			if (arr[i].kescoType != null)
				arr[i].setState(!chk?8:0);
			else
				arr[i].disabled = !chk;
		}
		else
			arr[i].disabled = !chk;
	arr = table.rows[row.rowIndex+1].cells[0].all.tags("SELECT");
	for(i=0;i<arr.length;i++)
		arr[i].disabled = !chk;
	
	arr = table.rows[row.rowIndex+1].cells[0].all.tags("label");
	for(i=0;i<arr.length;i++)
		arr[i].disabled = !chk;
		
	arr = table.rows[row.rowIndex+1].cells[0].all.tags("IMG");
	for(i=0;i<arr.length;i++)
		arr[i].disabled = !chk;
	
	if (document.changeFilter != null)
		document.changeFilter();
}

function changeType()
{
	//alert(111);
	//if (document.getElementById("пTransactionType").value = 1)
		ll = "Счёт";
	//else
		ll = "Склад";
	
	//document.getElementById("labelStore1").innerHTML =  ll + " плательщика"; document.getElementById("labelStore2").innerHTML = ll + " получателя";
}

function init()
{
	//kescoParams_set("TransactionSubDoc","");
	
	
	document.getElementById('пTransactionPageSize').AfterValueChanged = changeControlValue;
	
	
	wsdirect(r_srv,'GetCurrencyList',null, fillCurrensy);
	wsdirect('srv.asmx','getTransactionSubDocList',null, fillSubDocList);
	
	
	renderSubDocs();
	
	wsdirect('srv.asmx','getTransactionTypes',null, fillTypeList);

	document.getElementById('пTransactionStoreB').getSearchParams = фильтрСклада;
	document.getElementById('пTransactionStoreA').getSearchParams = фильтрСклада;
	
	initDateDiaposone(document.getElementById('fDate'));	
	initDateDiaposone(document.getElementById('fChangeDate'));
	
	
	document.getElementById('пTransactionPageSize').setValue(kescoParams_get('TransactionPageSize')[2])
	setupControls();

	document.changeFilter = setDGState;
	
	document.getElementById('text').inp.onkeydown1 = document.getElementById('text').inp.onkeydown;
	document.getElementById('text').inp.onkeydown = function(){searchText();document.getElementById('text').inp.onkeydown1();}
	
	document.getElementById('text').setFocus();
}

function searchText()
{
	if(event.keyCode==13)
	{
		document.getElementById('text').setValue(document.getElementById('text').inp.value);
		doSearch();
	}
}

function setDGState()
{
	if(ctrl=document.frames('dg').document.getElementById('dg'))
		ctrl.filters("DXImageTransform.Microsoft.Alpha").enabled = true;
}

function fillTypeList(rez)
{
	if (rez.value == "") return;
	
	document.getElementById('пTransactionType').setList(rez.value);
	setControl("TransactionType");
}

function fillSubDocList(rez)
{
	if (rez.value == "") return;
	
	document.getElementById('пTransactionSubDoc').setList(rez.value);
	setControl("TransactionSubDoc");
	//document.getElementById('пВалюта').setValue(183);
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

	document.getElementById('пTransactionValuta').setList(str);
	setControl("TransactionValuta");
	//document.getElementById('пВалюта').setValue(183);
}

function doSearch()
{
	if (notLoad()) return;
	var searchStr = '';
	
	searchStr += "TransactionColumns="+kescoParams_get('TransactionColumns')[2];
	searchStr += "&pageLen="+ document.getElementById('пTransactionPageSize').value;
	
	if (document.getElementById('text').isChanged())
		searchStr += "&text=" + document.getElementById('text').value;
		
	tbl = document.getElementById('searchControls');

	for(i=0;i<tbl.rows.length;i++)
		if(tbl.rows[i].cells[0].firstChild && tbl.rows[i].cells[0].firstChild.checked)
			searchStr += "&" + getSearchParams(tbl.rows[i].cells[0].firstChild.id.split('_')[1]);
	
	if (extendedQuery.length !=0) searchStr += extendedQuery;
	
	
	//return;
	document.getElementById('dg').src="dgSearch.aspx?"+searchStr;
}


function getSearchParams(paramID)
{
	var retValue = '';
	switch(paramID)
	{
		case 'TransactionSubDoc':
			val = kescoParams_get("TransactionSubDoc");
			val = val[2];
			if (val !="") retValue = paramID +'='+val;
			break;
		case 'summ':
			if (document.getElementById('п'+paramID+'_С').value != '') retValue = document.getElementById('п'+paramID+'_С').value + ";";
			if (document.getElementById('п'+paramID+'_ПО').value != '') retValue += (retValue.length==0?';':'') + document.getElementById('п'+paramID+'_ПО').value;
			retValue = paramID +'='+retValue;
			break;
		case 'TransactionProjectB': case 'TransactionProjectA':
			if (document.getElementById('п'+paramID) != null)
			{
				if (document.getElementById('п'+paramID).kescoType == 'select' || document.getElementById('п'+paramID).kescoType == 'list')
					retValue = 	document.getElementById('п'+paramID).value;
				if (retValue != '')
				{
					if (document.getElementById('nravno_'+paramID).checked) retValue += "N";
					if (document.getElementById('п'+paramID+'_').value == '1') retValue += "C";
				}
				retValue = paramID + "=" + retValue;
			}
			break;
		case 'date': case 'ChangeDate':			
			if (document.getElementById('f'+paramID+'_from').value != '') retValue = document.getElementById('f'+paramID+'_from').value;
			if (document.getElementById('f'+paramID+'_to').value != '') retValue += ';' + document.getElementById('f'+paramID+'_to').value;
			retValue = paramID +'='+retValue;
			break;
			
		case 'TransactionPersonB':
			if (document.getElementById('п'+paramID) != null)		
			{				
				retValue = 	paramID + "=" + document.getElementById('п'+paramID).value;
				if (document.getElementById('пTranBBank') && document.getElementById('пTranBBank').value=='1') retValue += "&TranBBank=1"
			}
		
			break;
		case 'TransactionPersonA':
			if (document.getElementById('п'+paramID) != null)
			{
				retValue = 	paramID + "=" + document.getElementById('п'+paramID).value;
				if (document.getElementById('пTranABank') && document.getElementById('пTranABank').value=='1') retValue += "&TranABank=1"	
			}
			break;
		default:
			if (document.getElementById('п'+paramID) != null)
				if (document.getElementById('п'+paramID).kescoType == 'select' || document.getElementById('п'+paramID).kescoType == 'list' || document.getElementById('п'+paramID).kescoType == 'flag')
					retValue = 	paramID + "=" + document.getElementById('п'+paramID).value;
			break;
	}
	return retValue;
}

function notLoad()
{
	
	if (document.getElementById('dg') == null ||  document.getElementById('dg').readyState != 'complete')
	{
		event.returnValue = false;
		ret = true;
		alert("Дождитесь полной загрузки страницы!!");
	}
	else
		ret = false;
	return ret;
}

function clearFilter()
{

	var t = document.getElementById('searchControls');
	for(j=0;j<t.rows.length;j++)
		if(t.rows[j].cells[0].firstChild !=null && t.rows[j].cells[0].firstChild.checked)
		{
			if (t.rows[j].cells[0].firstChild.style.display == 'none') continue;
			t.rows[j].cells[0].firstChild.checked = false;
			cbClick(t.rows[j].cells[0].firstChild);
		}
	filterString.innerText = "";
	extendedQuery = "";
}

function openColumns()
{
	DialogPageOpen("dgColumns.aspx");
	
	if (GetDlgRez() ==1)
		kescoParams_set('TransactionColumns',GetRetVal());
	setDGState();
	doSearch();
}

function openFilter()
{
	DialogPageOpen("filter/extendedQuery.aspx?"+extendedQuery);
	
	if (GetDlgRez() ==1)
	{
		if (GetRetVal().split(String.fromCharCode(31))[1] != "")
		{
			filterString.innerText = "Установлен фильтр: " + GetRetVal().split(String.fromCharCode(31))[1];
			extendedQuery = "&"+GetRetVal().split(String.fromCharCode(31))[0];
		}
		else
		{
			filterString.innerText = "";
			extendedQuery = "";
		}
	}
}

function swapPersons()
{
	var val = пTransactionPersonB.value;
	var valText = пTransactionPersonB.valueText;
	var isBank = пTranBBankinp.checked;
	var disabled = cb_TransactionPersonB.checked;
	var valStore = пTransactionStoreB.value;
	var valTextStore = пTransactionStoreB.valueText;
	var disabledStore = cb_TransactionStoreB.checked;

	пTransactionPersonB.value = пTransactionPersonA.value;
	пTransactionPersonBinp.value = пTransactionPersonB.valueText = пTransactionPersonA.valueText;
	пTranBBankinp.checked = пTranABankinp.checked;
	cb_TransactionPersonB.checked = cb_TransactionPersonA.checked;
	пTransactionPersonBinp.disabled = пTranBBankinp.disabled = !cb_TransactionPersonB.checked;
	пTransactionStoreB.value = пTransactionStoreA.value;
	пTransactionStoreBinp.value = пTransactionStoreB.valueText = пTransactionStoreA.valueText;
	cb_TransactionStoreB.checked = cb_TransactionStoreA.checked;
	пTransactionStoreBinp.disabled = !cb_TransactionStoreB.checked;

	пTransactionPersonA.value = val;
	пTransactionPersonAinp.value = пTransactionPersonA.valueText = valText;
	пTranABankinp.checked = isBank;
	cb_TransactionPersonA.checked = disabled;
	пTransactionPersonAinp.disabled = пTranABankinp.disabled = !cb_TransactionPersonA.checked;
	пTransactionStoreA.value = valStore;
	пTransactionStoreAinp.value = пTransactionStoreA.valueText = valTextStore;
	cb_TransactionStoreA.checked = disabledStore;
	пTransactionStoreAinp.disabled = !cb_TransactionStoreA.checked;
}

//-->
		</SCRIPT>
	</body>
</HTML>
