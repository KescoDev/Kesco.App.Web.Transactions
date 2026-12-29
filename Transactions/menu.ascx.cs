using System;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using System.Text.RegularExpressions;

namespace transactions
{


	/// <summary>
	///		Summary description for Menu.
	/// </summary>
	public partial class m : System.Web.UI.UserControl
	{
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
		///		Required method for Designer support - do not modify
		///		the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.ID = "m";

		}
		#endregion

		private bool isFinansist = false;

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

			if (Global._currentRoles(Global._rolesForBProject)) IsFinansist = true;

			if (Request.QueryString["toolBar"] != null || Request.QueryString["docView"] != null || IsFinansist == false)
			{
				//mnu.Visible =false;
				tblMenu.Visible = false;
				return;
			}

			

//			mnu.UserData = "Presage:Keygening Company:2020340076";
//			mnu.BackgroundColor = "#F1F1F1";
//			
//			//mnu.BackgroundImage = Global.styles + "MenuBackground.gif";
//			//	mnu.ClearPixelImage = Global.styles + "ClearPixel.gif";
//			mnu.DisabledTextColor = "#a5a6a6";
//			mnu.Effect = Coalesys.WebMenu.EffectConstants.None ;
//			
//			mnu.InnerHighlightColor = "#F9F8F7";
//			mnu.InnerShadowColor = "#F9F8F7";
//			mnu.OuterHighlightColor = "#666666";
//			
//			mnu.PopupIcon = Global.styles + "Popup.gif";
//
//			mnu.ScrollDownActiveImage = Global.styles + "ScrollDownActive.gif";
//			mnu.ScrollDownEnabledImage = Global.styles + "ScrollDownEnabled.gif";
//			mnu.ScrollUpActiveImage = Global.styles + "ScrollUpActive.gif";
//			mnu.ScrollUpEnabledImage = Global.styles + "ScrollUpEnabled.gif";
//			mnu.SelectedColor = "#B6BDD2";
//			mnu.SelectedPopupIcon = Global.styles + "Popup.gif";
//			mnu.SelectedTextColor = "#000000";
//
//
//			Coalesys.WebMenu.Group g;
//			Coalesys.WebMenu.Item i;
//			g=mnu.Groups.Add();
//			g.Caption="Поиск..";
//			//g.DownLevelURL = "search.aspx";
//			i = g.Items.Add();
//			i.Caption = "фин. операции";
//			i.IconImage = Global.styles + "money.gif";
//			i.URL = "search.aspx";
//
////			i = g.Items.Add();
////			i.Caption = "поставки";
////			i.IconImage = Global.styles + "SkladServices.gif";
////			i.URL = "supp_search.aspx";
//
//
//			g=mnu.Groups.Add();
//			g.Caption="Создать...";
//			i = g.Items.Add();
//			i.Caption = "фин. операцию";
//			i.IconImage = Global.styles + "money.gif";
//			i.URL = "finop.aspx";
//
////			i = g.Items.Add();
////			i.Caption = "Поставку";
////			i.IconImage = Global.styles +"SkladServices.gif";
////			i.URL = "supplies.aspx";
////
////			i = g.Items.Add();
////			i.Caption = "Продажу валюты";
////			i.IconImage = Global.styles +"ExchangeRate.gif";
////			i.URL = "exchange.aspx";
//
//			g=mnu.Groups.Add();
//			g.Caption="Отчёты по фин. операциям...";
//			i = g.Items.Add();
//			i.Caption = "Выписка по оплатам";
//			i.IconImage = Global.styles + "money.gif";
//			i.URL = "extraction.aspx";
//			//i = g.Items.Add();
//			//i.Caption = "Cверка расчетов между контрагентами ";
//			//i.IconImage = Global.styles + "Calc.gif";
//			//i.URL = "VzSverka.aspx";
//
//			
//
//
////			i = g.Items.Add();
////			i.Caption = "Неоплаченые заявки";
////			i.IconImage = Global.styles + "money.gif";
////			i.URL = "unpayed.aspx";
//
//			
//			mnu.MenuBar.ShowOnMouseOver=true;
//			mnu.MenuBar.BackgroundColor="#F1F1F1";
//			mnu.MenuBar.AbsoluteDockEnabled=true;			
//			mnu.MenuBar.AbsoluteDragEnabled = false;
//			//	mnu.MenuBar.BorderSize = 0;			
//			mnu.MenuBar.DisplayMode = Coalesys.WebMenu.DisplayModeConstants.Horizontal;
//			mnu.MenuBar.HoverColor = "#B6BDD2";
//			mnu.MenuBar.HoverHighlightColor = "#0A246A";
//			mnu.MenuBar.HoverShadowColor = "#0A246A";
//
//			mnu.ItemFont.PaddingLeft = 3;
//			mnu.ItemFont.PaddingRight=0;
		
		
			// Put user code to initialize the page here
		}

	}
}
