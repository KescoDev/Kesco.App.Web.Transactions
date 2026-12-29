<%@ Page language="c#" Codebehind="inputForm.aspx.cs" AutoEventWireup="false" Inherits="transactions.filter.inputForm" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Выбор значения</title>
		<meta name="GENERATOR" Content="Microsoft Visual Studio .NET 7.1">
		<meta name="CODE_LANGUAGE" Content="C#">
		<meta name="vs_defaultClientScript" content="JavaScript">
		<meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
	</HEAD>
	<body MS_POSITIONING="GridLayout">
		<div id="btree" style="DISPLAY: none" align="center"><nobr><input style="WIDTH: 100px" id="btree_ctrl" type="hidden" kescoType="select" funcCount="Search" funcCaption="GetCaption" runat="server"><span style="WIDTH: 5px"></span><input id="btree_ctrl_ПОД" type="hidden" value="1" kescoType="flag" state="8">c 
				подпроектами</nobr></div>

		<div id="money" style="DISPLAY: none" align="center"><input id="money_ctrl" type="hidden" kescoType="float"></div>
		<div id="dmoney" style="DISPLAY: none" align="center">
			Сумма: с <input id="dmoney_ctrl1" type="hidden" kescoType="float"> по <input id="dmoney_ctrl2" type="hidden" kescoType="float">
		</div>
		<div id="string" style="DISPLAY: none" align="center"><input id="string_ctrl" type="hidden" kescoType="string"></div>
		<div id="list" style="DISPLAY: none" align="center"><input id="list_ctrl" type="hidden" kescoType="list"></div>
		<div id="date" style="DISPLAY: none" align="center">
			<table>
				<tr>
					<td align="right" width="100">Дата:</td>
					<td width="100"><input id="пДиапозон" type="hidden" value="1" kescoType="list" list="1;за день;2;за неделю;3;за месяц;4;за квартал;5;за год;6;произвольно" dbType="8"></td>
					<td><input id="tButtonP" onclick="datePrev()" type="button" value="<<"></td>
					<td id="nameS" style="DISPLAY: none">с</td>
					<td width="70"><INPUT id="пДатаС" type="hidden" name="пДатаС" kescoType="date" dbType="4"></td>
					<td id="namePO" style="DISPLAY: none">по</td>
					<td id="fieldPO" style="DISPLAY: none" width="70"><INPUT id="пДатаПО" type="hidden" name="пДатаПО" kescoType="date" dbType="4"></td>
					<td align="left"><input id="tButtonN" onclick="dateNext()" type="button" value=">>"></td>
				</tr>
			</table>
		</div>
		<div align="center"><input type="button" value='ДА' onclick="retValue()"><input type="button" value='НЕТ' onclick='closeWindow()'></div>
		<script language="JavaScript" src="../_search.js" type="text/javascript"></script>
		<script language="javascript">
<!--

document.all('btree_ctrl').AfterValueChanged = раскрытиеПодпроекта;

function раскрытиеПодпроекта(obj)
{
	if (obj.value != "")
		document.all(obj.id+'_ПОД').setState(1);
	else
	{
		document.all(obj.id+'_ПОД').setValue(1);
		document.all(obj.id+'_ПОД').setState(8);
	}
}

var type= '';

function init()
{
	if (type = kescoParams_get('type'))
		if (document.all(type[2]) != null)
		{
			type= type[2];
			document.all(type).style.display = 'block';
			switch(type)
			{
				case 'list':
					if (l = kescoParams_get('listValues'))
					{
						document.all('list_ctrl').setList(l[2]);
						document.all('list_ctrl').setValue(l[2].split(';')[0]);
					}
					break;
				case 'date':
					контрольДаты(document.all('пДиапозон'));
					break;
			}
		}
}

function retValue()
{
	var _retVal = "";
	switch(type)
	{
		case 'dmoney':
			if (document.all('dmoney_ctrl1').isChanged())
				_retVal = document.all('dmoney_ctrl1').value;
		
			if (document.all('dmoney_ctrl2').isChanged())
				_retVal += "|"+document.all('dmoney_ctrl2').value;
			break;
		case 'btree':
			if (document.all(type+"_ctrl").isChanged())
				_retVal = document.all(type+"_ctrl").valueText+ String.fromCharCode(31)+  document.all(type+"_ctrl").value + String.fromCharCode(31)+  document.all(type+"_ctrl_ПОД").value;
			break;
		case 'date':
			if (document.all('пДатаС').isChanged())
				_retVal = document.all('пДатаС').value;
				
			if (document.all('пДатаПО').isChanged())
				_retVal += "|"+document.all('пДатаПО').value;
			else
				_retVal += "|";
			break;
		case 'list':
			//alert(document.all(type+"_ctrl").valueText);
			_retVal = document.all(type+"_ctrl").valueText + String.fromCharCode(31)+  document.all(type+"_ctrl").value;
			break;
		default:
			if (document.all(type+"_ctrl").isChanged())
				_retVal = document.all(type+"_ctrl").value;
			break;
	}
	alert(_retVal);
	if (_retVal != "")
		DialogPageReturn(String.fromCharCode(31)+_retVal);
	else
		window.close();
}

function closeWindow()
{
	window.opener = this;
	window.close();
}

//-->
		</script>
	</body>
</HTML>
