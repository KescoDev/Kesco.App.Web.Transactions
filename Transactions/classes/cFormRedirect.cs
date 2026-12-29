using System;
using V2=Kesco.Lib.Web.DataObjectModel.Business.V2;
namespace transactions
{
	/// <summary>
	/// Summary description for cFormRedirect.
	/// </summary>
	public class cFormRedirect:System.Web.IHttpHandler
	{
		#region IHttpHandler Members

		public void ProcessRequest(System.Web.HttpContext context)
		{

			if (context.Request.QueryString["id"] !=null)
			{
				context.Server.Transfer("finop.aspx?" + context.Request.QueryString);
			}
			else if (context.Request.QueryString["docid"] !=null)
			{
				V2.Docs.Doc dd = new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Doc(context.Request.QueryString["docid"]);
				
				if (dd._Type == "2066" || dd._Type == "2259")
				{
					V2.Docs.Payments.Payment pp  = (V2.Docs.Payments.Payment)dd;
//					if (pp._DatePay != pp._DateGet)
//						createMoneyInROAD()
				}
				else
					context.Server.Transfer("finop.aspx?" + context.Request.QueryString);
			}
		}

		public bool IsReusable
		{
			get
			{
				// TODO:  Add cFormRedirect.IsReusable getter implementation
				return false;
			}
		}

		#endregion
	}
}
