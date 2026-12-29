using System.Data.SqlClient;


namespace transactions
{
	public class ListQuery:IQuery
	{
		public System.Data.SqlClient.SqlCommand CreateCommand(System.Collections.Specialized.NameValueCollection queryString)
		{
			SqlCommand cm = new SqlCommand();

			cm= new SqlCommand(@"
SELECT Транзакции.КодТранзакции,
	Транзакции.Дата,
	пл.Кличка as Отправитель,
	пол.Кличка as Получатель,
	ISNULL('Кп.' + пДО.БизнесПроект + ' <br> ','Кп. <...> <br> ') + ISNULL('Дп.' + пПосле.БизнесПроект,'Дп. <...>') as Проект,
	ISNULL(пДО.БизнесПроект,'<...>') as КредитПроект,
	ISNULL(пПОСЛЕ.БизнесПроект,'<...>') as ДебетПроект,
	вал.ЕдиницаРус as Единица,
	'<--Документ с кодом №' + convert(varchar(20),Транзакции.КодДокументаОснования) + '-->' as Документ,
	транзакции.Примечание <%summColumns%>
FROM Транзакции
	LEFT OUTER JOIN Справочники.dbo.vwБизнесПроекты пДО ON пДО.КодБизнесПроекта = кодБизнесПроектаДо
	LEFT OUTER JOIN Справочники.dbo.vwБизнесПроекты пПосле ON пПосле.КодБизнесПроекта = кодБизнесПроектаПосле
	INNER JOIN Справочники.dbo.vwЛица пл ON пл.КодЛица = Транзакции.КодЛицаДо
	INNER JOIN Справочники.dbo.vwЛица пол ON пол.КодЛица = Транзакции.КодЛицаПосле
	INNER JOIN Справочники.dbo.Ресурсы вал ON вал.КодРесурса = Транзакции.КодВалюты
");

			//doGroup(ref cm);
			string searchStr = dgSearch.makeFilter();
			cm.CommandText += (searchStr=="")?"":" WHERE " + searchStr;

			cm.CommandText = cm.CommandText.Replace("<%summColumns%>",", транзакции.сумма, транзакции.суммаруб");

			cm.Connection = new SqlConnection(Global.DS_document);
			return cm;
		}

	}
}
