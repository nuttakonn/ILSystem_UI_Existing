using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ILSystem.ManageData.WorkProcess.Report.Report_Print_Sticker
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

                    //DataSet ds = new DataSet();
                    //ds = (DataSet)Session["ds_Report"];
                    DataTable dt = new DataTable();

                    if (Session["Type"] == "DETAIL")
                    {
                        if (Session["dtPreview"] == null)
                            return;
                        else
                        {
                            dt = (DataTable)Session["dtPreview"];

                        }

                        RptCName = Server.MapPath("PDF/rptPrint.rpt");
                        dt.TableName = "dtPreview";

                    }
                    else if (Session["Type"] == "DETAIL1")
                    {
                        if (Session["dtPreview_cont"] == null)
                            return;
                        else
                        {
                            dt = (DataTable)Session["dtPreview_cont"];

                        }

                        RptCName = Server.MapPath("EXCEL/rptDetail.rpt");
                        dt.TableName = "dtPreview_cont";

                    }

                    //if (Session["Type"] == "Sum1")
                    //{
                    //    if (Session["dtSum1"] == null)
                    //        return;
                    //    else
                    //        dt = (DataTable)Session["dtSum1"];

                    //    RptCName = Server.MapPath("PDF/rptSum1.rpt");
                    //    dt.TableName = "dtSum1";
                    //}

                    //if (Session["Type"] == "Sum2")
                    //{
                    //    if (Session["dtSum2"] == null)
                    //        return;
                    //    else
                    //        dt = (DataTable)Session["dtSum2"];

                    //    RptCName = Server.MapPath("PDF/rptSum2.rpt");
                    //    dt.TableName = "dtSum2";
                    //}

                    oRpt.Load(RptCName);
                    oRpt.DataSourceConnections.Clear();
                    //oRpt.Database.Tables[0].SetDataSource(dt);

                    oRpt.SetDataSource(dt);
                    if (Session["Type"] == "DETAIL")
                    {

                        oRpt.SetParameterValue("prmRunBy", AryParm[0].ToString().Trim()); //[0] Username
                        oRpt.SetParameterValue("prmRunDate", AryParm[1].ToString().Trim()); //[1] date
                        oRpt.SetParameterValue("prmRunTime", AryParm[2].ToString().Trim()); //[2] time
                        oRpt.SetParameterValue("prmRunAt", AryParm[3].ToString().Trim()); //[3] work station
                        oRpt.SetParameterValue("prmProgram", AryParm[4].ToString().Trim()); //[4] program
                        oRpt.SetParameterValue("prmCompany", AryParm[5].ToString().Trim()); //[5] company
                        oRpt.SetParameterValue("prmBrn", AryParm[6].ToString().Trim()); //[6] branch
                        oRpt.SetParameterValue("prmMonth1", AryParm[7].ToString().Trim()); //[7] month1
                        oRpt.SetParameterValue("prmMonth2", AryParm[8].ToString().Trim()); //[8] month2
                        oRpt.SetParameterValue("prmYear", AryParm[9].ToString().Trim());
                        oRpt.SetParameterValue("prmBranchApp", AryParm[10].ToString().Trim()); // 
                                                                                               //oRpt.SetParameterValue("prmRunBy", AryParm[0].ToString().Trim()); //[0] Username
                                                                                               //oRpt.SetParameterValue("prmRunDate", AryParm[1].ToString().Trim()); //[1] date
                                                                                               //oRpt.SetParameterValue("prmRunTime", AryParm[2].ToString().Trim()); //[2] time
                                                                                               //oRpt.SetParameterValue("prmRunAt", AryParm[3].ToString().Trim()); //[3] work station
                                                                                               //oRpt.SetParameterValue("prmProgram", AryParm[4].ToString().Trim()); //[4] program
                                                                                               //oRpt.SetParameterValue("prmCompany", AryParm[5].ToString().Trim()); //[5] company
                                                                                               //oRpt.SetParameterValue("prmBrn", AryParm[6].ToString().Trim()); //[6] branch
                                                                                               //oRpt.SetParameterValue("prmMonth1", AryParm[7].ToString().Trim()); //[7] month1
                                                                                               //oRpt.SetParameterValue("prmMonth2", AryParm[8].ToString().Trim()); //[8] month2
                                                                                               ////oRpt.SetParameterValue("prmMonth3", AryParm[9].ToString().Trim()); //[9] month3
                                                                                               //oRpt.SetParameterValue("prmYear", AryParm[10].ToString().Trim()); //[10] year

                    }

                    crvViewer.ReportSource = oRpt;

                    if ((Session["Type"] == "DETAIL1"))
                    {
                        exportStream = oRpt.ExportToStream(CrystalDecisions.Shared.ExportFormatType.Excel);
                        exportStream.CopyTo(oStream);
                        Response.Clear();
                        Response.Buffer = true;
                        Response.ContentType = "application/vnd.ms-excel";
                    }
                    else
                    {
                        exportStream = oRpt.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
                        exportStream.CopyTo(oStream);
                        Response.Clear();
                        Response.Buffer = true;
                        Response.ContentType = "application/pdf";
                    }

                    Response.ContentEncoding = System.Text.Encoding.UTF8;
                    try
                    {
                        Response.BinaryWrite(oStream.ToArray());
                        Session.Remove("dtPreview");
                        Session.Remove("dtPreview_cont");
                        //Session.Remove("dtSum1");
                        //Session.Remove("dtSum2");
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
                        Session.Remove("dtPreview_cont");
                        //Session.Remove("dtSum1");
                        //Session.Remove("dtSum2");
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
                Session.Remove("dtPreview_cont");
                //Session.Remove("dtSum1");
                //Session.Remove("dtSum2");
                Session.Remove("AryParm");
                Session.Remove("Type");
                oRpt.Close();
                oRpt.Dispose();
            }
        }
    }
}