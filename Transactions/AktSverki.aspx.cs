using System.Collections.Specialized;
using System.Data.SqlClient;
using System.IO;
using System.Data;
using Kesco;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Dogovora;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using DocType = Kesco.Lib.Web.DocTypes.DocType;
using Person = Kesco.Lib.Web.DataObjectModel.Business.V2.Person;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;

namespace transactions
{
	public partial class AktSverki : DocPage
	{
		public V2.Docs.AKTS.AktSverki akt = null;
		public System.Resources.ResourceManager resx = new System.Resources.ResourceManager( "transactions.AktSverki", System.Reflection.Assembly.GetExecutingAssembly() );
		
		protected override void V3_Init()
		{
			base.V3_Init();

			akt = new V2.Docs.AKTS.AktSverki(entityID.ToString());
			if (akt.New || akt.Unavailable)
			{
				string sParams = "?";
				sParams += (Request.QueryString["currentperson"] != null ? "person=" + Request.QueryString["currentperson"] + "&" : "");

				if( Request.QueryString["DocId"] != null )
				{
					V2.Docs.Doc d = new V2.Docs.Doc(Request.QueryString["DocId"]);
					if( d.Type.ChildOf( Kesco.Lib.Web.DocTypes.DocType._Dogovor ) )
						sParams += "iddgv=" + Request.QueryString["DocId"] + "&";
					else if( d.Type.ChildOf( Kesco.Lib.Web.DocTypes.DocType._Prilozhenie ) )
					{
						string dogovorId = d._GetBaseDoc( V2.Docs.Dogovora.Prilozhenie._DogovorField );
						sParams += "iddgv=" + dogovorId + "&";
						if( new V2.Docs.Dogovora.Dogovor(dogovorId)._VidVzaimoraschetov == "1" ) //Детализация взаиморасчетов по приложению
							sParams += "idpril=" + d._ID + "&";
					}
				}

				Response.Redirect("VzSverka.aspx" + sParams, false);
			}
		}


		protected override void V3_ProcessClientCommand(string name)
		{
			switch (name)
			{
				case "UpdateDataConfirm":
					UpdateDataConfirm();
					break;
				case "UpdateData":
					UpdateData();
					break;
				default:
					base.V3_ProcessClientCommand(name);
					break;
			}
		}

		private void UpdateData()
		{
			if (akt.New) return;

			Sverka sv = new Sverka(this); 
			NameValueCollection col = new NameValueCollection();

			sv.PrepareParameters(col,
				akt._Dogovor, akt._Prilozhenie,
				akt._PersonL, akt._PersonR, 
				"","",
				akt._Person1Sign1Text, akt._Person1Sign2Text,
				akt._Person1Sign1Post, akt._Person1Sign2Post,
				"","",
				akt._Person2Sign1Text, akt._Person2Sign2Text,
				akt._Person2Sign1Post, akt._Person2Sign2Post,
				akt._PeriodS, akt._PeriodPo,
				"");

			if (col.Get("ID")==null)  col.Add("ID", (akt._ID)) ;
			sv.Sverka_RemoveImages(akt._ID);
			sv.Sverka_SaveDoc(col, false, true);
			JS.Write(@"
var version = parseFloat(navigator.appVersion.split('MSIE')[1]);
if (version<7)
	window.opener=this;
else
	window.open('','_parent','');
window.close();
") ;
		
			
		}

		private void UpdateDataConfirm()
		{
			Sverka sv = new Sverka(this) ;

			string msg = string.Format("{0}\\n{1}\\n\\n{2}","При переформировании акта сверки данные электронной формы будут обновлены!",
																"Напечатанное изображение акта сверки будет заменено на новое!",
																"Вы уверены, что хотите переформировать данный акт сверки?");

			DataTable dt =  sv.SverkaSigns(akt._ID);
 
			if (dt.Rows.Count > 0)
			{
				msg = "Для переформирования акта сверки необходимо удалить подписи\\nс эл.формы и распечатанного изображения!";
				JS.Write("alert('"+msg+"');");
			}
			else
				JS.Write(@"if (confirm('" + msg  + "')) {" + 
					@"
if (document.getElementById('divSaveWait')) document.getElementById('divSaveWait').style.display='block';
doSrvCmdAsync('UpdateData');}");
		}


		protected void RenderTbl(TextWriter w)
		{
			w.Write("<TABLE cellpadding=0 cellspacing=0 width=100% style='BORDER: black 1px ridge;'>");
			if (akt._Dogovor.Length > 0)
			{
				w.Write("<TR><TD colspan=3 style='BORDER-BOTTOM: black 1px ridge;'>");
				RenderLinkDoc(w, akt._Dogovor);
				if (!akt.Dogovor.DataUnavailable)
					w.Write(new Dogovor(akt._Dogovor).FullName + " валюта (" + new Dogovor(akt._Dogovor).Valyuta._Name + ")");
				else
					w.Write(new Dogovor(akt._Dogovor).FullName);
				RenderLinkEnd(w);
				w.Write("</TD></TR>");
			}
			if (akt._Prilozhenie.Length > 0)
			{
				w.Write("<TR><TD colspan=3 style='BORDER-BOTTOM: black 1px ridge;'>");
				RenderLinkDoc(w, akt._Prilozhenie);
				w.Write(new Prilozhenie(akt._Prilozhenie).FullName);
				RenderLinkEnd(w);
				w.Write("</TD></TR>");
			}
			w.Write("<TR>");
			w.Write("<TD width=1% style='BORDER-RIGHT: black 1px ridge;BORDER-BOTTOM: black 1px ridge;'>&nbsp</TD>");
			w.Write("<TD width=50% style='BORDER-RIGHT: black 1px ridge;BORDER-BOTTOM: black 1px ridge;'>{0}</TD>", akt._PersonL.Length > 0 && !new Person(akt._PersonL).Unavailable ? new Person(akt._PersonL)._Name : akt._PersonL);
			w.Write("<TD width=50% style='BORDER-BOTTOM: black 1px ridge;'>{0}</TD>", akt._PersonR.Length > 0 && !new Person(akt._PersonR).Unavailable ? new Person(akt._PersonR)._Name : akt._PersonR);
			w.Write("</TR>");

			w.Write("<TR id=sBefore>");
			w.Write("<TD style='BORDER-RIGHT: black 1px ridge;BORDER-BOTTOM: black 1px ridge;' nowrap>Сальдо на {0}</TD>", akt._PeriodS.Length > 0 ? Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(akt._PeriodS).ToShortDateString() : "&nbsp");
			w.Write("<TD style='BORDER-RIGHT: black 1px ridge;BORDER-BOTTOM: black 1px ridge;'>{0}</TD>", akt._SaldoIN.Length > 0 && Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(akt._SaldoIN) > 0 ? Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(akt._SaldoIN).ToString("N") : "&nbsp");
			w.Write("<TD style='BORDER-BOTTOM: black 1px ridge;'>{0}</TD>", akt._SaldoIN.Length > 0 && Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(akt._SaldoIN) < 0 ? (Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(akt._SaldoIN)*-1).ToString("N") : "&nbsp");
			w.Write("</TR>");

			RenderNotEquivBefore(w);


			w.Write("<TR id=sAfter>");
			w.Write("<TD style='BORDER-RIGHT: black 1px ridge;' nowrap>Сальдо на {0}</TD>", akt._PeriodPo.Length > 0 ? Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(akt._PeriodPo).ToShortDateString() : "&nbsp");
			w.Write("<TD style='BORDER-RIGHT: black 1px ridge;'>{0}</TD>", akt._SaldoOut.Length > 0 && Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(akt._SaldoOut) > 0 ? Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(akt._SaldoOut).ToString("N") : "&nbsp");
			w.Write("<TD>{0}</TD>", akt._SaldoOut.Length > 0 && Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(akt._SaldoOut) < 0 ? (Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(akt._SaldoOut)*-1).ToString("N") : "&nbsp");
			w.Write("</TR>");

			RenderNotEquivAfter(w);

			w.Write("</TABLE>");
		}

		protected void RenderNotEquivBefore(TextWriter w)
		{
			if (akt.ID <= 0) return;

			string sql = string.Format(@"
SELECT TOP 1 КодДокумента, Money1 
FROM vwДокументыДокументыДанные Д (nolock)
WHERE КодТипаДокумента={0} AND КодЛица1={1} AND КодЛица2={2} AND ДатаДокумента<'{3}'", DocType._AktSverki, akt._PersonL, akt._PersonR, akt._PeriodS);
			if (akt._Dogovor.Length > 0)
				sql += string.Format(@"
AND _КодДокумента IN (SELECT КодДокументаВытекающего FROM vwСвязиДокументов (nolock) WHERE КодДокументаОснования={0})", akt._Dogovor);
			if (akt._Prilozhenie.Length > 0)
				sql += string.Format(@"
AND _КодДокумента IN (SELECT КодДокументаВытекающего FROM vwСвязиДокументов (nolock) WHERE КодДокументаОснования={0})", akt._Prilozhenie);
			sql += " ORDER BY ДатаДокумента DESC, _КодДокумента DESC";
            
			SqlCommand cm = new SqlCommand(sql, new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document));
			cm.Connection.Open();
			SqlDataReader dr = cm.ExecuteReader();
			if (dr.Read())
				if (akt._SaldoIN.Length > 0 && (dr.IsDBNull(1) || (decimal) dr[1] != Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(akt._SaldoIN)))
				{
					w.Write("<TR><TD colspan=3 style='BORDER-BOTTOM: black 1px ridge;'>");
					RenderLinkDoc(w, dr[0].ToString());
					w.Write("<font color='red'>");
					w.Write("- несовпадение суммы сальдо с выпиской за предыдущий период!");
					w.Write("</font>");
					RenderLinkEnd(w);
					w.Write("</TD></TR>");
					JS.Write("document.getElementById('sBefore').style.color = 'red';");
				}

		}

		protected void RenderNotEquivAfter(TextWriter w)
		{
			if (akt.ID <= 0) return;

			string sql = string.Format(@"
SELECT TOP 1 КодДокумента, Money2 
FROM vwДокументыДокументыДанные Д (nolock)
WHERE КодТипаДокумента={0} AND КодЛица1={1} AND КодЛица2={2} AND ДатаДокумента>'{3}' AND Дата2>'{3}'", DocType._AktSverki, akt._PersonL, akt._PersonR, akt._PeriodPo);
			if (akt._Dogovor.Length > 0)
				sql += string.Format(@"
AND _КодДокумента IN (SELECT КодДокументаВытекающего FROM vwСвязиДокументов (nolock) WHERE КодДокументаОснования={0})", akt._Dogovor);
			if (akt._Prilozhenie.Length > 0)
				sql += string.Format(@"
AND _КодДокумента IN (SELECT КодДокументаВытекающего FROM vwСвязиДокументов (nolock) WHERE КодДокументаОснования={0})", akt._Prilozhenie);

			sql += " ORDER BY ДатаДокумента";

			SqlCommand cm = new SqlCommand(sql, new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document));

			cm.Connection.Open();
			SqlDataReader dr = cm.ExecuteReader();
			if (dr.Read())
				if (akt._SaldoOut.Length > 0 && (dr.IsDBNull(1) || (decimal) dr[1] != Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(akt._SaldoOut)))
				{
					w.Write("<TR><TD colspan=3 style='BORDER-BOTTOM: black 1px ridge;'>");
					RenderLinkDoc(w, dr[0].ToString());
					w.Write("<font color='red'>");
					w.Write("- несовпадение суммы сальдо с выпиской за последующий период!");
					w.Write("</font>");
					RenderLinkEnd(w);
					w.Write("</TD></TR>");
					JS.Write("document.getElementById('sAfter').style.color = 'red';");
				}
		}


		protected override void RenderMenuButtons( TextWriter w )
		{
			base.RenderMenuButtons( w );


			if( IsPrintVersion || akt.New || !DocEditable) return;

			RenderUpdateButton( w );
		
		}


		private void RenderUpdateButton( System.IO.TextWriter w )
		{
			w.Write( "<input type='button' style='BACKGROUND: url(/Styles/Calc.gif) buttonface no-repeat left center; HEIGHT: 25px' id='btUpdate' value=' {0}' onclick=\"if(document.activeElement==this) doSrvCmd('UpdateDataConfirm');\">", resx.GetString( "btnUpdateData" ) );
		}


		protected void RenderDivSaveWait(TextWriter w)
		{
			w.Write("<div id='divSaveWait'  class='Wait' style='DISPLAY:none;'><br>Подождите...<br>Идет формирование<br>акта сверки!<br<br></div>");
		}
	}
}