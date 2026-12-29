using System;
using System.Collections.Specialized;
using System.IO;
using System.Text;
using System.Web.UI.HtmlControls;
using Kesco;
using Kesco.Lib.Web.DataObjectModel.Business.V2;
using Kesco.Lib.Web.DBManager;

using Kesco.Lib.Web.DataObjectModel.Business.V2.Docs.Dogovora;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Persons;
using Kesco.Lib.Web.DataObjectModel.Web.V3;
using Kesco.Lib.Web.Entities;
using DocType = Kesco.Lib.Web.DocTypes.DocType;
using Person = Kesco.Lib.Web.DataObjectModel.Business.V2.Person;
using PersonTypes = Kesco.Lib.Web.DataObjectModel.Business.V2.Persons.PersonTypes;
using StavkaNDS = Kesco.Lib.Web.DataObjectModel.Web.V3.Dso4Select.StavkaNDS;
using Theme = Kesco.Lib.Web.DataObjectModel.Web.V3.Theme;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;

namespace transactions
{
	public partial class VzSverka : Page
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


		protected StavkaNDS dsoStavkaNds;

		public fltr f;


		private void SetDataSource()
		{
			if (!postRequest)
			{
				V2.Resources.Currency.FillItems(Currency.Items);
				periodType.Items.Add("1", "за день");
				periodType.Items.Add("2", "за неделю");
				periodType.Items.Add("3", "за месяц");
				periodType.Items.Add("4", "за квартал");
				periodType.Items.Add("5", "за год");
				periodType.Items.Add("6", "произвольно");
			}
		}


		private void SetValidators()
		{
			Dogovor.Validator = null;

			if (Session["ctrlID"] == null || Session["ctrlID"].Equals("Akt"))
			{
				Currency.Disabled = true;
				Currency.Validator = null;
			}
			else
			{
				Currency.Disabled = true;
				Currency.Validator = null;
			}

			Person1.Validator = new RequiredValidator();

			setPerson2Validator();

			DateFrom.Validator = new RequiredValidator();
			DateTo.Validator = new RequiredValidator();

			if (Session["ctrlID"] == null || Session["ctrlID"].Equals("Akt"))
				Person1Sign1.Disabled =
					Person1Sign2.Disabled =
						Person2Sign1.Disabled =
							Person2Sign2.Disabled = false;
			else
				Person1Sign1.Disabled =
					Person1Sign2.Disabled =
						Person2Sign1.Disabled =
							Person2Sign2.Disabled = true;

			Person1Sign1.RefreshRequired =
				Person1Sign2.RefreshRequired =
					Person2Sign1.RefreshRequired =
						Person2Sign2.RefreshRequired =
							Dogovor.RefreshRequired =
								Person2.RefreshRequired =
									Persons2.RefreshRequired =
										Currency.RefreshRequired = true;
		}


		private void SetConstFilter()
		{
			Dogovor.DataSource.Type.ItemFlagsDefault = FOptItemFlags.Equals | FOptItemFlags.SameAs | FOptItemFlags.ChildOf;
			Dogovor.DataSource.Type.Add(DocType._Dogovor);
			Dogovor.DataSource.Type.Fixed = Dogovor.DataSource.Type.Enabled = true;

			Prilozhenie.DataSource.Type.ItemFlagsDefault = FOptItemFlags.Equals | FOptItemFlags.SameAs | FOptItemFlags.ChildOf;
			Prilozhenie.DataSource.Type.Add(int.Parse(DocType._DogovorPrilozhenie));
			Prilozhenie.DataSource.Type.Fixed = Prilozhenie.DataSource.Type.Enabled = true;

			Person1.DataSource.Check.Value = V2.Persons.CheckType.Checked;
			Person1.DataSource.Check.Enabled = Person1.DataSource.Check.Fixed = true;

			Person2.DataSource.Check.Value = V2.Persons.CheckType.Checked;
			Person2.DataSource.Check.Enabled = Person2.DataSource.Check.Fixed = true;

			Persons2.DataSource.Check.Value = V2.Persons.CheckType.Checked;
			Persons2.DataSource.Check.Enabled = Persons2.DataSource.Check.Fixed = true;
		}


		private void SetHandlers()
		{
			Dogovor.V3EV_BeforeSearch += new EventHandler(Dogovor_V3EV_BeforeSearch);
			Dogovor.V3EV_Changed += new ChangedEventHandler(Dogovor_V3EV_Changed);

			Prilozhenie.V3EV_BeforeSearch += new EventHandler(Prilozhenie_V3EV_BeforeSearch);
			Prilozhenie.V3EV_Changed += new ChangedEventHandler(Prilozhenie_V3EV_Changed);
			Prilozhenie.PreRender += new EventHandler(Prilozhenie_PreRender);

			Currency.V3EV_Changed += new ChangedEventHandler(Currency_V3EV_Changed);

			Person1.PreRender += new EventHandler(Person1_PreRender);
			Person1.V3EV_Changed += new ChangedEventHandler(Person1_V3EV_Changed);

			Person1Sign1.V3EV_BeforeSearch += new EventHandler(Person1Sign1_V3EV_BeforeSearch);
			Person1Sign1.V3EV_Changed += new ChangedEventHandler(Person1Sign1_V3EV_Changed);
			Person1Sign2.V3EV_BeforeSearch += new EventHandler(Person1Sign2_V3EV_BeforeSearch);
			Person1Sign2.V3EV_Changed += new ChangedEventHandler(Person1Sign2_V3EV_Changed);

			Person2.PreRender += new EventHandler(Person2_PreRender);
			Person2.V3EV_Changed += new ChangedEventHandler(Person2_V3EV_Changed);

			Person2Sign1.V3EV_BeforeSearch += new EventHandler(Person2Sign1_V3EV_BeforeSearch);
			Person2Sign1.V3EV_Changed += new ChangedEventHandler(Person2Sign1_V3EV_Changed);
			Person2Sign2.V3EV_BeforeSearch += new EventHandler(Person2Sign2_V3EV_BeforeSearch);
			Person2Sign2.V3EV_Changed += new ChangedEventHandler(Person2Sign2_V3EV_Changed);

			periodType.V3EV_Changed += new ChangedEventHandler(period_V3EV_Changed);
			DateFrom.V3EV_Changed += new ChangedEventHandler(DateFrom_V3EV_Changed);
			DateTo.V3EV_Changed += new ChangedEventHandler(DateTo_V3EV_Changed);

			Persons2.V3EV_Changed += new ChangedEventHandler(new X(new Binder(f, "_persons2"), new D1(V3CS_RefreshPersons2Data)).D);
			Themes2.V3EV_Changed += new ChangedEventHandler(new X(new Binder(f, "_themes2"), new D1(V3CS_RefreshThemes2Data)).D);
		}


		private void SetControlFocusOrder()
		{
			Dogovor.NextControl = Prilozhenie;
			Prilozhenie.NextControl = Currency;

			Currency.NextControl = Person1;
			Person1.NextControl = Person1Sign1;
			Person1Sign1.NextControl = Person1Sign2;

			Person1Sign2.NextControl = Person2;
			Person2.NextControl = Person2Sign1;
			Person2Sign1.NextControl = Person2Sign2;

			Person2Sign2.NextControl = DateFrom;
			DateFrom.NextControl = DateTo;
		}


		private void SetInitValue()
		{
			if (!postRequest)
				FilterClear();

			if (Dogovor.Value.Length > 0)
				Currency.ReadOnly = true;
		}


		
		private void FilterClear()
		{
			Dogovor.SetFocus();

			if (postRequest)
			{
				Dogovor.Value =
					Prilozhenie.Value =
						Currency.Value =
							Person1.Value =
								Person1Sign1.Value =
									Person1Sign2.Value =
										Person2.Value =
											Person2Sign1.Value =
												Person2Sign2.Value =
													f._persons2 = "";
			}

			DateTime dt = DateTime.Today.AddMonths(-1);
			periodType.Value = "6";
			periodChange();
			int endMonth = DateTime.DaysInMonth(dt.Year, dt.Month);
			DateFrom.Value = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(new DateTime(dt.Year, dt.Month, 1));
			DateTo.Value = Kesco.Lib.Web.ConvertExtention.Convert.DateTime2Str(new DateTime(dt.Year, dt.Month, endMonth));

			clearFrame();
		}


		private void clearFrame()
		{
			JS.Write("document.getElementById('btnSave').disabled=true;");
			JS.Write("document.getElementById('ifrReport').src='';");
		}


		

		private void Save(string p)
		{
			Sverka sv = new Sverka(this);
			NameValueCollection col = new NameValueCollection();

			PrepareParameters(col, sv);

			if (col == null) return;
			
			if (p == "Akt")
			{
				Session["ParamsCol"] = col;
				sv.Sverka_CheckBeforeSave(null, col);
			}
			else if (p == "Ved")
			{
				JS.Write("alert('Неопределён тип документа в архиве для данного отчета');");
				return;
			}
			else if (p == "Deb")
			{
				JS.Write("alert('Неопределён тип документа в архиве для данного отчета');");
				return;
			}
		}


		
		
		private void PrepareParameters(NameValueCollection col, Sverka sv)
		{
			
			if ((Dogovor.Value.Length == 0 && Dogovor.Validator != null) ||
				(Person1.Value.Length == 0 && Person1.Validator != null) ||
				((Person2.Value.Length == 0 && f._persons2.Length == 0) && Persons2.Validator != null) ||
				(DateFrom.Value.Length == 0 && DateFrom.Validator != null) ||
				(DateTo.Value.Length == 0 && DateTo.Validator != null) ||
				(Currency.Value.Length == 0 && Currency.Validator != null))
			{
				JS.Write("alert('Заполните поля, выделенные желтым цветом!');");
				return;
			}

			if (sv == null) sv = new Sverka(this);

			sv.PrepareParameters(col,
				Dogovor.Value, Prilozhenie.Value,
				Person1.Value, (Person2.Value.Length==0)? f._persons2:Person2.Value,
				Person1Sign1.Value, Person1Sign2.Value,
				"","",
				"","",
				Person2Sign1.Value, Person2Sign2.Value,
				"","",
				"","",
                DateFrom.Value, DateTo.Value, Currency.Value);

			if (Session["ctrlID"] != null && Session["ctrlID"].Equals("Deb"))
			{
				if (f._themes2.Length > 0)
					col.Add("Themes2", f._themes2);
				else
					col.Add("Themes2", "0");
			}
		}


		

		private void Show(string p)
		{
			string _uri = "";

			NameValueCollection col = new NameValueCollection();

			PrepareParameters(col, null);

			if (col == null) return;

			StringBuilder sb = new StringBuilder();

			for (int i = 0; i < col.Count; i++)
				if (col.GetKey(i).ToLower().IndexOf("name") > 0 || col.GetKey(i).ToLower().IndexOf("sign") > 0 || col.GetKey(i).ToLower().Equals("gorod"))
					sb.Append("&" + col.GetKey(i) + "='+ encodeURIComponent('" + col[i] + "')+'");
				else
				{
					if (p.Equals("Ved") && col.GetKey(i).Equals("Person2") &&  col[i].Equals("0"))
						sb.Append("&" + col.GetKey(i) + "=");
					else
						sb.Append("&" + col.GetKey(i) + "=" + col[i]);
				}

			if (p == "Akt")
                _uri = Kesco.Lib.Web.Config.Settings.rpt_tradeSverka;
			else if (p == "Deb")
			{
				_uri = "Debitorka.aspx?rr=";
				JS.Write("document.getElementById('btnSave').disabled=true;");
				JS.Write("window.open('{0}{1}','_blank','status=no,toolbar=no,menubar=no,location=no,resizable=yes,scrollbars=yes');", _uri, sb.ToString());
				return;
			}
			else if (p == "Ved")
                _uri = Kesco.Lib.Web.Config.Settings.rpt_tradeOborotka;

			JS.Write("document.getElementById('btnSave').disabled=false;");
			JS.Write("document.getElementById('ifrReport').src='{0}{1}';", _uri, sb.ToString());
		}

		#region Период

		public string GetDocDateBlockStyleDisplay()
		{
			return periodType.Value == "1" ? "none" : "block";
		}


		public string GetDocDateBlockBattonsDisabled()
		{
			return periodType.Value == "6" ? "true" : "false";
		}


		private void doDateNext()
		{
			switch (periodType.Value)
			{
				case "1": //за день
					DateFrom.ValueDateTime = DateTo.ValueDateTime = DateTo.ValueDateTime.AddDays(1);
					break;
				case "2":
					DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddDays(7);
					DateTo.ValueDateTime = DateTo.ValueDateTime.AddDays(7);
					break;
				case "3":
					DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddMonths(1);
					DateTo.ValueDateTime = DateFrom.ValueDateTime.AddMonths(1).AddDays(-1);
					break;
				case "4":
					DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddMonths(3);
					DateTo.ValueDateTime = DateFrom.ValueDateTime.AddMonths(3).AddDays(-1);
					break;
				case "5":
					DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddYears(1);
					DateTo.ValueDateTime = DateTo.ValueDateTime.AddYears(1);
					break;
			}
		}


		private void doDatePrev()
		{
			switch (periodType.Value)
			{
				case "1": //за день
					DateFrom.ValueDateTime = DateTo.ValueDateTime = DateTo.ValueDateTime.AddDays(-1);
					break;
				case "2":
					DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddDays(-7);
					DateTo.ValueDateTime = DateTo.ValueDateTime.AddDays(-7);
					break;
				case "3":
					DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddMonths(-1);
					DateTo.ValueDateTime = DateFrom.ValueDateTime.AddMonths(1).AddDays(-1);
					break;
				case "4":
					DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddMonths(-3);
					DateTo.ValueDateTime = DateFrom.ValueDateTime.AddMonths(3).AddDays(-1);
					break;
				case "5":
					DateFrom.ValueDateTime = DateFrom.ValueDateTime.AddYears(-1);
					DateTo.ValueDateTime = DateTo.ValueDateTime.AddYears(-1);
					break;
			}
		}

		#endregion

		#region Override

		protected override void V3_LoadState()
		{
			base.V3_LoadState();

			if (Prilozhenie.Value.Length > 0)
			{
				Prilozhenie p = new Prilozhenie(Prilozhenie.Value);
				if (!p.Unavailable)
				{
					Person1.StrongList = p._Persons;
					Person2.StrongList = p._Persons;
				}
			}
			else if (Dogovor.Value.Length > 0)
			{
				Dogovor d = new Dogovor(Dogovor.Value);
				if (!d.Unavailable)
				{
					Person1.StrongList = d._Persons;
					Person2.StrongList = d._Persons;
				}
			}
		}


		protected override void V3_SaveState()
		{
			JS.Write("document.getElementById('datePrev').disabled=document.getElementById('dateNext').disabled={0};", GetDocDateBlockBattonsDisabled());
			base.V3_SaveState();
		}


		protected override void V3_Init()
		{
			base.V3_Init();
			Dogovor.DataSource.includeDocumentNull = true;
			Dogovor.DataSource.IDs.Add(-1);

			f = new fltr();
			f.LongLiver = true;

			if (!postRequest && Request.QueryString["person"] != null) Person1.Value = Request.QueryString["person"];

			if (!postRequest && Request.QueryString["iddgv"] != null)
			{
				Dogovor.Value = Request.QueryString["iddgv"];
				Dogovor_InfoSet(true);
			}

			if (!postRequest && Request.QueryString["idpril"] != null)
			{
				Prilozhenie.Value = Request.QueryString["idpril"];
				Prilozhenie_InfoSet();
			}
			JS.Write("document.getElementById('datePrev').disabled=document.getElementById('dateNext').disabled={0};", GetDocDateBlockBattonsDisabled());

			SetDataSource();
			SetValidators();
			SetConstFilter();
			SetHandlers();
			SetControlFocusOrder();
			SetInitValue();
		}


		protected override void V3_ProcessClientCommand(string name)
		{
			switch (name)
			{
				case "OpenLink":
					OpenLink(ElCmd.GetAttribute("arg0"));
					break;
				case "next":
					doDateNext();
					break;
				case "prev":
					doDatePrev();
					break;
				case "FilterClear":
					FilterClear();
					break;
				case "Save":
					Save(ElCmd.GetAttribute("arg0"));
					break;
				case "Show":
					Show(ElCmd.GetAttribute("arg0"));
					break;
				case "CheckElement":
					CheckElement(ElCmd.GetAttribute("arg0"));
					Dogovor.SetFocus();
					Person2.Value = Person2Sign1.Value =Person2Sign2.Value =f._persons2 = Person2.ValueText="";
					V3CS_RefreshPersons2Data();

					break;
				case "Sverka_CheckBeforeSave": 
						Sverka sv = new Sverka(this) ;
						sv.Sverka_CheckBeforeSave(
										 ElCmd.HasAttribute("arg0")?ElCmd.GetAttribute("arg0"):null, //dialogResult
										 null);break;
				default:
					base.V3_ProcessClientCommand(name);
					break;
			}
		}


		private void OpenLink(string url)
		{
			V3CS_Navigate(url + (Person1.Value.Length > 0 ? "?person=" + Person1.Value : ""));
		}

		#endregion

		#region Handlers

		private void CheckElement(string ctrlID)
		{
			Session["ctrlID"] = ctrlID;
			SetValidators();
			JS.Write("document.getElementById('btnSave').disabled=true;");
			JS.Write("document.getElementById('ifrReport').src='';");

			if (Session["ctrlID"] == null || Session["ctrlID"].Equals("Akt"))
				JS.Write("document.getElementById('pRow').style.display='block';document.getElementById('p1Row').style.display=document.getElementById('tRow').style.display='none';");
			else
				JS.Write("document.getElementById('pRow').style.display='none';document.getElementById('p1Row').style.display=document.getElementById('tRow').style.display='block';");
		}


		private void Dogovor_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Dogovor.DataSource.Person.Clear();
			if (Person1.Value.Length > 0) Dogovor.DataSource.Person.Add(int.Parse(Person1.Value));
			if (Person2.Value.Length > 0) Dogovor.DataSource.Person.Add(int.Parse(Person2.Value));

			Dogovor.DataSource.Person.Fixed = Dogovor.DataSource.Person.Enabled = (Dogovor.DataSource.Person.Count > 0);

			Dogovor.DataSource.LinkedDoc.Clear();
			if (Prilozhenie.Value.Length > 0) Dogovor.DataSource.LinkedDoc.Add(int.Parse(Prilozhenie.Value));
			Dogovor.DataSource.LinkedDoc.Fixed = Dogovor.DataSource.LinkedDoc.Enabled = (Dogovor.DataSource.LinkedDoc.Count > 0);
		}


		private void Dogovor_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			//	JS.Write("alert('CHANGE"+Dogovor.Value+"');");
			if (e.NewValue == e.OldValue) return;

			if (e.NewValue != "") Currency.ReadOnly = true;
			else Currency.ReadOnly = false;

			//Dogovor_InfoClear();
			Dogovor_InfoSet(true);

			clearFrame();
		}


		private void Dogovor_InfoClear()
		{
			Prilozhenie.Value = "";
			Person1.StrongList = "";
			Person2.StrongList = "";
			Person1.Value = "";
			Person1_InfoClear();
			//StavkaNDS.Value="";
			Person2.Value = "";
			Person2_InfoClear();
		}


		private void Dogovor_InfoSet(bool fl)
		{
			if (Dogovor.Value.Length > 0)
			{
				Dogovor d = new Dogovor(Dogovor.Value);
				if (d.Unavailable) return;

				if (!d.DataUnavailable)
				{
					//устанавливаем параметры, если они не установлены
					if (Person1.Value.Length == 0)
						Person1.Value = Person2.Value.Equals(d._Person1) ? d._Person2 : d._Person1;
					if (Person2.Value.Length == 0)
						Person2.Value = Person1.Value.Equals(d._Person2) ? d._Person1 : d._Person2;

					if (!d._UE.Equals("1"))
						Currency.Value = d._Valyuta;
					if (d._VidVzaimoraschetov.Equals("1") && fl) Prilozhenie.TryFindSingleValue();
				}

				Person1.RefreshRequired = true;
				Person1_InfoSet();
				Person2.RefreshRequired = true;
				Person2_InfoSet();
				Currency.RefreshRequired = true;
				//StavkaNDS.TryFindSingleValue();

			}
		}


		private void Prilozhenie_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Prilozhenie.DataSource.Person.Clear();
			if (Person1.Value.Length > 0) Prilozhenie.DataSource.Person.Add(int.Parse(Person1.Value));
			if (Person2.Value.Length > 0) Prilozhenie.DataSource.Person.Add(int.Parse(Person2.Value));

			Prilozhenie.DataSource.Person.Fixed = Prilozhenie.DataSource.Person.Enabled = (Prilozhenie.DataSource.Person.Count > 0);

			Prilozhenie.DataSource.LinkedDoc.Clear();
			if (Dogovor.Value.Length > 0) Prilozhenie.DataSource.LinkedDoc.Add(int.Parse(Dogovor.Value));
			Prilozhenie.DataSource.LinkedDoc.Fixed = Prilozhenie.DataSource.LinkedDoc.Enabled = (Prilozhenie.DataSource.LinkedDoc.Count > 0);
		}


		private void Prilozhenie_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			//StavkaNDS.Value="";
			Prilozhenie_InfoSet();
			if (e.NewValue.Length == 0) Dogovor_InfoSet(false);

			clearFrame();
		}


		private void Prilozhenie_PreRender(object sender, EventArgs e)
		{
			//if (Dogovor.Value==0) return;
			//V2.Docs.Dogovora.Dogovor d=new V2.Docs.Dogovora.Dogovor(Dogovor.Value);
			//if (d.Unavailable||d.DataUnavailable) return;

			//if (d._VidVzaimoraschetov.Equals("1"))
			//	Prilozhenie.BackColor = V3.KescoControl.EmergencyColor;
		}


		private void Prilozhenie_InfoSet()
		{
			if (Prilozhenie.Value.Length > 0)
			{
				Prilozhenie d = new Prilozhenie(Prilozhenie.Value);
				if (d.Unavailable) return;

				if (!d.DataUnavailable)
				{
					Person1.Value = (Person2.Value.Equals(d._Person1)) ? d._Person2 : d._Person1;
					Person2.Value = (Person1.Value.Equals(d._Person2)) ? d._Person1 : d._Person2;
					Currency.Value = d._Valyuta;
				}

				if (Dogovor.Value.Length == 0) Dogovor.Value = d._Dogovor;

				Person1.RefreshRequired = true;
				Person1_InfoSet();
				Person2.RefreshRequired = true;
				Person2_InfoSet();
				Currency.RefreshRequired = true;

				//StavkaNDS.TryFindSingleValue();
			}
		}


		private void Currency_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			clearFrame();
		}


		private void Person1_PreRender(object sender, EventArgs e)
		{
			if (Person1.Value.Length == 0)
			{
				Person1.ValueText = "";
				return;
			}

			Person p = new Person(Person1.Value);
			if (p.Unavailable)
			{
				Person1.ValueText = "#" + p._ID;
				Person1.Ntf.Add(NTF_PersonIsNotAvailable);
				return;
			}
			Person.Card crd = p.GetCard(DateTo.Value.Length > 0 ? DateTo.ValueDateTime : DateTime.Today);

			if (!p.Checked) Person1.Ntf.Add(NTF_PersonIsNotChecked);
			if (crd == null)
			{
				Person1.Ntf.Add(string.Format(NTF_PersonCardIsNotAvailable, (DateTime.Today).ToString("dd.MM.yy")));
				Person1.ValueText = p._Name;
			}
			else Person1.ValueText = crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat;
		}


		private void Person1_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			Person1.Value = e.NewValue;

			if (Person1.Value.Equals(Person2.Value) && Person1.Value.Length > 0)
			{
				SwapFullInfo(0, e.OldValue);
				return;
			} // меняем местами лиц

			Person1_InfoClear();
			Person1_InfoSet();
			clearFrame();
		}


		private void Person1_InfoClear()
		{
			Person1Sign1.Value = "";
			Person1Sign2.Value = "";
		}


		private void Person1_InfoSet()
		{
			Person1Sign1.TryFindSingleValue();
			Person1Sign2.TryFindSingleValue();
		}


		private void Person1Sign1_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Person1Sign1.DataSource.Link.Clear();
			Person1Sign1.DataSource.Link._Value = Person1.Value;
			Person1Sign1.DataSource.Link.Type = PersonLinkTypes.Работники;
			Person1Sign1.DataSource.Link.Enabled = Person1Sign1.DataSource.Link.Fixed = (Person1.Value.Length > 0);

			Person1Sign1.DataSource.Type.Clear();
			Person1Sign1.DataSource.Type.Value = PersonTypes.NP;
			Person1Sign1.DataSource.Type.Enabled = Person1.DataSource.Type.Fixed = true;
		}


		private void Person2Sign2_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Person2Sign2.DataSource.Link.Clear();
			Person2Sign2.DataSource.Link._Value = Person2.Value;
			Person2Sign2.DataSource.Link.Type = PersonLinkTypes.Работники;
			Person2Sign2.DataSource.Link.Enabled = Person2Sign2.DataSource.Link.Fixed = (Person2.Value.Length > 0);

			Person2Sign2.DataSource.Type.Clear();
			Person2Sign2.DataSource.Type.Value = PersonTypes.NP;
			Person2Sign2.DataSource.Type.Enabled = Person2Sign2.DataSource.Type.Fixed = true;

			clearFrame();
		}


		private void Person2Sign1_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Person2Sign1.DataSource.Link.Clear();
			Person2Sign1.DataSource.Link._Value = Person2.Value;
			Person2Sign1.DataSource.Link.Type = PersonLinkTypes.Работники;
			Person2Sign1.DataSource.Link.Enabled = Person2Sign2.DataSource.Link.Fixed = (Person2.Value.Length > 0);

			Person2Sign1.DataSource.Type.Clear();
			Person2Sign1.DataSource.Type.Value = PersonTypes.NP;
			Person2Sign1.DataSource.Type.Enabled = Person2Sign1.DataSource.Type.Fixed = true;
		}


		private void Person1Sign2_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			Person1Sign2.DataSource.Link.Clear();
			Person1Sign2.DataSource.Link._Value = Person1.Value;
			Person1Sign2.DataSource.Link.Type = PersonLinkTypes.Работники;
			Person1Sign2.DataSource.Link.Enabled = Person1Sign2.DataSource.Link.Fixed = (Person1.Value.Length > 0);

			Person1Sign2.DataSource.Type.Clear();
			Person1Sign2.DataSource.Type.Value = PersonTypes.NP;
			Person1Sign2.DataSource.Type.Enabled = Person1Sign2.DataSource.Type.Fixed = true;
		}


		private void Person1Sign1_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			clearFrame();
		}


		private void Person1Sign2_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			clearFrame();
		}


		private void Person2_PreRender(object sender, EventArgs e)
		{
			if (Person2.Value.Length == 0)
			{
				Person2.ValueText = "";
				return;
			}

			Person p = new Person(Person2.Value);
			if (p.Unavailable)
			{
				Person2.ValueText = "#" + p._ID;
				Person2.Ntf.Add(NTF_PersonIsNotAvailable);
				return;
			}
			Person.Card crd = p.GetCard(DateTo.Value.Length > 0 ? DateTo.ValueDateTime : DateTime.Today);

			if (!p.Checked) Person2.Ntf.Add(NTF_PersonIsNotChecked);
			if (crd == null)
			{
				Person2.Ntf.Add(string.Format(NTF_PersonCardIsNotAvailable, (DateTime.Today).ToString("dd.MM.yy")));
				Person2.ValueText = p._Name;
			}
			else Person2.ValueText = crd.NameRus.Length > 0 ? crd.NameRus : crd.NameLat;
		}


		private void Person2_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			Persons2.Value = Person2.Value = e.NewValue;

			V3CS_RefreshPersons2Data();

			if (Person2.Value.Equals(Person1.Value) && Person2.Value.Length > 0)
			{
				SwapFullInfo(1, e.OldValue);
				return;
			} // меняем местами лиц

			Person2_InfoClear();
			Person2_InfoSet();

			clearFrame();
		}


		private void Person2_InfoClear()
		{
			Person2Sign1.Value = "";
			Person2Sign2.Value = "";
		}


		private void Person2_InfoSet()
		{
			Person2Sign1.TryFindSingleValue();
			Person2Sign2.TryFindSingleValue();
		}


		private void Person2Sign1_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			clearFrame();
		}


		private void Person2Sign2_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			clearFrame();
		}


		private void DateFrom_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			if (DateTo.Value.Length > 0 && DateFrom.Value.Length > 0)
				if (DateFrom.ValueDateTime > DateTo.ValueDateTime) DateTo.Value = DateFrom.Value;

			if (periodType.Value != "1") periodType.Value = "6";

			clearFrame();
		}


		private void DateTo_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			if (DateTo.Value.Length > 0 && DateFrom.Value.Length > 0)
				if (DateFrom.ValueDateTime > DateTo.ValueDateTime) DateFrom.Value = DateTo.Value;

			if (periodType.Value != "1") periodType.Value = "6";
			else DateFrom.ValueDateTime = DateTo.ValueDateTime;

			clearFrame();
		}


		private void period_V3EV_Changed(KescoControl sender, ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			periodChange();

			clearFrame();
		}


		private void periodChange()
		{
			//DateFrom.RefreshRequired = true;

			JS.Write("document.getElementById('labelS').style.display='{0}';document.getElementById('DocDateBlock').style.display='{0}';document.getElementById('labelPo').style.display='{0}';", GetDocDateBlockStyleDisplay());
			JS.Write("document.getElementById('datePrev').disabled=document.getElementById('dateNext').disabled={0};", GetDocDateBlockBattonsDisabled());

			switch (periodType.Value)
			{
				case "1": //за день
					DateFrom.ValueDateTime = DateTo.ValueDateTime = DateTime.Today;
					break;
				case "2": //за неделю
					DateFrom.ValueDateTime = DateTime.Today.AddDays(-1*(int) DateTime.Today.DayOfWeek + 1);
					DateTo.ValueDateTime = DateTime.Today.AddDays(7 - (int) DateTime.Today.DayOfWeek);
					break;

				case "3": //за месяц
					DateFrom.ValueDateTime = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
					DateTo.ValueDateTime = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(1).AddDays(-1);
					break;
				case "4": //за квартал
					int q = (DateTime.Today.Month - 1)%3;
					DateFrom.ValueDateTime = new DateTime(DateTime.Today.Year, q + 1, 1);
					DateTo.ValueDateTime = new DateTime(DateTime.Today.Year, q + 4, 1).AddDays(-1);
					break;
				case "5": //за год
					DateFrom.ValueDateTime = new DateTime(DateTime.Today.Year, 1, 1);
					DateTo.ValueDateTime = new DateTime(DateTime.Today.Year + 1, 1, 1).AddDays(-1);
					break;
				case "6":
					DateFrom.Value = DateTo.Value = "";

					break;
			}
		}

		#endregion

		private void SwapFullInfo(int inx, string _oldValue)
		{
			string _Person = "";
			string _Sign1 = "";
			string _Sign2 = "";

			_Person = _oldValue;
			if (inx == 0)
			{
				_Sign1 = Person1Sign1.Value;
				_Sign2 = Person1Sign2.Value;

				Person1Sign1.Value = Person2Sign1.Value;
				Person1Sign2.Value = Person2Sign2.Value;

				Person2.Value = _Person;
				Person2Sign1.Value = _Sign1;
				Person2Sign2.Value = _Sign2;
			}
			else
			{
				_Sign1 = Person2Sign1.Value;
				_Sign2 = Person2Sign2.Value;

				Person2Sign1.Value = Person1Sign1.Value;
				Person2Sign2.Value = Person1Sign2.Value;

				Person1.Value = _Person;
				Person1Sign1.Value = _Sign1;
				Person1Sign2.Value = _Sign2;
			}
		}


		private void setPerson2Validator()
		{
			if (Session["ctrlID"] == null || Session["ctrlID"].Equals("Akt"))
			{
				Person2.Validator = new RequiredValidator();
				Persons2.Validator = new RequiredValidator();
			}
			else
			{
				Person2.Validator = null;
				Persons2.Validator = null;
			}

			if (f._persons2.Length > 0) Persons2.Validator = null;
		}


		protected void V3CS_RefreshPersons2Data()
		{
			setPerson2Validator();

			StringWriter w = new StringWriter();
			RenderPersons2Data(w);
			JS.Write("document.getElementById('Persons2Data').innerHTML={0};", AddJSArg(w.ToString()));
			clearFrame();
		}


		protected void RenderPersons2Data(TextWriter w)
		{
			RenderPersonHTML(w, f._persons2, "Persons2", Persons2.ReadOnly);
		}


		protected void V3CS_RefreshThemes2Data()
		{
			StringWriter w = new StringWriter();
			RenderThemes2Data(w);
			JS.Write("document.getElementById('Themes2Data').innerHTML={0};", AddJSArg(w.ToString()));

			clearFrame();

		}


		protected void RenderThemes2Data(TextWriter w)
		{
			RenderThemeHTML(w, f._themes2, "Themes2", Themes2.ReadOnly);
		}


		protected override void RemoveListItem(string listID, string item)
		{
			switch (listID)
			{
				case "Persons2":
					f._persons2 = RemoveFromCollection(f._persons2, item);
					V3CS_RefreshPersons2Data();
					break;
				case "Themes2":
					f._themes2 = RemoveFromCollection(f._themes2, item);
					V3CS_RefreshThemes2Data();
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


		public string _persons2
		{
			get { return GetProp("persons2"); }
			set { SetProp("persons2", value); }
		}

		public string _themes2
		{
			get { return GetProp("themes2"); }
			set { SetProp("themes2", value); }
		}

		public string _persons2In
		{
			get { return GetProp("persons2In"); }
			set { SetProp("persons2In", value); }
		}


		static fltr()
		{
			defaultMapping = new StringDictionary();

			defaultMapping.Add("_persons2", "persons2");
			defaultMapping.Add("_themes2", "themes2");
			defaultMapping.Add("_persons2In", "persons2In");
		}


		public fltr() : base("66", "Filter")
		{
		}
	}
}