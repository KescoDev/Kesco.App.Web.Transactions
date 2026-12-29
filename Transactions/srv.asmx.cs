using System;
using System.ComponentModel;
using System.Data;
using System.Web.Services;
using System.Data.SqlClient;
using Kesco.Lib.Log;


namespace transactions
{
	public class srv : System.Web.Services.WebService
	{
		public srv()
		{
			//CODEGEN: This call is required by the ASP.NET Web Services Designer
			InitializeComponent();
		}

		#region Component Designer generated code

		//Required by the Web Services Designer
		private IContainer components = null;

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
		}

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if(disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#endregion

		[WebMethod]
		public string checkDocPodtverzhdenie(int docID)
		{
			SqlCommand cm = new SqlCommand("SELECT * FROM vwТранзакции WHERE КодДокументаПодтверждения="+docID.ToString(),new SqlConnection(Global.DS_document));
			try
			{
				cm.Connection.Open();

				SqlDataReader dr =  cm.ExecuteReader();
				if (dr.HasRows) return "1";
			}
			catch( Exception ex )
			{
				string sContext = "Context:\n";
				foreach( string key in Context.Request.Headers.AllKeys )
					sContext += String.Format( "[{0}]->[{1}]\n", key, Context.Request.Headers[key] );

				throw new DetailedException( ex.Message, ex, cm, sContext );
			}
			finally
			{
				cm.Connection.Close();
			}
			return "0";
		}

		[WebMethod]
		public string renderSubDocs(string vals)
		{
			if (vals == "" || vals == null) return "";
			string _ret = "";
			SqlCommand cm = new SqlCommand("SELECT КодТипаДокумента, ТипДокумента FROM ТипыДокументов WHERE Финансовый > 0 AND КодТипаДокумента IN("+vals+") ORDER BY ТипДокумента",new SqlConnection(Global.DS_document));
			try
			{
				cm.Connection.Open();

				SqlDataReader dr =  cm.ExecuteReader();
				while(dr.Read())
					_ret += "<span id='"+dr[0].ToString()+"'><IMG onmouseover='javascript:this.style.cursor = \"hand\"' title='Удалить тип...' onclick='deleteSubType("+dr[0].ToString()+")' src='/styles/delete.gif'>"+dr[1].ToString()+"</span><br>";
			}
			catch( Exception ex )
			{
				string sContext = "Context:\n";
				foreach( string key in Context.Request.Headers.AllKeys )
					sContext += String.Format( "[{0}]->[{1}]\n", key, Context.Request.Headers[key] );

				throw new DetailedException( ex.Message, ex, cm, sContext );
			}
			finally
			{
				cm.Connection.Close();
			}
			return _ret;
		}

		[WebMethod]
		public string getTransactionTypes()
		{
			string _ret = "";
			SqlCommand cm = new SqlCommand("SELECT * FROM ТипыТранзакций",new SqlConnection(Global.DS_document));
			try
			{
				_ret += (_ret.Length==0?"":";")+"-1;<ОПЛАТЫ>";
				_ret += (_ret.Length==0?"":";")+"-2;<РЕАЛИЗАЦИИ>";
				_ret += (_ret.Length==0?"":";")+"-3;<ОПЕРАЦИИ ПО КАССЕ>";
				cm.Connection.Open();

				SqlDataReader dr =  cm.ExecuteReader();
				while(dr.Read())
					_ret += (_ret.Length==0?"":";")+dr[0].ToString()+";"+dr[1].ToString();
			}
			catch( Exception ex )
			{
				string sContext = "Context:\n";
				foreach( string key in Context.Request.Headers.AllKeys )
					sContext += String.Format( "[{0}]->[{1}]\n", key, Context.Request.Headers[key] );

				throw new DetailedException( ex.Message, ex, cm, sContext );
			}
			finally
			{
				cm.Connection.Close();
			}
			return _ret;
		}


		[WebMethod]
		public string getTransactionSubDocList()
		{
			string _ret = "";
			SqlCommand cm = new SqlCommand("SELECT КодТипаДокумента, ТипДокумента FROM ТипыДокументов WHERE Финансовый > 0 ORDER BY ТипДокумента",new SqlConnection(Global.DS_document));
			try
			{
				cm.Connection.Open();

				SqlDataReader dr =  cm.ExecuteReader();
				while(dr.Read())
					_ret += (_ret.Length==0?"":";")+dr[0].ToString()+";"+dr[1].ToString();
			}
			catch( Exception ex )
			{
				string sContext = "Context:\n";
				foreach( string key in Context.Request.Headers.AllKeys )
					sContext += String.Format( "[{0}]->[{1}]\n", key, Context.Request.Headers[key] );

				throw new DetailedException( ex.Message, ex, cm, sContext );
			}
			finally
			{
				cm.Connection.Close();
			}
			return _ret;
		}


		[WebMethod]
		public string getCurs(int valID, string date)
		{
			string _ret="1";
			if (date == "") return "1";
			SqlCommand cm = new SqlCommand();
			try
			{
				cm.Connection = new SqlConnection(Global.DS_person);
				cm.Connection.Open();
				cm.CommandText = @"
SELECT  TOP 1 ISNULL(Курс / Единиц,1) AS Курс
FROM Справочники.dbo.КурсыВалют
WHERE (КодВалюты = @ID) AND (ДатаКурса <= @Date)
ORDER BY ДатаКурса DESC";
				cm.Parameters.Add("@ID",valID);
				cm.Parameters.Add("@Date", DateTime.Parse(date));

				SqlDataReader dr = cm.ExecuteReader();
				if (dr.HasRows)
					if (dr.Read())
						_ret = dr[0].ToString();
			}
			catch( Exception ex )
			{
				string sContext = "Context:\n";
				foreach( string key in Context.Request.Headers.AllKeys )
					sContext += String.Format( "[{0}]->[{1}]\n", key, Context.Request.Headers[key] );

				throw new DetailedException( ex.Message, ex, cm, sContext );
			}
			finally
			{
				cm.Connection.Close();
			}

			return _ret.Replace(",",".");
		}


		[WebMethod]
		public int Delete(int id)
		{
			SqlCommand cm = new SqlCommand("DELETE FROM vwТранзакции WHERE КодТранзакции = @КодТранзакции");
			try
			{
				cm.Connection = new SqlConnection(Global.DS_document);
				cm.Connection.Open();
				cm.Parameters.Add("@КодТранзакции",id);
				cm.ExecuteScalar();
			}
			catch( Exception ex )
			{
				string sContext = "Context:\n";
				foreach( string key in Context.Request.Headers.AllKeys )
					sContext += String.Format( "[{0}]->[{1}]\n", key, Context.Request.Headers[key] );

				throw new DetailedException( ex.Message, ex, cm, sContext );
			}

			return id;
		}


		[WebMethod]
		public int Save(int id, string data)
		{
			DataSet ds = new DataSet();
			SqlCommand cm = new SqlCommand();
			try
			{
				cm.Connection = new SqlConnection(Global.DS_document);

				ds = new DataSet();
				System.IO.StringReader tr = new System.IO.StringReader(data);
				ds.ReadXml(tr);
				tr.Close();

				if (ds.Tables.Count == 0) return id;

				prepareStructure(ref cm, ds);

				if (id !=0) cm.Parameters["@КодТранзакции"].Value = id;

				if (id ==0)
					id = Insert(cm);
//				else if (CheckExists(id))
//					Update(cm);
				else
					Update(cm);
			}
			catch( Exception ex )
			{
				string sContext = "Context:\n";
				foreach( string key in Context.Request.Headers.AllKeys )
					sContext += String.Format( "[{0}]->[{1}]\n", key, Context.Request.Headers[key] );

				throw new DetailedException( ex.Message, ex, cm, sContext );
			}

			return id;
		}


		private int Insert(SqlCommand cm)
		{
			int _retID = 0;
			cm.CommandText = @"
INSERT vwТранзакции("+ insertColumnsString +", изменил, изменено) values("+ insertValuesString +@", 0, getutcdate())
SELECT @@identity";
			cm.Parameters.RemoveAt("@КодТранзакции");
			try
			{
				cm.Connection.Open();

				_retID = (int)Convert.ChangeType(cm.ExecuteScalar(),typeof(int));
			}
			catch(Exception ex)
			{
				throw ex;
			}
			finally
			{
				cm.Connection.Close();
			}
			return _retID;
		}


		private void Update(SqlCommand cm)
		{
			cm.CommandText = "UPDATE vwТранзакции SET " + updateString + " WHERE КодТранзакции =  @КодТранзакции";
			try
			{
				cm.Connection.Open();
				cm.ExecuteScalar();
			}
			catch(Exception ex)
			{
				throw ex;
			}
			finally
			{
				cm.Connection.Close();
			}
		}


		[WebMethod]
		public void orderColumn(int columnID, int dir)
		{
			//dir = 1 up else down
			SqlCommand cm = new SqlCommand();
			try
			{
				cm.Connection = new SqlConnection(Global.DS_document);
				cm.Connection.Open();
				cm.CommandText = @"
DECLARE @uid int, @порядок int, @новыйПорядок int, @nColID int
SET @uid = (SELECT КодСотрудника FROM Инвентаризация.dbo.Сотрудники WHERE LoginFull = SYSTEM_USER)
SELECT @порядок = порядок FROM ТранзакцииНаборыКолонокПоиска
WHERE КодКолонкиШаблона = @columnID AND КодСотрудника = @uid

if (@dir = 1)
	SET @новыйПорядок = (SELECT MAX(ТранзакцииНаборыКолонокПоиска.Порядок)
			FROM	 ТранзакцииШаблоныНабораКолонок шаблонбезВыбраной INNER JOIN
								ТранзакцииШаблоныНабораКолонок шаблон ON шаблонбезВыбраной.КодШаблона = шаблон.КодШаблона AND
								шаблонбезВыбраной.КодКолонкиШаблона <> шаблон.КодКолонкиШаблона INNER JOIN
								ТранзакцииНаборыКолонокПоиска ON
								шаблонбезВыбраной.КодКолонкиШаблона = ТранзакцииНаборыКолонокПоиска.КодКолонкиШаблона
			WHERE	 (шаблон.КодКолонкиШаблона = @columnID) AND (ТранзакцииНаборыКолонокПоиска.КодСотрудника = @uid) AND
								(ТранзакцииНаборыКолонокПоиска.Порядок < @порядок))
else
	SET @новыйПорядок = (SELECT MIN(ТранзакцииНаборыКолонокПоиска.Порядок)
			FROM	 ТранзакцииШаблоныНабораКолонок шаблонбезВыбраной INNER JOIN
								ТранзакцииШаблоныНабораКолонок шаблон ON шаблонбезВыбраной.КодШаблона = шаблон.КодШаблона AND
								шаблонбезВыбраной.КодКолонкиШаблона <> шаблон.КодКолонкиШаблона INNER JOIN
								ТранзакцииНаборыКолонокПоиска ON
								шаблонбезВыбраной.КодКолонкиШаблона = ТранзакцииНаборыКолонокПоиска.КодКолонкиШаблона
			WHERE	 (шаблон.КодКолонкиШаблона = @columnID) AND (ТранзакцииНаборыКолонокПоиска.КодСотрудника = @uid) AND
								(ТранзакцииНаборыКолонокПоиска.Порядок > @порядок))

IF (@новыйПорядок IS NULL) RETURN

SET @nColID = (SELECT	 ТранзакцииНаборыКолонокПоиска.КодКолонкиШаблона
				FROM		 ТранзакцииШаблоныНабораКолонок шаблонбезВыбраной INNER JOIN
									ТранзакцииШаблоныНабораКолонок шаблон ON шаблонбезВыбраной.КодШаблона = шаблон.КодШаблона AND
									шаблонбезВыбраной.КодКолонкиШаблона <> шаблон.КодКолонкиШаблона INNER JOIN
									ТранзакцииНаборыКолонокПоиска ON
									шаблонбезВыбраной.КодКолонкиШаблона = ТранзакцииНаборыКолонокПоиска.КодКолонкиШаблона
				WHERE	 (шаблон.КодКолонкиШаблона = @columnID) AND (ТранзакцииНаборыКолонокПоиска.КодСотрудника = @uid) AND
									(ТранзакцииНаборыКолонокПоиска.Порядок = @новыйПорядок))

UPDATE ТранзакцииНаборыКолонокПоиска
	SET Порядок=0
WHERE КодКолонкиШаблона = @columnID AND КодСотрудника = @uid

UPDATE ТранзакцииНаборыКолонокПоиска
	SET Порядок=@порядок
WHERE КодКолонкиШаблона = @nColID AND КодСотрудника = @uid

UPDATE ТранзакцииНаборыКолонокПоиска
	SET Порядок=@новыйПорядок
WHERE КодКолонкиШаблона = @columnID AND КодСотрудника = @uid";

				cm.Parameters.Add("@columnID",columnID);
				cm.Parameters.Add("@dir",dir);

				cm.ExecuteNonQuery();
			}
			catch( Exception ex )
			{
				string sContext = "Context:\n";
				foreach( string key in Context.Request.Headers.AllKeys )
					sContext += String.Format( "[{0}]->[{1}]\n", key, Context.Request.Headers[key] );

				throw new DetailedException( ex.Message, ex, cm, sContext );
			}
			finally
			{
				cm.Connection.Close();
			}
		}


		[WebMethod]
		public void orderColumn1(int sourceID, int destID)
		{
			SqlCommand cm = new SqlCommand();
			try
			{
				cm.Connection = new SqlConnection(Global.DS_document);
				cm.Connection.Open();
				cm.CommandText = @"
DECLARE @uid int, @source int, @dest int

SET @uid = (SELECT КодСотрудника FROM Инвентаризация.dbo.Сотрудники WHERE LoginFull = SYSTEM_USER)

SELECT @source = порядок FROM ТранзакцииНаборыКолонокПоиска
WHERE КодКолонкиШаблона = @sourceID AND КодСотрудника = @uid

SELECT @dest = порядок FROM ТранзакцииНаборыКолонокПоиска
WHERE КодКолонкиШаблона = @destID AND КодСотрудника = @uid

UPDATE ТранзакцииНаборыКолонокПоиска
	SET Порядок=0
WHERE КодКолонкиШаблона = @sourceID AND КодСотрудника = @uid

if (@source > @dest)
	UPDATE ТранзакцииНаборыКолонокПоиска
		SET Порядок=Порядок+1
	WHERE Порядок >= @dest AND Порядок < @source AND  КодСотрудника = @uid
ELSE
	UPDATE ТранзакцииНаборыКолонокПоиска
		SET Порядок=Порядок-1
	WHERE Порядок <= @dest AND Порядок > @source AND  КодСотрудника = @uid

UPDATE ТранзакцииНаборыКолонокПоиска
	SET Порядок=@dest
WHERE КодКолонкиШаблона = @sourceID AND КодСотрудника = @uid";
				cm.Parameters.Add("@sourceID",sourceID);
				cm.Parameters.Add("@destID",destID);

				cm.ExecuteNonQuery();
			}
			catch( Exception ex )
			{
				string sContext = "Context:\n";
				foreach( string key in Context.Request.Headers.AllKeys )
					sContext += String.Format( "[{0}]->[{1}]\n", key, Context.Request.Headers[key] );

				throw new DetailedException( ex.Message, ex, cm, sContext );
			}
			finally
			{
				cm.Connection.Close();
			}
		}


		[WebMethod]
		public void setColumnState(int columnID, int state)
		{
			SqlCommand cm = new SqlCommand();
			try
			{
				cm.Connection = new SqlConnection(Global.DS_document);
				cm.Connection.Open();
				cm.CommandText = @"
DECLARE @uid int
SET @uid = (SELECT КодСотрудника FROM Инвентаризация.dbo.Сотрудники WHERE	 LoginFull = SYSTEM_USER)
UPDATE ТранзакцииНаборыКолонокПоиска
	SET Состояние = @state
WHERE КодКолонкиШаблона = @columnID AND КодСотрудника = @uid";

				cm.Parameters.Add("@columnID",columnID);
				cm.Parameters.Add("@state",state);

				cm.ExecuteNonQuery();
			}
			catch( Exception ex )
			{
				string sContext = "Context:\n";
				foreach( string key in Context.Request.Headers.AllKeys )
					sContext += String.Format( "[{0}]->[{1}]\n", key, Context.Request.Headers[key] );

				throw new DetailedException( ex.Message, ex, cm, sContext );
			}
			finally
			{
				cm.Connection.Close();
			}
		}


		[WebMethod]
		public int existTransaction(int docID)
		{
			int _ret = 0;
			SqlCommand cm = new SqlCommand();
			try
			{
				cm.Connection = new SqlConnection(Global.DS_document);
				cm.Connection.Open();
				cm.CommandText = "SELECT count(*) FROM Транзакции WHERE КодДокумента = @КодДокумента";
				cm.Parameters.Add("@КодДокумента",docID);
				_ret = (int)cm.ExecuteScalar();
			}
			catch( Exception ex )
			{
				string sContext = "Context:\n";
				foreach( string key in Context.Request.Headers.AllKeys )
					sContext += String.Format( "[{0}]->[{1}]\n", key, Context.Request.Headers[key] );

				throw new DetailedException( ex.Message, ex, cm, sContext );
			}
			finally
			{
				cm.Connection.Close();
			}

			return _ret;
		}


		[WebMethod]
		public string getBankList(int orgID, int cID)
		{
			string _ret ="";

			SqlCommand cm = new SqlCommand();
			try
			{
				cm.Connection = new SqlConnection(Global.DS_document);
				cm.Connection.Open();
				cm.CommandText = @"
SELECT DISTINCT B.КодЛица, B.Кличка
FROM Справочники.dbo.vwСклады S
	INNER JOIN Справочники.dbo.vwЛица B ON S.КодХранителя = B.КодЛица AND S.КодРаспорядителя = @id";
				if (cID!=0) cm.CommandText += " WHERE S.КодРесурса = @cID ";

				cm.CommandText +=	" ORDER BY B.Кличка";

				cm.Parameters.Add("@ID",orgID);
				cm.Parameters.Add("@cID",cID);

				SqlDataReader dr = cm.ExecuteReader();

				while(dr.Read())
				{
					if (_ret.Length == 0)
						_ret = dr[0].ToString() + ";" + dr[1].ToString();
					else
						_ret += ";" + dr[0].ToString() + ";" + dr[1].ToString();
				}

				dr.Close();
			}
			catch( Exception ex )
			{
				string sContext = "Context:\n";
				foreach( string key in Context.Request.Headers.AllKeys )
					sContext += String.Format( "[{0}]->[{1}]\n", key, Context.Request.Headers[key] );

				throw new DetailedException( ex.Message, ex, cm, sContext );
			}
			finally
			{
				cm.Connection.Close();
			}

			return _ret;
		}


		[WebMethod]
		public string getStoreList(int orgID, int bankID, int cID)
		{
			string _ret ="";

			SqlCommand cm = new SqlCommand();
			try
			{
				cm.Connection = new SqlConnection(Global.DS_document);
				cm.Connection.Open();
				cm.CommandText = @"
SELECT DISTINCT КодСклада, Склад
FROM Справочники.dbo.vwСклады S
WHERE S.КодХранителя = @bankID AND S.КодРаспорядителя = @orgID";

				if (cID!=0) cm.CommandText += " AND S.КодРесурса = @cID ";

				cm.CommandText +=	" ORDER BY Склад";

				cm.Parameters.Add("@orgID",orgID);
				cm.Parameters.Add("@bankID",bankID);
				cm.Parameters.Add("@cID",cID);

				SqlDataReader dr = cm.ExecuteReader();

				while(dr.Read())
				{
					if (_ret.Length == 0)
						_ret = dr[0].ToString() + ";" + dr[1].ToString();
					else
						_ret += ";" + dr[0].ToString() + ";" + dr[1].ToString();
				}

				dr.Close();
			}
			catch( Exception ex )
			{
				string sContext = "Context:\n";
				foreach( string key in Context.Request.Headers.AllKeys )
					sContext += String.Format( "[{0}]->[{1}]\n", key, Context.Request.Headers[key] );

				throw new DetailedException( ex.Message, ex, cm, sContext );
			}
			finally
			{
				cm.Connection.Close();
			}

			return _ret;
		}


		[WebMethod]
		public string createTable(int oID, int rID, string date, int signer)
		{
			string _retTable ="";
			SqlCommand cm = new SqlCommand();
			try
			{
				cm.Connection = new SqlConnection(Global.DS_document);
				cm.Connection.Open();
				cm.CommandText = @"
SELECT d.КодДокумента,
		l.Кличка,
		dd.Money1 AS сумма,
		ISNULL(dd.КодРесурса1, 183) AS КодВалюты,
		r.ЕдиницаРус,
		дата2 as дата,
		d.КодТипаДокумента,
		d.НомерДокумента,
		d.датаДокумента,
		dd.Изменил
FROM vwДокументы d
	INNER JOIN vwДокументыДанные dd ON d.КодДокумента = dd.КодДокумента
	INNER JOIN Справочники.dbo.vwЛица l ON l.КодЛица = dd.КодЛица2
	INNER JOIN Справочники.dbo.Ресурсы r ON r.КодРесурса = ISNULL(dd.КодРесурса1, 183) AND ISNULL(dd.КодРесурса1, 183) = @КодРесурса
WHERE d.КодТипаДокумента IN (2294, 2295)
	AND ISNULL(dd.Дата2,0) <= @Срок
	AND dd.КодЛица1 = @КодОрганизации
	AND EXISTS (SELECT * FROM ПодписиДокументов WHERE ПодписиДокументов.КодИзображенияДокумента IS NULL AND КодДокумента = d.КодДокумента AND (КодСотрудника = @Подписавший OR КодСотрудникаЗа = @Подписавший))
	AND NOT EXISTS (SELECT * FROM ПодписиДокументов WHERE КодДокумента = d.КодДокумента AND ТипПодписи = 1)";

				cm.Parameters.Add("@КодОрганизации",oID);
				cm.Parameters.Add("@КодРесурса",rID);
				cm.Parameters.Add("@Срок",date);
				cm.Parameters.Add("@Подписавший",signer);

				SqlDataReader dr = cm.ExecuteReader();

				while(dr.Read())
					_retTable += stringRow(dr) + "\n";

				dr.Close();

				_retTable = "<table width =100%>" + _retTable + "</table>";
			}
			catch( Exception ex )
			{
				string sContext = "Context:\n";
				foreach( string key in Context.Request.Headers.AllKeys )
					sContext += String.Format( "[{0}]->[{1}]\n", key, Context.Request.Headers[key] );

				throw new DetailedException( ex.Message, ex, cm, sContext );
			}
			finally
			{
				cm.Connection.Close();
			}

			return _retTable;
		}


		private string stringRow(SqlDataReader dr)
		{
			string _retString = "";

			_retString += "<td width =100 align = left>";
			_retString += "<a target = _blank href='http://titan.kescom.com/docs/f" + dr[6].ToString()+"/default.aspx?id=" + dr[0].ToString() + "'><nobr>"+ ((dr[7].ToString()=="")?"б/н":("№ " + dr[7].ToString())) + " от " + ((DateTime)dr[8]).ToString("dd.MM.yyyy") +"</nobr></a>";
			_retString += "</td>";

			_retString += "<td width =100 align = right><nobr>";
			_retString += dr[1].ToString();
			_retString += "</nobr></td>";

			_retString += "<td width =100 align = left>";
			_retString += "до " + ((DateTime)dr[5]).ToString("dd.MM.yyyy");
			_retString += "</td>";

			_retString += "<td width =100 align = right>";
			_retString += ((Decimal)dr[2]).ToString("N") + dr[4].ToString();
			_retString += "</td>";

			_retString += "<td width =100 align = right><nobr>";
			_retString += "составитель " + dr[9].ToString();
			_retString += "</nobr></td>";

			//return "<tr  class = gridItem>" +_retString + "</tr>";
			return "<tr>" +_retString + "</tr>";
		}


		#region Обработка XML структуры

		string updateString = "";
		string insertColumnsString = "";
		string insertValuesString = "";

		private void prepareExtern(DataRow dr)
		{

			if (dr["value"].ToString() != dr["tableName"].ToString())
			{
				switch(dr["dbType"].ToString())
				{
					case("1001"):
						//extendedCommands += setDocLinks(dr["tableName"].ToString(),dr["value"].ToString(),dr["columnName"].ToString());
						break;
					default:
						break;

				}
			}

		}

		private void prepareStructure(ref SqlCommand cm, DataSet ds)
		{

			for(int i=0;i<ds.Tables[0].Rows.Count;i++)
			{
				if (int.Parse(ds.Tables[0].Rows[i]["dbType"].ToString()) > 1000)
				{
					prepareExtern(ds.Tables[0].Rows[i]);
					continue;
				}
				string pName = "@" + ds.Tables[0].Rows[i]["columnName"].ToString();
				cm.Parameters.Add(pName,(SqlDbType)int.Parse(ds.Tables[0].Rows[i]["dbType"].ToString()));

				if (updateString.Length ==0)
				{
					updateString = ds.Tables[0].Rows[i]["columnName"].ToString() + " = " + pName;
					insertColumnsString = ds.Tables[0].Rows[i]["columnName"].ToString();
					insertValuesString = pName;
				}
				else
				{
					updateString += ", " + ds.Tables[0].Rows[i]["columnName"].ToString() + " = " + pName;
					insertColumnsString += ", " + ds.Tables[0].Rows[i]["columnName"].ToString();
					insertValuesString += ", " + pName;
				}


				switch(ds.Tables[0].Rows[i]["value"].ToString())
				{
					case(""):
						if (int.Parse(ds.Tables[0].Rows[i]["dbType"].ToString()) == (int)SqlDbType.VarChar
							|| int.Parse(ds.Tables[0].Rows[i]["dbType"].ToString()) == (int)SqlDbType.NVarChar)
							cm.Parameters[pName].Value = ds.Tables[0].Rows[i]["value"].ToString();
						else if (int.Parse(ds.Tables[0].Rows[i]["dbType"].ToString()) == (int)SqlDbType.DateTime
							&& ds.Tables[0].Rows[i]["columnName"].ToString() == "ДатаДокумента")
							cm.Parameters[pName].Value = DateTime.Now.ToShortDateString();
						else
							cm.Parameters[pName].Value = DBNull.Value;

						break;
					default:
						if (int.Parse(ds.Tables[0].Rows[i]["dbType"].ToString()) == (int)SqlDbType.Money)
							cm.Parameters[pName].Value = double.Parse(ds.Tables[0].Rows[i]["value"].ToString().Replace(".",","));
						else
							cm.Parameters[pName].Value = ds.Tables[0].Rows[i]["value"].ToString();
						break;


				}


			}

			cm.Parameters.Add("@КодТранзакции",SqlDbType.Int);
			cm.Parameters["@КодТранзакции"].Direction = ParameterDirection.InputOutput;


		}

		#endregion
	}
}
