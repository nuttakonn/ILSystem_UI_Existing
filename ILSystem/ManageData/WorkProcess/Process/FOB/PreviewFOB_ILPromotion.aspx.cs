using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ILSystem.ManageData.WorkProcess.Process.FOB
{
    public partial class PreviewFOB_ILPromotion : System.Web.UI.Page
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
                    RptCName = Server.MapPath("PDF_Promotion/ReportPromotion.rpt");
                    MemoryStream oStream = new MemoryStream();
                    Stream exportStream;
                    DataSet ds = (DataSet)Session["ds_gridProduct"];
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
                        exportStream = oRpt.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
                        exportStream.CopyTo(oStream);
                        oRpt.Close();
                        oRpt.Dispose();
                        Response.BinaryWrite(oStream.ToArray());
                        Response.End();
                    }
                    else
                    {
                        ds.Tables[0].TableName = "dtPromotion";
                        oRpt.Load(RptCName);
                        oRpt.DataSourceConnections.Clear();
                        oRpt.SetDataSource(ds);
                        string startDate = ds.Tables[0].Rows[0]["CAMPAIGN_START"].ToString().Substring(6, 2) + "/" + ds.Tables[0].Rows[0]["CAMPAIGN_START"].ToString().Substring(4, 2) + "/" + ds.Tables[0].Rows[0]["CAMPAIGN_START"].ToString().Substring(0, 4);
                        string endDate = ds.Tables[0].Rows[0]["CAMPAIGN_END"].ToString().Substring(6, 2) + "/" + ds.Tables[0].Rows[0]["CAMPAIGN_END"].ToString().Substring(4, 2) + "/" + ds.Tables[0].Rows[0]["CAMPAIGN_END"].ToString().Substring(0, 4);
                        string billDate = ds.Tables[0].Rows[0]["CAMPAIGN_ENDBILL"].ToString().Substring(6, 2) + "/" + ds.Tables[0].Rows[0]["CAMPAIGN_ENDBILL"].ToString().Substring(4, 2) + "/" + ds.Tables[0].Rows[0]["CAMPAIGN_ENDBILL"].ToString().Substring(0, 4);
                        oRpt.SetParameterValue("VENDOR", "สำหรับร้าน : " + ds.Tables[0].Rows[0]["VENDOR"].ToString().Trim());
                        oRpt.SetParameterValue("CAMPAIGNNAME", "ชื่อกิจกรรม : " + ds.Tables[0].Rows[0]["CAMPAIGNNAME"].ToString().Trim());
                        oRpt.SetParameterValue("CAMPAIGNCODE", "รหัสกิจกรรมส่งเสริมการขาย : " + ds.Tables[0].Rows[0]["CAMPAIGNCODE"]);
                        oRpt.SetParameterValue("GIFTVOUCHER", "ของสมนาคุณ : " + Session["GIFTVOUCHER"]);
                        oRpt.SetParameterValue("NOBAC", "NO. BA/C : " + Session["NOBAC"]);
                        oRpt.SetParameterValue("REPORTDATE", genDateReport());
                        oRpt.SetParameterValue("PERIOD", "ระยะเวลา : " + startDate + "-" + endDate);
                        oRpt.SetParameterValue("ENDBILLDATE", "ปิดรับเอกสารวางบิล : " + billDate);
                        //oRpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat,@"C:\TestFOB\TestPromotion.pdf");
                        exportStream = oRpt.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
                        exportStream.CopyTo(oStream);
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
        private string genDateReport()
        {
            string[] month = new string[] { "มกราคม", "กุมภาพันธ์", "มีนาคม", "เมษายน", "พฤษภาคม", "มิถุนายน", "กรกฎาคม", "สิงหาคม", "กันยายน", "ตุลาคม", "พฤศจิกายน", "ธันวาคม" };
            return "วันที่ " + DateTime.Now.Day + " " + month[DateTime.Now.Month - 1] + " " + DateTime.Now.ToString("yyyy", new CultureInfo("th-TH"));
        }
    }
}