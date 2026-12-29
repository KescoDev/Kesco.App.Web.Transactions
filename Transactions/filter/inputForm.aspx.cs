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

namespace transactions.filter
{
	/// <summary>
	/// Summary description for inputForm.
	/// </summary>
	public class inputForm : Kesco.Web.DialogPage
	{
		protected System.Web.UI.HtmlControls.HtmlInputHidden btree_ctrl;
	
		private void Page_Load(object sender, System.EventArgs e)
		{
			btree_ctrl.Attributes.Add("wsdl",Global.bproject_srv);
			btree_ctrl.Attributes.Add("url",Global.business_project_search);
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
			this.Load += new System.EventHandler(this.Page_Load);

		}
		#endregion
	}
}
