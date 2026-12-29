<%@ Page language="c#" Codebehind="dgSearch.aspx.cs" AutoEventWireup="True" Inherits="transactions.dgSearch" enableViewState="True" EnableSessionState="True" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<META http-equiv="Content-Type" content="text/html; charset=windows-1251">
		<meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR">
		<meta content="C#" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
	</HEAD>
	<body MS_POSITIONING="GridLayout">
		<form id="Form1" method="post" runat="server"><asp:datagrid id="dg" style="FILTER: progid:DXImageTransform.Microsoft.Alpha(Opacity=40, FinishOpacity=0, Style=0, Enabled=false)" runat="server" CssClass="grid8" AllowSorting="True" AllowPaging="True" PageSize="30" Width="100%" AutoGenerateColumns="False" onselectedindexchanged="dg_SelectedIndexChanged">
				<AlternatingItemStyle CssClass="gridItemA"></AlternatingItemStyle>
				<ItemStyle CssClass="gridItem"></ItemStyle>
				<HeaderStyle Wrap="False" HorizontalAlign="Center" CssClass="gridHeader"></HeaderStyle>
				<Columns>
					<asp:TemplateColumn SortExpression="КодТранзакции" HeaderText="код">
						<ItemStyle HorizontalAlign="Center"></ItemStyle>
						<ItemTemplate>
							<A href="#"  onclick='openTransaction(<%# DataBinder.Eval(Container, "DataItem.КодТранзакции") %>,<%# DataBinder.Eval(Container, "DataItem.КодТипаТранзакции") %>);'>
								<%# (_group=="")?DataBinder.Eval(Container, "DataItem.КодТранзакции"):"..." %>
							</A>
						</ItemTemplate>
					</asp:TemplateColumn>
				</Columns>
				<PagerStyle Position=TopAndBottom Mode="NumericPages"></PagerStyle>
			</asp:datagrid>
			<div id="divEmpty" align="center" runat="server"><img src="/styles/warning.gif"> - не 
				найдено ни одной
				записи.</div><input id="gString" type="hidden" name="gString" runat="server"> </form>
		<script language="javascript">
<!--

var summCurrencyString = '<%=summCurrencyString%>';
if (window.parent !=null && window.parent.document.getElementById('summString') !=null)
{
	if (summCurrencyString != '')
		window.parent.document.getElementById('summString').innerHTML = 'Найдено операций на сумму:' +summCurrencyString;
	else
		window.parent.document.getElementById('summString').innerHTML = '';
}	
if (document.getElementById('dg') != null)
	window.status = "Найдено " +<%=rows%> + " записей.";
else
	window.status = "";
	
		function fnCancelDefault1() 
		{
			if (event.dataTransfer.effectAllowed!="uninitialized")
				if (event.dataTransfer.getData("Text").indexOf('dg;')==0)	
						event.returnValue = false;
		}
		
		function fnGetInfo1() 
		{
			//alert(event.srcElement.tagName);
			td = event.srcElement;
			oldIndex=parseInt(event.dataTransfer.getData("Text").replace(/dg;/,"").split(':')[0]);
			newIndex=td.cellIndex;
			if(oldIndex==newIndex) return;
			table = td.parentElement.parentElement.parentElement;
			//parent.moveRows(table.rows[1].cells[oldIndex].innerText, table.rows[1].cells[newIndex].innerText);
			MoveColumns(table.rows[1].cells[oldIndex].innerText,table.rows[1].cells[newIndex].innerText);
		}
		
		
		function MoveColumns(srcName, dstName)
		{
			tb=document.getElementById('dg');
			for(i=1;i<tb.rows[1].cells.length;i++)
			{
				if(tb.rows[1].cells[i].innerText==srcName) srcIndex=i;
				if(tb.rows[1].cells[i].innerText==dstName) dstIndex=i;
			}
			
			if (srcIndex < dstIndex) 
				dstIndex++;

			
			for(i=1;i<tb.rows.length;i++)
			{
				cell = tb.rows[i].cells[dstIndex];
				if (cell == null)
					tb.rows[i].insertBefore(tb.rows[i].cells[srcIndex]);
				else
					tb.rows[i].insertBefore(tb.rows[i].cells[srcIndex],cell);
			}
			
			setcolumnOrder()
		}
		
		function fnSetInfo1() 
		{  
			obj = event.srcElement;
			while(obj.tagName!="TD")
				obj = obj.parentElement;
			event.dataTransfer.setData("Text","dg;"+obj.cellIndex+":"+obj.getAttribute('columnID'));
			event.dataTransfer.effectAllowed = "move";
		}

setCTRL();

function setcolumnOrder()
{
	if (document.getElementById('dg') != null)
	{
		ids = "";
		if (row = document.getElementById('dg').rows[1])
			for(i=0;i<row.cells.length;i++)
				if (cID = row.cells[i].getAttribute("columnID"))
					if (ids.length == 0)
						ids = cID;
					else
						ids += "," + cID;
		
	}
	window.parent.kescoParams_set('TransactionColumns',ids);
}
//if (parent !=null && parent.dgColumns != null)
//	if (parent.dgColumns.document.getElementById('refillColumns') != null)
//		parent.dgColumns.document.getElementById('refillColumns').value = "";


function setCTRL()
{
	var cbString = new String();
	if (document.getElementById('gString').value == "") return;
	cbString = document.getElementById('gString').value;
	cbString = cbString.split(';');
	
	for(i=0;i<cbString.length;i++)
		if (document.getElementById(cbString[i]) != null)
			document.getElementById(cbString[i]).checked = true;
	
}

function openTransaction(id, type)
{		
	window.open("finop.aspx?id=" + encodeURIComponent(id), "", "status=no,toolbar=no,menubar=no,location=no,resizable=yes,scrollbars=yes");	
}

function _doGroup() 
{
		theform = document.forms[0];
		theform.__EVENTTARGET.value = "group:"+event.srcElement.id;
		theform.__EVENTARGUMENT.value = event.srcElement.checked;
		theform.submit();
}

function _doSort(eventTarget) 
{
		theform = document.forms[0];
		theform.__EVENTTARGET.value = "sort:"+eventTarget;
		theform.__EVENTARGUMENT.value = "";
		theform.submit();
}

//--></script>

	</body>
</HTML>