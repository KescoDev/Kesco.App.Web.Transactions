using System;
using System.Collections.Specialized;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Services.Protocols;
using Kesco;
using Kesco.Lib.Log;
using transactions.RS;

namespace transactions.report
{
    public class cRenderReport
    {
        private readonly ReportExecutionService rs;
        private MemoryStream m_currentPageStream;
        private int m_currentPrintingPage;
        private Graphics.EnumerateMetafileProc m_delegate = null;
        private int m_lastPrintingPage;
        private Metafile m_metafile = null;
        private int m_numberOfPages;
        private byte[][] m_renderedReport;
        private Margins ma;
        private int pheight;
        private int pwidth;

        public cRenderReport(string url)
        {
            try
            {
                rs = new ReportExecutionService();
                rs.Url = url;
                rs.Credentials = CredentialCache.DefaultCredentials;
            }
            catch
            {
            }
        }

        public event PrintEventHandler EndPrint;

        public int SaveReport(string reportPath, NameValueCollection col)
        {
            var archiveID = 1;
            var cmd = @"SELECT * FROM dbo.fn_АрхивИзображенийЛокальныйForIP(@ip)";
            //string rADDR = System.Web.HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];
            var rADDR = HttpContext.Current.Request.ServerVariables["LOCAL_ADDR"];

            var cm = new SqlCommand(cmd, new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document));
            cm.Parameters.Add("@ip", rADDR);
            cm.Connection.Open();
            var d = DateTime.Now.Ticks.ToString();
            var fileName = string.Format("report_{0}.pdf", d);

            var dr = cm.ExecuteReader();
            if (dr.Read())
            {
                archiveID = (int) dr[0];
                fileName = dr[1] + @"\temp\" + fileName;
            }
            else
                throw new DetailedException("Необнаружен локальный архив!", null, cm);

            var pages = 0;
            RenderReport2005(fileName, reportPath, col, out pages);
            dr.Close();
            cm.Connection.Close();

            cm = new SqlCommand("sp_ИзображенияДокументов_InsUpd",
                new SqlConnection(Kesco.Lib.Web.Config.Settings.DS_document + ";wsid=" + rADDR));
            cm.Connection.Open();
            cm.CommandType = CommandType.StoredProcedure;
            cm.Parameters.AddWithValue("@FileName", string.Format("report_{0}.pdf", d));
            cm.Parameters.AddWithValue("@ТипИзображения", "PDF");
            cm.Parameters.AddWithValue("@Страниц", pages);

            cm.Parameters.AddWithValue("@КодАрхиваИзображений", archiveID);

            if (col["ID"] == null || col["ID"].Length == 0)
            {
                cm.Parameters.Add("@КодДокумента", SqlDbType.Int);
                cm.Parameters["@КодДокумента"].Direction = ParameterDirection.Output;
            }
            else
                cm.Parameters.AddWithValue("@КодДокумента", int.Parse(col["ID"]));
            cm.Parameters.AddWithValue("@КодТипаДокумента", Kesco.Lib.Web.DocTypes.DocType._AktSverki);
            cm.Parameters.AddWithValue("@ДатаДокумента", DateTime.Today);
            cm.Parameters.AddWithValue("@КодПечатнойФормы", 1181);

            cm.ExecuteNonQuery();

            File.Delete(fileName);
            var docID = (int) cm.Parameters["@КодДокумента"].Value;
            cm.Connection.Close();

            return docID;
        }

        private void RenderReport2005(string fileName, string reportPath, NameValueCollection col, out int pages)
        {
            // Render arguments
            byte[] result = null;
            var format = "PDF";
            var devInfo = @"<DeviceInfo><Toolbar>False</Toolbar></DeviceInfo>";
            pages = 0;

            var parameters = new ParameterValue[col.Count];
            for (var i = 0; i < col.Count; i++)
            {
                parameters[i] = new ParameterValue();
                parameters[i].Name = col.GetKey(i);
                parameters[i].Value = col[i];
            }

            string encoding;
            string mimeType;
            string extension;
            Warning[] warnings = null;
            string[] streamIDs = null;

            var execInfo = new ExecutionInfo();
            var execHeader = new ExecutionHeader();

            rs.ExecutionHeaderValue = execHeader;

            execInfo = rs.LoadReport(reportPath, null);

            rs.SetExecutionParameters(parameters, "en-us");

            try
            {
                result = rs.Render(format, devInfo, out extension, out encoding, out mimeType, out warnings,
                    out streamIDs);
            }
            catch (SoapException ex)
            {
                Logger.WriteEx(ex);
                throw ex;
            }

            try
            {
                var stream = File.Create(fileName, result.Length);
                stream.Write(result, 0, result.Length);
                stream.Close();

                pages = getNumberOfPdfPages(fileName);
            }
            catch (Exception ex)
            {
                Logger.WriteEx(ex);
                throw ex;
            }
        }

        private int getNumberOfPdfPages(string fileName)
        {
            using (var sr = new StreamReader(File.OpenRead(fileName)))
            {
                var regex = new Regex(@"/Type\s*/Page[^s]");
                var matches = regex.Matches(sr.ReadToEnd());

                return matches.Count;
            }
        }
    }
}