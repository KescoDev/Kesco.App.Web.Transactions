<%@ Page language="c#" Codebehind="reSaveTiff.aspx.cs" AutoEventWireup="false" Inherits="transactions.reSaveTiff" %>
<!DOCTYPE HTML PUBLIC "-//W3C//DTD HTML 4.0 Transitional//EN" >
<HTML>
	<HEAD>
		<title>reSaveTiff</title>
		<meta name="GENERATOR" content="Microsoft Visual Studio .NET 7.1">
		<meta name="CODE_LANGUAGE" content="C#">
		<meta name="vs_defaultClientScript" content="JavaScript">
		<meta name="vs_targetSchema" content="http://schemas.microsoft.com/intellisense/ie5">
	</HEAD>
	<body>
		<form method="post" runat="server">
			<table width="100%" height="100%">
				<tr height="1%">
					<td width="1%" noWrap>Путь к файлам:</td>
					<td><input id="path" value="\\beta\docs\" runat="server"></td></tr>
				<tr height="10%">
					<td noWrap>Запрос на получение кодов:</td>
					<td vAlign="top"><textarea style="WIDTH: 100%" id="sql" runat="server">SELECT КодИзображенияДокумента
FROM ИзображенияДокументов ИД INNER JOIN vwДокументы Д ON Д.КодДокумента=ИД.КодДокумента
WHERE КодТипаДокумента=2077 
ORDER BY Д.КодДокумента DESC</textarea></td></tr>
				<tr height="10%">
					<td noWrap>Коды через запятую:</td>
					<td vAlign="top"><input style="WIDTH: 100%" id="ids" runat="server"></td></tr>
				<tr height="100%">
					<td vAlign="top" colSpan="2"><input value="запустить" type="submit"></td></tr></table></form>

	</body>
</HTML>
