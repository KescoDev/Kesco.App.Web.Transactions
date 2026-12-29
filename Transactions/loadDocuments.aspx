<%@ Page language="c#" Codebehind="loadDocuments.aspx.cs" AutoEventWireup="True" Inherits="transactions.loadDocuments" %>
<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Документы в финоперациях</title>
	</HEAD>
	<body>
		<table height="100%" width="100%">
			<tr class="gridHeader">
				<td noWrap align="right" colSpan="6"><A href="javascript:doSrvCmd('OpenLink','vzsverka.aspx')">Анализ
						расчетов между контрагентами</A></td></tr>
			<tr align="center" nowrap>
				<td width="20%">Дата документа</td>
				<td width="20%">Тип документа</td>
				<td width="20%">Организация</td>
				<td width="20%">Наличие подписи</td>
				<td width="20%">Наличие финоперации</td>
				<td width="20%"><cc1:flag id="autoSearch" runat="server"></cc1:flag>Автопоиск</td></tr>
			<tr align="center">
				<td>
					<table cellSpacing="0" cellPadding="0" width="100%">
						<tr>
							<td><cc1:list id="periodType" runat="server" Width="100"></cc1:list></td>
							<td><input id="datePrev" onclick="doSrvCmd('prev')" type="button" value="<<" name="datePrev" runat="server"></td>
							<td id="labelS" align="right">с</td>
							<td id="DocDateBlock"><cc1:date id="DateFrom" runat="server" Width="100%"></cc1:date></td>
							<td id="labelPo" align="right">по</td>
							<td><cc1:date id="DateTo" runat="server" Width="100%"></cc1:date></td>
							<td align="left"><input id="dateNext" onclick="doSrvCmd('next')" type="button" value=">>" name="dateNext" runat="server"></td>
							<td width="100%"></td></tr></table></td>
				<td><cc1:list id="type" runat="server" width="100%"></cc1:list></td>
				<td><cc1:person id="person" runat="server" width="100%"></cc1:person></td>
				<td><cc1:list id="sign" runat="server" width="100%"></cc1:list></td>
				<td><cc1:list id="tranExist" runat="server" width="100%"></cc1:list></td>
				<td><input id="s" onclick="doSrvCmd('Search')" type="button" value="Поиск"></td></tr>
			<tr height="100%">
				<td vAlign="top" colSpan="6" height="100%">
					<div id="tblPlace" style="OVERFLOW: auto" height="100%" valign="top"><%RenderTbl(Response.Output);%></div></td></tr>
			<tr>
				<td colSpan="6"><INPUT id="btnLOAD" style="HEIGHT: 25px" onclick="if(document.activeElement==this) if (confirm('Внимание! Перенесутся только документы с подписью <выполнен> и без финопераций.'))   doSrvCmd('load');" type="button" value="Создать финоперации....">
				</td></tr>
			<tr style="DISPLAY: none">
				<td colSpan="6"><INPUT id="btnSTTN" style="HEIGHT: 25px" onclick="if(document.activeElement==this) doSrvCmd('signTTN');" type="button" value="Подписать ТТН">
					<INPUT id="btnSAtkUsl" style="HEIGHT: 25px" onclick="if(document.activeElement==this) doSrvCmd('signAktUsl');" type="button" value="Подписать Акты услуг">
					<br><INPUT id="btnTTN" style="HEIGHT: 25px" onclick="if(document.activeElement==this) doSrvCmd('TTN');" type="button" value="Загрузить ТТН">
					<INPUT id="btnAtkUsl" style="HEIGHT: 25px" onclick="if(document.activeElement==this) doSrvCmd('AktUsl');" type="button" value="Загрузить Акты услуг">
				</td></tr></table>



	</body>
</HTML>
