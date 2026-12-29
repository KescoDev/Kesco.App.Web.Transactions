<%@ Register TagPrefix="uc1" TagName="Menu" Src="menu.ascx" %>
<%@ Page language="c#" Codebehind="extraction.aspx.cs" AutoEventWireup="True" Inherits="paysExtraction.extraction" %>
<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>Фин. операции</title>
		<meta content="Microsoft Visual Studio .NET 7.1" name="GENERATOR">
		<meta content="C#" name="CODE_LANGUAGE">
		<meta content="JavaScript" name="vs_defaultClientScript">
		<meta content="http://schemas.microsoft.com/intellisense/ie5" name="vs_targetSchema">
	</HEAD>
	<body MS_POSITIONING="GridLayout">
		<uc1:menu id="Menu1" runat="server"></uc1:menu>
		
		<%if (!errAccess) {%>
		<table>
			<tr>
				<td rowspan="2" align="right"><TABLE><TR><TD align="right">Выписка от:</TD><TD><cc1:date id="пДатаС" runat="server"></cc1:date></TD></TR>
						<TR><TD align="right" nowrap>Вид отчёта:</TD>
							<TD width="200"><cc1:list id="пТипВыписки" Width="200" runat="server"></cc1:list></TD></TR>
						<TR><TD align="right" nowrap>По бизнес проекту:</TD>
							<TD width="200">
								<span id="bProjectData"><%RenderBProjectData(Response.Output);%></span><cc1:bizproject width="100%" id="bProject" runat="server"></cc1:bizproject></TD></TR>
                        <tr>
                            <TD align="right" nowrap>По компании:</TD>
                            <TD width="200"><span id="fPersonData"><%RenderPersonData(Response.Output);%></span><cc1:Select width="100%" id="fPerson" runat="server"></cc1:Select></TD>
                        </tr>
					</TABLE></td>
				<td>
					<a href="javascript:doSrvCmd('OpenRpt', 2);">Выписка</a><BR>
					<a href="javascript:doSrvCmd('OpenRpt', 1);">Выписка, сгруппированная по компаниям</a><BR>
					<a href="javascript:doSrvCmd('OpenRpt', 0);">Выписка без детализации по расходам</a>
				</td>
			</tr>
			<tr>

				<td align="right"><a href="javascript:doSrvCmd('openOrder');">Порядок в выписке</a></td>
			</tr>
		</table>
		<%} else {%>
		<div><font color=red><b>У Вас нет прав для формирования выписки!</b></font></div>
		<%}%>
		<script language="javascript">
<!--



function rptOpen(type)
{	

}
//-->
		</script>
	</body>
</HTML>
