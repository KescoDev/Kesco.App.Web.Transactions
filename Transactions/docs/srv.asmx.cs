using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Web.Services;
using System.Data.SqlClient;
using System.Xml;
using System.Text.RegularExpressions;
using System.Text;
using Kesco.Lib.Log;


namespace transactions
{
	public class docSrv : System.Web.Services.WebService
	{
		public docSrv()
		{
			//CODEGEN: This call is required by the ASP.NET Web Services Designer
			InitializeComponent();
		}

		#region Component Designer generated code

		//Required by the Web Services Designer
		private IContainer components = null;

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
		}

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if(disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#endregion


		[WebMethod]
		public string GetCaption(int id)
		{
            Kesco.Lib.Web.DataObjectModel.Business.Documents.Document doc = new Kesco.Lib.Web.DataObjectModel.Business.Documents.Document(id);
			if (doc.IsUnavailable) return "#"+doc.ID;
			return doc.FullName;
		}

		[WebMethod]
		public int Search(string searchText, string searchParams, out int id)
		{
			id=0;
			DataTable dt = new DataTable();
			string sql=GetSQL(GetXMLFromSearchElement(GetSearchElementFormQueryString(searchParams+"&search="+searchText)));
			sql=sql.Replace("*","TOP 2 T0.КодДокумента");

			SqlDataAdapter da = new SqlDataAdapter(sql,Kesco.Lib.Web.Config.Settings.DS_document);
			try
			{
				da.Fill(dt);
				if (dt.Rows.Count==1) id=(int)dt.Rows[0][0];
			}
			catch( Exception ex )
			{
				Kesco.Lib.Log.Logger.WriteEx( new DetailedException( ex.Message, ex, da.SelectCommand ) );
			}

			return dt.Rows.Count;
		}

		public static string SelectFrom = "SELECT *	FROM Документы.dbo.vwДокументы as T0 WITH(NOLOCK)";
		public static XmlElement GetSearchElementFormQueryString(string query)
		{
			XmlDocument xml = new XmlDocument();
			XmlElement elSearch = xml.CreateElement("search");

			string key;
			string val;

			string[] pair;
			if (query!=null)
				foreach(string x in query.Split('&'))
				{
					pair=x.Split('=');
					if (pair.Length!=2) continue;
					key=System.Web.HttpUtility.UrlDecode(pair[0]);
					val=System.Web.HttpUtility.UrlDecode(pair[1]).Trim();
					if (val.Equals("")) continue;

					elSearch.SetAttribute(key,val);
				}
			return elSearch;
		}


		public static string GetXMLFromSearchElement(XmlElement elSearch)
		{
			bool isA;
			string val;
			string[] arr;

			XmlDocument xml = GetXmlDocument(elSearch.GetAttribute("options"));
			XmlElement elOption;

			Match m;
			foreach(XmlAttribute a in elSearch.Attributes)
			{
				if ((m=Regex.Match(a.Name,"^выполнен$",RegexOptions.IgnoreCase)).Success) // Добавил ВОВАН// Вован сволоч
				{
					elOption = GetElOption(xml,"Выполнен");
				}

				if ((m=Regex.Match(a.Name,"^title$",RegexOptions.IgnoreCase)).Success)
				{
					xml.DocumentElement.SetAttribute("title",elSearch.GetAttribute(m.Groups[0].Value));
				}
				if ((m=Regex.Match(a.Name,"^search$",RegexOptions.IgnoreCase)).Success)
				{
					elOption = GetElOption(xml,"СтрокаПоиска");
					elOption.SetAttribute("value",elSearch.GetAttribute(m.Groups[0].Value));
				}
				if ((m=Regex.Match(a.Name,"^([_]{0,1})types$",RegexOptions.IgnoreCase)).Success)
				{
					arr=elSearch.GetAttribute(m.Groups[0].Value).Replace('a','A').Split('A');
					val=arr[0];
					isA=arr.Length>1;

					elOption = GetElOption(xml,"ТипДокумента");
					elOption.SetAttribute("value",NormalizeS(val));
					elOption.SetAttribute("fixed",m.Groups[1].Value.Length==0?"true":"false");
				}
				if ((m=Regex.Match(a.Name,"^([_]{0,1})persons$",RegexOptions.IgnoreCase)).Success)
				{
					arr=elSearch.GetAttribute(m.Groups[0].Value).Replace('a','A').Split('A');
					val=arr[0];
					isA=arr.Length>1;

					elOption = GetElOption(xml,"ЛицаКонтрагенты");
					elOption.SetAttribute("value",val);
					elOption.SetAttribute("mode",isA?"and":"or");
					elOption.SetAttribute("fixed",m.Groups[1].Value.Length==0?"true":"false");
				}
			}
			//System.Windows.Forms.MessageBox.Show(elSearch.OuterXml+"\n\n"+xml.OuterXml);
			return xml.OuterXml;
		}

		public static string NormalizeS(string src)
		{
			Match m;
			StringBuilder b = new StringBuilder();
			foreach(string id in src.Split(','))
			{
				if(!(m=Regex.Match(id,"^(\\d{1,9})([S]{0,1})([C]{0,1})$",RegexOptions.IgnoreCase)).Success) continue;

				if(m.Groups[2].Value.Length==0)
				{
					if (b.Length>0) b.Append(",");
					b.Append(m.Groups[1].Value+m.Groups[3].Value);
				}
				else
				{
					foreach(DataRow r in GetSimiliar(m.Groups[1].Value))
					{
						if (b.Length>0) b.Append(",");
						b.Append(r[0].ToString()+m.Groups[3].Value);
					}
				}
			}
			return b.ToString();
		}

		static DataRow[] GetSimiliar(string id)
		{
			if (!Regex.IsMatch(id,"^\\d{0,9}$")) throw new Exception("Int is suspected.");
			DataTable dt = new DataTable();
			string sql = @"
DECLARE  @Parent int
SET @Parent = (SELECT CASE WHEN ТипДокумента IS Null THEN КодТипаДокумента ELSE Parent END AS Код
FROM Документы.dbo.ТипыДокументов WHERE КодТипаДокумента="+id+@")

SELECT КодТипаДокумента
FROM Документы.dbo.ТипыДокументов
WHERE (@Parent IS NULL AND КодТипаДокумента="+id+@") OR (@Parent IS NOT NULL AND Parent = @Parent)";

			SqlDataAdapter da = new SqlDataAdapter(sql,Kesco.Lib.Web.Config.Settings.DS_document);
			try
			{
				da.Fill(dt);
			}
			catch( Exception ex )
			{
				Kesco.Lib.Log.Logger.WriteEx( new DetailedException( ex.Message, ex, da.SelectCommand ) );
			}

			return dt.Select();
		}

		public static string GetSQL(string xml)
		{
			XmlDocument doc  = new XmlDocument();
			doc.LoadXml(xml);
			return GetSQL(doc);
		}

		public static string GetSQL(XmlDocument doc)
		{
			string ret="";
			string opt;
			FlatternDocument(doc);

			XmlNodeList list= doc.SelectNodes("Options/Option");
			Option option;

			foreach(XmlElement elOption in list)
			{

				option=Option.CreateOption(elOption);
				opt=option.GetSQL(false);

				if (opt==null) continue;
				ret+="\n"+(ret.Length==0?"WHERE":"AND")+" ("+ opt+")";
			}

			ret=SelectFrom+"\n"+ret;

			return ret;
		}

		static XmlElement GetElOption(XmlDocument xml, string name)
		{
			XmlElement elOption;
			elOption = (XmlElement)xml.SelectSingleNode("Options/Option[@name=\""+name+"\"]");
			if (elOption==null)
			{
				elOption=xml.CreateElement("Option");
				elOption.SetAttribute("name",name);
				xml.DocumentElement.AppendChild(elOption);
			}

			return elOption;
		}

		static XmlDocument GetXmlDocument(string xml)
		{
			XmlDocument doc = new XmlDocument();
			try
			{
				doc.LoadXml(xml);
				if (doc.SelectSingleNode("Options")==null) throw new Exception("1");
			}
			catch
			{
				if (doc.DocumentElement!=null) doc.RemoveChild(doc.DocumentElement);
				doc.AppendChild(doc.CreateElement("Options"));
			}
			return doc;

		}

		public static void FlatternDocument(XmlDocument doc)
		{
			if (doc.DocumentElement==null) return;
			XmlElement elIncoming=doc.CreateElement("Option");
			elIncoming.SetAttribute("name","Incoming");
			XmlElement elOutgoing=doc.CreateElement("Option");
			elOutgoing.SetAttribute("name","Outgoing");

			XmlNodeList list;
			list=doc.SelectNodes("Options/Option[@name='Incoming']");
			foreach(XmlElement elOption in list) doc.DocumentElement.RemoveChild(elOption);
			list=doc.SelectNodes("Options/Option[@name='Outgoing']");
			foreach(XmlElement elOption in list) doc.DocumentElement.RemoveChild(elOption);

			list=doc.SelectNodes("Options/Option");
			foreach(XmlElement elOption in list)
			{
				switch (elOption.GetAttribute("name"))
				{
					case "Incoming.MessageFrom":
						elIncoming.SetAttribute("enabled","true");
						break;

					case "Outgoing.MessageIn":
						elOutgoing.SetAttribute("enabled","true");
						break;
				}
			}

			if (elOutgoing.Attributes.Count>1) doc.DocumentElement.AppendChild(elOutgoing);
			if (elIncoming.Attributes.Count>1) doc.DocumentElement.AppendChild(elIncoming);

		}
	}


	public class Option
	{
		protected string emptyValueText;

		static Hashtable map;

		protected XmlElement el;
		protected int groupID;
		protected int groupIndex;
		[Localizable(true)]
		OptionAttribute meta;


		protected string shortTextPrefix;
		protected string shortTextPostfix;
		protected string htmlPrefix;
		protected string htmlPostfix;

		protected string htmlLinkPrefix;
		protected string htmlLinkPostfix;

		protected string htmlItemPrefix;
		protected string htmlItemPostfix;
		protected string textItemPrefix;
		protected string textItemPostfix;

		protected string errorText;

		private System.Resources.ResourceManager resources = null;

		internal System.Resources.ResourceManager Resources
		{
			get
			{
				if(resources == null)
					resources = new System.Resources.ResourceManager(GetType());
				return resources;
			}
		}


		protected Option(XmlElement el)
		{
			System.Resources.ResourceManager resources = new System.Resources.ResourceManager(typeof(Option));
			this.el=el;
			meta=GetMeta(this.GetType());

			groupID=0;
			emptyValueText=resources.GetString("emptyValueText");

			errorText = "";

			htmlLinkPrefix="[<A href=#"+Meta.Name+">";
			htmlLinkPostfix="</A>]";

			htmlItemPrefix="<i>";
			htmlItemPostfix="</i>";

			textItemPrefix="";
			textItemPostfix="";

			shortTextPrefix=
				htmlPrefix=Meta.Description;
			shortTextPostfix=
				htmlPostfix="";
		}

		#region ACCESSORS
		[Localizable(true)]
		public OptionAttribute Meta
		{
			get{return meta;}
		}

		public int GroupID
		{
			get{return groupID;}
		}


		#endregion

		#region STATIC
		static Option()
		{
			map = new Hashtable();
			OptionAttribute meta;
			foreach(System.Type type in typeof(Option).Assembly.GetTypes())
			{
				if (!type.IsSubclassOf(typeof(Option))) continue;
				meta=GetMeta(type);
				if (meta==null) continue;
				map.Add(meta.Name,type);
			}
		}

		static Type GetOptionType(string name)
		{
			if (map.ContainsKey(name)) return (Type)map[name];
			return typeof(Option);
		}
		public static OptionAttribute GetMeta(Type type)
		{
			OptionAttribute[] attr;

			attr=(OptionAttribute[])type.GetCustomAttributes(typeof(OptionAttribute),false);
			if (attr.Length==1) return attr[0];
			return null;
		}
		public static Option CreateOption(XmlElement el)
		{
			Type type=GetOptionType(el.GetAttribute("name"));
			object[] args = new object[]{el};
			System.Reflection.BindingFlags flags =
				System.Reflection.BindingFlags.NonPublic|
				System.Reflection.BindingFlags.Instance;

			try
			{
				return (Option)Activator.CreateInstance(type,flags,null,args,null);
			}
			catch
			{
				return (Option)Activator.CreateInstance(typeof(UnsupportedOption),flags,null,args,null);;
			}
		}
		#endregion

		public virtual string GetHTML()
		{
			return htmlPrefix+htmlPostfix;
		}
		public virtual string GetShortText()
		{
			return shortTextPrefix+shortTextPostfix;
		}
		public virtual string GetText()
		{
			return htmlPrefix+htmlPostfix;
		}

		public virtual string GetItemText(string key)
		{
			return key;
		}


		public  virtual string GetSQL(bool throwOnError)
		{

			return "";
		}
		protected virtual string GetSQLCondition(string pattern)
		{
			return pattern;
		}
		protected virtual string GetSQLParameter(string key)
		{
			return key;
		}


		public virtual bool IsValid()
		{
			return true;
		}

		public virtual bool OpenWindow()
		{
			return true;
		}


		public virtual string GetErrorString()
		{
			return errorText;
		}


		public static string GetMap()
		{
			String s="";
			OptionAttribute meta;

			foreach(string key in map.Keys)
			{
				meta= Option.GetMeta(Option.GetOptionType(key));
				s+=key+";"+map[key]+";"+meta.Description+"\n";
			}

			return s;
		}
	}

	[Localizable(true)]
	public class OptionAttribute:System.Attribute
	{
		string name;
		string description;

		public OptionAttribute(string name, string description):base()
		{
			this.name=name;
			this.description=description;
		}

		public OptionAttribute(string name, System.Type type): base()
		{
			this.name = name;
			System.Resources.ResourceManager res = new System.Resources.ResourceManager(type);
			try
			{
				string des = res.GetString("Meta.Description");
				if(des != null && des != "")
					this.description = des;
			}
			catch
			{
				this.description = name;
			}
		}

		public string Name
		{
			get{return name;}
		}
		public string Description
		{
			get{return description;}
			set{ description = value;}
		}
	}


	[Option("UnsupportedOption", typeof(UnsupportedOption))]
	public class UnsupportedOption:Option
	{
		protected UnsupportedOption(XmlElement el):base(el)
		{
			//textItemPrefix=htmlItemPrefix="опция не поддерживается";
		}

		public override string GetSQL(bool throwOnError)
		{
			return null;
		}

	}
}
