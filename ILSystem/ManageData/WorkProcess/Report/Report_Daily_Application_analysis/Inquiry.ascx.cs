using ILSystem.App_Code.BLL.DataCenter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ILSystem.ManageData.WorkProcess.Report.Report_Daily_Application_analysis
{
    public partial class Inquiry1 : System.Web.UI.UserControl
    {
        private DateTimeFormatInfo m_DThai = new CultureInfo("th-TH", false).DateTimeFormat;
        private ulong m_UpdDate = Convert.ToUInt32(DateTime.Now.ToString("yyyyMMdd"));
        private ulong m_UpdTime = Convert.ToUInt32(DateTime.Now.ToString("HHmmss"));
        private string G_sql = "";
        private string m_program = "";
        ILDataCenter ilObj;
        ILDataCenterMssql DataCenterMssql;
        ILDataCenterMssqlReport DataCenterReport;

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
                DataCenterMssql = new ILDataCenterMssql();
                //DataSet ds = ilObj.getILTB01();

                DataSet ds = new DataSet();
                if (Cache["dsBranch"] != null)
                {
                    ds = (DataSet)Cache["dsBranch"];
                }
                else
                {
                    ds = DataCenterMssql.getILTB01();
                    Cache["dsBranch"] = ds;
                    Cache.Insert("dsBranch", ds, null, DateTime.Now.AddHours(12), TimeSpan.Zero);

                }

                dd_brn.Items.Clear();
                dd_brn.Items.Add(new ListItem("-----ALL BRANCH-----", "999"));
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

        private bool validateData(ref string err)
        {
            try
            {

                if (txt_DateF.Text.Trim() != "")
                {

                    if (txt_DateF.Text.Trim() == "")
                    {
                        err = " Please input  date";
                        return false;
                    }



                    if (!validateDate(txt_DateF.Text.Trim()))
                    {
                        err = "format date invalid ";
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

            bind_branch();

        }


        private void search_report()
        {
            try
            {
                ilObj = new ILDataCenter();
                DataCenterReport = new ILDataCenterMssqlReport();
                string[] dateF_Split = txt_DateF.Text.Trim().Split('/');
                string dateF = dateF_Split[2] + dateF_Split[1] + dateF_Split[0];


                string brn = dd_brn.SelectedValue.ToString();
                //ติด Table qtemp/text198
                //DataSet ds = DataCenterReport.RP_DailyApplication_Analysis(dd_brn.SelectedValue.ToString(), dateF, "D");
                DataSet ds = new DataSet();

                Session["Type"] = "DETAIL";
                Session["dtPreview"] = ds.Tables[0];

            }
            catch (Exception ex)
            {
                lblMsg.Text = "Error , Please check data and try again";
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