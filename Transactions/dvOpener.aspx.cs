using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using V3=Kesco.Lib.Web.DataObjectModel.Web.V3;
namespace transactions
{
	/// <summary>
	/// Summary description for dvOpener.
	/// </summary>
	public partial class dvOpener : V3.Page
	{
		protected override void V3_Init()
		{
			
			base.V3_Init ();
			if (Request.QueryString["id"]!=null)
				OpenDoc(Request.QueryString["id"],new System.Threading.ThreadStart(MyClose));
			
		}
		void MyClose()
		{
			V3CS_Close(false);
		}
	}
}
