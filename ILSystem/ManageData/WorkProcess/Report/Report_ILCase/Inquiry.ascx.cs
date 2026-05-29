using DevExpress.Web.ASPxEditors;
using EB_Service.DAL;
using ILSystem.App_Code.Commons;
using ILSystem.App_Code.BLL.DataCenter;
using Newtonsoft.Json;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ILSystem.App_Code.Model.AS400DB01.AS400DB01Model;

namespace ILSystem.ManageData.WorkProcess.Report.Report_ILCase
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
            //DS = busobj.RetriveAsDataSet("select t1brn, t1bnme from AS400DB01.ILOD0001.ILTB01 WITH (NOLOCK) order by t1brn ");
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

            E_datefrom.Text = m_UpdDate.ToString().Substring(6, 2) + "/" + m_UpdDate.ToString().Substring(4, 2) + "/" + m_UpdDate.ToString().Substring(0, 4);
            E_dateto.Text = m_UpdDate.ToString().Substring(6, 2) + "/" + m_UpdDate.ToString().Substring(4, 2) + "/" + m_UpdDate.ToString().Substring(0, 4);
        }

        protected void B_confirm_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            string sqlwhere = "", G_sql = "";

            string[] formats = { "dd/MM/yyyy", "d/M/yyyy", "dd/M/yyyy", "d/MM/yyyy" };
            DateTime expectedDate;
            if ((E_datefrom.Text.Trim() == "") & (E_dateto.Text.Trim() == ""))
            {
                lblMsg.Text = "Please entry Appl Date before search data.";
                return;
            }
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
                sqlwhere = sqlwhere + "where p1apdt between " + datefrom + " and " + dateto + " ";
            }

            if (D_branch.Value.ToString().Trim() != "ALL")
            {
                sqlwhere = sqlwhere + "and p1brn = " + D_branch.Value + " ";
            }
            if (D_apptype.Value.ToString().Trim() != "")
            {
                if (D_apptype.Value.ToString().Trim() == "01")
                {
                    sqlwhere = sqlwhere + "and p1appt = '" + D_apptype.Value + "' and SUBSTRING(p1fill,25,1) in ('1','2','3','4','5') ";
                }
                if (D_apptype.Value.ToString().Trim() == "02")
                {
                    sqlwhere = sqlwhere + "and p1appt = '" + D_apptype.Value + "' and p1kusr <> 'EDC' ";
                }
                if (D_apptype.Value.ToString().Trim() == "EDC")
                {
                    sqlwhere = sqlwhere + "and p1kusr = 'EDC' ";
                }
            }
            if (E_vendor.Text.Trim() != "")
            {
                sqlwhere = sqlwhere + "and p1vdid = " + E_vendor.Text.Trim() + " ";
            }
            if (D_status.Value.ToString().Trim() != "")
            {
                if ((D_status.Value == "PD11") || (D_status.Value == "PD08") || (D_status.Value == "PD19"))
                {
                    sqlwhere = sqlwhere + "and p1resn = '" + D_status.Value + "' ";
                }
                if (D_status.Value == "STEP1")
                {
                    sqlwhere = sqlwhere + "and SUBSTRING(p1fill,25,1) in ('1') and p1aprj = 'MI' ";
                }
                if (D_status.Value == "INTERVIEW")
                {
                    sqlwhere = sqlwhere + "and SUBSTRING(p1fill,25,1) in ('2','4') and p1aprj in ('MI','PD') ";
                }
                if (D_status.Value == "INTERVIEWPD")
                {
                    sqlwhere = sqlwhere + "and p1aprj = 'PD' ";
                }
                if (D_status.Value == "KESSAI")
                {
                    sqlwhere = sqlwhere + "and SUBSTRING(p1fill,25,1) in ('3') and p1aprj = 'MI' ";
                }
                if ((D_status.Value == "AP") || (D_status.Value == "RJ") || (D_status.Value == "CN"))
                {
                    sqlwhere = sqlwhere + "and p1aprj = '" + D_status.Value + "' ";
                }
            }

            if (E_idno.Text.Trim() != "")
            {
                sqlwhere = sqlwhere + "and IDCard = '" + E_idno.Text.Trim() + "' ";
            }

            if (E_interview.Text.Trim() != "")
            {
                sqlwhere = sqlwhere + "and m13cru = '" + E_interview.Text.Trim().ToUpper() + "' ";
            }
            if (E_kessai.Text.Trim() != "")
            {
                sqlwhere = sqlwhere + "and m13aus = '" + E_kessai.Text.Trim().ToUpper() + "' ";
            }

            ILDataCenter busobj = new ILDataCenter();
            ILDataCenterMssql dataCenterMssql = new ILDataCenterMssql();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            busobj.UserInfomation = m_userInfo;
            DataSet DSReport = new DataSet();


            

            G_sql = $@"SELECT CISNumber,
                   CASE 
                       WHEN p1kusr = 'EDC' AND p1appt = '02' THEN p1appt + 'EDC' 
                       ELSE p1appt 
                   END AS Type,
                      SUBSTRING(CAST(p1apdt AS varchar),7,2) + '/' + SUBSTRING(CAST(p1apdt AS varchar),5,2) + '/'+ SUBSTRING(CAST(p1apdt AS varchar),1,4) AS App_Date,
                      CASE WHEN p1avdt > 0 THEN SUBSTRING(CAST(p1avdt AS varchar),7,2) + '/' + SUBSTRING(CAST(p1avdt AS varchar),5,2) + '/' + SUBSTRING(CAST(p1avdt AS varchar),1,4) ELSE '' END AS Approve_Date,
                   CASE 
                       WHEN p1cont > 0 THEN RIGHT('00' + CAST(p1cont AS varchar), 16) 
                       ELSE '' 
                   END AS Contract,
                   CASE 
                       WHEN p1vdid > 0 THEN RIGHT('00' + CAST(P1VDID AS varchar), 12) 
                       ELSE '' 
                   END AS Vendor,
                   p1pram AS Loan_Amt,
                   p1down AS Down,
                   p1coam AS Cont_Amt,
                   p1auth,
                   (SELECT  DISTINCT top 1 USFNME 
                    FROM [AS400DB01].[SYOD0000].[SYFUSDES] WITH (NOLOCK)
                    WHERE USEMID = p1kusr AND USEMID <> '' AND USEMID IS NOT NULL) AS Key_in,
                   CASE 
                       WHEN p1appt = '01' THEN 
                           ISNULL((SELECT DISTINCT  top 1 USFNME 
                                   FROM [AS400DB01].[SYOD0000].[SYFUSDES] WITH (NOLOCK)
                                   WHERE USEMID = m13cru AND USEMID != '' AND USEMID IS NOT NULL), '') 
                       ELSE '' 
                   END AS Int_Judg,
                   CASE 
                       WHEN p1appt = '01' THEN 
                           ISNULL((SELECT DISTINCT  top 1 USFNME 
                                   FROM [AS400DB01].[SYOD0000].[SYFUSDES] WITH (NOLOCK)
                                   WHERE USEMID = m13aus AND USEMID != '' AND USEMID IS NOT NULL), '') 
                       ELSE '' 
                   END AS Kes_Judg,
                   CASE 
                       WHEN p1aprj = 'AP' THEN 'Approve'
                       WHEN p1aprj = 'RJ' THEN 'Reject'
                       WHEN p1aprj = 'CN' THEN 'Cancel'
                       WHEN p1aprj = 'PD' THEN 'Pending'
                       WHEN p1aprj = 'MI' AND SUBSTRING(p1fill, 25, 1) IN ('1') THEN 'KEY-IN STEP1'
                       WHEN p1aprj = 'MI' AND SUBSTRING(p1fill, 25, 1) IN ('2', '4') THEN 'INTERVIEW'
                       WHEN p1aprj = 'MI' AND SUBSTRING(p1fill, 25, 1) IN ('3') THEN 'KESSAI'
                       ELSE '' 
                   END AS Status,
                   p1resn AS Result,
                      CASE 
                             WHEN (p1aprj = 'PD' and p1avdt > 0) THEN 
                                       SUBSTRING(CAST(p1avdt AS varchar),7,2) + '/' + SUBSTRING(CAST(p1avdt AS varchar),5,2) + '/' + SUBSTRING(CAST(p1avdt AS varchar),1,4) 
                             WHEN (p1aprj <> 'PD' and p1stdt > 0) THEN 
                                       SUBSTRING(CAST(p1stdt AS varchar),7,2)+ '/' + SUBSTRING(CAST(p1stdt AS varchar),5,2) + '/' + SUBSTRING(CAST(p1stdt AS varchar),1,4) 
                             ELSE '' 
                      END Status_Date,
                      CASE 
                             WHEN (p1aprj = 'PD' and p1avtm > 0) THEN 
                                       SUBSTRING(CAST(p1avtm AS varchar),1,2) + ':' + SUBSTRING(CAST(p1avtm AS varchar),3,2) + ':' + SUBSTRING(CAST(p1avtm AS varchar),5,2) 
                                       WHEN (p1aprj <> 'PD' and p1sttm > 0) THEN 
                                       SUBSTRING(CAST(p1sttm AS varchar),1,2) + ':' + SUBSTRING(CAST(p1sttm AS varchar),3,2) + ':' + SUBSTRING(CAST(p1sttm AS varchar),5,2) 
                                       ELSE '' 
                      END Status_Time,
                   CASE 
                       WHEN p1aprj = 'AP' THEN 
                           (SELECT DISTINCT  top 1 USFNME 
                            FROM [AS400DB01].[SYOD0000].[SYFUSDES] WITH (NOLOCK)
                            WHERE USEMID = p1auth AND USEMID <> '' AND USEMID IS NOT NULL) 
                       ELSE 
                           (SELECT DISTINCT  top 1 USFNME 
                            FROM [AS400DB01].[SYOD0000].[SYFUSDES] WITH (NOLOCK)
                            WHERE USEMID = p1crcd AND USEMID <> '' AND USEMID IS NOT NULL) 
                   END AS Status_user,
                   ISNULL(m13tcl, 0) AS TCL,
                   ISNULL(m13rtl, '') AS Tel_Type,
                   CASE 
                       WHEN p1loca = '275' THEN 'Y' 
                       WHEN p1loca = '250' THEN 'N' 
                       ELSE '' 
                   END AS Sign,
                   TRIM(NameInTHAI) + ' ' + TRIM(SurnameInTHAI) AS Name
            FROM [AS400DB01].[ILOD0001].[ILMS01] WITH (NOLOCK)
            LEFT JOIN [CustomerDB01].[CustomerInfo].[CustomerGeneral] WITH (NOLOCK) 
                   ON CISNumber = p1csno
            LEFT JOIN [AS400DB01].[ILOD0001].[ILWK05] WITH (NOLOCK) 
                   ON w5brn = p1brn AND w5apno = p1apno and P1CSNO = W5CSNO
            LEFT JOIN [AS400DB01].[CSOD0001].[CSMS13] WITH (NOLOCK) 
                   ON m13app = 'IL' AND m13brn = p1brn and M13CSN = P1CSNO and P1APNO = M13APN
            {sqlwhere}
            ORDER BY p1apdt, 
                     CASE 
                         WHEN p1kusr = 'EDC' AND p1appt = '02' THEN p1appt + 'EDC' 
                         ELSE p1appt 
                     END";
            DSReport = dataCenterMssql._dataCenter.GetDataset<DataTable>(G_sql, CommandType.Text).Result.data;

            Session["ds_grid"] = DSReport;
            if (DSReport != null && DSReport.Tables.Count > 0)
            {
                GridView1.DataSource = DSReport;
                GridView1.DataBind();
                if (GridView1.Rows.Count == 0)
                {
                    lblMsg.Text = "Data not found";
                    dataCenterMssql._dataCenter.CloseConnectSQL();
                    return;
                }
            }
            dataCenterMssql._dataCenter.CloseConnectSQL();

            Session["Type"] = "DETAIL";
            DataTable dt = DSReport.Tables[0];
            Session["dtPreview"] = dt;
            Session["ds_Report"] = DSReport;
        }

        protected void B_reset_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            E_datefrom.Text = "";
            E_dateto.Text = "";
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
        protected void B_preview_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";
            string sqlwhere = "", G_sql = "";

            string[] formats = { "dd/MM/yyyy", "d/M/yyyy", "dd/M/yyyy", "d/MM/yyyy" };
            DateTime expectedDate;
            if ((E_datefrom.Text.Trim() == "") & (E_dateto.Text.Trim() == ""))
            {
                lblMsg.Text = "Please entry Appl Date before search data.";
                return;
            }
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
                sqlwhere = sqlwhere + "where p1apdt between " + datefrom + " and " + dateto + " ";
            }

            if (D_branch.Value.ToString().Trim() != "ALL")
            {
                sqlwhere = sqlwhere + "and p1brn = " + D_branch.Value + " ";
            }
            if (D_apptype.Value.ToString().Trim() != "")
            {
                if (D_apptype.Value.ToString().Trim() == "01")
                {
                    sqlwhere = sqlwhere + "and p1appt = '" + D_apptype.Value + "' and SUBSTRING(p1fill,25,1) in ('1','2','3','4','5') ";
                }
                if (D_apptype.Value.ToString().Trim() == "02")
                {
                    sqlwhere = sqlwhere + "and p1appt = '" + D_apptype.Value + "' and p1kusr <> 'EDC' ";
                }
                if (D_apptype.Value.ToString().Trim() == "EDC")
                {
                    sqlwhere = sqlwhere + "and p1kusr = 'EDC' ";
                }
            }
            if (E_vendor.Text.Trim() != "")
            {
                sqlwhere = sqlwhere + "and p1vdid = " + E_vendor.Text.Trim() + " ";
            }
            if (D_status.Value.ToString().Trim() != "")
            {
                if ((D_status.Value == "PD11") || (D_status.Value == "PD08") || (D_status.Value == "PD19"))
                {
                    sqlwhere = sqlwhere + "and p1resn = '" + D_status.Value + "' ";
                }
                if (D_status.Value == "STEP1")
                {
                    sqlwhere = sqlwhere + "and SUBSTRING(p1fill,25,1) in ('1') and p1aprj = 'MI' ";
                }
                if (D_status.Value == "INTERVIEW")
                {
                    sqlwhere = sqlwhere + "and substr(p1fill,25,1) in ('2','4') and p1aprj in ('MI','PD') ";
                }
                if (D_status.Value == "INTERVIEWPD")
                {
                    sqlwhere = sqlwhere + "and p1aprj = 'PD' ";
                }
                if (D_status.Value == "KESSAI")
                {
                    sqlwhere = sqlwhere + "and SUBSTRING(p1fill,25,1) in ('3') and p1aprj = 'MI' ";
                }
                if ((D_status.Value == "AP") || (D_status.Value == "RJ") || (D_status.Value == "CN"))
                {
                    sqlwhere = sqlwhere + "and p1aprj = '" + D_status.Value + "' ";
                }
            }

            if (E_idno.Text.Trim() != "")
            {
                sqlwhere = sqlwhere + "and IDCard = '" + E_idno.Text.Trim() + "' ";
            }

            if (E_interview.Text.Trim() != "")
            {
                sqlwhere = sqlwhere + "and m13cru = '" + E_interview.Text.Trim().ToUpper() + "' ";
            }
            if (E_kessai.Text.Trim() != "")
            {
                sqlwhere = sqlwhere + "and m13aus = '" + E_kessai.Text.Trim().ToUpper() + "' ";
            }

            ILDataCenter busobj = new ILDataCenter();
            ILDataCenterMssql dataCenterMssql = new ILDataCenterMssql();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            busobj.UserInfomation = m_userInfo;
            DataSet DSReport = new DataSet();


            G_sql = $@"SELECT CISNumber,CONCAT(p1brn,'-',p1apno) as Brn_AppNo,
                   CASE 
                       WHEN p1kusr = 'EDC' AND p1appt = '02' THEN p1appt + 'EDC' 
                       ELSE p1appt 
                   END AS Type,
	               SUBSTRING(CAST(p1apdt AS varchar),7,2) + '/' + SUBSTRING(CAST(p1apdt AS varchar),5,2) + '/'+ SUBSTRING(CAST(p1apdt AS varchar),1,4) AS App_Date,
	               CASE WHEN p1avdt > 0 THEN SUBSTRING(CAST(p1avdt AS varchar),7,2) + '/' + SUBSTRING(CAST(p1avdt AS varchar),5,2) + '/' + SUBSTRING(CAST(p1avdt AS varchar),1,4) ELSE '' END AS Approve_Date,
                   CASE 
                       WHEN p1cont > 0 THEN RIGHT('00' + CAST(p1cont AS varchar), 16) 
                       ELSE '' 
                   END AS Contract,
                   CASE 
                       WHEN p1vdid > 0 THEN RIGHT('00' + CAST(P1VDID AS varchar), 12) 
                       ELSE '' 
                   END AS Vendor,
                   p1pram AS Loan_Amt,
                   p1down AS Down,
                   p1coam AS Cont_Amt,
                   p1auth,
                   (SELECT DISTINCT  top 1 USFNME 
                    FROM [AS400DB01].[SYOD0000].[SYFUSDES] WITH (NOLOCK)
                    WHERE USEMID = p1kusr AND USEMID <> '' AND USEMID IS NOT NULL) AS Key_in,
                   CASE 
                       WHEN p1appt = '01' THEN 
                           ISNULL((SELECT DISTINCT  top 1 USFNME 
                                   FROM [AS400DB01].[SYOD0000].[SYFUSDES] WITH (NOLOCK)
                                   WHERE USEMID = m13cru AND USEMID != '' AND USEMID IS NOT NULL), '') 
                       ELSE '' 
                   END AS Int_Judg,
                   CASE 
                       WHEN p1appt = '01' THEN 
                           ISNULL((SELECT DISTINCT  top 1 USFNME 
                                   FROM [AS400DB01].[SYOD0000].[SYFUSDES] WITH (NOLOCK)
                                   WHERE USEMID = m13aus AND USEMID != '' AND USEMID IS NOT NULL), '') 
                       ELSE '' 
                   END AS Kes_Judg,
                   CASE 
                       WHEN p1aprj = 'AP' THEN 'Approve'
                       WHEN p1aprj = 'RJ' THEN 'Reject'
                       WHEN p1aprj = 'CN' THEN 'Cancel'
                       WHEN p1aprj = 'PD' THEN 'Pending'
                       WHEN p1aprj = 'MI' AND SUBSTRING(p1fill, 25, 1) IN ('1') THEN 'KEY-IN STEP1'
                       WHEN p1aprj = 'MI' AND SUBSTRING(p1fill, 25, 1) IN ('2', '4') THEN 'INTERVIEW'
                       WHEN p1aprj = 'MI' AND SUBSTRING(p1fill, 25, 1) IN ('3') THEN 'KESSAI'
                       ELSE '' 
                   END AS Status,
                   p1resn AS Result,
	               CASE 
		               WHEN (p1aprj = 'PD' and p1avdt > 0) THEN 
				            SUBSTRING(CAST(p1avdt AS varchar),7,2) + '/' + SUBSTRING(CAST(p1avdt AS varchar),5,2) + '/' + SUBSTRING(CAST(p1avdt AS varchar),1,4) 
		               WHEN (p1aprj <> 'PD' and p1stdt > 0) THEN 
				            SUBSTRING(CAST(p1stdt AS varchar),7,2)+ '/' + SUBSTRING(CAST(p1stdt AS varchar),5,2) + '/' + SUBSTRING(CAST(p1stdt AS varchar),1,4) 
		               ELSE '' 
	               END Status_Date,
	               CASE 
		               WHEN (p1aprj = 'PD' and p1avtm > 0) THEN 
				            SUBSTRING(CAST(p1avtm AS varchar),1,2) + ':' + SUBSTRING(CAST(p1avtm AS varchar),3,2) + ':' + SUBSTRING(CAST(p1avtm AS varchar),5,2) 
				            WHEN (p1aprj <> 'PD' and p1sttm > 0) THEN 
				            SUBSTRING(CAST(p1sttm AS varchar),1,2) + ':' + SUBSTRING(CAST(p1sttm AS varchar),3,2) + ':' + SUBSTRING(CAST(p1sttm AS varchar),5,2) 
				            ELSE '' 
	               END Status_Time,
                   CASE 
                       WHEN p1aprj = 'AP' THEN 
                           (SELECT DISTINCT  top 1 USFNME 
                            FROM [AS400DB01].[SYOD0000].[SYFUSDES] WITH (NOLOCK)
                            WHERE USEMID = p1auth AND USEMID != '' AND USEMID IS NOT NULL) 
                       ELSE 
                           (SELECT DISTINCT  top 1 USFNME 
                            FROM [AS400DB01].[SYOD0000].[SYFUSDES] WITH (NOLOCK)
                            WHERE USEMID = p1crcd AND USEMID != '' AND USEMID IS NOT NULL) 
                   END AS Status_user,
                   ISNULL(m13tcl, 0) AS TCL,
                   ISNULL(m13rtl, '') AS Tel_Type,
                   CASE 
                       WHEN p1loca = '275' THEN 'Y' 
                       WHEN p1loca = '250' THEN 'N' 
                       ELSE '' 
                   END AS Sign,
                   TRIM(NameInTHAI) + ' ' + TRIM(NameInTHAI) AS Name
            FROM [AS400DB01].[ILOD0001].[ILMS01] WITH (NOLOCK)
            LEFT JOIN [CustomerDB01].[CustomerInfo].[CustomerGeneral] WITH (NOLOCK) 
                   ON CISNumber = p1csno
            LEFT JOIN [AS400DB01].[ILOD0001].[ILWK05] WITH (NOLOCK) 
                   ON w5brn = p1brn AND w5apno = p1apno and P1CSNO = W5CSNO
            LEFT JOIN [AS400DB01].[CSOD0001].[CSMS13] WITH (NOLOCK) 
                   ON m13app = 'IL' AND m13brn = p1brn and M13CSN = P1CSNO
            {sqlwhere}
            ORDER BY p1apdt, 
                     CASE 
                         WHEN p1kusr = 'EDC' AND p1appt = '02' THEN p1appt + 'EDC' 
                         ELSE p1appt 
                     END";

            DSReport = dataCenterMssql._dataCenter.GetDataset<DataTable>(G_sql, CommandType.Text).Result.data;

            string ExportExcel = "PDF";
            if (C_excel.Checked == true)
            {
                ExportExcel = "EXCEL";
            }

            Session["Type"] = "DETAIL";
            DataTable dt = DSReport.Tables[0];
            Session["dtPreview"] = dt;
            Session["ds_Report"] = DSReport;

            dataCenterMssql._dataCenter.CloseConnectSQL();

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