using System;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using Kesco;
using Kesco.Lib.Web.DataObjectModel.Business.V2;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Dogovora;
using Kesco.Lib.Log;
using transactions.report;
using Doc = Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc;
using DocType = Kesco.Lib.Web.DocTypes.DocType;
using Person = Kesco.Lib.Web.DataObjectModel.Business.V2.Person;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace transactions
{
	public class Sverka
	{
		private V3.Page page = null;

		/// <summary>
		/// Процедура управления интерфейсом пользователя для поиска идентичных актов сверки
		/// </summary>
		/// <param name="dialogResult">callback result от формы SverkaConfirm.aspx</param>
		/// <param name="col">Коллекция свойств документа типа акт сверки</param>
		public void Sverka_CheckBeforeSave( string dialogResult, NameValueCollection col )
		{
			if(dialogResult==null)
			{
				if (col==null)
				{
					page.V3CS_Alert("Ошибка передачи коллекции параметров!");

					Kesco.Lib.Log.Logger.WriteEx( new LogicalException( "Ошибка передачи коллекции параметров!", "", System.Reflection.Assembly.GetExecutingAssembly().GetName() ) );
					return;
				}

				int typeExist = 1;
				int canDelete = 1;
				int dublCnt = Sverka_CheckExistsDoc(col, ref typeExist, ref canDelete);
				if (dublCnt > 1) return;
				else if (dublCnt == 0)
				{
					Sverka_SaveDoc(col, true);
					return;
				}

				page.JS.Write("doSrvCmd('Sverka_CheckBeforeSave', window.showModalDialog('SverkaConfirm.aspx?docid={0}&candelete={1}&typeexist={2}',null,{3}));",
					col.Get("ID"),
					canDelete,
					typeExist,
					page.AddJSArg(new V3.DialogWindowFeatures(650, 210, true, true).ToString()));

				return;
			}
			if (dialogResult.Length==0 || dialogResult.Equals("0")) return;

			if (int.Parse(dialogResult) > 0) {Sverka_OpenDocView(dialogResult); return;}

			col = (NameValueCollection) page.Session["ParamsCol"];
			if (col.Get("ID")==null)  col.Add("ID", (-1*int.Parse(dialogResult)).ToString()) ;
			Sverka_RemoveSigns(col.Get("ID"));
			Sverka_RemoveImages(col.Get("ID"));
			Sverka_SaveDoc(col, false);
			page.Session["ParamsCol"]=null;
		}


		/// <summary>
		/// Сохранение нового и переформирование существующего акта сверки
		/// </summary>
		/// <param name="col">Коллекция свойств документа типа акт сверки</param>
		/// <param name="newDoc">Новый документ</param>
		public void Sverka_SaveDoc(NameValueCollection col, bool newDoc)
		{
			Sverka_SaveDoc(col, newDoc, true);
		}
		/// <summary>
		/// Сохранение нового и переформирование существующего акта сверки
		/// </summary>
		/// <param name="col">Коллекция свойств документа типа акт сверки</param>
		/// <param name="newDoc">Новый документ</param>
		/// <param name="openDocView">Открыть акт сверки после сохранения/переформирования в АД</param>
		public void Sverka_SaveDoc(NameValueCollection col, bool newDoc, bool openDocView)
		{
			string docid = SaveForm(col, newDoc);
			if (col.Get("ID") ==null) col.Add("ID", docid);

			string _rpt = getReportName(Kesco.Lib.Web.Config.Settings.rpt_tradeSverka);

			cRenderReport r = new cRenderReport(Kesco.Lib.Web.Config.Settings.report_srv);
			docid = r.SaveReport(_rpt, col).ToString();

			if (openDocView) Sverka_OpenDocView(docid);

		}


		/// <summary>
		/// Процедура удаления напечатанных изображений типа Акт сверки
		/// </summary>
		/// <param name="id">Код акта сверки</param>
		public void Sverka_RemoveImages(string id)
		{
			string sql = @"
SET NOCOUNT ON

DECLARE @Images TABLE(КодИзображенияДокумента int)
DECLARE @КодИзображенияДокумента int

INSERT @Images
SELECT КодИзображенияДокумента
FROM vwИзображенияДокументов И (nolock)
WHERE КодДокумента = @КодДокумента AND КодПечатнойФормы IS NOT NULL

WHILE EXISTS(SELECT * FROM @Images)
BEGIN
	SELECT TOP 1 @КодИзображенияДокумента=КодИзображенияДокумента FROM @Images
	EXEC sp_Delete_ИзображениеДокумента @КодИзображенияДокумента
	DELETE FROM @Images WHERE КодИзображенияДокумента = @КодИзображенияДокумента
END
";
			SqlCommand cm  = new SqlCommand(sql) ;
			SqlConnection cn = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document);

			cm.Parameters.Add("@КодДокумента",id);

			try
			{
				cm.Connection=cn;
				cn.Open();
				cm.ExecuteScalar();
			}
			catch(Exception ex)
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				if (cn.State.Equals(ConnectionState.Open)) cn.Close();
			}
		}


		/// <summary>
		/// Процедура удаления подписей указанного документа
		/// </summary>
		/// <param name="id">Код документа</param>
		private void Sverka_RemoveSigns(string id)
		{
			string sql=@"
SET NOCOUNT ON
DECLARE @Signs TABLE(КодПодписиДокумента int, Дата datetime, КодИзображенияДокумента int, ТипПодписи tinyint)
DECLARE @КодПодписиДокумента int

INSERT @Signs
SELECT КодПодписиДокумента, Дата, КодИзображенияДокумента, ТипПодписи
FROM ПодписиДокументов П (nolock)
WHERE КодДокумента = @КодДокумента
		AND (КодИзображенияДокумента IS NULL
				OR (КодИзображенияДокумента IS NOT NULL
						AND EXISTS(SELECT * FROM vwИзображенияДокументов И (nolock)
									WHERE И.КодИзображенияДокумента = П.КодИзображенияДокумента AND КодПечатнойФормы=1181)))
SELECT * FROM @Signs
ORDER BY ISNULL(КодИзображенияДокумента,0) ASC, ТипПодписи DESC, Дата DESC

BEGIN TRANSACTION
WHILE EXISTS(SELECT * FROM @Signs)
BEGIN
	SELECT TOP 1 @КодПодписиДокумента = КодПодписиДокумента
	FROM @Signs
	ORDER BY ISNULL(КодИзображенияДокумента,0) ASC, ТипПодписи DESC, Дата DESC

	DELETE FROM ПодписиДокументов WHERE КодПодписиДокумента = @КодПодписиДокумента
	IF @@ERROR <> 0
	BEGIN
		RAISERROR('Ошибка удаления подписи #%i',12,1,@КодПодписиДокумента)
		ROLLBACK TRANSACTION GOTO Err
	END
	DELETE FROM @Signs WHERE КодПодписиДокумента = @КодПодписиДокумента
END
COMMIT TRANSACTION
Err:
";
			SqlCommand cm  = new SqlCommand(sql) ;
			SqlConnection cn = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document);

			cm.Parameters.Add("@КодДокумента",id);

			try
			{
				cm.Connection=cn;
				cn.Open();
				cm.ExecuteScalar();
			}
			catch(Exception ex)
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}
			finally
			{
				if (cn.State.Equals(ConnectionState.Open)) cn.Close();
			}
		}


		/// <summary>
		/// Процедура открытия указанного документа в АД
		/// !!! необходимо передалеть на использование общей процедуры из V3.DocPage!!!
		/// </summary>
		/// <param name="id">Код документа</param>
		private void Sverka_OpenDocView(string id)
		{
			page.JS.Write("docView_show({0});", id);
		}


		/// <summary>
		/// Процедура поиска идентичных документов типа Акт сверки
		/// </summary>
		/// <param name="col">Коллекция свойств документа типа акт сверки</param>
		/// <param name="typeExist">Тип найденного документа:
		/// 0-не найдено;
		/// 1-найден и не подписан;
		/// 2-найден и подписан</param>
		/// 3-найден и подписан завершающей подписью
		/// <param name="canDelete">Возможно ли переформирование: 0-нет; 1-да</param>
		/// <returns></returns>
		private int  Sverka_CheckExistsDoc(NameValueCollection col, ref int typeExist, ref int canDelete)
		{
			string sql=@"
SELECT КодДокумента
FROM vwДокументыДокументыДанные Д (nolock)
WHERE КодТипаДокумента = {0} AND ДатаДокумента ='{1}'
		AND КодЛица1 = {2} AND КодЛица2 = {3}
		AND Дата2 = '{4}' AND Дата3 = '{1}'
";
			sql = string.Format(sql, Kesco.Lib.Web.DocTypes.DocType._AktSverki, Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Parse(col.Get("DateTo"))),
				col.Get("Person1"), col.Get("Person2"), Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Parse(col.Get("DateFrom"))));

			string d=!col.Get("Dogovor").Equals("0") ? col.Get("Dogovor") : "";
			if (d.Length > 0)
				sql += string.Format(@"
AND _КодДокумента IN (SELECT КодДокументаВытекающего FROM vwСвязиДокументов (nolock) WHERE КодДокументаОснования={0})", d);

			d=!col.Get("Pril").Equals("0") ? col.Get("Pril") : "";
			if (d.Length > 0)
				sql += string.Format(@"
AND _КодДокумента IN (SELECT КодДокументаВытекающего FROM vwСвязиДокументов (nolock) WHERE КодДокументаОснования={0})", d);

			SqlDataAdapter da = null;
			DataTable dt = new DataTable() ;
			StringCollection dubl = new StringCollection();
			try
			{
				da = new SqlDataAdapter(sql,Kesco.Lib.Web.Config.Settings.DS_document);
				da.Fill(dt);
				for(int i=0; i < dt.Rows.Count; i++)
					dubl.Add(dt.Rows[i][0].ToString());

				if (dubl.Count > 1)
				{
					string errMsg = string.Format("Найдено несколько[{0}] существующих за данный период Актов сверки[{1}]!\nСохранение нового Акта сверки невозможно!", dubl.Count, Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(dubl));
					throw new Exception(errMsg);
				}
				else if (dubl.Count == 1)
				{
					col.Add("ID",dubl[0]);
					dt = SverkaSigns(Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(dubl));
					if (dt.Rows.Count == 0) typeExist = 1;
					else
					{
						page.JS.Write("alert('За данный период уже существует подписанный акт сверки.\\nДля переформирования данного акта сверки необходимо \\nудалить все подписи!');") ;
						Sverka_OpenDocView(dubl[0]);
						return 2;
					}
				}
			}
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, da.SelectCommand );
			}

			return dubl.Count;
		}


		/// <summary>
		/// Получение подписей документа типа акт сверки и его напечатанных изображений
		/// </summary>
		/// <param name="_ids">Коды документов</param>
		/// <returns>Возвращает таблицу подписей указанного документа</returns>
		public DataTable SverkaSigns(string _ids)
		{
			SqlDataAdapter da = null;
			DataTable dt = new DataTable("Signs") ;

			string sql = @"
SELECT * FROM ПодписиДокументов П (nolock)
WHERE (КодДокумента IN({0}) AND КодИзображенияДокумента IS NULL)
	OR (КодДокумента IN({0}) AND КодИзображенияДокумента IN (SELECT КодИзображенияДокумента
														FROM vwИзображенияДокументов И (nolock)
														WHERE И.КодДокумента = П.КодДокумента AND КодПечатнойФормы = 1181))";
			sql = string.Format(sql, _ids);
			da=new SqlDataAdapter(sql, Kesco.Lib.Web.Config.Settings.DS_document);
			da.Fill(dt);

			return dt;
		}

		public string SaveForm(NameValueCollection col, bool newDoc)
		{
			SqlCommand cm = new SqlCommand("sp_АктСверкиПоДоговору", new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document));
			cm.CommandType = CommandType.StoredProcedure;
			cm.Parameters.Add("@Person1", col.Get("Person1"));
			cm.Parameters.Add("@Person2", col.Get("Person2"));

			cm.Parameters.Add("@Dogovor", col.Get("Dogovor"));
			cm.Parameters.Add("@Pril", col.Get("Pril"));

			cm.Parameters.Add("@DateTo", DateTime.Parse(col.Get("DateFrom")));

			string curr = "183";

			if (col.Get("Dogovor") != "0")
			{
				Dogovor d = new Dogovor(col.Get("Dogovor"));
				curr = d._Valyuta;
			}

			cm.Parameters.Add("@Currency", curr);

			cm.Connection.Open();

			Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS.AktSverki a = new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.AKTS.AktSverki(newDoc?"-1":(col.Get("ID")==null?"-1":col.Get("ID")));
			try
			{
				SqlDataReader dr = null;

				SqlCommand cc = new SqlCommand("SELECT DISTINCT ГруппаАктаСверки FROM ТипыТранзакций", new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document));
				cc.Connection.Open();
				SqlDataReader r = cc.ExecuteReader();
				decimal saldoDO = 0;
				decimal saldoPosle = 0;
				cm.Parameters.Add("@Group", 0);
				while (r.Read())
				{
					cm.Parameters["@DateTo"].Value = DateTime.Parse(col.Get("DateFrom"));
					cm.Parameters["@Group"].Value = r[0].ToString();
					dr = cm.ExecuteReader();

					if (dr.Read()) saldoDO += (!dr.IsDBNull(0) ? dr.GetDecimal(0) : 0) - (!dr.IsDBNull(1) ? dr.GetDecimal(1) : 0);

					dr.Close();

					cm.Parameters["@DateTo"].Value = DateTime.Parse(col.Get("DateTo")).AddDays(1);
					dr = cm.ExecuteReader();
					if (dr.Read()) saldoPosle += (!dr.IsDBNull(0) ? dr.GetDecimal(0) : 0) - (!dr.IsDBNull(1) ? dr.GetDecimal(1) : 0);
					dr.Close();
				}
				r.Close();
				cc.Connection.Close();
				cm.Connection.Close();
				a._Date = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Parse(col.Get("DateTo")));

				a._Person1 = col.Get("Person1");
				a._Person2 = col.Get("Person2");
				a._Dogovor = !col.Get("Dogovor").Equals("0") ? col.Get("Dogovor") : "";
				a._Prilozhenie = !col.Get("Pril").Equals("0") ? col.Get("Pril") : "";
				a._PeriodS = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Parse(col.Get("DateFrom")));
				a._PeriodPo = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(DateTime.Parse(col.Get("DateTo")));
				a._SaldoIN = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(saldoDO, 0);
				a._SaldoOut = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(saldoPosle, 0);

				a._Person1Sign1Text = col.Get("Person1Sign1");
				a._Person1Sign2Text = col.Get("Person1Sign2");
				a._Person2Sign1Text = col.Get("Person2Sign1");
				a._Person2Sign2Text = col.Get("Person2Sign2");

				a._Person1Sign1Post = col.Get("Person1Sign1Post");
				a._Person1Sign2Post = col.Get("Person1Sign2Post");
				a._Person2Sign1Post = col.Get("Person2Sign1Post");
				a._Person2Sign2Post = col.Get("Person2Sign2Post");

				if (a._Dogovor.Length > 0)
					a._Description = "по " + a.Dogovor.FullName;
				a.Save();
			}
			catch (Exception ex)
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, cm );
			}

			return a._ID;
		}


		/// <summary>
		/// Функция разбора строки пути отчета Reporting Service
		/// </summary>
		/// <param name="reportPath">Полный путь</param>
		/// <returns>путь к отчету Reporting Service</returns>
		private string getReportName(string reportPath)
		{
			string _rpt = "";
			Match m = Regex.Match(reportPath, @"\?([^&]+)&");
			if (m.Success)
				_rpt = m.Groups[1].Value;
			return _rpt;
		}


		/// <summary>
		/// Получение свойств документа типа акт сверки
		/// </summary>
		/// <param name="col">Коллекция свойств(полей документа)</param>
		/// <param name="_dogovor">Код договора</param></param>
		/// <param name="_pril">Код приложения</param>
		/// <param name="_person1">Код лица 1</param>
		/// <param name="_person2">Код лица 2</param>
		/// <param name="_person1Sign1">Код первого подписанта первого лица</param>
		/// <param name="_person1Sign2">Код второго подписаниа первого лица</param>
		/// <param name="_person1Sign1Text">ФИО первого подписанта первого лица</param>
		/// <param name="_person1Sign2Text">ФИО второго подписанта первого лица</param>
		/// <param name="_person1Sign1Post">Должность первого подписанта первого лица</param>
		/// <param name="_person1Sign2Post">Должность второго подписанта первого лица</param>
		/// <param name="_person2Sign1">Код первого подписанта второго лица</param>
		/// <param name="_person2Sign2">Код второго подписанта второго лица</param>
		/// <param name="_person2Sign1Text">ФИО первого подписанта второго лица</param>
		/// <param name="_person2Sign2Text">ФИО второго подписанта второго лица</param>
		/// <param name="_person2Sign1Post">Должность первого подписанта второго лица</param>
		/// <param name="_person2Sign2Post">Должность второго подписанта второго лица</param>
		/// <param name="_dateFrom">Дата начала периода формирования акта сверки</param>
		/// <param name="_dateTo">Дата окончания периода формирования акта сверки(также является датой документа)</param>
		/// <param name="_currency">Код валюты</param>
		public void PrepareParameters(NameValueCollection col,
														string _dogovor, string _pril,
														string _person1, string _person2,
														string _person1Sign1, string _person1Sign2,
														string _person1Sign1Text, string _person1Sign2Text,
														string _person1Sign1Post, string _person1Sign2Post,
														string _person2Sign1, string _person2Sign2,
														string _person2Sign1Text, string _person2Sign2Text,
														string _person2Sign1Post, string _person2Sign2Post,
														string _dateFrom, string _dateTo,
														string _currency)
		{
			Doc d = null;
			Person p = null;
			Person.Card crd = null;

			#region Подписанты
			if (_person1Sign1.Length > 0) GetPersonNP_Name_Post(_person1Sign1, 1, _dateTo, _person1, _person2, col);
			else
			{
				col.Add("Person1Sign1", _person1Sign1Text);
				col.Add("Person1Sign1Post", _person1Sign1Post);
			}

			if (_person1Sign2.Length > 0) GetPersonNP_Name_Post(_person1Sign2, 2, _dateTo, _person1, _person2, col);
			else
			{
				col.Add("Person1Sign2", _person1Sign2Text);
				col.Add("Person1Sign2Post", _person1Sign2Post);
			}

			if (_person2Sign1.Length > 0) GetPersonNP_Name_Post(_person2Sign1, 3, _dateTo, _person1, _person2, col);
			else
			{
				col.Add("Person2Sign1", _person2Sign1Text);
				col.Add("Person2Sign1Post", _person2Sign1Post);
			}

			if (_person2Sign2.Length > 0) GetPersonNP_Name_Post(_person2Sign2, 4,  _dateTo, _person1, _person2, col);
			else
			{
				col.Add("Person2Sign2", _person2Sign2Text);
				col.Add("Person2Sign2Post", _person2Sign2Post);
			}
			#endregion

			#region Договор, приложение, ставка ндс

			col.Add("StavkaNDS", "18");

			if (_dogovor.Length > 0)
			{
				col.Add("Dogovor", _dogovor);

				d = new Doc(_dogovor);

				if (!d.Unavailable)
				{
					col.Add("DogovorName", d.FullName.Replace("Договор", "договору").Replace("Контракт", "контракту"));
					if (d._Type.Equals(DocType._DogovorAgent)) col.Add("Agent", "1");
					Dogovor dog = new Dogovor(_dogovor) ;
					if (dog._Positions.Length > 0)
					{
						int ss = (int) Kesco.Lib.Web.ConvertExtention.Convert.Str2Decimal(new StavkaNds(dog.Positions[0]._RateVAT)._Value)*100;
						col["StavkaNDS"] = ss.ToString();
					}
				}
				else
					col.Add("DogovorName", "неопределённому договору");
			}
			else
			{
				col.Add("Dogovor", "0");
				col.Add("DogovorName", "");
			}

			if (_pril.Length > 0)
			{
				col.Add("Pril", _pril);
				d = new Doc(_pril);
				if (!d.Unavailable)
					col.Add("PrilName", d.FullName.Replace("Приложение к договору", "приложению"));
				else
					col.Add("PrilName", "");
			}
			else
			{
				col.Add("Pril", "0");
				col.Add("PrilName", "");
			}
			#endregion

			#region Валюта!!!
			if (_currency.Length > 0)
				col.Add("Currency", _currency);
			else
				col.Add("Currency", "0");
			#endregion

			#region Лицо1
			if (_person1.Length > 0)
			{
				col.Add("Person1", _person1);

				p = new Person(_person1);
				crd = p.GetCard(_dateTo.Length > 0 ? Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_dateTo): DateTime.Today);
				if (crd != null)
					col.Add("PersonName1", crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat);
				else
					col.Add("PersonName1", p._Name);

				SqlCommand cm = new SqlCommand("SELECT АдресГород FROM vwКонтакты WHERE КодЛица=@id AND КодТипаКонтакта IN (1,10) ORDER BY КодТипаКонтакта", new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_person));
				cm.Parameters.Add("@id", _person1);
				cm.Connection.Open();
				SqlDataReader dr = cm.ExecuteReader();
				if (dr.Read())
					col.Add("Gorod", dr.GetString(0));
				dr.Close();
				cm.Connection.Close();

			}
			else
			{
				col.Add("Person1", "0");
				col.Add("PersonName1", "");
			}
			#endregion

			#region Лицо2
			if (_person2.Length > 0)
			{
				col.Add("Person2", _person2);

				StringCollection col2 = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_person2);
				if (col2.Count==1)
				{

					p = new Person(_person2);
					crd = p.GetCard(_dateTo.Length > 0 ? Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_dateTo): DateTime.Today);
					if (crd != null)
						col.Add("PersonName2", crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat );
					else
						col.Add("PersonName2", p._Name);

					if (p.NotRusResident) col["StavkaNDS"] = "0";
				}
				else
					col.Add("PersonName2","");
			}
			else
			{
				col.Add("Person2", "0");
				col.Add("PersonName2", "");
			}
			#endregion

			#region Диапазон дат

			if (_dateFrom.Length > 0)
				col.Add("DateFrom", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_dateFrom).ToString("yyyy-MM-dd"));
			else
				col.Add("DateFrom", "1980-01-01");

			if (_dateTo.Length > 0)
				col.Add("DateTo", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_dateTo).ToString("yyyy-MM-dd"));
			else
				col.Add("DateTo", "2050-01-01");

			#endregion
		}


		/// <summary>
		/// Процедура получения ФИО и должностей подписанта
		/// </summary>
		/// <param name="_id">Код физического лица</param>
		/// <param name="inx">Индекс подписанта</param>
		/// <param name="_dateTo">Дата действия карточки лица</param>
		/// <param name="_person1">Код лица 1</param>
		/// <param name="_person2">Код Лица 2</param>
		/// <param name="col">Коллекция свойств документа</param>
		private void GetPersonNP_Name_Post(string _id, int inx, string _dateTo, string _person1, string _person2, NameValueCollection col)
		{
			Person p = new Person(_id);
			if (p.Unavailable) return;

			Person.CardN crd = (Person.CardN) p.GetCard(_dateTo.Length > 0 ? Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_dateTo): DateTime.Today);
			string pName = "";
			if (crd != null)
			{
				if (inx == 1) pName = "Person1Sign1";
				else if (inx == 2) pName = "Person1Sign2";
				else if (inx == 3) pName = "Person2Sign1";
				else pName = "Person2Sign2";
			}

			col.Add(pName, crd._IofRus);

			SqlDataAdapter da = null;
			DataTable dt = new DataTable();

			try
			{
				da = new SqlDataAdapter(@"
						SELECT TOP 1 Описание
						FROM vwСвязиЛиц
						WHERE КодЛицаПотомка=@IdChild AND КодЛицаРодителя=@IdParent AND КодТипаСвязиЛиц=1 AND @Date BETWEEN От AND До
						AND Параметр=@Par", Kesco.Lib.Web.Config.Settings.DS_person);
				da.SelectCommand.Parameters.Add("@IdChild", _id);
				da.SelectCommand.Parameters.Add("@IdParent", (inx < 3) ? _person1 : _person2);
				da.SelectCommand.Parameters.Add("@Date",_dateTo.Length > 0 ? Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(_dateTo) : DateTime.Today);
				da.SelectCommand.Parameters.Add("@Par", (inx == 1 || inx == 3) ? 1 : 2);

				da.Fill(dt);

				if (inx == 1) pName = "Person1Sign1Post";
				if (inx == 2) pName = "Person1Sign2Post";
				if (inx == 3) pName = "Person2Sign1Post";
				if (inx == 4) pName = "Person2Sign2Post";

				if (dt.Rows.Count == 1)
					col.Add(pName, dt.Rows[0][0].ToString());
				else
					col.Add(pName, "");
			}
			catch (Exception ex)
			{
				throw new Kesco.Lib.Log.DetailedException( ex.Message, ex, da.SelectCommand );
			}
		}


		/// <summary>
		/// Конструктор
		/// </summary>
		/// <param name="page">Указатель на страницу, на которой будут выполняться JS-скрипты</param>
		public Sverka(V3.Page page)
		{
			this.page=page;
		}
	}
}
