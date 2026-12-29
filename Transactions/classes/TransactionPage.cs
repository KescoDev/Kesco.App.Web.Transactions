using System;
using System.IO;
using System.Collections;
using Kesco.Lib.Web.DBManager;
using Kesco.Lib.Log;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace transactions
{
	public class TransactionPage : V3.EntityPage
	{
		protected V2.Transactions.Transaction tran;

		protected V3.Date _Data = null;

		protected V3.Doc _Osnovanie = null;
		protected V3.Doc _Sluzhebka = null;
		protected V3.Doc _PlatezhnoePoruchenie = null;
		protected V3.Doc _Podtverzhdenie = null;
		protected V3.Doc _Dogovor = null;
		protected V3.Doc _Prilozhenie = null;

		protected V3.Number _Summa = null;
		protected V3.List _Valyuta = null;
		protected V3.Number _Kolichestvo = null;
		protected V3.Resource _Resurs = null;
		protected V3.Number _SummaRub = null;
		protected V3.String _Description = null;

		protected V3.Person _PersonBefore = null;
		protected V3.Person _PersonAfter = null;
		protected V3.Sklad _SkladBefore = null;
		protected V3.Sklad _SkladAfter = null;
		protected V3.Select _BizProjectBefore = null;
		protected V3.Select _BizProjectAfter = null;


		protected override void V3_Init()
		{
			base.V3_Init();
			tran = new V2.Transactions.Transaction( entityID.ToString() );

			if( _Data != null ) _Data.V3EV_Changed += new V3.ChangedEventHandler( Data_V3EV_Changed );

			if( _PersonBefore != null ) _PersonBefore.TextChanged += new Kesco.Lib.Web.DataObjectModel.Web.V3.ChangedEventHandler( PersonBefore_TextChanged );
			if( _PersonAfter != null ) _PersonAfter.TextChanged += new Kesco.Lib.Web.DataObjectModel.Web.V3.ChangedEventHandler( PersonAfter_TextChanged );

			if( _Dogovor != null )
			{
				_Dogovor.DataSource.Type.ItemFlagsDefault = FOptItemFlags.Equals | FOptItemFlags.SameAs | FOptItemFlags.ChildOf;
				_Dogovor.DataSource.Type.Add( 2039 );
				_Dogovor.DataSource.Type.Fixed = true;
				_Dogovor.DataSource.Type.Enabled = true;
				_Dogovor.PreRender += new EventHandler( Dogovor_PreRender );
				_Dogovor.V3EV_Changed += new Kesco.Lib.Web.DataObjectModel.Web.V3.ChangedEventHandler( Dogovor_V3EV_Changed );
				_Dogovor.V3EV_BeforeSearch += new EventHandler( Dogovor_V3EV_BeforeSearch );
			}
		}


		protected override void V3_ProcessClientCommand( string name )
		{
			switch( name )
			{
				case "Save":
					Save( ElCmd.GetAttribute( "arg0" ) );
					break;
				default:
					base.V3_ProcessClientCommand( name );
					break;
			}
		}


		protected virtual void CheckBeforeSave( Hashtable ht )
		{
		}


		private void Save( string check )
		{
			if( check.Equals( "1" ) ) //проверка данных перед сохранением
			{
				Hashtable ht = new Hashtable();
				CheckBeforeSave( ht );

				//if (RPLog.DilogRequred)
				if( ht.Count > 0 )
				{
					StringWriter w = new StringWriter();
					bool critical = false;
					RenderOnCheckNotifications( w, ht, ref critical );

					if( critical ) V3CS_Alert( w.ToString() + "\nСохранение транзакции невозможно." );
					else JS.Write( "if(confirm({0}))doSrvCmd('Save','0');", AddJSArg( w.ToString() + "\nВы уверены что хотите сохранить транзакцию?" ) );
					return;
				}
			}

			tran.Save();
			V3CS_Navigate( Request.Url.AbsolutePath + "?id=" + tran._ID );
		}

		#region PreRender

		private void Dogovor_PreRender( object sender, EventArgs e )
		{
			if( tran._DocDogovor.Length == 0 )
				_Dogovor.BackColor = V3.KescoControl.EmergencyColor;

			if( tran._DocDogovor.Length == 0 )
			{
				_Dogovor.ValueText = "";
				return;
			}

			V2.Docs.Dogovora.Dogovor dg = tran.DocDogovor;
			if( dg.Unavailable )
			{
				_Dogovor.Ntf.Add( NTF_NotAvailable );
				_Dogovor.ValueText = "#" + dg.ID;
			}
			else
			{
				if( dg.DataUnavailable )
					_Dogovor.Ntf.Add( NTF_DocHasNotEForm );
				if( !dg.SignedByRole( V2.Corporate.Role._АдминистраторДоговоров ) )
					_Dogovor.Ntf.Add( NTF_DogovorIsNotSignedByAdministrator );

				try
				{
					if( dg.DataUnavailable || dg._ValidFrom.Length == 0 || dg._ValidTill.Length == 0 )
						_Dogovor.Ntf.Add( "невозможно проверить сроки действия договора" );
					else if( !dg.IsValidAt( tran.Date ) ) _Dogovor.Ntf.Add( string.Format( NTF_NotValidAt, tran.Date.ToString( "dd.MM.yyyy" ) ) );
				}
				catch( Exception ex )
				{
					Kesco.Lib.Log.Logger.WriteEx( new DetailedException( "невозможно проверить сроки действия договора", ex ) );

					_Dogovor.Ntf.Add( "невозможно проверить сроки действия договора" );
				}
				_Dogovor.ValueText = dg.FullName;
			}
		}

		#endregion

		private void Data_V3EV_Changed( V3.KescoControl sender, V3.ChangedEventArgs e )
		{
			//RefreshView();
		}


		private void PersonBefore_TextChanged( Kesco.Lib.Web.DataObjectModel.Web.V3.KescoControl sender, Kesco.Lib.Web.DataObjectModel.Web.V3.ChangedEventArgs e )
		{
			if( e.NewValue.Length > 0 && e.NewValue.Equals( _PersonAfter.ValueText ) )
				_PersonBefore.CancelSearch = true;
		}


		private void PersonAfter_TextChanged( Kesco.Lib.Web.DataObjectModel.Web.V3.KescoControl sender, Kesco.Lib.Web.DataObjectModel.Web.V3.ChangedEventArgs e )
		{
			if( e.NewValue.Length > 0 && e.NewValue.Equals( _PersonBefore.ValueText ) )
				_PersonAfter.CancelSearch = true;
		}


		private void Dogovor_V3EV_BeforeSearch( object sender, EventArgs e )
		{
			_Dogovor.DataSource.Person.Clear();
			if( tran._PersonBefore.Length > 0 ) _Dogovor.DataSource.Person.Add( int.Parse( tran._PersonBefore ) );
			if( tran._PersonAfter.Length > 0 ) _Dogovor.DataSource.Person.Add( int.Parse( tran._PersonAfter ) );
			_Dogovor.DataSource.Person.Enabled = ( _Dogovor.DataSource.Person.Count > 0 );
		}


		private void Dogovor_V3EV_Changed( V3.KescoControl sender, V3.ChangedEventArgs e )
		{
			if( e.OldValue.Equals( e.NewValue ) ) return;

			tran._DocDogovor = e.NewValue;

			if( tran._DocDogovor.Length > 0 )
			{
				V2.Docs.Dogovora.Dogovor d = tran.DocDogovor;
				if( !d.Unavailable && !d.DataUnavailable )
				{
					//устанавливаем параметры, если они не установлены
					if( tran._PersonBefore.Length == 0 ) tran._PersonBefore = d._Person1;
					if( tran._PersonAfter.Length == 0 ) tran._PersonAfter = d._Person2;
					if( tran._StoreBefore.Length == 0 && tran._PersonBefore.Equals( d._Person1 ) ) tran._StoreBefore = d._Sklad1;
					if( tran._StoreAfter.Length == 0 && tran._PersonAfter.Equals( d._Person2 ) ) tran._StoreAfter = d._Sklad2;
				}
			}

			_PersonBefore.RefreshRequired = true;
			_PersonAfter.RefreshRequired = true;
			_SkladBefore.RefreshRequired = true;
			_SkladAfter.RefreshRequired = true;
		}


		protected void RenderButtons( TextWriter w )
		{
			if( !IsPrintVersion ) RenderSaveButton( w );
			if( !IsPrintVersion ) RenderRefreshButton( w );
			if( !IsPrintVersion && helpUrl != null && helpUrl.Length > 0 ) RenderHelpButton( w );
		}


		private void RenderSaveButton( System.IO.TextWriter w )
		{
			w.Write( "<input type=\"button\" style=\"BACKGROUND: buttonface url(/Styles/save.gif) no-repeat left center; height:25px\" id=\"btSave\" onclick=\"if(document.activeElement==this) " );
			w.Write( "doSrvCmd('Save','1');" );
			w.Write( "\" value=\"  Сохранить\">" );
		}


		private void RenderRefreshButton( System.IO.TextWriter w )
		{
			w.Write( "<input type=\"button\" style=\"BACKGROUND: buttonface url(/Styles/refresh.gif) no-repeat left center; height:25px\" id=\"btRefresh\" onclick=\"if(document.activeElement==this) " );
			w.Write( "doSrvCmd('RefreshView');" );
			w.Write( "\" value=\"  Обновить\" title=\"Обновляется внешний вид, перерасчитываются предупреждения под полями. Данные не обновляются.\">" );
		}


		new private void RenderHelpButton( System.IO.TextWriter w )
		{
			w.Write( "<input type=\"button\" style=\"BACKGROUND: buttonface url(/Styles/information.gif) no-repeat left center; height:25px\" id=\"btRefresh\" onclick=\"if(document.activeElement==this) " );

			RenderJSOpenHelp( w );
			w.Write( "\" value=\"  Справка\">" );
		}
	}
}