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
using System.Collections.Specialized;
using System.Xml;
namespace transactions
{
	/// <summary>
	/// Summary description for pays_search.
	/// </summary>
	public partial class pays_search : Kesco.Web.DialogPage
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
			tdColumns.Controls.Add(t);
		}
	
		protected void Page_Load(object sender, System.EventArgs e)
		{

			//if (Request.QueryString["docID"] != null)
			//	пƒокумент.Value = int.Parse(Request.QueryString["docID"]).ToString();


			
			createColumnsTable();
//			NameValueCollection nvc = (NameValueCollection)System.Configuration.ConfigurationSettings.GetConfig("mySectionGroup/mySection");
//
//			IDictionary sampleTable = (IDictionary) 
//				System.Configuration.ConfigurationSettings.GetConfig("dictionarySample");





			пƒокумент.Attributes.Add("wsdl",Global.doc_srv);
			пƒокумент.Attributes.Add("urlForm","#");

			пѕлательщик.Attributes.Add("wsdl",Global.person_srv);
			пѕлательщик.Attributes.Add("url",Global.person_search);
			пѕлательщик.Attributes["urlForm"] = Global.person_form;

			пѕолучатель.Attributes.Add("wsdl",Global.person_srv);
			пѕолучатель.Attributes.Add("url",Global.person_search);
			пѕолучатель.Attributes["urlForm"] = Global.person_form;

			п редитѕроект.Attributes.Add("wsdl",Global.bproject_srv);
			п редитѕроект.Attributes.Add("url",Global.business_project_search);

			
			пƒебетѕроект.Attributes.Add("wsdl",Global.bproject_srv);
			пƒебетѕроект.Attributes.Add("url",Global.business_project_search);

			пѕлательщик—клад.Attributes.Add("wsdl",Global.store_srv);
			пѕлательщик—клад.Attributes.Add("url",Global.store_search);
			пѕлательщик—клад.Attributes["urlForm"] = Global.store_form;
			
			пѕолучатель—клад.Attributes.Add("wsdl",Global.store_srv);
			пѕолучатель—клад.Attributes.Add("url",Global.store_search);
			пѕолучатель—клад.Attributes["urlForm"] = Global.store_form;

			п»зменил.Attributes.Add("wsdl",Global.user_srv);
			п»зменил.Attributes.Add("url",Global.user_search);
			п»зменил.Attributes["urlForm"] = Global.user_form;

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
