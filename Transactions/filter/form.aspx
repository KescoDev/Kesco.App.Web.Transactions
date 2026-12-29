<%@ Page language="c#" Codebehind="form.aspx.cs" AutoEventWireup="false" Inherits="transactions.filter.form" %>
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
		<div id=filterText></div>
		<table id=filterTable></table>
		<div align="right"><input style="WIDTH: 64px; HEIGHT: 24px" type="button" value="OK" onclick="ok()"><input style="WIDTH: 64px; HEIGHT: 24px" type="button" value="Отмена" onclick="javascript:window.close()"></div>
				
	<script language=javascript>
<!--

var searchString = "";
var searchCaption = "";

function ok()
{
	for(i=0;i<filterText.children.length;i++)
	{
		searchCaption += filterText.children[i].innerText + "; ";
	}
	//return;
	//alert(searchString);
	DialogPageReturn(searchString+String.fromCharCode(31)+searchCaption);
	
}

function cbClick()
{
	if (event.srcElement.checked)
	{
		str = "<div parentID= "+event.srcElement.getAttribute("id")+" id='div_"+event.srcElement.getAttribute("id")+"'>"+event.srcElement.parentElement.nextSibling.innerText+" <a href=javascript:fillValue('"+event.srcElement.getAttribute("id")+"')><span id='span_"+event.srcElement.getAttribute("id")+"'>[значение]<span></a></div>";
		filterText.innerHTML += str;
	}
	else
		filterText.all('div_'+event.srcElement.getAttribute("id")).removeNode(true);
}



function fillValue(id)
{
	
	if (place.all(id) == null) return;
	if (!(type = place.all(id).parentElement.getAttribute('sType'))) return;
	if (!(columnName = place.all(id).parentElement.getAttribute('columnName'))) return;
	
	
	switch(type.substr(1,1))
	{
		case "0":case "1":case "2":
			if (!(url = place.all(id).parentElement.getAttribute('url'))) return;
			if (url != 'OPENDOCVIEW')
			{
				DialogPageOpen(url);
				if (GetDlgRez() ==1)
				{
					//document.all('span_'+id).innerText = GetRetVal().split(String.fromCharCode(31))[1];
					formatValue(document.all('span_'+id),GetRetVal(),type)
					addFilter(columnName,GetRetVal(),type);
				}
			}
			else
				srv4js('SEARCH',null,docView_Result,document.all('span_'+id));
			break;
		case "3":
			if (!(url = place.all(id).parentElement.getAttribute('url'))) return;
			if (!(listValues = place.all(id).parentElement.getAttribute('listValues'))) return;
			DialogPageOpen(url+"&listValues="+listValues);
			if (GetDlgRez() ==1)
			{
				//document.all('span_'+id).innerText = GetRetVal().split(String.fromCharCode(31))[1];
				formatValue(document.all('span_'+id),GetRetVal(),type)
				addFilter(columnName,GetRetVal(),type);
			}
			break;
		default:
			break;
	}
	
}


function docView_Result(rez,obj)
{
	 //значение контрола уже сброшено
	if(!rez.error)
		switch(rez.value)
		{
			case '-1': alert('Ошибка взаимодействия с архивом документов!'); break;
			case '0': break;
			default:  
				obj.innerText = "Документ с кодом " + rez.value;
				id = obj.parentElement.parentElement.getAttribute('parentID');
				if (place.all(id) == null) return;
				if (!(columnName = place.all(id).parentElement.getAttribute('columnName'))) return;
				addFilter(columnName,rez.value,'')
				break;
		}
	else
		alert(rez.errorMsg);
}

function formatValue(obj, value, type)
{
	switch(type.substr(1,1))
	{
		case '0':
			value = value.split(String.fromCharCode(31))[1];
			obj.innerText = value;
			break;
		case '1':
			value = value.split(String.fromCharCode(31))[1];
			if (type.substr(0,1)=='3')
			{
				if (value.split('|')[0] == value.split('|')[1])
					obj.innerText = "за " +value.split('|')[0];
				else if (value.split('|')[0].length == 0)
					obj.innerText = "по " + value.split('|')[1];
				else if (value.split('|')[1].length == 0)
					obj.innerText = "c " + value.split('|')[0];
				else
					obj.innerText = "с " +value.split('|')[0] +" по " + value.split('|')[1];
			}
			else
			{
				if (value.split('|')[0] == value.split('|')[1])
					obj.innerText = "равна " +value.split('|')[0];
				else if (value.split('|')[0].length == 0)
					obj.innerText = "по " + value.split('|')[1];
				else if (value.split('|')[1].length == 0)
					obj.innerText = "c " + value.split('|')[0];
				else
					obj.innerText = "с " +value.split('|')[0] +" по " + value.split('|')[1];
			}
			break;
		case '2':
			values = value.split(String.fromCharCode(31));
			obj.innerText = values[1] + ((values[3]=='1')?" c подпроектами":"");
			break;
		case '3':
			alert(value);
			values = value.split(String.fromCharCode(31));
			obj.innerText = values[1];
			break;
	}
}


function addFilter(columnName,value, type)
{
	switch(type.substr(1,1))
	{
	
		case '1':
			value = value.split(String.fromCharCode(31))[1];
			if (value.split('|')[0] == value.split('|')[1])
				searchString += (searchString.length==0)? columnName + "=" + value.split('|')[0]:"&" + columnName + "=" +value.split('|')[0];
			else if (value.split('|')[0].length == 0)
				searchString += (searchString.length==0)? columnName + "_ПО=" + value.split('|')[1]:"&" + columnName + "_ПО=" +value.split('|')[1];
			else if (value.split('|')[1].length == 0)
				searchString += (searchString.length==0)? columnName + "_С=" + value.split('|')[0]:"&" + columnName + "_С=" +value.split('|')[0];
			else
			{
				searchString += (searchString.length==0)? columnName + "_С=" + value.split('|')[0]:"&" + columnName + "_С=" +value.split('|')[0];
				searchString += (searchString.length==0)? columnName + "_ПО=" + value.split('|')[1]:"&" + columnName + "_ПО=" +value.split('|')[1];
			}
			alert(searchString);
			break;
		default:
			value  = value.split(String.fromCharCode(31))[0];
			searchString += (searchString.length==0)? columnName + "=" + value:"&" + columnName + "=" +value;
			break;
	}
}

//-->
</script>
	</body>
</HTML>
