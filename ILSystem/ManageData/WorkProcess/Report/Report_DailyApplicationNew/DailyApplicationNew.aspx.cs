using IBM.Data.DB2.iSeries;
using ILSystem.App_Code.BLL.DataCenter;
using ILSystem.App_Code.Commons;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ILSystem.ManageData.WorkProcess.Report.Report_DailyApplicationNew
{
    public partial class DailyApplicationNew : System.Web.UI.Page
    {
        protected DateTimeFormatInfo m_DThai = new CultureInfo("th-TH", false).DateTimeFormat;
        protected ulong m_UpdDate = Convert.ToUInt32(DateTime.Now.ToString("yyyyMMdd"));
        protected ulong m_UpdTime = Convert.ToUInt32(DateTime.Now.ToString("HHmmss"));
        protected ILDataCenter ilObj = new ILDataCenter();
        protected ILDataCenterMssql dataCenterMssql = new ILDataCenterMssql();
        protected string cancelSerach = null;
        protected string SqlAll = "";
        protected string txtVendors = "";
        protected string sqlwhere = "";
        protected string ddlStatusText = "";
        protected string sDate = "";
        protected string eDate = "";
        protected string interviewChechkText = "";
        protected string kessaiChechkText = "";
        protected string Msg = "";
        protected string MsgHText = "";

        protected void Page_Load(object sender, EventArgs e)
        {

            if (Page.IsPostBack)
            {

                return;
            }

            SET_DATE();
            DATA_ILTB01();
            DATA_GNAT07();
            DATA_RLTB01();

            DATA_APP_TYPE();
            DATA_TEL_TYPE();
            DATA_USING_TYPE();
            DATA_STATUS();

            SET_DATA_LIST();
            SET_DATA_VENDOR();
            SET_POPUP_VENDOR();

            btnExport.Enabled = false;
            btnPrint.Enabled = false;
            interviewUser.Enabled = false;
            kessaiUser.Enabled = false;
            chbAllInterview.SelectedIndex = 0;
            chbAllKessai.SelectedIndex = 0;
            PopupSearchAlert.PopupHorizontalAlign = DevExpress.Web.ASPxClasses.PopupHorizontalAlign.WindowCenter;
            PopupSearchAlert.PopupVerticalAlign = DevExpress.Web.ASPxClasses.PopupVerticalAlign.WindowCenter;
        }
        #region set date & function date
        public bool CHECK_VALIDATE_DATE(string dateTime)
        {
            string[] formats = { "dd/MM/yyyy" };
            DateTime parsedDateTime;
            return DateTime.TryParseExact(dateTime, formats, new CultureInfo("th-TH"),
                                           DateTimeStyles.None, out parsedDateTime);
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

        static string FORMAT_DATE(string dateCall)
        {
            DateTime dtime;
            DateTime.TryParseExact(dateCall, "yyyyMMdd", CultureInfo.InvariantCulture,
                                      DateTimeStyles.None, out dtime);
            string formattedDateNew = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            return formattedDateNew;
        }
        static string CHANGE_FORMAT_DATE(string changeDateCall)
        {
            string[] splitDate = changeDateCall.ToString().Split('/');
            string changeDateNew = splitDate[2] + splitDate[1] + splitDate[0];
            return changeDateNew;
        }
        private void SET_DATE()
        {
            DateTime dtime;
            DateTime.TryParseExact(m_UpdDate.ToString(), "yyyyMMdd", CultureInfo.InvariantCulture,
                                      DateTimeStyles.None, out dtime);

            string formattedDateTime = dtime.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            startDate.Text = formattedDateTime;
            endDate.Text = formattedDateTime;
        }
        #endregion

        #region set popup
        private void SET_POPUP_VENDOR()
        {
            POPUP_ALERT_CHECK.PopupHorizontalAlign = DevExpress.Web.ASPxClasses.PopupHorizontalAlign.WindowCenter;
            POPUP_ALERT_CHECK.PopupVerticalAlign = DevExpress.Web.ASPxClasses.PopupVerticalAlign.WindowCenter;
            POPUP_ALERT.PopupHorizontalAlign = DevExpress.Web.ASPxClasses.PopupHorizontalAlign.WindowCenter;
            POPUP_ALERT.PopupVerticalAlign = DevExpress.Web.ASPxClasses.PopupVerticalAlign.WindowCenter;
            POPUP_SELECT_VENDOR.PopupHorizontalAlign = DevExpress.Web.ASPxClasses.PopupHorizontalAlign.WindowCenter;
            POPUP_SELECT_VENDOR.PopupVerticalAlign = DevExpress.Web.ASPxClasses.PopupVerticalAlign.WindowCenter;
            POPUP_MSG_ERROR.PopupHorizontalAlign = DevExpress.Web.ASPxClasses.PopupHorizontalAlign.WindowCenter;
            POPUP_MSG_ERROR.PopupVerticalAlign = DevExpress.Web.ASPxClasses.PopupVerticalAlign.WindowCenter;
        }
        private void SET_MSG()
        {
            lblMsg.Text = Msg;
            POPUP_MSG_ERROR.HeaderText = MsgHText;
            POPUP_MSG_ERROR.ShowOnPageLoad = true;
        }
        #endregion

        #region event button click
        protected void CLICK_CHECK_DATE(object sender, EventArgs e)
        {
        }
        protected void CLICK_ALERT(object sender, EventArgs e)
        {
        }
        protected void EXPORT_EXCEL(object sender, EventArgs e)
        {
            string serverpath = Request.Url.AbsoluteUri;
            string url = serverpath.Substring(0, serverpath.LastIndexOf("/")) + "/EXCEL/Export_DaliyApplicationNew.aspx"; //Request.Url.Scheme + @"://" + Request.Url.Authority + "/ManageData/WorkProcess/Report/Report_DailyApplicationNew/EXCEL/Export_DaliyApplicationNew.aspx";
            string script = "window.open('" + url + "', '_blank')";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "EXCEL", script, true);
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:TRANFER_EXPORT();", true);
        }
        protected void REPORT_PRINT(object sender, EventArgs e)
        {
            string serverpath = Request.Url.AbsoluteUri;
            string url = serverpath.Substring(0, serverpath.LastIndexOf("/")) + "/REPORT/reportDaliyApplicationNew.aspx"; //Request.Url.Scheme + @"://" + Request.Url.Authority + "/ManageData/WorkProcess/Report/Report_DailyApplicationNew/REPORT/reportDaliyApplicationNew.aspx";
            string script = "window.open('" + url + "', '_blank')";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "RPT", script, true);
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:TRANFER_REPORT_PRINT();", true);
        }
        #endregion

        #region load data 
        private void DATA_ILTB01()
        {
            SqlAll = "SELECT T1BRN, T1BNME FROM AS400DB01.ILOD0001.ILTB01 WITH (NOLOCK) order by T1BNME ASC";
            DataSet DS_ILTB01 = new DataSet();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            CheckUserSessionTimeout(m_userInfo);
            ilObj.UserInfomation = m_userInfo;

            DS_ILTB01 = dataCenterMssql._dataCenter.GetDataset<DataTable>(SqlAll, CommandType.Text).Result.data;

            ddlBranch.DataSource = DS_ILTB01;
            ddlBranch.DataTextField = "T1BNME";
            ddlBranch.DataValueField = "T1BRN";
            ddlBranch.DataBind();
            ddlBranch.Items.Insert(0, "All Blanch Consolidate");
        }
        private void DATA_GNAT07()
        {
            SqlAll = "SELECT Distinct at07gd, at07gd +' : ' + at07ds as at07dss FROM AS400DB01.GNOD0000.gnat07 WITH (NOLOCK) order by 1";
            DataSet DS_GNAT07 = new DataSet();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            CheckUserSessionTimeout(m_userInfo);
            ilObj.UserInfomation = m_userInfo;

            DS_GNAT07 = dataCenterMssql._dataCenter.GetDataset<DataTable>(SqlAll, CommandType.Text).Result.data;

            ddlDepartment.DataSource = DS_GNAT07;
            ddlDepartment.DataTextField = "at07dss";
            ddlDepartment.DataValueField = "at07gd";
            ddlDepartment.DataBind();
            ddlDepartment.Items.Insert(0, "All Department");
        }
        private void DATA_RLTB01()
        {
            SqlAll = "SELECT T1BRN, T1BRN||' : '||T1BNME AS T1BNMES FROM RLTB01 order by T1BRN";
            DataSet DS_RLTB01 = new DataSet();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            CheckUserSessionTimeout(m_userInfo);
            ilObj.UserInfomation = m_userInfo;

            DS_RLTB01 = ilObj.RetriveAsDataSet(SqlAll);

            ddlClBranch.DataSource = DS_RLTB01;
            ddlClBranch.DataTextField = "T1BNMES";
            ddlClBranch.DataValueField = "T1BRN";
            ddlClBranch.DataBind();
            ddlClBranch.Items.Insert(0, "All CL Blanch");
        }
        private void DATA_APP_TYPE()
        {
            ddlAppType.Items.Insert(0, "All Type");
            ddlAppType.Items.Insert(1, "Normal");
            ddlAppType.Items.Insert(2, "Using Card");
        }
        private void DATA_TEL_TYPE()
        {
            ddlTelephoneType.Items.Insert(0, "All Type");
            ddlTelephoneType.Items.Insert(1, "Telephone Type 01");
            ddlTelephoneType.Items.Insert(2, "Telephone Type 02");
            ddlTelephoneType.Items.Insert(3, "Telephone Type 03");
            ddlTelephoneType.Items.Insert(4, "Telephone Type 04");
            ddlTelephoneType.Items.Insert(5, "Telephone Type 05");
            ddlTelephoneType.Items.Insert(6, "Telephone Type 06");
            ddlTelephoneType.Items.Insert(7, "Telephone Type 07");
            ddlTelephoneType.Items.Insert(8, "Telephone Type 08");
        }
        private void DATA_USING_TYPE()
        {
            ddlUsingType.Items.Insert(0, "All Type");
            ddlUsingType.Items.Insert(1, "Normal");
            ddlUsingType.Items.Insert(2, "EDC");
            ddlUsingType.Items.Insert(3, "IL Flood Switching");
            ddlUsingType.Items.Insert(4, "IL Flood Campaign");
            ddlUsingType.Items.Insert(5, "ED Loan");
        }
        private void DATA_STATUS()
        {
            ddlStatus.Items.Insert(0, "All Status");
            ddlStatus.Items.Insert(1, "Signed");
            ddlStatus.Items.Insert(2, "Unsigned");
            ddlStatus.Items.Insert(3, "Terminate");
        }
        private void SET_DATA_LIST()
        {
            Session["ds_gvListData"] = null;
            DataTable dtListData = new DataTable();
            dtListData.Columns.AddRange(new DataColumn[22] {
                new DataColumn("APP_DATE"),
                new DataColumn("TYPE"),
                new DataColumn("APPROVE_DATE"),
                new DataColumn("CONTRACT"),
                new DataColumn("VENDOR"),
                new DataColumn("LOAN_AMT"),
                new DataColumn("DOWN"),
                new DataColumn("CONT_AMT"),
                new DataColumn("KEY_IN"),
                new DataColumn("TO_USER"),
                new DataColumn("TH_USER"),
                new DataColumn("TM_USER"),
                new DataColumn("TE_USER"),
                new DataColumn("INT_JUDG"),
                new DataColumn("KES_JUDG"),
                new DataColumn("CREDIT"),
                new DataColumn("RESULT"),
                new DataColumn("TCL"),
                new DataColumn("TEL_TYPE"),
                new DataColumn("SIGN"),
                new DataColumn("NAME"),
                new DataColumn("CLBRN"),
        });

            Session["ds_gvListData"] = dtListData;
            gvListData.DataSource = dtListData;
            gvListData.DataBind();
        }
        private void SET_DATA_VENDOR()
        {
            Session["ds_popup"] = null;
            DataTable dtVendor = new DataTable();
            dtVendor.Columns.AddRange(new DataColumn[5] {
                new DataColumn("P10VEN"),
                new DataColumn("P10NAM"),
                new DataColumn("T71ITM"),
                new DataColumn("P10CPD"),
                new DataColumn("P10PTY"),

        });

            Session["ds_popup"] = dtVendor;
            psVendor.DataSource = dtVendor;
            psVendor.DataBind();
        }
        private void LOAD_DATA_POPUP()
        {
            string sqlwhere = "";
            SqlAll = @"SELECT DISTINCT(RIGHT('00' + P10VEN , 12)) As P10VEN, P10NAM, T71ITM, P10CPD, P10PTY,
                        CASE WHEN P10VEN = P10PVN THEN RIGHT('00' + P10VEN , 12)
                        ELSE '0'
                        END AS P10PVN, 
                        CASE WHEN P10VEN = P10PVN THEN P10NAM 
                        ELSE NULL
                        END AS PAY_VEND_NAME
                        FROM AS400DB01.ILOD0001.ILMS10 WITH (NOLOCK)
                        LEFT JOIN AS400DB01.ILOD0001.ILTB71 WITH (NOLOCK) ON P10CTY = T71ITM
                        WHERE P10DEL = '' ";

            if (ddl_popup_SearchBy.SelectedValue == "CV" && txt_Detail.Text.Trim() != "")
            {
                sqlwhere += " AND P10VEN = " + txt_Detail.Text.Trim() + "";
            }
            else if (ddl_popup_SearchBy.SelectedValue == "DV" && txt_Detail.Text.Trim() != "")
            {
                sqlwhere += " AND P10NAM like '" + txt_Detail.Text.ToUpper().Trim() + "%' ";
            }

            if (cancelSerach == "ok")
            {
                SqlAll = SqlAll + sqlwhere + " WHERE P10DEL = '' ";
            }
            else if (cancelSerach == "Cancel")
            {
                SqlAll = SqlAll + sqlwhere + " order by P10NAM, P10VEN ";
            }
            else
            {
                SqlAll = SqlAll + sqlwhere + " AND P10VEN LIKE '" + txtVendor.Text.Trim() + "%'  order by P10NAM, P10VEN ";
            }

            DataSet DS = new DataSet();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            CheckUserSessionTimeout(m_userInfo);
            ilObj.UserInfomation = m_userInfo;

            DS = dataCenterMssql._dataCenter.GetDataset<DataTable>(SqlAll, CommandType.Text).Result.data;

            Session["ds_popup"] = DS;
            psVendor.DataSource = DS;
            psVendor.DataBind();

            if (psVendor.Rows.Count == 0)
            {
                dataCenterMssql._dataCenter.CloseConnectSQL();
                return;
            }
            dataCenterMssql._dataCenter.CloseConnectSQL();
        }
        #endregion

        #region Function about onchange for check box
        protected void ONCHANGE_CHB_INTERVIEW(object sender, EventArgs e)
        {
            if (chbAllInterview.SelectedIndex == 0)
            {
                interviewUser.Enabled = false;
                interviewUser.Text = "";

            }
            else
            {
                interviewUser.Enabled = true;

            }
            return;
        }
        protected void ONCHANGE_CHB_KESSAI(object sender, EventArgs e)
        {
            if (chbAllKessai.SelectedIndex == 0)
            {
                kessaiUser.Enabled = false;
                kessaiUser.Text = "";

            }
            else
            {
                kessaiUser.Enabled = true;

            }
            return;
        }
        #endregion

        #region Function select vendor
        protected void CLICK_SELECT_VENDOR(object sender, EventArgs e)
        {
            txtVendors = txtVendor.Text;
            if (txtVendors == "")
            {

                PopupSearchAlert.ShowOnPageLoad = true;
                SET_POPUP_VENDOR();
            }
            else
            {

                LOAD_DATA_POPUP();
                POPUP_SELECT_VENDOR.ShowOnPageLoad = true;
                SET_POPUP_VENDOR();

            }

        }
        protected void BTN_CONFIRM_SEARCH_CLICK(object sender, EventArgs e)
        {


            PopupSearchAlert.ShowOnPageLoad = false;
            txtVendor.Focus();

        }
        protected void BTN_CONFIRM_SEARCH_CANCEL_CLICK(object sender, EventArgs e)
        {
            cancelSerach = popUpCancel.Text;
            PopupSearchAlert.ShowOnPageLoad = false;
            LOAD_DATA_POPUP();
            POPUP_SELECT_VENDOR.ShowOnPageLoad = true;
            SET_POPUP_VENDOR();
        }
        protected void CLICK_SEARCH_VENDOR(object sender, EventArgs e)
        {
            LOAD_DATA_POPUP();
        }
        protected void CLEAR_POPUP_VENDOR(object sender, EventArgs e)
        {
            ddl_popup_SearchBy.SelectedIndex = 0;
            txt_Detail.Text = "";
            LOAD_DATA_POPUP();
        }
        protected void PS_VENDOR_SELECTED_INDEX_CHANGE(object sender, GridViewSelectEventArgs e)
        {

            DataSet ds_grid = (DataSet)Session["ds_popup"];
            DataRow dr = ds_grid.Tables[0].Rows[(psVendor.PageIndex * Convert.ToInt16(psVendor.PageSize)) + e.NewSelectedIndex];

            txtVendor.Text = dr[0].ToString().Trim();
            POPUP_SELECT_VENDOR.ShowOnPageLoad = false;

            return;

        }
        protected void PS_VENDOR_SELECTED_PAGEINDEX_CHANGE(object sender, GridViewPageEventArgs e)
        {
            psVendor.PageIndex = e.NewPageIndex;
            psVendor.DataSource = (DataSet)Session["ds_popup"];
            psVendor.DataBind();
        }
        #endregion

        #region Function search for list data
        protected void SEARCH_DATA(object sender, EventArgs e)
        {
            foreach (ListItem interviewCheck in chbAllInterview.Items)
            {
                if (interviewCheck.Selected == false)
                {
                    interviewChechkText = "false";
                }
                else
                {
                    interviewChechkText = "true";
                }
            }
            foreach (ListItem kessaicheck in chbAllKessai.Items)
            {
                if (kessaicheck.Selected == false)
                {
                    kessaiChechkText = "false";
                }
                else
                {
                    kessaiChechkText = "true";
                }

            }

            if (CHECK_VALIDATE_DATE(startDate.Text.Trim()) == false || CHECK_VALIDATE_DATE(endDate.Text.Trim()) == false)
            {
                lblMsgAlert.Text = "Please check format date !";
                POPUP_ALERT_CHECK.ShowOnPageLoad = true;
            }
            if (!AreDatesWithin90Days(startDate.Text.Trim(), endDate.Text.Trim()))
            {
                lblMsgAlert.Text = $"The date range from {startDate.Text.Trim()} to {endDate.Text.Trim()} is more than 90 days ";
                POPUP_ALERT_CHECK.ShowOnPageLoad = true;
            }
            else if (interviewUser.Text == "" && interviewChechkText == "false")
            {
                lblMsgAlert.Text = "Please input interview user";
                POPUP_ALERT_CHECK.ShowOnPageLoad = true;
            }
            else if (kessaiUser.Text == "" && kessaiChechkText == "false")
            {
                lblMsgAlert.Text = "Please input kessai user";
                POPUP_ALERT_CHECK.ShowOnPageLoad = true;
            }
            else
            {
                sDate = CHANGE_FORMAT_DATE(startDate.Text);
                eDate = CHANGE_FORMAT_DATE(endDate.Text);

                if (int.Parse(sDate) > int.Parse(eDate))
                {
                    lblMsgAlert.Text = "Please check the date !";
                    POPUP_ALERT_CHECK.ShowOnPageLoad = true;
                }
                else
                {

                    //------------
                    if (ddlAppType.SelectedValue == "All Type")
                    {
                        sqlwhere += " where ((p1appt = '01' and p1aprj in ('AP','RJ','CN') and SUBSTRING(p1fill,25,1) in ('P','R','I','B','K','C')) " +
                                    " or (p1appt = '02') and (p1aprj in ('AP'))) ";

                    }
                    else if (ddlAppType.SelectedValue == "Normal")
                    {
                        sqlwhere += " where p1appt = '01' and p1aprj in ('AP','RJ','CN') and SUBSTRING(p1fill,25,1) in ('P','R','I','B','K','C') ";

                    }
                    else if (ddlAppType.SelectedValue == "Using Card")
                    {
                        sqlwhere += " where p1appt = '02' and p1aprj in ('AP') ";
                    }
                    //------------
                    if (startDate.Text != "" && endDate.Text != "")
                    {
                        sqlwhere += " AND p1apdt >= " + sDate + " AND p1apdt <= " + eDate + " AND p1crcd <> ''";
                    }
                    //------------
                    if (interviewUser.Text != "")
                    {
                        sqlwhere += " and ((m13cru = '" + interviewUser.Text.Trim() + "') or (p1crcd = '" + interviewUser.Text.Trim() + "')) ";
                    }
                    //------------
                    if (kessaiUser.Text != "")
                    {
                        sqlwhere += " and m13aus = '" + kessaiUser.Text + "' ";
                    }
                    //------------
                    if (ddlBranch.SelectedValue.Trim() != "All Blanch Consolidate")
                    {
                        sqlwhere += " and p1brn = " + ddlBranch.SelectedValue + "";
                    }
                    //------------
                    if (ddlTelephoneType.SelectedValue != "All Type")
                    {
                        string[] telSplit = ddlTelephoneType.SelectedValue.ToString().Split(' ');
                        string telephoneType = telSplit[2];
                        sqlwhere += " and m13rtl = '" + telephoneType.ToString() + "'";
                    }
                    //------------
                    if (txtVendor.Text != "")
                    {
                        sqlwhere += " and p1vdid = " + txtVendor.Text.Trim() + "";
                    }
                    //------------
                    if (chbAllInterview.SelectedValue == "1")
                    {
                        sqlwhere += " and p1crcd != ''";
                    }
                    //------------
                    if (chbAllKessai.SelectedValue == "1")
                    {
                        sqlwhere += " and (m13aus != '' and m13aus is not null) ";
                    }
                    //------------
                    if (ddlUsingType.SelectedValue == "Normal")
                    {
                        sqlwhere += " and p1kusr != 'EDC' and not exists(select * from AS400DB01.ILOD0001.ilms10 WITH (NOLOCK) where ilms01.p1vdid=p10ven and p10spc in('F','Y')) ";
                    }
                    else if (ddlUsingType.SelectedValue == "EDC")
                    {
                        sqlwhere += " and p1kusr = 'EDC' and not exists(select * from AS400DB01.ILOD0001.ilms10 WITH (NOLOCK) where ilms01.p1vdid=p10ven and p10spc in('F','Y')) ";
                    }
                    else if (ddlUsingType.SelectedValue == "IL Flood Switching")
                    {
                        sqlwhere += " and exists(select * from AS400DB01.ILOD0001.ilms10 WITH (NOLOCK) where ilms01.p1vdid=p10ven and p10spc in('F')) ";
                    }
                    else if (ddlUsingType.SelectedValue == "IL Flood Campaign")
                    {
                        sqlwhere += " and exists(select * from AS400DB01.ILOD0001.ilms10 WITH (NOLOCK) where ilms01.p1vdid=p10ven and p10spc in('Y'))" +
                            " and exists(select * from AS400DB01.ILOD0001.ilfl00 WITH (NOLOCK) where ilms01.p1csno=f00csn and f00grp='02' and f00typ='F') ";
                    }
                    else if (ddlUsingType.SelectedValue == "ED Loan")
                    {
                        sqlwhere += " and exists(select * from AS400DB01.ILOD0001.ilms10 WITH (NOLOCK) where ilms01.p1vdid=p10ven and p10spc in('Y'))" +
                            " and (exists(select * from AS400DB01.ILOD0001.ilfl00 WITH (NOLOCK) where ilms01.p1csno=f00csn and f00grp='02' and f00typ='E') or " +
                            " not exists(select * from AS400DB01.ILOD0001.ilfl00 WITH (NOLOCK) where ilms01.p1csno=f00csn and f00grp='02' and f00typ='E')) ";

                    }
                    //------------
                    if (ddlStatus.SelectedValue != "All Status")
                    {
                        if (ddlStatus.SelectedValue == "Signed")
                        {
                            ddlStatusText = "275";
                        }
                        else if (ddlStatus.SelectedValue == "Unsigned")
                        {
                            ddlStatusText = "250";
                        }
                        else if (ddlStatus.SelectedValue == "Terminate")
                        {
                            ddlStatusText = "301";
                        }
                        sqlwhere += " and p1loca = '" + ddlStatusText + "'";
                    }
                    //------------
                    if (ddlDepartment.SelectedValue != "All Department")
                    {
                        string[] departmentSplit = ddlDepartment.SelectedValue.ToString().Split(':');
                        string departments = departmentSplit[0];

                        sqlwhere += " and exists (SELECT * FROM AS400DB01.SYOD0000.SYFUSDES WITH (NOLOCK) " +
                            " JOIN AS400DB01.GNOD0000.GNAT04 WITH (NOLOCK) ON USEMID = AT04EM " +
                            " JOIN AS400DB01.GNOD0000.GNAT05 WITH (NOLOCK) ON AT04JD = AT05JD " +
                            " JOIN AS400DB01.GNOD0000.GNAT06 WITH (NOLOCK) ON AT05DP = AT06DP " +
                            " WHERE (uscode = p1kusr or uscode = p1crcd or uscode = p1auth) " +
                            " and AT06GD in ('" + departments + "') and uscode != '') ";
                    }

                    //   SqlAll = "select substr(p1apdt,7,2)||'/'||substr(p1apdt,5,2)||'/'||substr(p1apdt,1,4) as App_Date,case when (p1kusr='EDC' and p1appt='02') then p1appt||'EDC' else p1appt end as Type, " +
                    //" case when p1avdt > 0 then substr(p1avdt,7,2)|| '/' || substr(p1avdt, 5, 2) || '/' || substr(p1avdt, 1, 4) else '' end as Approve_Date, " +
                    //" case when p1cont > 0 then digits(p1cont) else '' end as Contract," +
                    //" case when p1vdid > 0 then digits(p1vdid) else '' end as Vendor, p1pram as Loan_Amt, p1down as Down, p1coam as Cont_Amt, p1kusr as Key_in, " +
                    //" case when p1appt = '01' then ifnull(w5ousr,'') else '' end TO_User," +
                    //" case when p1appt = '01' then ifnull(w5husr,'') else '' end TH_User," +
                    //" case when p1appt = '01' then ifnull(w5musr,'') else '' end TM_User," +
                    //" case when p1appt = '01' then ifnull(w5eusr,'') else '' end TE_User," +
                    //" case when p1appt = '01' then ifnull(m13cru,'') else '' end Int_Judg," +
                    //" case when p1appt = '01' then ifnull(m13aus,'') else '' end Kes_Judg," +
                    //" case when substr(p1fill,25,1) = 'K' then p1auth else p1crcd end as Credit," +
                    //" p1resn as Result, ifnull(m13tcl, 0) as TCL, ifnull(m13rtl, '') as Tel_Type," +
                    //" case when p1loca = '275' then 'Y' when p1loca = '250' then 'N' else '' end as Sign," +
                    //" trim(trim(m00tnm) || ' ' || trim(m00tsn)) as Name, ifnull(f00brc, 0) as CLBrn" +
                    //" from ilms01" +
                    //" left join csms00 on (m00csn = p1csno)" +
                    //" left join ilwk05 on (w5brn = p1brn and w5apno = p1apno)" +
                    //" left join ilfl00 on (f00cnt > 0 and p1cont = f00cnt)" +
                    //" left join csms13 on (m13app = 'IL' and m13brn = p1brn and m13apn = p1apno and m13apt = p1appt)  " +
                    //"" + sqlwhere + "" +
                    //" order by substr(App_Date, 7, 4) || substr(App_Date, 4, 2) || substr(App_Date, 1, 2)," +
                    //" case when (p1kusr = 'EDC' and p1appt = '02') then p1appt|| 'EDC' else p1appt end with ur";
                    SqlAll = $@"SELECT SUBSTRING(CAST(p1apdt AS nvarchar),7,2)+'/'+SUBSTRING(CAST(p1apdt AS nvarchar),5,2)+'/'+SUBSTRING(CAST(p1apdt AS nvarchar),1,4) as App_Date,case when (p1kusr='EDC' and p1appt='02') then p1appt+'EDC' else p1appt end as Type,  
                              case when p1avdt > 0 then SUBSTRING(CAST(p1apdt AS nvarchar),7,2)+ '/' + SUBSTRING(CAST(p1apdt AS nvarchar), 5, 2) + '/' + SUBSTRING(CAST(p1apdt AS nvarchar), 1, 4) else '' end as Approve_Date,  
                              case when p1cont > 0 then RIGHT('00'+p1cont,16) else '' end as Contract, 
                              case when p1vdid > 0 then RIGHT('00'+p1vdid,12) else '' end as Vendor, p1pram as Loan_Amt, p1down as Down, p1coam as Cont_Amt, p1kusr as Key_in,  
                              case when p1appt = '01' then ISNULL(w5ousr,'') else '' end TO_User, 
                              case when p1appt = '01' then ISNULL(w5husr,'') else '' end TH_User, 
                              case when p1appt = '01' then ISNULL(w5musr,'') else '' end TM_User, 
                              case when p1appt = '01' then ISNULL(w5eusr,'') else '' end TE_User, 
                              case when p1appt = '01' then ISNULL(m13cru,'') else '' end Int_Judg, 
                              case when p1appt = '01' then ISNULL(m13aus,'') else '' end Kes_Judg, 
                              case when SUBSTRING(p1fill,25,1) = 'K' then p1auth else p1crcd end as Credit, 
                              p1resn as Result, ISNULL(m13tcl, 0) as TCL, ISNULL(m13rtl, '') as Tel_Type, 
                              case when p1loca = '275' then 'Y' when p1loca = '250' then 'N' else '' end as [Sign], 
                              TRIM(TRIM(NameInTHAI) + ' ' + TRIM(SurnameInTHAI)) as Name, ISNULL(f00brc, 0) as CLBrn 
                              from AS400DB01.ILOD0001.ilms01 WITH (NOLOCK)
                              left join CustomerDB01.CustomerInfo.CustomerGeneral cg WITH (NOLOCK) on (CISNumber = p1csno) 
                              left join AS400DB01.ILOD0001.ilwk05 WITH (NOLOCK) on (w5brn = p1brn and w5apno = p1apno) 
                              left join AS400DB01.ILOD0001.ilfl00 WITH (NOLOCK) on (f00cnt > 0 and p1cont = f00cnt) 
                              left join AS400DB01.CSOD0001.csms13 WITH (NOLOCK) on (m13app = 'IL' and m13brn = p1brn and m13apn = p1apno and m13apt = p1appt)    
                               {sqlwhere} 
                              order by SUBSTRING(CAST(p1apdt AS nvarchar),1,4)+SUBSTRING(CAST(p1apdt AS nvarchar),5,2)+SUBSTRING(CAST(p1apdt AS nvarchar),7,2) , 
                              case when (p1kusr = 'EDC' and p1appt = '02') then p1appt + 'EDC' else p1appt end ";

                    iDB2Command cmd = new iDB2Command();
                    DataSet DS = new DataSet();
                    UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
                    CheckUserSessionTimeout(m_userInfo);
                    ilObj.UserInfomation = m_userInfo;
                    cmd.CommandText = SqlAll;


                    try
                    {
                        DS = dataCenterMssql._dataCenter.GetDataset<DataTable>(cmd.CommandText, CommandType.Text).Result.data;
                        int selectData = DS.Tables.Count > 0 ? 1 : -1;
                        if (selectData == -1)
                        {
                            //ilObj.RollbackDAL();
                            //ilObj.CloseConnectioDAL();
                            dataCenterMssql._dataCenter.CloseConnectSQL();

                            Msg = "Can't select data , Please check query ! ";
                            MsgHText = "Error Query";
                            SET_MSG();

                            return;
                        }

                    }
                    catch (Exception)
                    {
                        //ilObj.RollbackDAL();
                        //ilObj.CloseConnectioDAL();
                        dataCenterMssql._dataCenter.CloseConnectSQL();

                        Msg = "The data cannot be select";
                        MsgHText = "Error";
                        SET_MSG();
                        return;
                    }
                    Session["ds_gvListData"] = DS;
                    gvListData.DataSource = DS;
                    gvListData.DataBind();

                    if (gvListData.Rows.Count == 0)
                    {
                        lblMsgAlertApp.Text = "Data not found for searching ";
                        POPUP_ALERT.ShowOnPageLoad = true;
                        btnExport.Enabled = false;
                        btnPrint.Enabled = false;
                        dataCenterMssql._dataCenter.CloseConnectSQL();
                        return;
                    }
                    else
                    {
                        btnExport.Enabled = true;
                        btnPrint.Enabled = true;
                    }

                }
            }
            dataCenterMssql._dataCenter.CloseConnectSQL();
        }

        protected void GV_LIST_DATA_ROWDATABOUND(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {

                e.Row.Cells[10].Width = Unit.Pixel(120);
                e.Row.Cells[11].Width = Unit.Pixel(120);
                e.Row.Cells[12].Width = Unit.Pixel(120);
                e.Row.Cells[13].Width = Unit.Pixel(120);
                e.Row.Cells[14].Width = Unit.Pixel(120);
                e.Row.Cells[15].Width = Unit.Pixel(120);
            }
            else if (e.Row.RowType == DataControlRowType.EmptyDataRow)
            {

            }
            else
            {
                e.Row.Attributes["onmouseover"] = "this.style.cursor='pointer';this.style.backgroundColor='#D8E8FF';";
                e.Row.Attributes["onmouseout"] = "this.style.backgroundColor='#FFFFFF';";
            }
        }
        #endregion

        #region Function clear data
        protected void CLEAR_DATA_LIST(object sender, EventArgs e)
        {
            SET_DATA_LIST();
            SET_DATE();
            interviewUser.Text = "";
            kessaiUser.Text = "";
            txtVendor.Text = "";
            btnExport.Enabled = false;
            btnPrint.Enabled = false;
            interviewUser.Enabled = false;
            kessaiUser.Enabled = false;

            foreach (ListItem AllInterview in chbAllInterview.Items)
            {
                AllInterview.Selected = true;
            }
            foreach (ListItem AllKessai in chbAllKessai.Items)
            {
                AllKessai.Selected = true;
            }

            ddlAppType.SelectedIndex = 0;
            ddlDepartment.SelectedIndex = 0;
            ddlBranch.SelectedIndex = 0;
            ddlTelephoneType.SelectedIndex = 0;
            ddlUsingType.SelectedIndex = 0;
            ddlClBranch.SelectedIndex = 0;
            ddlStatus.SelectedIndex = 0;
            txt_Detail.Text = "";
            SET_DATA_LIST();
            SET_DATA_VENDOR();
            return;
        }
        #endregion

        protected void CheckUserSessionTimeout(UserInfo userInfo)
        {
            if (userInfo == null)
            {
                Session.RemoveAll();
                Session.Abandon();
                FormsAuthentication.SignOut();
                Response.Redirect(FormsAuthentication.LoginUrl);
            }
            else
            {
                return;
            }
        }
    }
}