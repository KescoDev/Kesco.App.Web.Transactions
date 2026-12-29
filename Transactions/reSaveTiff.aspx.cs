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
using System.Collections.Specialized;
namespace transactions
{
	/// <summary>
	/// Summary description for reSaveTiff.
	/// </summary>
	public class reSaveTiff : System.Web.UI.Page
	{
		protected System.Web.UI.HtmlControls.HtmlInputText path;
		protected System.Web.UI.HtmlControls.HtmlTextArea sql;
		protected System.Web.UI.HtmlControls.HtmlInputText ids;
	
		private void Page_Load(object sender, System.EventArgs e)
		{
//			path.Value = path.Value;
//
//			bool debug = (Request.QueryString["debug"]!=null);
//			
//
//			
//			if (IsPostBack)
//			{
//
//				string[] id = null;
//				if (sql.Value.Length>0)
//					id = getIds();
//				if (ids.Value.Length>0 && id==null)
//					id = ids.Value.Split(',');
//                
//				if (id==null) return;
//				TiffImageControl.ImageControl c = new TiffImageControl.ImageControl();
//				c.ShowThumbPanel = false;
//				if (debug) Response.Write("Начало.");
//				for(int i=0;i<id.Length;i++)
//				{
//					if (!System.IO.File.Exists(path.Value+ id[i] +".tif")) 
//					{
//						if (debug) Response.Write(path.Value+ id[i] +".tif" + " ненайден.<br>");
//						continue;
//					}
//					c.FileName = path.Value+ id[i] +".tif";
//					c.Page=1;
//					System.Drawing.Imaging.PixelFormat cpf = c.GetPageImageFormat();
//					if (debug) Response.Write(cpf.ToString() + " <br>");
//					for(int j=0;cpf == System.Drawing.Imaging.PixelFormat.Undefined;++j)
//					{
//						if (j==0 && debug) Response.Write(path.Value+ id[i] +".tif" + " 0<BR>");
//						if (j%500==0 && debug) Response.Write(path.Value+ id[i] +".tif" + " jjj<BR>");
//						if(j > 50000) break;
//					}
//					
//					if(cpf != System.Drawing.Imaging.PixelFormat.Format8bppIndexed && cpf != System.Drawing.Imaging.PixelFormat.Format1bppIndexed && cpf != System.Drawing.Imaging.PixelFormat.Undefined)
//					{
//						c.SaveAs(c.FileName);
//						if (debug) Response.Write(path.Value+ id[i] +".tif" + " сохранили.<br>");
//					}
//					else
//					{
//						if (debug && cpf == System.Drawing.Imaging.PixelFormat.Format8bppIndexed ) Response.Write(path.Value+ id[i] +".tif" + " 8bit<br>");
//						if (debug && cpf == System.Drawing.Imaging.PixelFormat.Format1bppIndexed ) Response.Write(path.Value+ id[i] +".tif" + " 1bit<br>");
//						if (debug && cpf == System.Drawing.Imaging.PixelFormat.Undefined ) Response.Write(path.Value+ id[i] +".tif" + " неопределён<br>");
//					}
//				}
//			}
		}

		private string[] getIds()
		{
			string[] ids = null;
			SqlConnection cn = new SqlConnection(Kesco.Settings.DS_document);
			SqlCommand cm= cn.CreateCommand();
			cm.CommandText = sql.Value;
			cm.Connection.Open();
			SqlDataReader dr = null;
			StringCollection col = new StringCollection();
			try
			{
				dr = cm.ExecuteReader();

				while(dr.Read())
					col.Add(dr[0].ToString());

			}
			finally
			{
				if (dr!=null) dr.Close();
				cn.Close();
			}
			ids = Kesco.Business.V2.Entity.Collection2Str(col).Split(',');
			return ids;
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
