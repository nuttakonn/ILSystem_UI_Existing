using DevExpress.Web.ASPxEditors;
using EB_Service.DAL;
using ILSystem.App_Code.Commons;
using ILSystem.App_Code.BLL.DataCenter;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using ILSystem.App_Code.BLL.Integrate;
using ILSystem.App_Code.Model.NOTEAPI;
using EB_Service.Commons;

public partial class ManageData_WorkProcess_ILNormal : System.Web.UI.Page
{
    private DateTimeFormatInfo m_DThai = new CultureInfo("th-TH", false).DateTimeFormat;
    private ulong m_UpdDate = Convert.ToUInt32(DateTime.Now.ToString("yyyyMMdd"));
    private ulong m_UpdTime = Convert.ToUInt32(DateTime.Now.ToString("HHmmss"));
    //ManageData_WorkProcess_UserControl_UC_Verify_Call uc_ = new ManageData_WorkProcess_UserControl_UC_Verify_Call();
    //ManageData_WorkProcess_UserControl_UC_Product_Search uc1_ = new ManageData_WorkProcess_UserControl_UC_Product_Search();
    //ManageData_WorkProcess_UserControl_UC_Judgment uc2_ = new ManageData_WorkProcess_UserControl_UC_Judgment();
    //ManageData_WorkProcess_UserControl_UC_TCL uc3_ = new ManageData_WorkProcess_UserControl_UC_TCL(); 
    ILDataCenterMssql iLDataCenterSQL;
    protected void Page_Load(object sender, EventArgs e)
    {

        if (IsCallback)
        {
            Thread.Sleep(500);
        }

        UC_Judgment.getDataInterview += new ManageData_WorkProcess_UserControl_UC_Judgment.ManageData_WorkProcess_UserControl_UC_Judgment_CallDelegate(UC_Judgment_getDataInterview);
        UC_Judgment.getDataKESSAI += new ManageData_WorkProcess_UserControl_UC_Judgment.ManageData_WorkProcess_UserControl_UC_Judgment_CallDelegate(UC_Judgment_getDataKESSAI);
        UC_Judgment.changeTabToProduct += new ManageData_WorkProcess_UserControl_UC_Judgment.ManageData_WorkProcess_UserControl_UC_Judgment_CallDelegate(UC_Judgment_changeTabToProduct);

        UC_verify.getDataCust_IN += new ManageData_WorkProcess_UserControl_UC_Verify_Call.ManageData_WorkProcess_UserControl_UC_Verify_CallDelegate(UC_Verify_getDataCust_IN);
        UC_verify.getDataTO_IN += new ManageData_WorkProcess_UserControl_UC_Verify_Call.ManageData_WorkProcess_UserControl_UC_Verify_CallDelegate(UC_Verify_getDataTO_IN);
        UC_verify.getDataTH_IN += new ManageData_WorkProcess_UserControl_UC_Verify_Call.ManageData_WorkProcess_UserControl_UC_Verify_CallDelegate(UC_Verify_getDataTH_IN);
        UC_verify.getDataTM_IN += new ManageData_WorkProcess_UserControl_UC_Verify_Call.ManageData_WorkProcess_UserControl_UC_Verify_CallDelegate(UC_Verify_getDataTM_IN);
        UC_verify.getDataTE_IN += new ManageData_WorkProcess_UserControl_UC_Verify_Call.ManageData_WorkProcess_UserControl_UC_Verify_CallDelegate(UC_Verify_getDataTE_IN);

        UC_verify.getDataCust_KE += new ManageData_WorkProcess_UserControl_UC_Verify_Call.ManageData_WorkProcess_UserControl_UC_Verify_CallDelegate(UC_Verify_getDataCust_KE);
        UC_verify.getDataTO_KE += new ManageData_WorkProcess_UserControl_UC_Verify_Call.ManageData_WorkProcess_UserControl_UC_Verify_CallDelegate(UC_Verify_getDataTO_KE);
        UC_verify.getDataTH_KE += new ManageData_WorkProcess_UserControl_UC_Verify_Call.ManageData_WorkProcess_UserControl_UC_Verify_CallDelegate(UC_Verify_getDataTH_KE);
        UC_verify.getDataTM_KE += new ManageData_WorkProcess_UserControl_UC_Verify_Call.ManageData_WorkProcess_UserControl_UC_Verify_CallDelegate(UC_Verify_getDataTM_KE);
        UC_verify.getDataTE_KE += new ManageData_WorkProcess_UserControl_UC_Verify_Call.ManageData_WorkProcess_UserControl_UC_Verify_CallDelegate(UC_Verify_getDataTE_KE);

        UC_Product.changeTabToTCL += new ManageData_WorkProcess_UserControl_UC_Product_Search.ManageData_WorkProcess_UserControl_UC_Product_Search_CallDelegate(UC_Product_changeTabToTCL);

        E_idcard.Text = Request.QueryString["param1"];
        E_brn.Text = Request.QueryString["param2"];
        E_appno.Text = Request.QueryString["param3"];
        G_mode.Text = Request.QueryString["param4"];

        btn_pending.Visible = true;
        if (G_mode.Text == "KESSAI" || G_mode.Text == "TCL0")
        {
            //btn_pending.Visible = false;
            Label lbl = ASPxRoundPanel1.FindControl("lb_header") as Label;
            if (lbl != null)
            {
                lbl.Text = "KESSAI";
            }

            if (G_mode.Text == "TCL0")
            {
                tabDetail.TabPages.FindByName("View_Customer").ClientEnabled = false;
                tabDetail.TabPages.FindByName("Verify_Call").ClientEnabled = false;
                tabDetail.TabPages.FindByName("Product").ClientEnabled = false;
                tabDetail.TabPages.FindByName("TCL").ClientEnabled = false;
            }
        }



        if (Page.IsPostBack)
            return;

        ILDataCenter busobj = new ILDataCenter();
        ILDataSubroutine iLDataSubroutine = new ILDataSubroutine();
        UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
        busobj.UserInfomation = m_userInfo;
        DataSet DS = new DataSet();

        string AppDate = "";
        iLDataSubroutine.Call_ILSR97("01", "YMD", m_userInfo.BizInit.ToString(), m_userInfo.BranchNo.ToString(), ref AppDate);
        if (AppDate.Trim() != "")
        {
            G_date97.Text = AppDate.ToString().Trim();
        }

        Load_Main_Data();
    }

    void Load_Main_Data()
    {

        ILDataCenter busobj = new ILDataCenter();
        UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
        busobj.UserInfomation = m_userInfo;
        DataSet DS = new DataSet();
        DataCenter dataCenter = new DataCenter();
        //  "gnb2td||trim(trim(m00tnm)||' '||trim(m00tsn)) as Name, p1kusr as Key_Step1_by, " + bak 20241101 
        var result = dataCenter.GetDataset<DataSet>($@"select cg.IDCard as IDNO, p1brn as Branch, p1apno as App_No, 
            SUBSTRING(Cast(p1apdt as nvarchar),7,2)+'/'+SUBSTRING(Cast(p1apdt as nvarchar),5,2)+'/'+SUBSTRING(Cast(p1apdt as nvarchar),1,4) as App_Date, 
         gc.DescriptionTHAI+trim(trim(cg.NameInTHAI)+' '+trim(cg.SurnameInTHAI)) as Name, trim(cg.NameInTHAI) as firstName ,trim(cg.SurnameInTHAI) as lastName  ,p1kusr as Key_Step1_by, 
            w5cusr as I_Type, 
            case when w5fvto = 'Y' then w5ousr else '' end I_TO, 
            case when w5fvto = 'Y' then w5oaus else '' end K_TO, 
            case when w5fvth = 'Y' then w5husr else '' end I_TH, 
            case when w5fvth = 'Y' then w5haus else '' end K_TH, 
            case when w5fvtm = 'Y' then w5musr else '' end I_TM, 
            case when w5fvtm = 'Y' then w5maus else '' end K_TM, 
            case when w5fvte = 'Y' then w5eusr else '' end I_TE, 
            case when w5fvte = 'Y' then w5eaus else '' end K_TE, 
            m13cru as I_JUD, w5caus as K_Type, m13aus as K_JUD, 
            case when trim(SUBSTRING(Cast(p1fill as nvarchar),26,2)) <> '' then p1crcd else '' end as I_TCL, '' as K_TCL, 
            case when SUBSTRING(Cast(p1fill as nvarchar),25,1) = '1' then 'KEYSTEP1' 
            when SUBSTRING(Cast(p1fill as nvarchar),25,1) = '2' then 'INTERVIEW' 
            when SUBSTRING(Cast(p1fill as nvarchar),25,1) = '3' then 'KESSAI' 
            when SUBSTRING(Cast(p1fill as nvarchar),25,1) = '4' then 'RETURN_CASE' else '' end as Status,  
            p1resn as Pending, 
            p1apdt, cg.CISNumber as m00csn,p1aprj,m13bdt, 
            m13rkf as risk ,P1LTYP as LoanType 
            from AS400DB01.ILOD0001.ilms01 
            left join CustomerDB01.CustomerInfo.CustomerGeneral cg on(p1csno = cg.CISNumber )-- and  m00sts = '') 
            left join GeneralDB01.GeneralInfo.GeneralCenter gc on(CAST(cg.TitleID as nvarchar) = gc.ID and gc.[Type] ='TitleID') 
            left join AS400DB01.ILOD0001.ilwk05 on(p1brn = w5brn and p1apno = w5apno) 
            left join AS400DB01.CSOD0001.csms13 on(m13app = 'IL' and m13csn = p1csno and m13brn = p1brn and m13apn = p1apno) 
            where p1brn = {E_brn.Text.Trim()} and p1apno = {E_appno.Text.Trim()} and p1appt = 01
            order by p1updt,p1uptm desc",CommandType.Text).Result;
        DS = result.data;
        //DS = busobj.RetriveAsDataSet("select m00idn as IDNO, p1brn as Branch, p1apno as App_No, " +
        //    "substr(p1apdt,7,2)||'/'||substr(p1apdt,5,2)||'/'||substr(p1apdt,1,4) as App_Date, " +
        //  "gnb2td||trim(trim(m00tnm)||' '||trim(m00tsn)) as Name, trim(m00tnm) as firstName ,trim(m00tsn) as lastName  ,p1kusr as Key_Step1_by, " +
        //    "w5cusr as I_Type, " +
        //    "case when w5fvto = 'Y' then w5ousr else '' end I_TO, " +
        //    "case when w5fvto = 'Y' then w5oaus else '' end K_TO, " +
        //    "case when w5fvth = 'Y' then w5husr else '' end I_TH, " +
        //    "case when w5fvth = 'Y' then w5haus else '' end K_TH, " +
        //    "case when w5fvtm = 'Y' then w5musr else '' end I_TM, " +
        //    "case when w5fvtm = 'Y' then w5maus else '' end K_TM, " +
        //    "case when w5fvte = 'Y' then w5eusr else '' end I_TE, " +
        //    "case when w5fvte = 'Y' then w5eaus else '' end K_TE, " +
        //    "m13cru as I_JUD, w5caus as K_Type, m13aus as K_JUD, " +
        //    "case when trim(substr(p1fill,26,2)) <> '' then p1crcd else '' end as I_TCL, '' as K_TCL, " +
        //    "case when substr(p1fill,25,1) = '1' then 'KEYSTEP1' " +
        //    "when substr(p1fill,25,1) = '2' then 'INTERVIEW' " +
        //    "when substr(p1fill,25,1) = '3' then 'KESSAI' " +
        //    "when substr(p1fill,25,1) = '4' then 'RETURN_CASE' else '' end as Status,  " +
        //    "p1resn as Pending, " +
        //    "p1apdt, m00csn,p1aprj,m13bdt, " +
        //    "m13rkf as risk ,P1LTYP as LoanType " +
        //    "from ilms01 " +
        //    "left join csms00 on(p1csno = m00csn and m00sts = '') " +
        //    "left join gnmb20 on(m00ttl = gnb2tc) " +
        //    "left join ilwk05 on(p1brn = w5brn and p1apno = w5apno) " +
        //    "left join csms13 on(m13app = 'IL' and m13csn = p1csno and m13brn = p1brn and m13apn = p1apno) " +
        //    "where p1brn=" + E_brn.Text.Trim() + " and p1apno = " + E_appno.Text.Trim() + " and p1appt = '01' " +
        //    "order by p1updt||p1uptm desc ");

        if (DS != null)
        {
            foreach (DataRow dr in DS.Tables[0].Rows)
            {
                G_appdate.Text = dr["p1apdt"].ToString().Trim();
                E_appdate.Text = dr["App_Date"].ToString().Trim();
                G_CSN.Text = dr["m00csn"].ToString().Trim();
                E_name.Text = dr["name"].ToString().Trim();
                E_keyin.Text = dr["Key_Step1_by"].ToString().Trim();
                E_itype.Text = dr["I_Type"].ToString().Trim();
                E_ito.Text = dr["I_TO"].ToString().Trim();
                E_ith.Text = dr["I_TH"].ToString().Trim();
                E_itm.Text = dr["I_TM"].ToString().Trim();
                E_ite.Text = dr["I_TE"].ToString().Trim();
                E_ijud.Text = dr["I_JUD"].ToString().Trim();
                E_itcl.Text = dr["I_TCL"].ToString().Trim();
                E_ktype.Text = dr["K_Type"].ToString().Trim();
                E_kto.Text = dr["K_TO"].ToString().Trim();
                E_kth.Text = dr["K_TH"].ToString().Trim();
                E_ktm.Text = dr["K_TM"].ToString().Trim();
                E_kte.Text = dr["K_TE"].ToString().Trim();
                E_kjud.Text = dr["K_JUD"].ToString().Trim();
                E_ktcl.Text = dr["K_TCL"].ToString().Trim();
                L_message.Text = dr["p1aprj"].ToString().Trim() == "PD" ? "Pending Case" : "";

                //pact 20170802 get risk flag
                E_risk.Text = dr["risk"].ToString().Trim();

                // 20231212 Risk flag Pep From  PepsAPI
                var firstName = dr["firstName"].ToString().Trim();
                var lastName = dr["lastName"].ToString().Trim();
                var checkPEP = CheckPEPsStatus(firstName, lastName);
                if (checkPEP == "PEP") E_risk.Text = "PEP";

                if (dr["Status"].ToString().Trim() == "RETURN_CASE")
                {
                    L_message.Text = "Return from KESSAI";
                }

                G_birthdate.Text = dr["m13bdt"].ToString().Trim();
                hid_loan_type.Value = dr["LoanType"].ToString().Trim();
            }
            DS.Clear();
        }
    }

    //***   delegate for user control  ***//
    void UC_Product_changeTabToTCL(string data)
    {
        if (data == "PASS")
        {
            UC_TCL.Visible = true;
            tabDetail.ActiveTabPage = tabDetail.TabPages.FindByName("TCL");
            UC_TCL.Visible = true;
            UC_TCL.CSN = G_CSN.Text.Trim();
            UC_TCL.AppNo = E_appno.Text;
            UC_TCL.BrnNo = E_brn.Text;
            UC_TCL.Status = G_mode.Text;
            UC_TCL.AppDate = G_appdate.Text.Trim();
            UC_TCL.IDNO = E_idcard.Text.Trim();
            UC_TCL.date97 = G_date97.Text.Trim();
            UC_TCL.birthdate = G_birthdate.Text.Trim();
            UC_TCL.loantyp = hid_loan_type.Value;
            UC_TCL.bindData();
        }
    }

    //***   delegate for user control  ***//
    void UC_Judgment_changeTabToProduct(string data)
    {
        if (data == "PASS")
        {
            UC_Product.Visible = true;
            tabDetail.ActiveTabPage = tabDetail.TabPages.FindByName("Product");
            UC_Product.CSN = G_CSN.Text.Trim();
            UC_Product.AppNo = E_appno.Text;
            UC_Product.BrnNo = E_brn.Text;
            UC_Product.Status = G_mode.Text;
            UC_Product.AppDate = G_appdate.Text.Trim();
            UC_Product.date97 = G_date97.Text.Trim();
            UC_Product.loantyp = hid_loan_type.Value;
            UC_Product.bindData();
        }
        else if (data == "N_KESSAI")
        {
            Response.Redirect("IL_List_Kessai.aspx");

        }
        else if (data == "N_INTERVIEW")
        {
            Response.Redirect("IL_List_Interview.aspx");
        }
    }
    void UC_Judgment_getDataInterview(string data)
    {
        E_ijud.Text = data;

    }
    void UC_Judgment_getDataKESSAI(string data)
    {
        E_kjud.Text = data;

    }


    void UC_Verify_getDataCust_IN(string data)
    {
        E_ktype.Text = "";
        E_itype.Text = data;
        E_ijud.Text = "";
        Load_Main_Data();

    }

    void UC_Verify_getDataTO_IN(string data)
    {
        E_kto.Text = "";
        E_ito.Text = data;
        E_ijud.Text = "";
    }
    void UC_Verify_getDataTH_IN(string data)
    {
        E_kth.Text = "";
        E_ith.Text = data;
        E_ijud.Text = "";
    }
    void UC_Verify_getDataTM_IN(string data)
    {
        E_ktm.Text = "";
        E_itm.Text = data;
        E_ijud.Text = "";
    }
    void UC_Verify_getDataTE_IN(string data)
    {
        E_kte.Text = "";
        E_ite.Text = data;
        E_ijud.Text = "";
    }
    void UC_Verify_getDataCust_KE(string data)
    {

        E_ktype.Text = data;
    }

    void UC_Verify_getDataTO_KE(string data)
    {

        E_kto.Text = data;
    }
    void UC_Verify_getDataTH_KE(string data)
    {

        E_kth.Text = data;
    }
    void UC_Verify_getDataTM_KE(string data)
    {

        E_ktm.Text = data;
    }
    void UC_Verify_getDataTE_KE(string data)
    {

        E_kte.Text = data;
    }

    //*** **********************************    
    protected void btn_loadCustomer_Click(object sender, EventArgs e)
    {
        L_message_loadCust.Text = "";
        ILDataCenter busobj = new ILDataCenter();
        EB_Service.DAL.DataCenter dataCenter = new DataCenter();
        UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
        busobj.UserInfomation = m_userInfo;
        ILE0222 iLE0222  = new ILE0222();

        //DataSet DS = busobj.CALL_CSE0222A(E_idcard.Text.Trim(), E_brn.Text.Trim(), E_appno.Text.Trim(), m_userInfo.BizInit , m_userInfo.BranchNo);
        DataSet DS = iLE0222.Call_ILE0222(dataCenter, E_idcard.Text.Trim());
       // busobj.CloseConnectioDAL();
        //DataSet DS = new DataSet();
        if (DS != null && DS.Tables.Count > 0)
        {
            Session["ds_gridviewbyapp"] = DS;
            G_viewbyapp.DataSource = DS;
            G_viewbyapp.DataBind();
            if (G_viewbyapp.Rows.Count == 0)
            {
                //L_message.Text = "Data not found";
                L_message_loadCust.Text = "Data not found";
                return;
            }
        }
    }

    protected void btn_loadStatus_Click(object sender, EventArgs e)
    {
        L_message_LoadStatus.Text = "";
        ILDataCenter busobj = new ILDataCenter();
        EB_Service.DAL.DataCenter dataCenter = new DataCenter();
        UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
        busobj.UserInfomation = m_userInfo;
        ILE0221 iLE0221 = new ILE0221();
        //DataSet DS = busobj.CALL_CSE0221A(E_idcard.Text.Trim(), E_appno.Text.Trim(), m_userInfo.BizInit, m_userInfo.BranchNo);
        DataSet DS = iLE0221.Call_ILE0221(dataCenter, E_idcard.Text.Trim());
        // busobj.CloseConnectioDAL();
        if (DS != null && DS.Tables.Count > 0)
        {
            Session["ds_gridviewbystatus"] = DS;
            G_viewbystatus.DataSource = DS;
            G_viewbystatus.DataBind();
            if (G_viewbystatus.Rows.Count == 0)
            {
                //L_message.Text = "Data not found";
                L_message_LoadStatus.Text = "Data not found";
                return;
            }
        }
    }

    protected void G_viewbyapp_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        L_message_viewcust.Text = "";
        DataSet ds_grid = (DataSet)Session["ds_gridviewbyapp"];
        ILDataSubroutine iLDataSubroutine = new ILDataSubroutine();
        DataRow dr = ds_grid.Tables[0].Rows[(G_viewbyapp.PageIndex * Convert.ToInt16(G_viewbyapp.PageSize)) + e.NewSelectedIndex];

        if ((dr[0].ToString().Trim() == "") || (dr[1].ToString().Trim() == "") || (dr[2].ToString().Trim() == ""))
        {
            L_message_viewcust.Text = "Wrong selected record";
            return;
        }

        ILDataCenter busobj = new ILDataCenter();
        UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
        busobj.UserInfomation = m_userInfo;

        string group = dr[0].ToString().Trim(), desc = dr[1].ToString().Trim(), business = dr[2].ToString().Trim();
        if (group.ToString().Trim().Substring(0, 1) != "T")
        {
            desc = "";
        }
        //DataSet DS = busobj.CALL_CSE0222B(E_idcard.Text.Trim(), E_brn.Text.Trim(), E_appno.Text.Trim(),
        //                                  group.ToString(), desc.ToString(), business.ToString(),
        //                                  m_userInfo.BizInit, m_userInfo.BranchNo);

        DataSet DS = iLDataSubroutine.CALL_ILE02222(E_idcard.Text.Trim(), group.ToString(), desc.ToString(), business.ToString(),  m_userInfo.BizInit, m_userInfo.BranchNo);
        //  busobj.CloseConnectioDAL();
        if (DS != null && DS.Tables.Count > 0)
        {
            Session["ds_gridviewbyapp_detail"] = DS;
            G_viewbyapp_detail.DataSource = DS;
            G_viewbyapp_detail.DataBind();
            if (G_viewbyapp_detail.Rows.Count == 0)
            {
                L_message_viewcust.Text = "Not found detail";
                return;
            }
        }
    }

    protected void G_viewbystatus_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        L_message_viewcust.Text = "";
        DataSet ds_grid = (DataSet)Session["ds_gridviewbystatus"];
        EB_Service.DAL.DataCenter dataCenter = new DataCenter();
        DataRow dr = ds_grid.Tables[0].Rows[(G_viewbyapp.PageIndex * Convert.ToInt16(G_viewbyapp.PageSize)) + e.NewSelectedIndex];

        if ((dr[0].ToString().Trim() == "") || (dr[1].ToString().Trim() == "") || (dr[2].ToString().Trim() == ""))
        {
            L_message_viewcust.Text = "Wrong selected record";
            return;
        }

        ILDataCenter busobj = new ILDataCenter();
        UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
        busobj.UserInfomation = m_userInfo;

        string group = dr[0].ToString().Trim(), desc = dr[1].ToString().Trim(), business = dr[2].ToString().Trim();

        //DataSet DS = busobj.CALL_CSE0221B(group.ToString(), desc.ToString(), business.ToString(), m_userInfo.BizInit, m_userInfo.BranchNo);

        //  DataSet DS = busobj.CALL_ILE02211(group.ToString(), desc.ToString(), business.ToString(), m_userInfo.BizInit, m_userInfo.BranchNo);
        string sql = $@"EXEC [AS400DB01].[ILOD0001].[sp_GetCustomerByStatus] N'{group.ToString()}', N'{desc.ToString()}', N'{business.ToString()}' ";
        DataSet DS = dataCenter.GetDataset<DataTable>(sql, CommandType.Text).Result.data;
        if (DS != null && DS.Tables.Count > 0)
        {
            DataTable Table1 = DS.Tables["Table1"];
            DS.Tables.Remove(Table1);
            Session["ds_gridviewbystatus_detail"] = DS;
            G_viewbystatus_detail.DataSource = DS;
            G_viewbystatus_detail.DataBind();
            if (G_viewbystatus_detail.Rows.Count == 0)
            {
                L_message_viewcust.Text = "Not found detail";
                return;
            }
        }
    }

    protected void tabDetail_ActiveTabChanged(object source, DevExpress.Web.ASPxTabControl.TabControlEventArgs e)
    {
        //UC_Judgment.getDataInterview += new ManageData_WorkProcess_UserControl_UC_Judgment.ManageData_WorkProcess_UserControl_UC_Judgment_CallDelegate(UC_Judgment_getDataInterview);
        //UC_Judgment.getDataKESSAI += new ManageData_WorkProcess_UserControl_UC_Judgment.ManageData_WorkProcess_UserControl_UC_Judgment_CallDelegate(UC_Judgment_getDataKESSAI);
        //UC_Judgment.changeTabToProduct += new ManageData_WorkProcess_UserControl_UC_Judgment.ManageData_WorkProcess_UserControl_UC_Judgment_CallDelegate(UC_Judgment_changeTabToProduct);

        //UC_verify.getDataCust_IN += new ManageData_WorkProcess_UserControl_UC_Verify_Call.ManageData_WorkProcess_UserControl_UC_Verify_CallDelegate(UC_Verify_getDataCust_IN);
        //UC_verify.getDataTO_IN += new ManageData_WorkProcess_UserControl_UC_Verify_Call.ManageData_WorkProcess_UserControl_UC_Verify_CallDelegate(UC_Verify_getDataTO_IN);
        //UC_verify.getDataTH_IN += new ManageData_WorkProcess_UserControl_UC_Verify_Call.ManageData_WorkProcess_UserControl_UC_Verify_CallDelegate(UC_Verify_getDataTH_IN);
        //UC_verify.getDataTM_IN += new ManageData_WorkProcess_UserControl_UC_Verify_Call.ManageData_WorkProcess_UserControl_UC_Verify_CallDelegate(UC_Verify_getDataTM_IN);
        //UC_verify.getDataTE_IN += new ManageData_WorkProcess_UserControl_UC_Verify_Call.ManageData_WorkProcess_UserControl_UC_Verify_CallDelegate(UC_Verify_getDataTE_IN);

        //UC_verify.getDataCust_KE += new ManageData_WorkProcess_UserControl_UC_Verify_Call.ManageData_WorkProcess_UserControl_UC_Verify_CallDelegate(UC_Verify_getDataCust_KE);
        //UC_verify.getDataTO_KE += new ManageData_WorkProcess_UserControl_UC_Verify_Call.ManageData_WorkProcess_UserControl_UC_Verify_CallDelegate(UC_Verify_getDataTO_KE);
        //UC_verify.getDataTH_KE += new ManageData_WorkProcess_UserControl_UC_Verify_Call.ManageData_WorkProcess_UserControl_UC_Verify_CallDelegate(UC_Verify_getDataTH_KE);
        //UC_verify.getDataTM_KE += new ManageData_WorkProcess_UserControl_UC_Verify_Call.ManageData_WorkProcess_UserControl_UC_Verify_CallDelegate(UC_Verify_getDataTM_KE);
        //UC_verify.getDataTE_KE += new ManageData_WorkProcess_UserControl_UC_Verify_Call.ManageData_WorkProcess_UserControl_UC_Verify_CallDelegate(UC_Verify_getDataTE_KE);
        UC_Judgment.Visible = false;
        UC_TCL.Visible = false;
        UC_verify.Visible = false;
        UC_Product.Visible = false;

        if (tabDetail.ActiveTabIndex == 1)
        {


            UC_verify.Visible = true;
            UC_verify.CSN = G_CSN.Text.Trim();
            UC_verify.AppNo = E_appno.Text;
            UC_verify.BrnNo = E_brn.Text;
            UC_verify.Status = G_mode.Text;
            UC_verify.bindData();
        }

        if (tabDetail.ActiveTabIndex == 2)
        {

            UC_Judgment.Visible = true;
            UC_Judgment.CSN = G_CSN.Text.Trim();
            UC_Judgment.AppNo = E_appno.Text;
            UC_Judgment.BrnNo = E_brn.Text;
            UC_Judgment.Status = G_mode.Text;
            UC_Judgment.appDate = G_appdate.Text.Trim();
            UC_Judgment.bindData();
        }

        if (tabDetail.ActiveTabIndex == 3)
        {

            UC_Product.Visible = true;
            UC_Product.CSN = G_CSN.Text.Trim();
            UC_Product.AppNo = E_appno.Text;
            UC_Product.BrnNo = E_brn.Text;
            UC_Product.Status = G_mode.Text;
            UC_Product.AppDate = G_appdate.Text.Trim();
            UC_Product.date97 = G_date97.Text.Trim();
            UC_Product.loantyp = hid_loan_type.Value;
            UC_Product.bindData();
        }

        if (tabDetail.ActiveTabIndex == 4)
        {
            UC_TCL.Visible = true;
            UC_TCL.CSN = G_CSN.Text.Trim();
            UC_TCL.AppNo = E_appno.Text;
            UC_TCL.BrnNo = E_brn.Text;
            UC_TCL.Status = G_mode.Text;
            UC_TCL.AppDate = G_appdate.Text.Trim();
            UC_TCL.IDNO = E_idcard.Text.Trim();
            UC_TCL.date97 = G_date97.Text.Trim();
            UC_TCL.birthdate = G_birthdate.Text.Trim();
            UC_TCL.loantyp = hid_loan_type.Value;
            UC_TCL.bindData();
        }
    }

    protected void G_viewbyapp_detail_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        G_viewbyapp_detail.PageIndex = e.NewPageIndex;
        G_viewbyapp_detail.DataSource = (DataSet)Session["ds_gridviewbyapp_detail"];
        G_viewbyapp_detail.DataBind();
    }

    protected void G_viewbyapp_detail_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        DataSet ds_grid = (DataSet)Session["ds_viewbyapp_detail"];
        DataRow dr = ds_grid.Tables[0].Rows[(G_viewbyapp_detail.PageIndex * Convert.ToInt16(G_viewbyapp_detail.PageSize)) + e.NewSelectedIndex];
    }

    protected void G_viewbystatus_detail_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        G_viewbystatus_detail.PageIndex = e.NewPageIndex;
        G_viewbystatus_detail.DataSource = (DataSet)Session["ds_gridviewbystatus_detail"];
        G_viewbystatus_detail.DataBind();
    }

    protected void G_viewbystatus_detail_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        DataSet ds_grid = (DataSet)Session["ds_gridviewbystatus_detail"];
        DataRow dr = ds_grid.Tables[0].Rows[(G_viewbystatus_detail.PageIndex * Convert.ToInt16(G_viewbystatus_detail.PageSize)) + e.NewSelectedIndex];
    }


    protected void btn_pending_Click(object sender, EventArgs e)
    {
        try
        {
            iLDataCenterSQL = new ILDataCenterMssql();
            //*** check lock pending ***//
            hid_oper_note.Value = "PENDING";

            string brn = E_brn.Text;
            ILDataCenter ilObj = new ILDataCenter();
            DataSet ds = iLDataCenterSQL.checkLockPending(E_appno.Text.Trim(), brn);
            if (!ilObj.check_dataset(ds))
            {
                return;
            }
            DataRow dr = ds.Tables[0].Rows[0];
            if (dr["p1aprj"].ToString().Trim() == "PD")
            {
                lblConfirmMsgEN.Text = "This case is already Pending by user : " + dr["p1auth"].ToString().Trim() + " on " + dr["p1avdt"].ToString() +
                                       " Do you want to Pending Customer ID : " + E_idcard.Text + " ? ";
                hid_oper.Value = "PENDING";
                PopupConfirmSave.ShowOnPageLoad = true;
                return;

            }
            else
            {
                lblConfirmMsgEN.Text = "Do you want to Pending Customer ID : " + E_idcard.Text + " ? ";
                hid_oper.Value = "PENDING";
                PopupConfirmSave.ShowOnPageLoad = true;
                return;
            }


        }
        catch (Exception ex)
        {

        }
    }
    protected void btnConfirmSave_Click(object sender, EventArgs e)
    {
        if (hid_oper.Value == "PENDING")
        {
            bindAddNote();
        }
    }
    private void bindAddNote()
    {
        try
        {

            txt_memoReason.Text = "";
            ILDataCenter ilObj = new ILDataCenter();
            DataSet ds_resCode = new DataSet(); //ilObj.getGNTB262();
            DataSet ds_ActCode = new DataSet(); //ilObj.getActionCode();
            iLDataCenterSQL = new ILDataCenterMssql();
            ILDataCenterMssqlInterview iLDataCenterMssql = new ILDataCenterMssqlInterview();
            if (Cache["dsResCodePending"] != null)
            {
                ds_resCode = (DataSet)Cache["dsResCodePending"];
            }
            else
            {
                ds_resCode = iLDataCenterSQL.getGNTB262();
                Cache["dsResCodePending"] = ds_resCode;
                Cache.Insert("dsResCodePending", ds_resCode, null, DateTime.Now.AddHours(12), TimeSpan.Zero);

            }

            if (Cache["dsActionCodeNote"] != null)
            {
                ds_ActCode = (DataSet)Cache["dsActionCodeNote"];
            }
            else
            {
                ds_ActCode = iLDataCenterMssql.getActionCode().Result;
                Cache["dsActionCodeNote"] = ds_ActCode;
                Cache.Insert("dsActionCodeNote", ds_ActCode, null, DateTime.Now.AddHours(12), TimeSpan.Zero);
            }


            if (!ilObj.check_dataset(ds_resCode) || !ilObj.check_dataset(ds_ActCode))
            {
                return;
            }

            dd_ActionCode.Items.Add("--- Select ---", "");
            foreach (DataRow dr in ds_ActCode.Tables[0].Rows)
            {

                dd_ActionCode.Items.Add(
                    new ListEditItem(dr["G24ACD"].ToString().Trim() + " : " + dr["G24DES"].ToString().Trim(), dr["G24ACD"].ToString().Trim()));
            }

            dd_ActionCode.Value = "ADD";

            dd_ResCode.Items.Add("--- Select ---", "");
            foreach (DataRow dr in ds_resCode.Tables[0].Rows)
            {
                dd_ResCode.Items.Add(
                    new ListEditItem(dr["G62RCD"].ToString().Trim() + " : " + dr["G62TDS"].ToString().Trim(), dr["G62RCD"].ToString().Trim()));
                //dd_ResCode.Items.Add(
                //    new ListEditItem(dr["g25rcd"].ToString().Trim() + " : " + dr["g25des"].ToString().Trim(), dr["g25rcd"].ToString().Trim()));
            }
            dd_ResCode.Value = "";
            //TODO:call api getnote
            //DataSet ds_note = ilObj.getNote(G_CSN.Text.Trim());

            //ILDataCenterMssql iLDataCenterMssql = new ILDataCenterMssql();
            Connect_NoteAPI noteAPI = new Connect_NoteAPI();
            var resultGetnote = noteAPI.GetNote(G_CSN.Text.Trim()).Result;
            List<ResponseGetnote> responseGetnotes = new List<ResponseGetnote>();
            DataSet ds_note = new DataSet();
            if (!resultGetnote.success)
            {
                //JsonConvert.DeserializeObject<DataSet>(data)
            }
            else
            {
                var response = JsonConvert.DeserializeObject<GetTimeline>(resultGetnote.data?.ToString());
                if (response.dataAPI.Count > 0)
                {
                    foreach (var prop in response.result.data)
                    {
                        responseGetnotes.Add(new ResponseGetnote()
                        {
                            M38ACD = prop.actionCode,
                            M38USR = prop.noteByName,
                            M38DES = prop.noteDescription,
                            M38DAT_ = prop.noteDate?.ToString("dd/MM/yyyy"),
                            M38TIM = prop.noteDate?.ToString("HH:mm:ss")


                        });
                    }
                    var res = responseGetnotes.ToDataTable();
                    ds_note.Tables.Add(res);
                }

            }

            Session["ds_Note"] = ds_note;
            gvNote.DataSource = ds_note;
            gvNote.DataBind();
            gvNote.PageIndex = 0;

            Popup_AddNote.ShowOnPageLoad = true;
            return;

        }
        catch (Exception ex)
        {

        }
    }
    protected void btnConfirmCancel_Click(object sender, EventArgs e)
    {

    }

    protected void gvNote_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvNote.PageIndex = e.NewPageIndex;
        gvNote.DataSource = (DataSet)Session["ds_Note"];
        gvNote.DataBind();
    }
    protected void btn_saveNote_Click(object sender, EventArgs e)
    {
        ILDataCenter ilObj = new ILDataCenter();
        ILDataSubroutine iLDataSubroutine = new ILDataSubroutine();
        try
        {
            lblMsg.Text = "";
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            ilObj.UserInfomation = m_userInfo;
            string[] AppDateS = E_appdate.Text.Trim().Split('/');
            string appDate = (AppDateS[2] + AppDateS[1] + AppDateS[0]).PadLeft(8, '0');

            //Check Input Error Format 
            if (txt_memoReason.Text.Trim().IndexOf("'") >= 0 ||
                txt_memoReason.Text.Trim().IndexOf("\"") >= 0 ||
                txt_memoReason.Text.Trim().IndexOf("\\r") >= 0 ||
                txt_memoReason.Text.Trim().IndexOf("\\t") >= 0 ||
                txt_memoReason.Text.Trim().IndexOf("\\n") >= 0
                // || txt_memoReason.Text.Trim().IndexOf("?") >= 0 || txt_memoReason.Text.Trim().IndexOf("+") >= 0
                // || txt_memoReason.Text.Trim().IndexOf("%") >= 0 || txt_memoReason.Text.Trim().IndexOf("!") >= 0
                // || txt_memoReason.Text.Trim().IndexOf("=") >= 0
                // || txt_memoReason.Text.Trim().IndexOf(":") >= 0 || txt_memoReason.Text.Trim().IndexOf(";") >= 0
                // || txt_memoReason.Text.Trim().IndexOf("<") >= 0 || txt_memoReason.Text.Trim().IndexOf(">") >= 0
                )
            {
                lblMsg.Text = "Err Input Data Main Topic Name had Spceial Character ' \\ \r \n \t  ";
                //lblMsg.Text = "Err Input Data Main Topic Name had Spceial Character ' \\ ? + % ! = : ; < > ";
                lblMsg.Visible = true;
                txt_memoReason.Focus();
                return;
            }
            if (dd_ActionCode.Value.ToString() == "" || dd_ResCode.Value.ToString() == "")
            {
                lblMsg.Text = "Please input Action code or result code.";
                lblMsg.Visible = true;
                return;

            }
            if (txt_memoReason.Text.Trim() == "")
            {
                lblMsg.Text = "Please input note detail.";
                lblMsg.Visible = true;
                return;
            }

            if (txt_memoReason.Text.Trim().Length > 200)
            {
                lblMsg.Text = "Lengh of note detail > 200 Characters.";
                lblMsg.Visible = true;
                return;
            }
            string desc1 = "";
            string desc2 = "";
            if (txt_memoReason.Text.Trim().Length <= 100)
            {
                desc1 = txt_memoReason.Text;
            }
            else if (txt_memoReason.Text.Trim().Length > 100)
            {
                desc1 = txt_memoReason.Text.Substring(0, 100);
                desc2 = txt_memoReason.Text.Substring(100);
            }


            string ErrMsgNote = "";
            bool AddNote = iLDataSubroutine.CALL_CSSRW11("IL", E_idcard.Text.Trim(), dd_ActionCode.Value.ToString(), dd_ResCode.Value.ToString(),
                                      desc1, desc2, ref ErrMsgNote, m_userInfo.BizInit, m_userInfo.BranchNo);
            if (!AddNote || ErrMsgNote.Trim() != "")
            {
                lblMsg.Text = "Cannot Save note  : " + ErrMsgNote.ToString().Trim();
              //  ilObj.RollbackDAL();
               // ilObj.CloseConnectioDAL();
                return;
            }

            if (hid_oper_note.Value == "PENDING")
            {
                bool s_pending = ilObj.SavePendingStatus(G_date97.Text, E_appno.Text, appDate, dd_ResCode.Value.ToString(), m_userInfo.Username, m_userInfo.LocalClient, m_userInfo.BranchApp);
                if (!s_pending)
                {
                    lblMsg.Text = "Save note not success ";
                //    ilObj.RollbackDAL();
                 //   ilObj.CloseConnectioDAL();
                    return;
                }
            }

            lblMsg.Text = "Save note success ";
            lblMsg.Visible = true;
          //  ilObj.CommitDAL();
          //  ilObj.CloseConnectioDAL();
            bindAddNote();

            if (hid_oper.Value == "PENDING")
            {
                if (G_mode.Text == "INTERVIEW")
                {
                    Response.Redirect("IL_List_Interview.aspx", false);
                }
                else if (G_mode.Text == "KESSAI")
                {
                    Response.Redirect("IL_List_Kessai.aspx", false);
                }
            }


            //Popup_AddNote.ShowOnPageLoad = false;

            return;

        }
        catch (Exception ex)
        {
            lblMsg.Text = "Save note not success ";
            lblMsg.Visible = true;
         //   ilObj.RollbackDAL();
         //   ilObj.CloseConnectioDAL();
            return;
        }
    }

    protected void btn_cancel_Save_Click(object sender, EventArgs e)
    {
        hid_oper.Value = "";
        Popup_AddNote.ShowOnPageLoad = false;
    }

    protected void btnNote_Click(object sender, EventArgs e)
    {
        string url = @"window.open('" + "../Note/Note.aspx?param1=" + G_CSN.Text.Trim() + "&param2=" + E_idcard.Text.Trim() + "', 'home', 'width=900,height=550,left=45,top=150,scrollbars=yes,resizable=yes');";
        ScriptManager.RegisterStartupScript(this, typeof(string), "script_note", url, true);
        //hid_oper_note.Value = "NOTE";
        //bindAddNote();
        //Popup_AddNote.ShowOnPageLoad = true;
        //return;
    }

    protected void btn_linktocsscreen_Click(object sender, EventArgs e)
    {
        try
        {
            string strFeature = "height=\'+MHeight+\',width=\'+MWidth+\'";
            strFeature += "," + WebConfigurationManager.AppSettings["OpenPopupCustInfoPage"].ToString();
            ScriptManager.RegisterStartupScript(this, typeof(string), "OPEN_WINDOW", "var MWidth = (screen.width-10); var MHeight = (screen.height * 0.88); window.open( 'CSScreen.aspx', 'PopupAddrHis', '" + strFeature + "' );", true);
        }
        catch { }
    }

    protected void btnLinkImageAndText_Click(object sender, EventArgs e)
    {
        try
        {

            Cache.Remove("dsResCodePending");
            Cache.Remove("dsActionCodeNote");
            bindAddNote();

        }
        catch (Exception ex)
        {

        }
    }
    ///Ning 20231212 CheckPeps Status 
    protected string CheckPEPsStatus(string firstName, string surName)
    {
        string result = "";
        TokenService _tokenService = new TokenService();

        if (!string.IsNullOrEmpty(firstName) && !string.IsNullOrEmpty(surName))
        {
            string apiHost = WebConfigurationManager.AppSettings["PepServiceAPI"].ToString().Trim();
            string apiPath = "/api/Pep/CheckPEPsByName";
            string apiUrl = new Uri(new Uri(apiHost), apiPath).ToString();

            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _tokenService.BuildToken());

                var requestModel = new ILSystem.App_Code.Model.PEPsModel.RequestPEPsModel
                {
                    firstNameTH = firstName,
                    lastNameTH = surName,
                    firstNameEN = firstName,
                    lastNameEN = surName
                };

                string jsonRequest = JsonConvert.SerializeObject(requestModel);
                var content = new StringContent(jsonRequest, System.Text.Encoding.UTF8, "application/json");

                try
                {
                    Task<HttpResponseMessage> responseTask = httpClient.PostAsync(apiUrl, content);
                    HttpResponseMessage response = responseTask.Result;

                    if (response.IsSuccessStatusCode)
                    {
                        Task<string> jsonResponseTask = response.Content.ReadAsStringAsync();
                        jsonResponseTask.Wait(); //Blocking call

                        string jsonResponse = jsonResponseTask.Result;
                        var responseObject = JsonConvert.DeserializeObject<ILSystem.App_Code.Model.PEPsModel.ResponseModel>(jsonResponse);

                        Console.WriteLine(" responseObject " + responseObject.data.isPEPs);

                        if (responseObject.data.isPEPs)
                        {
                            return "PEP";
                        }
                    }
                    else
                    {
                        Console.WriteLine("API request failed. Status code:   " + response.StatusCode);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("API request failed. Status code: HttpPost is  " + ex.Message.ToString());
                }
            }
        }
        else
        {
            Console.WriteLine("Name or SurName is Null");
        }
        return result;
    }
}