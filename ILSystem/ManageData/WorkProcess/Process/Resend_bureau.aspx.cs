using EB_Service.Commons;
//using EB_Service.ProxySecurity;
using ILSystem.App_Code.BLL.DataCenter;
using ILSystem.App_Code.Commons;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ManageData_WorkProcess_Resend_bureau : System.Web.UI.Page
{
    private DateTimeFormatInfo m_DThai = new CultureInfo("th-TH", false).DateTimeFormat;
    private ulong m_UpdDate = Convert.ToUInt32(DateTime.Now.ToString("yyyyMMdd"));
    private ulong m_UpdTime = Convert.ToUInt32(DateTime.Now.ToString("HHmmss"));
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            search_customer();
        }
    }
    private void search_customer()
    {
        try
        {
            ILDataSubroutine iLDataSubroutine = new ILDataSubroutine();
            ILDataCenterResendBureau iLDataCenterResend = new ILDataCenterResendBureau();
            ILDataCenter ilObj = new ILDataCenter();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            ilObj.UserInfomation = m_userInfo;

            string date97 = "";
            iLDataSubroutine.Call_ILSR97("01", "YMD", m_userInfo.BizInit.ToString(), m_userInfo.BranchNo.ToString(), ref date97);
            //ilObj.CloseConnectioDAL();

            string date_forSearch = date97.Substring(2, 6);
            DataSet ds = iLDataCenterResend.get_resend_bureau(date_forSearch, m_userInfo.BranchApp);
            if (ilObj.check_dataset(ds))
            {
                gv_cust.DataSource = ds.Tables[0];
                gv_cust.DataBind();
            }
            else
            {
                gv_cust.DataSource = null;
                gv_cust.DataBind();
            }

        }
        catch (Exception ex)
        {

        }
    }

    protected void btn_refresh_Click(object sender, EventArgs e)
    {
        try
        {
            lb_msg.Text = "";
            search_customer();
        }
        catch (Exception ex)
        {

        }
    }



    protected void gv_cust_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            hid_brn.Value = "";
            hid_appNo.Value = "";
            hid_nameCust.Value = "";
            hid_IDCust.Value = "";

            int dataItem = int.Parse(e.CommandArgument.ToString());

            if (e.CommandName.ToString() == "Sel")
            {
                Label lb_Branch = (Label)gv_cust.Rows[dataItem].FindControl("lb_brn_code");
                Label lb_AppNo = (Label)gv_cust.Rows[dataItem].FindControl("lb_AppNo");
                Label lb_ID = (Label)gv_cust.Rows[dataItem].FindControl("lb_ID");
                Label lb_name = (Label)gv_cust.Rows[dataItem].FindControl("lb_name");
                Label lb_Surname = (Label)gv_cust.Rows[dataItem].FindControl("lb_Surname");
                Label lb_AppDate = (Label)gv_cust.Rows[dataItem].FindControl("lb_AppDate");
                Label lb_brn_code = (Label)gv_cust.Rows[dataItem].FindControl("lb_brn_code");
                Label lb_csn = (Label)gv_cust.Rows[dataItem].FindControl("lb_csn");
                Label lb_bdt = (Label)gv_cust.Rows[dataItem].FindControl("lb_bdt");
                Label lb_gnb2td = (Label)gv_cust.Rows[dataItem].FindControl("lb_gnb2td");
                Label lb_ebc = (Label)gv_cust.Rows[dataItem].FindControl("lb_ebc");

                hid_brn.Value = lb_Branch.Text.Trim();
                hid_appNo.Value = lb_AppNo.Text.Trim();
                hid_nameCust.Value = lb_name.Text.Trim() + " " + lb_Surname.Text.Trim();
                hid_IDCust.Value = lb_ID.Text.Trim();

                lblConfirmMsgEn.Text = "Do you want to resend bureau AppNo : " + lb_AppNo.Text;
                PopupConfirmSave.ShowOnPageLoad = true;
                return;



            }
        }
        catch (Exception ex)
        {
            hid_brn.Value = "";
            hid_appNo.Value = "";
            hid_nameCust.Value = "";
            hid_IDCust.Value = "";
        }
    }


    private void resendBureau(string appNo, string brn)
    {
        try
        {
            bool resBureau = false;
            string resNCB = "";
            string detail = "";
            ILDataCenter ilObj = new ILDataCenter();
            ILDataSubroutine iLDataSubroutine = new ILDataSubroutine();
            ILDataCenterResendBureau iLDataCenterResend = new ILDataCenterResendBureau();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            ilObj.UserInfomation = m_userInfo;

            string date97 = "";
            iLDataSubroutine.Call_ILSR97("01", "YMD", m_userInfo.BizInit.ToString(), m_userInfo.BranchNo.ToString(), ref date97);
            //ilObj.CloseConnectioDAL();

            if (date97.Trim() == "")
            {
                //ilObj.CloseConnectioDAL();
                lb_msg.Text = " ERROR,Please try again";

            }

            iLDataCenterResend.resendBureau(ilObj, date97, appNo, brn, ref resBureau, ref resNCB, ref detail);
            if (!resBureau)
            {
                lb_msg.Text = "App No. " + appNo + " Resend incomplete :  ";
                lb_msg.ForeColor = System.Drawing.Color.Red;
            }
            else if (resBureau && resNCB.Trim() != "P")
            {
                lb_msg.Text = "App No. " + appNo + " Resend completed :  " + detail + "(" + resNCB + ")";
                lb_msg.ForeColor = System.Drawing.Color.Blue;

                if (resNCB.Trim() == "B" || resNCB.Trim() == "R" || resNCB.Trim() == "O")
                {

                    string idLetter = hid_IDCust.Value.Trim();
                    string nameLetter = hid_nameCust.Value.Trim();
                    string URL_setting = WebConfigurationManager.AppSettings["Link_ChangeCust"].ToString() + "?param5=" + idLetter + "&param4=" + nameLetter + "&param3=" + appNo.Trim().PadLeft(11, '0') + "&param2=" + m_userInfo.BranchApp.ToString() + "&param1=IL&UserName=" + m_userInfo.Username + "&Password=" + HttpUtility.UrlEncode(Utility.EncryptPassWord(m_userInfo.Password));
                    string ScriptNCB = "window.open('" + URL_setting + "','Address_Reject','width=900,height=550,left=45,top=0,scrollbars=yes,resizable=yes')";

                    ScriptManager.RegisterStartupScript(this, GetType(), "script_NCB_", ScriptNCB, true);
                }


                //search_customer();
            }
            else if (resBureau && resNCB.Trim() == "P")
            {
                lb_msg.Text = "App No. " + appNo + " Resend completed : " + detail + "(" + resNCB + ")";
                lb_msg.ForeColor = System.Drawing.Color.Blue;

            }
            search_customer();


        }
        catch (Exception ex)
        {
            lb_msg.Text = " ERROR,Please try again";
        }

        //try 
        //{
        //    if (app != "" && brn != "") 
        //    {
        //        //*** check from ilms01 ***//
        //        ILDataCenter ilObj = new ILDataCenter();
        //        DataSet ds_01 = ilObj.checkDataResendBureau(app, brn);

        //        if(ilObj.check_dataset(ds_01))
        //        {
        //            DataRow dr_01 = ds_01.Tables[0].Rows[0];
        //            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
        //            ilObj.UserInfomation = m_userInfo;
        //            string bureau_prm = "";
        //            string ErrorCode = "";
        //            string Error = "";

        //            bool call_GNSR69 = ilObj.Call_GNSR69("IL", m_userInfo.BranchApp.ToString().Trim(), dr_01["P1APNO"].ToString().Trim(),dr_01["m00idn"].ToString().Trim(),dr_01["m00csn"].ToString(),
        //                                                  dr_01["M00TNM"].ToString().Trim() + " " + dr_01["M00TNM"].ToString().Trim(),
        //                                                  dr_01["M00BDT"].ToString().Trim(), "",
        //                                                  ref bureau_prm, ref ErrorCode, ref Error, m_userInfo.BizInit, m_userInfo.BranchNo);
        //            ilObj.CloseConnectioDAL();

        //            bool save_76 = false;
        //            DataSet ds_76 = ilObj.getGNMS76("IL", dr_01["P1APNO"].ToString().Trim(), dr_01["P1BRN"].ToString().Trim());
        //            if (ilObj.check_dataset(ds_76)) 
        //            {
        //                save_76 = true;
        //            }
        //            //** ilms01hs **//

        //            iDB2Command cmd = new iDB2Command();
        //            cmd.Parameters.Clear();
        //            cmd.CommandText = ilObj.InsertILMS01HS_autoPay(m_UpdDate.ToString(), m_UpdTime.ToString(), m_userInfo.Username, m_userInfo.LocalClient, dr_01["P1APNO"].ToString().Trim(), dr_01["P1BRN"].ToString().Trim());

        //            int res_01HS = ilObj.ExecuteNonQuery(cmd);
        //            if (res_01HS == -1)
        //            {
        //                ilObj.RollbackDAL();
        //                ilObj.CloseConnectioDAL();
        //                lb_msg.Text = "Resend bureau not success !!";
        //                lb_msg.ForeColor = System.Drawing.Color.Red;

        //                return;
        //            }
        //            if (bureau_prm != "C" && save_76) 
        //            {
        //                // update gnms76
        //                cmd.Parameters.Clear();
        //                cmd.CommandText = ilObj.updateGNMS76(bureau_prm, "IL", m_userInfo.BranchApp, app);
        //                int res_gnms76 = ilObj.ExecuteNonQuery(cmd);
        //                if (res_gnms76 == -1)
        //                {
        //                    ilObj.RollbackDAL();
        //                    ilObj.CloseConnectioDAL();
        //                    lb_msg.Text = "Resend bureau not success !!";
        //                    lb_msg.ForeColor = System.Drawing.Color.Red;

        //                    return;
        //                }

        //            }

        //            if (bureau_prm == "B" || bureau_prm == "R" || bureau_prm == "O" ||  bureau_prm == "S" ||
        //                bureau_prm == "L")
        //            {
        //                // insert note ilms38
        //                string res_code = "";
        //                if (bureau_prm == "B") { res_code = "BL3"; }
        //                if (bureau_prm == "R" || bureau_prm == "O") { res_code = "IL3"; }
        //                if (bureau_prm == "S") { res_code = "LL9"; }
        //                if (bureau_prm == "L") { res_code = "IL7"; }

        //                DataSet ds_25 = ilObj.getResultCode();


        //                //inser csms11wk
        //            }




        //            ilObj.CommitDAL();
        //            ilObj.CloseConnectioDAL();




        //        }

        //    }    
        //}
        //catch(Exception ex)
        //{

        //}
    }

    protected void btnConfirmSave_Click(object sender, EventArgs e)
    {
        resendBureau(hid_appNo.Value, hid_brn.Value);
    }
    protected void btnConfirmCancel_Click(object sender, EventArgs e)
    {

    }
}