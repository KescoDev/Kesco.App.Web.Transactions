<%@ Page language="c#" Codebehind="VzSverka.aspx.cs" AutoEventWireup="True" Inherits="transactions.VzSverka" %>
<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>

<HTML>
	<HEAD>
		<title>Формирование акта сверки</title>
		<style media="print" type="text/css">
			.noprint { DISPLAY: none }
			IMG { DISPLAY: none }
			IFRAME { DISPLAY: block }
		</style>
	</HEAD>
	<body>
		<table cellSpacing="0" cellPadding="0" width="100%" height="100%">
			<tr class="gridHeader noprint">
				<td noWrap><b>Cверка расчетов между контрагентами</b></td>
				<td align="right"><A href="javascript:doSrvCmd('OpenLink','loaddocuments.aspx')">проведение финопераций</A></td>
			</tr>
			<tr class='noprint'>
				<td colSpan="2">
					<table cellSpacing="0" cellPadding="0" width="100%">
						<tr class="gridHeader">
							<td align="left">Тип отчета</td>
							<td><A onclick="doSrvCmd('FilterClear');" href="#"><IMG src="/styles/delete.gif" border="0">Очистить фильтр</A></td>
						</tr>
						<tr>
							<td><INPUT id="Akt" onclick="cbClick();" type="radio" CHECKED name="t">Акт сверки</td>
							<td align="center" rowSpan="3">
								<input id="btnShow" style="BACKGROUND: buttonface" onclick="doIt('Show');" type="button" value="Посмотреть отчет">
								<input id="btnSave" style="BACKGROUND: buttonface" disabled onclick="doIt('Save');" type="button" value="Сохранить в архив">
							</td>
						</tr>
						<tr>
							<td><INPUT id="Ved" onclick="cbClick();" type="radio" name="t">Оборотная ведомость</td>
						</tr>
						<tr>
							<td><INPUT id="Deb" onclick="cbClick();" type="radio" name="t">Дебиторская задолженность</td>
						</tr>
					</table>
				</td>
			</tr>
			<tr class='noprint'>
				<td colSpan="2">
					<hr width="100%" SIZE="1">
				</td></tr>
			<tr class='noprint'>
				<td width="120">По договору:</td>
				<td><cc1:doc id="Dogovor" runat="server" Width="100%"></cc1:doc></td>
			</tr>
			<tr class='noprint'>
				<td width="120">По приложению:</td>
				<td><cc1:doc id="Prilozhenie" runat="server" Width="100%"></cc1:doc></td>
			</tr>
			<tr class='noprint'>
				<td colSpan="2"><hr width="100%" SIZE="1"></td>
			</tr>
			<tr class='noprint'>
				<td>Лицо 1:</td>
				<td><cc1:person id="Person1" runat="server" Width="100%" CLID="4"></cc1:person></td>
			</tr>
			<tr class='noprint'>
				<td>&nbsp;</td>
				<td>
					<table cellSpacing="0" cellPadding="0" width="100%">
						<tr>
							<td noWrap width="120">Первая подпись: </td>
							<td><cc1:person id="Person1Sign1" runat="server" Width="200px" CLID="4"></cc1:person></td>
						</tr>
						<tr>
							<td noWrap>Вторая подпись: </td>
							<td><cc1:person id="Person1Sign2" runat="server" Width="200px" CLID="4"></cc1:person></td>
						</tr>
					</table>
				</td>
			</tr>
			<tr id="pRow" class='noprint'>
				<td>Лицо 2:</td>
				<td><cc1:person id="Person2" runat="server" Width="100%" CLID="4"></cc1:person></td>
			</tr>
			<tr id="p1Row" style="DISPLAY: none" class='noprint'>
				<td>Лицо 2:</td>
				<td><span id="Persons2Data"><%RenderPersons2Data(Response.Output);%></span><cc1:person id="Persons2" runat="server" Width="100%"></cc1:person></td>
			</tr>
			<tr id="tRow" style="DISPLAY: none" class='noprint'>
				<td>Тема лица 2:</td>
				<td><span id="Themes2Data"><%RenderThemes2Data(Response.Output);%></span><cc1:theme id="Themes2" runat="server" Width="100%"></cc1:theme></td>
			</tr>
			<tr class='noprint'>
				<td>&nbsp;</td>
				<td>
					<table cellSpacing="0" cellPadding="0" width="100%">
						<tr>
							<td noWrap width="120">Первая подпись: </td>
							<td><cc1:person id="Person2Sign1" runat="server" Width="200px" CLID="4"></cc1:person></td>
						</tr>
						<tr>
							<td noWrap>Вторая подпись: </td>
							<td><cc1:person id="Person2Sign2" runat="server" Width="200px" CLID="4"></cc1:person></td>
						</tr>
					</table>
				</td>
			</tr>
			<tr class='noprint'>
				<td colSpan="2"><hr width="100%" SIZE="1"></td>
			</tr>
			<tr class='noprint'>
				<td>&nbsp;</td>
				<td>
					<table cellSpacing="0" cellPadding="0">
						<tr>
							<td width="120">Валюта расчетов:</td>
							<td><cc1:list id="Currency" runat="server" Width="100px"></cc1:list></td>
							<td noWrap align="right" width="120"></td>
							<td></td>
						</tr>
					</table>
				</td>
			</tr>
			<tr class='noprint'>
				<td colSpan="2">
					<hr width="100%" SIZE="1">
				</td></tr>
			<tr class='noprint'>
				<td id="dateCaption">Период</td>
				<td id="dateCell">
					<table cellSpacing="0" cellPadding="0" width="100%">
						<tr>
							<td><cc1:list id="periodType" runat="server" Width="100"></cc1:list></td>
							<td><input id="datePrev" onclick="doSrvCmd('prev')" type="button" value="<<" name="datePrev" runat="server"></td>
							<td id="labelS" align="right">с</td>
							<td id="DocDateBlock"><cc1:date id="DateFrom" runat="server" Width="100%"></cc1:date></td>
							<td id="labelPo" align="right">по</td>
							<td><cc1:date id="DateTo" runat="server" Width="100%"></cc1:date></td>
							<td align="left"><input id="dateNext" onclick="doSrvCmd('next')" type="button" value=">>" name="dateNext" runat="server"></td>
							<td width="100%"></td>
						</tr>
					</table>
				</td>
			</tr>
			<tr id="frm" height="100%">
				<td colspan="2">
					<iframe frameBorder="0" id="ifrReport" src="" width="100%" height="100%" target="_blank" border="0"></iframe>
				</td>
			</tr>
		</table>

		<script language="javascript">
<!--

function cbClick()
{
	//if(event.srcElement.name=="t" && !document.getElementById('show').checked && !document.getElementById('save').checked)
	//	document.getElementById('show').checked = true;
	doSrvCmd('CheckElement', event.srcElement.id);
}

function doIt(cmd)
{
	p="";
	if (document.getElementById('Akt').checked)
		p='Akt';
	else if(document.getElementById('Ved').checked)
		p='Ved';
	else if(document.getElementById('Deb').checked)
		p='Deb';

	if(p==""){alert("Укажите тип отчета");return;}
	if (cmd.length>0)
		doSrvCmd(cmd,p);
		//doSrvCmd('ShowVed');doSrvCmd('SaveAkt');doSrvCmd('ShowAkt');
}

//http://test/ReportServer?/SchReports/Sverka&amp;rc:parameters=false&amp;rs:ClearSession=true
//-->
		</script>
	</body>
</HTML>
