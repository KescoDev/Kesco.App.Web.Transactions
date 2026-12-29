using System;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using Kesco.Lib.Log;


namespace transactions
{
	public partial class payment : Kesco.Web.DialogPage
	{
		protected HtmlInputButton btnSave;
		protected HtmlInputHidden пƒокумент;

		public int id = 0;

		SqlCommand cm = null;
		protected HtmlInputHidden п“ип;
		SqlConnection cn = new SqlConnection(Global.DS_document);

		protected void Page_Load(object sender, System.EventArgs e)
		{

			if (Request.QueryString["id"] !=null)
				id = int.Parse(Request.QueryString["id"]);

			п¬алюта.Attributes["columnname"]  = " од¬алюты";
			//п¬алюта.Attributes["list"] = "183;рубль;184;$;193;Euro;189;фунт;10007;тенге";

			пƒата.Attributes["columnname"]  = "ƒата";
			п—умма.Attributes["columnname"]  = "—умма";
			п—умма–уб.Attributes["columnname"]  = "—умма–уб";
			пѕримечание.Attributes["columnname"]  = "ѕримечание";
			п–есурс.Attributes["columnname"] = " од–есурса";

//			п“ип.Attributes.Add("wsdl","http://test.kescom.com/transactionsTypes/srv.asmx");
//			п“ип.Attributes.Add("url","http://test.kescom.com/transactionTypes/search.aspx?return=1");
//			п—тать€–асход.Attributes.Add("wsdl",Global.cashflowitem_srv);
//			п—тать€–асход.Attributes.Add("url",Global.cashflowitem_form);
//			п—тать€–асход.Attributes["columnname"] = " од—татьиƒƒ—ƒќ";
//
//			п—тать€ѕриход.Attributes.Add("wsdl",Global.cashflowitem_srv);
//			п—тать€ѕриход.Attributes.Add("url",Global.cashflowitem_form);
//			п—тать€ѕриход.Attributes["columnname"] = " од—татьиƒƒ—ѕќ—Ћ≈";

//			пƒокумент.Attributes.Add("wsdl",Global.doc_srv);
//			пƒокумент.Attributes.Add("urlForm",Global.doc_form);

			пƒокумент1.Attributes.Add("wsdl",Global.doc_srv);
			пƒокумент1.Attributes.Add("urlForm",Global.doc_form);

//			пƒокумент2.Attributes.Add("wsdl",Global.doc_srv);
//			пƒокумент2.Attributes.Add("urlForm",Global.doc_form);

			пƒокумент3.Attributes.Add("wsdl",Global.doc_srv);
			пƒокумент3.Attributes.Add("urlForm",Global.doc_form);

			пƒокумент4.Attributes.Add("wsdl",Global.doc_srv);
			пƒокумент4.Attributes.Add("urlForm",Global.doc_form);

			пƒокумент5.Attributes.Add("wsdl",Global.doc_srv);
			пƒокумент5.Attributes.Add("urlForm",Global.doc_form);

			пѕлательщик.Attributes.Add("wsdl",Global.person_srv);
			пѕлательщик.Attributes.Add("url",Global.person_search);
			пѕлательщик.Attributes["columnname"] = " одЋицаƒќ";
			пѕлательщик.Attributes["urlForm"] = Global.person_form;

			пѕолучатель.Attributes.Add("wsdl",Global.person_srv);
			пѕолучатель.Attributes.Add("url",Global.person_search);
			пѕолучатель.Attributes["columnname"] = " одЋицаѕќ—Ћ≈";
			пѕолучатель.Attributes["urlForm"] = Global.person_form;

			п редитѕроект.Attributes.Add("wsdl",Global.bproject_srv);
			п редитѕроект.Attributes.Add("url",Global.business_project_search);
			п редитѕроект.Attributes["columnname"] = " одЅизнесѕроектаƒќ";


			пƒебетѕроект.Attributes.Add("wsdl",Global.bproject_srv);
			пƒебетѕроект.Attributes.Add("url",Global.business_project_search);
			пƒебетѕроект.Attributes["columnname"] = " одЅизнесѕроектаѕќ—Ћ≈";


			пѕлательщик—клад.Attributes.Add("wsdl",Global.store_srv);
			пѕлательщик—клад.Attributes.Add("url",Global.store_search);
			пѕлательщик—клад.Attributes["columnname"] = " од—кладаƒќ";
			пѕлательщик—клад.Attributes["urlForm"] = Global.store_form;

			пѕолучатель—клад.Attributes.Add("wsdl",Global.store_srv);
			пѕолучатель—клад.Attributes.Add("url",Global.store_search);
			пѕолучатель—клад.Attributes["columnname"] = " од—кладаѕќ—Ћ≈";
			пѕолучатель—клад.Attributes["urlForm"] = Global.store_form;

//			if (id==0 && пƒата.Value == "")
//			{
//				пƒата.Attributes.Add("value0","");
//				пƒата.Value = DateTime.Now.ToShortDateString();
//			}

			if (id != 0) loadDG();
		}

		private void loadDG()
		{
			cn.Open();
			cm= new SqlCommand("SELECT t.*, i.‘»ќ FROM vw“ранзакции t INNER JOIN »нвентаризаци€.dbo.—отрудники i ON t.»зменил = i. од—отрудника WHERE  од“ранзакции = @ од“ранзакции",cn);
			cm.Parameters.Add("@ од“ранзакции",id);

			try
			{
				SqlDataReader dr = cm.ExecuteReader();

				if (!dr.HasRows) return;

				dr.Read();
				int nn;
				string name = "";

				for(int i=0;i<Controls[0].Controls.Count;i++)
					if (typeof(HtmlInputControl).IsInstanceOfType(Controls[0].Controls[i]))
					{
						try
						{
							name = ((HtmlInputControl)Controls[0].Controls[i]).Attributes["columnname"];
							if (name == null) continue;
							nn = dr.GetOrdinal(name);
						}
						catch(IndexOutOfRangeException){continue;}
						switch(name)
						{
							case " одƒокументаƒоговора":
								if (dr.GetValue(nn) == DBNull.Value) continue;
								Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Dogovora.Dogovor d = new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Dogovora.Dogovor(dr.GetValue(nn).ToString());

								if (!d.Unavailable)
								{
									if (d._Type == "2313"||d._Type == "2340") //займ денежный, кредит
										п«айм.Style["display"] = "block";
									else
										п«айм.Style["display"] = "none";
								}
								((HtmlInputControl)Controls[0].Controls[i]).Value = dr.GetValue(nn).ToString();
								break;
							case " од“ипа“ранзакции":
								((HtmlInputControl)Controls[0].Controls[i]).Value = dr.GetValue(nn).ToString();
								break;
							default:
								((HtmlInputControl)Controls[0].Controls[i]).Value = dr.GetValue(nn).ToString();
								break;
						}
					}

				changed.InnerText = "»зменил: " + dr.GetString(dr.GetOrdinal("‘»ќ")) + "  " + System.Xml.XmlConvert.ToString(dr.GetDateTime(dr.GetOrdinal("изменено"))).Substring(0,19)+"F11";

				dr.Close();
			}
			catch( Exception ex )
			{
				Kesco.Lib.Log.Logger.WriteEx( new DetailedException( ex.Message, ex, cm ) );
			}
			finally
			{
				cn.Close();
			}
		}

		#region Web Form Designer generated code
		override protected void OnInit(EventArgs e)
		{
			//
			// CODEGEN: This call is required by the ASP.NET Web Form Designer.
			//
			InitializeComponent();
			base.OnInit(e);
		}

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{

		}
		#endregion

		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender (e);
		}
	}
}
