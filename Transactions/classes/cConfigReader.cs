using System;

namespace transactions
{
	/// <summary>
	/// Summary description for cConfigReader.
	/// </summary>
	public class cConfigReaderHandler:System.Configuration.IConfigurationSectionHandler
	{
		public cConfigReaderHandler()
		{
			//
			// TODO: Add constructor logic here
			//
		}
		#region IConfigurationSectionHandler Members

		public object Create(object parent, object configContext, System.Xml.XmlNode section)
		{
			return section;
		}

		#endregion
	}
}
