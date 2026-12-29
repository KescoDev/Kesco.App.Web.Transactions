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
using System.Xml;

namespace transactions.filter
{
	/// <summary>
	/// Summary description for form.
	/// </summary>
	public class form : Kesco.Web.DialogPage
	{
		protected System.Web.UI.HtmlControls.HtmlGenericControl place;

		private void createColumnsTable()
		{
			XmlElement config = (XmlElement)System.Configuration.ConfigurationSettings.GetConfig("transactionSearch/filter");
			HtmlTable t = new HtmlTable();
			HtmlTableRow tr;
			HtmlTableCell tc;
			for(int i=0;i<config.ChildNodes.Count;i++)
			{
				tr = new HtmlTableRow();

				tc = new HtmlTableCell();
				if (config.ChildNodes[i].Attributes["url"] != null) tc.Attributes.Add("url",config.ChildNodes[i].Attributes["url"].Value);
				if (config.ChildNodes[i].Attributes["listValues"] != null) tc.Attributes.Add("listValues",config.ChildNodes[i].Attributes["listValues"].Value);
				tc.Attributes.Add("sType",config.ChildNodes[i].Attributes["sType"].Value);
				tc.Attributes.Add("columnName",config.ChildNodes[i].Attributes["columnName"].Value);

				tc.Controls.Add(new LiteralControl("<input type=checkbox onclick='cbClick()' id='"+ config.ChildNodes[i].Attributes["id"].Value +"'>"));
				tr.Cells.Add(tc);

				tc = new HtmlTableCell();
				tc.InnerText = config.ChildNodes[i].Attributes["name"].Value;
				tr.Cells.Add(tc);

				t.Rows.Add(tr);
			}
			
			t.ID = "tColumns";
			place.Controls.Add(t);
		}

		private void Page_Load(object sender, System.EventArgs e)
		{
			
			createColumnsTable();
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
