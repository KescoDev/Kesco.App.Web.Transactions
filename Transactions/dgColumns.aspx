<%@ Page language="c#" Codebehind="dgColumns.aspx.cs" AutoEventWireup="True" Inherits="transactions.dgColumns" EnableSessionState="False" enableViewState="False" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Настройка колонок поиска</title>
		<META http-equiv="Content-Type" content="text/html; charset=windows-1251">
		<meta name="GENERATOR" Content="Microsoft Visual Studio .NET 7.1">
		<meta name="CODE_LANGUAGE" Content="C#">
		<meta name="vs_defaultClientScript" content="JavaScript">
		<meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
	</HEAD>
	<body MS_POSITIONING="GridLayout">
		<parameter paramKey="TransactionColumns" value="1,2,3,6,9" />
		<div id="place" runat="server"></div>
		<div><input style="WIDTH: 64px; HEIGHT: 24px" type="button" value="OK" onclick="ok()"><input style="WIDTH: 64px; HEIGHT: 24px" type="button" value="Отмена" onclick="javascript:window.close()"></div>
		<script language="javascript">
<!--

function init()
{
	readSearchColumns();
}


function ok()
{
	DialogPageReturn(kescoParams_get('TransactionColumns')[2]);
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
			if (cb==null) continue;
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
			_TransactionColumns += (_TransactionColumns.length==0)?cbc[i].id.substr(3):","+cbc[i].id.substr(3);
			//_TransactionColumns += (_TransactionColumns.length==0)?parseInt(cbc[i].id):","+parseInt(cbc[i].id);
	kescoParams_set("TransactionColumns",_TransactionColumns);
}

function cbClick()
{
	setSearchColumns(event.srcElement.parentElement.parentElement.parentElement);
	readSearchColumns();
}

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


//-->
		</script>
	</body>
</HTML>