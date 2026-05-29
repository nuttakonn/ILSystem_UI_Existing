using CrystalDecisions.CrystalReports.Engine;
using ServiceStack;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ILSystem.ManageData.WorkProcess.Report.Report_Speedtime
{
    public partial class Preview : System.Web.UI.Page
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
                    MemoryStream oStream = new MemoryStream();
                    Stream exportStream;
                    ArrayList AryParm = new ArrayList();
                    AryParm = (ArrayList)Session["AryParm"];

                    DataSet ds = new DataSet();
                    ds = (DataSet)Session["ds_Report"];
                    DataTable dt = new DataTable();

                    if (Session["Type"] == "DETAIL")
                    {
                        if (Session["dtPreview"] == null)
                            return;
                        else
                            dt = (DataTable)Session["dtPreview"];

                        if (AryParm[4].ToString().Trim().ToUpper() == "PDF")
                        {
                            RptCName = Server.MapPath("PDF/rptDetail.rpt");
                            dt.TableName = "dtPreview";
                        }
                        if (AryParm[4].ToString().Trim().ToUpper() == "EXCEL")
                        {
                            RptCName = Server.MapPath("EXCEL/rptDetail.rpt");
                            dt.TableName = "dtPreview";
                        }
                    }

                    oRpt.Load(RptCName);
                    oRpt.DataSourceConnections.Clear();
                    oRpt.SetDataSource(dt);
                    oRpt.SetParameterValue("prmDateFrom", AryParm[0].ToString().Trim()); //[0] Start date
                    oRpt.SetParameterValue("prmDateTo", AryParm[1].ToString().Trim()); //[1] To date
                    oRpt.SetParameterValue("prmRunBy", AryParm[2].ToString().Trim()); //[2] To date
                    oRpt.SetParameterValue("prmRunDate", AryParm[3].ToString().Trim()); //[3] To date
                                                                                        //oRpt.SetParameterValue("prmProDate", AryParm[4].ToString().Trim()); //[4] Request Date/Change Date/Re-Check Date

                    crvViewer.ReportSource = oRpt;

                    if (AryParm[4].ToString().Trim().ToUpper() == "PDF")
                    {
                        exportStream = oRpt.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
                        exportStream.CopyTo(oStream);
                        Response.Clear();
                        Response.Buffer = true;
                        Response.ContentType = "application/pdf";
                    }
                    if (AryParm[4].ToString().Trim().ToUpper() == "EXCEL")
                    {
                        exportStream = oRpt.ExportToStream(CrystalDecisions.Shared.ExportFormatType.Excel);
                        exportStream.CopyTo(oStream);
                        Response.Clear();
                        Response.Buffer = true;
                        // Set the content type and file name for the Excel file
                        Response.ContentType = "application/vnd.ms-excel";
                        Response.AddHeader("content-disposition", "attachment;filename=Report.xlsx");

                        // Write the stream to the response output stream
                        exportStream.WriteTo(Response.OutputStream);

                        // End the response
                        Response.End();
                        //exportStream = oRpt.ExportToStream(CrystalDecisions.Shared.ExportFormatType.Excel);
                        //exportStream.CopyTo(oStream);
                        //Response.Clear();
                        //Response.Buffer = true;
                        //Response.ContentType = "application/vnd.ms-excel";
                    }

                    Response.ContentEncoding = System.Text.Encoding.UTF8;
                    try
                    {
                        Response.BinaryWrite(oStream.ToArray());
                        Session.Remove("dtPreview");
                        Session.Remove("AryParm");
                        Session.Remove("Type");
                        oRpt.Close();
                        oRpt.Dispose();
                    }
                    catch (Exception err)
                    {
                        Response.Write("<BR>");
                        Response.Write(err.Message.ToString());
                        Session.Remove("dtPreview");
                        Session.Remove("AryParm");
                        Session.Remove("Type");
                        oRpt.Close();
                        oRpt.Dispose();
                    }
                    Response.End();
                }
            }
            catch (Exception ex)
            {
                m_LastError = ex.Message + ex.StackTrace;
                Session.Remove("dtPreivew");
                Session.Remove("AryParm");
                Session.Remove("Type");
                oRpt.Close();
                oRpt.Dispose();
            }
        }
    }
}