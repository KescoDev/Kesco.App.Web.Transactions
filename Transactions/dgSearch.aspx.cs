using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Xml;
using Kesco.Lib.Log;


namespace transactions
{
	public partial class dgSearch :Kesco.Web.DialogPage
	{
		SqlConnection cn = new SqlConnection(Global.DS_document);
		SqlCommand cm = null;
		public DataSet ds = null;
		public DataTable tblMain = null;

		public int rows = 0;
		public int id = 1;
		public int cpi=0;
		public string _group="";
		public int rowCount = 20;
		private string _sortValue = "КодТранзакции DESC";
		protected System.Web.UI.HtmlControls.HtmlInputHidden refillColumns;


		protected void Page_Load(object sender, System.EventArgs e)
		{
			Page.RegisterStartupScript("divwait", Kesco.Web.Resources.Resources.DivWait);
			if (Request.QueryString.Count < 3) return;
			Response.CacheControl = "no-cache";

			if (Request.QueryString["pageLen"] !=null)
				if (Request.QueryString["pageLen"].Length !=0)
					rowCount = int.Parse(Request.QueryString["pageLen"]);

			if (Session["sort"] != null)
				_sortValue = Session["sort"].ToString();

			if (Session["group"] != null)
				_group = Session["group"].ToString();


			if (!IsPostBack)
			{
				gString.Value = groupValue;
				loadDG();
			}
			else
			{
				if (Request.Form["__EVENTTARGET"]!=null)

					switch (Request.Form["__EVENTTARGET"].Split(':')[0])
					{
						case "dg":
							if (Request.Form["__EVENTTARGET"].Split(':')[1]=="_ctl1" || Request.Form["__EVENTTARGET"].Split(':')[1]=="_ctl24") break;
							dg_SortCommand("КодТранзакции");
							break;
						case "sort":
							dg_SortCommand(Request.Form["__EVENTTARGET"].Split(':')[1]);
							break;
						case "group":
							groupValue = Request.Form["__EVENTTARGET"].Split(':')[1];


							if (Session["group"] != null)
								Session["group"] = groupValue;
							else
								Session.Add("group",groupValue);

							gString.Value = groupValue;
							loadDG();
							break;
						default:
							break;
					}

			}
		}

		public static string подчиненныеПроекты(string КодПроекта)
		{
			return @" (SELECT КодБизнесПроекта FROM Справочники.dbo.vwБизнесПроекты  ch (nolock)
					 INNER JOIN (SELECT L,R FROM Справочники.dbo.vwБизнесПроекты (nolock) WHERE КодБизнесПроекта = "+КодПроекта+@") pr
					 ON pr.L <= ch.L AND pr.R>=ch.R) ";
		}

		public static string подчиненныеТипы(string КодТипа)
		{
			return @" (SELECT КодТипаТранзакции FROM ТипыТранзакций ch (nolock)
					 INNER JOIN (SELECT L,R FROM ТипыТранзакций (nolock) WHERE КодТипаТранзакции = "+КодТипа+@") pr
					 ON pr.L <= ch.L AND pr.R>=ch.R) ";
		}

		public static string подчиненныеРесурсы(string КодРесурса)
		{
			return " (SELECT КодРесурса FROM Справочники.dbo.Ресурсы ch (nolock) " +
				" INNER JOIN (SELECT L,R FROM Справочники.dbo.Ресурсы (nolock) WHERE КодРесурса = "+КодРесурса+") pr " +
				" ON pr.L <= ch.L AND pr.R>=ch.R) ";
		}

		public static string makeFilter()
		{
			HttpRequest Request = HttpContext.Current.Request;
			string whereStr = "";

			if (Request.QueryString["text"] != null)
			{
				Regex r = new Regex("^\\d+$", RegexOptions.IgnoreCase) ;
				string textSearch = Request.QueryString["text"];

				if (textSearch.Length > 0)
				{
					if (r.IsMatch(textSearch))
						textSearch = " t.КодТранзакции = " + textSearch;
					else
						textSearch = " t.Примечание LIKE N'%" + textSearch +"%'";

					whereStr += (whereStr.Length == 0?"":" AND ") +	textSearch;
				}
			}

			//			if (Request.QueryString["TransactionType"] != null)
			//			{
			//				if (Request.QueryString["TransactionType"].Length != 0)
			//					{
			//						Regex r = new Regex("^([0-9]+)([a-zA-Z]*)$");
			//						Match m = r.Match(Request.QueryString["TransactionType"]);
			//						if (m.Success)
			//						{
			//							if (m.Groups[2].Value == "")
			//								whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодТипаРесурса="+m.Groups[1].Value;
			//							else if (m.Groups[2].Value.ToUpper() == "N")
			//								whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодТипаРесурса<>"+m.Groups[1].Value;
			//							else if (m.Groups[2].Value.ToUpper() == "C")
			//								whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодТипаРесурса IN "+ подчиненныеТипы(m.Groups[1].Value);
			//							else if (m.Groups[2].Value.ToUpper() == "NC" || m.Groups[2].Value.ToUpper() == "CN")
			//								whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодТипаРесурса NOT IN "+ подчиненныеТипы(m.Groups[1].Value);
			//						}
			//					}
			//					else
			//						whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодТипаРесурса IS NULL";
			//
			//			}

			//			<query id="3" name="p1" caption="Оплаты от нерезидентов России" value="EXISTS (SELECT * FROM Справочники.dbo.vwЛица WHERE КодТерритории&lt;&gt;188 AND КодЛица = t.КодЛицаДО)" />
			//		<query id="4" name="p2" caption="Платежи нерезидентам России" value="EXISTS (SELECT * FROM Справочники.dbo.vwЛица WHERE КодТерритории&lt;&gt;188 AND КодЛица = t.КодЛицаПОСЛЕ)"/>


			if (Request.QueryString["TranKindAResident"] != null)
			{
				whereStr += (whereStr.Length == 0?"":" AND ") + "EXISTS (SELECT 1 FROM Справочники.dbo.vwЛица (nolock) WHERE КодЛица = t.КодЛицаПОСЛЕ AND (КодТерритории" + (Request.QueryString["TranKindAResident"].Equals("0")?"=":"<>") +@"188 " + (Request.QueryString["TranKindAResident"].Equals("0")?"AND":"OR") +@" ИНН " + (Request.QueryString["TranKindAResident"].Equals("0")?"NOT":"") +@" like '99%'))";
			}

			if (Request.QueryString["TranKindBResident"] != null)
			{
				whereStr += (whereStr.Length == 0?"":" AND ") + "EXISTS (SELECT 1 FROM Справочники.dbo.vwЛица (nolock) WHERE КодЛица = t.КодЛицаДО AND (КодТерритории" + (Request.QueryString["TranKindBResident"].Equals("0")?"=":"<>") +@"188 " + (Request.QueryString["TranKindBResident"].Equals("0")?"AND":"OR") +@" ИНН " + (Request.QueryString["TranKindBResident"].Equals("0")?"NOT":"") +@" like '99%'))";
			}

			if (Request.QueryString["TransactionSubDoc"] != null)
			{
				string str = Request.QueryString["TransactionSubDoc"];
				string wc=str.Split(':')[0].Length==0?"": (str.Split(':').Length==1?"":" NOT ")+" IN("+str.Split(':')[0]+"))";
				if (wc.Length>0)
					whereStr += (whereStr.Length == 0?"":" AND ") + "EXISTS (SELECT * FROM vwДокументы (nolock) WHERE КодДокумента = КодДокументаПодтверждения AND КодТипаДокумента "+wc;
			}


			if (Request.QueryString["TransactionType"] != null)
			{
				if (Request.QueryString["TransactionType"].Length != 0)
				{
					switch(int.Parse(Request.QueryString["TransactionType"]))
					{
						case -1:
							whereStr += (whereStr.Length == 0?"":" AND ") + "КодГруппыТиповТранзакций =1";
							break;
						case -2:
							whereStr += (whereStr.Length == 0?"":" AND ") + "КодГруппыТиповТранзакций =2";
							break;
						case -3:
							whereStr += (whereStr.Length == 0?"":" AND ") + "КодГруппыТиповТранзакций =3";
							break;
						default:
							whereStr += (whereStr.Length == 0?"":" AND ") + "КодТипаТранзакции="+Request.QueryString["TransactionType"];
							break;
					}
				}
			}

			if (Request.QueryString["TransactionDocument"] != null)
			{
				if (Request.QueryString["TransactionDocument"].Length != 0)
					//whereStr += (whereStr.Length == 0?"":" AND ") + string.Format("(КодДокументаОснования={0} OR КодДокументаЗаявки={0} OR КодДокументаПодтверждения={0} OR КодДокументаДоговора={0} OR КодДокументаПриложения={0})",Request.QueryString["TransactionDocument"]);
					whereStr += (whereStr.Length == 0?"":" AND ") + string.Format("(КодДокументаОснования={0} OR КодДокументаПодтверждения={0} OR КодДокументаДоговора={0} OR КодДокументаПриложения={0})",Request.QueryString["TransactionDocument"]);
				else
					whereStr += (whereStr.Length == 0?"":" AND ") + "КодДокументаОснования IS NULL";
			}


			string summColumn = "Сумма";

			if (Request.QueryString["TransactionValuta"] != null)
			{
				if (Request.QueryString["TransactionValuta"].Length != 0)
				{
					whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодВалюты="+Request.QueryString["TransactionValuta"];
					summColumn = "Сумма";
				}
				else
					whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодВалюты IS NULL";
			}

			if (Request.QueryString["summ"] != null)
			{
				if (Request.QueryString["summ"].Length != 0)
				{
					string[] vals = Request.QueryString["summ"].Split(';');
					if (vals[0] == vals[1] && vals[0].Length!=0)
						whereStr += (whereStr.Length == 0?"":" AND ") + summColumn+"="+vals[0];
					if (vals[0].Length !=0)
						whereStr += (whereStr.Length == 0?"":" AND ") + summColumn+">="+vals[0];
					if (vals[1].Length !=0)
						whereStr += (whereStr.Length == 0?"":" AND ") + summColumn+"<="+vals[1];
				}
				else
					whereStr += (whereStr.Length == 0?"":" AND ") + "t."+summColumn+" IS NULL";
			}


			if (Request.QueryString["TransactionPersonB"] != null)
			{
				string orSTR = "";
				string _bank="";
				if (Request.QueryString["TranBInDoc"] != null && Request.QueryString["TransactionPersonB"].Length != 0)
					orSTR = string.Format(" OR EXISTS(SELECT * FROM Справочники.dbo.vwСклады S WHERE S.КодСклада = t.КодСкладаДо AND S.КодРаспорядителя = {0})", Request.QueryString["TransactionPersonB"]);
				
				if (Request.QueryString["TranBBank"] != null && Request.QueryString["TranBBank"]== "1")
					_bank = string.Format("EXISTS(SELECT * FROM Справочники.dbo.vwЛица L WHERE L.КодЛица=t.КодЛицаДО AND (L.БИК <>'' OR L.SWIFT <> ''))");
				
				whereStr += whereStr.Length == 0?"":" AND ";

				if (Request.QueryString["TransactionPersonB"].Length != 0)
				{
					whereStr += "((";
					whereStr += string.Format("t.КодЛицаДО = {0}",Request.QueryString["TransactionPersonB"] );
					whereStr += orSTR;
					whereStr += ")";
					if (_bank.Length > 0)
						whereStr += " AND " + _bank;
					whereStr += ")";
				}
				else
				{
					if (_bank.Length > 0) 
						whereStr += _bank;
					else
						whereStr += "(t.КодЛицаДО IS NULL)";
				}
			}
			
			if (Request.QueryString["TransactionPersonA"] != null)
			{
				string orSTR = "";
				string _bank="";
				if (Request.QueryString["TranAInDoc"] != null && Request.QueryString["TransactionPersonA"].Length !=0)
					orSTR = string.Format(" OR EXISTS(SELECT * FROM Справочники.dbo.vwСклады S WHERE S.КодСклада = t.КодСкладаПосле AND S.КодРаспорядителя = {0}) ", Request.QueryString["TransactionPersonA"]);

				if (Request.QueryString["TranABank"] != null && Request.QueryString["TranABank"]== "1")
					_bank = string.Format("EXISTS(SELECT * FROM Справочники.dbo.vwЛица L WHERE L.КодЛица=t.КодЛицаПОСЛЕ AND (L.БИК <>'' OR L.SWIFT <> ''))");
			
				whereStr += whereStr.Length == 0?"":" AND ";

				if (Request.QueryString["TransactionPersonA"].Length != 0)
				{
					whereStr += "((";
					whereStr += string.Format("t.КодЛицаПОСЛЕ = {0}",Request.QueryString["TransactionPersonA"] );
					whereStr += orSTR;
					whereStr += ")";
					if (_bank.Length > 0)
						whereStr += " AND " + _bank;
					whereStr += ")";
				}
				else
				{
					if (_bank.Length > 0) 
						whereStr += _bank;
					else
						whereStr += "(t.КодЛицаПОСЛЕ IS NULL)";
				}
			}


			if (Request.QueryString["TransactionStoreB"] != null)
			{
				whereStr += whereStr.Length == 0?"":" AND ";
				if (Request.QueryString["TransactionStoreB"].Length != 0)
					whereStr +=  "t.КодСкладаДО="+Request.QueryString["TransactionStoreB"];
				else
					whereStr +=  "t.КодСкладаДО IS NULL";
			}

			if (Request.QueryString["TransactionStoreA"] != null)
			{
				whereStr += whereStr.Length == 0?"":" AND ";
				if (Request.QueryString["TransactionStoreA"].Length != 0)
					whereStr +=  "t.КодСкладаПОСЛЕ="+Request.QueryString["TransactionStoreA"];
				else
					whereStr +=  "t.КодСкладаПОСЛЕ IS NULL";
			}


			if (Request.QueryString["TransactionChange"] != null)
			{
				if (Request.QueryString["TransactionChange"].Length != 0)
					whereStr += (whereStr.Length == 0?"":" AND ") + "t.изменил="+Request.QueryString["TransactionChange"];
				else
					whereStr += (whereStr.Length == 0?"":" AND ") + "t.изменил IS NULL";
			}

			if (Request.QueryString["ChangeDate"] != null)
			{
				if (Request.QueryString["ChangeDate"].Length != 0)
				{
					string[] dates = Request.QueryString["ChangeDate"].Split(';');
					if (dates.Length >1)
					{
						if (dates[0] == dates[1] && dates[0].Length!=0) // = дата измениия
							//@УказаннаяДата <= @Изменено AND DATEADD(d, 1, @УказаннаяДата) > @Изменено
							whereStr += (whereStr.Length == 0?"":" AND ") + " '"+dates[0]+"' <= t.изменено AND t.изменено < DATEADD(day, 1,'" + dates[0] + "')";
						if (dates[0].Length !=0 && dates[0] != dates[1])
							whereStr += (whereStr.Length == 0?"":" AND ") + " t.изменено >= '"+dates[0]+"'";
						if (dates[1].Length !=0 && dates[0] != dates[1])
							whereStr += (whereStr.Length == 0?"":" AND ") + " t.изменено < DATEADD(day, 1,'"+dates[1]+"')";
					}
					else
						whereStr += (whereStr.Length == 0?"":" AND ") + "t.изменено >= '"+dates[0]+"'";
				}
				else
					whereStr += (whereStr.Length == 0?"":" AND ") + "t.изменено IS NULL";
			}

			if (Request.QueryString["Date"] != null)
			{
				if (Request.QueryString["Date"].Length != 0)
				{
					string[] dates = Request.QueryString["Date"].Split(';');

					if (dates.Length >1)
					{
						if (dates[0] == dates[1] && dates[0].Length!=0)
							whereStr += (whereStr.Length == 0?"":" AND ") + " '"+dates[0]+"' <= t.Дата AND t.Дата < DATEADD(day, 1,'" + dates[0] + "')";
						if (dates[0].Length !=0 && dates[0] != dates[1])
							whereStr += (whereStr.Length == 0?"":" AND ") + " t.Дата >= '"+dates[0]+"'";
						if (dates[1].Length !=0 && dates[0] != dates[1])
							whereStr += (whereStr.Length == 0?"":" AND ") + " t.Дата < DATEADD(day, 1,'"+dates[1]+"')";
					}
					else
						whereStr += (whereStr.Length == 0?"":" AND ") + " t.Дата >= '"+dates[0]+"'";
				}
			}

			int cpMode = 0;
			if (Request.QueryString["TransactionCPMode"] !=null)
				if (Request.QueryString["TransactionCPMode"].Length !=0)
					cpMode = int.Parse(Request.QueryString["TransactionCPMode"]);

			if (cpMode==1 && Request.QueryString["TransactionProjectB"] == null && Request.QueryString["TransactionProjectA"] == null)
				whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодБизнесПроектаДО <> t.КодБизнесПроектаПОСЛЕ";

			if (Request.QueryString["TransactionProjectB"] != null)
			{
				if (cpMode == 0)
				{
					if (Request.QueryString["TransactionProjectB"].Length != 0)
					{
						Regex r = new Regex("^([0-9]+)([a-zA-Z]*)$");
						Match m = r.Match(Request.QueryString["TransactionProjectB"]);
						if (m.Success)
						{
							if (m.Groups[2].Value == "")
								whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодБизнесПроектаДО="+m.Groups[1].Value;
							else if (m.Groups[2].Value.ToUpper() == "N")
								whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодБизнесПроектаДО<>"+m.Groups[1].Value;
							else if (m.Groups[2].Value.ToUpper() == "C")
								whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодБизнесПроектаДО IN "+ подчиненныеПроекты(m.Groups[1].Value);
							else if (m.Groups[2].Value.ToUpper() == "NC" || m.Groups[2].Value.ToUpper() == "CN")
								whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодБизнесПроектаДО NOT IN "+ подчиненныеПроекты(m.Groups[1].Value);
						}
					}
					else
						whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодБизнесПроектаДО IS NULL";
				}
				else
				{
					if (Request.QueryString["TransactionProjectA"].Length != 0)
					{
						Regex r = new Regex("^([0-9]+)([a-zA-Z]*)$");
						Match m = r.Match(Request.QueryString["TransactionProjectA"]);
						if (m.Success)
						{
							if (m.Groups[2].Value == "")
								whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодБизнесПроектаДО<>"+m.Groups[1].Value;
							else if (m.Groups[2].Value.ToUpper() == "N")
								whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодБизнесПроектаДО="+m.Groups[1].Value;
							else if (m.Groups[2].Value.ToUpper() == "C")
								whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодБизнесПроектаДО NOT IN "+ подчиненныеПроекты(m.Groups[1].Value);
							else if (m.Groups[2].Value.ToUpper() == "NC" || m.Groups[2].Value.ToUpper() == "CN")
								whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодБизнесПроектаДО IN "+ подчиненныеПроекты(m.Groups[1].Value);
						}
					}
					else
						whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодБизнесПроектаДО IS NOT NULL";
				}

			}

			if (Request.QueryString["TransactionProjectA"] != null)
			{
				if (cpMode == 0)
				{
					if (Request.QueryString["TransactionProjectA"].Length != 0)
					{
						Regex r = new Regex("^([0-9]+)([a-zA-Z]*)$");
						Match m = r.Match(Request.QueryString["TransactionProjectA"]);
						if (m.Success)
						{
							if (m.Groups[2].Value == "")
								whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодБизнесПроектаПОСЛЕ="+m.Groups[1].Value;
							else if (m.Groups[2].Value.ToUpper() == "N")
								whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодБизнесПроектаПОСЛЕ<>"+m.Groups[1].Value;
							else if (m.Groups[2].Value.ToUpper() == "C")
								whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодБизнесПроектаПОСЛЕ IN "+ подчиненныеПроекты(m.Groups[1].Value);
							else if (m.Groups[2].Value.ToUpper() == "NC" || m.Groups[2].Value.ToUpper() == "CN")
								whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодБизнесПроектаПОСЛЕ NOT IN "+ подчиненныеПроекты(m.Groups[1].Value);
						}
					}
					else
						whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодБизнесПроектаПОСЛЕ IS NULL";
				}
				else
				{
					if (Request.QueryString["TransactionProjectB"].Length != 0)
					{
						Regex r = new Regex("^([0-9]+)([a-zA-Z]*)$");
						Match m = r.Match(Request.QueryString["TransactionProjectB"]);
						if (m.Success)
						{
							if (m.Groups[2].Value == "")
								whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодБизнесПроектаПОСЛЕ<>"+m.Groups[1].Value;
							else if (m.Groups[2].Value.ToUpper() == "N")
								whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодБизнесПроектаПОСЛЕ="+m.Groups[1].Value;
							else if (m.Groups[2].Value.ToUpper() == "C")
								whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодБизнесПроектаПОСЛЕ NOT IN "+ подчиненныеПроекты(m.Groups[1].Value);
							else if (m.Groups[2].Value.ToUpper() == "NC" || m.Groups[2].Value.ToUpper() == "CN")
								whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодБизнесПроектаПОСЛЕ IN "+ подчиненныеПроекты(m.Groups[1].Value);
						}
					}
					else
						whereStr += (whereStr.Length == 0?"":" AND ") + "t.КодБизнесПроектаПОСЛЕ IS NOT NULL";
				}
			}

			XmlElement config = (XmlElement)System.Configuration.ConfigurationSettings.GetConfig("transactionSearch/extendedQuery");
			for(int i=0;i<config.ChildNodes.Count;i++)
				if (Request.QueryString[config.ChildNodes[i].Attributes["name"].Value] != null)
					whereStr += (whereStr.Length == 0?"":" AND ") + config.ChildNodes[i].Attributes["value"].Value;

			//return whereStr;
			return (whereStr.Length>0?" WHERE ":"") + whereStr;
		}


		public static string makeFilter1()
		{

			HttpRequest Request = HttpContext.Current.Request;
			string whereStr = "";
			int profile =0;

			if (Request.QueryString["profile"] != null)
				profile = int.Parse(Request.QueryString["profile"]);

			switch(profile)
			{
				case 0:
					if (Request.QueryString["плПроект"] != null)
					{
						if (Request.QueryString["плПроектПОД"] == null)
						{
							if (whereStr.Length == 0)
								whereStr += " t.КодБизнесПроектаДО ="+Request.QueryString["плПроект"];
							else
								whereStr += " AND t.КодБизнесПроектаДО ="+Request.QueryString["плПроект"];
						}
						else
						{
							if (whereStr.Length == 0)
								whereStr += " t.КодБизнесПроектаДО  IN "+ подчиненныеПроекты(Request.QueryString["плПроект"]);
							else
								whereStr += " AND t.КодБизнесПроектаДО IN "+ подчиненныеПроекты(Request.QueryString["плПроект"]);
						}
					}

					if (Request.QueryString["полПроект"] != null)
					{
						if (Request.QueryString["полПроектПОД"] == null)
						{
							if (whereStr.Length == 0)
								whereStr += " t.КодБизнесПроектаПОСЛЕ ="+Request.QueryString["полПроект"];
							else
								whereStr += " AND t.КодБизнесПроектаПОСЛЕ ="+Request.QueryString["полПроект"];
						}
						else
						{
							if (whereStr.Length == 0)
								whereStr += " t.КодБизнесПроектаПОСЛЕ IN "+ подчиненныеПроекты(Request.QueryString["полПроект"]);
							else
								whereStr += " AND t.КодБизнесПроектаПОСЛЕ IN "+ подчиненныеПроекты(Request.QueryString["полПроект"]);
						}
					}
					break;
				case 1:

					if (whereStr.Length == 0)
						whereStr += " t.КодБизнесПроектаПОСЛЕ <> КодБизнесПроектаДО";
					else
						whereStr += " AND t.КодБизнесПроектаПОСЛЕ <> КодБизнесПроектаДО";


					break;
				case 2:
					if (Request.QueryString["полПроект"] != null)
					{
						if (whereStr.Length == 0)
							whereStr += " t.КодБизнесПроектаДО <>"+Request.QueryString["полПроект"];
						else
							whereStr += " AND t.КодБизнесПроектаДО <>"+Request.QueryString["полПроект"];

						if (whereStr.Length == 0)
							whereStr += " t.КодБизнесПроектаПОСЛЕ ="+Request.QueryString["полПроект"];
						else
							whereStr += " AND t.КодБизнесПроектаПОСЛЕ ="+Request.QueryString["полПроект"];
					}

					if (Request.QueryString["плПроект"] != null)
					{
						if (whereStr.Length == 0)
							whereStr += " t.КодБизнесПроектаПосле <>"+Request.QueryString["плПроект"];
						else
							whereStr += " AND t.КодБизнесПроектаПосле <>"+Request.QueryString["плПроект"];

						if (whereStr.Length == 0)
							whereStr += " t.КодБизнесПроектаДО ="+Request.QueryString["плПроект"];
						else
							whereStr += " AND t.КодБизнесПроектаДО ="+Request.QueryString["плПроект"];
					}


					break;
			}

			if (Request.QueryString["дата_С"] != null)
			{
				if (whereStr.Length == 0)
					whereStr += " t.Дата>='"+Request.QueryString["дата_С"]+"'";
				else
					whereStr += " AND t.Дата>='"+Request.QueryString["дата_С"]+"'";
			}

			if (Request.QueryString["дата_ПО"] != null)
			{
				if (whereStr.Length == 0)
					whereStr += " t.Дата<='"+Request.QueryString["дата_ПО"]+"'";
				else
					whereStr += " AND t.Дата<='"+Request.QueryString["дата_ПО"]+"'";
			}

			if (Request.QueryString["дата"] != null)
			{
				if (whereStr.Length == 0)
					whereStr += " t.Дата='"+Request.QueryString["дата"]+"'";
				else
					whereStr += " AND t.Дата='"+Request.QueryString["дата"]+"'";
			}

			if (Request.QueryString["тип"] != null)
			{
				if (whereStr.Length == 0)
					whereStr += " КодТипаТранзакции="+Request.QueryString["тип"];
				else
					whereStr += " AND КодТипаТранзакции="+Request.QueryString["тип"];
			}


			if (Request.QueryString["КодРесурса"] != null)
			{

				if (Request.QueryString["КодРесурсаПОД"] == null)
				{
					if (whereStr.Length == 0)
						whereStr += " t.КодРесурса="+Request.QueryString["КодРесурса"];
					else
						whereStr += " AND t.КодРесурса="+Request.QueryString["КодРесурса"];
				}
				else
				{

					if (whereStr.Length == 0)
						whereStr += " t.КодРесурса IN "+ подчиненныеРесурсы(Request.QueryString["КодРесурса"]);
					else
						whereStr += " AND t.КодРесурса IN "+ подчиненныеРесурсы(Request.QueryString["КодРесурса"]);

				}


			}

			string sumColumn = " суммаруб";
			if (Request.QueryString["КодВалюты"] != null)
				sumColumn = " сумма";

			if (Request.QueryString["сумма"] != null)
			{
				if (whereStr.Length == 0)
					whereStr += sumColumn+"="+Request.QueryString["сумма"];
				else
					whereStr += " AND"+sumColumn+"="+Request.QueryString["сумма"];
			}

			if (Request.QueryString["сумма_С"] != null)
			{
				if (whereStr.Length == 0)
					whereStr += sumColumn+">="+Request.QueryString["сумма_С"];
				else
					whereStr += " AND"+sumColumn+">="+Request.QueryString["сумма_С"];
			}

			if (Request.QueryString["сумма_ПО"] != null)
			{
				if (whereStr.Length == 0)
					whereStr += sumColumn+"<="+Request.QueryString["сумма_ПО"];
				else
					whereStr += " AND"+sumColumn+"<="+Request.QueryString["сумма_ПО"];
			}

			if (Request.QueryString["количествоС"] != null)
			{
				if (whereStr.Length == 0)
					whereStr += " количество>="+Request.QueryString["количествоС"];
				else
					whereStr += " AND количество>="+Request.QueryString["количествоС"];
			}

			if (Request.QueryString["количествоПО"] != null)
			{
				if (whereStr.Length == 0)
					whereStr += " количество<="+Request.QueryString["количествоПО"];
				else
					whereStr += " AND количество<="+Request.QueryString["количествоПО"];
			}

			if (Request.QueryString["пл"] != null)
			{
				if (whereStr.Length == 0)
					whereStr += " t.КодЛицаДО ="+Request.QueryString["пл"];
				else
					whereStr += " AND t.КодЛицаДО ="+Request.QueryString["пл"];
			}

			if (Request.QueryString["пол"] != null)
			{
				if (whereStr.Length == 0)
					whereStr += " t.КодЛицаПОСЛЕ ="+Request.QueryString["пол"];
				else
					whereStr += " AND t.КодЛицаПОСЛЕ ="+Request.QueryString["пол"];
			}

			if (Request.QueryString["плСклад"] != null)
			{
				if (whereStr.Length == 0)
					whereStr += " t.КодСкладаДО ="+Request.QueryString["плСклад"];
				else
					whereStr += " AND t.КодСкладаДО ="+Request.QueryString["плСклад"];
			}

			if (Request.QueryString["полСклад"] != null)
			{
				if (whereStr.Length == 0)
					whereStr += " t.КодСкладаПОСЛЕ ="+Request.QueryString["полСклад"];
				else
					whereStr += " AND t.КодСкладаПОСЛЕ ="+Request.QueryString["полСклад"];
			}


			if (Request.QueryString["изменил"] != null)
			{
				if (whereStr.Length == 0)
					whereStr += " t.изменил ="+Request.QueryString["изменил"];
				else
					whereStr += " AND t.изменил ="+Request.QueryString["изменил"];
			}

			if (Request.QueryString["измененоС"] != null)
			{
				if (whereStr.Length == 0)
					whereStr += " t.изменено>='"+Request.QueryString["измененоС"]+"'";
				else
					whereStr += " AND t.изменено>='"+Request.QueryString["измененоС"]+"'";
			}

			if (Request.QueryString["измененоПО"] != null)
			{
				if (whereStr.Length == 0)
					whereStr += " t.изменено<='"+Request.QueryString["измененоПО"]+"'";
				else
					whereStr += " AND t.изменено<='"+Request.QueryString["измененоПО"]+"'";
			}

			if (Request.QueryString["КодДокументаОснования"] != null)
			{
				if (whereStr.Length == 0)
					whereStr += " t.КодДокументаОснования="+Request.QueryString["КодДокументаОснования"];
				else
					whereStr += " AND t.КодДокументаОснования="+Request.QueryString["КодДокументаОснования"];
			}

			if (Request.QueryString["text"] != null)
			{

				string textSearch = " (CONVERT(varchar,t.Дата) like '%" + Request.QueryString["text"] + "%'"
					+" OR t.Примечание like N'%" + Request.QueryString["text"] + "%')";

				if (whereStr.Length == 0)
					whereStr += textSearch;
				else
					whereStr += " AND" + textSearch;
			}

			return whereStr;
		}


		public string summColumns = "";
		public string summCurrencyString = "";

		private void loadDG()
		{
			ds = new DataSet();
			try
			{
				setColumns(); //Добавляем колонки для грида и определяем наличие колонок с суммами

				cn.Open();
				cm= new SqlCommand(
					@"
CREATE TABLE #Tbl(
		КодТранзакции int PRIMARY KEY,
		КодТипаТранзакции int,
		Дата datetime,
		КодОтправителя int,
		Отправитель nvarchar(50),
		КодПолучателя int,
		Получатель nvarchar(50),
		Проект varchar(600),
		КодБизнесПроектаДО int,
		КредитПроект varchar(300),
		КодБизнесПроектаПосле int,
		ДебетПроект varchar(300),
		КодЕдиницы int,
		Единица nvarchar(50),
		КодТипаДокументаОснования int,
		Документ int,
		ДокументОснования nvarchar(300),
		КодТипаДокументаПодтверждения int,
		КодДокументаПодтверждения int,
		ДокументПодтверждения nvarchar(300),
		КодТипаДокументаДоговора int,
		КодДокументаДоговора int,
		ДокументДоговора nvarchar(300),
		КодТипаДокументаПриложения int,
		КодДокументаПриложения int,
		ДокументПриложения nvarchar(300),
		НомерДокумента nvarchar(50),
		КодСкладаДО int,
		СкладДО nvarchar(300),
		КодСкладаПосле int,
		СкладПосле nvarchar(300),
		Примечание nvarchar(1000),
		сумма money,
		суммаруб money)

INSERT #Tbl (	КодТранзакции, КодТипаТранзакции, Дата,
		КодОтправителя, Отправитель, КодПолучателя, Получатель,
		КодБизнесПроектаДО, КодБизнесПроектаПосле, КодЕдиницы, Единица,
		Документ, ДокументОснования, КодДокументаПодтверждения, ДокументПодтверждения,
		КодДокументаДоговора, ДокументДоговора, КодДокументаПриложения, ДокументПриложения,
		КодСкладаДО, СкладДО, КодСкладаПосле, СкладПосле,
		Примечание <%insSummColumns%>)
SELECT  t.КодТранзакции, t.КодТипаТранзакции, t.Дата,
	t.КодЛицаДо, '#'+CONVERT(varchar,t.КодЛицаДо),  t.КодЛицаПосле, '#'+CONVERT(varchar,t.КодЛицаПосле),
	t.КодБизнесПроектаДо, t.КодБизнесПроектаПосле,  t.КодВалюты, CASE WHEN t.КодВалюты=0 THEN 'у.е.' ELSE '' END,
	t.КодДокументаОснования, '#'+CONVERT(varchar,t.КодДокументаОснования), t.КодДокументаПодтверждения, '#'+CONVERT(varchar,t.КодДокументаПодтверждения),
	t.КодДокументаДоговора, '#'+CONVERT(varchar,t.КодДокументаДоговора),  t.КодДокументаПриложения, '#'+CONVERT(varchar,t.КодДокументаПриложения),
	t.КодСкладаДо, '#'+CONVERT(varchar,t.КодСкладаДо), t.КодСкладаПосле,  '#'+CONVERT(varchar,t.КодСкладаПосле),
	t.Примечание <%summColumns%>
FROM vwТранзакции t (nolock)
{0}

IF @@ROWCOUNT>10000
BEGIN
	DROP TABLE #Tbl
	RAISERROR('Количество найденных записей больше 10000. Уточните запрос!',12,1)
	RETURN
END
--Лица--------------------------------------

CREATE TABLE #Справочники (Код int, Кличка nvarchar(500))
INSERT #Справочники
SELECT КодЛица, Кличка FROM Справочники.dbo.vwЛица (nolock) WHERE КодЛица IN (SELECT КодОтправителя FROM #Tbl UNION SELECT КодПолучателя FROM #Tbl)

UPDATE #Tbl SET Отправитель=#Справочники.Кличка FROM #Tbl X INNER JOIN #Справочники ON X.КодОтправителя= #Справочники.Код
UPDATE #Tbl SET Получатель=#Справочники.Кличка FROM #Tbl X INNER JOIN #Справочники ON X.КодПолучателя= #Справочники.Код


--Бизнес проекты----------------------------
UPDATE #Tbl SET Проект=ISNULL('Кп.' + БизнесПроект + ' <br> ','Кп. <...> <br> '), КредитПроект=ISNULL(БизнесПроект,'<...>')
FROM #Tbl X INNER JOIN  Справочники.dbo.vwБизнесПроекты Проекты ON X.КодБизнесПроектаДо = Проекты.КодБизнесПроекта
WHERE X.КодБизнесПроектаДо IS NOT NULL


UPDATE #Tbl SET Проект=Проект + ISNULL('Дп.' + БизнесПроект,'Дп. <...>'), ДебетПроект=ISNULL(БизнесПроект,'<...>')
FROM #Tbl X INNER JOIN  Справочники.dbo.vwБизнесПроекты Проекты ON X.КодБизнесПроектаПосле = Проекты.КодБизнесПроекта
WHERE X.КодБизнесПроектаПосле IS NOT NULL

--Склады-------------------------------------
DELETE #Справочники INSERT #Справочники
SELECT КодСклада, Склад FROM Справочники.dbo.vwСклады (nolock)
WHERE КодСклада IN (SELECT КодСкладаДО FROM #Tbl WHERE КодСкладаДО IS NOT NULL UNION SELECT КодСкладаПосле FROM #Tbl WHERE КодСкладаПосле IS NOT NULL)

UPDATE #Tbl SET СкладДО = #Справочники.Кличка FROM #Tbl INNER JOIN  #Справочники ON #Tbl.КодСкладаДО = #Справочники.Код
UPDATE #Tbl SET СкладПосле = #Справочники.Кличка FROM #Tbl INNER JOIN  #Справочники ON #Tbl.КодСкладаПосле = #Справочники.Код

--Единица измерения
DELETE #Справочники INSERT #Справочники
SELECT Ресурсы.КодРесурса, ЕИ.ЕдиницаРус
FROM Справочники.dbo.Ресурсы Ресурсы (nolock)
	INNER JOIN Справочники.dbo.ЕдиницыИзмерения ЕИ ON Ресурсы.КодЕдиницыИзмерения = ЕИ.КодЕдиницыИзмерения
WHERE Ресурсы.КодРесурса IN (SELECT DISTINCT КодЕдиницы FROM #Tbl WHERE КодЕдиницы IS NOT NULL)

UPDATE #Tbl SET Единица=#Справочники.Кличка FROM #Tbl INNER JOIN  #Справочники ON #Tbl.КодЕдиницы = #Справочники.Код

--Документы-----------------------------------
UPDATE #Tbl SET КодТипаДокументаПодтверждения = Документы.КодТипаДокумента, НомерДокумента = Документы.НомерДокумента, ДокументПодтверждения = ' № ' + Документы.НомерДокумента + ' от ' + CONVERT(varchar,Документы.ДатаДокумента,104)
FROM #Tbl X
	INNER JOIN  dbo.vwДокументы Документы (nolock) ON X.КодДокументаПодтверждения = Документы.КодДокумента
WHERE X.КодДокументаПодтверждения IS NOT NULL


UPDATE #Tbl SET КодТипаДокументаОснования = Документы.КодТипаДокумента, ДокументОснования =  ' № ' + Документы.НомерДокумента + ' от ' + CONVERT(varchar,Документы.ДатаДокумента,104)
FROM #Tbl X
	INNER JOIN  dbo.vwДокументы Документы (nolock) ON X.Документ = Документы.КодДокумента
WHERE X.Документ IS NOT NULL


UPDATE #Tbl SET КодТипаДокументаДоговора = Документы.КодТипаДокумента, ДокументДоговора = ' № ' + Документы.НомерДокумента + ' от ' + CONVERT(varchar,Документы.ДатаДокумента,104)
FROM #Tbl X
	INNER JOIN  dbo.vwДокументы Документы (nolock) ON X.КодДокументаДоговора = Документы.КодДокумента
WHERE X.КодДокументаДоговора IS NOT NULL


UPDATE #Tbl SET КодТипаДокументаОснования = Документы.КодТипаДокумента, ДокументПриложения = ' № ' + Документы.НомерДокумента + ' от ' + CONVERT(varchar,Документы.ДатаДокумента,104)
FROM #Tbl X
	INNER JOIN  dbo.vwДокументы Документы (nolock) ON X.КодДокументаПриложения = Документы.КодДокумента
WHERE X.КодДокументаПриложения IS NOT NULL

--Типы документов----------------------------------------------
UPDATE #Tbl SET ДокументПодтверждения= ТипДокумента + ДокументПодтверждения
FROM #Tbl X INNER JOIN  dbo.ТипыДокументов ON X.КодТипаДокументаПодтверждения=ТипыДокументов.КодТипаДокумента
WHERE X.КодТипаДокументаПодтверждения IS NOT NULL

UPDATE #Tbl SET ДокументОснования= ТипДокумента + ДокументОснования
FROM #Tbl X INNER JOIN  dbo.ТипыДокументов ON X.КодТипаДокументаОснования=ТипыДокументов.КодТипаДокумента
WHERE X.КодТипаДокументаОснования IS NOT NULL

UPDATE #Tbl SET ДокументДоговора= ТипДокумента + ДокументДоговора
FROM #Tbl X INNER JOIN  dbo.ТипыДокументов ON X.КодТипаДокументаДоговора=ТипыДокументов.КодТипаДокумента
WHERE X.КодТипаДокументаДоговора IS NOT NULL

UPDATE #Tbl SET ДокументПриложения= ТипДокумента + ДокументПодтверждения
FROM #Tbl  INNER JOIN  dbo.ТипыДокументов ON #Tbl.КодТипаДокументаПриложения=ТипыДокументов.КодТипаДокумента
WHERE #Tbl.КодТипаДокументаПриложения IS NOT NULL


SELECT * FROM #Tbl

DROP TABLE #Tbl
DROP TABLE #Справочники
",cn);

				doGroup(ref cm);
				//string wCondition =  makeFilter();
				//if (wCondition.Length>0) wCondition  = " WHERE " + wCondition;
				string whereCondition=makeFilter();
				cm.CommandText = String.Format(cm.CommandText,whereCondition);

				if (summColumns !="")
				{
					cm.CommandText = cm.CommandText.Replace("<%summColumns%>",", t."+summColumns.Split(',')[0]+ (summColumns.Split(',').Length>1?", t."+summColumns.Split(',')[1]:""));
					cm.CommandText = cm.CommandText.Replace("<%insSummColumns%>",", "+summColumns.Split(',')[0]+ (summColumns.Split(',').Length>1?", "+summColumns.Split(',')[1]:""));
				}
				else
				{
					cm.CommandText = cm.CommandText.Replace("<%summColumns%>","");
					cm.CommandText = cm.CommandText.Replace("<%insSummColumns%>","");
				}

				SqlDataAdapter da = new SqlDataAdapter(cm);
				da.Fill(ds);
			}
			catch(Exception ex)
			{
				Kesco.Lib.Log.Logger.WriteEx( new DetailedException( ex.Message, ex, cm ) );
			}
			finally
			{
				cn.Close();
			}

			try
			{
				if (ds==null||ds.Tables==null||ds.Tables.Count==0)
					Kesco.Web.jScripts.Alert(this,"Невозможно отобразить найденные данные. Возможно сервер перегружен. Попробуйте позже или уточните критерии отбора.");
				if (summColumns.Length !=0)
				{
					DataView dv1 =new DataView(ds.Tables[0],"","Единица", DataViewRowState.CurrentRows);
					string cCurrency = "";
					if (dv1.Count >0 ) cCurrency = dv1[0]["Единица"].ToString();
					decimal ss = 0;
					for(int i=0;i<dv1.Count;i++)
					{
						if (cCurrency != dv1[i]["Единица"].ToString())
						{
							summCurrencyString += " " + ss.ToString("N") + System.Web.HttpUtility.HtmlEncode(cCurrency);
							cCurrency = dv1[i]["Единица"].ToString();
							ss = 0;
						}
						ss += (decimal)dv1[i]["Сумма"];

						if(i==dv1.Count-1) summCurrencyString += " " + ss.ToString("N") + System.Web.HttpUtility.HtmlEncode(cCurrency);
					}
				}

				DataView dv =new DataView(ds.Tables[0]);
				dv.Sort = sortValue;
				if (dv.Count ==0)
				{
					if (groupValue == "") dg.Visible = false;
					return;
				}
				else
					dg.Visible = true;

				divEmpty.Visible = false;

				rows = dv.Count;

				dg.PageSize = rowCount;
				dg.DataSource=dv;
				dg.CurrentPageIndex = cpi;
				dg.DataBind();
			}
			catch(Exception ex)
			{
				Kesco.Lib.Log.Logger.WriteEx( ex );
			}
		}


		private void setColumns()
		{
			if (groupValue != "") dg.Columns[0].Visible = false;

			XmlElement config = (XmlElement)System.Configuration.ConfigurationSettings.GetConfig("transactionSearch/paySearch");

			string[] ids = Request.QueryString["TransactionColumns"].Split(',');

			for(int i=0;i<ids.Length;i++)
			{
				XmlNode n = config.SelectSingleNode("column[@id='"+ids[i]+"']");
				if (n == null) continue;

				if (int.Parse(n.Attributes["type"].Value)==0)
					dg.Columns.Add(groupColumn(n));
				else if (int.Parse(n.Attributes["type"].Value)==1)
				{

					if (n.Attributes["name"].Value.ToLower() == "сумма" || n.Attributes["name"].Value.ToLower() == "суммаруб")
						summColumns += summColumns.Length == 0?n.Attributes["name"].Value.ToLower():","+n.Attributes["name"].Value.ToLower();
					//if (n.Attributes["name"].Value == "сумма")
					//{
					//	if (Request.QueryString["КодВалюты"] != null && Request.QueryString["КодВалюты"] != "183")
					//		dg.Columns.Add(summColumn(n));
					//}
					//else
					dg.Columns.Add(summColumn(n));
				}
				else if (int.Parse(n.Attributes["type"].Value)==2)
					dg.Columns.Add(textColumn(n));

			}

		}


		#region Изменение вида ДАТАГРИДА


		private void doGroup(ref SqlCommand cmd)
		{
			if (groupValue.Length ==0) return ;
			string sString = "";
			string jString = "";
			string[] columnNames = groupValue.Split(';');

			for(int k=0;k<columnNames.Length;k++)
			{
				if (sString.Length ==0)
					sString = columnNames[k];
				else
					sString += ", " + columnNames[k];

				jString += " AND t." + columnNames[k] +"=gr."+ columnNames[k];
			}

			if (summColumns !="")
				cm.CommandText = cm.CommandText.Replace("<%summColumns%>",", gr."+summColumns.Split(',')[0]+ (summColumns.Split(',').Length>1?", gr."+summColumns.Split(',')[1]:""));
			else
				cm.CommandText = cm.CommandText.Replace("<%summColumns%>","");


			string aggregate = "";
			for(int i=0;i<summColumns.Split(',').Length;i++)
			{
				aggregate += ", SUM(" + summColumns.Split(',')[i] + ") as " + summColumns.Split(',')[i];
				if (summColumns.Split(',')[i].ToLower() == "сумма")
					sString += sString.Length ==0?"КодВалюты":", КодВалюты"; //добавляем группировку по валюте чтобы нескладывать разные валюты если выводится колонка сумма

			}


			cmd.CommandText = String.Format(cmd.CommandText,"INNER JOIN (SELECT MAX(КодТранзакции) as КодТранзакции " +aggregate+ ", "+sString+" FROM vwТранзакции t (nolock) " +makeFilter()+ " GROUP BY " + sString +@") gr ON "+
				" t.КодТранзакции = gr.КодТранзакции " + jString + " {0}");
			//cmd.CommandText. += "INNER JOIN (SELECT MAX(КодТранзакции) as КодТранзакции " +aggregate+ ", "+sString+" FROM vwТранзакции t WHERE " +makeFilter()+ " GROUP BY " + sString +@") gr ON "+
			//			" t.КодТранзакции = gr.КодТранзакции " + jString;
		}


		private void dg_SortCommand(object source, System.Web.UI.WebControls.DataGridSortCommandEventArgs e)
		{
			sortValue =  e.SortExpression;

			if (Session["sort"] != null)
				Session["sort"] = sortValue;
			else
				Session.Add("sort",sortValue);

			loadDG();
		}

		private void dg_SortCommand(string sortString)
		{
			sortValue =  sortString;

			if (Session["sort"] != null)
				Session["sort"] = sortValue;
			else
				Session.Add("sort",sortValue);

			loadDG();
		}


		public string groupValue
		{
			get
			{
				return _group;
			}
			set
			{
				Match m = Regex.Match(_group,"(^|;)("+value+")($|;)", RegexOptions.IgnoreCase);
				if (m.Success)
				{
					if (m.Groups[1].Value == m.Groups[3].Value)
						_group = _group.Replace(m.Groups[2].Value+m.Groups[3].Value,"");
					else if (m.Groups[1].Value == ";")
						_group = _group.Replace(m.Groups[1].Value+m.Groups[2].Value,"");
					else if (m.Groups[3].Value == ";")
						_group = _group.Replace(m.Groups[2].Value+m.Groups[3].Value,"");
				}
				else
				{
					if (_group.Length ==0)
						_group = value;
					else
						_group +=";"+value;
				}
			}
		}


		public string sortValue
		{
			get
			{
				return _sortValue;
			}
			set
			{
				string[] _str = _sortValue.Split(',');

				_sortValue = "";
				for(int i=0;i<_str.Length;i++)
				{

					if (i==0 && value == _str[i])
						_str[i] += " DESC";
					else if (i==0 && value +" DESC" == _str[i])
						_str[i] = value;
					else if (i!=0 &&  (value == _str[i] || value +" DESC"== _str[i]))
					{
						_sortValue = value+","+_sortValue;
						continue;
					}

					if (_sortValue.Length == 0)
						_sortValue += _str[i];
					else
						_sortValue += ","+_str[i];

				}

				if (!Regex.IsMatch(_sortValue,"(?:,|^)" +value+"(?:,| DESC|$)",RegexOptions.IgnoreCase))
					_sortValue = value+","+_sortValue;
			}
		}


		private void dg_PageIndexChanged(object source, System.Web.UI.WebControls.DataGridPageChangedEventArgs e)
		{
			cpi = e.NewPageIndex;
			loadDG();

		}

		#endregion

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
			this.dg.PageIndexChanged += new System.Web.UI.WebControls.DataGridPageChangedEventHandler(this.dg_PageIndexChanged);

		}
		#endregion


		# region Создание Колонок Шаблона


		private TemplateColumn groupColumn(XmlNode n)
		{
			TemplateColumn tc = new TemplateColumn();
			tc.HeaderTemplate = new GroupingHeaderTemplate(n.Attributes["name"].Value, n.Attributes["caption"].Value, n.Attributes["sortName"].Value, n.Attributes["caption"].Value, int.Parse(n.Attributes["id"].Value));
			tc.ItemTemplate = new ItemTemplate(n.Attributes["sortName"].Value,n.Attributes["name"].Value,ds);
			return tc;
		}

		private TemplateColumn groupColumn(DataRowView drv)
		{
			TemplateColumn tc = new TemplateColumn();
			tc.HeaderTemplate = new GroupingHeaderTemplate(drv["ИмяКолонки"].ToString(), drv["Подпись чекбокса"].ToString(), drv["ИмяСортировки"].ToString(), drv["ИмяПодписи"].ToString(), (int)drv[0]);
			tc.ItemTemplate = new ItemTemplate(drv["ИмяСортировки"].ToString(),drv["ИмяКолонки"].ToString(),ds);
			return tc;
		}

		private TemplateColumn textColumn(XmlNode n)
		{
			TemplateColumn tc = new TemplateColumn();
			tc.HeaderTemplate = new summHeaderTemplate(n.Attributes["sortName"].Value, n.Attributes["caption"].Value,int.Parse(n.Attributes["id"].Value));
			tc.ItemTemplate = new ItemTemplate(n.Attributes["sortName"].Value,ds);
			return tc;
		}


		private TemplateColumn textColumn(DataRowView drv)
		{
			TemplateColumn tc = new TemplateColumn();
			tc.HeaderTemplate = new summHeaderTemplate(drv["ИмяСортировки"].ToString(), drv["ИмяПодписи"].ToString(),(int)drv[0]);
			tc.ItemTemplate = new ItemTemplate(drv["ИмяСортировки"].ToString(),ds);
			return tc;
		}

		private TemplateColumn summColumn(XmlNode n)
		{
			TemplateColumn tc = new TemplateColumn();
			tc.HeaderTemplate = new summHeaderTemplate(n.Attributes["sortName"].Value, n.Attributes["caption"].Value,int.Parse(n.Attributes["id"].Value));
			tc.ItemTemplate = new ItemTemplate(n.Attributes["sortName"].Value,true,ds);
			tc.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
			return tc;
		}

		protected void dg_SelectedIndexChanged(object sender, System.EventArgs e)
		{

		}


		private TemplateColumn summColumn(DataRowView drv)
		{
			TemplateColumn tc = new TemplateColumn();
			tc.HeaderTemplate = new summHeaderTemplate(drv["ИмяСортировки"].ToString(), drv["ИмяПодписи"].ToString(),(int)drv[0]);
			tc.ItemTemplate = new ItemTemplate(drv["ИмяСортировки"].ToString(),true,ds);
			tc.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
			return tc;
		}

		#endregion

	}

	public class GroupingHeaderTemplate : ITemplate
	{
		private string _cbID, _cbTitle, _columnName, _headerText;
		private int _columnID =0;
		public void InstantiateIn(Control container)
		{
			((WebControl)container).Attributes.Add("ondragstart","fnSetInfo1(this)");
			((WebControl)container).Attributes.Add("ondragover","fnCancelDefault1()");
			((WebControl)container).Attributes.Add("ondrop","fnGetInfo1(this)");
			((WebControl)container).Attributes.Add("onmousedown","javascript:if (event.srcElement.tagName == 'TD') event.srcElement.dragDrop();");
			if (_columnID != 0) ((WebControl)container).Attributes.Add("columnID",_columnID.ToString());
			container.Controls.Add(new LiteralControl("<input id='"+_cbID+"' type='checkbox' onclick='_doGroup()' title='"+_cbTitle+"'><a href=\"javascript:_doSort('"+_columnName+"')\">"+_headerText+"</a>"));
		}

		public GroupingHeaderTemplate(string cbID, string cbTitle, string columnName)
		{
			_cbID = cbID;
			_cbTitle = cbTitle;
			_columnName = columnName;
			_headerText = columnName;
		}


		public GroupingHeaderTemplate(string cbID, string cbTitle, string columnName, string headerText, int columnID)
		{
			_cbID = cbID;
			_cbTitle = cbTitle;
			_columnName = columnName;
			_headerText = headerText;
			_columnID = columnID;
		}

	}

	public class summHeaderTemplate : ITemplate
	{
		private string _columnName, _headerText;
		private int _columnID =0;
		public void InstantiateIn(Control container)
		{

			((WebControl)container).Attributes.Add("ondragstart","fnSetInfo1()");
			((WebControl)container).Attributes.Add("ondragover","fnCancelDefault1()");
			((WebControl)container).Attributes.Add("ondrop","fnGetInfo1()");
			((WebControl)container).Attributes.Add("onmousedown","javascript:if (event.srcElement.tagName == 'TD') event.srcElement.dragDrop();");
			if (_columnID != 0) ((WebControl)container).Attributes.Add("columnID",_columnID.ToString());
			container.Controls.Add(new LiteralControl("<a href=\"javascript:_doSort('"+_columnName+"')\">"+_headerText+"</a>"));
		}

		public summHeaderTemplate(string columnName)
		{
			_columnName = columnName;
			_headerText = columnName;
		}

		public summHeaderTemplate(string columnName, string headerText,  int columnID)
		{
			_columnName = columnName;
			_headerText = headerText;
			_columnID = columnID;
		}
	}

	public class ItemTemplate : ITemplate
	{
		private string _columnName, _groupName;
		private bool _summColumn = false;
		private DataSet _ds;
		public void InstantiateIn(Control container)
		{
			Regex r= new Regex("(?:^|;)"+_groupName+"(?:;|$)",RegexOptions.IgnoreCase);

			//if (dgSearch._group == "" || r.IsMatch(dgSearch._group) || _summColumn)
			if (System.Web.HttpContext.Current.Session["group"] == null || System.Web.HttpContext.Current.Session["group"].Equals("") || r.IsMatch(System.Web.HttpContext.Current.Session["group"].ToString()) || _summColumn)
				container.DataBinding += new EventHandler(this.BindLabel);

		}

		private void BindLabel(Object sender, EventArgs e)
		{
			string textValue = "";
			DataGridItem container = (DataGridItem) ((WebControl)sender).NamingContainer;


			if(((DataRowView)container.DataItem)[_columnName].GetType().Equals(typeof(DateTime)))
				textValue = ((DateTime)((DataRowView)container.DataItem)[_columnName]).ToString("dd.MM.yyyy");
			else if(((DataRowView)container.DataItem)[_columnName].GetType().Equals(typeof(Decimal)))
				if (_columnName == "сумма" && ((DataRowView)container.DataItem)["единица"] != null)
					textValue = "<nobr>" + ((Decimal)((DataRowView)container.DataItem)[_columnName]).ToString("N") +
						 System.Web.HttpUtility.HtmlEncode(((DataRowView)container.DataItem)["единица"].ToString()) + "</nobr>";
				else
					textValue = ((Decimal)((DataRowView)container.DataItem)[_columnName]).ToString("N");
			else if (_columnName == "Документ")
			{
				if (_ds != null && _ds.Tables.Count==3)
				{
					textValue = getNameДокументОснование(container) + "qq"  + getNameДокументПодтверждение(container) + "qq" + getNameДокументДоговор(container) + "qq" + getNameДокументПриложение(container);
					textValue = Regex.Replace(textValue,"q{2,}","q");
					textValue = textValue.Replace("q","<BR>");
				}
			}
			else
				textValue = ((DataRowView)container.DataItem)[_columnName].ToString();

			((TableCell)sender).Text = textValue;

		}

		private string getDocumentName(string columnName, DataGridItem container)
		{

			if (((DataRowView)container.DataItem)[columnName].GetType().Equals(typeof(DBNull))) return "";
			string _docName = "";
			DataRow[] dr = null;
			dr= _ds.Tables[1].Select("КодДокумента="+((DataRowView)container.DataItem)[columnName].ToString());
			if (dr.Length ==0) return columnName +" #"+((DataRowView)container.DataItem)[columnName].ToString();
			if (dr.Length >1) throw new Exception("Неоднозначный документ №" +((DataRowView)container.DataItem)[columnName].ToString());
			_docName = " №" + dr[0]["НомерДокумента"].ToString() + (dr[0]["ДатаДокумента"] == DBNull.Value?"":" от " + ((DateTime)dr[0]["ДатаДокумента"]).ToString("dd.MM.yyyy"));
			dr = _ds.Tables[2].Select("КодТипаДокумента="+dr[0]["КодТипаДокумента"]);
			_docName = dr[0]["ТипДокумента"].ToString() +_docName;
			return _docName;
		}

		private string getNameДокументОснование(DataGridItem container)
		{
			return getDocumentName("Документ",container);
		}

		//		private string getNameДокументЗаявка(DataGridItem container)
		//		{
		//			return getDocumentName("КодДокументаЗаявки",container);
		//		}

		private string getNameДокументПодтверждение(DataGridItem container)
		{
			return getDocumentName("КодДокументаПодтверждения",container);
		}

		private string getNameДокументДоговор(DataGridItem container)
		{
			return getDocumentName("КодДокументаДоговора",container);
		}

		private string getNameДокументПриложение(DataGridItem container)
		{
			return getDocumentName("КодДокументаПриложения",container);
		}

		public ItemTemplate(string columnName, DataSet ds)
		{
			_columnName = columnName;
			_groupName = "";
			_ds=ds;
		}

		public ItemTemplate(string columnName, string groupName, DataSet ds)
		{
			_columnName = columnName;
			_groupName = groupName;
			_ds=ds;
		}

		public ItemTemplate(string columnName, bool isSummColumn, DataSet ds)
		{
			_columnName = columnName;
			_groupName = "";
			_summColumn = isSummColumn;
			_ds=ds;
		}
	}
}
