using System;
using System.IO;
using Kesco.Lib.Log;
using System.Data.SqlClient;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3=Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace transactions
{
	public partial class loadDocuments : V3.EntityPage
	{
		//public string sql = @"SELECT Д.КодДокумента, ДатаДокумента, НомерДокумента, ТипДокумента, Д.Описание {0} FROM TITAN.Документы.dbo.vwДокументы Д INNER JOIN TITAN.Документы.dbo.vwДокументыДанные ДД ON Д.КодДокумента=ДД.КодДокумента INNER JOIN TITAN.Документы.dbo.ТипыДокументов ТД ON Д.КодТипаДокумента=ТД.КодТипаДокумента AND ТД.Финансовый=1";
		public string sql = @"SELECT Д.КодДокумента, ДатаДокумента, НомерДокумента, ТипДокумента, Д.Описание {0} FROM vwДокументы Д INNER JOIN vwДокументыДанные ДД ON Д.КодДокумента=ДД.КодДокумента INNER JOIN ТипыДокументов ТД ON Д.КодТипаДокумента=ТД.КодТипаДокумента AND ТД.Финансовый>0";
		public string sqlQ = @"
SELECT * FROM vwДокументы Д
WHERE КодТипаДокумента={0}
	AND EXISTS (SELECT * FROM ПодписиДокументов WHERE КодДокумента=Д.КодДокумента AND ТипПодписи=1)
	AND NOT EXISTS(SELECT * FROM vwТранзакции WHERE КодДокументаПодтверждения=Д.КодДокумента)";

		public string sqlQS = @"
SELECT * FROM vwДокументы Д
WHERE КодТипаДокумента={0}
	AND EXISTS (SELECT * FROM ПодписиДокументов WHERE ПодписиДокументов.КодИзображенияДокумента IS NULL AND КодДокумента=Д.КодДокумента AND ТипПодписи=0)
	AND NOT EXISTS(SELECT * FROM ПодписиДокументов WHERE КодДокумента=Д.КодДокумента AND ТипПодписи=1)";

		string sqlS = @"
ALTER TABLE ПодписиДокументов DISABLE TRIGGER ALL

INSERT ПодписиДокументов(КодДокумента,КодСотрудника,КодСотрудникаЗА,Дата,ТипПодписи,Комментарий)
VALUES ({0},{1},{1},GETUTCDATE(),1,'Авто подпись')

ALTER TABLE ПодписиДокументов ENABLE TRIGGER ALL";

		public SqlCommand cm = new SqlCommand("",new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document));

		protected override void V3_Init()
		{
			base.V3_Init ();

			periodType.V3EV_Changed+=new V3.ChangedEventHandler(period_V3EV_Changed);
			DateFrom.V3EV_Changed+=new Kesco.Lib.Web.DataObjectModel.Web.V3.ChangedEventHandler(DateFrom_V3EV_Changed);
			DateTo.V3EV_Changed+=new Kesco.Lib.Web.DataObjectModel.Web.V3.ChangedEventHandler(DateTo_V3EV_Changed);

			person.V3EV_Changed+=new Kesco.Lib.Web.DataObjectModel.Web.V3.ChangedEventHandler(filter_V3EV_Changed);
			type.V3EV_Changed+=new Kesco.Lib.Web.DataObjectModel.Web.V3.ChangedEventHandler(filter_V3EV_Changed);
			sign.V3EV_Changed+=new Kesco.Lib.Web.DataObjectModel.Web.V3.ChangedEventHandler(filter_V3EV_Changed);
			tranExist.V3EV_Changed+=new Kesco.Lib.Web.DataObjectModel.Web.V3.ChangedEventHandler(filter_V3EV_Changed);

			if (!postRequest)
			{
				if (Request.QueryString["person"]!=null)	person.Value = Request.QueryString["person"];
				fillType();
				fillSign();
				fillTranExist();

				autoSearch.Value = "1";

				periodType.Items.Add("1","за день");
				periodType.Items.Add("2","за неделю");
				periodType.Items.Add("3","за месяц");
				periodType.Items.Add("4","за квартал");
				periodType.Items.Add("5","за год");
				periodType.Items.Add("6","произвольно");

				DateTime dt=DateTime.Today.AddMonths(-1);
				periodType.Value = "6";
				periodChange();
				int endMonth=DateTime.DaysInMonth(dt.Year,dt.Month);
				DateFrom.Value = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(new DateTime(dt.Year,dt.Month,1));
				DateTo.Value = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(new DateTime(dt.Year,dt.Month,endMonth));
			}
		}

		private void OpenLink(string url)
		{
			V3CS_Navigate(url+(person.Value.Length>0?"?person="+person.Value:""));
		}

		protected void fillType()
		{
			SqlCommand cm = new SqlCommand("SELECT КодТипаДокумента, ТипДокумента FROM ТипыДокументов WHERE Финансовый > 0 ORDER BY ТипДокумента", new SqlConnection( Kesco.Lib.Web.Config.Settings.DS_document));
			cm.Connection.Open();
			SqlDataReader dr = null;
			try
			{
				type.Items.Add("","");
				dr=cm.ExecuteReader();
				while(dr.Read())
					type.Items.Add(dr[0].ToString(),dr[1].ToString());
			}
			finally
			{
				if (dr!=null) dr.Close();
				cm.Connection.Close();
			}
		}

		protected void fillSign()
		{
			sign.Items.Add("","");
			sign.Items.Add("1","неподписан");
			sign.Items.Add("2","подписан, но неподписан выполненым");
			sign.Items.Add("3","подписан выполненым");
		}

		protected void fillTranExist()
		{
			tranExist.Items.Add("","");
			tranExist.Items.Add("1","финоперация есть");
			tranExist.Items.Add("2","финоперации нет");
		}

		protected override void V3_ProcessClientCommand(string name)
		{
			switch(name)
			{
				case "OpenLink":OpenLink(ElCmd.GetAttribute("arg0"));break;
				case "Search":RefreshViewTbl();break;
				case "next" : doDateNext(); break;
				case "prev" : doDatePrev(); break;
				case "load": load(); break;
				case "TTN": loadTTN(); break;
				case "AktUsl": loadAktUsl(); break;
				case "signTTN": signTTN(); break;
				case "signAktUsl": signAktUsl(); break;
				default: base.V3_ProcessClientCommand (name); break;
			}
		}

		public string GetDocDateBlockStyleDisplay()
		{
			return periodType.Value == "1"?"none":"block";
		}

		public string GetDocDateBlockBattonsDisabled()
		{
			return periodType.Value == "6"?"true":"false";
		}
		private void doDateNext()
		{
			switch (periodType.Value)
			{
				case "1": //за день
					DateTo.ValueDateTime = DateTo.ValueDateTime.AddDays(1);
					DateFrom.ValueDateTime = DateTo.ValueDateTime;
					break;
				case "2":
					DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddDays(7);
					DateTo.ValueDateTime = DateTo.ValueDateTime.AddDays(7);
					break;
				case "3":
					DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddMonths(1);
					DateTo.ValueDateTime = DateFrom.ValueDateTime.AddMonths(1).AddDays(-1);
					break;
				case "4":
					DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddMonths(3);
					DateTo.ValueDateTime = DateFrom.ValueDateTime.AddMonths(3).AddDays(-1);
					break;
				case "5":
					DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddYears(1);
					DateTo.ValueDateTime = DateTo.ValueDateTime.AddYears(1);
					break;
			}
			RefreshViewTbl();
		}

		private void doDatePrev()
		{
			switch (periodType.Value)
			{
				case "1": //за день
					DateTo.ValueDateTime = DateTo.ValueDateTime.AddDays(-1);
					break;
				case "2":
					DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddDays(-7);
					DateTo.ValueDateTime = DateTo.ValueDateTime.AddDays(-7);
					break;
				case "3":
					DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddMonths(-1);
					DateTo.ValueDateTime = DateFrom.ValueDateTime.AddMonths(1).AddDays(-1);
					break;
				case "4":
					DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddMonths(-3);
					DateTo.ValueDateTime = DateFrom.ValueDateTime.AddMonths(3).AddDays(-1);
					break;
				case "5":
					DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddYears(-1);
					DateTo.ValueDateTime = DateTo.ValueDateTime.AddYears(-1);
					break;
			}
			RefreshViewTbl();
		}

		private void DateFrom_V3EV_Changed(Kesco.Lib.Web.DataObjectModel.Web.V3.KescoControl sender, Kesco.Lib.Web.DataObjectModel.Web.V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			if (DateTo.Value.Length>0 && DateFrom.Value.Length>0)
				if (DateFrom.ValueDateTime > DateTo.ValueDateTime) DateTo.Value = DateFrom.Value;

			if (periodType.Value != "1")periodType.Value = "6";

			RefreshViewTbl();
		}

		private void DateTo_V3EV_Changed(Kesco.Lib.Web.DataObjectModel.Web.V3.KescoControl sender, Kesco.Lib.Web.DataObjectModel.Web.V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			if (DateTo.Value.Length>0 && DateFrom.Value.Length>0)
				if (DateFrom.ValueDateTime > DateTo.ValueDateTime) DateFrom.Value =DateTo.Value;

			if (periodType.Value != "1")periodType.Value = "6"; else DateFrom.ValueDateTime=DateTo.ValueDateTime;

			RefreshViewTbl();
		}

		private void period_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			periodChange();

			RefreshViewTbl();
		}

		void periodChange()
		{

			//DateFrom.RefreshRequired = true;

			JS.Write("document.getElementById('labelS').style.display='{0}';document.getElementById('DocDateBlock').style.display='{0}';document.getElementById('labelPo').style.display='{0}';",GetDocDateBlockStyleDisplay());
			JS.Write("document.getElementById('datePrev').disabled=document.getElementById('dateNext').disabled={0};",GetDocDateBlockBattonsDisabled());

			switch(periodType.Value)
			{
				case "1": //за день
					DateTo.ValueDateTime = DateTime.Today;
					break;
				case "2": //за неделю
					DateFrom.ValueDateTime =  DateTime.Today.AddDays(-1* (int)DateTime.Today.DayOfWeek+1);
					DateTo.ValueDateTime = DateTime.Today.AddDays(7- (int)DateTime.Today.DayOfWeek);
					break;

				case "3": //за месяц
					DateFrom.ValueDateTime =  new DateTime(DateTime.Today.Year,DateTime.Today.Month,1);
					DateTo.ValueDateTime = new DateTime(DateTime.Today.Year,DateTime.Today.Month,1).AddMonths(1).AddDays(-1);
					break;
				case "4": //за квартал
					int q = DateTime.Today.Month%3;
					DateFrom.ValueDateTime =  new DateTime(DateTime.Today.Year,q+1,1);
					DateTo.ValueDateTime = new DateTime(DateTime.Today.Year,q+4,1).AddDays(-1);
					break;
				case "5": //за год
					DateFrom.ValueDateTime =  new DateTime(DateTime.Today.Year,1,1);
					DateTo.ValueDateTime = new DateTime(DateTime.Today.Year+1,1,1).AddDays(-1);
					break;
				case "6":
					DateFrom.Value = DateTo.Value = "";

					break;
			}
		}


		private void load()
		{
			if (!filterEnable) return;
			cm.CommandText = SQL;
			cm.CommandText += @" AND NOT EXISTS (SELECT * FROM vwТранзакции WHERE КодДокументаПодтверждения=Д.КодДокумента)
								AND EXISTS (SELECT * FROM ПодписиДокументов WHERE КодДокумента=Д.КодДокумента AND ТипПодписи=1)";
			SqlDataReader dr = null;
			try
			{
				cm.Connection.Open();
				dr = cm.ExecuteReader();

				int i=0;
				while(dr.Read())
				{
					V2.Docs.Doc doc =V2.Docs.Doc.CreateConcrete(dr["КодДокумента"].ToString());
					V2.Transactions.Transaction tran = new Kesco.Lib.Web.DataObjectModel.Business.V2.Transactions.Transaction(Kesco.Lib.Web.Entities.Entity.GetNewID());

					doc.FillTransaction(tran);
					tran.Save();
					i++;
				}

				RefreshViewTbl();
				JS.Write("alert({0});",AddJSArg("Транзакции по "+i.ToString()+" документам успешно созданы!"));
				
			}
			catch( Exception ex )
			{
				JS.Write("alert({0});",AddJSArg(ex.Message + " в документе " + dr["КодДокумента"].ToString()));

				Kesco.Lib.Log.Logger.WriteEx( new DetailedException( ex.Message, ex, cm ) );
			}
			finally
			{
				dr.Close();
				cm.Connection.Close();
			}
		}

		private void loadTTN()
		{
			cm.CommandText = string.Format(sqlQ,Kesco.Lib.Web.DocTypes.DocType._TTN);
			SqlDataReader dr = null;
			try
			{
				cm.Connection.Open();
				dr = cm.ExecuteReader();

				int i=0;
				while(dr.Read())
				{
					V2.Docs.Doc doc =V2.Docs.Doc.CreateConcrete(dr["КодДокумента"].ToString());
					V2.Transactions.Transaction tran = new Kesco.Lib.Web.DataObjectModel.Business.V2.Transactions.Transaction("-1");

					doc.FillTransaction(tran);
					tran.Save();
					i++;
				}

				JS.Write("alert({0});",AddJSArg("Финоперации по "+i.ToString()+" документам успешно созданы!"));
				
			}
			catch( Exception ex )
			{
				JS.Write("alert({0});",AddJSArg(ex.Message + " в документе " + dr["КодДокумента"].ToString()));

				Kesco.Lib.Log.Logger.WriteEx( new DetailedException( ex.Message, ex, cm ) );
			}
			finally
			{
				dr.Close();
				cm.Connection.Close();
			}
		}

		private void loadAktUsl()
		{
			cm.CommandText = string.Format(sqlQ,Kesco.Lib.Web.DocTypes.DocType._ActUSL);
			SqlDataReader dr = null;
			try
			{
				cm.Connection.Open();
				dr = cm.ExecuteReader();

				int i=0;
				while(dr.Read())
				{
					V2.Docs.Doc doc =V2.Docs.Doc.CreateConcrete(dr["КодДокумента"].ToString());
					V2.Transactions.Transaction tran = new Kesco.Lib.Web.DataObjectModel.Business.V2.Transactions.Transaction("-1");

					doc.FillTransaction(tran);
					tran.Save();
					i++;
				}

				JS.Write("alert({0});",AddJSArg("Транзакции по "+i.ToString()+" документам успешно созданы!"));
				
			}
			catch( Exception ex )
			{
				JS.Write("alert({0});",AddJSArg(ex.Message + " в документе " + dr["КодДокумента"].ToString()));

				Kesco.Lib.Log.Logger.WriteEx( new DetailedException( ex.Message, ex, cm ) );
			}
			finally
			{
				dr.Close();
				cm.Connection.Close();
			}
		}


		private void signTTN()
		{
			cm.CommandText = string.Format(sqlQS,Kesco.Lib.Web.DocTypes.DocType._TTN);
			SqlDataReader dr = null;
			try
			{
				cm.Connection.Open();
				dr = cm.ExecuteReader();

				int i=0;

				SqlCommand cm1 = new SqlCommand("",new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document));
				if (dr.HasRows) cm1.Connection.Open();
				while(dr.Read())
				{
					V2.Docs.Doc doc =V2.Docs.Doc.CreateConcrete(dr["КодДокумента"].ToString());

					cm1.CommandText= string.Format(sqlS, doc._ID, doc.Signs[doc.Signs.Length-1]._Employee);
					cm1.ExecuteNonQuery();

					i++;
				}

				JS.Write("alert({0});",AddJSArg("Подписи по "+i.ToString()+" документам успешно созданы!"));
				
			}
			catch( Exception ex )
			{
				Kesco.Lib.Log.Logger.WriteEx( new DetailedException( ex.Message, ex, cm ) );
			}
			finally
			{
				dr.Close();
				cm.Connection.Close();
			}
		}

		private void signAktUsl()
		{
			cm.CommandText = string.Format(sqlQS,Kesco.Lib.Web.DocTypes.DocType._ActUSL);
			SqlDataReader dr = null;
			try
			{
				cm.Connection.Open();
				dr = cm.ExecuteReader();

				int i=0;

				SqlCommand cm1 = new SqlCommand("",new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document));
				if (dr.HasRows) cm1.Connection.Open();
				while(dr.Read())
				{
					V2.Docs.Doc doc =V2.Docs.Doc.CreateConcrete(dr["КодДокумента"].ToString());

					cm1.CommandText= string.Format(sqlS, doc._ID, doc.Signs[doc.Signs.Length-1]._Employee);
					cm1.ExecuteNonQuery();

					i++;
				}

				JS.Write("alert({0});",AddJSArg("Подписи по "+i.ToString()+" документам успешно созданы!"));
				
			}
			catch( Exception ex )
			{
				Kesco.Lib.Log.Logger.WriteEx( new DetailedException( ex.Message, ex, cm ) );
			}
			finally
			{
				dr.Close();
				cm.Connection.Close();
			}
		}

		bool filterEnable
		{
			get
			{
				return person.Value.Length>0||type.Value.Length>0||sign.Value.Length>0||tranExist.Value.Length>0;
			}
		}

		string SQL
		{
			get
			{
				string _ret = "";

				if (person.Value.Length>0) _ret += (_ret.Length>0?" AND ":"")+" Д.КодДокумента IN (SELECT КодДокумента FROM vwЛицаДокументов ЛД WHERE КодЛица="+person.Value+")";
				if (type.Value.Length>0) _ret += (_ret.Length>0?" AND ":"")+" Д.КодТипаДокумента ="+type.Value;
				if (tranExist.Value.Length>0) _ret += (_ret.Length>0?" AND ":"")+ (tranExist.Value.Equals("2")?" NOT ":"")+ " EXISTS (SELECT * FROM vwТранзакции WHERE КодДокументаПодтверждения=Д.КодДокумента)";
				if (sign.Value.Length>0)
					if (sign.Value.Equals("1"))
						_ret += (_ret.Length>0?" AND ":"")+ " NOT EXISTS (SELECT * FROM ПодписиДокументов WHERE ПодписиДокументов.КодИзображенияДокумента IS NULL AND КодДокумента=Д.КодДокумента)";
					else if (sign.Value.Equals("2"))
						_ret += (_ret.Length>0?" AND ":"")+ " EXISTS (SELECT * FROM ПодписиДокументов WHERE ПодписиДокументов.КодИзображенияДокумента IS NULL AND КодДокумента=Д.КодДокумента AND ТипПодписи=0) AND NOT EXISTS (SELECT * FROM ПодписиДокументов WHERE КодДокумента=Д.КодДокумента AND ТипПодписи=1)";
					else if (sign.Value.Equals("3"))
						_ret += (_ret.Length>0?" AND ":"")+ " EXISTS (SELECT * FROM ПодписиДокументов WHERE КодДокумента=Д.КодДокумента AND ТипПодписи=1)";

				if (DateFrom.Value.Length>0) _ret += (_ret.Length>0?" AND ":"")+  " ДатаДокумента >='"+DateFrom.Value+"'";
				if (DateTo.Value.Length>0) _ret += (_ret.Length>0?" AND ":"")+  " ДатаДокумента <='"+DateTo.Value+"'";

				_ret = sql + (_ret.Length>0?" WHERE ":"") +_ret;

				//if (person.Value.Length>0)
				//{
				//	V2.PersonBuh b = new Kesco.Lib.Web.DataObjectModel.Business.V2.PersonBuh(person.Value);
				//	if (b.Is1CBuh)
				//		_ret = string.Format(_ret,string.Format(", CASE WHEN EXISTS (SELECT 1 FROM [{0}].dbo.Документы WHERE Наудаление=0 AND Код=Д.КодДокумента) THEN 1 ELSE 0 END [1S]",b._1sDataBase));
				//}
				_ret = string.Format(_ret,"");
				return _ret;
			}
		}


		protected void RefreshViewTbl()
		{
			StringWriter w = new StringWriter();
			RenderTbl(w);
			JS.Write("document.getElementById('tblPlace').innerHTML={0};",AddJSArg(w.ToString()));
		}

		protected void RenderTbl(TextWriter w)
		{
			if (!filterEnable) return;

			bool _1sCol = false;
			//if (person.Value.Length>0)
			//{
			//	V2.PersonBuh b = new Kesco.Lib.Web.DataObjectModel.Business.V2.PersonBuh(person.Value);
			//	_1sCol = b.Is1CBuh;
			//}

			SqlCommand cm = new SqlCommand(SQL, new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document));
			cm.Connection.Open();
			SqlDataReader dr =null;
			try
			{
				dr = cm.ExecuteReader();
				if (dr.HasRows)
				{
					w.Write("<TABLE cellpadding=0 cellspacing=0 width=100% style='BORDER: black 1px ridge;'>");
					//КодДокумента, ДатаДокумента, НомерДокумента, ТипДокумента, Д.Описание, 1S
					w.Write("<TR ><TD align=center style='BORDER-BOTTOM: black 1px ridge;BORDER-RIGHT: black 1px ridge;'>&nbsp</TD><TD align=center style='BORDER-BOTTOM: black 1px ridge;BORDER-RIGHT: black 1px ridge;'>Документ</TD><TD align=center style='BORDER-BOTTOM: black 1px ridge;BORDER-RIGHT: black 1px ridge;'>Описание</TD>{0}</TR>",(_1sCol?"<TD align=center style='BORDER-BOTTOM: black 1px ridge;' nowrap>Документ в 1С</TD>":""));

					while(dr.Read())
					{
						w.Write("<TR ><TD align=center style='BORDER-BOTTOM: black 1px ridge;BORDER-RIGHT: black 1px ridge;'>");
						RenderLinkDoc(w,dr[0].ToString());
						w.Write(dr[0].ToString());
						RenderLinkEnd(w);
						w.Write("</TD><TD style='BORDER-BOTTOM: black 1px ridge;BORDER-RIGHT: black 1px ridge;'>{1}</TD><TD style='BORDER-BOTTOM: black 1px ridge;BORDER-RIGHT: black 1px ridge;'>{2}</TD>",dr[0].ToString(),dr[3].ToString() + " № " + dr[2].ToString() + " от " + dr.GetDateTime(1).ToShortDateString(),dr[4].ToString().Length>0?dr[4].ToString():"&nbsp");
						if (_1sCol) w.Write("<TD style='BORDER-BOTTOM: black 1px ridge;'>{0}</TD>",(dr.GetInt32(5)==1?"<IMG src='"+ Kesco.Lib.Web.Config.Settings.styles +"ok.gif'>":"&nbsp"));
						w.Write("</TR>");
					}

					w.Write("</TABLE>");
				}
			}
			finally
			{
				if (dr!=null) dr.Close();
				cm.Connection.Close();
			}

		}

		private void filter_V3EV_Changed(Kesco.Lib.Web.DataObjectModel.Web.V3.KescoControl sender, Kesco.Lib.Web.DataObjectModel.Web.V3.ChangedEventArgs e)
		{
			if (autoSearch.Checked)
				RefreshViewTbl();
		}
	}
}
