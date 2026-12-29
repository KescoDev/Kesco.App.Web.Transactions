<%@ Page language="c#" Codebehind="SverkaConfirm.aspx.cs" AutoEventWireup="True" Inherits="transactions.SverkaConfirm" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
  <HEAD>
    <title><%RenderTitle(Response.Output);%></title>
    <style>
		.Wait {	top: 50%; left: 50%; 
				margin-top: -25px; margin-left: -75px; 
				position: absolute;  
				width: 150px; height:50px;
				background-color:white;
				text-align:center;
				border: solid 1px black;}
    </style>
</HEAD>
  <body style="MARGIN-TOP:15px">
		
		<%RenderHeader(Response.Output);%>
		<%RenderButtons(Response.Output);%>
		<%RenderDescription(Response.Output);%>
		<%RenderDivSaveWait(Response.Output);%>
		<%RenderDivOpenWait(Response.Output);%>		
  </body>
</HTML>
