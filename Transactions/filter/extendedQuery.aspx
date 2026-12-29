<%@ Page language="c#" Codebehind="extendedQuery.aspx.cs" AutoEventWireup="false" Inherits="transactions.filter.extendedQuery" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Набор фильтра</title>
		<meta name="GENERATOR" Content="Microsoft Visual Studio .NET 7.1">
		<meta name="CODE_LANGUAGE" Content="C#">
		<meta name="vs_defaultClientScript" content="JavaScript">
		<meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
	</HEAD>
	<body MS_POSITIONING="GridLayout">
		<div id="place" runat="server"></div>
		<hr>
		<div id="filterText"></div>
		<table id="filterTable"></table>
		<div align="right"><input style="WIDTH: 64px; HEIGHT: 24px" type="button" value="OK" onclick="ok()"><input style="WIDTH: 64px; HEIGHT: 24px" type="button" value="Отмена" onclick="javascript:window.close()"></div>

		<script language="javascript">
<!--

var searchString = "";
var searchCaption = "";

function init()
{
	var tbl = document.all('place').firstChild;
	for(i=0;i<tbl.rows.length;i++)
		if (vals = kescoParams_get(tbl.rows[i].cells[0].firstChild.id))
		{
			tbl.rows[i].cells[0].firstChild.checked = true;
			cbClick(tbl.rows[i].cells[0].firstChild);
		}
}


function ok()
{
	searchCaption = "";
	searchString = "";
	for(i=0;i<filterText.children.length;i++)
	{
		searchCaption += filterText.children[i].innerText + "; ";
		searchString += (searchString.length ==0?"":"&") + filterText.children[i].parentID + "=1";
	}
	//alert(searchString);
	//return;
	
	DialogPageReturn(searchString+String.fromCharCode(31)+searchCaption);
	
}

function cbClick(ctrl)
{
	if (ctrl == null) ctrl = event.srcElement;
	if (ctrl == null) return;
	
	if (ctrl.checked)
	{
		str = "<div parentID= "+ctrl.getAttribute("id")+" id='div_"+ctrl.getAttribute("id")+"'>"+ctrl.parentElement.nextSibling.innerText+" </div>";
		filterText.innerHTML += str;
	}
	else
		filterText.all('div_'+ctrl.getAttribute("id")).removeNode(true);
}

//-->
		</script>
	</body>
</HTML>
