using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Kesco;
using Kesco.Lib.Log;


namespace transactions
{
	public class Global : System.Web.HttpApplication
	{
		public static string _rolesForBProject = "71,72,73,74,75,76";

		public static string styles = System.Configuration.ConfigurationSettings.AppSettings[ "URI_styles" ];

        public static string styles_cache = System.Configuration.ConfigurationSettings.AppSettings["URI_styles_cache"];
        
        public static string DS_document = System.Configuration.ConfigurationSettings.AppSettings[ "DS_doc" ];
		public static string DS_person = System.Configuration.ConfigurationSettings.AppSettings[ "DS_person" ];

		public static string user_srv = System.Configuration.ConfigurationSettings.AppSettings[ "URI_user_srv" ];
		public static string person_srv = System.Configuration.ConfigurationSettings.AppSettings[ "URI_person_srv" ];
		public static string resource_srv = System.Configuration.ConfigurationSettings.AppSettings[ "URI_resource_srv" ];
		public static string store_srv = System.Configuration.ConfigurationSettings.AppSettings[ "URI_store_srv" ];
		public static string doc_srv = System.Configuration.ConfigurationSettings.AppSettings[ "URI_doc_srv" ];
		public static string bproject_srv = System.Configuration.ConfigurationSettings.AppSettings[ "URI_bproject_srv" ];
		public static string cashflowitem_srv = System.Configuration.ConfigurationSettings.AppSettings[ "URI_cashflowitem_srv" ];

		public static string person_form = System.Configuration.ConfigurationSettings.AppSettings[ "URI_person_form" ];
		public static string store_form = System.Configuration.ConfigurationSettings.AppSettings[ "URI_store_form" ];
		public static string user_form = System.Configuration.ConfigurationSettings.AppSettings[ "URI_user_form" ];
		public static string doc_form = System.Configuration.ConfigurationSettings.AppSettings[ "URI_doc_form" ];
		public static string cashflowitem_form = System.Configuration.ConfigurationSettings.AppSettings[ "cashflowitem_form" ];

		public static string storeOrder = System.Configuration.ConfigurationSettings.AppSettings[ "URI_store_rptplan" ];
		public static string rpt_PaysExtraction = System.Configuration.ConfigurationSettings.AppSettings[ "rpt_PaysExtraction" ];

		public static string resource_search
		{
			get { return System.Configuration.ConfigurationSettings.AppSettings[ "URI_resource_search" ] + "?return=1"; }
		}

		public static string person_search
		{
			get { return System.Configuration.ConfigurationSettings.AppSettings[ "URI_person_search" ] + "?clid=22&return=1"; }
		}

		public static string business_project_search
		{
			get { return System.Configuration.ConfigurationSettings.AppSettings[ "URI_bproject_search" ] + "?clid=24&return=1"; }
		}

		public static string store_search
		{
			get { return System.Configuration.ConfigurationSettings.AppSettings[ "URI_store_search" ] + "?clid=23&return=1"; }
		}

		public static string user_search
		{
			get { return System.Configuration.ConfigurationSettings.AppSettings[ "URI_user_search" ] + "?return=1"; }
		}

		public static string domain
		{
			get
			{
				string d = ConfigurationSettings.AppSettings[ "domain" ];
				if( d == null || d.Length == 0 )
				{
					string ex = "В web.config отсутствует параметр 'domain'";
					throw new Exception( ex );
				}
				return d;
			}
		}

		public static bool _currentRoles( string roles )
		{
			bool ret = false;
			SqlDataAdapter da = null;
			DataTable dt = new DataTable( "roles" );

			try
			{
				string[] _roles = roles.Split( ',' );
				da = new SqlDataAdapter( "SELECT * FROM Инвентаризация.dbo.fn_ТекущиеРоли() WHERE КодРоли IN(" + roles + ")", DS_person );
				da.Fill( dt );

				for( int i = 0; i < dt.Rows.Count; i++ )
				{
					for( int j = 0; j < _roles.Length; j++ )
						if( int.Parse( _roles[ j ] ) == int.Parse( dt.Rows[ i ][ "КодРоли" ].ToString() ) )
						{
							ret = true;
							break;
						}
					if( ret ) break;
				}
			}
			
			catch( Exception ex )
			{
				throw new Kesco.Lib.Log.DetailedException( "Ошибка при получении текущих ролей", ex, da.SelectCommand );
			}

			return ret;
		}

		protected void Application_Start( Object sender, EventArgs e )
		{
			
            //первоначальная инициализация приложения
            LogModule log = new LogModule(Kesco.Lib.Web.Config.Settings.appName);
            log.Init(Kesco.Lib.Web.Config.Settings.smtpServer, Kesco.Lib.Web.Config.Settings.email_Support);
            log.OnDispose += new DisposeEventHandler(log_OnDispose);
            Kesco.Lib.Log.Logger.Init(log);

            Kesco.Lib.Web.Config.Env.DBM_Config = new Kesco.Lib.Web.Config.ConfigModule();
            Kesco.Lib.Web.Corporate.Env.DBM_Corporate = new Kesco.Lib.Web.Corporate.CorporateModule();

		    Kesco.Lib.Web.DataObjectModel.Env.Themes = new Kesco.Lib.Web.DataObjectModel.Business.V2.Themes.ThemesModule();
            Kesco.Lib.Web.DataObjectModel.Env.BProjects = new Kesco.Lib.Web.DataObjectModel.Business.V2.BProjects.BProjectsModule();
            Kesco.Lib.Web.DataObjectModel.Env.Resources = new Kesco.Lib.Web.DataObjectModel.Business.V2.Resources.ResourcesModule();
            Kesco.Lib.Web.DataObjectModel.Env.Buh = new Kesco.Lib.Web.DataObjectModel.Business.V2.Buh.BuhModule();
            Kesco.Lib.Web.DataObjectModel.Env.Corporate = new Kesco.Lib.Web.DataObjectModel.Business.V2.Corporate.CorporateModule();
            Kesco.Lib.Web.DataObjectModel.Env.Docs = new Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.DocsModule();
            Kesco.Lib.Web.DataObjectModel.Env.BLines = new Kesco.Lib.Web.DataObjectModel.Business.V2.BudgetLines.BudgetLineModule();
            Kesco.Lib.Web.DataObjectModel.Env.Persons = new Kesco.Lib.Web.DataObjectModel.Business.V2.Persons.PersonsModule();
            Kesco.Lib.Web.DataObjectModel.Env.CashFlowItems = new Kesco.Lib.Web.DataObjectModel.Business.V2.CashFlowItems.CFIModule();
            
		}


		private void log_OnDispose(LogModule sender)
		{
            sender.Init(Kesco.Lib.Web.Config.Settings.smtpServer, Kesco.Lib.Web.Config.Settings.email_Support);
		}


		protected void Session_Start( Object sender, EventArgs e )
		{
		}


		protected void Application_BeginRequest( Object sender, EventArgs e )
		{
			if( Request.Url.Host.IndexOf( domain ) == -1 )
			{
				UriBuilder uriBuilder = new UriBuilder( Request.Url );
				uriBuilder.Host = Server.MachineName + "." + domain;
				Response.Redirect( uriBuilder.Uri.ToString(), false );
			}
		}


		protected void Application_EndRequest( Object sender, EventArgs e )
		{
		}


		protected void Application_AuthenticateRequest( Object sender, EventArgs e )
		{
		}


		protected void Application_Error( Object sender, EventArgs e )
		{
			Exception ex = Server.GetLastError();
			Kesco.Lib.Log.Logger.WriteEx( ex );
		}


		protected void Session_End( Object sender, EventArgs e )
		{
		}


		protected void Application_End( Object sender, EventArgs e )
		{
		}
	}
}