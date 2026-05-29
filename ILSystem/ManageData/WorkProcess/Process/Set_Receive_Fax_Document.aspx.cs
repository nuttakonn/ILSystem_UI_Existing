using DevExpress.Web.ASPxEditors;
using ILSystem.App_Code.Commons;
using IBM.Data.DB2.iSeries;
using ILSystem.App_Code.BLL.DataCenter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EB_Service.Commons;
using EB_Service.DAL;

public partial class ManageData_WorkProcess_Set_Receive_Fax : System.Web.UI.Page
{
    private DateTimeFormatInfo m_DThai = new CultureInfo("th-TH", false).DateTimeFormat;
    private ulong m_UpdDate = Convert.ToUInt32(DateTime.Now.ToString("yyyyMMdd"));
    private ulong m_UpdTime = Convert.ToUInt32(DateTime.Now.ToString("HHmmss"));
    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //bindVendor();

            ILDataCenter ilObj = new ILDataCenter();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            ilObj.UserInfomation = m_userInfo;
            ILDataSubroutine iLDataSubroutine = new ILDataSubroutine();
            string date97 = "";
            iLDataSubroutine.Call_ILSR97("01", "YMD", m_userInfo.BizInit.ToString(), m_userInfo.BranchNo.ToString(), ref date97);
            txt_date.Text = date97.Substring(6, 2) + date97.Substring(4, 2) + date97.Substring(0, 4);
            Hid_date_97.Value = date97.Substring(6, 2) + "/" + date97.Substring(4, 2) + "/" + date97.Substring(0, 4);

            txt_appDate.Text = date97.Substring(6, 2) + date97.Substring(4, 2) + date97.Substring(0, 4);
            hid_oper.Value = "INSERT";
            btn_delete.Visible = false;
            txt_recFax.Text = m_UpdTime.ToString().Substring(0, 2) + ":" + m_UpdTime.ToString().Substring(2, 2);
        }
    }


    protected void btn_find_date_Click(object sender, EventArgs e)
    {
        try
        {
            //***  check date ***//
            string date = "";
            if (txt_date.Text.Trim().Length != 10)
            {
                gv_Date.DataSource = null;
                gv_time.DataSource = null;
                gv_cust.DataSource = null;

                gv_Date.DataBind();
                gv_time.DataBind();
                gv_cust.DataBind();


                lblMsgEN.Text = "รูปแบบวันที่ไม่ถูกต้อง กรุณาระบุใหม่อีกครั้ง";
                PopupMsg.ShowOnPageLoad = true;
                return;

            }
            else
            {
                try
                {
                    string[] sp_Date = txt_date.Text.Trim().Split('/');
                    date = sp_Date[2] + sp_Date[1] + sp_Date[0];
                }
                catch (Exception ex)
                {
                    gv_Date.DataSource = null;
                    gv_time.DataSource = null;
                    gv_cust.DataSource = null;

                    gv_Date.DataBind();
                    gv_time.DataBind();
                    gv_cust.DataBind();

                    lblMsgEN.Text = "รูปแบบวันที่ไม่ถูกต้อง กรุณาระบุใหม่อีกครั้ง";
                    PopupMsg.ShowOnPageLoad = true;
                    return;
                }
            }

            fn_clear();
            search_Date(date);

        }
        catch (Exception ex)
        {

        }
    }
    protected void gv_cust_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            int dataItem = int.Parse(e.CommandArgument.ToString());
            //if (e.CommandName.ToString() == "Del")
            //{
            //    //hid_oper.Value = "Del_P";
            //    //lblConfirmMsgEN.Text = "Do you want to delete data ?";
            //    //PopupConfirmSave_ver.ShowOnPageLoad = true;

            //}

            if (e.CommandName.ToString() == "Sel")
            {
                lb_oper.Text = "Edit Data";
                btn_add.Text = "Edit";
                btn_delete.Visible = true;
                hid_oper.Value = "EDIT";

                Label lb_appDate = (Label)gv_cust.Rows[dataItem].FindControl("lb_appDate");
                Label lb_name = (Label)gv_cust.Rows[dataItem].FindControl("lb_name");
                Label lb_AppNo = (Label)gv_cust.Rows[dataItem].FindControl("lb_AppNo");
                Label lb_ID_Number = (Label)gv_cust.Rows[dataItem].FindControl("lb_ID_Number");
                Label lb_vendor_code = (Label)gv_cust.Rows[dataItem].FindControl("lb_vendor_code");
                Label lb_receive_fax_time = (Label)gv_cust.Rows[dataItem].FindControl("lb_receive_fax_time");
                Label lb_compleated_doc = (Label)gv_cust.Rows[dataItem].FindControl("lb_compleated_doc");
                Label lb_Remark = (Label)gv_cust.Rows[dataItem].FindControl("lb_Remark");
                Label lb_User = (Label)gv_cust.Rows[dataItem].FindControl("lb_User");

                rb_document.SelectedValue = lb_compleated_doc.Text;
                txt_appDate.Text = lb_appDate.Text;
                txt_name.Text = lb_name.Text;
                txt_AppNo.Text = lb_AppNo.Text;
                txt_Id.Text = lb_ID_Number.Text;
                bindVendor(lb_vendor_code.Text.Trim().PadLeft(12, '0'));
                D_vendor.Value = lb_vendor_code.Text.Trim().PadLeft(12, '0');
                txt_recFax.Text = lb_receive_fax_time.Text.Trim();
                txt_remark.Text = lb_Remark.Text.Trim();

                txt_AppNo.Enabled = false;
                hid_id_No.Value = lb_ID_Number.Text;

                if (txt_AppNo.Text.Trim() != "")
                {
                    txt_appDate.Enabled = false;
                    txt_recFax.Enabled = false;
                    txt_Id.Enabled = false;

                }
                else
                {
                    txt_appDate.Enabled = true;
                    txt_recFax.Enabled = true;
                    txt_Id.Enabled = true;
                }


            }
        }
        catch (Exception ex)
        {

        }
    }
    private void bindVendor(string code = "")
    {

       
        try
        {
            ILDataCenterMssqlReceiveFaxDoc iLDataReceiveFaxDoc = new ILDataCenterMssqlReceiveFaxDoc();
            ILDataCenter ilObj = new ILDataCenter();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            ilObj.UserInfomation = m_userInfo;
            DataSet ds = iLDataReceiveFaxDoc.getILMS10_setReceive("", code).Result;
            iLDataReceiveFaxDoc._dataCenter.CloseConnectSQL();

            D_vendor.Items.Clear();
            if (ilObj.check_dataset(ds))
            {
                D_vendor.Items.Add("--- Select ---", "");
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    D_vendor.Items.Add(
                        new ListEditItem(dr["p10ven"].ToString().Trim() + ":" + dr["p10nam"].ToString().Trim() + "[" + dr["p10fi1"].ToString().Trim() + "]", dr["p10ven"].ToString().Trim().PadLeft(12, '0')));
                }
            }
            iLDataReceiveFaxDoc._dataCenter.CloseConnectSQL();
        }
        catch (Exception ex)
        {
        }

    }

    private void search_Date(string date)
    {
        try
        {
            ILDataCenterMssqlReceiveFaxDoc iLDataReceiveFaxDoc = new ILDataCenterMssqlReceiveFaxDoc();
            ILDataCenter ilObj = new ILDataCenter();
            DataSet ds_Date = iLDataReceiveFaxDoc.get_ilmd01_Date(date).Result;
            iLDataReceiveFaxDoc._dataCenter.CloseConnectSQL();
            if (ilObj.check_dataset(ds_Date))
            {
                DataRow dr_date = ds_Date.Tables[0].Rows[0];
                if (dr_date["SUMHQ"].ToString().Trim() == "" || dr_date["SUMHQ"].ToString().Trim() == "0")
                {
                    gv_Date.DataSource = null;
                    gv_Date.DataBind();
                    gv_time.DataSource = null;
                    gv_time.DataBind();
                    gv_cust.DataSource = null;
                    gv_cust.DataBind();
                    return;
                }

                gv_Date.DataSource = ds_Date;
                gv_Date.DataBind();

                DataSet ds_Time = iLDataReceiveFaxDoc.get_ilmd01_Hour(date).Result;
                iLDataReceiveFaxDoc._dataCenter.CloseConnectSQL();
                DataSet ds_app = iLDataReceiveFaxDoc.get_app_ilmd01(date).Result;
                iLDataReceiveFaxDoc._dataCenter.CloseConnectSQL();
                if (ilObj.check_dataset(ds_Time))
                {
                    DataTable dt_time = new DataTable();
                    dt_time.Columns.Add("FXTM_", typeof(string));
                    dt_time.Columns.Add("TIME_", typeof(string));
                    dt_time.Columns.Add("TOTALCASE_DAY", typeof(string));
                    dt_time.Columns.Add("TOTALCASE", typeof(string));

                    int countTime = 1;
                    int total_CaseDay = 0;
                    while (countTime < 13)
                    {
                        string totalCase = "0";
                        foreach (DataRow dr in ds_Time.Tables[0].Rows)
                        {

                            if (countTime.ToString() == dr["FXTM"].ToString().Trim())
                            {
                                total_CaseDay += Int16.Parse(dr["TOTALCASE"].ToString().Trim());
                                totalCase = dr["TOTALCASE"].ToString().Trim();
                                break;
                            }
                            else
                            {
                                total_CaseDay += 0;
                                totalCase = "0";

                            }

                        }
                        string time_setup = "";
                        switch (countTime.ToString())
                        {
                            case "1":
                                time_setup = "09:00 - 10:00";

                                break;
                            case "2":
                                time_setup = "10:00 - 11:00";
                                break;
                            case "3":
                                time_setup = "11:00 - 12:00";

                                break;
                            case "4":
                                time_setup = "13:00 - 14:00";

                                break;
                            case "5":
                                time_setup = "14:00 - 15:00";

                                break;
                            case "6":
                                time_setup = "15:00 - 16:00";

                                break;
                            case "7":
                                time_setup = "17:00 - 18:00";

                                break;
                            case "8":
                                time_setup = "18:00 - 19:00";

                                break;
                            case "9":
                                time_setup = "19:00 - 20:00";

                                break;
                            case "10":
                                time_setup = "21:00 - 22:00";

                                break;
                            case "11":
                                time_setup = "22:00 - 23:00";

                                break;
                            case "12":
                                time_setup = "23:00 - 24:00";

                                break;

                        }

                        dt_time.Rows.Add(time_setup, countTime.ToString(), total_CaseDay.ToString(), totalCase);
                        countTime++;
                    }

                    gv_time.DataSource = dt_time;
                    gv_time.DataBind();
                }

                if (ilObj.check_dataset(ds_app))
                {
                    gv_cust.DataSource = ds_app;
                    gv_cust.DataBind();
                }

            }

        }
        catch (Exception ex)
        {
        }

    }
    private void fn_clear()
    {
        //**  **//
        lb_oper.Text = "Insert Data";
        btn_delete.Visible = false;
        btn_add.Text = "Add";
        txt_appDate.Text = txt_date.Text;
        txt_AppNo.Text = "";
        txt_Id.Text = "";
        txt_name.Text = "";
        D_vendor.SelectedIndex = 0;
        txt_recFax.Text = "";
        rb_document.ClearSelection();
        txt_remark.Text = "";
        txt_appDate.Enabled = true;
        txt_Id.Enabled = true;
        txt_recFax.Enabled = true;
        lb_count_vendor.Text = "";
        txt_recFax.Text = m_UpdTime.ToString().Substring(0, 2) + ":" + m_UpdTime.ToString().Substring(2, 2);
        hid_id_No.Value = "";


    }




    private bool verifyBeforeSave(ref string err)
    {
        try
        {
            if (txt_appDate.Text.Trim() == "" || txt_appDate.Text.Trim() == "//")
            {
                err = "Please entry Application date.";
                return false;
            }
            //** check GNP0221 **// 
            string Error = "";
            string[] Sp_appDate = txt_appDate.Text.Trim().Split('/');
            string appDate = Sp_appDate[2] + Sp_appDate[1] + Sp_appDate[0];
            ILDataSubroutine iLDataSubroutine = new ILDataSubroutine();
            ILDataCenterMssqlReceiveFaxDoc iLDataReceiveFaxDoc = new ILDataCenterMssqlReceiveFaxDoc();
            ILDataCenterMssql CallMasterEnt = new ILDataCenterMssql();
            ILDataCenter ilObj = new ILDataCenter();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            ilObj.UserInfomation = m_userInfo;

            string date97 = "";
            iLDataSubroutine.Call_ILSR97("01", "YMD", m_userInfo.BizInit.ToString(), m_userInfo.BranchNo.ToString(), ref date97);


            bool call_GNP0221 = iLDataSubroutine.Call_GNP0221(Sp_appDate[0] + Sp_appDate[1] + Sp_appDate[2], ref Error, m_userInfo.BizInit, m_userInfo.BranchNo);
            if (Error.Trim() != "")
            {
                err = "Please verify Application date.";
                return false;
            }

            DateTime dt_Start = Convert.ToDateTime(Sp_appDate[0] + "/" + Sp_appDate[1] + "/" + Sp_appDate[2], m_DThai);
            DateTime dt_End = Convert.ToDateTime(date97.Substring(6, 2) + "/" + date97.Substring(4, 2) + "/" + date97.Substring(0, 4), m_DThai);
            if (dt_Start > dt_End)
            {
                err = "Please verify App Date ต้องไม่มากกว่าวันปัจจุบัน ";
                return false;
            }


            if (txt_Id.Text.Trim() == "" || txt_Id.Text.Trim().Length < 13)
            {
                err = "Please input ID NO. ";
                return false;
            }

            if (txt_name.Text.Trim() == "")
            {
                err = "Please input Thai Name -  Surname ";
                return false;
            }





            //*** check thai name ***//
            string ErrorMsg = "";
            bool call_GNSRNM = iLDataSubroutine.Call_GNSRNM(txt_name.Text.Trim(), "ก", "T", ref Error, ref ErrorMsg, m_userInfo.BizInit, m_userInfo.BranchNo);
            if (Error.ToString().Trim() == "Y")
            {
                err = "กรุณาใส่ชื่อลูกค้าเป็นภาษาไทย";
                return false;
            }

            if (rb_document.SelectedItem.Value == "")
            {
                err = "Please Entry receive document flag ";
                return false;
            }
            if (rb_document.SelectedItem.Value == "Y" && (txt_AppNo.Text.Trim() == ""))
            {
                err = "Complete document Please Entry Appl No. ";
                return false;
            }
            if (rb_document.SelectedItem.Value == "Y" && (txt_AppNo.Text.Trim() == ""))
            {
                err = "Incomplete document Please not entry Appl No.";
                return false;
            }
            if (rb_document.SelectedItem.Value == "N" && txt_remark.Text.Trim() == "")
            {
                err = "Incomplete document Please entry remark.";
                return false;
            }


            //*****  check fax time ****//
            int time_rec_Hr = int.Parse(txt_recFax.Text.Trim().Substring(0, 2));
            int time_rec_min = int.Parse(txt_recFax.Text.Trim().Substring(3, 2));

            if (!(time_rec_Hr >= 9 && time_rec_Hr <= 21))
            {
                err = "Please verify recieve fax (Hour)";
                return false;
            }
            if (time_rec_min >= 60)
            {
                err = "Please verify receive fax time  (Minute)";
                return false;
            }
            DateTime time_Fax = Convert.ToDateTime((time_rec_Hr).ToString() + ":" + (time_rec_min).ToString());//new DateTime(0, 0, 0, time_rec_Hr, time_rec_min, 0,""); //DateTime.ParseExact((time_rec_Hr).ToString()+(time_rec_min).ToString(), "hhmm",CultureInfo.InvariantCulture);
            if (time_Fax > DateTime.Now)
            {
                err = "Please verify receive fax time <= current time";
                return false;
            }


            if (D_vendor.SelectedItem.Value == "")
            {
                err = "Please input vendor ";
                return false;
            }

            //****  check vendor ****//

            try
            {
                DataSet ds_ven = iLDataReceiveFaxDoc.getILMS10_setReceive("", D_vendor.SelectedItem.Value.ToString()).Result;
                iLDataReceiveFaxDoc._dataCenter.CloseConnectSQL();
                if (!ilObj.check_dataset(ds_ven))
                {
                    err = "Vendor invalid. Please select vendor again.";
                    return false;
                }
            }
            catch (Exception ex)
            {
                err = "Vendor invalid. Please select vendor again.";
                return false;
            }


            if (txt_AppNo.Text.Trim() != "")
            {
                if (rb_document.SelectedValue == "N")
                {
                    err = "Please check Appl no. in case incomplete document";
                    return false;
                }
                //***  check App no. ***//
                DataSet ds_il01 = iLDataReceiveFaxDoc.get_ilms01Rec(m_userInfo.BranchApp.ToString(), txt_AppNo.Text.Trim()).Result;
                iLDataReceiveFaxDoc._dataCenter.CloseConnectSQL();
                if (!ilObj.check_dataset(ds_il01))
                {
                    err = "Not found Appl No : " + txt_AppNo.Text.Trim() + " Please Check and Try Again.";
                    return false;

                }
                else
                {
                    DataRow dr_ilms01 = ds_il01.Tables[0].Rows[0];
                    string appDateInIlms01 = dr_ilms01["p1apdt"].ToString().Trim().Substring(6, 2) + "/" +
                                             dr_ilms01["p1apdt"].ToString().Trim().Substring(4, 2) + "/" +
                                             dr_ilms01["p1apdt"].ToString().Trim().Substring(0, 4);
                    if (appDate != dr_ilms01["p1apdt"].ToString().Trim())
                    {
                        err = "Application date in application no. " + txt_AppNo.Text.Trim() + " is " + appDateInIlms01;
                        return false;
                    }

                    if (date97 == dr_ilms01["p1kdte"].ToString().Trim())
                    {
                        if (time_rec_min > int.Parse(dr_ilms01["p1ktim"].ToString()))
                        {
                            err = "Please check Receive Fax Time Again.";
                            return false;
                        }
                    }
                    // ***  check time //



                    //string brn = dr_ilms01["p1brn"].ToString();
                    //***  check insert ***//


                }

            }


        }
        catch (Exception ex)
        {
            err = "Please check data again.";
            return false;
        }
        return true;
    }


    protected void btn_add_Click(object sender, EventArgs e)
    {
        try
        {

            string err = "";
            //****  ***//
            if (!verifyBeforeSave(ref err))
            {
                lblMsgEN.Text = err;
                PopupMsg.ShowOnPageLoad = true;
                return;
            }

            if (hid_oper.Value == "EDIT")
            {
                lblConfirmMsgEN.Text = " Do you want to edit data ?";
            }
            else if (hid_oper.Value == "INSERT")
            {
                lblConfirmMsgEN.Text = " Do you want to save data ?";
            }
            else if (hid_oper.Value == "DELETE")
            {
                lblConfirmMsgEN.Text = " Do you want to delete data ?";
            }

            PopupConfirmSave.ShowOnPageLoad = true;
            return;
        }
        catch (Exception ex)
        {

        }
    }



    protected void btnConfirmSave_Click(object sender, EventArgs e)
    {
        try
        {
            saveSetTime();
        }
        catch (Exception ex)
        {

        }
    }


    private void loadDataCustomer(string appNo, string branch)
    {
        try
        {
            ILDataCenterMssqlReceiveFaxDoc iLDataReceiveFaxDoc = new ILDataCenterMssqlReceiveFaxDoc();
            rb_document.ClearSelection();
            ILDataCenter ilObj = new ILDataCenter();
            DataSet ds_01 = iLDataReceiveFaxDoc.get_ilms01_setTimeReceive(appNo, branch).Result;
            iLDataReceiveFaxDoc._dataCenter.CloseConnectSQL();
            if (!ilObj.check_dataset(ds_01))
            {
                lblMsgEN.Text = " Not found application No : " + appNo;
                PopupMsg.ShowOnPageLoad = true;
                return;
            }
            DataRow dr = ds_01.Tables[0].Rows[0];
            txt_Id.Text = dr["m00idn"].ToString().Trim();
            txt_name.Text = dr["M00TNM"].ToString().Trim() + "  " + dr["M00TSN"].ToString().Trim();
            D_vendor.Value = dr["p1vdid"].ToString().Trim().PadLeft(12, '0');
            txt_recFax.Text = DateTime.Now.ToString("HHmm");

        }
        catch (Exception ex)
        {

        }
    }
    private void saveSetTime()
    {
        ILDataCenter ilObj = new ILDataCenter();
        DataCenter dataCenter = new DataCenter();
        UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
        ilObj.UserInfomation = m_userInfo;
        int affectedRows = 0;
        try
        {
            ILDataCenterMssqlReceiveFaxDoc iLDataReceiveFaxDoc = new ILDataCenterMssqlReceiveFaxDoc();
            ILDataCenterMssql CallMasterEnt = new ILDataCenterMssql();
            string[] appDate = txt_appDate.Text.Split('/');
            string D1APDT = appDate[2] + appDate[1] + appDate[0];
            string D1SRNO = txt_AppNo.Text.Trim();
            string D1IDNO = txt_Id.Text.Trim();
            string D1ABRN = m_userInfo.BranchApp.ToString();
            string D1VNID = D_vendor.SelectedItem.Value.ToString();
            string D1FXTM = txt_recFax.Text.Trim().Substring(0, 2) + txt_recFax.Text.Trim().Substring(3, 2) + "00";
            string D1DCCM = rb_document.SelectedValue.ToString();
            string D1TNAM = txt_name.Text.Trim();
            string D1RMAK = txt_remark.Text.Trim();
            string D1UPDT = m_UpdDate.ToString();
            string D1UPTM = m_UpdTime.ToString();
            string D1UPUS = m_userInfo.Username;
            string D1PROG = "ILWEB_RFAX";
            string D1WSID = m_userInfo.LocalClient;

            string sqlUpd = iLDataReceiveFaxDoc.updateILMD01_setTime(hid_oper.Value, D1APDT, D1SRNO, D1IDNO, D1ABRN,
                                       D1VNID, D1FXTM, D1DCCM, D1TNAM, D1RMAK,
                                       D1UPDT, D1UPTM, D1UPUS, D1PROG, D1WSID, hid_id_No.Value);

            //iDB2Command cmd = new iDB2Command();
            //cmd.Parameters.Clear();
            //cmd.CommandText = sqlUpd;
            //cmd.Parameters.Add("@D1TNAM", D1TNAM);
            //cmd.Parameters.Add("@D1RMAK", D1RMAK);
            affectedRows = -1;
            try
            {
                var resDel = dataCenter.Execute(sqlUpd, CommandType.Text, true).Result;
                affectedRows = resDel.afrows;
                if (affectedRows < 0)
                {
                    Utility.WriteLogString(resDel.message.ToString(), sqlUpd);
                    dataCenter.RollbackMssql();
                    dataCenter.CloseConnectSQL();
                    lblMsgEN.Text = "Save not complete";
                    PopupMsg.ShowOnPageLoad = true;
                    return;
                }
            }
            catch (Exception ex)
            {
                Utility.WriteLog(ex);
            }

            dataCenter.CommitMssql();
            dataCenter.CloseConnectSQL();
            hid_oper.Value = "INSERT";
            lblMsgEN.Text = "Completed ";
            fn_clear();


            //search_Date(date);
            txt_date.Text = Hid_date_97.Value;
            btn_find_date_Click(null, null);
            PopupMsg.ShowOnPageLoad = true;
            return;

        }
        catch (Exception ex)
        {
            dataCenter.RollbackMssql();
            dataCenter.CloseConnectSQL();
            lblMsgEN.Text = "Save not complete";
            PopupMsg.ShowOnPageLoad = true;
            return;
        }

    }

    protected void txt_AppNo_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (txt_AppNo.Text.Trim().Length != 11)
            {
                lblMsgEN.Text = " กรุณาใส่ Application no. ให้ครบ 11 หลัก หากไม่ครบให้ใส่ 0 นำหน้า ";
                PopupMsg.ShowOnPageLoad = true;
                return;
            }

            ILDataCenter ilObj = new ILDataCenter();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            ilObj.UserInfomation = m_userInfo;
            loadDataCustomer(txt_AppNo.Text.Trim(), m_userInfo.BranchApp);
        }
        catch (Exception ex)
        {

        }
    }
    protected void btn_delete_Click(object sender, EventArgs e)
    {
        hid_oper.Value = "DELETE";
        lblConfirmMsgEN.Text = " Do you want to delete data ?";
        PopupConfirmSave.ShowOnPageLoad = true;
        return;
    }
    protected void btnConfirmCancel_Click(object sender, EventArgs e)
    {

        hid_oper.Value = "INSERT";

    }


    protected void btn_clear_Click(object sender, EventArgs e)
    {
        fn_clear();
    }
    protected void D_vendor_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ILDataCenterMssqlReceiveFaxDoc iLDataReceiveFaxDoc = new ILDataCenterMssqlReceiveFaxDoc();
            if (D_vendor.Text.Trim().Length > 12)
            {
                return;
            }
            if (D_vendor.Text.Trim().Length < 4)
            {
                lb_count_vendor.Text = "กรุณาระบุตัวอักษรอย่างน้อย 3 ตัว";
                return;
            }
            if (D_vendor.Text.Trim().Length > 3 && D_vendor.Text.Trim().Length <= 12)
            {
                ILDataCenter ilObj = new ILDataCenter();
                UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
                ilObj.UserInfomation = m_userInfo;
                DataSet ds = iLDataReceiveFaxDoc.getILMS10_setReceive(D_vendor.Text.Trim()).Result;
                iLDataReceiveFaxDoc._dataCenter.CloseConnectSQL();

                lb_count_vendor.Text = "Found " + ds.Tables[0].Rows.Count + " vendor(s)";

                D_vendor.Items.Clear();
                if (ilObj.check_dataset(ds))
                {
                    D_vendor.Items.Add("--- Select ---", "");
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        D_vendor.Items.Add(
                            new ListEditItem(dr["p10ven"].ToString().Trim() + ":" + dr["p10nam"].ToString().Trim() + "[" + dr["p10fi1"].ToString().Trim() + "]", dr["p10ven"].ToString().Trim().PadLeft(12, '0')));
                    }
                }
            }
        }
        catch (Exception ex)
        {

        }
    }
}