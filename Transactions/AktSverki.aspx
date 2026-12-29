<%@ Page language="c#" Codebehind="AktSverki.aspx.cs" AutoEventWireup="True" Inherits="transactions.AktSverki" %>
<%@ Register TagPrefix="cc1" Namespace="Kesco.Lib.Web.DataObjectModel.Web.V3" Assembly="DataObjectModel" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title><%RenderTitle(Response.Output);%></title>
	<style>
		.Wait {	top: 50%; left: 50%; 
				margin-top: -35px; margin-left: -75px; 
				position: absolute;  
				width: 150px; height:70px;
				background-color:white;
				text-align:center;
				border: solid 1px black;}
    </style>
	</HEAD>
	<body>
		<%RenderSigns(Response.Output);%>
		<%RenderHeader(Response.Output);%>


		<%RenderTbl(Response.Output);%>
	
		<%RenderMenu(Response.Output);%>
		<%RenderDivSaveWait(Response.Output);%>
		<%RenderMessages(Response.Output);%>
		<%RenderClientCode(Response.Output);%>

	</body>
</HTML>
