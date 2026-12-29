using System;
using System.Web;
using System.Data.SqlClient;
using System.Xml;


namespace transactions
{
	public class QueryHeader:IHttpHandler
	{
		public void ProcessRequest(HttpContext context)
		{
			/*
			  queryType		t
			  pageSize		ps
			  pageIndex		pi
			  rowsCount
			  pagesCount
			  elapsedTime
			  
			  другие аргументы
			*/

			DateTime dt = DateTime.Now;

			XmlElement el;
			SqlCommand cm = null;
			XmlDocument doc = new XmlDocument();
			doc.AppendChild(doc.CreateElement("List"));
			
			string t=context.Request.QueryString["t"];
			string sort=context.Request.QueryString["sort"];
			string group=context.Request.QueryString["group"];
			string ps=context.Request.QueryString["ps"];
			string pi=context.Request.QueryString["pi"];

			int pageSize=30; if (ps!=null) pageSize=int.Parse(ps);
			int pageIndex=0; if (pi!=null) pageIndex=int.Parse(pi);
			int rowCount=0;
			int pageCount=0;

			//DataSet ds =new DataSet("List");
			try
			{
				if (t==null) throw new Exception("Не указан тип query объекта (t)");
				System.Type queryType = Type.GetType(t);
				if (queryType==null) throw new Exception("Неверно указан тип query объекта (t)");
				IQuery query = (transactions.IQuery)Activator.CreateInstance(queryType);

				cm = query.CreateCommand(context.Request.QueryString);
				cm.Connection.Open();
				SqlDataReader  r = cm.ExecuteReader();	
				while(r.Read())
				{
					if (rowCount>=pageIndex*pageSize&&rowCount<(pageIndex+1)*pageSize)
					{
						doc.DocumentElement.AppendChild(el=doc.CreateElement("Item"));
						el.SetAttribute("_i",rowCount.ToString());
						for(int j=0;j<r.FieldCount;j++)
						{
							if (r.IsDBNull(j))	continue;
							switch(r.GetFieldType(j).Name)
							{
								case "DateTime": el.SetAttribute(r.GetName(j),XmlConvert.ToString((DateTime)r[j])); break;
								case "Single": el.SetAttribute(r.GetName(j),XmlConvert.ToString((Single)r[j])); break;
								case "Double": el.SetAttribute(r.GetName(j),XmlConvert.ToString((Double)r[j])); break;
								case "Decimal": el.SetAttribute(r.GetName(j),XmlConvert.ToString((Decimal)r[j])); break;
								case "Boolean": el.SetAttribute(r.GetName(j),XmlConvert.ToString((Boolean)r[j])); break;
								default: el.SetAttribute(r.GetName(j),r[j].ToString()); break;
							}
						}
					}
					rowCount++;
				}
				r.Close();
				cm.Connection.Close();
			}
			catch(Exception ex)
			{
				doc.DocumentElement.SetAttribute("error",ex.Message);
			}
			finally
			{
				if (cm!=null&&cm.Connection!=null) 
					cm.Connection.Close();
			}

			pageCount=(int)Math.Ceiling((double)rowCount/(double)pageSize);

			//группа страниц
			if (pageCount>1)
			{
				int groupSize=10;
				int d=(int)Math.Floor((double)pageIndex/(double)groupSize)*groupSize;
				int minPageIndex = d-1;
				int maxPageIndex = d+groupSize;

				for(int i=minPageIndex;i<=maxPageIndex;i++)
				{
					if (i<0||i>=pageCount) continue;
					doc.DocumentElement.AppendChild(el=doc.CreateElement("Page"));
					el.SetAttribute("i",i.ToString());
					el.SetAttribute("n",i==minPageIndex||i==maxPageIndex?"...":(i+1).ToString());
				}
			}

			if (cm!=null&&cm.Connection!=null)
				doc.DocumentElement.SetAttribute("server",cm.Connection.DataSource);
			doc.DocumentElement.SetAttribute("pageSize",pageSize.ToString());
			doc.DocumentElement.SetAttribute("pageIndex",pageIndex.ToString());

			doc.DocumentElement.SetAttribute("rowCount",rowCount.ToString());
			doc.DocumentElement.SetAttribute("pageCount",pageCount.ToString());
			doc.DocumentElement.SetAttribute("sort",sort);
			doc.DocumentElement.SetAttribute("group",group);
			doc.DocumentElement.SetAttribute("query",context.Request.RawUrl);

			TimeSpan ts= DateTime.Now.Subtract(dt);
			doc.DocumentElement.SetAttribute("elapsedTime",ts.ToString());
			//context.Response.Write("<?xml version=\"1.0\" encoding=\"utf-8\" ?>\n");
			doc.Save(context.Response.OutputStream);
			context.Response.ContentType= "text/xml";
		}


		public bool IsReusable
		{
			get
			{
				return true;
			}
		}
	}
}
