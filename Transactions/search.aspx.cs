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
using Kesco.Lib.Web.Corporate;
using System.Reflection;

namespace transactions
{
	/// <summary>
	/// Summary description for p_search.
	/// </summary>
	public partial class p_search  : Kesco.Web.DialogPage
	{
	
	
		private bool isFinansist = false;
        protected string styles_cache = "";
        protected string version = "";
        protected string domain = "";
        public bool IsFinansist
		{
			get
			{
				return isFinansist;
			}
			set
			{
				isFinansist = value;
			}
		}

		protected void Page_Load(object sender, System.EventArgs e)
		{
            styles_cache = Global.styles_cache;
            version = Kesco.Lib.Web.DataObjectModel.Env.Version;
            domain = Global.domain;
            if (Global._currentRoles(Global._rolesForBProject)) IsFinansist = true;

			ÔTransactionDocument.Attributes.Add("wsdl","http://" + Request.Url.Host + Request.Url.Segments[0] + Request.Url.Segments[1] + "docs/srv.asmx");
			ÔTransactionDocument.Attributes.Add("urlForm","#");

			//ÔTransactionType.Attributes.Add("wsdl","http://test.kescom.com/transactionTypes/srv.asmx");
			//ÔTransactionType.Attributes.Add("url","http://test.kescom.com/transactionTypes/search.aspx");

			ÔTransactionPersonB.Attributes.Add("wsdl",Global.person_srv);
			ÔTransactionPersonB.Attributes.Add("url",Global.person_search + "&_PersonWhereSearch=1");
			ÔTransactionPersonB.Attributes["urlForm"] = Global.person_form;

			ÔTransactionPersonA.Attributes.Add("wsdl",Global.person_srv);
			ÔTransactionPersonA.Attributes.Add("url",Global.person_search + "&_PersonWhereSearch=1");
			ÔTransactionPersonA.Attributes["urlForm"] = Global.person_form;

			ÔTransactionProjectB.Attributes.Add("wsdl",Global.bproject_srv);
			ÔTransactionProjectB.Attributes.Add("url",Global.business_project_search);

			
			ÔTransactionProjectA.Attributes.Add("wsdl",Global.bproject_srv);
			ÔTransactionProjectA.Attributes.Add("url",Global.business_project_search);

			ÔTransactionStoreB.Attributes.Add("wsdl",Global.store_srv);
			ÔTransactionStoreB.Attributes.Add("url",Global.store_search);
			ÔTransactionStoreB.Attributes["urlForm"] = Global.store_form;
			
			ÔTransactionStoreA.Attributes.Add("wsdl",Global.store_srv);
			ÔTransactionStoreA.Attributes.Add("url",Global.store_search);
			ÔTransactionStoreA.Attributes["urlForm"] = Global.store_form;

			ÔTransactionChange.Attributes.Add("wsdl",Global.user_srv);
			ÔTransactionChange.Attributes.Add("url",Global.user_search);
			ÔTransactionChange.Attributes["urlForm"] = Global.user_form;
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
	}
}
