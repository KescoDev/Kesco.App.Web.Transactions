using System.IO;


namespace transactions
{
	public partial class SverkaConfirm : Kesco.Lib.Web.DataObjectModel.Web.V3.EntityPage
	{

		private int TypeExist
		{
			get { return GetQueryStringIntParameter( "TypeExist" ); }
		}

		private int CanDelete
		{
			get { return GetQueryStringIntParameter( "CanDelete" ); }
		}

		private int DocId
		{
			get { return GetQueryStringIntParameter( "DocId" ); }
		}
		
		protected override void V3_Init()
		{
			base.V3_Init ();
			if (!postRequest) V3CS_SetFocus("btnCancel");
		}

		protected override void V3_ProcessClientCommand(string name)
		{
			switch (name)
			{
				case "ClickButton":
					ClickButton(ElCmd.GetAttribute("arg0"));
					break;
				default:
					base.V3_ProcessClientCommand(name);
					break;
			}
		}


		private void ClickButton(string inx)
		{
		
			switch(inx)
			{
				case "1":
					V3CS_Close((-1*DocId).ToString());
					break;
				case "2":
					V3CS_Close(DocId.ToString());
					break;
				case "3":
					V3CS_Close("0");
					break;
					
			}
		}


		protected void RenderTitle(TextWriter w)
		{
			w.Write("Предупреждение...") ;
		}


		protected void RenderHeader(TextWriter w)
		{
			string hDesc = "";

			switch(TypeExist)
			{
				case 2: hDesc="подписанный"; break;
				case 3: hDesc="подписанный завершающей подписью"; break;
			}

			w.Write("В Архиве документов существует {0} Акт сверки за указанный период<br><br>", hDesc);
		}


		protected void RenderButtons(TextWriter w)
		{
			string icoButton="BACKGROUND: url(/Styles/{0}.gif) buttonface no-repeat left center;";

			w.Write("<table>") ;
				w.Write("<tr>") ;
					w.Write("<td>") ;
						w.Write(@"<input type='button' style='{2}BACKGROUND-COLOR:buttonface;WIDTH:255px;' onclick=""if (document.getElementById('divSaveWait')) document.getElementById('divSaveWait').style.display='block'; doSrvCmd('ClickButton',1);"" value='{0}' {1} />",GetButtonName(1), CanDelete.Equals(1)?"":"disabled", string.Format(icoButton,"save")) ;
					w.Write("</td>") ;
					w.Write("<td>") ;
						w.Write(@"<input type='button' style='{1}BACKGROUND-COLOR:buttonface;WIDTH:255px;' onclick=""if (document.getElementById('divOpenWait')) document.getElementById('divOpenWait').style.display='block'; doSrvCmd('ClickButton',2);"" value='{0}' />",GetButtonName(2), string.Format(icoButton,"DocView")) ;	
					w.Write("</td>") ;
					w.Write("<td>") ;
							w.Write(@"<input id=""btnCancel"" type='button' style='{1}BACKGROUND-COLOR:buttonface;WIDTH:100px;' onclick=""doSrvCmd('ClickButton',3);"" value='{0}' />",GetButtonName(3),string.Format(icoButton,"cancel")) ;	
					w.Write("</td>") ;

				w.Write("</tr>") ;
			w.Write("</table>") ;
		}


		protected void RenderDescription(TextWriter w)
		{
			w.Write("<hr width='100%' size=1/>") ;
			w.Write("<table>") ;
			w.Write("<tr>") ;
				
				w.Write("<td rowspan=3 width='10px'>") ;
					w.Write("&nbsp;");
				w.Write("</td>") ;
				w.Write("<td noWrap valign='top'>") ;
					w.Write(GetButtonName(1));
				w.Write("</td>") ;
				w.Write("<td valign='top'>") ;
					switch(TypeExist)
					{
						case 1: 
							w.Write(@" - данные электронной формы существующего акта сверки будут автоматически обновлены, 
изображение, распечатанное из эл. формы будет заменено на вновь созданное.");
							break;
						case 2:
							w.Write(@" - все подписи на эл. форме и изображении, распечатанном из эл. формы будут удалены. 
Автоматически будет обновлена вся информация на эл. форме документа, а старое изображение будет заменено на вновь созданное.
");
							break;
						case 3: 
							w.Write(@" -все подписи на эл. форме и изображении, распечатанном из эл. формы будут удалены. 
Автоматически будет обновлена вся информация на эл. форме документа, а старое изображение будет заменено на вновь созданное.<br>
<u>Если кнопка не активна - невозможно удалить завершающую подпись,
поставленную другим сотрудником.<br>Новый акт сверки сохранить невозможно!</u>");
							break;
					}
					
				w.Write("</td>") ;
			w.Write("</tr>") ;
			w.Write("<tr>") ;
				w.Write("<td noWrap valign='top'>") ;
					w.Write(GetButtonName(2));
				w.Write("</td>") ;
				w.Write("<td valign='top'>") ;
					w.Write(@" - существующий Акт сверки будет открыт в Архиве документов.");
				w.Write("</td>") ;
			w.Write("</tr>") ;
			w.Write("<tr>") ;
				w.Write("<td noWrap valign='top'>") ;
					w.Write(GetButtonName(3));
				w.Write("</td>") ;
				w.Write("<td valign='top'>") ;
					w.Write(@" - сохранение нового Акта сверки будет отменено.");
				w.Write("</td>") ;
			w.Write("</tr>") ;
			w.Write("</table>") ;
		}


		protected void RenderDivSaveWait(TextWriter w)
		{
			w.Write("<div id='divSaveWait'  class='Wait' style='DISPLAY:none;'><br>Подождите...<br>Идет сохранение!</div>");
		}
		protected void RenderDivOpenWait(TextWriter w)
		{
			w.Write("<div id='divOpenWait'  class='Wait' style='DISPLAY:none;'><br>Подождите...</div>");
		}

		private string GetButtonName(int inx)
		{
			string ret=" Отмена";
			switch(inx)
			{
				case 1:
					ret=" Сохранить";
					switch(TypeExist)
					{
						case 2:
						case 3: ret = " Удалить подписи и Сохранить"; break;
					}
 				   break;
				case 2:
					ret = " Открыть существующий документ";
					break;
			}
			return ret;
		}


	}
}
