using DevExpress.Web.ASPxEditors;
using EB_Service.DAL;
using ILSystem.App_Code.BLL.DataCenter;
using ILSystem.App_Code.Commons;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ILSystem.ManageData.WorkProcess.Report.Report_Speedtime
{
    public partial class Inquiry : System.Web.UI.UserControl
    {
        private DateTimeFormatInfo m_DThai = new CultureInfo("th-TH", false).DateTimeFormat;
        private ulong m_UpdDate = Convert.ToUInt32(DateTime.Now.ToString("yyyyMMdd"));
        private ulong m_UpdTime = Convert.ToUInt32(DateTime.Now.ToString("HHmmss"));
        private string G_sql = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
                return;

            ILDataCenter busobj = new ILDataCenter();
            ILDataCenterMssql dataCenterMssql = new ILDataCenterMssql();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            busobj.UserInfomation = m_userInfo;
            DataSet DS = new DataSet();

            D_branch.Items.Clear();
            D_branch.Items.Add("All Branch", "ALL");
            DS = dataCenterMssql.getILTB01();
            //DS = busobj.RetriveAsDataSet("select t1brn, t1bnme from iltb01 order by t1brn ");
            if (DS != null && DS.Tables.Count > 0)
            {
                foreach (DataRow dr in DS.Tables[0].Rows)
                {
                    D_branch.Items.Add(
                           new ListEditItem(dr["T1BRN"].ToString().Trim() + " : " + dr["T1BNME"].ToString().Trim(), dr["T1BRN"].ToString().Trim()));
                }
                DS.Clear();
            }
            D_branch.SelectedIndex = 0;

            //E_datefrom.Text = m_UpdDate.ToString().Substring(6, 2) + "/" + m_UpdDate.ToString().Substring(4, 2) + "/" + m_UpdDate.ToString().Substring(0, 4);
            //E_dateto.Text = m_UpdDate.ToString().Substring(6, 2) + "/" + m_UpdDate.ToString().Substring(4, 2) + "/" + m_UpdDate.ToString().Substring(0, 4);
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
        protected void B_confirm_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            string sqlwhere = "where p1aprj in ('AP','RJ','CN') and SUBSTRING(p1fill,25,1) in ('1','2','3','4') ";

            string[] formats = { "dd/MM/yyyy", "d/M/yyyy", "dd/M/yyyy", "d/MM/yyyy" };
            DateTime expectedDate;

            //Select by Result date or Application Date 
            if ((E_datefrom.Text.Trim() == "") & (E_dateto.Text.Trim() == "") & (E_resultdatefrom.Text.Trim() == "") & (E_resultdateto.Text.Trim() == ""))
            {
                lblMsg.Text = "Please entry Application Date or Result Date before search data.";
                return;
            }

            //Application Date

            //if ((E_datefrom.Text.Trim() == "") & (E_dateto.Text.Trim() == ""))
            //{
            //    lblMsg.Text = "Please entry Appl Date before search data.";
            //    return;
            //}
            if (E_datefrom.Text != "")
            {
                if (!DateTime.TryParseExact(E_datefrom.Text.Trim(), formats, new CultureInfo("th-TH"),
                                            DateTimeStyles.None, out expectedDate))
                {
                    lblMsg.Text = "Please check Start Date formats";
                    return;
                }
            }
            if (E_dateto.Text != "")
            {
                if (!DateTime.TryParseExact(E_dateto.Text.Trim(), formats, new CultureInfo("th-TH"),
                                            DateTimeStyles.None, out expectedDate))
                {
                    lblMsg.Text = "Please check End Date formats";
                    return;
                }
            }
            if ((E_datefrom.Text != "") & (E_dateto.Text != ""))
            {
                if (Convert.ToDateTime(E_datefrom.Text) > Convert.ToDateTime(E_dateto.Text))
                {
                    lblMsg.Text = "Start Date > End Date";
                    return;
                }
            }
            if (!AreDatesWithin90Days(E_datefrom.Text.Trim(), E_dateto.Text.Trim()))
            {
                lblMsg.Text = $"The date range from {E_datefrom.Text.Trim()} to {E_dateto.Text.Trim()} is more than 90 days ";
                return;
            }
            if ((E_datefrom.Text != "") & (E_dateto.Text == ""))
            {
                E_dateto.Text = E_datefrom.Text;
            }
            if ((E_datefrom.Text == "") & (E_dateto.Text != ""))
            {
                E_datefrom.Text = E_dateto.Text;
            }
            if ((E_datefrom.Text != "") || (E_dateto.Text != ""))
            {
                string datefrom = E_datefrom.Text.Trim().Substring(6, 4) + E_datefrom.Text.Trim().Substring(3, 2) + E_datefrom.Text.Trim().Substring(0, 2);
                string dateto = E_dateto.Text.Trim().Substring(6, 4) + E_dateto.Text.Trim().Substring(3, 2) + E_dateto.Text.Trim().Substring(0, 2);
                sqlwhere = sqlwhere + "and p1apdt between " + datefrom + " and " + dateto + " ";
            }

            //Result Date
            if (E_resultdatefrom.Text != "")
            {
                if (!DateTime.TryParseExact(E_resultdatefrom.Text.Trim(), formats, new CultureInfo("th-TH"),
                                            DateTimeStyles.None, out expectedDate))
                {
                    lblMsg.Text = "Please check Result Start Date formats";
                    return;
                }
            }
            if (E_resultdateto.Text != "")
            {
                if (!DateTime.TryParseExact(E_resultdateto.Text.Trim(), formats, new CultureInfo("th-TH"),
                                            DateTimeStyles.None, out expectedDate))
                {
                    lblMsg.Text = "Please check Result End Date formats";
                    return;
                }
            }
            if ((E_resultdatefrom.Text != "") & (E_resultdateto.Text != ""))
            {
                if (Convert.ToDateTime(E_resultdatefrom.Text) > Convert.ToDateTime(E_resultdateto.Text))
                {
                    lblMsg.Text = "Result Start Date > Result End Date";
                    return;
                }
            }
            if ((E_resultdatefrom.Text != "") & (E_resultdateto.Text == ""))
            {
                E_resultdateto.Text = E_resultdatefrom.Text;
            }
            if ((E_resultdatefrom.Text == "") & (E_resultdateto.Text != ""))
            {
                E_resultdatefrom.Text = E_resultdateto.Text;
            }
            if ((E_resultdatefrom.Text != "") || (E_resultdateto.Text != ""))
            {
                string resultdatefrom = E_resultdatefrom.Text.Trim().Substring(6, 4) + E_resultdatefrom.Text.Trim().Substring(3, 2) + E_resultdatefrom.Text.Trim().Substring(0, 2);
                string resultdateto = E_resultdateto.Text.Trim().Substring(6, 4) + E_resultdateto.Text.Trim().Substring(3, 2) + E_resultdateto.Text.Trim().Substring(0, 2);
                sqlwhere = sqlwhere + "and ((p1avdt between " + resultdatefrom + " and " + resultdateto + ") or " +
                                      "(p1avdt between " + resultdatefrom + " and " + resultdateto + ")) ";
            }

            //Check Branch
            if (D_branch.Value.ToString().Trim() != "ALL")
            {
                sqlwhere = sqlwhere + "and p1brn = " + D_branch.Value + " ";
            }

            //Check ID No.
            if (E_idno.Text.Trim() != "")
            {
                sqlwhere = sqlwhere + "and cg.IDCard = '" + E_idno.Text.Trim() + "' ";
            }

            //Check Application No.
            if (E_appno.Text.Trim() != "")
            {
                sqlwhere = sqlwhere + "and p1apno = '" + E_appno.Text.Trim() + "' ";
            }

            //Check Vendor
            if (E_vendor.Text.Trim() != "")
            {
                sqlwhere = sqlwhere + "and p1vdid = '" + E_vendor.Text.Trim() + "' ";
            }

            ILDataCenter busobj = new ILDataCenter();
            DataCenter dataCenter = new DataCenter();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            busobj.UserInfomation = m_userInfo;
            DataSet DS = new DataSet();

    //        string SQL = "select digits(p1brn) as BRN, digits(p1apno) as APPL_NO, p1appt as APPL_TYPE, p1aprj as STATUS, w5csty AS CUST_TYPE, w5sbcd AS SUB_TYPE, " +
    //"substr(digits(p1vdid),1,2)||'-'||substr(digits(p1vdid),3,6)||'-'||substr(digits(p1vdid),9,3)||'-'||substr(digits(p1vdid),12,1) AS VENDOR, " +
    //"substr(digits(d1apdt),7,2)||'/'||substr(digits(d1apdt),5,2)||'/'||substr(digits(d1apdt),1,4) as FAX_DATE, " +
    //"substr(digits(d1fxtm),1,2)||':'||substr(digits(d1fxtm),3,2)||':'||substr(digits(d1fxtm),5,2) as FAX_TIME, " +
    //"p1kusr as KEY_USER, substr(digits(p1kdte),7,2)||'/'||substr(digits(p1kdte),5,2)||'/'||substr(digits(p1kdte),1,4) as KEY_DATE, " +
    //"substr(digits(p1ktim),1,2)||':'||substr(digits(p1ktim),3,2)||':'||substr(digits(p1ktim),5,2) as KEY_TIME, " +

    //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(p1kdte),1,4)||'-'||substr(digits(p1kdte),5,2)||'-'||substr(digits(p1kdte),7,2)||'-'||substr(digits(p1ktim),1,2)||'.'||substr(digits(p1ktim),3,2)||'.'||substr(digits(p1ktim),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(p1kdte),1,4)||'-'||substr(digits(p1kdte),5,2)||'-'||substr(digits(p1kdte),7,2)||'-'||substr(digits(p1ktim),1,2)||'.'||substr(digits(p1ktim),3,2)||'.'||substr(digits(p1ktim),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(p1kdte),1,4)||'-'||substr(digits(p1kdte),5,2)||'-'||substr(digits(p1kdte),7,2)||'-'||substr(digits(p1ktim),1,2)||'.'||substr(digits(p1ktim),3,2)||'.'||substr(digits(p1ktim),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) as Prepare_Accrue, " +

    //"substr(digits(w5cupd),7,2)||'/'||substr(digits(w5cupd),5,2)||'/'||substr(digits(w5cupd),1,4) as CUST_DATE, " +
    //"substr(digits(w5cupt),1,2)||':'||substr(digits(w5cupt),3,2)||':'||substr(digits(w5cupt),5,2) as CUST_TIME, " +

    //"w5ousr as TO_USER, " +
    //"case when w5fvto = '' then '' else " +
    //"substr(digits(w5oupd),7,2)||'/'||substr(digits(w5oupd),5,2)||'/'||substr(digits(w5oupd),1,4) end as TO_DATE, " +
    //"case when w5fvto = '' then '' else " +
    //"substr(digits(w5oupt),1,2)||':'||substr(digits(w5oupt),3,2)||':'||substr(digits(w5oupt),5,2) end as TO_TIME, " +
    //"case when w5fvto = '' then '' else " +
    //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(w5oupd),1,4)||'-'||substr(digits(w5oupd),5,2)||'-'||substr(digits(w5oupd),7,2)||'-'||substr(digits(w5oupt),1,2)||'.'||substr(digits(w5oupt),3,2)||'.'||substr(digits(w5oupt),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(w5oupd),1,4)||'-'||substr(digits(w5oupd),5,2)||'-'||substr(digits(w5oupd),7,2)||'-'||substr(digits(w5oupt),1,2)||'.'||substr(digits(w5oupt),3,2)||'.'||substr(digits(w5oupt),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(w5oupd),1,4)||'-'||substr(digits(w5oupd),5,2)||'-'||substr(digits(w5oupd),7,2)||'-'||substr(digits(w5oupt),1,2)||'.'||substr(digits(w5oupt),3,2)||'.'||substr(digits(w5oupt),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) end as TO_ACCRUE , " +

    //"w5husr as TH_USER, " +
    //"case when w5fvth = '' then '' else " +
    //"substr(digits(w5hupd),7,2)||'/'||substr(digits(w5hupd),5,2)||'/'||substr(digits(w5hupd),1,4) end as TH_DATE, " +
    //"case when w5fvth = '' then '' else " +
    //"substr(digits(w5hupt),1,2)||':'||substr(digits(w5hupt),3,2)||':'||substr(digits(w5hupt),5,2) end as TH_TIME, " +
    //"case when w5fvth = '' then '' else " +
    //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(w5hupd),1,4)||'-'||substr(digits(w5hupd),5,2)||'-'||substr(digits(w5hupd),7,2)||'-'||substr(digits(w5hupt),1,2)||'.'||substr(digits(w5hupt),3,2)||'.'||substr(digits(w5hupt),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(w5hupd),1,4)||'-'||substr(digits(w5hupd),5,2)||'-'||substr(digits(w5hupd),7,2)||'-'||substr(digits(w5hupt),1,2)||'.'||substr(digits(w5hupt),3,2)||'.'||substr(digits(w5hupt),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(w5hupd),1,4)||'-'||substr(digits(w5hupd),5,2)||'-'||substr(digits(w5hupd),7,2)||'-'||substr(digits(w5hupt),1,2)||'.'||substr(digits(w5hupt),3,2)||'.'||substr(digits(w5hupt),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) end as TH_ACCRUE, " +

    //"w5musr as TM_USER, " +
    //"case when w5fvtm = '' then '' else " +
    //"substr(digits(w5mupd),7,2)||'/'||substr(digits(w5mupd),5,2)||'/'||substr(digits(w5mupd),1,4) end as TM_DATE, " +
    //"case when w5fvtm = '' then '' else " +
    //"substr(digits(w5mupt),1,2)||':'||substr(digits(w5mupt),3,2)||':'||substr(digits(w5mupt),5,2) end as TM_TIME, " +
    //"case when w5fvtm = '' then '' else " +
    //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(w5mupd),1,4)||'-'||substr(digits(w5mupd),5,2)||'-'||substr(digits(w5mupd),7,2)||'-'||substr(digits(w5mupt),1,2)||'.'||substr(digits(w5mupt),3,2)||'.'||substr(digits(w5mupt),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(w5mupd),1,4)||'-'||substr(digits(w5mupd),5,2)||'-'||substr(digits(w5mupd),7,2)||'-'||substr(digits(w5mupt),1,2)||'.'||substr(digits(w5mupt),3,2)||'.'||substr(digits(w5mupt),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(w5mupd),1,4)||'-'||substr(digits(w5mupd),5,2)||'-'||substr(digits(w5mupd),7,2)||'-'||substr(digits(w5mupt),1,2)||'.'||substr(digits(w5mupt),3,2)||'.'||substr(digits(w5mupt),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) end as TM_ACCRUE, " +

    //"w5eusr as TE_USER, " +
    //"case when w5eusr = '' then '' else " +
    //"substr(digits(w5eupd),7,2)||'/'||substr(digits(w5eupd),5,2)||'/'||substr(digits(w5eupd),1,4) end as TE_DATE, " +
    //"case when w5eusr = '' then '' else " +
    //"substr(digits(w5eupt),1,2)||':'||substr(digits(w5eupt),3,2)||':'||substr(digits(w5eupt),5,2) end as TE_TIME, " +
    //"case when w5eusr = '' then '' else " +
    //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(w5eupd),1,4)||'-'||substr(digits(w5eupd),5,2)||'-'||substr(digits(w5eupd),7,2)||'-'||substr(digits(w5eupt),1,2)||'.'||substr(digits(w5eupt),3,2)||'.'||substr(digits(w5eupt),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(w5eupd),1,4)||'-'||substr(digits(w5eupd),5,2)||'-'||substr(digits(w5eupd),7,2)||'-'||substr(digits(w5eupt),1,2)||'.'||substr(digits(w5eupt),3,2)||'.'||substr(digits(w5eupt),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(w5eupd),1,4)||'-'||substr(digits(w5eupd),5,2)||'-'||substr(digits(w5eupd),7,2)||'-'||substr(digits(w5eupt),1,2)||'.'||substr(digits(w5eupt),3,2)||'.'||substr(digits(w5eupt),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) end as TE_ACCRUE, " +

    //"case when w5vrto='O' then " +
    //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(w5oupd),1,4)||'-'||substr(digits(w5oupd),5,2)||'-'||substr(digits(w5oupd),7,2)||'-'||substr(digits(w5oupt),1,2)||'.'||substr(digits(w5oupt),3,2)||'.'||substr(digits(w5oupt),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(w5oupd),1,4)||'-'||substr(digits(w5oupd),5,2)||'-'||substr(digits(w5oupd),7,2)||'-'||substr(digits(w5oupt),1,2)||'.'||substr(digits(w5oupt),3,2)||'.'||substr(digits(w5oupt),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(w5oupd),1,4)||'-'||substr(digits(w5oupd),5,2)||'-'||substr(digits(w5oupd),7,2)||'-'||substr(digits(w5oupt),1,2)||'.'||substr(digits(w5oupt),3,2)||'.'||substr(digits(w5oupt),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) " +
    //"when w5vrto='H' then " +
    //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(w5hupd),1,4)||'-'||substr(digits(w5hupd),5,2)||'-'||substr(digits(w5hupd),7,2)||'-'||substr(digits(w5hupt),1,2)||'.'||substr(digits(w5hupt),3,2)||'.'||substr(digits(w5hupt),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(w5hupd),1,4)||'-'||substr(digits(w5hupd),5,2)||'-'||substr(digits(w5hupd),7,2)||'-'||substr(digits(w5hupt),1,2)||'.'||substr(digits(w5hupt),3,2)||'.'||substr(digits(w5hupt),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(w5hupd),1,4)||'-'||substr(digits(w5hupd),5,2)||'-'||substr(digits(w5hupd),7,2)||'-'||substr(digits(w5hupt),1,2)||'.'||substr(digits(w5hupt),3,2)||'.'||substr(digits(w5hupt),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) " +
    //"when w5vrto='M' then " +
    //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(w5mupd),1,4)||'-'||substr(digits(w5mupd),5,2)||'-'||substr(digits(w5mupd),7,2)||'-'||substr(digits(w5mupt),1,2)||'.'||substr(digits(w5mupt),3,2)||'.'||substr(digits(w5mupt),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(w5mupd),1,4)||'-'||substr(digits(w5mupd),5,2)||'-'||substr(digits(w5mupd),7,2)||'-'||substr(digits(w5mupt),1,2)||'.'||substr(digits(w5mupt),3,2)||'.'||substr(digits(w5mupt),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(w5mupd),1,4)||'-'||substr(digits(w5mupd),5,2)||'-'||substr(digits(w5mupd),7,2)||'-'||substr(digits(w5mupt),1,2)||'.'||substr(digits(w5mupt),3,2)||'.'||substr(digits(w5mupt),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) " +
    //"when w5vrto='E' then " +
    //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(w5eupd),1,4)||'-'||substr(digits(w5eupd),5,2)||'-'||substr(digits(w5eupd),7,2)||'-'||substr(digits(w5eupt),1,2)||'.'||substr(digits(w5eupt),3,2)||'.'||substr(digits(w5eupt),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(w5eupd),1,4)||'-'||substr(digits(w5eupd),5,2)||'-'||substr(digits(w5eupd),7,2)||'-'||substr(digits(w5eupt),1,2)||'.'||substr(digits(w5eupt),3,2)||'.'||substr(digits(w5eupt),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(w5eupd),1,4)||'-'||substr(digits(w5eupd),5,2)||'-'||substr(digits(w5eupd),7,2)||'-'||substr(digits(w5eupt),1,2)||'.'||substr(digits(w5eupt),3,2)||'.'||substr(digits(w5eupt),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) " +
    //"else '' end as TOTAL_VERIFY, " +

    //"case when (trim(substr(m13sno,1,6)) = '') then '' else m13cru end as INT_USER, " +
    //"case when (trim(substr(m13sno,1,6)) = '') then '' else " +
    //"substr(digits(m13cud),7,2)||'/'||substr(digits(m13cud),5,2)||'/'||substr(digits(m13cud),1,4) end as INT_DATE, " +
    //"case when (trim(substr(m13sno,1,6)) = '') then '' else " +
    //"substr(substr(m13sno,1,6),1,2)||':'||substr(substr(m13sno,1,6),3,2)||':'||substr(substr(m13sno,1,6),5,2) end as INT_TIME, " +
    //"case when m13cru = '' or substr(m13sno,1,6) = '' then '' else " +
    //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(m13cud),1,4)||'-'||substr(digits(m13cud),5,2)||'-'||substr(digits(m13cud),7,2)||'-'||substr(substr(m13sno,1,6),1,2)||'.'||substr(substr(m13sno,1,6),3,2)||'.'||substr(substr(m13sno,1,6),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(m13cud),1,4)||'-'||substr(digits(m13cud),5,2)||'-'||substr(digits(m13cud),7,2)||'-'||substr(substr(m13sno,1,6),1,2)||'.'||substr(substr(m13sno,1,6),3,2)||'.'||substr(substr(m13sno,1,6),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(m13cud),1,4)||'-'||substr(digits(m13cud),5,2)||'-'||substr(digits(m13cud),7,2)||'-'||substr(substr(m13sno,1,6),1,2)||'.'||substr(substr(m13sno,1,6),3,2)||'.'||substr(substr(m13sno,1,6),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) end as INT_JUDG_ACCRUE, " +

    //"m13aus as KES_USER, " +
    //"case when m13aus = '' then '' else " +
    //"substr(digits(m13aud),7,2)||'/'||substr(digits(m13aud),5,2)||'/'||substr(digits(m13aud),1,4) end as KES_DATE, " +
    //"case when m13aus = '' then '' else " +
    //"substr(substr(m13sno,7,6),1,2)||':'||substr(substr(m13sno,7,6),3,2)||':'||substr(substr(m13sno,7,6),5,2) end as KES_TIME, " +
    //"case when m13aus = '' or substr(m13sno,7,6) = '' then '' else " +
    //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(m13aud),1,4)||'-'||substr(digits(m13aud),5,2)||'-'||substr(digits(m13aud),7,2)||'-'||substr(substr(m13sno,7,6),1,2)||'.'||substr(substr(m13sno,7,6),3,2)||'.'||substr(substr(m13sno,7,6),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(m13aud),1,4)||'-'||substr(digits(m13aud),5,2)||'-'||substr(digits(m13aud),7,2)||'-'||substr(substr(m13sno,7,6),1,2)||'.'||substr(substr(m13sno,7,6),3,2)||'.'||substr(substr(m13sno,7,6),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(m13aud),1,4)||'-'||substr(digits(m13aud),5,2)||'-'||substr(digits(m13aud),7,2)||'-'||substr(substr(m13sno,7,6),1,2)||'.'||substr(substr(m13sno,7,6),3,2)||'.'||substr(substr(m13sno,7,6),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) end as KES_JUDG_ACCRUE, " +

    //"case when p1aprj='AP' then p1crcd when p1aprj in('RJ') then p1auth " +
    //"when (p1aprj in('CN')) and (substr(p1fill,25,1) = '3') then p1auth else '' end as RESULT_USER, " +
    //"case when p1aprj='AP' then substr(digits(p1avdt),7,2)||'/'||substr(digits(p1avdt),5,2)||'/'||substr(digits(p1avdt),1,4) " +
    //"when p1aprj in('RJ','CN') then substr(digits(p1stdt),7,2)||'/'||substr(digits(p1stdt),5,2)||'/'||substr(digits(p1stdt),1,4) else '' end as RESULT_DATE, " +
    //"case when p1aprj='AP' then substr(digits(p1sttm),1,2)||':'||substr(digits(p1sttm),3,2)||':'||substr(digits(p1sttm),5,2) " +
    //"when p1aprj in('RJ','CN') then substr(digits(p1sttm),1,2)||':'||substr(digits(p1sttm),3,2)||':'||substr(digits(p1sttm),5,2) else '' end as RESULT_TIME, " +

    //"case when p1aprj='AP' and p1avtm > 0 then " +

    //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(p1avdt),1,4)||'-'||substr(digits(p1avdt),5,2)||'-'||substr(digits(p1avdt),7,2)||'-'||substr(digits(p1sttm),1,2)||'.'||substr(digits(p1sttm),3,2)||'.'||substr(digits(p1sttm),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(p1avdt),1,4)||'-'||substr(digits(p1avdt),5,2)||'-'||substr(digits(p1avdt),7,2)||'-'||substr(digits(p1sttm),1,2)||'.'||substr(digits(p1sttm),3,2)||'.'||substr(digits(p1sttm),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(p1avdt),1,4)||'-'||substr(digits(p1avdt),5,2)||'-'||substr(digits(p1avdt),7,2)||'-'||substr(digits(p1sttm),1,2)||'.'||substr(digits(p1sttm),3,2)||'.'||substr(digits(p1sttm),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) " +

    //"when p1aprj in('RJ','CN') and p1sttm > 0 then " +
    //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(p1stdt),1,4)||'-'||substr(digits(p1stdt),5,2)||'-'||substr(digits(p1stdt),7,2)||'-'||substr(digits(p1sttm),1,2)||'.'||substr(digits(p1sttm),3,2)||'.'||substr(digits(p1sttm),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(p1stdt),1,4)||'-'||substr(digits(p1stdt),5,2)||'-'||substr(digits(p1stdt),7,2)||'-'||substr(digits(p1sttm),1,2)||'.'||substr(digits(p1sttm),3,2)||'.'||substr(digits(p1sttm),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
    //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(p1stdt),1,4)||'-'||substr(digits(p1stdt),5,2)||'-'||substr(digits(p1stdt),7,2)||'-'||substr(digits(p1sttm),1,2)||'.'||substr(digits(p1sttm),3,2)||'.'||substr(digits(p1sttm),5,2)) - " +
    //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) " +
    //"else '' end as RESULT_ACCRUE, '' as Pending " +


    //            "from ilms01 " +
    //            "left join ilwk05 on(p1brn = w5brn and p1apno = w5apno) " +
    //            "left join ilmd01 on(p1brn = d1abrn and substr(digits(p1apno),1,11) = d1srno) " +
    //            "left join csms13 on(m13app ='IL' and p1brn = m13brn and p1apno = m13apn) " +
    //            "left join csms00 on(p1csno = m00csn) " +
    //            "" + sqlwhere + " ";

            string SQL = $@"SELECT RIGHT('00'+CAST(p1brn AS VARCHAR(3)),3) as BRN, RIGHT('00'+CAST(p1apno AS VARCHAR(11)),11) as APPL_NO, p1appt as APPL_TYPE, p1aprj as STATUS, w5csty AS CUST_TYPE, w5sbcd AS SUB_TYPE,
                            CASE WHEN p1vdid IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('00'+CAST(p1vdid AS VARCHAR(12)),12),1,2)+'-'+SUBSTRING(RIGHT('00'+CAST(p1vdid AS VARCHAR(12)),12),3,6)+'-'+SUBSTRING(RIGHT('00'+CAST(p1vdid AS VARCHAR(12)),12),9,3)+'-'+SUBSTRING(RIGHT('00'+CAST(p1vdid AS VARCHAR(12)),12),12,1)
	                            ELSE NULL 
                            END AS VENDOR,
                            CASE WHEN d1apdt IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('00000000'+CAST(d1apdt AS VARCHAR(8)),8),7,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(d1apdt AS VARCHAR(8)),8),5,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(d1apdt AS VARCHAR(8)),8),1,4)
	                            ELSE NULL 
                            END AS FAX_DATE,
                            CASE WHEN d1fxtm IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('000000'+CAST(d1fxtm AS NVARCHAR(6)),6),1,2)+':'+SUBSTRING(RIGHT('000000'+CAST(d1fxtm AS NVARCHAR(6)),6),3,2)+':'+SUBSTRING(RIGHT('000000'+CAST(d1fxtm AS NVARCHAR(6)),6),5,2)
	                            ELSE NULL 
                            END AS FAX_TIME,
                            p1kusr as KEY_USER,
                            CASE WHEN p1kdte IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('00000000'+CAST(p1kdte AS VARCHAR(8)),8),7,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(p1kdte AS VARCHAR(8)),8),5,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(p1kdte AS VARCHAR(8)),8),1,4)
	                            ELSE NULL 
                            END AS KEY_DATE,
                            CASE WHEN p1ktim IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('000000'+CAST(p1ktim AS NVARCHAR(6)),6),1,2)+':'+SUBSTRING(RIGHT('000000'+CAST(p1ktim AS NVARCHAR(6)),6),3,2)+':'+SUBSTRING(RIGHT('000000'+CAST(p1ktim AS NVARCHAR(6)),6),5,2)
	                            ELSE NULL 
                            END AS KEY_TIME,
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(p1kdte AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, p1ktim) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, p1ktim) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, p1ktim) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(p1kdte AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, p1ktim) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, p1ktim) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, p1ktim) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(p1kdte AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, p1ktim) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, p1ktim) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, p1ktim) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2) AS Prepare_Accrue,
                            CASE WHEN w5cupd IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('00000000'+CAST(w5cupd AS VARCHAR(8)),8),7,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(w5cupd AS VARCHAR(8)),8),5,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(w5cupd AS VARCHAR(8)),8),1,4)
	                            ELSE NULL 
                            END AS CUST_DATE,
                            CASE WHEN w5cupt IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('000000'+CAST(w5cupt AS NVARCHAR(6)),6),1,2)+':'+SUBSTRING(RIGHT('000000'+CAST(w5cupt AS NVARCHAR(6)),6),3,2)+':'+SUBSTRING(RIGHT('000000'+CAST(w5cupt AS NVARCHAR(6)),6),5,2)
	                            ELSE NULL 
                            END AS CUST_TIME,
                            w5ousr as TO_USER,
                            CASE WHEN w5fvto IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('00000000'+CAST(w5oupd AS VARCHAR(8)),8),7,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(w5oupd AS VARCHAR(8)),8),5,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(w5oupd AS VARCHAR(8)),8),1,4)
	                            ELSE '' 
                            END AS TO_DATE,
                            CASE WHEN w5fvto IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('000000'+CAST(w5oupt AS NVARCHAR(6)),6),1,2)+':'+SUBSTRING(RIGHT('000000'+CAST(w5oupt AS NVARCHAR(6)),6),3,2)+':'+SUBSTRING(RIGHT('000000'+CAST(w5oupt AS NVARCHAR(6)),6),5,2)
	                            ELSE '' 
                            END AS TO_TIME,
                            CASE WHEN w5fvto IS NOT NULL THEN
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5oupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5oupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5oupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5oupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5oupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5oupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5oupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5oupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5oupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5oupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5oupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5oupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2) 
	                            ELSE '' END AS TO_ACCRUE,
                            w5husr as TH_USER,
                            CASE WHEN w5fvth IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('00000000'+CAST(w5hupd AS VARCHAR(8)),8),7,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(w5hupd AS VARCHAR(8)),8),5,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(w5hupd AS VARCHAR(8)),8),1,4)
	                            ELSE '' 
                            END AS TH_DATE,
                            CASE WHEN w5fvth IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('000000'+CAST(w5hupt AS NVARCHAR(6)),6),1,2)+':'+SUBSTRING(RIGHT('000000'+CAST(w5hupt AS NVARCHAR(6)),6),3,2)+':'+SUBSTRING(RIGHT('000000'+CAST(w5hupt AS NVARCHAR(6)),6),5,2)
	                            ELSE '' 
                            END AS TH_TIME,
                            CASE WHEN w5fvth IS NOT NULL THEN
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5hupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5hupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5hupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5hupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5hupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5hupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5hupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5hupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5hupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5hupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5hupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5hupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2) 
	                            ELSE '' END AS TH_ACCRUE,
                            w5musr as TM_USER,
                            CASE WHEN w5fvtm IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('00000000'+CAST(w5mupd AS VARCHAR(8)),8),7,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(w5mupd AS VARCHAR(8)),8),5,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(w5mupd AS VARCHAR(8)),8),1,4)
	                            ELSE '' 
                            END AS TM_DATE,
                            CASE WHEN w5fvtm IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('000000'+CAST(w5mupt AS NVARCHAR(6)),6),1,2)+':'+SUBSTRING(RIGHT('000000'+CAST(w5mupt AS NVARCHAR(6)),6),3,2)+':'+SUBSTRING(RIGHT('000000'+CAST(w5mupt AS NVARCHAR(6)),6),5,2)
	                            ELSE '' 
                            END AS TM_TIME,
                            CASE WHEN w5fvtm IS NOT NULL THEN
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5mupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5mupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5mupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5mupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5mupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5mupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5mupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5mupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5mupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5mupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5mupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5mupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2) 
	                            ELSE '' END AS TM_ACCRUE,
                            w5eusr as TE_USER,
                            CASE WHEN w5eusr IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('00000000'+CAST(w5eupd AS VARCHAR(8)),8),7,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(w5eupd AS VARCHAR(8)),8),5,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(w5eupd AS VARCHAR(8)),8),1,4)
	                            ELSE '' 
                            END AS TE_DATE,
                            CASE WHEN w5eusr IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('000000'+CAST(w5eupt AS NVARCHAR(6)),6),1,2)+':'+SUBSTRING(RIGHT('000000'+CAST(w5eupt AS NVARCHAR(6)),6),3,2)+':'+SUBSTRING(RIGHT('000000'+CAST(w5eupt AS NVARCHAR(6)),6),5,2)
	                            ELSE '' 
                            END AS TE_TIME,
                            CASE WHEN w5eusr IS NOT NULL THEN
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5eupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5eupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5eupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5eupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5eupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5eupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5eupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5eupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5eupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5eupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5eupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5eupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2) 
	                            ELSE '' END AS TE_ACCRUE,
                            CASE WHEN w5vrto = 'O' THEN
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5oupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5oupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5oupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5oupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5oupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5oupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5oupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5oupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5oupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5oupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5oupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5oupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2) 
                            WHEN w5vrto = 'H' THEN
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5hupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5hupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5hupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5hupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5hupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5hupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5hupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5hupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5hupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5hupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5hupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5hupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2) 
                            WHEN w5vrto = 'M' THEN
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5mupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5mupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5mupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5mupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5mupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5mupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5mupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5mupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5mupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5mupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5mupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5mupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2) 
                            WHEN w5vrto = 'E' THEN
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5eupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5eupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5eupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5eupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5eupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5eupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5eupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5eupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5eupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5eupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5eupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5eupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2) 
                            ELSE '' END AS TOTAL_VERIFY,
                            CASE WHEN TRIM(SUBSTRING(m13sno,1,6)) = '' THEN '' ELSE m13cru END AS INT_USER, 
                            CASE WHEN TRIM(SUBSTRING(m13sno,1,6)) = '' THEN '' 
                            ELSE SUBSTRING(RIGHT('00000000'+CAST(m13cud AS VARCHAR(8)),8),7,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(m13cud AS VARCHAR(8)),8),5,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(m13cud AS VARCHAR(8)),8),1,4) 
                            END AS INT_DATE,
                            CASE WHEN TRIM(SUBSTRING(m13sno,1,6)) = '' THEN '' 
                            ELSE SUBSTRING(SUBSTRING(m13sno,1,6),1,2)+':'+SUBSTRING(SUBSTRING(m13sno,1,6),3,2)+':'+SUBSTRING(SUBSTRING(m13sno,1,6),5,2)
                            END AS INT_TIME ,
                            CASE WHEN m13cru = '' OR TRIM(SUBSTRING(m13sno,1,6)) = ''  THEN ''
                            ELSE 
	                            RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(m13cud AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, CAST(SUBSTRING(m13sno,1,6) AS numeric)) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, CAST(SUBSTRING(m13sno,1,6) AS numeric)) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, CAST(SUBSTRING(m13sno,1,6) AS numeric)) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(m13cud AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, CAST(SUBSTRING(m13sno,1,6) AS numeric)) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, CAST(SUBSTRING(m13sno,1,6) AS numeric)) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, CAST(SUBSTRING(m13sno,1,6) AS numeric)) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(m13cud AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, CAST(SUBSTRING(m13sno,1,6) AS numeric)) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, CAST(SUBSTRING(m13sno,1,6) AS numeric)) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, CAST(SUBSTRING(m13sno,1,6) AS numeric)) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2) END AS INT_JUDG_ACCRUE,
                            m13aus as KES_USER,
                            CASE WHEN m13aus = '' THEN '' 
                            ELSE SUBSTRING(RIGHT('00000000'+CAST(m13aud AS VARCHAR(8)),8),7,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(m13aud AS VARCHAR(8)),8),5,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(m13aud AS VARCHAR(8)),8),1,4) 
                            END AS KES_DATE,
                            CASE WHEN m13aus = '' THEN ''
                            ELSE SUBSTRING(REPLACE(SUBSTRING(m13sno,7,6),'-','0'),1,2)+':'+SUBSTRING(REPLACE(SUBSTRING(m13sno,7,6),'-','0'),3,2)+':'+SUBSTRING(REPLACE(SUBSTRING(m13sno,7,6),'-','0'),5,2)
                            END AS KES_TIME,
                            CASE WHEN m13aus = '' OR SUBSTRING(m13sno,7,6) = '' THEN '' ELSE 
                            RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(m13aud AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, CAST(REPLACE(SUBSTRING(m13sno,7,6),'-','0') AS numeric)) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, CAST(REPLACE(SUBSTRING(m13sno,7,6),'-','0') AS numeric)) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, CAST(REPLACE(SUBSTRING(m13sno,7,6),'-','0') AS numeric)) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(m13aud AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, CAST(REPLACE(SUBSTRING(m13sno,7,6),'-','0') AS numeric)) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, CAST(REPLACE(SUBSTRING(m13sno,7,6),'-','0') AS numeric)) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, CAST(REPLACE(SUBSTRING(m13sno,7,6),'-','0') AS numeric)) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(m13aud AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, CAST(REPLACE(SUBSTRING(m13sno,7,6),'-','0') AS numeric)) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, CAST(REPLACE(SUBSTRING(m13sno,7,6),'-','0') AS numeric)) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, CAST(REPLACE(SUBSTRING(m13sno,7,6),'-','0') AS numeric)) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2) END AS KES_JUDG_ACCRUE,
                            CASE WHEN p1aprj='AP' THEN p1crcd WHEN p1aprj in('RJ') THEN p1auth 
                            WHEN (p1aprj in('CN')) and (SUBSTRING(p1fill,25,1) = '3') THEN p1auth ELSE '' END AS RESULT_USER,
                            CASE WHEN p1aprj='AP' THEN  SUBSTRING(RIGHT('00000000'+CAST(p1avdt AS NVARCHAR(8)),8),7,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(p1avdt AS NVARCHAR(8)),8),5,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(p1avdt AS NVARCHAR(8)),8),1,4) 
                            WHEN p1aprj in('RJ','CN') THEN SUBSTRING(RIGHT('00000000'+CAST(p1stdt AS NVARCHAR(8)),8),7,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(p1stdt AS NVARCHAR(8)),8),5,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(p1stdt AS NVARCHAR(8)),8),1,4)  ELSE '' END AS RESULT_DATE,
                            CASE WHEN p1aprj='AP' THEN  SUBSTRING(RIGHT('000000'+CAST(p1sttm AS NVARCHAR(6)),6),1,2)+':'+SUBSTRING(RIGHT('000000'+CAST(p1sttm AS NVARCHAR(6)),6),3,2)+':'+SUBSTRING(RIGHT('000000'+CAST(p1sttm AS NVARCHAR(6)),6),5,2)
                            WHEN p1aprj in('RJ','CN') THEN SUBSTRING(RIGHT('000000'+CAST(p1sttm AS NVARCHAR(6)),6),1,2)+':'+SUBSTRING(RIGHT('000000'+CAST(p1sttm AS NVARCHAR(6)),6),3,2)+':'+SUBSTRING(RIGHT('000000'+CAST(p1sttm AS NVARCHAR(6)),6),5,2)  ELSE '' END AS RESULT_TIME,
                            CASE WHEN p1aprj='AP' and p1avtm > 0 THEN 
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(p1avdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, p1sttm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, p1sttm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, p1sttm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(p1avdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, p1sttm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, p1sttm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, p1sttm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(p1avdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, p1sttm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, p1sttm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, p1sttm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2) 
                            WHEN p1aprj in('RJ','CN') and p1sttm > 0 THEN
                            RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(p1stdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, p1sttm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, p1sttm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, p1sttm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(p1stdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, p1sttm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, p1sttm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, p1sttm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(p1stdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, p1sttm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, p1sttm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, p1sttm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2)
                            ELSE '' END AS RESULT_ACCRUE, '' AS Pending 
                            FROM 
                                AS400DB01.ILOD0001.ilms01 WITH (NOLOCK)
                            LEFT JOIN 
                                AS400DB01.ILOD0001.ilwk05 WITH (NOLOCK) ON p1brn = w5brn AND p1apno = w5apno
                            LEFT JOIN 
                                AS400DB01.ILOD0001.ilmd01 WITH (NOLOCK) ON p1brn = d1abrn AND SUBSTRING(RIGHT('00'+CAST(p1apno AS VARCHAR(11)),11), 1, 11) = d1srno
                            LEFT JOIN 
                                AS400DB01.CSOD0001.csms13 WITH (NOLOCK) ON m13app = 'IL' AND p1brn = m13brn AND p1apno = m13apn
                            LEFT JOIN 
                                CustomerDB01.CustomerInfo.CustomerGeneral cg WITH (NOLOCK) ON p1csno = cg.CISNumber
                                {sqlwhere} ";

            DS = dataCenter.GetDataset<DataTable>(SQL, CommandType.Text).Result.data;

            Session["ds_grid"] = DS;
            if (DS != null && DS.Tables.Count > 0)
            {
                GridView1.DataSource = DS;
                GridView1.DataBind();
                if (GridView1.Rows.Count == 0)
                {
                    lblMsg.Text = "Data not found";
                    dataCenter.CloseConnectSQL();
                    return;
                }
            }
            dataCenter.CloseConnectSQL();
        }

        protected void B_reset_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            E_datefrom.Text = "";
            E_dateto.Text = "";
            E_resultdatefrom.Text = "";
            E_resultdateto.Text = "";
            E_appno.Text = "";
            E_idno.Text = "";
            E_vendor.Text = "";
            D_branch.SelectedIndex = 0;
        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            GridView1.DataSource = (DataSet)Session["ds_grid"];
            GridView1.DataBind();
        }

        protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                TableCell cell = new TableCell();
                for (int i = 0; i < e.Row.Cells.Count; i++)
                {
                    cell = e.Row.Cells[i];

                    cell.Wrap = false;
                }
            }
        }

        protected void B_preview_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            string sqlwhere = "WHERE p1aprj IN ('AP','RJ','CN') and SUBSTRING(p1fill,25,1) in ('1','2','3','4') ";

            string[] formats = { "dd/MM/yyyy", "d/M/yyyy", "dd/M/yyyy", "d/MM/yyyy" };
            DateTime expectedDate;

            //Select by Result date or Application Date 
            if ((E_datefrom.Text.Trim() == "") & (E_dateto.Text.Trim() == "") & (E_resultdatefrom.Text.Trim() == "") & (E_resultdateto.Text.Trim() == ""))
            {
                lblMsg.Text = "Please entry Application Date or Result Date before search data.";
                return;
            }

            //Application Date
            //if ((E_datefrom.Text.Trim() == "") & (E_dateto.Text.Trim() == ""))
            //{
            //    lblMsg.Text = "Please entry Appl Date before search data.";
            //    return;
            //}
            if (E_datefrom.Text != "")
            {
                if (!DateTime.TryParseExact(E_datefrom.Text.Trim(), formats, new CultureInfo("th-TH"),
                                            DateTimeStyles.None, out expectedDate))
                {
                    lblMsg.Text = "Please check Start Date formats";
                    return;
                }
            }
            if (E_dateto.Text != "")
            {
                if (!DateTime.TryParseExact(E_dateto.Text.Trim(), formats, new CultureInfo("th-TH"),
                                            DateTimeStyles.None, out expectedDate))
                {
                    lblMsg.Text = "Please check End Date formats";
                    return;
                }
            }
            if ((E_datefrom.Text != "") & (E_dateto.Text != ""))
            {
                if (Convert.ToDateTime(E_datefrom.Text) > Convert.ToDateTime(E_dateto.Text))
                {
                    lblMsg.Text = "Start Date > End Date";
                    return;
                }
            }
            if (!AreDatesWithin90Days(E_datefrom.Text.Trim(), E_dateto.Text.Trim()))
            {
                lblMsg.Text = $"The date range from {E_datefrom.Text.Trim()} to {E_dateto.Text.Trim()} is more than 90 days ";
                return;
            }
            if ((E_datefrom.Text != "") & (E_dateto.Text == ""))
            {
                E_dateto.Text = E_datefrom.Text;
            }
            if ((E_datefrom.Text == "") & (E_dateto.Text != ""))
            {
                E_datefrom.Text = E_dateto.Text;
            }
            if ((E_datefrom.Text != "") || (E_dateto.Text != ""))
            {
                string datefrom = E_datefrom.Text.Trim().Substring(6, 4) + E_datefrom.Text.Trim().Substring(3, 2) + E_datefrom.Text.Trim().Substring(0, 2);
                string dateto = E_dateto.Text.Trim().Substring(6, 4) + E_dateto.Text.Trim().Substring(3, 2) + E_dateto.Text.Trim().Substring(0, 2);
                sqlwhere = sqlwhere + "and p1apdt between " + datefrom + " and " + dateto + " ";
            }

            if (E_resultdatefrom.Text != "")
            {
                if (!DateTime.TryParseExact(E_resultdatefrom.Text.Trim(), formats, new CultureInfo("th-TH"),
                                            DateTimeStyles.None, out expectedDate))
                {
                    lblMsg.Text = "Please check Result Start Date formats";
                    return;
                }
            }
            if (E_resultdateto.Text != "")
            {
                if (!DateTime.TryParseExact(E_resultdateto.Text.Trim(), formats, new CultureInfo("th-TH"),
                                            DateTimeStyles.None, out expectedDate))
                {
                    lblMsg.Text = "Please check Result End Date formats";
                    return;
                }
            }
            if ((E_resultdatefrom.Text != "") & (E_resultdateto.Text != ""))
            {
                if (Convert.ToDateTime(E_resultdatefrom.Text) > Convert.ToDateTime(E_resultdateto.Text))
                {
                    lblMsg.Text = "Result Start Date > Result End Date";
                    return;
                }
            }
            if ((E_resultdatefrom.Text != "") & (E_resultdateto.Text == ""))
            {
                E_resultdateto.Text = E_resultdatefrom.Text;
            }
            if ((E_resultdatefrom.Text == "") & (E_resultdateto.Text != ""))
            {
                E_resultdatefrom.Text = E_resultdateto.Text;
            }
            if ((E_resultdatefrom.Text != "") || (E_resultdateto.Text != ""))
            {
                string resultdatefrom = E_resultdatefrom.Text.Trim().Substring(6, 4) + E_resultdatefrom.Text.Trim().Substring(3, 2) + E_resultdatefrom.Text.Trim().Substring(0, 2);
                string resultdateto = E_resultdateto.Text.Trim().Substring(6, 4) + E_resultdateto.Text.Trim().Substring(3, 2) + E_resultdateto.Text.Trim().Substring(0, 2);
                sqlwhere = sqlwhere + "and ((p1avdt between " + resultdatefrom + " and " + resultdateto + ") or " +
                                      "(p1avdt between " + resultdatefrom + " and " + resultdateto + ")) ";
            }

            if (D_branch.Value.ToString().Trim() != "ALL")
            {
                sqlwhere = sqlwhere + "and p1brn = " + D_branch.Value + " ";
            }

            if (E_idno.Text.Trim() != "")
            {
                sqlwhere = sqlwhere + "and cg.IDCard = '" + E_idno.Text.Trim() + "' ";
            }

            if (E_appno.Text.Trim() != "")
            {
                sqlwhere = sqlwhere + "and p1apno = '" + E_appno.Text.Trim() + "' ";
            }

            //Check Vendor
            if (E_vendor.Text.Trim() != "")
            {
                sqlwhere = sqlwhere + "and p1vdid = '" + E_vendor.Text.Trim() + "' ";
            }

            ILDataCenter busobj = new ILDataCenter();
            DataCenter dataCenter = new DataCenter();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            busobj.UserInfomation = m_userInfo;
            DataSet DS = new DataSet();

            //        string SQL = "select digits(p1brn) as BRN, digits(p1apno) as APPL_NO, p1appt as APPL_TYPE, p1aprj as STATUS, w5csty AS CUST_TYPE, w5sbcd AS SUB_TYPE, " +
            //"substr(digits(p1vdid),1,2)||'-'||substr(digits(p1vdid),3,6)||'-'||substr(digits(p1vdid),9,3)||'-'||substr(digits(p1vdid),12,1) AS VENDOR, " +
            //"substr(digits(d1apdt),7,2)||'/'||substr(digits(d1apdt),5,2)||'/'||substr(digits(d1apdt),1,4) as FAX_DATE, " +
            //"substr(digits(d1fxtm),1,2)||':'||substr(digits(d1fxtm),3,2)||':'||substr(digits(d1fxtm),5,2) as FAX_TIME, " +
            //"p1kusr as KEY_USER, substr(digits(p1kdte),7,2)||'/'||substr(digits(p1kdte),5,2)||'/'||substr(digits(p1kdte),1,4) as KEY_DATE, " +
            //"substr(digits(p1ktim),1,2)||':'||substr(digits(p1ktim),3,2)||':'||substr(digits(p1ktim),5,2) as KEY_TIME, " +

            //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(p1kdte),1,4)||'-'||substr(digits(p1kdte),5,2)||'-'||substr(digits(p1kdte),7,2)||'-'||substr(digits(p1ktim),1,2)||'.'||substr(digits(p1ktim),3,2)||'.'||substr(digits(p1ktim),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(p1kdte),1,4)||'-'||substr(digits(p1kdte),5,2)||'-'||substr(digits(p1kdte),7,2)||'-'||substr(digits(p1ktim),1,2)||'.'||substr(digits(p1ktim),3,2)||'.'||substr(digits(p1ktim),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(p1kdte),1,4)||'-'||substr(digits(p1kdte),5,2)||'-'||substr(digits(p1kdte),7,2)||'-'||substr(digits(p1ktim),1,2)||'.'||substr(digits(p1ktim),3,2)||'.'||substr(digits(p1ktim),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) as Prepare_Accrue, " +

            //"substr(digits(w5cupd),7,2)||'/'||substr(digits(w5cupd),5,2)||'/'||substr(digits(w5cupd),1,4) as CUST_DATE, " +
            //"substr(digits(w5cupt),1,2)||':'||substr(digits(w5cupt),3,2)||':'||substr(digits(w5cupt),5,2) as CUST_TIME, " +

            //"w5ousr as TO_USER, " +
            //"case when w5fvto = '' then '' else " +
            //"substr(digits(w5oupd),7,2)||'/'||substr(digits(w5oupd),5,2)||'/'||substr(digits(w5oupd),1,4) end as TO_DATE, " +
            //"case when w5fvto = '' then '' else " +
            //"substr(digits(w5oupt),1,2)||':'||substr(digits(w5oupt),3,2)||':'||substr(digits(w5oupt),5,2) end as TO_TIME, " +
            //"case when w5fvto = '' then '' else " +
            //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(w5oupd),1,4)||'-'||substr(digits(w5oupd),5,2)||'-'||substr(digits(w5oupd),7,2)||'-'||substr(digits(w5oupt),1,2)||'.'||substr(digits(w5oupt),3,2)||'.'||substr(digits(w5oupt),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(w5oupd),1,4)||'-'||substr(digits(w5oupd),5,2)||'-'||substr(digits(w5oupd),7,2)||'-'||substr(digits(w5oupt),1,2)||'.'||substr(digits(w5oupt),3,2)||'.'||substr(digits(w5oupt),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(w5oupd),1,4)||'-'||substr(digits(w5oupd),5,2)||'-'||substr(digits(w5oupd),7,2)||'-'||substr(digits(w5oupt),1,2)||'.'||substr(digits(w5oupt),3,2)||'.'||substr(digits(w5oupt),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) end as TO_ACCRUE , " +

            //"w5husr as TH_USER, " +
            //"case when w5fvth = '' then '' else " +
            //"substr(digits(w5hupd),7,2)||'/'||substr(digits(w5hupd),5,2)||'/'||substr(digits(w5hupd),1,4) end as TH_DATE, " +
            //"case when w5fvth = '' then '' else " +
            //"substr(digits(w5hupt),1,2)||':'||substr(digits(w5hupt),3,2)||':'||substr(digits(w5hupt),5,2) end as TH_TIME, " +
            //"case when w5fvth = '' then '' else " +
            //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(w5hupd),1,4)||'-'||substr(digits(w5hupd),5,2)||'-'||substr(digits(w5hupd),7,2)||'-'||substr(digits(w5hupt),1,2)||'.'||substr(digits(w5hupt),3,2)||'.'||substr(digits(w5hupt),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(w5hupd),1,4)||'-'||substr(digits(w5hupd),5,2)||'-'||substr(digits(w5hupd),7,2)||'-'||substr(digits(w5hupt),1,2)||'.'||substr(digits(w5hupt),3,2)||'.'||substr(digits(w5hupt),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(w5hupd),1,4)||'-'||substr(digits(w5hupd),5,2)||'-'||substr(digits(w5hupd),7,2)||'-'||substr(digits(w5hupt),1,2)||'.'||substr(digits(w5hupt),3,2)||'.'||substr(digits(w5hupt),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) end as TH_ACCRUE, " +

            //"w5musr as TM_USER, " +
            //"case when w5fvtm = '' then '' else " +
            //"substr(digits(w5mupd),7,2)||'/'||substr(digits(w5mupd),5,2)||'/'||substr(digits(w5mupd),1,4) end as TM_DATE, " +
            //"case when w5fvtm = '' then '' else " +
            //"substr(digits(w5mupt),1,2)||':'||substr(digits(w5mupt),3,2)||':'||substr(digits(w5mupt),5,2) end as TM_TIME, " +
            //"case when w5fvtm = '' then '' else " +
            //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(w5mupd),1,4)||'-'||substr(digits(w5mupd),5,2)||'-'||substr(digits(w5mupd),7,2)||'-'||substr(digits(w5mupt),1,2)||'.'||substr(digits(w5mupt),3,2)||'.'||substr(digits(w5mupt),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(w5mupd),1,4)||'-'||substr(digits(w5mupd),5,2)||'-'||substr(digits(w5mupd),7,2)||'-'||substr(digits(w5mupt),1,2)||'.'||substr(digits(w5mupt),3,2)||'.'||substr(digits(w5mupt),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(w5mupd),1,4)||'-'||substr(digits(w5mupd),5,2)||'-'||substr(digits(w5mupd),7,2)||'-'||substr(digits(w5mupt),1,2)||'.'||substr(digits(w5mupt),3,2)||'.'||substr(digits(w5mupt),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) end as TM_ACCRUE, " +

            //"w5eusr as TE_USER, " +
            //"case when w5eusr = '' then '' else " +
            //"substr(digits(w5eupd),7,2)||'/'||substr(digits(w5eupd),5,2)||'/'||substr(digits(w5eupd),1,4) end as TE_DATE, " +
            //"case when w5eusr = '' then '' else " +
            //"substr(digits(w5eupt),1,2)||':'||substr(digits(w5eupt),3,2)||':'||substr(digits(w5eupt),5,2) end as TE_TIME, " +
            //"case when w5eusr = '' then '' else " +
            //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(w5eupd),1,4)||'-'||substr(digits(w5eupd),5,2)||'-'||substr(digits(w5eupd),7,2)||'-'||substr(digits(w5eupt),1,2)||'.'||substr(digits(w5eupt),3,2)||'.'||substr(digits(w5eupt),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(w5eupd),1,4)||'-'||substr(digits(w5eupd),5,2)||'-'||substr(digits(w5eupd),7,2)||'-'||substr(digits(w5eupt),1,2)||'.'||substr(digits(w5eupt),3,2)||'.'||substr(digits(w5eupt),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(w5eupd),1,4)||'-'||substr(digits(w5eupd),5,2)||'-'||substr(digits(w5eupd),7,2)||'-'||substr(digits(w5eupt),1,2)||'.'||substr(digits(w5eupt),3,2)||'.'||substr(digits(w5eupt),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) end as TE_ACCRUE, " +

            //"case when w5vrto='O' then " +
            //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(w5oupd),1,4)||'-'||substr(digits(w5oupd),5,2)||'-'||substr(digits(w5oupd),7,2)||'-'||substr(digits(w5oupt),1,2)||'.'||substr(digits(w5oupt),3,2)||'.'||substr(digits(w5oupt),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(w5oupd),1,4)||'-'||substr(digits(w5oupd),5,2)||'-'||substr(digits(w5oupd),7,2)||'-'||substr(digits(w5oupt),1,2)||'.'||substr(digits(w5oupt),3,2)||'.'||substr(digits(w5oupt),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(w5oupd),1,4)||'-'||substr(digits(w5oupd),5,2)||'-'||substr(digits(w5oupd),7,2)||'-'||substr(digits(w5oupt),1,2)||'.'||substr(digits(w5oupt),3,2)||'.'||substr(digits(w5oupt),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) " +
            //"when w5vrto='H' then " +
            //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(w5hupd),1,4)||'-'||substr(digits(w5hupd),5,2)||'-'||substr(digits(w5hupd),7,2)||'-'||substr(digits(w5hupt),1,2)||'.'||substr(digits(w5hupt),3,2)||'.'||substr(digits(w5hupt),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(w5hupd),1,4)||'-'||substr(digits(w5hupd),5,2)||'-'||substr(digits(w5hupd),7,2)||'-'||substr(digits(w5hupt),1,2)||'.'||substr(digits(w5hupt),3,2)||'.'||substr(digits(w5hupt),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(w5hupd),1,4)||'-'||substr(digits(w5hupd),5,2)||'-'||substr(digits(w5hupd),7,2)||'-'||substr(digits(w5hupt),1,2)||'.'||substr(digits(w5hupt),3,2)||'.'||substr(digits(w5hupt),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) " +
            //"when w5vrto='M' then " +
            //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(w5mupd),1,4)||'-'||substr(digits(w5mupd),5,2)||'-'||substr(digits(w5mupd),7,2)||'-'||substr(digits(w5mupt),1,2)||'.'||substr(digits(w5mupt),3,2)||'.'||substr(digits(w5mupt),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(w5mupd),1,4)||'-'||substr(digits(w5mupd),5,2)||'-'||substr(digits(w5mupd),7,2)||'-'||substr(digits(w5mupt),1,2)||'.'||substr(digits(w5mupt),3,2)||'.'||substr(digits(w5mupt),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(w5mupd),1,4)||'-'||substr(digits(w5mupd),5,2)||'-'||substr(digits(w5mupd),7,2)||'-'||substr(digits(w5mupt),1,2)||'.'||substr(digits(w5mupt),3,2)||'.'||substr(digits(w5mupt),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) " +
            //"when w5vrto='E' then " +
            //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(w5eupd),1,4)||'-'||substr(digits(w5eupd),5,2)||'-'||substr(digits(w5eupd),7,2)||'-'||substr(digits(w5eupt),1,2)||'.'||substr(digits(w5eupt),3,2)||'.'||substr(digits(w5eupt),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(w5eupd),1,4)||'-'||substr(digits(w5eupd),5,2)||'-'||substr(digits(w5eupd),7,2)||'-'||substr(digits(w5eupt),1,2)||'.'||substr(digits(w5eupt),3,2)||'.'||substr(digits(w5eupt),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(w5eupd),1,4)||'-'||substr(digits(w5eupd),5,2)||'-'||substr(digits(w5eupd),7,2)||'-'||substr(digits(w5eupt),1,2)||'.'||substr(digits(w5eupt),3,2)||'.'||substr(digits(w5eupt),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) " +
            //"else '' end as TOTAL_VERIFY, " +

            //"case when (trim(substr(m13sno,1,6)) = '') then '' else m13cru end as INT_USER, " +
            //"case when (trim(substr(m13sno,1,6)) = '') then '' else " +
            //"substr(digits(m13cud),7,2)||'/'||substr(digits(m13cud),5,2)||'/'||substr(digits(m13cud),1,4) end as INT_DATE, " +
            //"case when (trim(substr(m13sno,1,6)) = '') then '' else " +
            //"substr(substr(m13sno,1,6),1,2)||':'||substr(substr(m13sno,1,6),3,2)||':'||substr(substr(m13sno,1,6),5,2) end as INT_TIME, " +
            //"case when m13cru = '' or substr(m13sno,1,6) = '' then '' else " +
            //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(m13cud),1,4)||'-'||substr(digits(m13cud),5,2)||'-'||substr(digits(m13cud),7,2)||'-'||substr(substr(m13sno,1,6),1,2)||'.'||substr(substr(m13sno,1,6),3,2)||'.'||substr(substr(m13sno,1,6),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(m13cud),1,4)||'-'||substr(digits(m13cud),5,2)||'-'||substr(digits(m13cud),7,2)||'-'||substr(substr(m13sno,1,6),1,2)||'.'||substr(substr(m13sno,1,6),3,2)||'.'||substr(substr(m13sno,1,6),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(m13cud),1,4)||'-'||substr(digits(m13cud),5,2)||'-'||substr(digits(m13cud),7,2)||'-'||substr(substr(m13sno,1,6),1,2)||'.'||substr(substr(m13sno,1,6),3,2)||'.'||substr(substr(m13sno,1,6),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) end as INT_JUDG_ACCRUE, " +

            //"m13aus as KES_USER, " +
            //"case when m13aus = '' then '' else " +
            //"substr(digits(m13aud),7,2)||'/'||substr(digits(m13aud),5,2)||'/'||substr(digits(m13aud),1,4) end as KES_DATE, " +
            //"case when m13aus = '' then '' else " +
            //"substr(substr(m13sno,7,6),1,2)||':'||substr(substr(m13sno,7,6),3,2)||':'||substr(substr(m13sno,7,6),5,2) end as KES_TIME, " +
            //"case when m13aus = '' or substr(m13sno,7,6) = '' then '' else " +
            //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(m13aud),1,4)||'-'||substr(digits(m13aud),5,2)||'-'||substr(digits(m13aud),7,2)||'-'||substr(substr(m13sno,7,6),1,2)||'.'||substr(substr(m13sno,7,6),3,2)||'.'||substr(substr(m13sno,7,6),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(m13aud),1,4)||'-'||substr(digits(m13aud),5,2)||'-'||substr(digits(m13aud),7,2)||'-'||substr(substr(m13sno,7,6),1,2)||'.'||substr(substr(m13sno,7,6),3,2)||'.'||substr(substr(m13sno,7,6),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(m13aud),1,4)||'-'||substr(digits(m13aud),5,2)||'-'||substr(digits(m13aud),7,2)||'-'||substr(substr(m13sno,7,6),1,2)||'.'||substr(substr(m13sno,7,6),3,2)||'.'||substr(substr(m13sno,7,6),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) end as KES_JUDG_ACCRUE, " +

            //"case when p1aprj='AP' then p1crcd when p1aprj in('RJ') then p1auth " +
            //"when (p1aprj in('CN')) and (substr(p1fill,25,1) = '3') then p1auth else '' end as RESULT_USER, " +
            //"case when p1aprj='AP' then substr(digits(p1avdt),7,2)||'/'||substr(digits(p1avdt),5,2)||'/'||substr(digits(p1avdt),1,4) " +
            //"when p1aprj in('RJ','CN') then substr(digits(p1stdt),7,2)||'/'||substr(digits(p1stdt),5,2)||'/'||substr(digits(p1stdt),1,4) else '' end as RESULT_DATE, " +
            //"case when p1aprj='AP' then substr(digits(p1sttm),1,2)||':'||substr(digits(p1sttm),3,2)||':'||substr(digits(p1sttm),5,2) " +
            //"when p1aprj in('RJ','CN') then substr(digits(p1sttm),1,2)||':'||substr(digits(p1sttm),3,2)||':'||substr(digits(p1sttm),5,2) else '' end as RESULT_TIME, " +

            //"case when p1aprj='AP' and p1avtm > 0 then " +
            //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(p1avdt),1,4)||'-'||substr(digits(p1avdt),5,2)||'-'||substr(digits(p1avdt),7,2)||'-'||substr(digits(p1sttm),1,2)||'.'||substr(digits(p1sttm),3,2)||'.'||substr(digits(p1sttm),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(p1avdt),1,4)||'-'||substr(digits(p1avdt),5,2)||'-'||substr(digits(p1avdt),7,2)||'-'||substr(digits(p1sttm),1,2)||'.'||substr(digits(p1sttm),3,2)||'.'||substr(digits(p1sttm),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(p1avdt),1,4)||'-'||substr(digits(p1avdt),5,2)||'-'||substr(digits(p1avdt),7,2)||'-'||substr(digits(p1sttm),1,2)||'.'||substr(digits(p1sttm),3,2)||'.'||substr(digits(p1sttm),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) " +

            //"when p1aprj in('RJ','CN') and p1sttm > 0 then " +
            //"RIGHT('00'||trim(char(timestampdiff(8,char(timestamp(substr(digits(p1stdt),1,4)||'-'||substr(digits(p1stdt),5,2)||'-'||substr(digits(p1stdt),7,2)||'-'||substr(digits(p1sttm),1,2)||'.'||substr(digits(p1sttm),3,2)||'.'||substr(digits(p1sttm),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(4,char(timestamp(substr(digits(p1stdt),1,4)||'-'||substr(digits(p1stdt),5,2)||'-'||substr(digits(p1stdt),7,2)||'-'||substr(digits(p1sttm),1,2)||'.'||substr(digits(p1sttm),3,2)||'.'||substr(digits(p1sttm),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) ||':'|| " +
            //"RIGHT('00'||trim(char(mod(timestampdiff(2,char(timestamp(substr(digits(p1stdt),1,4)||'-'||substr(digits(p1stdt),5,2)||'-'||substr(digits(p1stdt),7,2)||'-'||substr(digits(p1sttm),1,2)||'.'||substr(digits(p1sttm),3,2)||'.'||substr(digits(p1sttm),5,2)) - " +
            //"timestamp(substr(digits(d1apdt),1,4)||'-'||substr(digits(d1apdt),5,2)||'-'||substr(digits(d1apdt),7,2)||'-'||substr(digits(d1fxtm),1,2)||'.'||substr(digits(d1fxtm),3,2)||'.'||substr(digits(d1fxtm),5,2)))),60))),2) " +
            //"else '' end as RESULT_ACCRUE, '' as Pending " +

            //            "from ilms01 " +
            //            "left join ilwk05 on(p1brn=w5brn and p1apno=w5apno) " +
            //            "left join ilmd01 on(p1brn=d1abrn and substr(digits(p1apno),1,11)=d1srno) " +
            //            "left join csms13 on(m13app='IL' and p1brn=m13brn and p1apno=m13apn) " +
            //            "left join csms00 on(p1csno = m00csn) " +
            //            "" + sqlwhere + " ";
            string SQL = $@"SELECT RIGHT('00'+CAST(p1brn AS VARCHAR(3)),3) as BRN, RIGHT('00'+CAST(p1apno AS VARCHAR(11)),11) as APPL_NO, p1appt as APPL_TYPE, p1aprj as STATUS, w5csty AS CUST_TYPE, w5sbcd AS SUB_TYPE,
                            CASE WHEN p1vdid IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('00'+CAST(p1vdid AS VARCHAR(12)),12),1,2)+'-'+SUBSTRING(RIGHT('00'+CAST(p1vdid AS VARCHAR(12)),12),3,6)+'-'+SUBSTRING(RIGHT('00'+CAST(p1vdid AS VARCHAR(12)),12),9,3)+'-'+SUBSTRING(RIGHT('00'+CAST(p1vdid AS VARCHAR(12)),12),12,1)
	                            ELSE NULL 
                            END AS VENDOR,
                            CASE WHEN d1apdt IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('00000000'+CAST(d1apdt AS VARCHAR(8)),8),7,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(d1apdt AS VARCHAR(8)),8),5,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(d1apdt AS VARCHAR(8)),8),1,4)
	                            ELSE NULL 
                            END AS FAX_DATE,
                            CASE WHEN d1fxtm IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('000000'+CAST(d1fxtm AS NVARCHAR(6)),6),1,2)+':'+SUBSTRING(RIGHT('000000'+CAST(d1fxtm AS NVARCHAR(6)),6),3,2)+':'+SUBSTRING(RIGHT('000000'+CAST(d1fxtm AS NVARCHAR(6)),6),5,2)
	                            ELSE NULL 
                            END AS FAX_TIME,
                            p1kusr as KEY_USER,
                            CASE WHEN p1kdte IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('00000000'+CAST(p1kdte AS VARCHAR(8)),8),7,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(p1kdte AS VARCHAR(8)),8),5,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(p1kdte AS VARCHAR(8)),8),1,4)
	                            ELSE NULL 
                            END AS KEY_DATE,
                            CASE WHEN p1ktim IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('000000'+CAST(p1ktim AS NVARCHAR(6)),6),1,2)+':'+SUBSTRING(RIGHT('000000'+CAST(p1ktim AS NVARCHAR(6)),6),3,2)+':'+SUBSTRING(RIGHT('000000'+CAST(p1ktim AS NVARCHAR(6)),6),5,2)
	                            ELSE NULL 
                            END AS KEY_TIME,
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(p1kdte AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, p1ktim) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, p1ktim) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, p1ktim) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(p1kdte AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, p1ktim) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, p1ktim) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, p1ktim) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(p1kdte AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, p1ktim) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, p1ktim) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, p1ktim) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2) AS Prepare_Accrue,
                            CASE WHEN w5cupd IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('00000000'+CAST(w5cupd AS VARCHAR(8)),8),7,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(w5cupd AS VARCHAR(8)),8),5,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(w5cupd AS VARCHAR(8)),8),1,4)
	                            ELSE NULL 
                            END AS CUST_DATE,
                            CASE WHEN w5cupt IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('000000'+CAST(w5cupt AS NVARCHAR(6)),6),1,2)+':'+SUBSTRING(RIGHT('000000'+CAST(w5cupt AS NVARCHAR(6)),6),3,2)+':'+SUBSTRING(RIGHT('000000'+CAST(w5cupt AS NVARCHAR(6)),6),5,2)
	                            ELSE NULL 
                            END AS CUST_TIME,
                            w5ousr as TO_USER,
                            CASE WHEN w5fvto IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('00000000'+CAST(w5oupd AS VARCHAR(8)),8),7,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(w5oupd AS VARCHAR(8)),8),5,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(w5oupd AS VARCHAR(8)),8),1,4)
	                            ELSE '' 
                            END AS TO_DATE,
                            CASE WHEN w5fvto IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('000000'+CAST(w5oupt AS NVARCHAR(6)),6),1,2)+':'+SUBSTRING(RIGHT('000000'+CAST(w5oupt AS NVARCHAR(6)),6),3,2)+':'+SUBSTRING(RIGHT('000000'+CAST(w5oupt AS NVARCHAR(6)),6),5,2)
	                            ELSE '' 
                            END AS TO_TIME,
                            CASE WHEN w5fvto IS NOT NULL THEN
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5oupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5oupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5oupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5oupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5oupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5oupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5oupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5oupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5oupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5oupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5oupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5oupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2) 
	                            ELSE '' END AS TO_ACCRUE,
                            w5husr as TH_USER,
                            CASE WHEN w5fvth IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('00000000'+CAST(w5hupd AS VARCHAR(8)),8),7,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(w5hupd AS VARCHAR(8)),8),5,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(w5hupd AS VARCHAR(8)),8),1,4)
	                            ELSE '' 
                            END AS TH_DATE,
                            CASE WHEN w5fvth IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('000000'+CAST(w5hupt AS NVARCHAR(6)),6),1,2)+':'+SUBSTRING(RIGHT('000000'+CAST(w5hupt AS NVARCHAR(6)),6),3,2)+':'+SUBSTRING(RIGHT('000000'+CAST(w5hupt AS NVARCHAR(6)),6),5,2)
	                            ELSE '' 
                            END AS TH_TIME,
                            CASE WHEN w5fvth IS NOT NULL THEN
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5hupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5hupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5hupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5hupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5hupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5hupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5hupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5hupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5hupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5hupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5hupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5hupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2) 
	                            ELSE '' END AS TH_ACCRUE,
                            w5musr as TM_USER,
                            CASE WHEN w5fvtm IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('00000000'+CAST(w5mupd AS VARCHAR(8)),8),7,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(w5mupd AS VARCHAR(8)),8),5,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(w5mupd AS VARCHAR(8)),8),1,4)
	                            ELSE '' 
                            END AS TM_DATE,
                            CASE WHEN w5fvtm IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('000000'+CAST(w5mupt AS NVARCHAR(6)),6),1,2)+':'+SUBSTRING(RIGHT('000000'+CAST(w5mupt AS NVARCHAR(6)),6),3,2)+':'+SUBSTRING(RIGHT('000000'+CAST(w5mupt AS NVARCHAR(6)),6),5,2)
	                            ELSE '' 
                            END AS TM_TIME,
                            CASE WHEN w5fvtm IS NOT NULL THEN
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5mupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5mupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5mupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5mupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5mupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5mupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5mupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5mupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5mupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5mupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5mupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5mupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2) 
	                            ELSE '' END AS TM_ACCRUE,
                            w5eusr as TE_USER,
                            CASE WHEN w5eusr IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('00000000'+CAST(w5eupd AS VARCHAR(8)),8),7,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(w5eupd AS VARCHAR(8)),8),5,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(w5eupd AS VARCHAR(8)),8),1,4)
	                            ELSE '' 
                            END AS TE_DATE,
                            CASE WHEN w5eusr IS NOT NULL 
	                            THEN SUBSTRING(RIGHT('000000'+CAST(w5eupt AS NVARCHAR(6)),6),1,2)+':'+SUBSTRING(RIGHT('000000'+CAST(w5eupt AS NVARCHAR(6)),6),3,2)+':'+SUBSTRING(RIGHT('000000'+CAST(w5eupt AS NVARCHAR(6)),6),5,2)
	                            ELSE '' 
                            END AS TE_TIME,
                            CASE WHEN w5eusr IS NOT NULL THEN
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5eupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5eupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5eupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5eupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5eupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5eupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5eupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5eupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5eupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5eupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5eupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5eupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2) 
	                            ELSE '' END AS TE_ACCRUE,
                            CASE WHEN w5vrto = 'O' THEN
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5oupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5oupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5oupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5oupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5oupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5oupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5oupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5oupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5oupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5oupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5oupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5oupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2) 
                            WHEN w5vrto = 'H' THEN
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5hupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5hupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5hupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5hupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5hupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5hupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5hupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5hupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5hupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5hupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5hupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5hupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2) 
                            WHEN w5vrto = 'M' THEN
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5mupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5mupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5mupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5mupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5mupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5mupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5mupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5mupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5mupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5mupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5mupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5mupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2) 
                            WHEN w5vrto = 'E' THEN
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5eupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5eupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5eupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5eupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5eupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5eupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5eupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5eupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(w5eupd AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, w5eupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, w5eupt) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, w5eupt) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2) 
                            ELSE '' END AS TOTAL_VERIFY,
                            CASE WHEN TRIM(SUBSTRING(m13sno,1,6)) = '' THEN '' ELSE m13cru END AS INT_USER, 
                            CASE WHEN TRIM(SUBSTRING(m13sno,1,6)) = '' THEN '' 
                            ELSE SUBSTRING(RIGHT('00000000'+CAST(m13cud AS VARCHAR(8)),8),7,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(m13cud AS VARCHAR(8)),8),5,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(m13cud AS VARCHAR(8)),8),1,4) 
                            END AS INT_DATE,
                            CASE WHEN TRIM(SUBSTRING(m13sno,1,6)) = '' THEN '' 
                            ELSE SUBSTRING(SUBSTRING(m13sno,1,6),1,2)+':'+SUBSTRING(SUBSTRING(m13sno,1,6),3,2)+':'+SUBSTRING(SUBSTRING(m13sno,1,6),5,2)
                            END AS INT_TIME ,
                            CASE WHEN m13cru = '' OR TRIM(SUBSTRING(m13sno,1,6)) = ''  THEN ''
                            ELSE 
	                            RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(m13cud AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, CAST(SUBSTRING(m13sno,1,6) AS numeric)) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, CAST(SUBSTRING(m13sno,1,6) AS numeric)) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, CAST(SUBSTRING(m13sno,1,6) AS numeric)) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(m13cud AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, CAST(SUBSTRING(m13sno,1,6) AS numeric)) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, CAST(SUBSTRING(m13sno,1,6) AS numeric)) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, CAST(SUBSTRING(m13sno,1,6) AS numeric)) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(m13cud AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, CAST(SUBSTRING(m13sno,1,6) AS numeric)) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, CAST(SUBSTRING(m13sno,1,6) AS numeric)) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, CAST(SUBSTRING(m13sno,1,6) AS numeric)) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2) END AS INT_JUDG_ACCRUE,
                            m13aus as KES_USER,
                            CASE WHEN m13aus = '' THEN '' 
                            ELSE SUBSTRING(RIGHT('00000000'+CAST(m13aud AS VARCHAR(8)),8),7,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(m13aud AS VARCHAR(8)),8),5,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(m13aud AS VARCHAR(8)),8),1,4) 
                            END AS KES_DATE,
                            CASE WHEN m13aus = '' THEN ''
                            ELSE SUBSTRING(REPLACE(SUBSTRING(m13sno,7,6),'-','0'),1,2)+':'+SUBSTRING(REPLACE(SUBSTRING(m13sno,7,6),'-','0'),3,2)+':'+SUBSTRING(REPLACE(SUBSTRING(m13sno,7,6),'-','0'),5,2)
                            END AS KES_TIME,
                            CASE WHEN m13aus = '' OR SUBSTRING(m13sno,7,6) = '' THEN '' ELSE 
                            RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(m13aud AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, CAST(REPLACE(SUBSTRING(m13sno,7,6),'-','0') AS numeric)) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, CAST(REPLACE(SUBSTRING(m13sno,7,6),'-','0') AS numeric)) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, CAST(REPLACE(SUBSTRING(m13sno,7,6),'-','0') AS numeric)) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(m13aud AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, CAST(REPLACE(SUBSTRING(m13sno,7,6),'-','0') AS numeric)) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, CAST(REPLACE(SUBSTRING(m13sno,7,6),'-','0') AS numeric)) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, CAST(REPLACE(SUBSTRING(m13sno,7,6),'-','0') AS numeric)) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(m13aud AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, CAST(REPLACE(SUBSTRING(m13sno,7,6),'-','0') AS numeric)) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, CAST(REPLACE(SUBSTRING(m13sno,7,6),'-','0') AS numeric)) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, CAST(REPLACE(SUBSTRING(m13sno,7,6),'-','0') AS numeric)) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2) END AS KES_JUDG_ACCRUE,
                            CASE WHEN p1aprj='AP' THEN p1crcd WHEN p1aprj in('RJ') THEN p1auth 
                            WHEN (p1aprj in('CN')) and (SUBSTRING(p1fill,25,1) = '3') THEN p1auth ELSE '' END AS RESULT_USER,
                            CASE WHEN p1aprj='AP' THEN  SUBSTRING(RIGHT('00000000'+CAST(p1avdt AS NVARCHAR(8)),8),7,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(p1avdt AS NVARCHAR(8)),8),5,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(p1avdt AS NVARCHAR(8)),8),1,4) 
                            WHEN p1aprj in('RJ','CN') THEN SUBSTRING(RIGHT('00000000'+CAST(p1stdt AS NVARCHAR(8)),8),7,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(p1stdt AS NVARCHAR(8)),8),5,2)+'/'+SUBSTRING(RIGHT('00000000'+CAST(p1stdt AS NVARCHAR(8)),8),1,4)  ELSE '' END AS RESULT_DATE,
                            CASE WHEN p1aprj='AP' THEN  SUBSTRING(RIGHT('000000'+CAST(p1sttm AS NVARCHAR(6)),6),1,2)+':'+SUBSTRING(RIGHT('000000'+CAST(p1sttm AS NVARCHAR(6)),6),3,2)+':'+SUBSTRING(RIGHT('000000'+CAST(p1sttm AS NVARCHAR(6)),6),5,2)
                            WHEN p1aprj in('RJ','CN') THEN SUBSTRING(RIGHT('000000'+CAST(p1sttm AS NVARCHAR(6)),6),1,2)+':'+SUBSTRING(RIGHT('000000'+CAST(p1sttm AS NVARCHAR(6)),6),3,2)+':'+SUBSTRING(RIGHT('000000'+CAST(p1sttm AS NVARCHAR(6)),6),5,2)  ELSE '' END AS RESULT_TIME,
                            CASE WHEN p1aprj='AP' and p1avtm > 0 THEN 
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(p1avdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, p1sttm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, p1sttm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, p1sttm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(p1avdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, p1sttm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, p1sttm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, p1sttm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(p1avdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, p1sttm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, p1sttm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, p1sttm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2) 
                            WHEN p1aprj in('RJ','CN') and p1sttm > 0 THEN
                            RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(p1stdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, p1sttm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, p1sttm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, p1sttm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 86400 / 3600 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(p1stdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, p1sttm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, p1sttm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, p1sttm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 3600 / 60 AS VARCHAR(2)
                                ), 2) + ':' +
                                RIGHT('00' + CAST(
                                    DATEDIFF(
                                        SECOND, 
                                        TRY_CAST(
                                            CAST(p1stdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, p1sttm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, p1sttm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, p1sttm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        ),
                                        TRY_CAST(
                                            CAST(d1apdt AS VARCHAR(8)) + ' ' + 
                                            RIGHT('00' + CAST(DATEPART(HOUR, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(MINUTE, d1fxtm) AS VARCHAR(2)), 2) + ':' +
                                            RIGHT('00' + CAST(DATEPART(SECOND, d1fxtm) AS VARCHAR(2)), 2)
                                            AS DATETIME
                                        )
                                    ) % 60 AS VARCHAR(2)
                                ), 2)
                            ELSE '' END AS RESULT_ACCRUE, '' AS Pending 
                            FROM 
                                AS400DB01.ILOD0001.ilms01 WITH (NOLOCK)
                            LEFT JOIN 
                                AS400DB01.ILOD0001.ilwk05 WITH (NOLOCK) ON p1brn = w5brn AND p1apno = w5apno
                            LEFT JOIN 
                                AS400DB01.ILOD0001.ilmd01 WITH (NOLOCK) ON p1brn = d1abrn AND SUBSTRING(RIGHT('00'+CAST(p1apno AS VARCHAR(11)),11), 1, 11) = d1srno
                            LEFT JOIN 
                                AS400DB01.CSOD0001.csms13 WITH (NOLOCK) ON m13app = 'IL' AND p1brn = m13brn AND p1apno = m13apn
                            LEFT JOIN 
                                CustomerDB01.CustomerInfo.CustomerGeneral cg WITH (NOLOCK) ON p1csno = cg.CISNumber
                            {sqlwhere} ";                 

            DS = dataCenter.GetDataset<DataTable>(SQL, CommandType.Text).Result.data;

            string ExportExcel = "PDF";
            if (C_excel.Checked == true)
            {
                ExportExcel = "EXCEL";
            }

            Session["Type"] = "DETAIL";
            DataTable dt = DS.Tables[0];
            Session["dtPreview"] = dt;
            Session["ds_Report"] = DS;

            dataCenter.CloseConnectSQL();

            ArrayList aryParm = new ArrayList();
            aryParm.Add(E_datefrom.Text.Trim());
            aryParm.Add(E_dateto.Text.Trim());
            aryParm.Add(m_userInfo.Username.ToUpper().Trim());
            aryParm.Add(DateTime.Now.ToString());
            aryParm.Add(ExportExcel);
            Session["AryParm"] = aryParm;
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.Append(@"<script language='javascript'>");
            sb.Append(@"window.open('Preview.aspx', 'home', 'width=600,height=500,toolbar=1,location=1,directories=1,status=1,menuBar=1,scrollBars=1,resizable=1,left=50,top=20');");
            sb.Append(@"</script>");
            ScriptManager.RegisterStartupScript(this, this.GetType(), "ajax", sb.ToString(), false);

        }
    }
}