<%@ Control Language="c#" AutoEventWireup="True" Codebehind="menu.ascx.cs" Inherits="transactions.m" TargetSchema="http://schemas.microsoft.com/intellisense/ie5" %>
<LINK href="/STYLES/styles.css" type="text/css" rel="stylesheet">
<style type="text/css"> 
	.divDisplayNone{display: none;}
	.divDisplayBlock{display: block;background-color:white}
</style>
<table id=tblMenu cellSpacing=0 cellPadding=0 width="100%" runat="server">
			<tbody>
				<tr class=menu>
					<td  noWrap width=145 height=26><A id="b1" class=unSelectedButton onmouseover="this.style.cursor ='hand';this.className ='selectedButton';"
							onclick="javascript:navigate('search.aspx');" onmouseout="this.className ='unSelectedButton'" ><nobr>&nbsp;<IMG src="/styles/money.gif" align=absMiddle>&nbsp;Поиск фин. операции</A></NOBR>
					</td>
									
					<td width="120" height="26" nowrap id="tdNew">
						<A id="b2" class="unSelectedButton" onmouseover="this.style.cursor ='hand';this.className ='selectedButton';"
							 onclick="javascript:navigate('finop.aspx');" onmouseout="this.className ='unSelectedButton'">
							<nobr>&nbsp;<IMG src="/styles/new.gif" align="absMiddle">&nbsp;Создать фин. операцию</A></NOBR>
					</td>
					<td width="100" height="26" nowrap id="tdRpt">
						<A id="b3" class="unSelectedButton" onmouseover="this.style.cursor ='hand';this.className ='selectedButton';"
							 onclick="javascript:navigate('extraction.aspx');" onmouseout="this.className ='unSelectedButton'">
							<nobr>&nbsp;<IMG src="/styles/calc.gif" align="absMiddle">&nbsp;Выписка...</A></NOBR>
					</td>
				
					<td>&nbsp;</td>

				</tr>
			</tbody>
</table>
<!--<a href="javascript:srv4js_run('notepa4d.exe','c:/autoexec.bat');">Open notepad</a>-->
