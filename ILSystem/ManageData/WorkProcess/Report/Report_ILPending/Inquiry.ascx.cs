using EB_Service.Commons;
using ILSystem.App_Code.BLL.DataCenter;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ILSystem.ManageData.WorkProcess.Report.Report_ILPending
{
    public partial class Inquiry : System.Web.UI.UserControl
    {
        private DateTimeFormatInfo m_DThai = new CultureInfo("th-TH", false).DateTimeFormat;
        private ulong m_UpdDate = Convert.ToUInt32(DateTime.Now.ToString("yyyyMMdd"));
        private ulong m_UpdTime = Convert.ToUInt32(DateTime.Now.ToString("HHmmss"));
        private string G_sql = "";
        private string m_program = "";
        ILDataCenter ilObj;
        ILDataSubroutine iLDataSubroutine;
        ILDataCenterMssql iLDataCenterMssql;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            fn_Clear();



        }



        #region ------ function ------------

        private void bind_branch()
        {
            try
            {
                iLDataCenterMssql = new ILDataCenterMssql();
                //DataSet ds = ilObj.getILTB01();

                DataSet ds = new DataSet();
                if (Cache["dsBranch"] != null)
                {
                    ds = (DataSet)Cache["dsBranch"];
                }
                else
                {
                    ds = iLDataCenterMssql.getILTB01();
                    Cache["dsBranch"] = ds;
                    Cache.Insert("dsBranch", ds, null, DateTime.Now.AddHours(12), TimeSpan.Zero);

                }

                dd_brn.Items.Clear();
                dd_brn.Items.Add(new ListItem("-----ALL BRANCH-----", ""));
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    dd_brn.Items.Add(
                    new ListItem(dr["T1BRN"].ToString().Trim() + " : " + dr["T1BNME"].ToString().Trim(), dr["T1BRN"].ToString().Trim()));
                }
            }
            catch (Exception ex)
            {

            }
        }


        private bool validateDate(string date)
        {
            string[] formats = { "dd/MM/yyyy", "d/M/yyyy", "dd/M/yyyy", "d/MM/yyyy" };
            DateTime expectedDate;

            if (!DateTime.TryParseExact(date, formats, new CultureInfo("th-TH"),
                                            DateTimeStyles.None, out expectedDate))
            {
                return false;
            }
            return true;
        }
        private bool AreDatesWithin90Days(string dateFrom, string dateTo)
        {
            // กำหนดรูปแบบวันที่และสร้าง CultureInfo
            string format = "dd/MM/yyyy";
            CultureInfo provider = CultureInfo.InvariantCulture;

            // แปลงปีพ.ศ. ให้เป็นปี ค.ศ.
            DateTime dateFromParsed;
            DateTime dateToParsed;

            try
            {
                // แปลงวันที่เป็น DateTime
                dateFromParsed = DateTime.ParseExact(dateFrom, format, provider);
                dateToParsed = DateTime.ParseExact(dateTo, format, provider);

                // แปลงปีพ.ศ. เป็นปี ค.ศ.
                dateFromParsed = new DateTime(dateFromParsed.Year - 543, dateFromParsed.Month, dateFromParsed.Day);
                dateToParsed = new DateTime(dateToParsed.Year - 543, dateToParsed.Month, dateToParsed.Day);
            }
            catch (FormatException)
            {
                throw new ArgumentException("The date format is invalid. Please use dd/MM/yyyy format.");
            }

            // คำนวณความต่างระหว่างวันที่
            TimeSpan difference = dateToParsed - dateFromParsed;

            // ตรวจสอบว่าความต่างไม่เกิน 90 วัน
            return Math.Abs(difference.Days) <= 90;
        }
        private bool validateData(ref string err)
        {
            try
            {

                if (txt_DateF.Text.Trim() != "" || txt_DateT.Text.Trim() != "")
                {

                    if (txt_DateF.Text.Trim() == "" || txt_DateT.Text.Trim() == "")
                    {
                        err = " Please input  date";
                        return false;
                    }
                    // check date 
                    if (!compareDate(txt_DateF.Text, txt_DateT.Text))
                    {
                        err = " Start date must less than end date  ";
                        return false;
                    }

                    if (!validateDate(txt_DateF.Text.Trim()) || !validateDate(txt_DateT.Text.Trim()))
                    {
                        err = "format date invalid ";
                        return false;
                    }
                    if (!AreDatesWithin90Days(txt_DateF.Text.Trim(), txt_DateT.Text.Trim()))
                    {
                        err = $"The date range from {txt_DateF.Text.Trim()} to {txt_DateT.Text.Trim()} is more than 90 days ";
                        return false;
                    }
                }



                return true;
            }
            catch (Exception ex)
            {
                err = "Please check your input again ";
                return false;
            }


        }
        private bool compareDate(string dateStart, string dateEnd)
        {
            string[] ArrStart = dateStart.Split('/');
            string[] ArrEnd = dateEnd.Split('/');

            DateTime dt_Start = Convert.ToDateTime(ArrStart[2] + "/" + ArrStart[1] + "/" + ArrStart[0], m_DThai);
            DateTime dt_End = Convert.ToDateTime(ArrEnd[2] + "/" + ArrEnd[1] + "/" + ArrEnd[0], m_DThai);
            if (dt_Start > dt_End)
            {
                return false;
            }
            return true;
        }
        private void fn_Clear()
        {
            string DateNow = DateTime.Now.ToString("dd/MM/yyyy", m_DThai);
            bind_branch();
            txt_DateF.Text = DateNow;
            txt_DateT.Text = DateNow;
            bind_branch();

        }


        private void search_report()
        {
            try
            {
                iLDataCenterMssql = new ILDataCenterMssql();

                string dateF = txt_DateF.Text.Substring(6, 4) + txt_DateF.Text.Substring(3, 2) + txt_DateF.Text.Substring(0, 2);
                string dateT = txt_DateT.Text.Substring(6, 4) + txt_DateT.Text.Substring(3, 2) + txt_DateT.Text.Substring(0, 2);
                string type = dd_type.SelectedValue.ToString();
                string brn = dd_brn.SelectedValue.ToString();
                bool all_PD = false;

                if (cb_all.Checked)
                {
                    all_PD = true;
                }


                DataSet ds = iLDataCenterMssql.RP_IL_Pending(type, dateF, dateT, brn, all_PD, dd_pending.SelectedValue.ToString());


                if (type == "D")
                {
                    Session["Type"] = "DETAIL";
                    Session["dtPreview"] = ds.Tables[0];
                }
                else
                {
                    Session["Type"] = "Sum1";
                    Session["dtSum1"] = ds.Tables[0];
                }

                ArrayList arrList = iLDataCenterMssql.RP_Param("IL_PENDING", txt_DateF.Text.Trim(), txt_DateT.Text.Trim());
                iLDataCenterMssql._dataCenter.CloseConnectSQL();
                //ilObj.CloseConnectioDAL();
                Session["AryParm"] = arrList;



            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion



        protected void btnReset_Click(object sender, EventArgs e)
        {
            fn_Clear();
        }


        protected void B_confirm_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            string err = "";
            if (!validateData(ref err))
            {
                lblMsg.Text = err;
                return;
            }

            search_report();

            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(@"<script language='javascript'>");

            sb.Append(@"window.open('Preview.aspx', 'home', 'width=600,height=500,toolbar=1,location=1,directories=1,status=1,menuBar=1,scrollBars=1,resizable=1,left=50,top=20');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(this, this.GetType(), "ajax", sb.ToString(), false);

        }
        protected void B_Preview_Click(object sender, EventArgs e)
        {
            try
            {
                lblMsg.Text = "";
                string err = "";
                if (!validateData(ref err))
                {
                    lblMsg.Text = err;
                    return;
                }
                iLDataCenterMssql = new ILDataCenterMssql();

                string dateF = txt_DateF.Text.Substring(6, 4) + txt_DateF.Text.Substring(3, 2) + txt_DateF.Text.Substring(0, 2);
                string dateT = txt_DateT.Text.Substring(6, 4) + txt_DateT.Text.Substring(3, 2) + txt_DateT.Text.Substring(0, 2);
                string type = dd_type.SelectedValue.ToString();
                string brn = dd_brn.SelectedValue.ToString();
                bool all_PD = false;
                bool sts_PD = false;
                if (cb_all.Checked)
                {
                    all_PD = true;
                }

                Utility.WriteLogString($"REPORT IL PENDING");

                DataSet ds = iLDataCenterMssql.RP_IL_Pending(type, dateF, dateT, brn, all_PD, dd_pending.SelectedValue.ToString());

                Utility.WriteLogString($"{JsonConvert.SerializeObject(ds)}");

                if (type == "D")
                {
                    gvData_Detail.DataSource = ds;
                    gvData_Detail.DataBind();

                    gv_dataSum.DataSource = null;
                    gv_dataSum.DataBind();

                    gvData_Detail.Visible = true;
                    gv_dataSum.Visible = false;
                }
                else
                {
                    gv_dataSum.DataSource = ds;
                    gv_dataSum.DataBind();

                    gvData_Detail.DataSource = null;
                    gvData_Detail.DataBind();
                    //
                    gv_dataSum.Visible = true;
                    gvData_Detail.Visible = false;
                }




            }
            catch (Exception ex)
            {

            }
        }
        protected void btnLinkImageAndText_Click(object sender, EventArgs e)
        {
            try
            {
                Cache.Remove("dsBranch");
                bind_branch();
            }
            catch (Exception ex)
            {

            }
        }
    }
}