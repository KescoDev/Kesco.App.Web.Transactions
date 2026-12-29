document.getElementById('пƒиапозон').AfterValueChanged = контрольƒаты;
document.getElementById('пƒата—').AfterValueChanged = изменениеƒаты;
document.getElementById('пƒатаѕќ').AfterValueChanged = изменениеƒаты;




function initDates(obj)
{
	arr = obj.rows[0].cells[0].;
	alert(arr.length);
	
	//document.getElementById('пƒиапозон').AfterValueChanged = контрольƒаты;
	//document.getElementById('пƒата—').AfterValueChanged = изменениеƒаты;
	//document.getElementById('пƒатаѕќ').AfterValueChanged = изменениеƒаты;
}


function контрольƒаты(obj)
{
	if (obj.value==1)
	{
		document.getElementById("nameS").style.display = "none";
		document.getElementById("namePO").style.display = "none";
		document.getElementById("fieldPO").style.display = "none";
		
	}
	else
	{ 
		document.getElementById("nameS").style.display = "block";
		document.getElementById("namePO").style.display = "block";
		document.getElementById("fieldPO").style.display = "block";
	}
	
	setDates(obj);
}

function dateControlsState(st)
{
	//return;
	switch(st)
	{
		case 0:
			//document.getElementById('пƒата—').setState(8);
			//document.getElementById('пƒатаѕќ').setState(8);
			document.getElementById('tButtonN').disabled = false;
			document.getElementById('tButtonP').disabled = false;
			break;
		case 1:
			//document.getElementById('пƒата—').setState(1);
			//document.getElementById('пƒатаѕќ').setState(1);
			document.getElementById('tButtonN').disabled = true;
			document.getElementById('tButtonP').disabled = true;
			break;
	}
}

function setDates(obj)
{
	var d = new Date();
	
	switch(obj.value)
	{
		case "1": //день
			document.getElementById('пƒата—').setValue(d.getDate()+'.'+(d.getMonth()+1)+'.'+d.getFullYear());
			document.getElementById('пƒатаѕќ').setValue(d.getDate()+'.'+(d.getMonth()+1)+'.'+d.getFullYear());
			dateControlsState(0);
			break;
		case "2": //недел€
			d.setDate(d.getDate()-d.getDay()+1);
			document.getElementById('пƒата—').setValue(d.getDate()+'.'+(d.getMonth()+1)+'.'+d.getFullYear());
			d.setDate(d.getDate()+6);
			document.getElementById('пƒатаѕќ').setValue(d.getDate()+'.'+(d.getMonth()+1)+'.'+d.getFullYear());
			dateControlsState(0);
			break;
		case "3": //мес€ц
			document.getElementById('пƒата—').setValue('1.'+(d.getMonth()+1)+'.'+d.getFullYear());
			d = new Date((d.getMonth()+2)+'/'+'1/'+d.getYear());
			d.setDate(d.getDate()-1);
			document.getElementById('пƒатаѕќ').setValue(d.getDate()+'.'+(d.getMonth()+1)+'.'+d.getFullYear());
			dateControlsState(0);
			break;
		case "4": //квартал
			if (d < new Date('4/1/'+d.getYear()))
				d = new Date('1/1/'+d.getYear());
			else if(d < new Date('7/1/'+d.getYear()))
				d = new Date('4/1/'+d.getYear());
			else if(d < new Date('10/1/'+d.getYear()))
				d = new Date('7/1/'+d.getYear());
			else
				d = new Date('10/1/'+d.getYear());
				
			document.getElementById('пƒата—').setValue('1.'+(d.getMonth()+1)+'.'+d.getFullYear());
			d = new Date((d.getMonth()+4)+'/1/'+d.getYear());
			d.setDate(d.getDate()-1);
			document.getElementById('пƒатаѕќ').setValue(d.getDate()+'.'+(d.getMonth()+1)+'.'+d.getFullYear());
			dateControlsState(0);
			break;
		case "5": //год
			document.getElementById('пƒата—').setValue('1.1.'+d.getFullYear());
			document.getElementById('пƒатаѕќ').setValue('31.12.'+d.getFullYear());
			dateControlsState(0);
			break;
		case "6": //произвольно
			if (event.srcElement.id == 'пƒата—inp' || event.srcElement.id == 'пƒатаѕќinp')
			{
				dateNext();
			}
			else
			{
				document.getElementById('пƒата—').setValue('');
				document.getElementById('пƒатаѕќ').setValue('');
			}
			dateControlsState(1);
			break;
	}
}

function изменениеƒаты()
{
	if (event.srcElement.id == 'пƒата—inp' || event.srcElement.id == 'пƒатаѕќinp')
		if (document.getElementById('пƒиапозон').value != "1")
		{
			document.getElementById('пƒиапозон').setValue(6);
			dateNext();
		}
		else
		{
			d = event.srcElement.hinp.value;
			document.getElementById('пƒата—').setValue(d.getDate()+'.'+(d.getMonth()+1)+'.'+d.getFullYear());
			document.getElementById('пƒатаѕќ').setValue(d.getDate()+'.'+(d.getMonth()+1)+'.'+d.getFullYear());	
		}
}

function dateNext()
{
	r = new RegExp("(\\d\\d).(\\d\\d).(\\d\\d\\d\\d)","i");
	dd1 = r.exec(document.getElementById('пƒата—').value);
	dd2 = r.exec(document.getElementById('пƒатаѕќ').value);
	
	if (dd1 == null || dd2 == null) return;
	
	d1 = new Date(dd1[2]+'/'+dd1[1]+'/'+dd1[3]);
	d2 = new Date(dd2[2]+'/'+dd2[1]+'/'+dd2[3]);
	switch(document.getElementById('пƒиапозон').value)
	{
		case "1":
			d1.setDate(d1.getDate()+1);
			d2.setDate(d2.getDate()+1);
			break;
		case "2":
			d1.setDate(d1.getDate()+7);
			d2.setDate(d2.getDate()+7);
			break;
		case "3":
			d1.setMonth(d1.getMonth()+1);
			d2 = new Date(d1.getFullYear(),d1.getMonth()+1,1);
			d2.setDate(d2.getDate()-1);
			break;
		case "4":
			d1.setMonth(d1.getMonth()+3);
			d2 = new Date(d1.getFullYear(),d1.getMonth()+3,1);
			d2.setDate(d2.getDate()-1);
			break;
		case "5": //год
			d1.setYear(d1.getFullYear()+1);
			d2 = new Date(d1.getFullYear()+1,d1.getMonth(),1);
			d2.setDate(d2.getDate()-1);
			break;
		case "6": //произвольно выставл€ем даты
			if (d1 > d2)
				d2 = d1;
			break;
	}
	
	document.getElementById('пƒата—').setValue(d1.getDate()+'.'+(d1.getMonth()+1)+'.'+d1.getFullYear());
	document.getElementById('пƒатаѕќ').setValue(d2.getDate()+'.'+(d2.getMonth()+1)+'.'+d2.getFullYear());
}

function datePrev()
{
	r = new RegExp("(\\d\\d).(\\d\\d).(\\d\\d\\d\\d)","i");
	dd1 = r.exec(document.getElementById('пƒата—').value);
	dd2 = r.exec(document.getElementById('пƒатаѕќ').value);
	
	d1 = new Date(dd1[2]+'/'+dd1[1]+'/'+dd1[3]);
	d2 = new Date(dd2[2]+'/'+dd2[1]+'/'+dd2[3]);
	switch(document.getElementById('пƒиапозон').value)
	{
		case "1":
			d1.setDate(d1.getDate()-1);
			d2.setDate(d2.getDate()-1);
			break;
		case "2":
			d1.setDate(d1.getDate()-7);
			d2.setDate(d2.getDate()-7);
			break;
		case "3":
			d1.setMonth(d1.getMonth()-1);
			d2 = new Date(d1.getFullYear(),d1.getMonth()+1,1);
			d2.setDate(d2.getDate()-1);
			break;
		case "4":
			d1.setMonth(d1.getMonth()-3);
			d2 = new Date(d1.getFullYear(),d1.getMonth()+3,1);
			d2.setDate(d2.getDate()-1);
			break;
		case "5": //год
			d1.setYear(d1.getFullYear()-1);
			d2 = new Date(d1.getFullYear()+1,d1.getMonth(),1);
			d2.setDate(d2.getDate()-1);
			break;
	}
	
	document.getElementById('пƒата—').setValue(d1.getDate()+'.'+(d1.getMonth()+1)+'.'+d1.getFullYear());
	document.getElementById('пƒатаѕќ').setValue(d2.getDate()+'.'+(d2.getMonth()+1)+'.'+d2.getFullYear());
}

function showPanel()
{

	if (arguments.length == 0)
	{
		if (document.getElementById("tr3").style.display == "none")
			val = "block";
		else
			val = "none";
	}
	else if (arguments.length == 1)
	{
		if (arguments[0] == true || arguments[0] == 'true')
			val = "block";
		else
			val = "none";
	}
	
		
	if (val == "none")
		document.getElementById('imgSwitch').src = document.getElementById('imgSwitch').src.replace('ScrollUpEnabled.gif','ScrollDownEnabled.gif');
	else if (val == "block")
		document.getElementById('imgSwitch').src = document.getElementById('imgSwitch').src.replace('ScrollDownEnabled.gif','ScrollUpEnabled.gif');
	
	
	for(i=1;i<10;i++)
		if (document.getElementById("tr"+i) != null)
			document.getElementById("tr"+i).style.display = val;
}


function doSearch()
{

	
	var searchStr = new String();
	searchStr = "тип="+ document.getElementById('п“ип').value;
	if (document.getElementById('пѕлательщик').isChanged())
		searchStr += "&пл="+document.getElementById('пѕлательщик').value;
		
	if (document.getElementById('пѕолучатель').isChanged())
		searchStr += "&пол="+document.getElementById('пѕолучатель').value;
		
	
	if (document.getElementById('пѕлательщик—клад').isChanged())
		searchStr += "&пл—клад="+document.getElementById('пѕлательщик—клад').value;
		
	if (document.getElementById('пѕолучатель—клад').isChanged())
		searchStr += "&пол—клад="+document.getElementById('пѕолучатель—клад').value;	
		
	if (document.getElementById('п редитѕроект').isChanged())
		searchStr += "&плѕроект="+document.getElementById('п редитѕроект').value;
		
	if (document.getElementById('п редитѕроектѕќƒ').value == "1")
		searchStr += "&плѕроектѕќƒ=true";
		
	if (document.getElementById('пƒебетѕроект').isChanged())
		searchStr += "&полѕроект="+document.getElementById('пƒебетѕроект').value;	
		
	if (document.getElementById('пƒебетѕроектѕќƒ').value == "1")
		searchStr += "&полѕроектѕќƒ=true";
	
		
	if (document.getElementById('пƒата—').isChanged())
		searchStr += "&дата—="+document.getElementById('пƒата—').value;
		
	if (document.getElementById('пƒатаѕќ').isChanged())
		searchStr += "&датаѕќ="+document.getElementById('пƒатаѕќ').value;
		
	
	if (document.getElementById('п—умма—').isChanged())
		searchStr += "&сумма—="+document.getElementById('п—умма—').value;
		
	if (document.getElementById('п—уммаѕќ').isChanged())
		searchStr += "&суммаѕќ="+document.getElementById('п—уммаѕќ').value;

	if (document.getElementById('п¬алюта').isChanged())
		searchStr += "& од¬алюты="+document.getElementById('п¬алюта').value;
		
	if (document.getElementById('п‘ильтр').isChanged())
		searchStr += "&profile="+document.getElementById('п‘ильтр').value;
		
	if (document.getElementById('п»зменил').isChanged())
		searchStr += "&изменил="+document.getElementById('п»зменил').value;
		
	if (document.getElementById('п»зменено—').isChanged())
		searchStr += "&изменено—='"+document.getElementById('п»зменено—').value+"'";
	
	if (document.getElementById('п»змененоѕќ').isChanged())
		searchStr += "&измененоѕќ='"+document.getElementById('п»змененоѕќ').value+"'";
		
	if (document.getElementById('пƒокумент').value != "")
		searchStr += "&кодƒокументаќсновани€="+document.getElementById('пƒокумент').value;
		
	if (document.getElementById('п–есурс') !=null)
	{
		if (document.getElementById('п оличество—').isChanged())
			searchStr += "&количество—="+document.getElementById('п оличество—').value;
		
		if (document.getElementById('п оличествоѕќ').isChanged())
			searchStr += "&количествоѕќ="+document.getElementById('п оличествоѕќ').value;

		if (document.getElementById('п–есурс').isChanged())
			searchStr += "& од–есурса="+document.getElementById('п–есурс').value;
			
		if (document.getElementById('п–есурсѕќƒ').value == "1")
			searchStr += "& од–есурсаѕќƒ=true";
		
	}
	
	//if (dgColumns!=null && dgColumns.document.getElementById('refillColumns').value != "")
	//	searchStr += "&refill=true";
		
	searchStr += "&TransactionColumns="+_TransactionColumns;
	searchStr += "&pageLen="+ document.getElementById('п«аписей').value;
		
	document.getElementById('dg').src="dgSearch.aspx?"+searchStr+"&columns"+_TransactionColumns;
	//document.getElementById('dg').src="list.aspx?"+searchStr;
}

function clearFilter()
{

	//document.getElementById('пƒиапозон').setValue(1);
	//контрольƒаты(document.getElementById('пƒиапозон'));

	document.getElementById('пѕлательщик').setValue("");
	document.getElementById('пѕолучатель').setValue("");
	
	document.getElementById('п—умма—').setValue("");
	document.getElementById('п—уммаѕќ').setValue("");
	document.getElementById('п¬алюта').setValue("");
	document.getElementById('п‘ильтр').setValue("");
	
	
	document.getElementById('пѕлательщик—клад').setValue("");
	document.getElementById('пѕолучатель—клад').setValue("");
	document.getElementById('п редитѕроект').setValue("");
	document.getElementById('пƒебетѕроект').setValue("");
	
	document.getElementById('п»зменил').setValue("");
	document.getElementById('п»зменено—').setValue("");
	document.getElementById('п»змененоѕќ').setValue("");
	
	document.getElementById('пƒокумент').setValue("");
	
	if (document.getElementById('п–есурс') !=null)
	{
		document.getElementById('п–есурс').setValue("");
		document.getElementById('п оличествоѕќ').setValue("");
		document.getElementById('п оличество—').setValue("");
	}
}
