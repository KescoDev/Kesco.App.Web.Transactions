function datePrev()
{
	cRow = event.srcElement.parentElement.parentElement;
	
	r = new RegExp("(\\d\\d).(\\d\\d).(\\d\\d\\d\\d)","i");
	dd1 = r.exec(cRow.cells[3].childNodes[2].value);
	dd2 = r.exec(cRow.cells[5].childNodes[2].value);
	
	if (dd1 == null || dd2 == null) return;
	d1 = new Date(dd1[2]+'/'+dd1[1]+'/'+dd1[3]);
	d2 = new Date(dd2[2]+'/'+dd2[1]+'/'+dd2[3]);
	switch(cRow.cells[0].childNodes[2].value)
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
	
	cRow.cells[3].childNodes[2].setValue(d1.getDate()+'.'+(d1.getMonth()+1)+'.'+d1.getFullYear());
	cRow.cells[5].childNodes[2].setValue(d2.getDate()+'.'+(d2.getMonth()+1)+'.'+d2.getFullYear());
}

function dateNext(obj)
{
	cRow = event.srcElement.parentElement.parentElement;
	
	if ((cRow == null || cRow.parentElement.parentElement.id=="") && obj!=null ) cRow = obj;
	
	r = new RegExp("(\\d\\d).(\\d\\d).(\\d\\d\\d\\d)","i");
	dd1 = r.exec(cRow.cells[3].childNodes[2].value);
	dd2 = r.exec(cRow.cells[5].childNodes[2].value);
	
	if (dd1 == null || dd2 == null) return;
	
	d1 = new Date(dd1[2]+'/'+dd1[1]+'/'+dd1[3]);
	d2 = new Date(dd2[2]+'/'+dd2[1]+'/'+dd2[3]);
	switch(cRow.cells[0].childNodes[2].value)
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
	
	cRow.cells[3].childNodes[2].setValue(d1.getDate()+'.'+(d1.getMonth()+1)+'.'+d1.getFullYear());
	cRow.cells[5].childNodes[2].setValue(d2.getDate()+'.'+(d2.getMonth()+1)+'.'+d2.getFullYear());
}

function setDates(obj)
{
	var cRow = obj.parentElement.parentElement;
	var d = new Date();
	
	switch(obj.value)
	{
		case "1": //день
			cRow.cells[3].childNodes[2].setValue(d.getDate()+'.'+(d.getMonth()+1)+'.'+d.getFullYear()); //dateS			
			cRow.cells[5].childNodes[2].setValue(d.getDate()+'.'+(d.getMonth()+1)+'.'+d.getFullYear()); //datePO						
			dateControlsState(obj,0);
			break;
		case "2": //недел€
			d.setDate(d.getDate()-d.getDay()+1);
			cRow.cells[3].childNodes[2].setValue(d.getDate()+'.'+(d.getMonth()+1)+'.'+d.getFullYear());
			d.setDate(d.getDate()+6);
			cRow.cells[5].childNodes[2].setValue(d.getDate()+'.'+(d.getMonth()+1)+'.'+d.getFullYear());
			dateControlsState(obj,0);
			break;
		case "3": //мес€ц
			cRow.cells[3].childNodes[2].setValue('1.'+(d.getMonth()+1)+'.'+d.getFullYear());
			d = new Date((d.getMonth()+2)+'/'+'1/'+d.getYear());
			d.setDate(d.getDate()-1);
			cRow.cells[5].childNodes[2].setValue(d.getDate()+'.'+(d.getMonth()+1)+'.'+d.getFullYear());
			dateControlsState(obj,0);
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
				
			cRow.cells[3].childNodes[2].setValue('1.'+(d.getMonth()+1)+'.'+d.getFullYear());
			d = new Date((d.getMonth()+4)+'/1/'+d.getYear());
			d.setDate(d.getDate()-1);
			cRow.cells[5].childNodes[2].setValue(d.getDate()+'.'+(d.getMonth()+1)+'.'+d.getFullYear());
			dateControlsState(obj,0);
			break;
		case "5": //год
			cRow.cells[3].childNodes[2].setValue('1.1.'+d.getFullYear());
			cRow.cells[5].childNodes[2].setValue('31.12.'+d.getFullYear());
			dateControlsState(obj,0);
			break;
		case "6": //произвольно
			if (obj.id == 'inp' && cRow.parentElement.parentElement.nextSibling.kescoType=="date")
				dateNext(cRow);
			else
			{
				cRow.cells[3].childNodes[2].setValue('');
				cRow.cells[5].childNodes[2].setValue('');
			}
			dateControlsState(obj,1);
			break;
	}
}

function initDateDiaposone(ctrl)
{
	
	cRow = ctrl.rows[0];
	cRow.cells[0].childNodes[2].id=ctrl.id+'_type';
	cRow.cells[0].childNodes[2].AfterValueChanged = контрольƒаты;
	cRow.cells[3].childNodes[2].id=ctrl.id+'_from';
	cRow.cells[3].childNodes[2].AfterValueChanged = изменениеƒаты;
	cRow.cells[5].childNodes[2].id=ctrl.id+'_to';
	cRow.cells[5].childNodes[2].AfterValueChanged = изменениеƒаты;
	
	контрольƒаты(cRow.cells[0].childNodes[2]);
	
}
	
	
	
function контрольƒаты(obj)
{
	
	var cRow = obj.parentElement.parentElement;
	
	if (obj.value==1)
	{
		cRow.cells[2].style.display = 'none';
		cRow.cells[4].style.display = 'none';
		cRow.cells[5].style.display = 'none';
	}
	else
	{ 
		cRow.cells[2].style.display = 'block';
		cRow.cells[4].style.display = 'block';
		cRow.cells[5].style.display = 'block';
	}
	
	setDates(obj);
}

function dateControlsState(obj,st)
{
	var cRow = obj.parentElement.parentElement;
	switch(st)
	{
		case 0:
			cRow.cells[1].firstChild.disabled = false;
			cRow.cells[6].firstChild.disabled = false;
			break;
		case 1:
			cRow.cells[1].firstChild.disabled = true;
			cRow.cells[6].firstChild.disabled = true;
			break;
	}
}


function изменениеƒаты(obj)
{
	if (obj != null)
		cRow = obj.parentElement.parentElement;
	else if(event.srcElement !=null)
		cRow = event.srcElement.parentElement.parentElement.parentElement.parentElement.parentElement.parentElement;
	else 
		return;
	if (event.srcElement.id == 'inp' && event.srcElement.parentElement.parentElement.parentElement.parentElement.nextSibling.kescoType=="date")
	{
		if (cRow.cells[0].childNodes[2].value != "1")
		{
			cRow.cells[0].childNodes[2].setValue(6);
			dateNext(cRow);
		}
		else
		{
			r = new RegExp("(\\d\\d).(\\d\\d).(\\d\\d\\d\\d)","i");
			dd = r.exec(obj.value);
			if (dd == null) return;
			d = new Date(dd[2]+'/'+dd[1]+'/'+dd[3]);
			cRow.cells[3].childNodes[2].setValue(d.getDate()+'.'+(d.getMonth()+1)+'.'+d.getFullYear());
			cRow.cells[5].childNodes[2].setValue(d.getDate()+'.'+(d.getMonth()+1)+'.'+d.getFullYear());	
		}
	}
}

