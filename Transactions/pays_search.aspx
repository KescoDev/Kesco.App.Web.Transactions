<%@ Page language="c#" Codebehind="pays_search.aspx.cs" AutoEventWireup="True" Inherits="transactions.pays_search" EnableSessionState="False" enableViewState="False" enableViewStateMac="True" %>
<%@ Register TagPrefix="uc1" TagName="Menu" Src="Menu.ascx" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>ѕоиск оплат</title>
		<meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR">
		<meta content="C#" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
	</HEAD>
	<body MS_POSITIONING="GridLayout">
		<parameter paramKey="toolBar" value="true" />
		<parameter paramKey="TransactionColumns" value = "1,2,5,6"/>
		<parameter paramKey="TransactionPageSize" value = "20"/>
		<form id="Form1" method="post" runat="server"><input id="п“ип" type="hidden" value="1">
			<table height="100%" width="100%">
				<tr height="10">
					<td colSpan="2"><uc1:menu id="Menu1" runat="server"></uc1:menu></td></tr>
				<tr height="10">
					<td colSpan="2">
						<table width="100%">
							<tr>
								<td><IMG onmouseover="this.style.cursor = 'hand'" onclick="doSearch()" src="../styles/filterapply.gif"><IMG onmouseover="this.style.cursor = 'hand'" onclick="clearFilter()" src="../styles/delete.gif">‘ильтр<IMG id="imgSwitch" onmouseover="this.style.cursor = 'hand'" onclick="showPanel()" src="../styles/ScrollDownEnabled.gif"> </td>
								<td align="left" width="80%">
									<table>
										<tr>
											<td align="right" width="100">ƒата:</td>
											<td width="100"><input id="пƒиапозон" type="hidden" value="1" kescoType="list" list="1;за день;2;за неделю;3;за мес€ц;4;за квартал;5;за год;6;произвольно" dbType="8"></td>
											<td><input id="tButtonP" onclick="datePrev()" type="button" value="<<"></td>
											<td id="nameS" style="DISPLAY: none">с</td>
											<td width="70"><INPUT id="пƒата—" type="hidden" name="пƒата—" kescoType="date" dbType="4"></td>
											<td id="namePO" style="DISPLAY: none">по</td>
											<td id="fieldPO" style="DISPLAY: none" width="70">
												<INPUT id="пƒатаѕќ" type="hidden" name="пƒатаѕќ" kescoType="date" dbType="4"></td>
											<td align="left">
												<input id="tButtonN" onclick="dateNext()" type="button" value=">>"></td></tr></table></td></tr></table></td></tr>
				<tr id="tr8" style="DISPLAY: none" height="10">
					<td width="60%">
						<table width="100%">
							<tr>
								<td align="right" width="5%"><nobr>ƒокумент-основание</nobr></td>
								<td colSpan="2"><INPUT id="пƒокумент" style="WIDTH: 44.67%; HEIGHT: 22px" type="hidden" size="41" name="пƒокумент" runat="server" kescoType="select" funcCount="Search" funcCaption="GetCaption" allownulls dbType="8" columnName=" одƒокумента">
								</td>
							</tr>
						</table>
					</td>
					<td id="tdColumns" vAlign="top" align="right" rowSpan="7" runat="server"></td>
				</tr>
				<tr id="tr1" style="DISPLAY: none" height="10">
					<td></td>
				</tr>
				<tr id="tr2" style="DISPLAY: none" height="10">
					<td>
						<table>
							<tr>
								<td align="right" width="100">—умма:</td>
								<td>с</td>
								<td width="100"><INPUT id="п—умма—" type="hidden" name="п—умма—" kescoType="float" dbType="9"></td>
								<td>по</td>
								<td width="100"><INPUT id="п—уммаѕќ" type="hidden" name="п—уммаѕќ" kescoType="float" dbType="9"></td>
								<td align="left"><input id="п¬алюта" type="hidden" kescoType="list" list=";;183;руб;184;$;193;Euro" dbType="8"></td>
							</tr>
						</table>
					</td>
				</tr>
				<tr id="tr7" style="DISPLAY: none" height="5">
					<td></td>
				</tr>
				<tr id="tr3" style="DISPLAY: none" height="10">
					<td>
						<table>
							<tr>
								<td width="100"></td>
								<td align="center">Ќазвание</td>
								<td align="center">—чЄт</td>
							</tr>
							<tr>
								<td align="right" width="100">ѕлательщик:</td>
								<td width="200"><INPUT id="пѕлательщик" style="WIDTH: 100%" type="hidden" name="пѕлательщик" runat="server" kescoType="select" funcCount="Search" funcCaption="GetFullName" allownulls="false" dbType="8" caption="плательщик"></td>
								<td width="150"><INPUT id="пѕлательщик—клад" style="WIDTH: 100%" type="hidden" name="пѕлательщик—клад" runat="server" kescoType="select" funcCount="Search" funcCaption="GetCaption" dbType="8" caption="счет получател€" state="8"></td>
							</tr>
							<tr>
								<td align="right" width="100">ѕолучатель:</td>
								<td width="200"><INPUT id="пѕолучатель" style="WIDTH: 100%" type="hidden" name="пѕолучатель" runat="server" kescoType="select" funcCount="Search" funcCaption="GetFullName" allownulls="false" dbType="8" caption="получатель"></td>
								<td width="150"><INPUT id="пѕолучатель—клад" style="WIDTH: 100%" type="hidden" name="пѕолучатель—клад" runat="server" kescoType="select" funcCount="Search" funcCaption="GetCaption" dbType="8" caption="счет получател€" state="8"></td>
							</tr>
						</table>
					</td>
				</tr>
				<tr id="tr6" style="DISPLAY: none" height="10">
					<td>
						<table>
							<tr>
								<td align="right" width="100">ѕоиск проектов:</td>
								<td width="200" colSpan="3"><INPUT id="п‘ильтр" type="hidden" name="п‘ильтр" runat="server" kescoType="list" list=";стандартно;1;непустые разные;2;отличные от корр-го">
								</td>
							</tr>
							<tr>
								<td align="right" width="100"> редит проект:</td>
								<td width="200"><INPUT id="п редитѕроект" style="WIDTH: 100%" type="hidden" name="п редитѕроект" runat="server" kescoType="select" funcCount="Search" funcCaption="GetCaption" dbType="8" caption=" редитѕроект"></td>
								<td vAlign="middle"><span style="WIDTH: 5px"></span><input id="п редитѕроектѕќƒ" type="hidden" value="1" kescoType="flag" state="8"></td>
								<td align="left">c подпроектами
								</td>
							</tr>
							<tr>
								<td align="right" width="100">ƒебет проект:</td>
								<td width="200"><INPUT id="пƒебетѕроект" style="WIDTH: 100%" type="hidden" name="пƒебетѕроект" runat="server" kescoType="select" funcCount="Search" funcCaption="GetCaption" dbType="8" caption="ƒебетѕроект"></td>
								<td vAlign="middle"><span style="WIDTH: 5px"></span><input id="пƒебетѕроектѕќƒ" type="hidden" value="1" kescoType="flag" state="8"></td>
								<td align="left">c подпроектами
								</td>
							</tr>
						</table>
					</td>
				</tr>
				<tr id="tr9" style="DISPLAY: none" height="5">
					<td></td>
				</tr>
				<tr id="tr4" style="DISPLAY: none" height="10">
					<td colspan="2">
						<table width="100%">
							<tr>
								<td align="right" width="10%">»зменил:</td>
								<td width="15%"><INPUT id="п»зменил" style="WIDTH: 100%" type="hidden" name="п»зменил" runat="server" kescoType="select" funcCount="Search" funcCaption="GetCaption" dbType="8" caption="счет получател€">
								</td>
								<td width="1%">с</td>
								<td width="5%"><INPUT id="п»зменено—" type="hidden" name="п»зменено—" kescoType="date" dbType="4"></td>
								<td width="1%">по</td>
								<td width="5%"><INPUT id="п»змененоѕќ" type="hidden" name="п»змененоѕќ" kescoType="date" dbType="4"></td>
								<td align="right" width="50%"><nobr>записей на странице</nobr></td>
								<td align="left" width="5%">
									<input id="п«аписей" style="WIDTH: 28px; HEIGHT: 22px" type="hidden" size="1" kescoType="int">
								</td>
							</tr>
						</table>
					</td>
				</tr>
				<tr id="tr5" style="DISPLAY: none" height="10">
					<td colspan="2"></td>
				</tr>
				<tr>
					<td colSpan="2"></IFRAME><iframe id="dg" src="dgSearch.aspx" frameBorder="no" width="100%" height="100%"></iframe>
					</td>
				</tr></table></form>
		<script language="JavaScript" src="_search.js" type="text/javascript"></script>
		<script language="javascript">
<!--

function fnCancelDefault() 
{
	if (event.dataTransfer.effectAllowed!="uninitialized")
		if(event.dataTransfer.getData("Text").indexOf('tf;')==0)
			event.returnValue = false; 
}

function fnGetInfo() 
{
	var tr = event.srcElement.parentElement;
	var tbl = tr.parentElement;
	var row_from = parseInt(event.dataTransfer.getData("Text").replace(/tf;/,"").split(':')[0]);
	
	if (parent != null)
		if(parent.dg != null)
		{
			if (tr.cells[0].firstChild.checked && tbl.rows[row_from].cells[0].firstChild.checked)
				parent.dg.MoveColumns(tbl.rows[row_from].cells[1].innerText,tr.cells[1].innerText);
		}
	
	tbl.moveRow(row_from,tr.rowIndex);

	readSearchColumns(true);
	setSearchColumns(tbl)
	//wsdirect('srv.asmx','orderColumn1',new Array('sourceID',event.dataTransfer.getData("Text").replace(/tf;/,"").split(':')[1],'destID',event.srcElement.getAttribute('columnID')), orderColumnCallBack);	
	
	
	//GetCheckedColumns();
}
function fnSetInfo() 
{  
	if(event.srcElement.tagName=="TD")
	{ 
		var tr=event.srcElement.parentElement;
		event.dataTransfer.setData("Text","tf;"+tr.rowIndex+":"+event.srcElement.getAttribute('columnID'));
		event.dataTransfer.effectAllowed = "move";
	}
}

function moveRows(srcName, dstName)
{
	tbl = document.getElementById('tColumns');
	if (tbl == null) return;
	
	for(i=0;i<tbl.rows.length;i++)
	{
		if (tbl.rows[i].cells[1].innerText == srcName) srcIndex = tbl.rows[i].rowIndex;
		if (tbl.rows[i].cells[1].innerText == dstName) dstIndex = tbl.rows[i].rowIndex;
	}
	
	tbl.moveRow(srcIndex,dstIndex);

	readSearchColumns(true);
	setSearchColumns(tbl)
}


document.getElementById('пѕолучатель').AfterValueChanged = раскрытие—клада;
document.getElementById('пѕлательщик').AfterValueChanged = раскрытие—клада;

document.getElementById('п редитѕроект').AfterValueChanged = раскрытиеѕодпроекта;
document.getElementById('пƒебетѕроект').AfterValueChanged = раскрытиеѕодпроекта;

document.getElementById('пѕлательщик—клад').getSearchParams = фильтр—кладаѕлательщика;
document.getElementById('пѕолучатель—клад').getSearchParams = фильтр—кладаѕолучател€;

document.getElementById('пƒокумент').getSearchParams = фильтрƒокументаќсновани€;



document.getElementById('п«аписей').AfterValueChanged = изменение–азмера;

var _TransactionColumns = "";
var _pageSize = "";

function изменение–азмера(obj)
{
	kescoParams_set('TransactionPageSize', obj.value);
}

function init()
{
	var sPanel = kescoParams_get('toolBar');
	showPanel(sPanel[2]);
	
	var obj = kescoParams_get('TransactionPageSize');
	if(obj !=null)
	{
		_pageSize = obj[2];
		document.getElementById('п«аписей').setValue(obj[2]);
	}
	var obj = kescoParams_get('docID');
	if (obj != null)
	{
		document.getElementById('пƒокумент').setValue(obj[2]);
		document.getElementById('пƒокумент').setState(8);
		doSearch();
	}	
	
	контрольƒаты(document.getElementById('пƒиапозон'));
	
	readSearchColumns();
}

function readSearchColumns(onlyCheck)
{
	var obj = kescoParams_get('TransactionColumns');
	if (obj !=null)
		_TransactionColumns = obj[2];
	
	if (arr=_TransactionColumns.split(','))
		for(i=arr.length-1;i>-1;i--)
		{
			var cb = document.getElementById("cb_"+arr[i]);
			if (onlyCheck == null)
			{
				var tr = cb.parentElement.parentElement;
				var tbl = tr.parentElement;
				tbl.moveRow(tr.rowIndex,0);
			}
			cb.checked = true;
		}
}

function setSearchColumns(tbl)
{
	if (tbl == null) return;
	cbc = tbl.all;
	if (cbc ==null) return;
	_TransactionColumns ="";
	for(i=0;i<cbc.length;i++)
		if (cbc[i].checked)
			_TransactionColumns += (_TransactionColumns.length==0)?cbc[i].id.substr(3,1):","+cbc[i].id.substr(3,1);
	kescoParams_set("TransactionColumns",_TransactionColumns);
}

function cbClick()
{
	setSearchColumns(event.srcElement.parentElement.parentElement.parentElement);
	readSearchColumns();
}

//showPanel();

function раскрытиеѕодпроекта(obj)
{
	if (obj.value != "")
		document.getElementById(obj.id+'ѕќƒ').setState(1);
	else
	{
		document.getElementById(obj.id+'ѕќƒ').setValue(1);
		document.getElementById(obj.id+'ѕќƒ').setState(8);
	}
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
	
	if (sString.length != 0)
	return "persons=" + sString + "A";
}


function фильтр—кладаѕлательщика()
{
	var sString = new String();
	
	if (document.getElementById('пѕлательщик').value != "")
		sString += "&storeManager="+ document.getElementById('пѕлательщик').value;
	
	
	return sString;
}

function фильтр—кладаѕолучател€()
{
	var sString = new String();
	
	if (document.getElementById('пѕолучатель').value != "")
		sString += "&storeManager="+ document.getElementById('пѕолучатель').value;
		
	
	return sString;
}

function раскрытие—клада(obj)
{
	if (obj.value != "")
		document.getElementById(obj.id +'—клад').setState(1);
	else
	{
		document.getElementById(obj.id +'—клад').setValue("");
		document.getElementById(obj.id +'—клад').setState(8);
	}
}

//-->
		</script>

	</body>
</HTML>
