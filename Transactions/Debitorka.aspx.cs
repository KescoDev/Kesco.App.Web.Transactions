using System;
using System.Collections;
using System.Data;
using System.Web;
using System.Data.SqlClient;
using System.IO;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3=Kesco.Lib.Web.DataObjectModel.Web.V3;

namespace Debitorka
{


	public partial class Debitorka : V3.Page
	{
		public string Person1Name="";
		int LevelCount=0;
		DSDebitorka ds=new DSDebitorka();
		
		public void LoadПраздники()
		{
			ds.Праздники.Clear();
			string sql=@"SELECT * FROM Праздники WHERE КодТерритории=188";
			SqlDataAdapter da=new SqlDataAdapter(sql, Kesco.Lib.Web.Config.Settings.DS_user);
			da.Fill(ds,"Праздники");
		}
		bool IsWorkday(DateTime date)
		{
			//false выходной true рабочий
			DSDebitorka.ПраздникиRow r=ds.Праздники.FindByДата(date);
			if(r!=null)
				return Convert.ToBoolean(r.РабочийВыходной);
			else
			{
				if(date.DayOfWeek==DayOfWeek.Saturday || date.DayOfWeek==DayOfWeek.Sunday)
					return false;
			}
			return true;
		}


		public DateTime DateFrom,DateTo;
		protected override void V3_Init()
		{
			base.V3_Init();

			string Person1=Request.QueryString["Person1"];
			if(Person1==null)
				throw new Kesco.Lib.Log.DetailedException("Не указана организация", null, false);

			if(Request.QueryString["DateFrom"]==null)
				throw new Kesco.Lib.Log.DetailedException("Не указана дата начала отчета", null, false);

			if(Request.QueryString["DateTo"]==null)
				throw new Kesco.Lib.Log.DetailedException("Не указана дата начала отчета", null, false);

			if(!postRequest)
				RenderReport(Response.Output);
		}


		void GetPayDate(DateTime RealizeDate, int DayType, int Days,out int ДнейПросрочки, out string СрокОплаты)
		{
			ДнейПросрочки=0;
			СрокОплаты="&nbsp;";
			if (DayType==1) //Календарные дни
			{
				RealizeDate=RealizeDate.AddDays(Days);
				if(DateTo<=RealizeDate)
					ДнейПросрочки=0;
				else
					ДнейПросрочки=((TimeSpan)(DateTo-RealizeDate)).Days;
				СрокОплаты = RealizeDate.ToString("dd.MM.yyyy");
			}
			else if (DayType==0) //Банковских дней
			{
				int n=0;
				string rez="&nbsp;";
				while(RealizeDate < DateTo)
				{
					RealizeDate=RealizeDate.AddDays(1);
					if(!IsWorkday(RealizeDate))
						continue;
					
					n++;
					if(n==Days)
						rez=RealizeDate.ToString("dd.MM.yyyy");
				}

				ДнейПросрочки=n-Days<0?0:n-Days;
				СрокОплаты=rez;
			}
		}

		string NameTypeDays(int DayType, int Days)
		{
			if (DayType==1) //Календарные дни
				return Days.ToString()+" к.дней";
			else if (DayType==0) //Банковских дней
				return Days.ToString()+" б.дней";
			return "&nbsp;";
		}



		private void GetItogFaktura(int КодДоговора,object КодДокументаСФ,out decimal Кредит)
		{
			Кредит=0m;
			string filter="КодДокументаДоговора="+КодДоговора+" and  КодДокументаСФ "+(КодДокументаСФ==DBNull.Value?" is null":(" = "+КодДокументаСФ));
			foreach(DataRow r in ds.Docs.Select(filter,"Дата"))
				Кредит+=(decimal)r["Кредит"];
		}

		private void GetItogKontragent(int КодКонтрагента,out decimal СуммаДО,out decimal Дебет,out decimal Кредит,out decimal Просрочено)
		{
			Дебет=0m;Кредит=0m;СуммаДО=0m;Просрочено=0m;
			foreach(DSDebitorka.ИтогиRow r in ds.Итоги.Select("КодКонтрагента="+КодКонтрагента,""))
			{
				СуммаДО+=r.ДолгНаНачало;
				Дебет+=r.УвеличениеДолга;
				Кредит+=r.УменьшениеДолга;
				Просрочено+=r.Просрочено;
			}			
		}

		private void GetItogDogovor(int КодДоговора,out decimal СуммаДОДоговор,out decimal Дебет,out decimal Кредит,out decimal Просрочено)
		{
			Дебет=0m;Кредит=0m;СуммаДОДоговор=0m;Просрочено=0m;
			foreach(DSDebitorka.ИтогиRow r in ds.Итоги.Select("КодДоговора="+КодДоговора,""))
			{
				СуммаДОДоговор+=r.ДолгНаНачало;
				Дебет+=r.УвеличениеДолга;
				Кредит+=r.УменьшениеДолга;
				Просрочено+=r.Просрочено;
			}			
		}


		

		#region заполнение таблицы с теста
		void FillDSOld(string DateFrom, string DateTo,string Person1,string Person2,string Themes2,string Dogovor,string Currency)
		{
			string sql= @"
DECLARE @j int
-- список контрагентов в таблицу
DECLARE @Person2Table TABLE (id int)
IF @Person2 IS NOT NULL
BEGIN
	SET @j = CHARINDEX(',', @Person2)
	WHILE @j > 0
	BEGIN
		INSERT @Person2Table (id) VALUES (CONVERT(int, LEFT(@Person2,@j - 1)))
	    	SET @Person2=RIGHT(@Person2, LEN(@Person2) - @j)
		SET @j=CHARINDEX(',', @Person2)
	END
	IF @j < LEN(@Person2)
	   INSERT @Person2Table (id) VALUES (CONVERT(int, RIGHT(@Person2, LEN(@Person2) - @j)))	
END
-- список тем лиц в таблицу
DECLARE @Themes2Table TABLE (id int)
IF @Themes2 IS NOT NULL
BEGIN
	SET @j = CHARINDEX(',', @Themes2)
	WHILE @j > 0
	BEGIN
		INSERT @Themes2Table (id) VALUES (CONVERT(int, LEFT(@Themes2,@j - 1)))
	    	SET @Themes2=RIGHT(@Themes2, LEN(@Themes2) - @j)
		SET @j=CHARINDEX(',', @Themes2)
	END
	IF @j < LEN(@Themes2)
	   INSERT @Themes2Table (id) VALUES (CONVERT(int, RIGHT(@Themes2, LEN(@Themes2) - @j)))	
END
------------------------------------------

	DECLARE @DD TABLE (	id int IDENTITY, 
			КодДокументаДоговора int, 
			КодДокументаПодтверждения int,   
			КодДокументаСФ int, 
			КодТипаДокумента int, 
			ДатаДокумента datetime, 
			НомерДокумента nvarchar(50), 
			Дебет money, 
			Кредит money, 
			КодКонтрагента int, 
			ch int DEFAULT NULL)


	INSERT @DD 
	SELECT 	КодДокументаДоговора, 
		Т.КодДокументаПодтверждения,   
		КодДокументаСФ, 
		Д.КодТипаДокумента, 
		Д.ДатаДокумента, 
		Д.НомерДокумента, 
		SUM(CASE WHEN КодТипаТранзакции = 12 THEN Т.Сумма ELSE 0 END) Дебет, 
		MAX(CASE WHEN КодТипаТранзакции = 1 THEN Т.Сумма ELSE 0 END) Кредит, 
		CASE WHEN @Person1=КодЛицаДо THEN КодЛицаПосле ELSE КодЛицаДо END КодКонтрагента, 
		null
	FROM Документы.dbo.vwТранзакции Т 
	INNER JOIN Документы.dbo.vwДокументы Д ON Д.КодДокумента = Т.КодДокументаПодтверждения 
	WHERE (КодДокументаДоговора = @Dogovor OR @Dogovor IS NULL)
		AND  @Person1 IN (КодЛицаДо,КодЛицаПосле)
		AND (@Person2 IS NULL OR EXISTS (SELECT * FROM @Person2Table pt2 WHERE КодЛицаДо= pt2.id) OR EXISTS (SELECT * FROM @Person2Table pt2 WHERE КодЛицаПосле= pt2.id))
		AND КодЛицаПосле<>КодЛицаДо	
		AND Дата <= ISNULL(@DateTo, GETDATE()+1)
		AND (@Themes2 IS NULL 
		     OR (КодЛицаДо IN (SELECT КодЛица FROM Справочники.dbo.Лица_ТипыЛиц t0
								INNER JOIN Справочники.dbo.ТипыЛиц t1 ON t0.КодТипаЛица= t1.КодТипаЛица
								INNER JOIN @Themes2Table t2 ON t1.КодТемыЛица = t2.id)) 
		     OR (КодЛицаПосле IN (SELECT КодЛица FROM Справочники.dbo.Лица_ТипыЛиц t0 
								INNER JOIN Справочники.dbo.ТипыЛиц t1 ON t0.КодТипаЛица= t1.КодТипаЛица
								INNER JOIN @Themes2Table t2 ON t1.КодТемыЛица = t2.id)))
	GROUP BY КодДокументаДоговора, 
		Т.КодДокументаПодтверждения,  
		КодДокументаСФ, 
		Д.КодТипаДокумента,  
		Д.ДатаДокумента, 
		Д.НомерДокумента, 
		CASE WHEN @Person1=КодЛицаДо THEN КодЛицаПосле ELSE КодЛицаДо END


DECLARE @i int
DECLARE @КодДоговора int, @payment int, @delta money, @id int
DECLARE @item int
SET @i=-1
WHILE(EXISTS (SELECT 1 FROM @DD WHERE ch IS NULL AND КодТипаДокумента <> 2066))
BEGIN

	SELECT TOP 1 @id=id, @item=КодДокументаСФ, @КодДоговора=КодДокументаДоговора FROM @DD WHERE ch IS NULL AND КодТипаДокумента <> 2066
	IF @item IS NOT NULL -- Помечаем все оплаты которые уже связаны с реализацией
		UPDATE @DD SET ch=@i WHERE КодДокументаПодтверждения IN (SELECT КодДокументаПодтверждения FROM @DD WHERE КодДокументаСФ=@item AND КодТипаДокумента = 2066)
	
	
	UPDATE @DD SET ch=@i, КодДокументаСФ = CASE WHEN КодДокументаСФ IS NULL THEN @i ELSE КодДокументаСФ END  -- Помечаем использованую реализацию
	WHERE id=@id


	WHILE((SELECT SUM(Дебет) - SUM(Кредит) FROM @DD WHERE  ch=@i)>0 AND EXISTS(SELECT 1 FROM @DD WHERE КодДокументаДоговора=@КодДоговора AND КодТипаДокумента = 2066 AND ISNULL(ch,0)=0))
	BEGIN
		SELECT TOP 1 @payment = id FROM @DD WHERE КодДокументаДоговора=@КодДоговора AND КодТипаДокумента = 2066 AND (ch IS NULL OR ch = 0) ORDER BY ch DESC, ДатаДокумента
		UPDATE @DD SET КодДокументаСФ = CASE WHEN @item IS NULL THEN @i ELSE @item END, ch=@i -- Ловим оплату
		WHERE id = @payment
		SELECT @delta = SUM(Дебет) - SUM(Кредит) FROM @DD WHERE  ch = @i

		IF (@delta<0)
		BEGIN
			UPDATE @DD SET Кредит = Кредит +@delta WHERE id = @payment
			INSERT @DD -- Оставляем остаток оплаты если поймали слишком большую 
			SELECT КодДокументаДоговора, КодДокументаПодтверждения,   NULL, КодТипаДокумента, ДатаДокумента, НомерДокумента, 0, -1*@delta Кредит , КодКонтрагента, 0 FROM @DD WHERE id = @payment
		END	
	END

	SET @i = @i - 1
END

SELECT 	R.КодДокументаДоговора, 
	R.КодДокументаПодтверждения,   
	R.КодДокументаСФ, 
	R.КодТипаДокумента, 
	R.ДатаДокумента, 
	R.НомерДокумента, 
	CASE WHEN R.ДатаДокумента < ISNULL(@DateFrom,'19800101') THEN 0 ELSE R.Дебет END Дебет, 
	R.Кредит, 
	R.КодКонтрагента, 
	RТД.ТипДокумента, 
	ТД.ТипДокумента + ' №' + Дог.НомерДокумента + ' от ' + CONVERT(varchar,Дог.ДатаДокумента,104) as Договор, 
	ISNULL(ДогД.Int3,-1) Дней, 
	ISNULL(ДогД.Int4,-1) ТипДней, 
	СуммыДО.Сумма СуммаДО, 
	L.Кличка Контрагент, 
	СуммыДОДоговор.Сумма СуммаДОДоговор
FROM @DD R 
LEFT JOIN (SELECT КодДокументаДоговора, КодДокументаСФ, SUM(Дебет)-SUM(Кредит) Сумма
	   FROM @DD WHERE ДатаДокумента < ISNULL(@DateFrom,'19800101')
	   GROUP BY КодДокументаДоговора, КодДокументаСФ) СуммыДо ON R.КодДокументаСФ = СуммыДО.КодДокументаСФ
LEFT JOIN (SELECT КодДокументаДоговора, SUM(Дебет)-SUM(Кредит) Сумма 
	   FROM   @DD WHERE ДатаДокумента < ISNULL(@DateFrom,'19800101')
	   GROUP BY КодДокументаДоговора) СуммыДоДоговор ON R.КодДокументаДоговора = СуммыДоДоговор.КодДокументаДоговора
LEFT JOIN Документы.dbo.vwДокументыДанные ДогД ON ДогД.КодДокумента = R.КодДокументаДоговора
INNER JOIN Документы.dbo.vwДокументы Дог ON Дог.КодДокумента = R.КодДокументаДоговора
INNER JOIN Документы.dbo.ТипыДокументов ТД ON Дог.КодТипаДокумента = ТД.КодТипаДокумента
INNER JOIN Документы.dbo.ТипыДокументов RТД ON R.КодТипаДокумента = RТД.КодТипаДокумента
INNER JOIN Справочники.dbo.vwЛица L ON L.КодЛица = R.КодКонтрагента
WHERE (R.КодДокументаСФ IN (SELECT КодДокументаСФ FROM @DD WHERE ДатаДокумента >= ISNULL(@DateFrom,'19800101'))
	AND (R.КодТипаДокумента IN (2145,2078) OR R.ДатаДокумента >= ISNULL(@DateFrom,'19800101')))
	OR (ISNULL(R.КодДокументаСФ,0) = 0 AND R.ДатаДокумента >= ISNULL(@DateFrom,'19800101'))
	OR (R.КодТипаДокумента IN (2145,2078) AND (NOT EXISTS (SELECT 1 FROM @DD WHERE КодТипаДокумента NOT IN (2145,2078) AND КодДокументаСФ = R.КодДокументаСФ)
	OR R.Дебет > (SELECT SUM(Кредит) FROM @DD WHERE КодТипаДокумента NOT IN (2145,2078) AND КодДокументаСФ = R.КодДокументаСФ)))
ORDER BY R.КодТипаДокумента DESC, R.ДатаДОкумента
		
	";
			SqlDataAdapter da=new SqlDataAdapter(sql,Kesco.Lib.Web.Config.Settings.DS_document);
			da.SelectCommand.Parameters.Add("@Person1",int.Parse(Person1));
			
			if(Person2==null || Person2.Length==0)
				da.SelectCommand.Parameters.Add("@Person2",DBNull.Value);
			else
				da.SelectCommand.Parameters.Add("@Person2",Person2);

			if(Themes2==null || Themes2.Length==0)
				da.SelectCommand.Parameters.Add("@Themes2",DBNull.Value);
			else
				da.SelectCommand.Parameters.Add("@Themes2",Themes2);

			if(Dogovor==null || Dogovor.Length==0)
				da.SelectCommand.Parameters.Add("@Dogovor",DBNull.Value);
			else
				da.SelectCommand.Parameters.Add("@Dogovor",int.Parse(Dogovor));

	
			da.SelectCommand.Parameters.Add("@DateFrom",this.DateFrom);
			da.SelectCommand.Parameters.Add("@DateTo",this.DateTo);

			if(Currency==null || Currency.Length==0)
				da.SelectCommand.Parameters.Add("@Currency",DBNull.Value);
			else
				da.SelectCommand.Parameters.Add("@Currency",Currency);

			da.Fill(ds.Docs);
		}

		void FillDS(string DateFrom, string DateTo,string Person1,string Person2,string Themes2,string Dogovor)
		{
			string sql= @"
DECLARE @j int
-- список контрагентов в таблицу
DECLARE @Person2Table TABLE (id int)
IF @Person2 IS NOT NULL
BEGIN
	SET @j = CHARINDEX(',', @Person2)
	WHILE @j > 0
	BEGIN
		INSERT @Person2Table (id) VALUES (CONVERT(int, LEFT(@Person2,@j - 1)))
	    	SET @Person2=RIGHT(@Person2, LEN(@Person2) - @j)
		SET @j=CHARINDEX(',', @Person2)
	END
	IF @j < LEN(@Person2)
	   INSERT @Person2Table (id) VALUES (CONVERT(int, RIGHT(@Person2, LEN(@Person2) - @j)))	
END
-- список тем лиц в таблицу
DECLARE @Themes2Table TABLE (id int)
IF @Themes2 IS NOT NULL
BEGIN
	SET @j = CHARINDEX(',', @Themes2)
	WHILE @j > 0
	BEGIN
		INSERT @Themes2Table (id) VALUES (CONVERT(int, LEFT(@Themes2,@j - 1)))
	    	SET @Themes2=RIGHT(@Themes2, LEN(@Themes2) - @j)
		SET @j=CHARINDEX(',', @Themes2)
	END
	IF @j < LEN(@Themes2)
	   INSERT @Themes2Table (id) VALUES (CONVERT(int, RIGHT(@Themes2, LEN(@Themes2) - @j)))	
END
------------------------------------------
-- выберем нужные транзакции, сгруппируем позиции в документе, разделим на оплату-реализацию  --0 - реализация 1 - оплата
	DECLARE @DD TABLE (	id int IDENTITY, 
			КодКонтрагента int, 
			КодДокументаДоговора int, 
			КодДокументаПодтверждения int,
			КодДокументаСФ int,   
			РеализацияОплата int,
			Дата datetime, 
			Дебет money, 
			Кредит money, 
			ch int DEFAULT NULL)

	INSERT @DD 
	SELECT  CASE WHEN @Person1=КодЛицаДо THEN КодЛицаПосле ELSE КодЛицаДо END КодКонтрагента,
	 	КодДокументаДоговора, 
		Т.КодДокументаПодтверждения,
		Т.КодДокументаСФ,   
		CASE WHEN КодТипаТранзакции IN (12, 15, 41, 42) THEN 0 ELSE 1 END РеализацияОплата, --здесь можно пердусмотреть сторно
		Т.Дата,
		SUM(CASE WHEN КодТипаТранзакции IN (12, 15, 41, 42) THEN Т.Сумма ELSE 0 END) Дебет, 
		SUM(CASE WHEN КодТипаТранзакции IN (1, 3, 5) THEN Т.Сумма ELSE 0 END) Кредит, 
		
		null
	FROM Документы.dbo.vwТранзакции Т 
 	WHERE  КодДокументаДоговора IS NOT NULL
		AND(КодДокументаДоговора = @Dogovor OR @Dogovor IS NULL)
		AND  @Person1 IN (КодЛицаДо,КодЛицаПосле)
		AND (@Person2 IS NULL OR EXISTS (SELECT * FROM @Person2Table pt2 WHERE КодЛицаДо= pt2.id) OR EXISTS (SELECT * FROM @Person2Table pt2 WHERE КодЛицаПосле= pt2.id))
		AND КодЛицаПосле<>КодЛицаДо	
		AND Дата <= ISNULL(@DateTo, GETDATE()+1)
		AND (@Themes2 IS NULL 
		     OR (КодЛицаДо IN (SELECT КодЛица FROM Справочники.dbo.Лица_ТипыЛиц t0
								INNER JOIN Справочники.dbo.ТипыЛиц t1 ON t0.КодТипаЛица= t1.КодТипаЛица
								INNER JOIN @Themes2Table t2 ON t1.КодТемыЛица = t2.id)) 
		     OR (КодЛицаПосле IN (SELECT КодЛица FROM Справочники.dbo.Лица_ТипыЛиц t0 
								INNER JOIN Справочники.dbo.ТипыЛиц t1 ON t0.КодТипаЛица= t1.КодТипаЛица
								INNER JOIN @Themes2Table t2 ON t1.КодТемыЛица = t2.id)))
	GROUP BY CASE WHEN @Person1=КодЛицаДо THEN КодЛицаПосле ELSE КодЛицаДо END,
		КодДокументаДоговора, 
		Т.КодДокументаПодтверждения,
		Т.КодДокументаСФ,  
		CASE WHEN КодТипаТранзакции IN (12, 15, 41, 42) THEN 0 ELSE 1 END,  
		Т.Дата
		


DECLARE @i int
DECLARE @КодДоговора int, @payment int, @delta money, @id int
DECLARE @item int
SET @i=-1
WHILE(EXISTS (SELECT 1 FROM @DD WHERE ch IS NULL AND РеализацияОплата = 0))
BEGIN

	SELECT TOP 1 @id=id, @item=КодДокументаСФ, @КодДоговора=КодДокументаДоговора FROM @DD WHERE ch IS NULL AND РеализацияОплата = 0
--	IF @item IS NOT NULL -- Помечаем все оплаты которые уже связаны с реализацией
--		UPDATE @DD SET ch=@i WHERE КодДокументаПодтверждения IN (SELECT КодДокументаПодтверждения FROM @DD WHERE КодДокументаСФ=@item AND РеализацияОплата = 1)
	
	
	UPDATE @DD SET ch=@i, КодДокументаСФ = CASE WHEN КодДокументаСФ IS NULL THEN @i ELSE КодДокументаСФ END  -- Помечаем использованую реализацию
	WHERE id=@id


	WHILE((SELECT SUM(Дебет) - SUM(Кредит) FROM @DD WHERE  ch=@i)>0 AND EXISTS(SELECT 1 FROM @DD WHERE КодДокументаДоговора=@КодДоговора AND РеализацияОплата = 1 AND ISNULL(ch,0)=0))
	BEGIN
		SELECT TOP 1 @payment = id FROM @DD WHERE КодДокументаДоговора=@КодДоговора AND РеализацияОплата = 1 AND (ch IS NULL OR ch = 0) ORDER BY ch DESC, Дата
		UPDATE @DD SET КодДокументаСФ = CASE WHEN @item IS NULL THEN @i ELSE @item END, ch=@i -- Ловим оплату
		WHERE id = @payment
		SELECT @delta = SUM(Дебет) - SUM(Кредит) FROM @DD WHERE  ch = @i

		IF (@delta<0)
		BEGIN
			UPDATE @DD SET Кредит = Кредит +@delta WHERE id = @payment
			INSERT @DD -- Оставляем остаток оплаты если поймали слишком большую 
			SELECT КодКонтрагента, КодДокументаДоговора, КодДокументаПодтверждения,   NULL, РеализацияОплата, Дата,  0, -1*@delta Кредит ,  0 FROM @DD WHERE id = @payment
		END	
	END

	SET @i = @i - 1
END


SELECT 	R.КодКонтрагента, 
	R.КодДокументаДоговора, 
	ISNULL(Дог.Документ,'#'+convert(varchar(10),R.КодДокументаДоговора)) as Договор,
	R.КодДокументаСФ,
	R.КодДокументаПодтверждения,
   	ISNULL(ДП.Документ,'#'+convert(varchar(10),R.КодДокументаПодтверждения)) as ДокументПодтверждения,
	R.Дата, 
	CASE WHEN R.Дата < @DateFrom THEN 0 ELSE R.Дебет END Дебет, 
	R.Кредит, 
	РеализацияОплата, 
	ISNULL(ДогД.Int3,-1) Дней, 
	ISNULL(ДогД.Int4,-1) ТипДней, 
	ISNULL(СуммыДО.Сумма,0) СуммаДО, 
	L.Кличка Контрагент, 
	СуммыДОДоговор.Сумма СуммаДОДоговор
FROM @DD R 
INNER JOIN Справочники.dbo.vwЛица L ON L.КодЛица = R.КодКонтрагента
LEFT JOIN Документы.dbo.vwДокументыНаименования ДП ON ДП.КодДокумента = R.КодДокументаПодтверждения
LEFT JOIN Документы.dbo.vwДокументыНаименования Дог ON Дог.КодДокумента = R.КодДокументаДоговора
LEFT JOIN (SELECT КодДокументаДоговора, КодДокументаСФ, SUM(Дебет)-SUM(Кредит) Сумма
	   FROM @DD WHERE Дата < @DateFrom
	   GROUP BY КодДокументаДоговора, КодДокументаСФ) СуммыДо ON R.КодДокументаСФ = СуммыДО.КодДокументаСФ
LEFT JOIN (SELECT КодДокументаДоговора, SUM(Дебет)-SUM(Кредит) Сумма 
	   FROM   @DD WHERE Дата < @DateFrom
	   GROUP BY КодДокументаДоговора) СуммыДоДоговор ON R.КодДокументаДоговора = СуммыДоДоговор.КодДокументаДоговора
LEFT JOIN Документы.dbo.vwДокументыДанные ДогД ON ДогД.КодДокумента = R.КодДокументаДоговора



WHERE 	(R.КодДокументаСФ IS NOT NULL) AND(
		(R.КодДокументаСФ IN (SELECT КодДокументаСФ FROM @DD WHERE Дата >= @DateFrom)
		AND (R.РеализацияОплата=0 OR R.Дата >= @DateFrom))
	OR (ISNULL(R.КодДокументаСФ,0) = 0 AND R.Дата >= @DateFrom)
	OR (R.РеализацияОплата=0 AND (NOT EXISTS (SELECT 1 FROM @DD WHERE РеализацияОплата=1 AND КодДокументаСФ = R.КодДокументаСФ)
	OR R.Дебет > (SELECT SUM(Кредит) FROM @DD WHERE РеализацияОплата=1 AND КодДокументаСФ = R.КодДокументаСФ))))
ORDER BY R.РеализацияОплата DESC, R.Дата
	";
			SqlDataAdapter da=new SqlDataAdapter(sql,Kesco.Lib.Web.Config.Settings.DS_document);
			da.SelectCommand.Parameters.Add("@Person1",int.Parse(Person1));
			
			if(Person2==null || Person2.Length==0)
				da.SelectCommand.Parameters.Add("@Person2",DBNull.Value);
			else
				da.SelectCommand.Parameters.Add("@Person2",Person2);

			if(Themes2==null || Themes2.Length==0)
				da.SelectCommand.Parameters.Add("@Themes2",DBNull.Value);
			else
				da.SelectCommand.Parameters.Add("@Themes2",Themes2);

			if(Dogovor==null || Dogovor.Length==0)
				da.SelectCommand.Parameters.Add("@Dogovor",DBNull.Value);
			else
				da.SelectCommand.Parameters.Add("@Dogovor",int.Parse(Dogovor));

	
			da.SelectCommand.Parameters.Add("@DateFrom",this.DateFrom);
			da.SelectCommand.Parameters.Add("@DateTo",this.DateTo);

			da.Fill(ds.Docs);
		}


		#endregion
		public void RenderReport(TextWriter w)
		{
			string Person1=Request.QueryString["Person1"];
			string Person2=Request.QueryString["Person2"];
			string Themes2=Request.QueryString["Themes2"];
			string Dogovor=Request.QueryString["Dogovor"];
			string Currency=Request.QueryString["Currency"];
			string DateFrom=Request.QueryString["DateFrom"];
			string DateTo=Request.QueryString["DateTo"];
			try
			{
				RenderReport(w,DateFrom,DateTo,Person1,Person2,Themes2,Dogovor,Currency);
			}
			catch(Kesco.Lib.Log.DetailedException dex)
			{
				if(dex.InnerException is SqlException && ((SqlException)dex.InnerException).Number==50000)
					V3CS_Alert(dex.InnerException.Message);
				throw dex;
			}
			catch(Exception ex)
			{
				throw ex;
			}

		}

		public void RenderReport(TextWriter w,string DateFrom, string DateTo,string Person1,string Person2,string Themes2,string Dogovor,string Currency)
		{

			if(DateFrom.LastIndexOf("-")>0)
				this.DateFrom=DateTime.ParseExact(DateFrom,"yyyy-MM-dd",null) ;
			else
				this.DateFrom=DateTime.ParseExact(DateFrom,"yyyyMMdd",null) ;

			if(DateTo.LastIndexOf("-")>0)
				this.DateTo=DateTime.ParseExact(DateTo,"yyyy-MM-dd",null);
			else
				this.DateTo=DateTime.ParseExact(DateTo,"yyyyMMdd",null);

			V2.Person p1=new V2.Person(Person1);
			Person1Name=p1.Unavailable?"#"+Person1:p1._Name;


			LoadПраздники();

//			Person2=(Person2==null||Person2.Length==0||Person2.Equals("0"))?null:(Person2);
//			Themes2=(Themes2==null||Themes2.Length==0||Themes2.Equals("0"))?null:(Themes2);
//			Dogovor=(Dogovor==null||Dogovor.Length==0||Dogovor.Equals("0"))?null:(Dogovor);
//			FillDS(DateFrom,  DateTo, Person1, Person2, Themes2, Dogovor);

			Person2=(Person2==null||Person2.Length==0||Person2.Equals("0"))?"null":("'"+Person2+"'");
			Themes2=(Themes2==null||Themes2.Length==0||Themes2.Equals("0"))?"null":("'"+Themes2+"'");
			Dogovor=(Dogovor==null||Dogovor.Length==0||Dogovor.Equals("0"))?"null":("'"+Dogovor+"'");
				Kesco.Lib.Web.DataObjectModel.Env.Docs.Find("exec sp_ДебиторскаяЗадолженность "+Person1+","+Person2+","+Themes2+","+Dogovor+",'"+this.DateFrom.ToString("yyyyMMdd")+"','"+this.DateTo.ToString("yyyyMMdd")+"'",ds.Docs);


			//Посчитаем итоги
			int ДнейПросрочки=0;
			string СрокОплаты;
			decimal Кредит;
			foreach(DSDebitorka.DocsRow r in ds.Docs.Select("РеализацияОплата=0","Контрагент,КодДокументаДоговора,КодДокументаСФ desc,РеализацияОплата ,Дата"))
			{
				GetItogFaktura(r.КодДокументаДоговора,r.КодДокументаСФ,out Кредит);
				GetPayDate(r.Дата,r.ТипДней,r.Дней,out ДнейПросрочки,out СрокОплаты);
				ds.Итоги.AddИтогиRow(	r.КодКонтрагента,
										r.Контрагент,
										r.КодДокументаДоговора,
										r.Договор,
										r.КодДокументаПодтверждения,
										r.ДокументПодтверждения,
										r.КодДокументаСФ,
										r.СуммаДО,
										r.Дебет,
										Кредит,
										r.Дней,
										r.ТипДней,
										ДнейПросрочки>0?r.Дебет+r.СуммаДО-Кредит:0m,
										ДнейПросрочки,
										СрокОплаты);

			}

		



//------------------------------
w.Write(@"
			<script language='javascript'>
<!--
	function View()
	{
		var img=event.srcElement;
		var tr=img.parentElement.parentElement;
		var tbl=tr.parentElement;
		var L=parseInt(tr.l,10);
		if(img.src.lastIndexOf('plus.gif')>0)
		{
			img.src='/styles/minus.gif';
			for(var i=tr.rowIndex+1;i<tbl.rows.length;i++)
			{
				tr=tbl.rows[i];
				if(tr.l<=L)	break;
				if(tr.l==L+1) tr.style.display='block';
			}
		}
		else
		{
			img.src='/styles/plus.gif';
			for(var i=tr.rowIndex+1;i<tbl.rows.length;i++)
			{
				tr=tbl.rows[i];
				if(tr.l<=L)	break;
				tr.style.display='none';
				var imgcol=tr.cells[0].children.tags('IMG');
				if(imgcol.length==1)
					imgcol[0].src='/styles/plus.gif';
			}
		}
	}


	function Level(L)
	{
		for(var i=1;i<50;i++)
		{
			if(document.getElementById('b'+i)==null)
				break;
			 document.getElementById('b'+i).className='btnO';
		}
		document.getElementById('b'+L).className='btnI';
		
		for(var i=1;i<maintbl.rows.length;i++)
		{
			var tr=maintbl.rows[i];
			if(tr.l==null) continue;
			if(tr.l<L)
			{
				tr.style.display='block';
				var imgcol=tr.cells[0].children.tags('IMG');
				if(imgcol.length==1)
					imgcol[0].src='/styles/minus.gif';
			}
			else if(tr.l==L)
			{
				tr.style.display='block';
				var imgcol=tr.cells[0].children.tags('IMG');
				if(imgcol.length==1)
					imgcol[0].src='/styles/plus.gif';
			}
			else if(tr.l>L)
			{	
				tr.style.display='none';
				var imgcol=tr.cells[0].children.tags('IMG');
				if(imgcol.length==1)
					imgcol[0].src='/styles/plus.gif';
			}
		}
	}


function printPreview()
{ 
	var browserStub = ""<OBJECT ID='webBrowser' WIDTH=0 HEIGHT=0 CLASSID='CLSID:8856F961-340A-11D0-A96B-00C04FD705A2'></OBJECT>""; 
	document.body.insertAdjacentHTML('beforeEnd', browserStub); 
	webBrowser.ExecWB(7, 1); 
	webBrowser.outerHTML = '';
}
//-->
</script>");	



	w.Write(@"
		<table style='BACKGROUND-COLOR:white' id='maintbl' CELLSPACING=0 CELLPADDING=1>
			<tr class='noprint'><td colSpan=7>
					<table width='100%'><tr>
							<td width='90%'></td>
							<td><img src='/Styles/print.gif'></td>
							<td><a href='javascript:window.print();'>Печать</a></td>
							<td><img src='/Styles/search.gif'></td>
							<td><a href='javascript:printPreview();'>Просмотр</a></td>
						</tr></table></td>
			</tr>
			<tr><td align='center' colSpan=7 style='FONT-SIZE:12pt'>Дебиторская задолженность</td></tr>
			<tr><td align='center' colSpan=7>по организации {0}&nbsp;за период с {1}	по {2}</td></tr>
			<tr><td colSpan=7>&nbsp;</td></tr>
			<tr class='noprint'><td  colSpan=7 >Уровень: <span class='btnO' id='b1' onclick='Level(1)' style='visibility:hidden'>1</span><span class='btnO' id='b2' onclick='Level(2)' style='visibility:hidden'>2</span><span class='btnO' id='b3' onclick='Level(3)' style='visibility:hidden'>3</span><span class='btnO' id='b4' onclick='Level(4)' style='visibility:hidden'>4</span></td></tr>
			<tr class='GridHeader GridFirstRow GridRow'>
				<td class='GridFirstCell GridCell'>Договор/Документы движения</td>
				<td class='GridCell'>Срок оплаты/ дата оплаты</td>
				<td class='GridCell'>Долг на {1}</td>
				<td class='GridCell'>В пользу {0}</td>
				<td class='GridCell'>В пользу контрагента</td>
				<td class='GridCell'>Долг на {2}</td>
				<td class='GridCell'>Просрочено</td>
				<td class='GridCell'>Дни просрочки</td></tr>
		",HttpUtility.HtmlEncode(Person1Name),this.DateFrom.ToString("dd.MM.yyyy"),this.DateTo.ToString("dd.MM.yyyy"));



//------------------------------
			int КодКонтрагента=-1000,КодДокументаДоговора=-1000,МаксДнейПросрочки;
			object КодДокументаСФ="*";
			decimal СуммаДО,Дебет,Долг=0m,СуммаДОДоговор,Просрочено;
			object МаксДнейПросрочкиObj;
			foreach(DSDebitorka.ИтогиRow r in ds.Итоги.Select("","Контрагент,Договор,КодДокументаСФ desc"))
			{
				//Контрагенты
				if(КодКонтрагента!=r.КодКонтрагента)
				{
					LevelCount = Math.Max(LevelCount,1);
					Долг=0m;
					КодКонтрагента=r.КодКонтрагента;
					GetItogKontragent(КодКонтрагента,out СуммаДО,out Дебет,out Кредит,out Просрочено);
					w.Write("<tr class='GridRow' l=1 style='BACKGROUND-COLOR: darkgray;FONT-WEIGHT: bold'>");
					w.Write("<td colspan=2 class='GridFirstCell GridCell'><img src='/styles/plus.gif' onclick='View()'>");
					RenderLinkPerson(w,КодКонтрагента.ToString());
					w.Write(HttpUtility.HtmlEncode(r.Контрагент));
					w.Write("</a></td>");

					w.Write("<td class='GridCell num'>{0}</td>",СуммаДО.ToString("N2"));
					w.Write("<td class='GridCell num'>{0}</td>",Дебет.ToString("N2"));
					w.Write("<td class='GridCell num'>{0}</td>",Кредит.ToString("N2"));
					w.Write("<td class='GridCell num'>{0}</td>",(СуммаДО+Дебет-Кредит).ToString("N2"));
					w.Write("<td class='GridCell num'>{0}</td>",Просрочено>0m?Просрочено.ToString("N2"):"&nbsp;");
					w.Write("<td class='GridCell num'>&nbsp;</td>");
					w.Write("</tr>");
				}
				//Договора
				if(КодДокументаДоговора!=r.КодДоговора)
				{
					LevelCount = Math.Max(LevelCount,2);
					КодДокументаДоговора=r.КодДоговора;
					GetItogDogovor(КодДокументаДоговора,out СуммаДОДоговор,out Дебет,out Кредит,out Просрочено);
					
					МаксДнейПросрочкиObj=ds.Итоги.Compute("max(ДнейПросрочки)","КодДоговора="+КодДокументаДоговора+" AND Просрочено > 0");
					МаксДнейПросрочки=МаксДнейПросрочкиObj==DBNull.Value?0:(int)МаксДнейПросрочкиObj;


					w.Write("<tr class='GridRow' l=2 style='display:none;BACKGROUND-COLOR:LightGrey;'>");
					w.Write("<td class='GridFirstCell GridCell' style='padding-left:20pt'><img src='/styles/plus.gif' onclick='View()'>");
					RenderLinkDoc(w,КодДокументаДоговора.ToString());
					w.Write(HttpUtility.HtmlEncode(r.Договор));
					w.Write("</a></td>");

					w.Write("<td class='GridCell num'>{0}</td>",NameTypeDays(r.ТипДней,r.Дней));
					w.Write("<td class='GridCell num'>{0}</td>",СуммаДОДоговор.ToString("N2"));
					w.Write("<td class='GridCell num'>{0}</td>",Дебет.ToString("N2"));
					w.Write("<td class='GridCell num'>{0}</td>",Кредит.ToString("N2"));
					w.Write("<td class='GridCell num'>{0}</td>",(СуммаДОДоговор+Дебет-Кредит).ToString("N2"));
					w.Write("<td class='GridCell num'>{0}</td>",Просрочено>0m?Просрочено.ToString("N2"):"&nbsp;");
					w.Write("<td class='GridCell num'>{0}</td>",(МаксДнейПросрочки>0 && Просрочено>0m)?МаксДнейПросрочки.ToString():"&nbsp;");
					w.Write("</tr>");
				}

				DSDebitorka.DocsRow []oplata = (DSDebitorka.DocsRow [])ds.Docs.Select("РеализацияОплата=1 and КодКонтрагента="+КодКонтрагента+" and КодДокументаДоговора="+r.КодДоговора+" and КодДокументаСФ="+r.КодДокументаСФ,"Дата");

				//Счета-фактуры
				LevelCount = Math.Max(LevelCount,3);

				w.Write("<tr class='GridRow' l=3 style='display:none'>");
				w.Write("<td class='GridFirstCell GridCell' style='padding-left:40pt;FONT-SIZE:7pt'>");
				if(oplata.Length>0)
					w.Write("<img src='/styles/plus.gif' onclick='View()'><nobr>");

				RenderLinkDoc(w,r.КодДокументаРеализации.ToString());
				w.Write(HttpUtility.HtmlEncode(r.ДокументРеализации));
				w.Write("</nobr></a>");
				w.Write("</td>");
				
				Долг=r.ДолгНаНачало+r.УвеличениеДолга-r.УменьшениеДолга;

				w.Write("<td class='GridCell num'>{0}</td>",r.СрокОплаты);
				w.Write("<td class='GridCell num'>&nbsp;{0}</td>",r.ДолгНаНачало.ToString("N2")); //Долг на начало
				w.Write("<td class='GridCell num'>{0}</td>",r.УвеличениеДолга.ToString("N2"));
				w.Write("<td class='GridCell num'>{0}</td>",r.УменьшениеДолга.ToString("N2"));
				w.Write("<td class='GridCell num'>{0}</td>",Долг.ToString("N2")); //Долг на конец
				w.Write("<td class='GridCell num'>{0}</td>",r.Просрочено>0m?r.Просрочено.ToString("N2"):"&nbsp;");
				w.Write("<td class='GridCell num'>{0}</td>",(r.ДнейПросрочки>0 && Долг>0m)?r.ДнейПросрочки.ToString():"&nbsp;"); //Дни просрочки
				w.Write("</tr>");


				//Документы
				foreach(DSDebitorka.DocsRow p in oplata)
				{
					LevelCount=4;
					w.Write("<tr class='GridRow' l=4 style='display:none'>");
					w.Write("<td class='GridFirstCell GridCell' style='padding-left:60pt;FONT-SIZE:7pt'><nobr>");
					RenderLinkDoc(w,p.КодДокументаПодтверждения.ToString());
					w.Write(HttpUtility.HtmlEncode(p.ДокументПодтверждения));
					w.Write("</nobr></a></td>");

					w.Write("<td class='GridCell num'>&nbsp;</td>");
					w.Write("<td class='GridCell num'>&nbsp;</td>");
					w.Write("<td class='GridCell num'>{0}</td>",p.Дебет.ToString("N2"));
					w.Write("<td class='GridCell num'>{0}</td>",p.Кредит.ToString("N2"));
					w.Write("<td class='GridCell num'>&nbsp;</td>");
					//w.Write("<td class='GridCell num'>{0}</td>",СуммаПосле.ToString("N2"));
					w.Write("<td class='GridCell num'>&nbsp;</td>");
					w.Write("<td class='GridCell num'>&nbsp;</td>");
					w.Write("</tr>");
				}

			}

			//-----------------------------------------------------------
			//Итоги
			decimal ДолгНаНачалоИтог=(decimal)ds.Итоги.Compute("sum(ДолгНаНачало)","");
			decimal УвеличениеДолгаИтог=(decimal)ds.Итоги.Compute("sum(УвеличениеДолга)","");
			decimal УменьшениеДолгаИтог=(decimal)ds.Итоги.Compute("sum(УменьшениеДолга)","");
			decimal ПросроченоИтог=(decimal)ds.Итоги.Compute("sum(Просрочено)","");



			w.Write("<tr class='GridRow' l=0 style='FONT-WEIGHT:BOLD'>");
			w.Write("<td class='GridFirstCell GridCell' style='FONT-SIZE:8pt'>Итого:</td>");
			w.Write("<td class='GridCell num'>&nbsp;</td>");
			w.Write("<td class='GridCell num'>{0}</td>",ДолгНаНачалоИтог.ToString("N2"));
			w.Write("<td class='GridCell num'>{0}</td>",УвеличениеДолгаИтог.ToString("N2"));
			w.Write("<td class='GridCell num'>{0}</td>",УменьшениеДолгаИтог.ToString("N2"));
			w.Write("<td class='GridCell num'>{0}</td>",(ДолгНаНачалоИтог+УвеличениеДолгаИтог-УменьшениеДолгаИтог).ToString("N2"));
			w.Write("<td class='GridCell num'>{0}</td>",ПросроченоИтог.ToString("N2"));
			w.Write("<td class='GridCell num'>&nbsp;</td>");
			w.Write("</tr>");
			//-----------------------------------------------------------

			
			if(LevelCount>=1)
				JS.Write("document.getElementById('b1').style.visibility='visible';");

			if(LevelCount>=2)
				JS.Write("document.getElementById('b2').style.visibility='visible';");

			if(LevelCount>=3)
				JS.Write("document.getElementById('b3').style.visibility='visible';");
		
			if(LevelCount==4)
				JS.Write("document.getElementById('b4').style.visibility='visible';");
			
			w.Write("</table>");		

		}


	}

}
