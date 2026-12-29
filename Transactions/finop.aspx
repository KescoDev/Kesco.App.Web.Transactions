<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<%@ Register TagPrefix="uc1" TagName="menu" Src="menu.ascx" %>
<%@ Page language="c#" Codebehind="finop.aspx.cs" AutoEventWireup="True" Inherits="transactions.finop2" %>

<HTML>
	<HEAD>
		<title>финансовые операции</title>
	</HEAD>
	<body>
		<uc1:menu id="Menu1" runat="server"></uc1:menu><br><br>
		<table cellSpacing="0" cellPadding="0" width="100%" <%if (IsAuto){%> style="BORDER-COLLAPSE:collapse;" border=1 <%} else {%> border=0 <%}%>>
			<tr>
				<td noWrap align="right">Тип фин. операции</td>
				<td colSpan="2"><cc1:list id="Type" Width="100%" runat="server"></cc1:list></td></tr>
			<tr>
				<td noWrap align="right">Служебная записка</td>
				<td colSpan="2"><cc1:doc id="Doc1" Width="100%" runat="server"></cc1:doc></td></tr>
			<tr>
				<td noWrap align="right">Документ подтверждения</td>
				<td colSpan="2"><cc1:doc id="Doc2" Width="100%" runat="server"></cc1:doc></td></tr>
			<tr>
				<td align="right">Договор</td>
				<td colSpan="2"><cc1:doc id="Doc3" Width="100%" runat="server"></cc1:doc></td></tr>
			<tr>
				<td noWrap align="right">Приложение к договору</td>
				<td colSpan="2"><cc1:doc id="Doc4" Width="100%" runat="server"></cc1:doc></td></tr>

			<tr><td height="14" colspan="3"></td></tr>
			<tr><td colspan="3"><table cellSpacing="0" cellPadding="0" width="100%" border="0">
						<tr>
							<td noWrap align="right" width="80">Дата</td>
							<td colSpan="2"><cc1:date id="Date" runat="server"></cc1:date></td>
						</tr>
						<tr id="ResourceBlock">
							<td noWrap align="right" width="80">Количество</td>
							<td colSpan="2">
								<table cellSpacing="0" cellPadding="0" width="100%" border="0">
									<tr>
										<td><cc1:number id="Amount" Width="120" runat="server"></cc1:number></td>
										<td align="right">Ресурс</td>
										<td width="100%"><cc1:resource id="Resource" Width="100%" runat="server"></cc1:resource></td>
									</tr>
								</table>
							</td>
						</tr>
						<tr>
							<td noWrap align="right" width="80">Сумма</td>
							<td colSpan="2">
								<table cellSpacing="0" cellPadding="0" border="0">
									<tr>
										<td><cc1:number id="Summa" Width="120" MinScale="2" MaxScale="2" runat="server"></cc1:number></td>
										<td><cc1:list id="Valuta" Width="120" runat="server"></cc1:list></td>
										<td id="SummaRURBlock0" noWrap align="right">Сумма
											в рублях</td>
										<td id="SummaRURBlock1"><cc1:number id="SummaRUR" Width="120" MinScale="2" MaxScale="2" runat="server"></cc1:number></td>
									</tr>
								</table>
							</td>
						</tr>




					</table>

					<%RenderZBlock(Response.Output);%>

				</td></tr>
			<tr><td height="14" colspan="3"></td></tr>

			<tr>
				<td></td>
				<td align="center" width="50%"><%RenderBeforeLabelBlock(Response.Output);%></td>
				<td align="center" width="50%"><%RenderAfterLabelBlock(Response.Output);%></td></tr>
			<tr>
				<td align="right"><%RenderPersonLabelBlock(Response.Output);%></td>
				<td><cc1:person id="Platelshik" Width="100%" runat="server" CLID="28"></cc1:person></td>
				<td><cc1:person id="Poluchatel" Width="100%" runat="server" CLID="28"></cc1:person></td></tr>






			<tr>
				<td align="right"><%RenderHranitelLabelBlock(Response.Output);%></td>
				<td valign="top"><cc1:Person id="HranitelBefore" Width="100%" runat="server" CLID="28"></cc1:Person></td>
				<td valign="top"><cc1:Person id="HranitelAfter" Width="100%" runat="server" CLID="28"></cc1:Person></td>
			</tr>


			<tr>
				<td align="right" id="SkladLabel"><%RenderSkladLabel(Response.Output);%></td>
				<td><cc1:sklad id="PlatelshikSklad" Width="100%" runat="server" CLID="23"></cc1:sklad></td>
				<td><cc1:sklad id="PoluchatelSklad" Width="100%" runat="server" CLID="23"></cc1:sklad></td>
			</tr>


			<%if (IsFinansist){%>
			<tr>
				<td align="right">Проект</td>
				<td><cc1:bizproject id="KreditBProject" Width="100%" runat="server" CLID="24" PopupMaxRecords="30"></cc1:bizproject></td>
				<td><cc1:bizproject id="DebetBProject" Width="100%" runat="server" CLID="24" PopupMaxRecords="30"></cc1:bizproject></td></tr>
			<%}%>
			<tr>
				<td align="right">Примечания</td>
				<td colSpan="2"><cc1:string id="Description" Width="100%" runat="server" MultiLine="true" Height="60px"></cc1:string></td>
			</tr>
		</table>
		<br>

		
		<div id="divModify"><%RenderEditor(Response.Output);%></div>
		
		<%if (IsFinansist && !IsAuto) {%>
		
		<TABLE width="100%">
			<TR>
				<TD width="155"><INPUT id="btnSave" style="BACKGROUND: url(/Styles/save.gif) buttonface no-repeat left center; HEIGHT: 25px" onclick="if(document.activeElement==this) doSrvCmd('Save','1');" type="button" value="  Сохранить"></TD>
				<TD align="right"><INPUT id="btnDelete" style="BACKGROUND: url(/Styles/delete.gif) buttonface no-repeat left center; HEIGHT: 25px" onclick="if(document.activeElement==this) doSrvCmd('Delete');" type="button" value="  Удалить"></TD></TR></TABLE>
		<%} else {%>
			<INPUT id="btnSave" style="BACKGROUND: url(/Styles/cancel.gif) buttonface no-repeat left center; HEIGHT: 25px" onclick="if(document.activeElement==this) CloseWindow();" type="button" value="   Закрыть">			
		<%}%>
		
		
	</body>
	
	<script language=javascript>
<!--

function CloseWindow()
{
	var version = parseFloat(navigator.appVersion.split('MSIE')[1]);
	if (version<7)
		window.opener=this;
	else
		window.open('','_parent','');
	window.close();
}
//-->
</script>
</HTML>
