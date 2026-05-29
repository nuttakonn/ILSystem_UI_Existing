using ILSystem.App_Code.BLL.DataCenter;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ManageData_WorkProcess_ILNormal_IL_CalculatorEIR : System.Web.UI.Page
{
    private DateTimeFormatInfo m_DThai = new CultureInfo("th-TH", false).DateTimeFormat;
    private ulong m_UpdDate = Convert.ToUInt32(DateTime.Now.ToString("yyyyMMdd"));
    private ulong m_UpdTime = Convert.ToUInt32(DateTime.Now.ToString("HHmmss"));
    private string G_sql = "";
    private string G_location = "300";
    private ILDataCenter ilObj;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ClearAll();
        }
    }
    protected void btnConfirmSave_Click(object sender, EventArgs e)
    {

    }
    protected void btnConfirmCancel_Click(object sender, EventArgs e)
    {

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
    protected void btnConvert_Click(object sender, EventArgs e)
    {
        procConvert_Rate_to_EIR();
    }
    protected void dgvInstallment_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        dgvInstallment.PageIndex = e.NewPageIndex;
        dgvInstallment.DataSource = (DataTable)Session["dtinstallment"];
        dgvInstallment.DataBind();
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        ClearAll();
    }
    protected void ClearAll()
    {
        txt_int.Text = "0";
        txt_int_eir.Text = "0";
        txt_cru.Text = "0";
        txt_cru_eir.Text = "0";
        txt_tot.Text = "0";
        txt_tot_eir.Text = "0";
        txt_principal.Text = "0";
        txt_term.Text = "0";
        txt_intallment.Text = "0";
        txt_intallment_eir.Text = "0";
        txtdutystamp.Text = "0";
        Session.Remove("dtinstallment");
        dgvInstallment.DataSource = null;
        dgvInstallment.DataBind();
        dgvInstallment.ShowHeaderWhenEmpty = true;
        string DateNow = DateTime.Now.ToString("dd/MM/yyyy", m_DThai);
        txt_contract_date.Text = DateNow;
    }

    protected void procConvert_Rate_to_EIR_OLD()
    {
        LblMsgErr.Text = "";
        try
        {
            if (!validateDate(txt_contract_date.Text.Trim()))
            {

                LblMsgErr.Text = "Contract date Format date invalid";
                return;
            }
            ilObj = new ILDataCenter();
            double int_p = double.Parse(txt_int.Text), cru_p = double.Parse(txt_cru.Text), loanRequest = double.Parse(txt_principal.Text);
            int _term = int.TryParse(txt_term.Text.Trim(), out _term) ? _term : 0;
            double tot_rate = Math.Round((int_p + cru_p), 4);
            txt_tot.Text = tot_rate.ToString();
            //if (tot_rate <= 0)
            //{
            //    LblMsgErr.Text = "กรุณากรอก INT หรือ CRU!!!";
            //    return;
            //}
            if (int_p > 100)
            {
                LblMsgErr.Text = "ห้ามกรอก INT > 100%!!!";
                return;
            }
            if (cru_p > 100)
            {
                LblMsgErr.Text = "ห้ามกรอก CRU > 100%!!!";
                return;
            }

            if (tot_rate > 100)
            {
                LblMsgErr.Text = "ยอด TOT > 100 ไม่ได้ครับ!!!";
                return;
            }

            if (loanRequest <= 0)
            {
                LblMsgErr.Text = "กรุณากรอก Principal!!!";
                return;
            }
            if (_term <= 0)
            {
                LblMsgErr.Text = "กรุณากรอก Term!!!";
                return;
            }
            tot_rate = tot_rate / 100;
            double nint_rate = 0;
            double ncru_rate = 0;
            double ntot_rate = tot_rate > 0 ? Math.Round(ilObj.EIR_ConvertRate(tot_rate, loanRequest, _term), 2) : 0;
            nint_rate = int_p > 0 ? Math.Round(ilObj.EIR_ConvertRate((int_p / 100), loanRequest, _term), 2) : 0;
            ncru_rate = ntot_rate > 0 ? Math.Round(ntot_rate - nint_rate, 2) : 0;
            txt_int_eir.Text = nint_rate.ToString();
            txt_cru_eir.Text = ncru_rate.ToString();
            txt_tot_eir.Text = ntot_rate.ToString();
            double installment = Math.Round(((loanRequest + (tot_rate * loanRequest * _term)) / _term), 0);
            txt_intallment.Text = installment.ToString();
            double eir_tot = ntot_rate / 12 / 100;
            double installment_eir = Math.Round(Financial.Pmt(eir_tot, _term, (loanRequest * (-1))), 0);
            txt_intallment_eir.Text = installment_eir.ToString();
            double dutystamp = Math.Ceiling(loanRequest * 0.0005);
            txtdutystamp.Text = Math.Round(dutystamp, 0).ToString();

            DataTable dt = new DataTable();
            dt.Columns.Add("Term");
            dt.Columns.Add("Cutdate");
            dt.Columns.Add("Duedate");
            dt.Columns.Add("BF_Princ");
            dt.Columns.Add("Minimum");
            dt.Columns.Add("Cr_Usage");
            dt.Columns.Add("Interest");
            dt.Columns.Add("Princ");
            dt.Columns.Add("Princ_Bal");
            dt.Columns.Add("Day");
            dt.Columns.Add("Date_From");
            dt.Columns.Add("Date_To");

            DateTime contractdate = DateTime.Parse(txt_contract_date.Text);
            int term = 0, perion_m = 1;
            string nextday = "02";
            DataSet ds_period = ilObj.get_ILMS98(contractdate.Day);
            if (ds_period != null && ds_period.Tables.Count > 0 && ds_period.Tables[0].Rows.Count > 0)
            {
                perion_m = int.TryParse(ds_period.Tables[0].Rows[0]["P98MPR"].ToString(), out perion_m) ? perion_m : 0;
                perion_m += 1;
                int n_day = 1;
                n_day = int.TryParse(ds_period.Tables[0].Rows[0]["P98EDT"].ToString(), out n_day) ? n_day : 1;
                if (perion_m == 1)
                {
                    n_day = int.TryParse(ds_period.Tables[0].Rows[0]["P98EDT"].ToString(), out n_day) ? (n_day + 1) : 1;
                    nextday = n_day.ToString("00");
                }
                else
                {
                    n_day = int.TryParse(ds_period.Tables[0].Rows[0]["P98SDT"].ToString(), out n_day) ? n_day : 1;
                    nextday = n_day.ToString("00");
                }
            }
            DateTime nextcutoff = DateTime.Parse(nextday + "/" + contractdate.Month.ToString("00") + "/" + (contractdate.Year + 543).ToString());
            string c_date = "", d_date = "", f_date = "", t_date = "";
            double bf_princ = 0, mini = 0, cr_usage = 0, interest = 0, princ = 0, princ_bal = 0, day = 0;
            t_date = nextcutoff.AddMonths(perion_m).ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
            for (int i = 0; i < _term; i++)
            {
                term = (i + 1);
                if (term == 1)
                {
                    c_date = nextcutoff.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
                    d_date = "02" + t_date.Substring(2, 8);
                    f_date = contractdate.ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
                    t_date = "02" + t_date.Substring(2, 8);
                    bf_princ = loanRequest;
                    mini = installment + dutystamp;
                    day = (DateTime.Parse(t_date) - DateTime.Parse(f_date)).TotalDays;
                }
                else
                {
                    c_date = DateTime.Parse(c_date).AddMonths(1).ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
                    d_date = DateTime.Parse(d_date).AddMonths(1).ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
                    f_date = DateTime.Parse(t_date).ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
                    t_date = DateTime.Parse(t_date).AddMonths(1).ToString("dd/MM/yyyy", new CultureInfo("th-TH"));
                    bf_princ = princ_bal;
                    mini = installment;
                    day = (DateTime.Parse(t_date) - DateTime.Parse(f_date)).TotalDays;
                }
                cr_usage = Math.Floor((bf_princ * (ncru_rate / 100) * day / 365) * 100) / 100;
                interest = Math.Floor((bf_princ * (nint_rate / 100) * day / 365) * 100) / 100;
                mini = term == _term ? (bf_princ + cr_usage + interest) : mini;
                princ = Math.Round((term == _term ? bf_princ : installment - cr_usage - interest), 2);
                princ_bal = (term == _term ? princ : bf_princ) - princ;

                dt.Rows.Add(term, c_date, d_date, bf_princ.ToString("##,##0.00"), mini.ToString("##,##0.00"), cr_usage.ToString("##,##0.00")
                    , interest.ToString("##,##0.00"), princ.ToString("##,##0.00"), princ_bal.ToString("##,##0.00"), day, f_date, t_date);
            }

            Session["dtinstallment"] = dt;
            dgvInstallment.DataSource = dt;
            dgvInstallment.DataBind();
        }
        catch (Exception ex)
        {
            LblMsgErr.Text = "ไม่สามารถ คำนวณค่าได้" + ex.ToString();
            return;
        }
    }
    protected void procConvert_Rate_to_EIR()
    {
        LblMsgErr.Text = "";
        try
        {
            if (!validateDate(txt_contract_date.Text.Trim()))
            {

                LblMsgErr.Text = "Contract date Format date invalid";
                return;
            }
            ilObj = new ILDataCenter();
            double int_p = double.Parse(txt_int.Text), cru_p = double.Parse(txt_cru.Text), loanRequest = double.Parse(txt_principal.Text);
            int _term = int.TryParse(txt_term.Text.Trim(), out _term) ? _term : 0;
            double tot_rate = Math.Round((int_p + cru_p), 4);
            txt_tot.Text = tot_rate.ToString();
            //if (tot_rate <= 0)
            //{
            //    LblMsgErr.Text = "กรุณากรอก INT หรือ CRU!!!";
            //    return;
            //}
            if (int_p > 100)
            {
                LblMsgErr.Text = "ห้ามกรอก INT > 100%!!!";
                return;
            }
            if (cru_p > 100)
            {
                LblMsgErr.Text = "ห้ามกรอก CRU > 100%!!!";
                return;
            }

            if (tot_rate > 100)
            {
                LblMsgErr.Text = "ยอด TOT > 100 ไม่ได้ครับ!!!";
                return;
            }

            if (loanRequest <= 0)
            {
                LblMsgErr.Text = "กรุณากรอก Principal!!!";
                return;
            }
            if (_term <= 0)
            {
                LblMsgErr.Text = "กรุณากรอก Term!!!";
                return;
            }
            tot_rate = tot_rate / 100;
            double nint_rate = 0;
            double ncru_rate = 0;
            double ntot_rate = tot_rate > 0 ? Math.Round(ilObj.EIR_ConvertRate(tot_rate, loanRequest, _term), 2) : 0;
            nint_rate = int_p > 0 ? Math.Round(ilObj.EIR_ConvertRate((int_p / 100), loanRequest, _term), 2) : 0;
            ncru_rate = ntot_rate > 0 ? Math.Round(ntot_rate - nint_rate, 2) : 0;
            txt_int_eir.Text = nint_rate.ToString();
            txt_cru_eir.Text = ncru_rate.ToString();
            txt_tot_eir.Text = ntot_rate.ToString();


            //***************** Installment of Flat Rate **********************//           
            double eir_tot = ntot_rate / 12 / 100;
            double installment = 0.0;
            if ((int_p == 0) && (cru_p == 0))
            {//Case 0%
                string[] arr_installment = Math.Round(Financial.Pmt(eir_tot, _term, (loanRequest * (-1))), 3).ToString().Split('.');
                installment = double.Parse(arr_installment[0]);
            }
            else
            {
                installment = Math.Round(Financial.Pmt(eir_tot, _term, (loanRequest * (-1))), 0);
            }

            txt_intallment.Text = installment.ToString();
            //***************** Installment of Flat Rate **********************//


            //***************** Installment of EIR **********************//
            double installment_eir = 0.0;
            if ((int_p == 0) && (cru_p == 0))
            {//Case 0%
                string[] arr_installment_eir = Math.Round(((loanRequest + (tot_rate * loanRequest * _term)) / _term), 3).ToString().Split('.');
                installment_eir = double.Parse(arr_installment_eir[0]);
            }
            else
            {
                installment_eir = Math.Round(((loanRequest + (tot_rate * loanRequest * _term)) / _term), 0);
            }

            txt_intallment_eir.Text = installment_eir.ToString();
            //***************** Installment of EIR **********************//


            double dutystamp = Math.Ceiling(loanRequest * 0.0005);
            txtdutystamp.Text = Math.Round(dutystamp, 0).ToString();

            DataTable dt = new DataTable();
            dt.Columns.Add("Term");
            dt.Columns.Add("Cutdate");
            dt.Columns.Add("Duedate");
            dt.Columns.Add("BF_Princ");
            dt.Columns.Add("Minimum");
            dt.Columns.Add("Cr_Usage");
            dt.Columns.Add("Interest");
            dt.Columns.Add("Princ");
            dt.Columns.Add("Princ_Bal");
            dt.Columns.Add("Day");
            dt.Columns.Add("Date_From");
            dt.Columns.Add("Date_To");

            DateTime contractdate = DateTime.ParseExact(txt_contract_date.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);

            int term = 0, perion_m = 1;
            string nextday = "02";
            DataSet ds_period = ilObj.get_ILMS98(contractdate.Day);
            if (ds_period != null && ds_period.Tables.Count > 0 && ds_period.Tables[0].Rows.Count > 0)
            {
                perion_m = int.TryParse(ds_period.Tables[0].Rows[0]["P98MPR"].ToString(), out perion_m) ? perion_m : 0;
                perion_m += 1;
                int n_day = 1;
                n_day = int.TryParse(ds_period.Tables[0].Rows[0]["P98EDT"].ToString(), out n_day) ? n_day : 1;
                if (perion_m == 1)
                {
                    n_day = int.TryParse(ds_period.Tables[0].Rows[0]["P98EDT"].ToString(), out n_day) ? (n_day + 1) : 1;
                    nextday = n_day.ToString("00");
                }
                else
                {
                    n_day = int.TryParse(ds_period.Tables[0].Rows[0]["P98SDT"].ToString(), out n_day) ? n_day : 1;
                    nextday = n_day.ToString("00");
                }
            }

            DateTime nextcutoff = DateTime.ParseExact(nextday + "/" + contractdate.Month.ToString("00") + "/" + (contractdate.Year).ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
            string c_date = "", d_date = "", f_date = "", t_date = "";
            double bf_princ = 0, mini = 0, cr_usage = 0, interest = 0, princ = 0, princ_bal = 0, day = 0;
            t_date = nextcutoff.AddMonths(perion_m).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            for (int i = 0; i < _term; i++)
            {
                term = (i + 1);
                if (term == 1)
                {
                    c_date = nextcutoff.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    d_date = "02" + t_date.Substring(2, 8);
                    f_date = contractdate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    t_date = "02" + t_date.Substring(2, 8);
                    bf_princ = loanRequest;

                    if ((int_p == 0) && (cru_p == 0))
                    {//case 0%
                        mini = (loanRequest - (installment_eir * (_term - 1))) + dutystamp;
                    }
                    else
                    {
                        mini = installment_eir + dutystamp;
                    }


                    day = (DateTime.ParseExact(fnConvertDate_to_EN(t_date), "dd/MM/yyyy", CultureInfo.InvariantCulture) - DateTime.ParseExact(fnConvertDate_to_EN(f_date), "dd/MM/yyyy", CultureInfo.InvariantCulture)).TotalDays;
                }
                else
                {
                    c_date = DateTime.ParseExact(c_date, "dd/MM/yyyy", CultureInfo.InvariantCulture).AddMonths(1).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    d_date = DateTime.ParseExact(d_date, "dd/MM/yyyy", CultureInfo.InvariantCulture).AddMonths(1).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    f_date = DateTime.ParseExact(t_date, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    t_date = DateTime.ParseExact(t_date, "dd/MM/yyyy", CultureInfo.InvariantCulture).AddMonths(1).ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    bf_princ = princ_bal;
                    mini = installment_eir;
                    day = (DateTime.ParseExact(fnConvertDate_to_EN(t_date), "dd/MM/yyyy", CultureInfo.InvariantCulture) - DateTime.ParseExact(fnConvertDate_to_EN(f_date), "dd/MM/yyyy", CultureInfo.InvariantCulture)).TotalDays;
                }
                cr_usage = Math.Floor((bf_princ * (ncru_rate / 100) * day / 365) * 100) / 100;
                interest = Math.Floor((bf_princ * (nint_rate / 100) * day / 365) * 100) / 100;
                if (int_p + cru_p > 0)
                {
                    mini = term == _term ? (bf_princ + cr_usage + interest) : mini;
                }

                if ((term == 1) && ((int_p == 0) && (cru_p == 0)))
                {//Case 0%
                    princ = Math.Round((loanRequest - (installment_eir * (_term - 1))), 2);
                }
                else
                {
                    princ = Math.Round((term == _term ? bf_princ : installment_eir - cr_usage - interest), 2);
                }

                princ_bal = (term == _term ? princ : bf_princ) - princ;

                dt.Rows.Add(term, c_date, d_date, bf_princ.ToString("##,##0.00"), mini.ToString("##,##0.00"), cr_usage.ToString("##,##0.00")
                    , interest.ToString("##,##0.00"), princ.ToString("##,##0.00"), princ_bal.ToString("##,##0.00"), day, f_date, t_date);
            }

            Session["dtinstallment"] = dt;
            dgvInstallment.DataSource = dt;
            dgvInstallment.DataBind();
        }
        catch (Exception ex)
        {
            LblMsgErr.Text = "ไม่สามารถ คำนวณค่าได้" + ex.ToString();
            return;
        }
    }
    string fnConvertDate_to_EN(string s_date_in)
    {
        string[] split_date = s_date_in.Split('/');

        if (int.Parse(split_date[2]) > 2500)
        {
            return split_date[0] + "/" + split_date[1] + "/" + (int.Parse(split_date[2]) - 543).ToString();
        }
        return s_date_in;

    }
}//end