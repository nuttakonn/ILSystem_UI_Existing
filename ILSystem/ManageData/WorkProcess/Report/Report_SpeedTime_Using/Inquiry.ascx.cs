using EB_Service.DAL;
using ILSystem.App_Code.BLL.DataCenter;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ILSystem.ManageData.WorkProcess.Report.Report_SpeedTime_Using
{
    public partial class Inquiry : System.Web.UI.UserControl
    {
        private DateTimeFormatInfo m_DThai = new CultureInfo("th-TH", false).DateTimeFormat;
        private ulong m_UpdDate = Convert.ToUInt32(DateTime.Now.ToString("yyyyMMdd"));
        private ulong m_UpdTime = Convert.ToUInt32(DateTime.Now.ToString("HHmmss"));
        private string G_sql = "";
        ILDataCenter ilObj;
        ILDataCenter busobj = new ILDataCenter();
        DataCenter dataCenter = new DataCenter();
        ILDataCenterMssql iLDataCenterMssql;
        ILDataCenterMssqlReport dataCenterReport;
        ILDataCenterReportUsingTime iLDataCenterUsingTime;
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
                ilObj = new ILDataCenter();
                iLDataCenterMssql = new ILDataCenterMssql();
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

                //DataSet ds = ilObj.getILTB01();

                dd_brn.Items.Clear();
                dd_brn.Items.Add(new ListItem("All Branch", ""));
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
        private void bind_Department()
        {
            try
            {
                iLDataCenterUsingTime = new ILDataCenterReportUsingTime();
                ilObj = new ILDataCenter();
                DataSet ds = iLDataCenterUsingTime.getGNAT07();

                dd_Dept.Items.Clear();
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    dd_Dept.Items.Add(
                    new ListItem(dr["at07gd"].ToString().Trim() + " : " + dr["at07ds"].ToString().Trim(), dr["at07gd"].ToString().Trim()));
                }

                dd_Dept.SelectedValue = "OC";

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

            txt_DateF.Text = DateNow;
            txt_DateT.Text = DateNow;
            bind_branch();
            bind_Department();

        }


        private void search_report()
        {
            try
            {
                iLDataCenterUsingTime = new ILDataCenterReportUsingTime();
                dataCenterReport = new ILDataCenterMssqlReport();
                ilObj = new ILDataCenter();
                string[] arrDateF = txt_DateF.Text.Trim().Split('/');
                string[] arrdateT = txt_DateT.Text.Trim().Split('/');
                string dateF = arrDateF[2] + arrDateF[1] + arrDateF[0];
                string dateT = arrdateT[2] + arrdateT[1] + arrdateT[0];
                string type = dd_type.SelectedValue.ToString();
                string brn = dd_brn.SelectedValue.ToString();
                string user = txt_user.Text.Trim();
                string dept = dd_Dept.SelectedItem.Value.ToString().Trim();
                DataSet ds = iLDataCenterUsingTime.RP_UsingSpeedTime(dateF, dateT, brn, user, dept);
                dataCenter.CloseConnectSQL();
                Session["Type"] = "DETAIL";
                Session["dtPreview"] = ds.Tables[0];


                ArrayList arrList = dataCenterReport.RP_Param("IL_USING_SPEEDTIME", txt_DateF.Text.Trim(), txt_DateT.Text.Trim());
               // ilObj.CloseConnectioDAL();
                Session["AryParm"] = arrList;

            }
            catch (Exception ex)
            {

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
        protected void B_search_Click(object sender, EventArgs e)
        {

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