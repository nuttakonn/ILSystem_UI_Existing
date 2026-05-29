using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Data;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using ILSystem.App_Code.BLL.DataCenter;


namespace ILSystem.ManageData.WorkProcess.Report.Report_ILOnMobile
{
    public partial class IL_OnMobile : System.Web.UI.UserControl
    {
        private DateTimeFormatInfo m_DThai = new CultureInfo("th-TH", false).DateTimeFormat;
        private ulong m_UpdDate = Convert.ToUInt32(DateTime.Now.ToString("yyyyMMdd"));
        private ulong m_UpdTime = Convert.ToUInt32(DateTime.Now.ToString("HHmmss"));
        private string G_sql = "";
        private string m_program = "";
        ILDataCenterOnMobile ilObj;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack)
            {
                return;
            }

            fn_Clear();

            //SetInitialRow();
        }



        #region ------ function ------------

        private void SetInitialRow()
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("lkSelect", typeof(string)));
            dt.Columns.Add(new DataColumn("ContractCust", typeof(string)));
            dt.Columns.Add(new DataColumn("FullName", typeof(string)));
            dt.Columns.Add(new DataColumn("TermCondVersion", typeof(string)));
            dt.Columns.Add(new DataColumn("CreditModelStatus", typeof(string)));
            dt.Columns.Add(new DataColumn("ContractStatus", typeof(string)));
            dt.Columns.Add(new DataColumn("DescriptionContSts", typeof(string)));
            dt.Columns.Add(new DataColumn("VendorCode", typeof(string)));
            dt.Columns.Add(new DataColumn("VendorQRCount", typeof(string)));
            dt.Columns.Add(new DataColumn("DeliverProductStaus", typeof(string)));
            dt.Columns.Add(new DataColumn("CreateDate", typeof(string)));
            dt.Columns.Add(new DataColumn("UpdateDate", typeof(string)));

            dr = dt.NewRow();
            dr["lkSelect"] = "<a style='cursor: pointer' onclick='OpenDetailForm(1)'>Select</a>";
            dr["ContractCust"] = string.Empty;
            dr["FullName"] = string.Empty;
            dr["TermCondVersion"] = string.Empty;
            dr["CreditModelStatus"] = string.Empty;
            dr["ContractStatus"] = string.Empty;
            dr["DescriptionContSts"] = string.Empty;
            dr["VendorCode"] = string.Empty;
            dr["VendorQRCount"] = string.Empty;
            dr["DeliverProductStaus"] = string.Empty;
            dr["CreateDate"] = string.Empty;
            dr["UpdateDate"] = string.Empty;

            dt.Rows.Add(dr);

            ViewState["CurrentTable"] = dt;

            gvData.DataSource = dt;
            gvData.DataBind();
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
            txtContractCust.Text = "";

            gvData.DataSource = null;
            gvData.DataBind();
            gvData.Visible = false;
        }

        protected void BindData()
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
                ilObj = new ILDataCenterOnMobile();

                DateTime dateF = Convert.ToDateTime(txt_DateF.Text + " 00:00:01", new CultureInfo("th-TH"));
                DateTime dateT = Convert.ToDateTime(txt_DateT.Text + " 23:59:59", new CultureInfo("th-TH"));
                string contract = txtContractCust.Text.Trim();
                DataSet ds = ilObj.RP_ILOnMobile(dateF.ToString("yyyy-MM-dd HH:mm:ss", new CultureInfo("en-US")), dateT.ToString("yyyy-MM-dd HH:mm:ss", new CultureInfo("en-US")), contract);

                gvData.DataSource = ds;
                gvData.DataBind();

                gvData.Visible = true;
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

        protected void B_Preview_Click(object sender, EventArgs e)
        {
            BindData();
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            tbDetail.Visible = false;
            tbSearch.Visible = true;
            gvData.Visible = true;
            tbCreditModelStatus.Visible = false;
            detailContractNumber.Visible = false;
        }
        protected void btnBackCreditModelStatus_Click(object sender, EventArgs e)
        {
            tbDetail.Visible = false;
            tbSearch.Visible = true;
            gvData.Visible = true;
            tbCreditModelStatus.Visible = false;
            detailContractNumber.Visible = false;
        }

        protected void btnBackDetailContractNumber_Click(object sender, EventArgs e)
        {
            tbDetail.Visible = false;
            tbSearch.Visible = true;
            gvData.Visible = true;
            tbCreditModelStatus.Visible = false;
            detailContractNumber.Visible = false;
        }
        protected void btnPrintCreditModelStatus_Click(object sender, EventArgs e)
        {
            string script = @"<script type='text/javascript'>
                        function printDiv() {
                            var divContents = document.getElementById('idCreditModelPrint').innerHTML;
                            var a = window.open('', '', 'height=720, width=1280');
                            a.document.write('<style>');
                            a.document.write('.auto-style3 { width: 100%; font-family: Tahoma; font-weight: bold; font-size: 17px;  text-align: center; }');
                            a.document.write('.auto-style4 { width: 100%; text-align: center; font-size: small; }');
                            a.document.write('.auto-style5 { width: 100%; text-align: left; font-size: small; }');
                            a.document.write('.colorBlue { color: blue;}');
                            a.document.write('.td-Space11 {width: 100%;text-align: center; font-size: small; }');
                            a.document.write('.td-Space12 {width: 17%; }');
                            a.document.write('</style>');
                            a.document.write('<html>');
                            a.document.write('<body>');
                            a.document.write(divContents);
                            a.document.write('</body></html>');
                            a.document.close();
                            a.print();
                        };
                        printDiv(); // Call the function directly
                     </script>";
            ScriptManager.RegisterStartupScript(this, GetType(), "Print", script, false);
        }

        protected void btnPrintdetailContractNumber_Click(object sender, EventArgs e)
        {
            string script = @"<script type='text/javascript'>
                        function printDiv() {
                            var divContents = document.getElementById('idDetailContractNumberPrint').innerHTML;
                            var a = window.open('', '', 'height=720, width=1280');
                            a.document.write('<style>');
                            a.document.write('.colorRed  { color: red; }');
                            a.document.write('.auto-style3 { width: 100%; font-family: Tahoma; font-weight: bold; font-size: 17px;  text-align: center; }');
                            a.document.write('.auto-style4 { width: 100%; text-align: center; font-size: small; }');
                            a.document.write('.auto-style5 { width: 100%; text-align: left; font-size: small; }');
                            a.document.write('.colorBlue { color: blue;}');
                            a.document.write('.td-Space11 {width: 100%;text-align: center; font-size: small; }');
                            a.document.write('.td-Space12 {width: 17%; }');
                            a.document.write('</style>');
                            a.document.write('<html>');
                            a.document.write('<body>');
                            a.document.write(divContents);
                            a.document.write('</body></html>');
                            a.document.close();
                            a.print();
                        };
                        printDiv(); // Call the function directly
                     </script>";
            ScriptManager.RegisterStartupScript(this, GetType(), "Print", script, false);
        }


        protected void lbtSelect_Click(object sender, EventArgs e)
        {
            ilObj = new ILDataCenterOnMobile();
            LinkButton lbtSelect = (LinkButton)sender;
            GridViewRow row = (GridViewRow)lbtSelect.Parent.Parent;
            string contract = ((HiddenField)row.FindControl("hdnContract") as HiddenField).Value;
            string appId = ((HiddenField)row.FindControl("hdnAppID") as HiddenField).Value;
            DataSet ds = ilObj.RP_ILOnMobile_Detail(contract, appId);

            if (ds != null)
            {
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        tbDetail.Visible = true;
                        tbSearch.Visible = false;
                        gvData.Visible = false;
                        tbCreditModelStatus.Visible = false;

                        DataRow dr = ds.Tables[0].Rows[0];
                        decimal productPrice = decimal.Parse(dr["ProductPrice"].ToString().Trim());
                        decimal downPayment = decimal.Parse(dr["DownPayment"].ToString().Trim());
                        decimal loanRequest = decimal.Parse(dr["LoanRequest"].ToString().Trim());

                        decimal firstInstallment = decimal.Parse(dr["FirstInstallment"].ToString().Trim());
                        decimal secondInstallment = decimal.Parse(dr["SecondInstallment"].ToString().Trim());
                        decimal lastInstallment = decimal.Parse(dr["LastInstallment"].ToString().Trim());

                        lblContract.Text = dr["ContractCust"].ToString().Trim();
                        lblAppID.Text = dr["AppID"].ToString().Trim();
                        lblUmayCardNumber.Text = dr["UmayCardNo"].ToString().Trim();
                        lblFullName.Text = dr["Prefix"].ToString().Trim() + " " + dr["Firstname"].ToString().Trim() + " " + dr["Surname"].ToString().Trim();
                        lblProductType.Text = dr["ProductTypeDesc"].ToString().Trim();
                        lblProductBrand.Text = dr["ProductBrandDesc"].ToString().Trim();
                        lblProductName.Text = dr["ProductNameDesc"].ToString().Trim();
                        lblProductPrice.Text = string.Format("{0:N2}", productPrice) + " บาท";
                        lblDownPayment.Text = string.Format("{0:N2}", downPayment) + " บาท";
                        lblLoanRequest.Text = string.Format("{0:N2}", loanRequest) + " บาท";
                        lblStampDutyFee.Text = dr["StampDutyFee"].ToString().Trim();
                        lblNCBFee.Text = dr["NCBFee"].ToString().Trim();
                        lblInterrestRate.Text = dr["InterrestRate"].ToString().Trim();
                        lblCreditUsageRate.Text = dr["CreditUsageRate"].ToString().Trim();
                        lblTotalTerm.Text = dr["TotalTerm"].ToString().Trim() + " เดือน";
                        lblFirstInstallment.Text = string.Format("{0:N2}", firstInstallment) + " บาท";
                        lblSecondInstallment.Text = string.Format("{0:N2}", secondInstallment) + " บาท";
                        lblLastInstallment.Text = string.Format("{0:N2}", lastInstallment) + " บาท";
                        lblVendorName.Text = dr["VendorName"].ToString().Trim();
                        lblCreateDateTime.Text = dr["CreateDate"].ToString().Trim();
                    }
                    else
                    {
                        lblMsg.Text = "Detail not found!";
                    }
                }
                else
                {
                    lblMsg.Text = "Detail not found!";
                }

            }
            else
            {
                lblMsg.Text = "Detail not found!";
            }
        }

        protected void lbCreditModelStatust_Click(object sender, EventArgs e)
        {
            if (((System.Web.UI.WebControls.LinkButton)(sender)).Text != "ยินยอม")
            {
                return;
            }

            ilObj = new ILDataCenterOnMobile();
            LinkButton lbtSelect = (LinkButton)sender;
            GridViewRow row = (GridViewRow)lbtSelect.Parent.Parent;
            string contract = ((HiddenField)row.FindControl("hdnContract") as HiddenField).Value;
            string appId = ((HiddenField)row.FindControl("hdnAppID") as HiddenField).Value;
            DataSet ds = ilObj.RP_ILOnMobile_Detail(contract, appId);

            LinkButton linkButton = row.FindControl("lb_CreditModelStatus") as LinkButton;
            string creditModelStatus = "";

            if (linkButton != null)
            {
                creditModelStatus = linkButton.Text.Trim();
            }
            else
            {
                lblMsg.Text = "CreditModelStatus Data not found!";
            }

            if (ds != null)
            {
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        if (creditModelStatus == "ยินยอม")
                        {
                            tbCreditModelStatus.Visible = true;
                        }
                        else
                        {
                            tbCreditModelStatus.Visible = false;
                        }
                        tbDetail.Visible = false;
                        tbSearch.Visible = false;
                        gvData.Visible = false;

                        DataRow dr = ds.Tables[0].Rows[0];
                        lblName.Text = dr["Prefix"].ToString().Trim() + " " + dr["Firstname"].ToString().Trim();
                        lblSurname.Text = dr["Surname"].ToString().Trim();
                        lblBirthday.Text = ConvertMonthDate(dr["Birthday"].ToString().Trim());
                        lblIDCard.Text = dr["IDCard"].ToString().Trim();
                        lblCreateDate.Text = ConvertMonthDate(dr["CreateDateTime"].ToString().Trim());
                        lblCreateTime.Text = dr["CreateTime"].ToString().Trim();
                        lblFullNameinDetail.Text = dr["Prefix"].ToString().Trim() + " " + dr["Firstname"].ToString().Trim() + " " + dr["Surname"].ToString().Trim();
                    }
                    else
                    {
                        lblMsg.Text = "Detail not found!";
                    }
                }
                else
                {
                    lblMsg.Text = "Detail not found!";
                }
            }
            else
            {
                lblMsg.Text = "Detail not found!";
            }
        }

        protected void lbDetailContractNumber_Click(object sender, EventArgs e)
        {
            ilObj = new ILDataCenterOnMobile();
            LinkButton lbtSelect = (LinkButton)sender;
            GridViewRow row = (GridViewRow)lbtSelect.Parent.Parent;
            string contract = ((HiddenField)row.FindControl("hdnContract") as HiddenField).Value;
            string appId = ((HiddenField)row.FindControl("hdnAppID") as HiddenField).Value;
            DataSet ds = ilObj.RP_ILOnMobile_Detail(contract, appId);

            if (ds != null)
            {
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {

                        detailContractNumber.Visible = true;
                        tbDetail.Visible = false;
                        tbSearch.Visible = false;
                        gvData.Visible = false;
                        tbCreditModelStatus.Visible = false;

                        DataRow dr = ds.Tables[0].Rows[0];
                        decimal productPrice = decimal.Parse(dr["ProductPrice"].ToString().Trim());
                        decimal downPayment = decimal.Parse(dr["DownPayment"].ToString().Trim());
                        decimal loanRequest = decimal.Parse(dr["LoanRequest"].ToString().Trim());

                        decimal firstInstallment = decimal.Parse(dr["FirstInstallment"].ToString().Trim());
                        decimal secondInstallment = decimal.Parse(dr["SecondInstallment"].ToString().Trim());
                        decimal lastInstallment = decimal.Parse(dr["LastInstallment"].ToString().Trim());

                        lbl_DetailContractNumber_VendorName.Text = dr["VendorName"].ToString().Trim();
                        lbl_DetailContractNumber_CreateDateTime.Text = ConvertMonthDate(dr["CreateDateTime"].ToString().Trim());
                        lbl_DetailContractNumber_UmayCardNumber.Text = dr["UmayCardNo"].ToString().Trim();
                        lbl_DetailContractNumber_FullName.Text = dr["Prefix"].ToString().Trim() + " " + dr["Firstname"].ToString().Trim() + " " + dr["Surname"].ToString().Trim();
                        lbl_DetailContractNumber_IDCard.Text = dr["IDCard"].ToString().Trim();
                        lbl_DetailContractNumber_Contract.Text = dr["ContractCust"].ToString().Trim();
                        lbl_DetailContractNumber_ProductBrandCode.Text = dr["ProductBrandCode"].ToString().Trim();
                        lbl_DetailContractNumber_ProductBrand.Text = dr["ProductBrandDesc"].ToString().Trim();
                        lbl_DetailContractNumber_ProductName.Text = dr["ProductNameDesc"].ToString().Trim();
                        lbl_DetailContractNumber_ProductPrice.Text = string.Format("{0:N2}", productPrice) + " บาท";
                        lbl_DetailContractNumber_DownPayment.Text = string.Format("{0:N2}", downPayment) + " บาท";
                        lbl_DetailContractNumber_LoanRequest.Text = string.Format("{0:N2}", loanRequest) + " บาท";
                        lbl_DetailContractNumber_StampDutyFee.Text = dr["StampDutyFee"].ToString().Trim();
                        lbl_DetailContractNumber_NCBFee.Text = dr["NCBFee"].ToString().Trim();
                        lbl_DetailContractNumber_InterrestRate.Text = dr["InterrestRate"].ToString().Trim() + " ต่อเดือน";
                        lbl_DetailContractNumber_CreditUsageRate.Text = dr["CreditUsageRate"].ToString().Trim() + " ต่อเดือน";
                        lbl_DetailContractNumber_TotalTerm.Text = dr["TotalTerm"].ToString().Trim() + " เดือน";
                        lbl_DetailContractNumber_FirstInstallment.Text = string.Format("{0:N2}", firstInstallment) + " บาท";
                        lbl_DetailContractNumber_SecondInstallment.Text = string.Format("{0:N2}", secondInstallment) + " บาท";
                        lbl_DetailContractNumber_LastInstallment.Text = string.Format("{0:N2}", lastInstallment) + " บาท";
                        if (secondInstallment != lastInstallment)
                        {
                            lbl_DetailContractNumber_Installment.Text = string.Format("{0:N2}", secondInstallment) + " บาท";
                        }
                        else
                        {
                            lbl_DetailContractNumber_Installment.Text = string.Format("{0:N2}", lastInstallment) + " บาท";
                        }
                        lbl_DetailContractNumber_VendorCode.Text = dr["VendorCode"].ToString().Trim();
                        lbl_DetailContractNumber_FullNameS.Text = dr["Prefix"].ToString().Trim() + " " + dr["Firstname"].ToString().Trim() + " " + dr["Surname"].ToString().Trim();
                        lbl_DetailContractNumber_CreateDateTimeS.Text = "วันที่ " + dr["CreateDate"].ToString().Trim() + " น.";
                    }
                    else
                    {
                        lblMsg.Text = "Detail not found!";
                    }
                }
                else
                {
                    lblMsg.Text = "Detail not found!";
                }

            }
            else
            {
                lblMsg.Text = "Detail not found!";
            }
        }

        private string ConvertMonthDate(string date)
        {
            if (string.IsNullOrEmpty(date))
            {
                return "";
            }

            string[] birthday = date.Split('/');
            int year, month, day;

            int.TryParse(birthday[0], out day);
            int.TryParse(birthday[1], out month);
            int.TryParse(birthday[2], out year);

            string monthThai = MonthThai(month);

            int yearThai = year + 543;
            string dateThai = day.ToString().Trim() + " " + monthThai.Trim() + " " + yearThai.ToString().Trim();

            return dateThai;
        }


        //private string ConvertAs400DateToThai(string date)
        //{
        //    if (string.IsNullOrEmpty(date))
        //    {
        //        return "";
        //    }

        //    DateTime dateObject = DateTime.Now;
        //    if (!DateTime.TryParseExact(date, "yyyyMMdd", null, DateTimeStyles.None, out dateObject))
        //    {
        //        // Handle invalid date format
        //        return "";
        //    }

        //    int day = dateObject.Day;
        //    int month = dateObject.Month;
        //    int year = dateObject.Year;

        //    string monthThai = MonthThai(month);
        //    int yearThai = year + 543;

        //    string dateThai = day.ToString().Trim() + " " + monthThai.Trim() + " " + yearThai.ToString().Trim();

        //    return dateThai;
        //}

        private string MonthThai(int month)
        {
            string[] thaiMonths = {
        "", // 0 is not a valid month
        "มกราคม",
        "กุมภาพันธ์",
        "มีนาคม",
        "เมษายน",
        "พฤษภาคม",
        "มิถุนายน",
        "กรกฎาคม",
        "สิงหาคม",
        "กันยายน",
        "ตุลาคม",
        "พฤศจิกายน",
        "ธันวาคม"
        };

            if (month >= 1 && month <= 12)
            {
                return thaiMonths[month];
            }

            return "";
        }

        protected void gvData_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvData.PageIndex = e.NewPageIndex;
            BindData();
        }
    }
}
