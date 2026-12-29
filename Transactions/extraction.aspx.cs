using System;
using System.Data;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.IO;
using Kesco;
using Kesco.Lib.Web.DataObjectModel.Business.V2;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using transactions;
using System.Text;
using Kesco.Lib.Web.Entities;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;

namespace paysExtraction
{
	public partial class extraction : Page
	{
		public delegate void D1();

		public class X
		{
			private Binder binder;
			private D1 refreshDelegate;

			public void D(KescoControl sender, ChangedEventArgs e)
			{
				binder.Value = CollectionSelectChanged(sender, e, binder.Value);
				refreshDelegate();
			}

			private string CollectionSelectChanged(KescoControl sender, ChangedEventArgs e, string _ids)
			{
				Select kesSel = (Select) sender;
				StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_ids);
				if (!col.Contains(e.NewValue)) col.Add(e.NewValue);
				kesSel.Value = "";
				kesSel.ValueText = "";
				return Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
			}


			public X(Binder binder, D1 refreshDelegate)
			{
				this.binder = binder;
				this.refreshDelegate = refreshDelegate;
			}
		}


		public fltr f;
		public bool errAccess;

        V3.Dso4Select.Simple dsoOrg;
		
		private void GetFinRoles(DataTable dt)
		{
			SqlDataAdapter da = null;
			try
			{
				errAccess=false;
				da = new SqlDataAdapter(@"
SELECT DISTINCT  од“ипаќтчЄтаѕо—кладам,“ипќтчЄтаѕо—кладам 
FROM “ипыќтчЄтовѕо—кладам “ќ 
WHERE EXISTS(SELECT * FROM »нвентаризаци€.dbo.fn_“екущие–оли() X WHERE X. од–оли IN (“ќ. од–оли1, “ќ. од–оли2))
        
", Kesco.Lib.Web.Config.Settings.DS_person);
				da.Fill(dt);
				if (dt.Rows.Count == 0) 								
					errAccess = true;
				
			}
			catch(Exception ex)
			{
				Kesco.Lib.Log.Logger.WriteEx(new Kesco.Lib.Log.DetailedException("ќшибка проверки доступа", ex, da.SelectCommand));
                V3CS_Alert("ќшибка проверки доступа! ѕопробуйте позже!");
                errAccess = true;
			}
		}

		protected override void V3_Init()
		{
			DataTable dt = new DataTable();
			
			base.V3_Init();

            dsoOrg = new V3.Dso4Select.Simple();
            dsoOrg.ConnectionString = Kesco.Lib.Web.Config.Settings.DS_person;
            dsoOrg.IDColumn = " од–аспор€дител€";
            dsoOrg.NameColumn = "–аспор€дитель";
            dsoOrg.SqlQuery = @"
SELECT DISTINCT  од–аспор€дител€, –аспор€дитель FROM vwќтчЄтыѕо—кладам
            ";
            dsoOrg.DetailsUrl = Kesco.Lib.Web.Config.Settings.person_form;

            fPerson.DataSource = dsoOrg;
            fPerson.PopupMaxRecords = 200;
           

			if (!postRequest)
			{
				GetFinRoles(dt);
				if (errAccess) return;
			}

			f = new fltr();
			f.LongLiver = true;
			if (!postRequest)
			{
				пƒата—.ValueDateTime = DateTime.Now;
				
				for(int i=0; i<dt.Rows.Count; i++)				
					п“ип¬ыписки.Items.Add(dt.Rows[i][0].ToString(), dt.Rows[i][1].ToString());
			
				п“ип¬ыписки.Value = "1";
				if (п“ип¬ыписки.Items.Keys.Count > 0)
					п“ип¬ыписки.Value = п“ип¬ыписки.Items.GetKey(0);
			}


            fPerson.V3EV_Changed += new ChangedEventHandler(new X(new Binder(f, "_Persons"), new D1(V3CS_RefreshPersonData)).D);
			bProject.V3EV_Changed += new ChangedEventHandler(new X(new Binder(f, "_bProjects"), new D1(V3CS_RefreshBProjectData)).D);

		}

        void fPerson_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
        {
            
        }

		protected override void V3_ProcessClientCommand(string name)
		{
			switch (name)
			{
				case "url":
					OpenLink(ElCmd.GetAttribute("arg0"));
					break;
				case "openOrder":
					OpenOrder();
					break;
				case "OpenRpt":
					OpenRpt(ElCmd.GetAttribute("arg0"));
					break;
				default:
					base.V3_ProcessClientCommand(name);
					break;
			}
		}

		private void OpenRpt(string detail)
		{
			StringBuilder sb =new StringBuilder();

			string rpt_link = Global.rpt_PaysExtraction;
			sb.Append( rpt_link );

			sb.AppendFormat("&TypeReport={0}", п“ип¬ыписки.Value.Length > 0 ? п“ип¬ыписки.Value: "1" );
			
			if (пƒата—.Value.Length > 0)
				sb.AppendFormat("&Date={0}", Kesco.Lib.Web.ConvertExtention.Convert.Str2DateTime(пƒата—.Value).ToString("dd.MM.yyyy") );
			else
				sb.AppendFormat("&Date={0}", DateTime.Now.ToString("dd.MM.yyyy") );

            sb.AppendFormat("&BProjects={0}", f._bProjects);

			sb.AppendFormat("&Persons={0}", f._Persons);

			if( detail == "2" ) sb.AppendFormat("&BreakByCompany={0}", 1);

			sb.AppendFormat("&Detail={0}", detail);
			sb.AppendFormat("&DT={0}", DateTime.Now.Ticks.ToString());

			JS.Write("window.open('{0}','_blank','status=no,toolbar=no,menubar=no,location=no,resizable=yes,scrollbars=yes');", sb.ToString());
		}

		private void OpenLink(string type)
		{
			string url = string.Format("reports/paysExtraction.ashx?date={0}&type={1}", пƒата—.Value, п“ип¬ыписки.Value);

			if (type == "1") url += "&detail=false";
			if (f._bProjects.Length > 0)
				url += "&bproject=" + f._bProjects;

            if (f._Persons.Length > 0)
                url += "&persons=" + f._Persons;

			JS.Write("window.open('{0}','_blank','status=no,toolbar=no,menubar=no,location=no,resizable=yes,scrollbars=yes');", url);
		}

		private void OpenOrder()
		{
			string url = Global.storeOrder + "?typeReport=" + п“ип¬ыписки.Value;

			JS.Write("window.open('{0}','_blank','status=no,toolbar=no,menubar=no,location=no,resizable=yes,scrollbars=yes');", url);
		}


		protected void V3CS_RefreshBProjectData()
		{
			StringWriter w = new StringWriter();
			RenderBProjectData(w);
			JS.Write("document.getElementById('bProjectData').innerHTML={0};", AddJSArg(w.ToString()));

		}

		protected void RenderBProjectData(TextWriter w)
		{
			RenderBProjectHTML(w, f._bProjects, "bProject", bProject.ReadOnly);
		}

        protected void V3CS_RefreshPersonData()
        {
            StringWriter w = new StringWriter();
            RenderPersonData(w);
            JS.Write("document.getElementById('fPersonData').innerHTML={0};", AddJSArg(w.ToString()));

        }

        protected void RenderPersonData(TextWriter w)
        {
            RenderPersonHTML(w, f._Persons, "Person", fPerson.ReadOnly);
        }

		protected override void RemoveListItem(string listID, string item)
		{
			switch (listID)
			{
				case "bProject":
					f._bProjects = RemoveFromCollection(f._bProjects, item);
					V3CS_RefreshBProjectData();
					break;
                case "Person":
                    f._Persons = RemoveFromCollection(f._Persons, item);
                    V3CS_RefreshPersonData();
                    break;
			}
		}

		private string RemoveFromCollection(string _ids, string _id)
		{
			StringCollection col = Kesco.Lib.Web.ConvertExtention.Convert.Str2Collection(_ids);
			col.Remove(_id);
			return Kesco.Lib.Web.ConvertExtention.Convert.Collection2Str(col);
		}

	}

	/// <summary>
	/// Summary description for extraction.
	/// </summary>
	/// 
	public class fltr : ConfigBasedEntity
	{
		private static StringDictionary defaultMapping;

		public static StringDictionary DefaultMapping
		{
			get { return defaultMapping; }
		}

		protected override StringDictionary GetDefaultMapping()
		{
			return defaultMapping;
		}


        public string _Persons
        {
            get { return GetProp("Persons"); }
            set { SetProp("Persons", value); }
        }


		public string _bProjects
		{
			get { return GetProp("bProjects"); }
			set { SetProp("bProjects", value); }
		}

		static fltr()
		{
			defaultMapping = new StringDictionary();

			defaultMapping.Add("_bProjects", "bProjects");

		}

		public fltr() : base("67", "Filter")
		{
		}
	}
}