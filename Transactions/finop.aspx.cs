using System;
using System.Collections;
using System.Collections.Specialized;
using System.Data;
using System.IO;
using Kesco.Lib.Web.DataObjectModel.Business.V2.Resources;
using Kesco.Lib.Web.DBManager;
using Kesco.Lib.Log;
using System.Data.SqlClient;
using V2 = Kesco.Lib.Web.DataObjectModel.Business.V2;
using V3 = Kesco.Lib.Web.DataObjectModel.Web.V3;


namespace transactions
{
	public partial class finop2 : V3.EntityPage
	{
		/// <summary>
		/// страница открыта в DocView
		/// </summary>
		private bool isInDocView = false;

		private V2.Transactions.Transaction tran;



		private bool isFinansist = false;
		private bool isAuto = false;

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


		public bool IsAuto
		{
			get
			{
				return isAuto;
			}
			set
			{
				isAuto = value;
			}
		}




		protected override void V3_Init()
		{
			base.V3_Init();

			tran = new V2.Transactions.Transaction(entityID.ToString());
			if (!tran.New && tran.Unavailable)
				throw new Kesco.Lib.Log.DetailedException("Фин.операция с кодом " + entityID + " не найдена.", null, false);

			IsAuto = false;

			if (!postRequest)
			{
				isInDocView = "yes".Equals(Request.QueryString["docview"]);
				V2.Resources.Currency.FillItems(Valuta.Items);
				Valuta.Items.Add("0", "УЕ");
				V2.Transactions.TransactionType.FillGroupItems(Type.Items);

				if (Global._currentRoles(Global._rolesForBProject)) IsFinansist = true;
			}
			else
			{
				isInDocView = bool.Parse(El.GetAttribute("isInDocView"));
			}



			Type.Binder = new V3.Binder(tran, "_Type");
			Type.V3EV_Changed += new V3.ChangedEventHandler(Type_V3EV_Changed);
			Type.Validator = new V3.RequiredValidator();

			Doc1.Binder = new V3.Binder(tran, "_DocOsnovaniye");
			Doc1.V3EV_BeforeSearch += new EventHandler(Doc_V3EV_BeforeSearch);
			Doc1.V3EV_Changed += new V3.ChangedEventHandler(Doc_V3EV_Changed);
			Doc1.DataSource.showSummInDropDownList = true;

			Doc2.Binder = new V3.Binder(tran, "_DocPodtverzhdenie");
			Doc2.V3EV_BeforeSearch += new EventHandler(Doc_V3EV_BeforeSearch);
			Doc2.V3EV_Changed += new V3.ChangedEventHandler(Doc_V3EV_Changed);

			Doc3.Binder = new V3.Binder(tran, "_DocDogovor");
			Doc3.V3EV_BeforeSearch += new EventHandler(Doc_V3EV_BeforeSearch);
			Doc3.V3EV_Changed += new V3.ChangedEventHandler(Doc_V3EV_Changed);

			Doc4.Binder = new V3.Binder(tran, "_DocPrilozhenie");
			Doc4.V3EV_BeforeSearch += new EventHandler(Doc_V3EV_BeforeSearch);
			Doc4.V3EV_Changed += new V3.ChangedEventHandler(Doc_V3EV_Changed);

			Amount.Binder = new V3.Binder(tran, "_Quantity");
			Amount.Validator = new V3.RequiredValidator();
			Resource.Binder = new V3.Binder(tran, "_Resource");
			Resource.Validator = new V3.RequiredValidator();

			Summa.Binder = new V3.Binder(tran, "_Summ");
			Summa.V3EV_Changed += new V3.ChangedEventHandler(Summa_V3EV_Changed);
			Summa.Validator = new V3.RequiredValidator();

			Date.Binder = new V3.Binder(tran, "_Date");
			Date.V3EV_Changed += new V3.ChangedEventHandler(Date_V3EV_Changed);
			Date.Validator = new V3.RequiredValidator();

			Valuta.Binder = new V3.Binder(tran, "_Currency");
			Valuta.V3EV_Changed += new V3.ChangedEventHandler(Valuta_V3EV_Changed);
			Valuta.Validator = new V3.RequiredValidator();

			SummaRUR.Binder = new V3.Binder(tran, "_SummRUB");
			SummaRUR.Validator = new V3.RequiredValidator();


			Platelshik.Binder = new V3.Binder(tran, "_PersonBefore");
			Platelshik.V3EV_Changed += new V3.ChangedEventHandler(Platelshik_V3EV_Changed);
			Platelshik.TextChanged += new V3.ChangedEventHandler(PersonBeforeName_TextChanged);
			Platelshik.Validator = new V3.RequiredValidator();

			Poluchatel.Binder = new V3.Binder(tran, "_PersonAfter");
			Poluchatel.V3EV_Changed += new V3.ChangedEventHandler(Poluchatel_V3EV_Changed);
			Poluchatel.TextChanged += new V3.ChangedEventHandler(PersonAfterName_TextChanged);
			Poluchatel.Validator = new V3.RequiredValidator();

			HranitelBefore.Binder = new V3.Binder(tran, "_HranitelBefore");
			HranitelBefore.V3EV_Changed += new V3.ChangedEventHandler(HranitelBefore_V3EV_Changed);
			//HranitelBefore.V3EV_Changed+=new V3.ChangedEventHandler(HranitelBefore_V3EV_Changed);

			HranitelAfter.Binder = new V3.Binder(tran, "_HranitelAfter");
			HranitelAfter.V3EV_Changed += new V3.ChangedEventHandler(HranitelAfter_V3EV_Changed);
			//HranitelAfter.V3EV_Changed+=new V3.ChangedEventHandler(HranitelAfter_V3EV_Changed);

			PlatelshikSklad.Binder = new V3.Binder(tran, "_StoreBefore");
			//PlatelshikSklad.DataSource.Alive.Enabled = PlatelshikSklad.DataSource.Alive.Fixed = true;
			PlatelshikSklad.V3EV_BeforeSearch += new EventHandler(PlatelshikSklad_V3EV_BeforeSearch);
			PlatelshikSklad.V3EV_Changed += new V3.ChangedEventHandler(PlatelshikSklad_V3EV_Changed);
			PlatelshikSklad.PreRender += new EventHandler(PlatelshikSklad_PreRender);

			PoluchatelSklad.Binder = new V3.Binder(tran, "_StoreAfter");
			//PoluchatelSklad.DataSource.Alive.Enabled = PoluchatelSklad.DataSource.Alive.Fixed = true;
			PoluchatelSklad.V3EV_BeforeSearch += new EventHandler(PoluchatelSklad_V3EV_BeforeSearch);
			PoluchatelSklad.V3EV_Changed += new V3.ChangedEventHandler(PoluchatelSklad_V3EV_Changed);
			PoluchatelSklad.PreRender += new EventHandler(PoluchatelSklad_PreRender);

			KreditBProject.Binder = new V3.Binder(tran, "_BusinessProjectBefore");
			DebetBProject.Binder = new V3.Binder(tran, "_BusinessProjectAfter");


			Description.Binder = new V3.Binder(tran, "_Description");

			if (!postRequest)
			{
				int doc = 0;
				if (!GetQueryStringParameter("docID", ref doc)) GetQueryStringParameter("sourceDocID", ref doc);

				if (doc != 0) FillFromDocument(doc.ToString());

				RefreshView();
			}

			JS.Write("if (document.getElementById('btnSave')) document.getElementById('btnSave').disabled=false;");

			Type.ReadOnly =
			Doc1.ReadOnly =
			Doc2.ReadOnly =
			Doc3.ReadOnly =
			Doc4.ReadOnly =
			Amount.ReadOnly =
			Resource.ReadOnly =
			Summa.ReadOnly =
			Date.ReadOnly =
			Valuta.ReadOnly =
			SummaRUR.ReadOnly =
			Platelshik.ReadOnly =
			Poluchatel.ReadOnly =
			HranitelBefore.ReadOnly =
			HranitelAfter.ReadOnly =
			PlatelshikSklad.ReadOnly =
			PoluchatelSklad.ReadOnly =
			KreditBProject.ReadOnly =
			DebetBProject.ReadOnly =
			Description.ReadOnly = IsAuto;

			//
			//			if (!postRequest)
			//				ShowDialog(@"<TABLE width=100% ><TR><TD colspan=2 align=center>Определите тип операции</TD></TR>
			//				<TR><TD><a href='javascript:window.returnValue=0;window.close();'>Банковская коммисия</a></TD><TD><a href='javascript:window.returnValue=1;window.close();'>Конвертация</a></TD></TR></TABLE>");
		}


		protected override void V3_SaveState()
		{
			base.V3_SaveState();
			El.SetAttribute("isInDocView", isInDocView.ToString());
		}


		protected override void V3_ProcessClientCommand(string name)
		{
			switch (name)
			{
				case "returnDialogValue":
					tran._Type = ElCmd.GetAttribute("arg0");
					fillCommit(int.Parse(Request.QueryString["docID"]));
					break;
				case "SetType":
					tran._Type = ElCmd.GetAttribute("arg0");
					RefreshView();
					break;
				case "Save":
					Save(ElCmd.GetAttribute("arg0"));
					break;
				case "Fill":
					fillCommit(int.Parse(ElCmd.GetAttribute("arg0")));
					break;
				case "FillCorrecting":
					FillCorrecting(int.Parse(ElCmd.GetAttribute("arg0")));
					break;
				case "Delete":
					Delete(ElCmd.HasAttribute("arg0") ? ElCmd.GetAttribute("arg0") : null);
					break;
				default:
					base.V3_ProcessClientCommand(name);
					break;
			}

		}


		private void Save(string check)
		{
			if (ClientInfo.LeftAltCtrlShift)
			{
				V3CS_Alert(tran.SaveCommandText + "\n--изменений: " + tran.ModifiedCounter);
				return;
			}

			if (check.Equals("1")) //проверка данных перед сохранением
			{
				Hashtable ht = new Hashtable();
				CheckBeforeSave(ht);

				//if (RPLog.DilogRequred)
				if (ht.Count > 0)
				{
					StringWriter w = new StringWriter();
					bool critical = false;
					RenderOnCheckNotifications(w, ht, ref critical);

					if (critical) V3CS_Alert(w.ToString() + "\nСохранение фин.операции невозможно.");
					else JS.Write("if(confirm({0}))doSrvCmd('Save','0');", AddJSArg(w.ToString() + "\nВы уверены что хотите сохранить фин.операцию?"));
					return;
				}
			}

			tran.Save();

			if (Request.QueryString["docID"] != null || Request.QueryString["sourcedocID"] != null)
			{
				V3CS_Close(true);
			}
			else
			{
				string url = Request.Url.AbsolutePath + "?id=" + tran._ID;
				if (isInDocView) url += "&docview=yes";
				V3CS_Navigate(url);
			}
		}


		protected virtual void CheckBeforeSave(Hashtable ht)
		{
			if (tran._Description.Length > 300) ht["x0"] = new V3.OnCheckNotification("Длина текста в поле 'Примечания' превышает 300 символов.", true);

			if (tran._Type.Equals(V2.Transactions.TransactionType._Oplata) || tran._Type.Equals(V2.Transactions.TransactionType._KassaPrihod) || tran._Type.Equals(V2.Transactions.TransactionType._KassaRashod) || tran._Type.Equals(V2.Transactions.TransactionType._KassaPeremeschenie))
			{
				tran._Resource = tran._Currency;
				tran._Quantity = tran._Summ;
			}
			if (tran._Currency.Equals(Kesco.Lib.Web.DataObjectModel.Env._RusCurrency))
			{
				tran._SummRUB = tran._Summ;
			}

			//проверка заполненности обязательных полей
			if (!ValidateControls()) ht["x1"] = new V3.OnCheckNotification("Небходимо заполнить поля, выделенные желтым цветом.", true);

			if (tran._Type.Length == 0 || int.Parse(tran._Type) < 0) ht["x0"] = new V3.OnCheckNotification("Укажите конктретный тип фин. операции, а не группу", true);

			if (tran._DocOsnovaniye.Length == 0) ht["x2"] = new V3.OnCheckNotification("Не выбран документ основания операции", false);
			if (tran._DocPodtverzhdenie.Length == 0) ht["x3"] = new V3.OnCheckNotification("Не выбран документ подтверждения операции", false);
			if (!(tran._Type.Equals(V2.Transactions.TransactionType._KassaPrihod)
				|| tran._Type.Equals(V2.Transactions.TransactionType._KassaRashod)
				|| tran._Type.Equals(V2.Transactions.TransactionType._KassaPeremeschenie)))
				if (tran._DocDogovor.Length == 0) ht["x4"] = new V3.OnCheckNotification("Не выбран договор", false);
			//if(tran._DocPrilozhenie.Length==0)	ht["x5"]= new V3.OnCheckNotification("Не выбран тип фин.операции",true);

			//if(tran._PersonBefore.Length==0) ht[""]= new V3.OnCheckNotification("Необходимо заполнить лицо ДО",true);
			//if(tran._PersonAfter.Length==0) ht[""]= new V3.OnCheckNotification("Необходимо заполнить лицо После",true);
			if (tran._StoreBefore.Length == 0) ht["x6"] = new V3.OnCheckNotification("Не заполнен склад грузоотправителя", false);
			if (tran._StoreAfter.Length == 0) ht["x7"] = new V3.OnCheckNotification("Не заполнен склад грузополучателя", false);
			//if (!CheckNecessaryFields()) return;
		}


		private void Delete(string result)
		{
			if (result == null)
			{
				JS.Write("if (confirm('Вы уверены, что хотите удалить фин. операцию?')) doSrvCmd('Delete','-1');");
				return;
			}
			if (result.Equals("-1"))
			{
				try
				{
					tran.Delete();
					V3CS_Close(true);
				}
				catch (Exception ex)
				{
					V3CS_Alert(ex.Message);
				}
				//удаляем и закрываем окно
			}
		}


		private string getTransactionGroupID(string type)
		{
			string _ret = "0";
			SqlConnection cn = new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document);
			SqlCommand cm = cn.CreateCommand();
			try
			{
				cm.CommandText = @"SELECT КодГруппыТиповТранзакций FROM ТипыТранзакций WHERE КодТипаТранзакции=@type";
				cm.Parameters.Add("@type", type);
				cn.Open();
				object o = cm.ExecuteScalar();
				if (o != null) _ret = o.ToString();
			}
			catch (Exception ex)
			{
				Kesco.Lib.Log.Logger.WriteEx(new DetailedException(ex.Message, ex, cm));
			}
			finally
			{
				if (cn != null && cn.State == ConnectionState.Open) cn.Close();
			}
			return _ret;
		}


		protected string GetResourceBlockStyleDisplay()
		{
			string group = getTransactionGroupID(Type.Value);
			if (group.Equals("1") || group.Equals("3")) return "none";
			else return "block";
			//if(Type.Value.Equals("1")||Type.Value.Equals("6")||Type.Value.Equals("7")) return "none";

		}


		protected string GetSummaRURBlockStyleDisplay()
		{
			if (Valuta.Value.Equals(Kesco.Lib.Web.DataObjectModel.Env._RusCurrency)) return "none";
			else return "block";
		}


		protected override void RefreshView()
		{
			base.RefreshView();
			RefreshViewResourceBlock();
			RefreshViewSummaRURBlock();

			RefreshViewBeforeLabel();
			RefreshViewAfterLabel();
			RefreshViewPersonLabel();
			RefreshViewHranitelLabel();

			//RefreshViewNaznacheniePlatezha();
			RefreshViewZ();
		}


		private void RefreshViewResourceBlock()
		{
			JS.Write("document.getElementById('ResourceBlock').style.display='{0}';", GetResourceBlockStyleDisplay());
			StringWriter w = new StringWriter();
			RenderSkladLabel(w);
			JS.Write("document.getElementById('SkladLabel').innerHTML={0};", AddJSArg(w.ToString()));
		}


		private void RefreshViewSummaRURBlock()
		{
			JS.Write("document.getElementById('SummaRURBlock0').style.display=document.getElementById('SummaRURBlock1').style.display='{0}';", GetSummaRURBlockStyleDisplay());
		}


		private void Type_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			RefreshView();
		}


		private void Date_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			tran.RecalcSummaRUR();
		}


		private void Summa_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			tran.RecalcSummaRUR();
		}


		private void Valuta_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			RefreshViewSummaRURBlock();
			//V2.Transactions.TransactionType._Oplata
			//if (tran._Type == V2.Transactions.TransactionType._Oplata) tran._Resource = tran._Currency;
			if (tran._Type.Equals("1") || tran._Type.Equals("6") || tran._Type.Equals("7")) tran._Resource = tran._Currency;
			tran.RecalcSummaRUR();
		}


		private void Doc_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			V3.Doc doc = (V3.Doc)sender;

			doc.DataSource.Person.Clear();
			if (Platelshik.Value.Length > 0) doc.DataSource.Person.Add(int.Parse(Platelshik.Value));
			if (Poluchatel.Value.Length > 0) doc.DataSource.Person.Add(int.Parse(Poluchatel.Value));
			doc.DataSource.Person.Enabled = (doc.DataSource.Person.Count > 0);

			if (doc.Equals(Doc1))
			{
				#region Основание

				switch (Type.Value)
				{
					case V2.Transactions.TransactionType._Oplata:
						//было: "&types=2294,2295&выполнен=1";

						//выполненные служебные записки
						doc.DataSource.Type.Clear();
						doc.DataSource.Type.Add(Kesco.Lib.Web.DocTypes.DocType._SZ1, FOptItemFlags.Equals);
						doc.DataSource.Type.Add(Kesco.Lib.Web.DocTypes.DocType._SZ2, FOptItemFlags.Equals);
						doc.DataSource.Type.Add(Kesco.Lib.Web.DocTypes.DocType._SZ3, FOptItemFlags.Equals);
						doc.DataSource.Type.Add(Kesco.Lib.Web.DocTypes.DocType._SZ4, FOptItemFlags.Equals);
						doc.DataSource.Type.Add(Kesco.Lib.Web.DocTypes.DocType._SZ5, FOptItemFlags.Equals);
						doc.DataSource.Type.Enabled = doc.DataSource.Type.Fixed = true;

						doc.DataSource.Sign.Finished.Enabled = doc.DataSource.Sign.Finished.Fixed = true;
						break;

					case V2.Transactions.TransactionType._Realizatsiya:
						//было: &types=2296&выполнен=1

						doc.DataSource.Type.Clear();
						doc.DataSource.Type.Add(Kesco.Lib.Web.DocTypes.DocType._SZ_OTG, FOptItemFlags.Equals);
						doc.DataSource.Type.Enabled = doc.DataSource.Type.Fixed = true;

						doc.DataSource.Sign.Finished.Enabled = doc.DataSource.Sign.Finished.Fixed = true;
						break;
				}

				#endregion
			}
			else if (doc.Equals(Doc2))
			{
				#region Подтверждение

				switch (Type.Value)
				{
					case V2.Transactions.TransactionType._Oplata:
						//было: types=2098,2066,2259,2339&выполнен=1

						doc.DataSource.Type.Clear();
						doc.DataSource.Type.Add(Kesco.Lib.Web.DocTypes.DocType._Vypiska, FOptItemFlags.Equals);
						doc.DataSource.Type.Add(Kesco.Lib.Web.DocTypes.DocType._PlatezhnoePoruchenie, FOptItemFlags.Equals);
						doc.DataSource.Type.Add(Kesco.Lib.Web.DocTypes.DocType._Swift, FOptItemFlags.Equals);
						doc.DataSource.Type.Add(Kesco.Lib.Web.DocTypes.DocType._MemorialnyiOrder, FOptItemFlags.Equals);
						doc.DataSource.Type.Enabled = doc.DataSource.Type.Fixed = true;

						doc.DataSource.Sign.Finished.Enabled = doc.DataSource.Sign.Finished.Fixed = true;
						break;

					case V2.Transactions.TransactionType._Realizatsiya:
						//было: types=_TTN,_ActUSL &выполнен=1

						doc.DataSource.Type.Clear();
						doc.DataSource.Type.Add(Kesco.Lib.Web.DocTypes.DocType._TTN, FOptItemFlags.Equals);
						doc.DataSource.Type.Add(Kesco.Lib.Web.DocTypes.DocType._ActUSL, FOptItemFlags.Equals);
						doc.DataSource.Type.Enabled = doc.DataSource.Type.Fixed = true;

						doc.DataSource.Sign.Finished.Enabled = doc.DataSource.Sign.Finished.Fixed = true;

						break;
				}

				#endregion
			}
			else if (doc.Equals(Doc3))
			{
				doc.DataSource.Type.Clear();
				doc.DataSource.Type.Add(Kesco.Lib.Web.DocTypes.DocType._Dogovor, FOptItemFlags.Equals | FOptItemFlags.ChildOf);
				doc.DataSource.Type.Enabled = doc.DataSource.Type.Fixed = true;
			}
			else if (doc.Equals(Doc4))
			{
				doc.DataSource.Type.Clear();
				doc.DataSource.Type.Add(Kesco.Lib.Web.DocTypes.DocType._DogovorPrilozhenie, FOptItemFlags.Equals);
				doc.DataSource.Type.Enabled = doc.DataSource.Type.Fixed = true;

				if (tran._DocDogovor.Length > 0)
				{
					doc.DataSource.LinkedDoc.Clear();
					doc.DataSource.LinkedDoc.Add(tran._DocDogovor, FOptItemFlags.DirectChildOf);
					doc.DataSource.LinkedDoc.Enabled = doc.DataSource.Type.Fixed = true;
				}
			}
		}


		private void PlatelshikSklad_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			if (Platelshik.Value.Length > 0) PlatelshikSklad.DataSource.Rasporyaditel.Set(int.Parse(Platelshik.Value));
			PlatelshikSklad.DataSource.Rasporyaditel.Enabled = PlatelshikSklad.DataSource.Rasporyaditel.Fixed = PlatelshikSklad.DataSource.Rasporyaditel.Count > 0;

			PlatelshikSklad.DataSource.StoreActual.Value = tran._Date.Length == 0 ? DateTime.Today : tran.Date;
			PlatelshikSklad.DataSource.StoreActual.Enabled = PlatelshikSklad.DataSource.StoreActual.Fixed = true;

			if (tran._HranitelBefore.Length > 0) PlatelshikSklad.DataSource.Hranitel.Set(int.Parse(tran._HranitelBefore));
			PlatelshikSklad.DataSource.Hranitel.Enabled = PlatelshikSklad.DataSource.Hranitel.Fixed = PlatelshikSklad.DataSource.Hranitel.Count > 0;

			if (PlatelshikSklad.DataSource.Resource.Fixed = PlatelshikSklad.DataSource.Resource.Enabled = (tran._Resource.Length > 0))
				PlatelshikSklad.DataSource.Resource.Set(int.Parse(tran._Resource), FOptItemFlags.Equals | FOptItemFlags.ParentOf);

			PlatelshikSklad.DataSource.KindType.Set(1);
			PlatelshikSklad.DataSource.KindType.Enabled = PlatelshikSklad.DataSource.KindType.Fixed = true;
		}


		private void PoluchatelSklad_V3EV_BeforeSearch(object sender, EventArgs e)
		{
			if (Poluchatel.Value.Length > 0) PoluchatelSklad.DataSource.Rasporyaditel.Set(int.Parse(Poluchatel.Value));
			PoluchatelSklad.DataSource.Rasporyaditel.Enabled = PoluchatelSklad.DataSource.Rasporyaditel.Fixed = PoluchatelSklad.DataSource.Rasporyaditel.Count > 0;

			PoluchatelSklad.DataSource.StoreActual.Value = tran._Date.Length == 0 ? DateTime.Today : tran.Date;
			PoluchatelSklad.DataSource.StoreActual.Enabled = PoluchatelSklad.DataSource.StoreActual.Fixed = true;

			if (tran._HranitelAfter.Length > 0) PoluchatelSklad.DataSource.Hranitel.Set(int.Parse(tran._HranitelAfter));
			PoluchatelSklad.DataSource.Hranitel.Enabled = PlatelshikSklad.DataSource.Hranitel.Fixed = PoluchatelSklad.DataSource.Hranitel.Count > 0;

			if (PoluchatelSklad.DataSource.Resource.Fixed = PoluchatelSklad.DataSource.Resource.Enabled = (tran._Resource.Length > 0))
				PoluchatelSklad.DataSource.Resource.Set(int.Parse(tran._Resource), FOptItemFlags.Equals | FOptItemFlags.ParentOf);

			PoluchatelSklad.DataSource.KindType.Set(1);
			PoluchatelSklad.DataSource.KindType.Enabled = PoluchatelSklad.DataSource.KindType.Fixed = true;

		}


		private void PlatelshikSklad_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (tran._StoreBefore.Length > 0 && tran.StoreBefore._Rasporyaditel.Length > 0)
			{
				if (!tran._PersonBefore.Equals(tran.StoreBefore._Rasporyaditel))
				{
					tran._PersonBefore = tran.StoreBefore._Rasporyaditel;
					Platelshik_V3EV_Changed(sender, e);
				}
			}
		}


		private void PoluchatelSklad_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (tran._StoreAfter.Length > 0 && tran.StoreAfter._Rasporyaditel.Length > 0)
			{
				if (!tran._PersonAfter.Equals(tran.StoreAfter._Rasporyaditel))
				{
					tran._PersonAfter = tran.StoreAfter._Rasporyaditel;
					Poluchatel_V3EV_Changed(sender, e);
				}
			}
		}


		private void Platelshik_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			if (tran._PersonBefore.Length > 0) tran._BusinessProjectBefore = tran.PersonBefore._BProject;
			else
			{
				tran._StoreBefore = "";
				tran._BusinessProjectBefore = "";
			}

			PlatelshikSklad.TryFindSingleValue();
		}


		private void Poluchatel_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;

			if (tran._PersonAfter.Length > 0) tran._BusinessProjectAfter = tran.PersonAfter._BProject;
			else
			{
				tran._StoreAfter = "";
				tran._BusinessProjectAfter = "";
			}

			PoluchatelSklad.TryFindSingleValue();
		}


		private void HranitelBefore_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			if (tran._StoreBefore.Length > 0)
				if (!tran.StoreBefore._Hranitel.Equals(e.NewValue)) tran._StoreBefore = "";
			if (e.NewValue.Length > 0)
				PlatelshikSklad.TryFindSingleValue();
		}


		private void HranitelAfter_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.OldValue.Equals(e.NewValue)) return;
			if (tran._StoreAfter.Length > 0)
				if (!tran.StoreAfter._Hranitel.Equals(e.NewValue)) tran._StoreAfter = "";

			if (e.NewValue.Length > 0)
				PoluchatelSklad.TryFindSingleValue();
		}


		protected void RenderEditor(TextWriter w)
		{
			if (!tran.New && tran._Editor.Length > 0)
			{
				w.Write("Изменил: ");
				w.Write(tran.Editor._Name);
				if (tran._Edited.Length > 0)
					w.Write("<script>document.getElementById('divModify').innerHTML+=' Изменено: ' + Kesco_ClientToLocalTime('{0}','{1}') + '<br/><br/>'; </script>", (tran.Edited).ToString("yyyy-MM-dd HH:mm:ss"), "dd.mm.yyyy hh:mi:ss");
			}
		}


		private void RefreshViewSkladBeforeInfo()
		{
			//			StringWriter w = new StringWriter();
			//			RenderSkladBeforeInfo(w);
			//			JS.Write("document.getElementById('SkladBeforeInfo').innerHTML={0};",AddJSArg(w.ToString()));

		}


		protected void RenderSkladBeforeInfoBlock(TextWriter w)
		{
			w.Write("<span id=\"SkladBeforeInfo\">");
			RenderSkladBeforeInfo(w);
			w.Write("</span>");
		}


		private void RenderSkladBeforeInfo(TextWriter w)
		{
			if (tran._StoreBefore.Length == 0) return;
			RenderSkladInfo(w, tran.StoreBefore);
		}


		private void RefreshViewSkladAfterInfo()
		{
			//			StringWriter w = new StringWriter();
			//			RenderSkladAfterInfo(w);
			//			JS.Write("document.getElementById('SkladAfterInfo').innerHTML={0};",AddJSArg(w.ToString()));
		}


		protected void RenderSkladAfterInfoBlock(TextWriter w)
		{
			w.Write("<span id=\"SkladAfterInfo\">");
			RenderSkladAfterInfo(w);
			w.Write("</span>");
		}


		private void RenderSkladAfterInfo(TextWriter w)
		{
			if (tran._StoreAfter.Length == 0) return;
			RenderSkladInfo(w, tran.StoreAfter);
		}


		private void RenderSkladInfo(TextWriter w, V2.Persons.Sklad2 skl)
		{
			if (skl._Hranitel.Length > 0)
			{
				RenderLinkPerson(w, skl._Hranitel);
				w.Write(skl.Hranitel._Name);
				RenderLinkEnd(w);
			}
		}


		private void Doc_V3EV_Changed(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.NewValue.Length > 0)
			{
				FillFromDocument(e.NewValue);
			}
			else
			{
				if (sender.Equals(Doc3)) tran._DocPrilozhenie = "";
			}

			//			if (sender.Equals( Doc2 ) && tran.New)
			//			{
			//				if (tran._DocPodtverzhdenie.Length > 0 && !tran.DocPodtverzhdenie.Unavailable 
			//					&& !tran.DocPodtverzhdenie.Type.Unavailable  && tran.DocPodtverzhdenie.Type.AutoTran)
			//				{
			//					JS.Write( "alert('Для данного типа документа подтвержения предусмотрено только автоматическое создание фин. операций!');" );
			//					tran._DocPodtverzhdenie = e.OldValue;
			//
			//				}
			//			
			//			}
		}


		private void FillFromDocument(string _doc)
		{
			V2.Docs.Doc doc = V2.Docs.Doc.CreateConcrete(_doc);
			// создание ФО по корректирующим (-емым) реализациям
			if (doc._Type == Kesco.Lib.Web.DocTypes.DocType._ActUSL && (((V2.Docs.AKTS.AktUsl)doc)._CorrectingDoc.Length > 0 || ((V2.Docs.AKTS.AktUsl)doc).IsCorrected)
				|| doc._Type == Kesco.Lib.Web.DocTypes.DocType._TTN && (((V2.Docs.SCH.Nakladnaya)doc)._CorrectingDoc.Length > 0 || ((V2.Docs.SCH.Nakladnaya)doc).IsCorrected))
			{
				string msg = "Документ входит в цепочку корректирующих документов. Создание фин. операций по данному документу пересоздаст фин. операции по всей цепочке документов (корерктируемых-оснований и корректирующих-вытекающих). Продолжить?";

				JS.Write(@"if(!confirm({0}))", AddJSArg(msg));
				JS.Write("{");
				V3CS_Close(true);
				JS.Write("}");
				JS.Write("else doSrvCmd('FillCorrecting', {0});", _doc);

			}
			else if (Check4Duplicates(_doc) && CheckDogovorParameters(_doc))
			{
				fillCommit(int.Parse(_doc));
			}
		}


		private bool CheckDogovorParameters(string docID)
		{
			V2.Docs.Doc doc = V2.Docs.Doc.CreateConcrete(docID);

			string body = "";

			if (doc._Type.Equals("2066") || doc._Type.Equals("2259") || doc._Type.Equals("2339")) //оплаты
			{
				string _d = ((V2.Docs.Payments.Payment)doc)._Dogovor;
				if (_d.Length > 0)
				{
					V2.Docs.Dogovora.Dogovor d = new V2.Docs.Dogovora.Dogovor(_d);
					if (d._Type.Equals("2313") || d._Type.Equals("2340")) //Для договоров займа и кредита
					{
						body = @"
<TABLE width=100% >
	<TR>
		<TD colspan=2 align=center>Определите тип операции</TD>
	</TR>
	<TR>
		<TD><a href='javascript:window.returnValue=" + V2.Transactions.TransactionType._Zaim + @";window.close();'>Займ</a></TD>
		<TD><a href='javascript:window.returnValue=" + V2.Transactions.TransactionType._OplataProcent + @";window.close();'>Проценты</a></TD>
	</TR>
</TABLE>";
					}

					if (d._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._DogovorAgent))
					{
						body = @"
<TABLE width=100% >
	<TR>
		<TD colspan=2 align=center>Определите тип операции</TD>
	</TR>
	<TR>
		<TD><a href='javascript:window.returnValue=" + V2.Transactions.TransactionType._OplataAgentPremiya + @";window.close();'>Выплата агентского вознаграждения</a></TD>
		<TD><a href='javascript:window.returnValue=" + V2.Transactions.TransactionType._OplataPerson1Agent + @";window.close();'>За перевыставляемые услуги</a></TD>
	</TR>
</TABLE>";

					}
				}

				if (body.Length == 0 && doc._Person1 == doc._Person2)
				{
					body = @"
<TABLE width=100% >
	<TR>
		<TD align=center>Определите тип операции</TD>
	</TR>
	<TR>		
		<TD><a href='javascript:window.returnValue=" + V2.Transactions.TransactionType._MovingBetween + @";window.close();'>Перемещение денежных средств между р./с. компании</a></TD>
	</TR>
</TABLE>";
				}


				if (body.Length == 0 && doc._Person2.Length > 0)
				{
					if (doc.Person2._Bik.Length > 0 || doc.Person2._Swift.Length > 0)
					{
						body = @"
<TABLE width=100% >
	<TR>
		<TD colspan=4 align=center>Определите тип операции c банком</TD>
	</TR>
	<TR>
		<TD><a href='javascript:window.returnValue=" + V2.Transactions.TransactionType._KonvertaciyaValyuti + @";window.close();'>Конверсионная операция</a></TD>
		<TD><a href='javascript:window.returnValue=" + V2.Transactions.TransactionType._BankCommision + @";window.close();'>Банковская комиссия</a></TD>
		<TD><a href='javascript:window.returnValue=" + V2.Transactions.TransactionType._Oplata + @";window.close();'>Оплата за реализацию</a></TD>
		<TD><a href='javascript:window.returnValue=" + V2.Transactions.TransactionType._OplataProcent + @";window.close();'>Оплата % по займам и кредитам</a></TD>

	</TR>
</TABLE>";
					}

				}

				if (body.Length == 0 && doc._Person1.Length > 0)
				{
					if (doc.Person1._Bik.Length > 0 || doc.Person1._Swift.Length > 0)
					{
						body = @"
<TABLE width=100% >
	<TR>
		<TD colspan=3 align=center>Определите тип операции c банком</TD>
	</TR>
	<TR>
		<TD><a href='javascript:window.returnValue=" + V2.Transactions.TransactionType._KonvertaciyaValyuti + @";window.close();'>Конверсионная операция</a></TD>
		<TD><a href='javascript:window.returnValue=" + V2.Transactions.TransactionType._Oplata + @";window.close();'>Оплата за реализацию</a></TD>
		<TD><a href='javascript:window.returnValue=" + V2.Transactions.TransactionType._OplataProcent + @";window.close();'>Оплата % по займам и кредитам</a></TD>
	</TR>
</TABLE>";
					}

				}

				if (body.Length == 0)
				{

					body = @"
<TABLE width=100% >
	<TR>
		<TD colspan=2 align=center>Определите тип операции</TD>
	</TR>
	<TR>		
		<TD><a href='javascript:window.returnValue=" + V2.Transactions.TransactionType._Oplata + @";window.close();'>Оплата за реализацию</a></TD>
		<TD><a href='javascript:window.returnValue=" + V2.Transactions.TransactionType._OplataProcent + @";window.close();'>Оплата % по займам и кредитам</a></TD>
	</TR>
</TABLE>";
				}

			}

			if (!postRequest && body.Length > 0)
			{
				ShowDialog(body, "450", "100");
				return false;
			}
			return true;
		}


		private void fillCommit(int _doc)
		{
			V2.Docs.Doc doc = V2.Docs.Doc.CreateConcrete(_doc.ToString());
			bool isnew = tran.New;
			try
			{
				doc.FillTransaction(tran);

				if (tran._Type.Length > 0 && (Request.QueryString["docID"] != null || Request.QueryString["sourceDocID"] != null))
					tran.Save();
			}
			catch (Exception ex)
			{
				throw new Kesco.Lib.Log.DetailedException(ex.Message, ex, "");
			}
			RefreshView();
			if (isnew && !tran.New)
			{
				JS.Write("alert({0});", AddJSArg("Транзакции успешно созданы!"));
				V3CS_Close(true);
				return;
			}
		}


		/// <summary>
		/// Пересоздание ФО по цепочке корректирующих документов
		/// </summary>
		/// <param name="docId">идентификатор документа, по которому пользователь создает ФО</param>
		private void FillCorrecting(int docId)
		{
			V2.Docs.Doc doc = V2.Docs.Doc.CreateConcrete(docId.ToString());
			if (doc._Type != Kesco.Lib.Web.DocTypes.DocType._ActUSL && doc._Type != Kesco.Lib.Web.DocTypes.DocType._TTN) return;

			if (doc._Type == Kesco.Lib.Web.DocTypes.DocType._ActUSL)
			{
				string _SequelAkt = ((V2.Docs.AKTS.AktUsl)doc)._CorrectingSequelDoc;

				while (_SequelAkt.Length > 0)
				{
					doc = V2.Docs.Doc.CreateConcrete(_SequelAkt);
					_SequelAkt = ((V2.Docs.AKTS.AktUsl)doc)._CorrectingSequelDoc;
				}
			}
			else if (doc._Type == Kesco.Lib.Web.DocTypes.DocType._TTN)
			{
				string _SequelTTN = ((V2.Docs.SCH.Nakladnaya)doc)._CorrectingSequelDoc;

				while (_SequelTTN.Length > 0)
				{
					doc = V2.Docs.Doc.CreateConcrete(_SequelTTN);
					_SequelTTN = ((V2.Docs.SCH.Nakladnaya)doc)._CorrectingSequelDoc;
				}
			}

			try
			{
				// старший корректирующий документ
				doc.FillTransaction(tran, true);
			}
			catch (Exception ex)
			{
				RefreshView();  // без этой говнезии вылазила скриптовая ошибка IE - надо будет кому-то разобраться...
				V3CS_Close(false);

				throw new Kesco.Lib.Log.DetailedException(ex.Message, ex, "");
			}

			RefreshView();  // без этой говнезии вылазила скриптовая ошибка IE - надо будет кому-то разобраться...
			V3CS_Alert("Транзакции успешно созданы!");
			V3CS_Close(true);
		}


		private bool Check4Duplicates(string docid)
		{
			if (!tran.Check4Duplicates(docid) || IsAuto)
			{
				return true;
			}
			string msg = "В системе уже содержится фин. операция с таким документом подтверждения оплаты. Создадим ещё одну фин. операцию?";

			JS.Write(@"if(!confirm({0}))", AddJSArg(msg));
			JS.Write("{");
			V3CS_Close(true);
			JS.Write("}");
			JS.Write("else doSrvCmd('Fill', {0});", docid);

			return false;
		}


		private void PlatelshikSklad_PreRender(object sender, EventArgs e)
		{
			if (tran._StoreBefore.Length == 0)
			{
				PlatelshikSklad.ValueText = "";
			}
			else
			{
				if (!tran.StoreBefore.Unavailable)
					PlatelshikSklad.ValueText = tran.StoreBefore.Name + " - " + tran.StoreBefore.Type._Name;
				else
					PlatelshikSklad.ValueText = "#" + tran._StoreBefore;
			}

			RefreshViewSkladBeforeInfo();
		}


		private void PoluchatelSklad_PreRender(object sender, EventArgs e)
		{
			if (tran._StoreAfter.Length == 0)
			{
				PoluchatelSklad.ValueText = "";
			}
			else
			{
				if (!tran.StoreAfter.Unavailable)
					PoluchatelSklad.ValueText = tran.StoreAfter.Name + " - " + tran.StoreAfter.Type._Name;
				else
					PoluchatelSklad.ValueText = "#" + tran._StoreAfter;
			}

			RefreshViewSkladAfterInfo();
		}


		private void PersonBeforeName_TextChanged(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (Poluchatel != null)
				if (e.NewValue.Length > 0 && e.NewValue.Equals(Poluchatel.ValueText))
				{
					SwapPersonBeforeAfter();
					Platelshik.CancelSearch = true;
				}
		}


		private void PersonAfterName_TextChanged(V3.KescoControl sender, V3.ChangedEventArgs e)
		{
			if (e.NewValue.Length > 0 && e.NewValue.Equals(Platelshik.ValueText))
			{
				SwapPersonBeforeAfter();
				Poluchatel.CancelSearch = true;
			}
		}


		protected void SwapPersonBeforeAfter()
		{
			tran.SwapPersonBeforeAfter();
			if (tran._StoreAfter.Length == 0) PoluchatelSklad.TryFindSingleValue();
			if (tran._StoreBefore.Length == 0) PlatelshikSklad.TryFindSingleValue();
			//if (pay.PoluchatelBankRSField!=null) _PoluchatelBankRS.TryFindSingleValue();
		}

		#region BeforeLabel

		private void RefreshViewBeforeLabel()
		{
			StringWriter w = new StringWriter();
			RenderBeforeLabel(w);
			JS.Write("document.getElementById('BeforeLabel').innerHTML={0};", AddJSArg(w.ToString()));
		}


		protected void RenderBeforeLabelBlock(TextWriter w)
		{
			w.Write("<span id=\"BeforeLabel\">");
			RenderBeforeLabel(w);
			w.Write("</span>");
		}


		private void RenderBeforeLabel(TextWriter w)
		{
			switch (tran._Type)
			{
				case "7":
				case "6":
				case V2.Transactions.TransactionType._Oplata:
					w.Write("Плательщик");
					break;
				default:
					w.Write("До фин. операции");
					break;
			}
		}

		#endregion

		#region AfterLabel

		private void RefreshViewAfterLabel()
		{
			StringWriter w = new StringWriter();
			RenderAfterLabel(w);
			JS.Write("document.getElementById('AfterLabel').innerHTML={0};", AddJSArg(w.ToString()));
		}


		protected void RenderAfterLabelBlock(TextWriter w)
		{
			w.Write("<span id=\"AfterLabel\">");
			RenderAfterLabel(w);
			w.Write("</span>");
		}


		private void RenderAfterLabel(TextWriter w)
		{
			switch (tran._Type)
			{
				case "7":
				case "6":
				case V2.Transactions.TransactionType._Oplata:
					w.Write("Получатель");
					break;
				default:
					w.Write("После фин. операции");
					break;
			}
		}

		#endregion

		#region PersonLabel

		private void RefreshViewPersonLabel()
		{
			StringWriter w = new StringWriter();
			RenderPersonLabel(w);
			JS.Write("document.getElementById('PersonLabel').innerHTML={0};", AddJSArg(w.ToString()));
		}


		protected void RenderPersonLabelBlock(TextWriter w)
		{
			w.Write("<span id=\"PersonLabel\">");
			RenderPersonLabel(w);
			w.Write("</span>");
		}


		private void RenderPersonLabel(TextWriter w)
		{
			switch (tran._Type)
			{
				case "7":
				case "6":
				case V2.Transactions.TransactionType._Oplata:
					w.Write("Наименование");
					break;
				default:
					w.Write("Владелец");
					break;
			}
		}

		#endregion

		#region HranitelLabel

		private void RefreshViewHranitelLabel()
		{
			StringWriter w = new StringWriter();
			RenderHranitelLabel(w);
			JS.Write("document.getElementById('HranitelLabel').innerHTML={0};", AddJSArg(w.ToString()));
		}


		protected void RenderHranitelLabelBlock(TextWriter w)
		{
			w.Write("<span id=\"HranitelLabel\">");
			RenderHranitelLabel(w);
			w.Write("</span>");
		}


		private void RenderHranitelLabel(TextWriter w)
		{
			switch (tran._Type)
			{
				case "7":
				case "6":
				case V2.Transactions.TransactionType._Oplata:
					w.Write("Банк");
					break;
				default:
					w.Write("Хранитель");
					break;
			}
		}

		#endregion

		protected void RenderSkladLabel(TextWriter w)
		{
			switch (tran._Type)
			{
				case "7":
				case "6":
				case V2.Transactions.TransactionType._Oplata:
					w.Write("Счет");
					break;
				default:
					w.Write("Склад");
					break;
			}
		}


		private void RefreshViewNaznacheniePlatezha()
		{
			JS.Write("document.getElementById('NaznacheniePlatezhaContainer').style.display='{0}';", NaznacheniePlatezhaContainerStyleDisplay);
			JS.Write("document.getElementById('NaznacheniePlatezha').innerHTML={0};", AddJSArg(NaznacheniePlatezha));
		}


		protected string NaznacheniePlatezhaContainerStyleDisplay
		{
			get
			{
				if (tran._DocPodtverzhdenie.Length == 0) return "none";
				if (!tran.DocPodtverzhdenie._Type.Equals(Kesco.Lib.Web.DocTypes.DocType._PlatezhnoePoruchenie)) return "none";
				if (tran.DocPodtverzhdenie.Unavailable || tran.DocPodtverzhdenie.DataUnavailable) return "none";
				return "block";
			}
		}

		protected string NaznacheniePlatezha
		{
			get
			{
				if (NaznacheniePlatezhaContainerStyleDisplay.Equals("none")) return "";
				V2.Docs.Payments.PP pp = new V2.Docs.Payments.PP(tran._DocPodtverzhdenie);
				return pp._Naznachenie;
			}
		}


		protected void RefreshViewZ()
		{
			StringWriter w = new StringWriter();
			RenderZ(w);
			JS.Write("document.getElementById('z').innerHTML={0};", AddJSArg(w.ToString()));
		}


		protected void RenderZBlock(TextWriter w)
		{
			w.Write("<span id=\"z\">");
			RenderZ(w);
			w.Write("</span>");
		}


		protected void RenderZ(TextWriter w)
		{
			if (tran._DocDogovor.Length == 0) return;

			if (!(tran.DocDogovor._Type.Equals("2313") || tran.DocDogovor._Type.Equals("2340"))) return;

			w.Write("<br><table><tr>");
			w.Write("<td width=\"80px\"></td><td><input type=\"radio\" id=\"z0\"  onclick=\"doSrvCmd('SetType','3');\" ");
			if (tran._Type.Equals("3")) w.Write(" checked");
			w.Write("></td><td><label for=\"z0\">Оплата процентов</label></td>");

			w.Write("<td><input type=\"radio\" id=\"z1\" onclick=\"doSrvCmd('SetType','6');\" ");
			if (tran._Type.Equals("6")) w.Write(" checked");
			w.Write("></td><td><label for=\"z1\">Получение/возврат займа</label></td>");

			//			w.Write("<td><input type=\"radio\" id=\"z2\" onclick=\"doSrvCmd('SetType','7');\" ");
			//			if (tran._Type.Equals("7")) w.Write(" checked");
			//			w.Write("></td><td><label for=\"z2\">Комиссия</label></td>");

			w.Write("</tr></table>");
		}
	}
}
