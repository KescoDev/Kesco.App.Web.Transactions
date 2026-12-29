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
using System.Data.SqlClient;
using System.Xml;

namespace transactions
{
	/// <summary>
	/// Summary description for dgColumns.
	/// </summary>
	public partial class dgColumns : Kesco.Web.DialogPage
	{


		private void createColumnsTable()
		{
			XmlElement config = (XmlElement)System.Configuration.ConfigurationSettings.GetConfig("transactionSearch/paySearch");
			HtmlTable t = new HtmlTable();
			HtmlTableRow tr;
			HtmlTableCell tc;
			for(int i=0;i<config.ChildNodes.Count;i++)
			{
				tr = new HtmlTableRow();
				if (config.ChildNodes[i].Attributes["always"]!=null && config.ChildNodes[i].Attributes["always"].Value =="1")
					tr.Disabled = true;

				tc = new HtmlTableCell();
				tc.Controls.Add(new HtmlInputCheckBox());
				tc.Controls[0].ID = "cb_"+config.ChildNodes[i].Attributes["id"].Value;
				((HtmlInputCheckBox)tc.Controls[0]).Attributes.Add("onclick","cbClick()");
				tr.Cells.Add(tc);

				tc = new HtmlTableCell();
				tc.Attributes.Add("ondragstart","fnSetInfo()");
				tc.Attributes.Add("ondragover","fnCancelDefault()");
				tc.Attributes.Add("ondrop","fnGetInfo()");
				tc.Attributes.Add("onmousedown","javascript:event.srcElement.dragDrop();");
				tc.InnerText = config.ChildNodes[i].Attributes["caption"].Value;
				tr.Cells.Add(tc);

				t.Rows.Add(tr);
			}
			
			t.ID = "tColumns";
			place.Controls.Add(t);
		}

		protected void Page_Load(object sender, System.EventArgs e)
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

		}
		#endregion
	}

	
}
