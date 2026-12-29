using System;
using System.Data.SqlClient;

namespace transactions
{
	public interface IQuery
	{
		SqlCommand CreateCommand(System.Collections.Specialized.NameValueCollection queryString);
	}
}
