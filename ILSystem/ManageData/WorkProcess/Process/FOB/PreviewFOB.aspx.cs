using CrystalDecisions.CrystalReports.Engine;
using ILSystem.App_Code.BLL.DataCenter;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ILSystem.ManageData.WorkProcess.Process.FOB
{
    public partial class PreviewFOB : System.Web.UI.Page
    {
        ReportDocument oRpt = new ReportDocument();
        private string m_LastError;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!Page.IsPostBack)
                {
                    string RptCName = "";
                    RptCName = Server.MapPath("PDF/ReportApproveInstallment.rpt");
                    MemoryStream oStream = new MemoryStream();
                    Stream exportStream;
                    string reportDate = "วันที่ " + Session["start_date"] + " - " + Session["end_date"];
                    ILDataCenter ilCenter = new ILDataCenter();
                    ILDataCenterMssqlReport mssqlReport = new ILDataCenterMssqlReport();
                    DataSet ds = mssqlReport.Get_ILFB01();
                    bool isBlank = true;
                    if (ds != null)
                    {
                        for (int i = 0; i < ds.Tables.Count; i++)
                        {
                            if (ds.Tables[i].Rows.Count > 0)
                            {
                                isBlank = false;
                                break;
                            }
                        }
                    }
                    if (isBlank)
                    {
                        Response.Clear();
                        Response.ContentType = "application/pdf";
                        Response.Buffer = true;
                        Response.ContentEncoding = System.Text.Encoding.UTF8;
                        oRpt.Load(Server.MapPath("PDF/BlankReport.rpt"));
                        //oStream = (MemoryStream)oRpt.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
                        exportStream = oRpt.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
                        exportStream.CopyTo(oStream);
                        oRpt.Close();
                        oRpt.Dispose();
                        Response.BinaryWrite(oStream.ToArray());
                        Response.End();
                    }
                    else
                    {
                        oRpt.Load(RptCName);
                        oRpt.DataSourceConnections.Clear();
                        oRpt.SetDataSource(ds);
                        oRpt.SetParameterValue("reportDate", reportDate);
                        exportStream = oRpt.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
                        exportStream.CopyTo(oStream);
                        //oStream = (MemoryStream)oRpt.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
                        Response.Clear();
                        Response.Buffer = true;
                        Response.ContentType = "application/pdf";

                        Response.ContentEncoding = System.Text.Encoding.UTF8;
                        try
                        {
                            Response.BinaryWrite(oStream.ToArray());
                            oRpt.Close();
                            oRpt.Dispose();
                        }
                        catch (Exception err)
                        {
                            Response.Write("<BR>");
                            Response.Write(err.Message.ToString());
                            oRpt.Close();
                            oRpt.Dispose();
                        }
                        Response.End();
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Write("<BR>");
                Response.Write(ex.Message.ToString());
                m_LastError = ex.Message + ex.StackTrace;
                oRpt.Close();
                oRpt.Dispose();
            }
        }
    }
}