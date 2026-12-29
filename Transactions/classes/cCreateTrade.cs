using System;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
namespace transactions
{
	public class cCreateTrade:System.Web.IHttpHandler
	{
		#region IHttpHandler Members

		public void ProcessRequest(System.Web.HttpContext context)
		{
			if (context.Request.QueryString["id"] ==null) return;

			V2.Docs.Doc dd = new V2.Docs.Doc(context.Request.QueryString["id"]);

			if (dd.Unavailable || dd.DataUnavailable) throw new Exception("Недоступны данные для документа №"+ dd._ID);
			V2.Transactions.Transaction.clearByDocPodtverzhdenie(dd._ID);
			switch(dd._Type)
			{
				case Kesco.Lib.Web.DocTypes.DocType._TTN:
					createTTN(dd._ID);
					break;
				case Kesco.Lib.Web.DocTypes.DocType._ActUSL:
					createAktUslug(dd._ID);
					break;
			}

			context.Response.Write("Операция прошла успешно!!<BR>");
			context.Response.Write("<a href=\"javascript:window.opener = this; window.close();\">Закрыть окно</а>");
		}

		private void createTTN(string id)
		{
			V2.Docs.SCH.Nakladnaya n = new V2.Docs.SCH.Nakladnaya(id);

			V2.Transactions.Transaction t;
			if (n.MrisSales !=null)
				foreach(V2.Docs.MRIS.Sale s in n.MrisSales)
				{
					t = new V2.Transactions.Transaction("0");
					t._Date = n._Date;
					t._Type = V2.Transactions.TransactionType._Realizatsiya;

					t._PersonBefore = n._Postavschik;
					t._PersonAfter = n._Platelschik;

					t._BusinessProjectBefore =  n.Postavschik._BProject;
					t._BusinessProjectAfter =  n.Platelschik._BProject;

					t._StoreBefore = s._SkladFrom;
					t._StoreAfter = s._SkladTo;
					
					t._Resource = s._Resource;
					t._Quantity = s._Kolichestvo;
					
					t._Currency = n._Currency;
					t._Summ = s._Vsego;


					t._SummRUB = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(V2.Resources.Currency.MoneyConverter(n._Currency,"183",s._Vsego,n.Date, 2), 2);


					t._DocDogovor = n._Dogovor;
					t._DocPrilozhenie = n._Prilozhenie;
					t._DocPodtverzhdenie = n._ID;

					t._Description = n._Description;

					t.Save();
				}


			if (n.Usls !=null)
				foreach(V2.Docs.USL.FactUsl u in n.Usls)
				{
					t = new V2.Transactions.Transaction("0");
					t._Date = n._Date;
					t._Type = V2.Transactions.TransactionType._Realizatsiya;

					t._PersonBefore = n._Postavschik;
					t._PersonAfter = n._Platelschik;

					t._BusinessProjectBefore =  n.Postavschik._BProject;
					t._BusinessProjectAfter =  n.Platelschik._BProject;


					t._Resource = u._Resource;
					t._Quantity = u._Kolichestvo;
					
					t._Currency = n._Currency;
					t._Summ = u._Vsego;
					
					t._SummRUB = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(V2.Resources.Currency.MoneyConverter(n._Currency,"183",u._Vsego,n.Date, 2), 2);


					t._DocDogovor = n._Dogovor;
					t._DocPrilozhenie = n._Prilozhenie;
					t._DocPodtverzhdenie = n._ID;

					t._Description = n._Description;

					t.Save();
				}
		}

		private void createAktUslug(string id)
		{
			V2.Docs.AKTS.AktUsl a = new V2.Docs.AKTS.AktUsl(id);

			V2.Transactions.Transaction t;

			if (a.Usls !=null)
				foreach(V2.Docs.USL.FactUsl u in a.Usls)
				{
					t = new V2.Transactions.Transaction("0");
					t._Date = a._Date;
					t._Type = V2.Transactions.TransactionType._Realizatsiya;

					t._PersonBefore = a._Ispolnitel;
					t._PersonAfter = a._Zakazchik;

					t._BusinessProjectBefore =  a.Ispolnitel._BProject;
					t._BusinessProjectAfter =  a.Zakazchik._BProject;

					t._Resource = u._Resource;
					t._Quantity = u._Kolichestvo;
					
					t._Currency = a._Currency;
					t._Summ = u._Vsego;
					
					t._SummRUB = Kesco.Lib.Web.ConvertExtention.Convert.Decimal2Str(V2.Resources.Currency.MoneyConverter(a._Currency,"183",u._Vsego,a.Date, 2), 2);

					t._DocDogovor = a._Dogovor;
					t._DocPrilozhenie = a._Prilozhenie;
					t._DocPodtverzhdenie = a._ID;

					t._Description = a._Description;

					t.Save();
				}
		}


		public bool IsReusable
		{
			get { return false; }
		}

		#endregion
	}
}
