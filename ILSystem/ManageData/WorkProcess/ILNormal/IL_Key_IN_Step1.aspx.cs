using DevExpress.Web.ASPxEditors;
using EB_Service.Commons;
using EB_Service.DAL;
using ILSystem.App_Code.Commons;
using ESB.WebAppl.ILSystem.commons;
using IBM.Data.DB2.iSeries;
using ILSystem.App_Code.BLL.DataCenter;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ILSystem.App_Code.BLL.DataCenter.ILDataSubroutine;
using static ILSystem.App_Code.Commons.Connect_AmloAPI;
using static ILSystem.App_Code.Model.AS400DB01.AS400DB01Model;
using ILSystem.App_Code.BLL.Integrate;
using ILSystem.App_Code.Model.NOTEAPI;

//PENDING STATUS  : "PD19" จะเกิดขึ้น ในกรณีที่ KEY-IN STEP1 ยังไม่ได้ JUDGMENT แต่ถ้า JUDGMENT แล้ว จะเท่ากับ ''
public partial class ManageData_WorkProcess_IL_System_Keyin_Step1 : System.Web.UI.Page
{
    private DateTimeFormatInfo m_DThai = new CultureInfo("th-TH", false).DateTimeFormat;
    private ulong m_UpdDate = Convert.ToUInt32(DateTime.Now.ToString("yyyyMMdd"));
    private ulong m_UpdTime = Convert.ToUInt32(DateTime.Now.ToString("HHmmss"));
    private string[] telno = {"","","","","","","","","","",
                              "","","","","","","","","","",
                              "","","","","","","","","","",
                              "","","","","","","","","","",
                              "","","","","","","","","","",
                              "","","","","","","","","","",
                              "","","","","","","","","","",
                              "","","","","","","","","","",
                              "","","","","","","","","","",
                              "","","","","","","","","",""};



    ManageData_WorkProcess_UserControl_UC_Judgment uc_ = new ManageData_WorkProcess_UserControl_UC_Judgment();

    protected async void Page_Load(object sender, EventArgs e)
    {

        if (Page.IsPostBack)
        {
            if (!(String.IsNullOrEmpty(E_idcard_pw.Text.Trim())))
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "script1", "E_idcard_pw.SetValue('" + E_idcard_pw.Text + "')", true);


            }
            if (!(String.IsNullOrEmpty(E_birthdate_pw.Text.Trim())))
            {
                ScriptManager.RegisterStartupScript(this, typeof(string), "script2", "E_birthdate_pw.SetValue('" + E_birthdate_pw.Text + "')", true);


            }

            return;
        }
        // var conn_general = new Connect_GeneralAPI();
        ILDataCenter busobj = new ILDataCenter();
        DataCenter dataCenter = new DataCenter();
        ILDataCenterMssql dataCenterMssql = new ILDataCenterMssql();
        ILDataSubroutine iLDataSubroutine = new ILDataSubroutine();
        UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
        busobj.UserInfomation = m_userInfo;
        DataSet DS = new DataSet();
        string AppDate = "";

        try
        {
            iLDataSubroutine.Call_ILSR97("01", "YMD", m_userInfo.BizInit.ToString(), m_userInfo.BranchNo.ToString(), ref AppDate);


            if (AppDate.Trim() != "")
            {
                G_date97.Text = AppDate.ToString().Trim();
                //return;
            }
            else
            {
                lblMsg.Text = "Please input note detail.";
                lblMsg.Visible = true;
                return;
                //lb_res_search.Text = "Error กรุณาทำการค้นหาใหม่อีกครั้ง ";
                //return;
            }

            #region Title
            // Title (New)
            D_titlethai.Items.Clear();
            DataSet DSTitle = new DataSet();
            DataTable dtTitleName = (DataTable)Cache["ds_TitleN"];
            if (dtTitleName == null)
            {
                try
                {
                    DSTitle = dataCenterMssql.getGeneralCenter("TitleID");
                    dtTitleName = DSTitle.Tables[0];

                }
                catch (Exception ex)
                {
                    Utility.WriteLog(ex);
                    //throw new Exception(ex.Message.ToString());
                }
            }
            D_titlethai.Items.Add("Select Title", "");
            foreach (DataRow dr in dtTitleName.Rows)
            {

                D_titlethai.Items.Add(
                        new ListEditItem(dr["descriptionTHAI"].ToString().Trim(), dr["code"].ToString().Trim()));
            }
            #endregion Title

            #region Apply Via
            //Apply Via (New)
            D_applyvia.Items.Clear();
            DataTable dtApplyVia = (DataTable)Cache["dt_ApplyVia"];
            if (dtApplyVia == null)
            {
                string cmdGNTB16 = "select gn16cd, gn16dt from AS400DB01.GNOD0000.gntb16 WITH (NOLOCK) where SUBSTRING(GN16FL,2,1) = 1 order by gn16cd asc ";
                var resGNTB16 = await dataCenter.GetDataset<DataTable>(cmdGNTB16, CommandType.Text);
                if (resGNTB16.success)
                {
                    dtApplyVia = resGNTB16.data.Tables[0];
                    HttpContext.Current.Cache["dt_ApplyVia"] = dtApplyVia;
                }
            }
            foreach (DataRow res in dtApplyVia.Rows)
            {
                D_applyvia.Items.Add(
                       new ListEditItem(res["GN16DT"].ToString().Trim(), res["GN16CD"].ToString().Trim()));
            }
            D_applyvia.SelectedIndex = 0;
            DS.Clear();
            dataCenter.CloseConnectSQL();
            #endregion Apply Via

            #region Apply Type
            //Apply Type (New)
            D_applytype.Items.Clear();
            DataTable dtApplyType = (DataTable)Cache["dt_ApplyType"];
            if (dtApplyType == null)
            {
                string cmdGNTB61 = "select gn61cd, gn61dt from AS400DB01.GNOD0000.GNTB61 WITH (NOLOCK) WHERE SUBSTRING(GN61FL,2,1) = 1 AND GN61DL = ''";
                var resGNTB61 = await dataCenter.GetDataset<DataTable>(cmdGNTB61, CommandType.Text);
                if (resGNTB61.success)
                {
                    dtApplyType = resGNTB61.data.Tables[0];
                    HttpContext.Current.Cache["dt_ApplyType"] = dtApplyType;
                }
            }
            foreach (DataRow dr in dtApplyType.Rows)
            {
                D_applytype.Items.Add(
                       new ListEditItem(dr["gn61dt"].ToString().Trim(), dr["gn61cd"].ToString().Trim()));
            }
            D_applytype.SelectedIndex = 0;
            DS.Clear();
            dataCenter.CloseConnectSQL();
            #endregion Apply Type

            #region Apply Channel
            //Apply Channel (New)
            D_applychannel.Items.Clear();
            DataTable dtApplyChannel = (DataTable)Cache["dt_ApplyChannel"];
            if (dtApplyChannel == null)
            {
                string cmdGNTS16 = "select gs16cd, gs16dt from AS400DB01.GNOD0000.gnts16 WITH (NOLOCK) order by gs16cd ";
                var resGNTS16 = await dataCenter.GetDataset<DataTable>(cmdGNTS16, CommandType.Text);
                if (resGNTS16.success)
                {
                    dtApplyChannel = resGNTS16.data.Tables[0];
                    //var jsonData = JsonConvert.SerializeObject(resGNTS16.data);
                    //dtApplyChannel = (DataTable)JsonConvert.DeserializeObject(jsonData, typeof(DataTable));
                    HttpContext.Current.Cache["dt_ApplyChannel"] = dtApplyChannel;
                }
            }
            foreach (DataRow dr in dtApplyChannel.Rows)
            {
                D_applychannel.Items.Add(
                    new ListEditItem(dr["GS16DT"].ToString().Trim(), dr["GS16CD"].ToString().Trim()));
            }
            D_applychannel.SelectedIndex = 0;
            dataCenter.CloseConnectSQL();

            #endregion Apply Channel

            #region Product Type
            //ProductType(New)
            bind_ProductType();
            #endregion Product Type

            dataCenter.CloseConnectSQL();

            if (Request.QueryString["param1"]?.ToString() != "" && Request.QueryString.Count > 0)
            {
                E_idcard_pw.Text = Request.QueryString["param1"].ToString();
                E_idcard.Text = Request.QueryString["param1"].ToString();
                G_brn.Text = Request.QueryString["param2"];
                G_appno.Text = Request.QueryString["param3"];
                Search_Data();
            }
        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //L_message.Text = ex.Message.ToString();
        }
    }

    async void Load_Vendor()
    {
        ILDataCenter busobj = new ILDataCenter();
        DataCenter dataCenter = new DataCenter();
        UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
        busobj.UserInfomation = m_userInfo;
        DataSet DS = new DataSet();
        DataTable dtVendor = (DataTable)Cache["dt_Vendor"];
        try
        {
            if (dtVendor == null)
            {
                string cmdILMS10 = $@"select FORMAT(p10ven,'000000000000') as p10ven, p10nam, p10fi1 from AS400DB01.ILOD0001.ilms10 WITH (NOLOCK)
                             where p10brn = {m_userInfo.BranchApp.ToString()} and p10del = '' 
                             and {G_date97.Text.Trim()} between p10fjd and p10edt 
                             and exists (select * from AS400DB01.ILOD0001.ilmd10 WITH (NOLOCK) where AS400DB01.ILOD0001.ilms10.p10ven=d10ven and d10apt='01') 
                             order by p10nam, p10ven ";
                var resILMS10 = await dataCenter.GetDataset<DataTable>(cmdILMS10, CommandType.Text);
                if (resILMS10.success)
                {
                    dtVendor = resILMS10.data.Tables[0];
                    HttpContext.Current.Cache["dt_Vendor"] = dtVendor;
                }
            }

            D_vendor.Items.Clear();
            D_vendor.Items.Add("--- Select ---");

            foreach (DataRow dr in dtVendor.Rows)
            {
                D_vendor.Items.Add(
                       new ListEditItem(dr["P10VEN"].ToString().Trim() + " : " + dr["P10NAM"].ToString().Trim() + " [" + dr["P10FI1"].ToString().Trim() + "]",
                           dr["P10VEN"].ToString().Trim()));
            }
            D_vendor.SelectedIndex = 0;
            DS.Clear();
            dataCenter.CloseConnectSQL();

            D_vendor.Focus();
        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //L_message.Text = ex.Message.ToString();
        }

    }

    protected async void D_vendor_TextChanged(object sender, EventArgs e)
    {
        L_prodcount.Text = "";
        // edit appdate 
        string appli_date = "";
        try
        {
            string[] date_sp = E_appdate.Text.Trim().Split('/');
            appli_date = date_sp[2] + date_sp[1] + date_sp[0];

        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            lblMsg.Text = " Please input application date";
        }

        try
        {
            if (D_vendor.Text.Trim().Length > 20)
            {
                if (D_totalterm.Text.Trim() == "")
                {
                    return;
                }

                ILDataCenter busobj = new ILDataCenter();
                DataCenter dataCenter = new DataCenter();
                UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
                busobj.UserInfomation = m_userInfo;
                DataSet DS = new DataSet();
                DataTable dtCampaign = new DataTable();

                string cmdCampaign = $@"select c01cmp, c01cnm, c02csq 
                             from AS400DB01.ILOD0001.ilcp08 WITH (NOLOCK) 
                             left join AS400DB01.ILOD0001.ilcp01 WITH (NOLOCK) on (c08cmp=c01cmp and C01CAD >= {appli_date }) 
                             left join AS400DB01.ILOD0001.ilcp02 WITH (NOLOCK) on (c08cmp=c02cmp) 
                             left join AS400DB01.ILOD0001.ilcp06 WITH (NOLOCK) on (c08cmp=c06cmp) 
                             left join AS400DB01.ILOD0001.ilms10 WITH (NOLOCK) on (c08ven=p10ven) 
                             left join AS400DB01.ILOD0001.ilcp09 WITH (NOLOCK) on (c08cmp=c09cmp) 
                             where c09brn = {m_userInfo.BranchApp.ToString()} and c01cst='A'  
                             and ((c08ven = {D_vendor.Value.ToString()} ) or (c08ven=0))  and c08rst='' 
                             and c06apt='01' and {appli_date} <= C01CAD and c01cty='R' 
                             and c02ttm = {D_totalterm.Value.ToString()} and c02tot = {D_totalterm.Value.ToString()} 
                             and not exists (select * from AS400DB01.ILOD0001.ilcp081H WITH (NOLOCK) where AS400DB01.ILOD0001.ilcp08.c08cmp = c81cmp and c81ven = {D_vendor.Value.ToString()} 
                             and c81end <= {appli_date} ) order by c08cmp,c02csq,c02rsq";
                var resCampaign = await dataCenter.GetDataset<DataTable>(cmdCampaign, CommandType.Text);
                if (resCampaign.success)
                {
                    dtCampaign = resCampaign.data.Tables[0];
                    HttpContext.Current.Cache["dt_Campaign"] = dtCampaign;
                }


                //Campaign
                D_campaign.Items.Clear();
                D_campaign.Items.Add("--- Select ---");
                if (dtCampaign != null)
                {
                    foreach (DataRow dr in dtCampaign?.Rows)
                    {
                        D_campaign.Items.Add(
                               new ListEditItem(dr["c01cmp"].ToString().Trim() + " : " + dr["c01cnm"].ToString().Trim(),
                                   dr["c01cmp"].ToString().Trim() + dr["c02csq"].ToString().Trim()));
                    }
                }
                D_campaign.SelectedIndex = 0;
                DS.Clear();
                dataCenter.CloseConnectSQL();

                D_campaign.Focus();
            }
            else
            {
                D_vendor.Text = "";
                L_prodcount.Text = " ไม่พบข้อมูล Vendor ที่ระบุ ,กรุณาลองอีกครั้ง";

            }
        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //lblMsg.Text = ex.Message.ToString();
        }

    }

    protected async void D_campaign_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (D_totalterm.Text.Trim() == "")
        {
            return;
        }
        if ((D_vendor.Text.Trim() == "--- Select ---") || (D_vendor.Text.Trim() == ""))
        {
            return;
        }
        if ((D_campaign.Text.Trim() == "--- Select ---") || (D_campaign.Text.Trim() == ""))
        {
            return;
        }
        try
        {
            L_camp.Text = D_campaign.Value.ToString().Trim().Substring(0, 13);
            if (D_campaign.Value.ToString().Trim().Length == 14)
            {
                L_campseq.Text = D_campaign.Value.ToString().Trim().Substring(13, 1).Trim();
            }
            if (D_campaign.Value.ToString().Trim().Length == 15)
            {
                L_campseq.Text = D_campaign.Value.ToString().Trim().Substring(13, 2).Trim();
            }

            ILDataCenter busobj = new ILDataCenter();
            DataCenter dataCenter = new DataCenter();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            busobj.UserInfomation = m_userInfo;
            DataSet DS = new DataSet();

            string all_product = "", sql_product = "";
            string cmdILCP07 = @"select c07pit from AS400DB01.ILOD0001.ilcp07 WITH (NOLOCK) " +
                                            "where c07cmp = " + L_camp.Text.Trim() + " " +
                                            "and c07csq = " + L_campseq.Text.Trim() + " ";
            var resILCP07 = await dataCenter.GetDataset<DataTable>(cmdILCP07, CommandType.Text);
            if (resILCP07.success)
            {
                DS = resILCP07.data;
                foreach (DataRow dr in DS.Tables[0].Rows)
                {
                    if (dr["C07PIT"].ToString().Trim() == "0")
                    {
                        all_product = "Y";
                    }
                }
            }
            dataCenter.CloseConnectSQL();


            D_product.Items.Clear();
            D_product.Text = "";
            if (all_product != "Y")
            {
                sql_product = "select t44itm, t44des, t40des from AS400DB01.ILOD0001.ilcp07 WITH (NOLOCK) " +
                                "left join AS400DB01.ILOD0001.ilcp09 WITH (NOLOCK) on (c09cmp=c07cmp) " +
                                "left join AS400DB01.ILOD0001.ilcp04 WITH (NOLOCK) on (c07cmp=c04cmp) " +
                                "left join AS400DB01.ILOD0001.ilcp01 WITH (NOLOCK) on (c07cmp=c01cmp) " +
                                "left join AS400DB01.ILOD0001.iltb44 WITH (NOLOCK) on (t44itm=c07pit) " +
                                "left join AS400DB01.ILOD0001.iltb40 WITH (NOLOCK) on (t44typ=t40typ) " +
                                "left join AS400DB01.ILOD0001.iltb42 WITH (NOLOCK) on (t44brd=t42brd) " +
                                "left join AS400DB01.ILOD0001.iltb41 WITH (NOLOCK) on (t44typ=t41typ and t44cod=t41cod) " +
                                "left join AS400DB01.ILOD0001.iltb43 WITH (NOLOCK) on (t44typ=t43typ and t44brd=t43brd and t44cod=t43cod and t44mdl=t43mdl) " +
                                "Where c07cmp=" + L_camp.Text.Trim() + " and c07csq= " + L_campseq.Text.Trim() + " and t44del='' " +
                                "and c09BRN = " + m_userInfo.BranchApp.ToString() + " and c01cst='A' " +
                                "and (c04cmp is null or (t44typ <> c04pty and t44cod<>c04pcd)) " +
                                "and exists (select * from AS400DB01.ILOD0001.ilms13 WITH (NOLOCK) where p13ven=" + D_vendor.Value.ToString() + " and iltb44.t44typ = p13typ) ";

                D_product.Items.Add("--- Select ---");
                var resProduct = await dataCenter.GetDataset<DataTable>(sql_product, CommandType.Text);
                if (resProduct.success)
                {
                    int countrecord = 0;
                    foreach (DataRow res in resProduct.data.Tables[0].Rows)
                    {
                        D_product.Items.Add(
                                new ListEditItem(res["t44itm"].ToString().Trim() + " : " + res["t44des"].ToString().Trim(), res["t44itm"].ToString().Trim()));
                        countrecord += 1;
                    }
                    D_product.SelectedIndex = 0;
                    DS.Clear();
                    L_prodcount.Text = "Matching : " + countrecord.ToString();
                }
                dataCenter.CloseConnectSQL();

            }
            else
            {
                L_prodcount.Text = "Key Product Code หรือ Product Name เสร็จแล้วกดปุ่ม [Enter] ";
            }
            D_product.Focus();
        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //L_prodcount.Text = ex.Message.ToString();
        }
    }

    protected async void D_product_TextChanged(object sender, EventArgs e)
    {
        if (D_totalterm.Text.Trim() == "")
        {
            return;
        }
        if ((D_vendor.Text.Trim() == "--- Select ---") || (D_vendor.Text.Trim() == ""))
        {
            return;
        }
        if ((D_campaign.Text.Trim() == "--- Select ---") || (D_campaign.Text.Trim() == ""))
        {
            return;
        }
        if (D_product.Text.Trim().Length < 3)
        {
            return;
        }
        if (D_product.Text.Trim().Length > 15)
        {
            return;
        }

        try
        {
            L_camp.Text = D_campaign.Value.ToString().Trim().Substring(0, 13);
            if (D_campaign.Value.ToString().Trim().Length == 14)
            {
                L_campseq.Text = D_campaign.Value.ToString().Trim().Substring(13, 1).Trim();
            }
            if (D_campaign.Value.ToString().Trim().Length == 15)
            {
                L_campseq.Text = D_campaign.Value.ToString().Trim().Substring(13, 2).Trim();
            }

            ILDataCenter busobj = new ILDataCenter();
            DataCenter dataCenter = new DataCenter();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            busobj.UserInfomation = m_userInfo;
            DataSet DS = new DataSet();

            string all_product = "", sql_product = "";
            string cmdILCP07 = @"select c07pit from AS400DB01.ILOD0001.ilcp07 WITH (NOLOCK) " +
                                            "where c07cmp = " + L_camp.Text.Trim() + " " +
                                            "and c07csq = " + L_campseq.Text.Trim() + " ";
            var resILCP07 = await dataCenter.GetDataset<DataTable>(cmdILCP07, CommandType.Text);
            if (resILCP07.success)
            {
                foreach (DataRow res in resILCP07.data.Tables[0].Rows)
                {
                    if (res["c07pit"].ToString().Trim() == "0")
                    {
                        all_product = "Y";
                    }
                }
            }
            dataCenter.CloseConnectSQL();


            if (all_product == "Y")
            {
                sql_product = "select t44itm, t44des, t40des from AS400DB01.ILOD0001.ilcp07 WITH (NOLOCK) " +
                                "left join AS400DB01.ILOD0001.ilcp01 WITH (NOLOCK) on (c07cmp=c01cmp) " +
                                "left join AS400DB01.ILOD0001.ilcp09 WITH (NOLOCK) on (c09cmp=c01cmp) " +
                                "left join AS400DB01.ILOD0001.iltb44 WITH (NOLOCK) on (1=1) " +
                                "left join AS400DB01.ILOD0001.iltb40 WITH (NOLOCK) on (t44typ=t40typ) " +
                                "left join AS400DB01.ILOD0001.iltb42 WITH (NOLOCK) on (t44brd=t42brd) " +
                                "left join AS400DB01.ILOD0001.iltb41 WITH (NOLOCK) on (t44typ=t41typ and t44cod=t41cod) " +
                                "left join AS400DB01.ILOD0001.iltb43 WITH (NOLOCK) on (t44typ=t43typ and t44brd=t43brd and t44cod=t43cod and t44mdl=t43mdl) " +
                                "Where c07cmp=" + L_camp.Text.Trim() + " and c07csq=" + L_campseq.Text.Trim() + " and t44del='' " +
                                "and c09BRN = " + m_userInfo.BranchApp.ToString() + " and c01cst='A' " +
                                "and c07cmp=" + L_camp.Text.Trim() + " and c07csq=" + L_campseq.Text.Trim() + " and t44del='' " +
                                "and exists (select * from AS400DB01.ILOD0001.ilms13 where p13ven=" + D_vendor.Value.ToString() + " and AS400DB01.ILOD0001.iltb44.t44typ = p13typ and p13del='') " +
                                "and not exists (select * from AS400DB01.ILOD0001.ilcp04 where (c04cmp=AS400DB01.ILOD0001.ilcp07.c07cmp and c04pty=AS400DB01.ILOD0001.iltb44.t44typ and c04pcd=0) " +
                                "or c04cmp=AS400DB01.ILOD0001.ilcp07.c07cmp and c04pty=AS400DB01.ILOD0001.iltb44.t44typ and c04pcd=AS400DB01.ILOD0001.iltb44.t44cod) " +
                                "and (Upper(t44itm) like '%" + D_product.Text.Trim().ToUpper() + "%' or Upper(t44des) like '%" + D_product.Text.Trim().ToUpper() + "%') ";
            }
            else
            {
                sql_product = "select t44itm, t44des, t40des from AS400DB01.ILOD0001.ilcp07 WITH (NOLOCK) " +
                                "left join AS400DB01.ILOD0001.ilcp09 WITH (NOLOCK) on (c09cmp=c07cmp) " +
                                "left join AS400DB01.ILOD0001.ilcp04 WITH (NOLOCK) on (c07cmp=c04cmp) " +
                                "left join AS400DB01.ILOD0001.ilcp01 WITH (NOLOCK) on (c07cmp=c01cmp) " +
                                "left join AS400DB01.ILOD0001.iltb44 WITH (NOLOCK) on (t44itm=c07pit) " +
                                "left join AS400DB01.ILOD0001.iltb40 WITH (NOLOCK) on (t44typ=t40typ) " +
                                "left join AS400DB01.ILOD0001.iltb42 WITH (NOLOCK) on (t44brd=t42brd) " +
                                "left join AS400DB01.ILOD0001.iltb41 WITH (NOLOCK) on (t44typ=t41typ and t44cod=t41cod) " +
                                "left join AS400DB01.ILOD0001.iltb43 WITH (NOLOCK) on (t44typ=t43typ and t44brd=t43brd and t44cod=t43cod and t44mdl=t43mdl) " +
                                "Where c07cmp=" + L_camp.Text.Trim() + " and c07csq= " + L_campseq.Text.Trim() + " and t44del='' " +
                                "and c09BRN = " + m_userInfo.BranchApp.ToString() + " and c01cst='A' " +
                                "and (c04cmp is null or (t44typ <> c04pty and t44cod<>c04pcd)) " +
                                "and exists (select * from AS400DB01.ILOD0001.ilms13 WITH (NOLOCK) where p13ven=" + D_vendor.Value.ToString() + " and AS400DB01.ILOD0001.iltb44.t44typ = p13typ and p13del='') " +
                                "and (Upper(t44itm) like '%" + D_product.Text.Trim().ToUpper() + "%' or Upper(t44des) like '%" + D_product.Text.Trim().ToUpper() + "%') ";
            }
            D_product.Items.Clear();
            D_product.Items.Add("");
            var resProduct = await dataCenter.GetDataset<DataTable>(sql_product, CommandType.Text);
            if (resProduct.success)
            {
                int countrecord = 0;
                foreach (DataRow res in resProduct.data.Tables[0].Rows)
                {
                    D_product.Items.Add(
                            new ListEditItem(res["t44itm"].ToString().Trim() + " : " + res["t44des"].ToString().Trim(), res["t44itm"].ToString().Trim()));
                    countrecord += 1;
                }
                D_product.SelectedIndex = 0;
                DS.Clear();
                L_prodcount.Text = D_product.Text.Trim().ToUpper() + " Matching : " + countrecord.ToString();
            }
            dataCenter.CloseConnectSQL();

            D_product.Focus();
        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //L_message.Text = ex.Message.ToString();
        }


    }

    protected async void D_applychannel_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (D_applychannel.Text.Trim() == "")
        {
            return;
        }

        try
        {
            ILDataCenter busobj = new ILDataCenter();
            DataCenter dataCenter = new DataCenter();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            busobj.UserInfomation = m_userInfo;
            DataSet DS = new DataSet();


            //Sub Apply Channel
            D_subchannel.Items.Clear();
            string cmdGNTS17 = "select gs17sc, gs17dt from AS400DB01.GNOD0000.gnts17 WITH (NOLOCK) where gs17cd = '" + D_applychannel.Value.ToString().Trim() + "' order by gs17sc ";
            var resGNTS17 = await dataCenter.GetDataset<DataTable>(cmdGNTS17, CommandType.Text);
            if (resGNTS17.success)
            {
                foreach (DataRow res in resGNTS17.data.Tables[0].Rows)
                {
                    D_subchannel.Items.Add(
                           new ListEditItem(res["gs17dt"].ToString().Trim(), res["gs17sc"].ToString().Trim()));
                }
                D_subchannel.SelectedIndex = 0;
                DS.Clear();
            }
            dataCenter.CloseConnectSQL();

        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //L_message.Text = ex.Message.ToString();
        }

    }

    protected async void D_action_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ILDataCenter busobj = new ILDataCenter();
            DataCenter dataCenter = new DataCenter();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            busobj.UserInfomation = m_userInfo;
            DataSet DS = new DataSet();

            D_action.Items.Clear();
            D_action.Items.Add("");
            string cmdGNTB24 = "select g24acd, g24des from AS400DB01.GNOD0000.gntb24 WITH (NOLOCK) where g24acd like '" + D_action.Text.Trim() + "%' g24del = '' ";
            var resGNTB24 = await dataCenter.GetDataset<DataTable>(cmdGNTB24, CommandType.Text);
            if (resGNTB24.success)
            {
                foreach (DataRow res in resGNTB24.data.Tables[0].Rows)
                {
                    D_action.Items.Add(
                            new ListEditItem(res["g24acd"].ToString().Trim() + " : " + res["g24des"].ToString().Trim(), res["g24acd"].ToString().Trim()));
                }
                DS.Clear();
            }
            dataCenter.CloseConnectSQL();
        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //L_message.Text = ex.Message.ToString();
        }
    }

    protected async void D_reason_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ILDataCenter busobj = new ILDataCenter();
            DataCenter dataCenter = new DataCenter();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            busobj.UserInfomation = m_userInfo;
            DataSet DS = new DataSet();

            D_reason.Items.Clear();
            D_reason.Items.Add("");
            string cmdGNTB25 = "select g25rcd, g25des from AS400DB01.GNOD0000.gntb25 WITH (NOLOCK) where g25rcd like '" + D_reason.Text.Trim() + "%' g25del = '' ";
            var resGNTB25 = await dataCenter.GetDataset<DataTable>(cmdGNTB25, CommandType.Text);
            if (resGNTB25.success)
            {
                foreach (DataRow res in resGNTB25.data.Tables[0].Rows)
                {
                    D_reason.Items.Add(
                            new ListEditItem(res["g25rcd"].ToString().Trim() + " : " + res["g25des"].ToString().Trim(), res["g25rcd"].ToString().Trim()));
                }
                DS.Clear();
            }
            dataCenter.CloseConnectSQL();
        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //L_message.Text = ex.Message.ToString();
        }

    }

    void Key_IDCard()
    {
        E_idcard_pw.Text = "";
        E_idcard.Text = "";
        E_idcard_pw.Focus();
        ScriptManager.RegisterStartupScript(this, typeof(string), "script3", "E_idcard_pw.SetValue('" + E_idcard_pw.Text + "')", true);
        ScriptManager.RegisterStartupScript(this, typeof(string), "script4", "E_birthdate_pw.SetValue('" + E_birthdate_pw.Text + "')", true);

    }

    protected void btn_clear_Click(object sender, EventArgs e)
    {
        Clear_Screen();
        Key_IDCard();
    }

    void Clear_Screen()
    {
        try
        {
            L_message.Text = "";
            E_custtype.Text = "";
            L_csn.Text = "";
            D_titlethai.SelectedIndex = 0;
            E_thainame.Text = "";
            E_thaisurname.Text = "";
            G_Mem_Name_T.Text = "";
            G_Mem_Surname_T.Text = "";
            E_birthdate_pw.Text = "";
            E_birthdate.Text = "";
            E_expire.Text = "";
            E_appdate.Text = G_date97.Text.Trim().Substring(6, 2) + "/" +
                                G_date97.Text.Trim().Substring(4, 2) + "/" +
                                G_date97.Text.Trim().Substring(0, 4);
            E_faxdate.Text = G_date97.Text.Trim().Substring(6, 2) + "/" +
                                G_date97.Text.Trim().Substring(4, 2) + "/" +
                                G_date97.Text.Trim().Substring(0, 4);
            E_faxtime.Text = "";
            D_applyvia.SelectedIndex = 0;
            D_applytype.SelectedIndex = 0;
            D_applychannel.SelectedIndex = 0;
            D_subchannel.SelectedIndex = 0;
            E_mobile_H.Text = "";
            D_totalterm.Text = "";
            D_vendor.SelectedIndex = 0;
            D_campaign.Items.Clear();
            D_product.Items.Clear();
            D_campaign.Text = "";
            D_product.Text = "";
            L_prodcount.Text = "";
            L_camp.Text = "";
            L_campseq.Text = "";
            L_pendingstatus.Text = "";

            //Clear ที่เก็บค่าใน Text Box
            G_aprj.Text = "";
            G_loca.Text = "";
            G_rsts.Text = "";
            G_reason.Text = "";
            G_bureau.Text = "";
            if (G_brn.Text == "")
            {
                G_appno.Text = "";
            }
            G_csn.Text = "";
            G_sex.Text = "";
            P_confirmHead.ClientVisible = false;
            P_noteHead.ShowOnPageLoad = false;
            P_data1.Enabled = true;
            P_data2.Enabled = false;
            B_save.Enabled = false;
            E_idcard_pw.Enabled = true;
            E_idcard.Enabled = true;
        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //L_message.Text = ex.Message.ToString();
        }

    }

    protected void btn_search_Click(object sender, EventArgs e)
    {
        Search_Data();



    }

    async void Search_Data()
    {
        Clear_Screen();
        L_message.Text = "";
        if (E_idcard_pw.Text.Trim() != E_idcard.Text.Trim())
        {
            L_message.Text = "หมายเลขบัตรประชาชนไม่ตรงกับที่ใส่ก่อนหน้า กรุณาใส่หมายเลขบัตรประชาชนอีกครั้ง";
            Key_IDCard();
            return;
        }

        if (E_idcard.Text.Trim().Length != 13)
        {
            L_message.Text = "หมายเลขบัตรประชาชนไม่ครบ 13 หลัก";
            Key_IDCard();
            return;
        }

        ILDataCenter busobj = new ILDataCenter();
        DataCenter dataCenter = new DataCenter();
        ILDataSubroutine iLDataSubroutine = new ILDataSubroutine();
        UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
        busobj.UserInfomation = m_userInfo;
        DataSet DS = new DataSet();

        string Error = "";
        bool call_GNSRCID = iLDataSubroutine.Call_GNSRCID(E_idcard.Text.Trim(), ref Error, m_userInfo.BizInit, m_userInfo.BranchNo);
        //call_GNSRCID = busobj.Call_GNSRCID(E_idcard.Text.Trim(), ref Error, m_userInfo.BizInit, m_userInfo.BranchNo);
        //
        if (Error.ToString().Trim() == "Y")
        {
            L_message.Text = "หมายเลขบัตรประชาชนไม่ถูกต้องกรุณาตรวจสอบ";
            Key_IDCard();

            return;
        }

        G_aprj.Text = "MI";
        G_loca.Text = "150";
        G_rsts.Text = "";
        G_reason.Text = "";
        G_bureau.Text = "";

        string sqlwhere = "";
        if (G_brn.Text.Trim() != "")
        {
            sqlwhere = "and p1brn = " + G_brn.Text.Trim() + " and p1apno = " + G_appno.Text.Trim() + " ";
        }
        try
        {
            string cmdCustomer = @"select CAST(CISNumber AS nvarchar) as csn, 
                                    CustomerDB01.CustomerInfo.fnGetCodeById(a.TitleID) as Title, 
                                    NameInTHAI as name, 
                                    SurnameInTHAI as surname,  
                                    CASE WHEN p1apdt <= 0 OR CAST(p1apdt AS nvarchar) IS NULL THEN ''
	                                    ELSE CONCAT(SUBSTRING(CAST(p1apdt AS nvarchar),7,2),'/',SUBSTRING(CAST(p1apdt AS nvarchar),5,2),'/',SUBSTRING(CAST(p1apdt AS nvarchar),1,4))
	                                    END  as appdate,
                                    FORMAT(a.BirthDate,'dd/MM/yyyy','th-TH') as birthdate,
                                    FORMAT(a.IDCardExpiredDate,'dd/MM/yyyy','th-TH') as expiredate,
                                    CustomerDB01.CustomerInfo.fnGetCodeById(a.SexID) as gender,
                                    b.Mobile,
                                    CAST(P1APNO AS nvarchar)as P1APNO, P1CSNO, P1VDID,
                                    FORMAT(P1VDID,'000000000000') as Vendor,
                                    P1CAMP, P1ITEM, P1RESN,
                                    SUBSTRING(P1FILL,21,1) as BureauResult, 
                                    P10NAM, P10FI1, C01CNM, T44DES, G25DES, G101ED, P1PROG, CAST(P1TERM AS nvarchar)as P1TERM, 
                                    CASE WHEN D1APDT <= 0 OR CAST(D1APDT AS nvarchar) IS NULL THEN ''
	                                    ELSE CONCAT(SUBSTRING(CAST(D1APDT AS nvarchar),7,2),'/',SUBSTRING(CAST(D1APDT AS nvarchar),5,2),'/',SUBSTRING(CAST(D1APDT AS nvarchar),1,4))
	                                    END as faxdate,
                                    FORMAT(D1FXTM,'000000') as faxtime,
                                    CustomerDB01.CustomerInfo.fnGetCodeById(a.CustomerTypeID) as m00cst, 
                                    t40des
                                     from CustomerDB01.CustomerInfo.CustomerGeneral  a WITH (NOLOCK)
                                     left join CustomerDB01.CustomerInfo.CustomerAddress b WITH (NOLOCK) on(b.CustID = a.ID and b.CustRefID = '' and CustomerDB01.CustomerInfo.fnGetCodeById(b.AddressCodeID) = 'H')  
                                     left join GeneralDB01.GeneralInfo.GeneralCenter c WITH (NOLOCK) on(CustomerDB01.CustomerInfo.fnGetCodeById(a.TitleID) = c.Code and c.Type = 'TitleID')  
                                     left join AS400DB01.ILOD0001.ILMS01 WITH (NOLOCK) on(p1csno = CISNumber and p1loca < '200')  
                                     left join AS400DB01.ILOD0001.ILMS10 WITH (NOLOCK) on(p1vdid = p10ven)  
                                     left join AS400DB01.ILOD0001.ILCP01 WITH (NOLOCK) on(p1camp = c01cmp)  
                                     left join AS400DB01.ILOD0001.ILTB44 WITH (NOLOCK) on(p1item = t44itm)  
                                     left join AS400DB01.ILOD0001.ILTB40 WITH (NOLOCK) on(t44typ = t40typ)  
                                     left join AS400DB01.GNOD0000.GNTB25 WITH (NOLOCK) on(p1resn = g25rcd)  
                                     left join AS400DB01.GNOD0000.GNTB101 WITH (NOLOCK) on(SUBSTRING(p1fill,21,1) = g101cd)  
                                     left join AS400DB01.ILOD0001.ILMD01 WITH (NOLOCK) on(p1brn = d1abrn and FORMAT(p1apno,'00000000000') = d1srno)  
                                     where IDCard = '" + E_idcard.Text.Trim() + "' " + sqlwhere.ToString();
            var resCustomer = await dataCenter.Get<CustomerResponse>(cmdCustomer, CommandType.Text);
            if (resCustomer.success && resCustomer.data != null)
            {
                var cus = resCustomer.data;
                string birthdate_v = cus.birthdate.ToString();
                if (birthdate_v == "" || birthdate_v == "0")
                {
                    L_message.Text = "ไม่มีข้อมูลวันเกิดของลูกค้า  กรุณาตรวจสอบ";
                    return;
                }
                L_csn.Text = cus.csn.ToString().Trim();
                G_csn.Text = cus.csn.ToString().Trim();
                E_thainame.Text = cus.name.ToString().Trim();
                E_thaisurname.Text = cus.surname.ToString().Trim();
                G_Mem_Name_T.Text = cus.name.ToString().Trim();
                G_Mem_Surname_T.Text = cus.surname.ToString().Trim();
                E_expire.Text = cus.expiredate.ToString().Trim() != "0" ? cus.expiredate.ToString().Trim() : "";
                E_birthdate_pw.Text = cus.birthdate.ToString().Trim();
                E_birthdate.Text = cus.birthdate.ToString().Trim();
                E_appdate.Text = G_date97.Text.Trim().Substring(6, 2) + "/" +
                                   G_date97.Text.Trim().Substring(4, 2) + "/" +
                                   G_date97.Text.Trim().Substring(0, 4);

                if (G_brn.Text.Trim() != "")
                {
                    E_faxdate.Text = cus.faxdate.ToString().Trim();
                    E_faxtime.Text = cus.faxtime.ToString().Trim();
                    D_totalterm.Text = cus.P1TERM.ToString().Trim();
                }

                D_titlethai.Value = cus.Title.ToString().Trim();

                Check_AMLO();
                Check_RF_CM();

                if (G_brn.Text.Trim() != "")
                {
                    G_appno.Text = cus.P1APNO.ToString().Trim();

                    if (cus.P1CSNO.ToString().Trim() != "")
                    {
                        Load_Vendor();
                        D_vendor.Value = cus.Vendor.ToString().Trim();
                        D_campaign.Items.Add(new ListEditItem(cus.P1CAMP.ToString().Trim() + " : " + cus.C01CNM.ToString().Trim(), cus.P1CAMP.ToString().Trim()));
                        D_product.Items.Add(new ListEditItem(cus.P1ITEM.ToString().Trim() + " : " + cus.t40des.ToString().Trim(), cus.P1ITEM.ToString().Trim()));
                        D_campaign.SelectedIndex = 1;
                        D_product.SelectedIndex = 1;
                        if (cus.P1RESN.ToString().Trim() != "")
                        {
                            L_pendingstatus.Text = cus.P1RESN.ToString().Trim() + " : " + cus.G25DES.ToString().Trim();
                        }
                    }
                }

                string BL_Percent = "", WPOLR = "";
                bool call_GNSRBL = iLDataSubroutine.Call_GNSRBL(E_idcard.Text.Trim(), E_thainame.Text.Trim(), E_thaisurname.Text.Trim(),
                                                     ref BL_Percent, ref Error, ref WPOLR, m_userInfo.BizInit, m_userInfo.BranchNo);
                //call_GNSRBL = busobj.Call_GNSRBL(E_idcard.Text.Trim(), E_thainame.Text.Trim(), E_thaisurname.Text.Trim(),
                //                                     ref BL_Percent, ref Error, ref WPOLR, m_userInfo.BizInit, m_userInfo.BranchNo);
                dataCenter.CloseConnectSQL();

                if (Convert.ToInt16(BL_Percent.ToString().Trim()) > 0)
                {
                    L_message.Text = "BLACKLIST : " + BL_Percent.ToString().Trim() + "%";
                }

                if (L_csn.Text.Trim() == "")
                {
                    D_titlethai.Focus();
                }
                else
                {
                    if ((D_vendor.Text.Trim() != "--- Select ---") & (D_vendor.Text.Trim() != ""))
                    {
                        E_mobile_H.Text = cus.Mobile.ToString().Trim();
                        P_data1.Enabled = false;
                        P_data2.Enabled = false;
                        P_confirmHead.ClientVisible = true;
                        B_confirm_show.Text = "Confirm";
                        B_cancelconfirm.Enabled = true;
                        G_appno_show.Text = "Application No. " + G_appno.Text.Trim();
                        if (L_pendingstatus.Text.Trim() == "")
                        {
                            L_resultbureau.Text = "";
                            L_resulcrewview.Text = "";
                            L_confirm.Text = "Have Consent & Check CREDIT BUREAU?";
                        }
                        else
                        {
                            if (L_pendingstatus.Text.Trim().Substring(0, 4) == "PD11")
                            {
                                L_resultbureau.Text = "";
                                L_resulcrewview.Text = "";
                                L_confirm.Text = "Have Consent & Check CREDIT BUREAU?";
                            }
                            if (L_pendingstatus.Text.Trim().Substring(0, 4) == "PD08")
                            {
                                L_resultbureau.Text = "Result from Credit Bureau = " + cus.BureauResult.ToString().Trim() + "-" + cus.G101ED?.ToString().Trim();
                                L_confirm.Text = "Send Document Completed ?";
                                G_bureau.Text = cus.BureauResult.ToString().Trim();
                            }
                            if (L_pendingstatus.Text.Trim().Substring(0, 4) == "PD19")
                            {
                                L_resultbureau.Text = "Result from Credit Bureau = " + cus.BureauResult.ToString().Trim() + "-" + cus.G101ED?.ToString().Trim();
                                L_confirm.Text = "Send Document Completed ?";
                                G_bureau.Text = cus.BureauResult.ToString().Trim();
                                P_data1.Visible = true;
                                P_data2.Visible = true;
                                P_confirmHead.ClientVisible = false;
                                L_message.Text = "";
                                L_pendingstatus.Text = "";
                                //Send Value to Judgment
                                UC_Judgment.Visible = true;
                                UC_Judgment.CSN = G_csn.Text.Trim();
                                UC_Judgment.BrnNo = m_userInfo.BranchApp.ToString();
                                UC_Judgment.AppNo = G_appno.Text.Trim();
                                UC_Judgment.appDate = E_appdate.Text.Trim().Substring(6, 4) + E_appdate.Text.Trim().Substring(3, 2) + E_appdate.Text.Trim().Substring(0, 2);
                                UC_Judgment.Status = "STEP1";
                                UC_Judgment.bindData();
                                P_judgment.ClientVisible = true;
                            }
                        }
                    }
                    else
                    {
                        E_birthdate_pw.Text = "";
                        E_birthdate.Text = "";
                        E_birthdate_pw.Focus();
                    }
                }

                if (L_csn.Text.Trim() != "")
                {
                    if (cus.m00cst.ToString().Trim() == "2")
                    {
                        L_message.Text = "ID ของลูกค้ามีข้อมูลในระบบเป็นนิติบุคคล ไม่สามารถทำรายการได้";
                        B_save.ClientEnabled = false;
                        return;
                    }
                    dataCenter.CloseConnectSQL();


                    string RL_contract = "";
                    string cmdRLMS02 = @"select p2brn, p2del, max(p2cndt) as p2cndt from AS400DB01.RLOD0001.rlms02 WITH (NOLOCK) " +
                                                 "where p2csno = " + L_csn.Text.Trim() + " and p2del <> 'X' " +
                                                 "group by p2brn, p2del " +
                                                 "order by p2cndt desc ";
                    var resRLMS02 = await dataCenter.GetDataset<DataTable>(cmdRLMS02, CommandType.Text);
                    if (resRLMS02.success)
                    {
                        foreach (DataRow rLMS02 in resRLMS02.data.Tables[0].Rows)
                        {
                            if (rLMS02["p2brn"].ToString().Trim() == "911")
                            {
                                if (rLMS02["p2del"].ToString().Trim() == "")
                                {
                                    L_message.Text = "ลูกค้ามีสัญญา RL Branch 911 Active ไม่สามารถทำการอนุมัติได้";
                                    B_save.ClientEnabled = false;
                                    return;
                                }
                                RL_contract = rLMS02["p2cndt"].ToString().Trim();
                                string cmdILMS02 = @"select max(p2cndt) as p2cndt from AS400DB01.ILOD0001.ilms02 WITH (NOLOCK) " +
                                                             "where p2csno = " + L_csn.Text.Trim() + " and p2del <> 'X' ";
                                var resILMS02 = await dataCenter.Get<ILMS02>(cmdILMS02, CommandType.Text);
                                int count_ILcontract = 0;
                                if (resILMS02.success)
                                {
                                    count_ILcontract = 1;
                                    if (Convert.ToDecimal(RL_contract.ToString()) > Convert.ToDecimal(resILMS02.data.P2CNDT.ToString().Trim()))
                                    {
                                        L_message.Text = "สัญญา RL ล่าสุดของลูกค้าเป็น Branch 911 ไม่สามารถทำการอนุมัติได้";
                                        B_save.ClientEnabled = false;
                                        return;
                                    }
                                }
                                if (count_ILcontract == 0)
                                {
                                    L_message.Text = "สัญญา RL ล่าสุดของลูกค้าเป็น Branch 911 ไม่สามารถทำการอนุมัติได้";
                                    B_save.ClientEnabled = false;
                                    return;
                                }
                            }
                        }
                    }
                    DS.Clear();
                    dataCenter.CloseConnectSQL();


                    B_save.ClientEnabled = true;
                }
            }
        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            L_message.Text = "Error : กรุณาค้นหาอีกครั้ง " + ex.Message;
            dataCenter.CloseConnectSQL();

            return;
        }


        try
        {
            string WPHSTS = "", WPMSG = "", WPERR = "";
            bool res_cs = iLDataSubroutine.Call_GNSRCS(E_idcard.Text.Trim(), "IL", m_userInfo.BranchApp.ToString(), "1", m_userInfo.BizInit.ToString(), m_userInfo.BranchNo, ref WPHSTS, ref WPERR, ref WPMSG);
            //res_cs = busobj.Call_GNSRCS(E_idcard.Text.Trim(), "IL", m_userInfo.BranchApp.ToString(), "1", m_userInfo.BizInit.ToString(), m_userInfo.BranchNo, ref WPHSTS, ref WPERR, ref WPMSG);
            dataCenter.CloseConnectSQL();

            if (WPHSTS == "N")
            {
                E_custtype.Text = "New Customer";
                D_titlethai.Focus();

                P_data2.Enabled = true;

                B_save.Enabled = true;
                E_idcard_pw.Enabled = false;
                E_idcard.Enabled = false;
            }
            else
            {
                E_custtype.Text = "Old Customer";
                if ((D_vendor.Text.Trim() == "--- Select ---") || (D_vendor.Text.Trim() == ""))
                {
                    E_birthdate_pw.Focus();
                }

                P_data2.Enabled = true;
                B_save.Enabled = true;
                E_idcard_pw.Enabled = false;
                E_idcard.Enabled = false;
            }
            if ((D_vendor.Text.Trim() != "--- Select ---") & (D_vendor.Text.Trim() != ""))
            {
                P_data1.Enabled = false;
                P_data2.Enabled = false;
            }



        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //L_message.Text = ex.Message.ToString(); 
        }
    }
    private bool SendDocumentCompleted(ref string S_confirm, ref string S_resultbureau)
    {
        S_confirm = "";
        S_resultbureau = "";
        return true;
    }
    protected async void B_save_Click(object sender, EventArgs e)
    {
        L_message.Text = "";
        if (E_idcard_pw.Text.Trim() != E_idcard.Text.Trim())
        {
            L_message.Text = "หมายเลขบัตรประชาชนไม่ตรงกับที่ใส่ก่อนหน้า กรุณาใส่หมายเลขบัตรประชาชนอีกครั้ง";
            Key_IDCard();
            return;
        }

        if (E_idcard.Text.Trim().Length != 13)
        {
            L_message.Text = "ระบุหมายเลขบัตรประชาชนไม่ครบ 13 หลัก";
            Key_IDCard();
            return;
        }
        try
        {
            ILDataCenterMssql dataCenterMssql = new ILDataCenterMssql();
            ILDataCenter busobj = new ILDataCenter();
            DataCenter dataCenter = new DataCenter();
            ILDataSubroutine iLDataSubroutine = new ILDataSubroutine();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            busobj.UserInfomation = m_userInfo;
            DataSet DS = new DataSet();
            DataSet DSTitle = new DataSet();
            string Error = "", ErrorMsg = "";
            bool call_GNSRCID = iLDataSubroutine.Call_GNSRCID(E_idcard.Text.Trim(), ref Error, m_userInfo.BizInit, m_userInfo.BranchNo);
            //call_GNSRCID = busobj.Call_GNSRCID(E_idcard.Text.Trim(), ref Error, m_userInfo.BizInit, m_userInfo.BranchNo);

            if (Error.ToString().Trim() == "Y")
            {
                L_message.Text = "หมายเลขบัตรประชาชนไม่ถูกต้องกรุณาตรวจสอบ";
                Key_IDCard();

                return;
            }


            if (D_titlethai.SelectedIndex == 0)
            {
                L_message.Text = "กรุณาระบุ 'Title' ";
                return;
            }
            //   var conn_general = new Connect_GeneralAPI();
            DataTable dtTitleName = (DataTable)Cache["ds_TitleN"];
            if (dtTitleName == null)
            {
                try
                {
                    DSTitle = dataCenterMssql.getGeneralCenter("TitleID");
                    dtTitleName = DSTitle.Tables[0];
                    // dtTitleName = conn_general.GetGeneralTitleName();

                }
                catch (Exception ex)
                {
                    Utility.WriteLog(ex);
                    //throw new ArgumentException(ex.Message.ToString() + " \r\n ");
                }
            }
            foreach (DataRow dr in dtTitleName.Rows)
            {
                if (dr["code"].ToString().Trim() == D_titlethai.Value.ToString().Trim())
                    G_sex.Text = dr["shortName"].ToString().Trim();
            }

            if (E_thainame.Text.Trim() == "")
            {
                L_message.Text = "กรุณาระบุ ''Thai Name'' ";
                return;
            }
            if (E_thaisurname.Text.Trim() == "")
            {
                L_message.Text = "กรุณาระบุ ''Thai SurName'' ";
                return;
            }
            bool call_GNSRNM = iLDataSubroutine.Call_GNSRNM(E_thainame.Text.Trim(), "ก", "T", ref Error, ref ErrorMsg, m_userInfo.BizInit, m_userInfo.BranchNo);

            if (Error.ToString().Trim() == "Y")
            {
                L_message.Text = "กรุณาใส่ชื่อลูกค้าเป็นภาษาไทย";

                return;
            }
            //Check SurName Thai
            call_GNSRNM = iLDataSubroutine.Call_GNSRNM(E_thaisurname.Text.Trim(), "ก", "T", ref Error, ref ErrorMsg, m_userInfo.BizInit, m_userInfo.BranchNo);
            //call_GNSRNM = busobj.Call_GNSRNM(E_thaisurname.Text.Trim(), "ก", "T", ref Error, ref ErrorMsg, m_userInfo.BizInit, m_userInfo.BranchNo);

            if (Error.ToString().Trim() == "Y")
            {
                L_message.Text = "กรุณาใส่นามสกุลลูกค้าเป็นภาษาไทย";

                return;
            }
            if (E_birthdate_pw.Text.Trim() == "" || E_birthdate.Text.Replace("/", "").Trim() == "")
            {
                L_message.Text = "กรุณาระบุ  ''Birth Date'' ";
                return;
            }

            if (E_birthdate_pw.Text.Trim() != E_birthdate.Text.Replace("/", "").Trim())
            {
                L_message.Text = "''Birth Date'' ไม่ตรงกัน กรุณาระบุใหม่ ";
                return;
            }

            Error = "";
            bool call_GNP0221 = iLDataSubroutine.Call_GNP0221(E_birthdate.Text.Trim().Substring(0, 2) +
                                                    E_birthdate.Text.Trim().Substring(3, 2) +
                                                    E_birthdate.Text.Trim().Substring(6, 4), ref Error, m_userInfo.BizInit, m_userInfo.BranchNo);


            if (Error.ToString().Trim() != "")
            {
                L_message.Text = "Birth Date ไม่ถูกต้องกรุณาตรวจสอบ";

                return;
            }

            if (E_expire.Text.Trim().Length != 10)
            {
                L_message.Text = "กรุณาระบุ Expire Date ให้ครบถ้วน";

                return;
            }
            call_GNP0221 = iLDataSubroutine.Call_GNP0221(E_expire.Text.Trim().Substring(0, 2) +
                                               E_expire.Text.Trim().Substring(3, 2) +
                                               E_expire.Text.Trim().Substring(6, 4), ref Error, m_userInfo.BizInit, m_userInfo.BranchNo);


            if (Error.ToString().Trim() != "")
            {
                L_message.Text = "Expire Date ไม่ถูกต้องกรุณาตรวจสอบ";

                return;
            }
            call_GNP0221 = iLDataSubroutine.Call_GNP0221(E_appdate.Text.Trim().Substring(0, 2) +
                                               E_appdate.Text.Trim().Substring(3, 2) +
                                               E_appdate.Text.Trim().Substring(6, 4), ref Error, m_userInfo.BizInit, m_userInfo.BranchNo);


            if (Error.ToString().Trim() != "")
            {
                L_message.Text = "Application Date ไม่ถูกต้องกรุณาตรวจสอบ";

                return;
            }
            call_GNP0221 = iLDataSubroutine.Call_GNP0221(E_faxdate.Text.Trim().Substring(0, 2) +
                                               E_faxdate.Text.Trim().Substring(3, 2) +
                                               E_faxdate.Text.Trim().Substring(6, 4), ref Error, m_userInfo.BizInit, m_userInfo.BranchNo);
            //call_GNP0221 = busobj.Call_GNP0221(E_faxdate.Text.Trim().Substring(0, 2) +
            //                                   E_faxdate.Text.Trim().Substring(3, 2) +
            //                                   E_faxdate.Text.Trim().Substring(6, 4), ref Error, m_userInfo.BizInit, m_userInfo.BranchNo);

            if (Error.ToString().Trim() != "")
            {
                L_message.Text = "Fax Date ไม่ถูกต้องกรุณาตรวจสอบ";

                return;
            }

            int birthdate = Convert.ToInt32(E_birthdate.Text.Trim().Substring(6, 4) + E_birthdate.Text.Trim().Substring(3, 2) + E_birthdate.Text.Trim().Substring(0, 2));
            int expiredate = Convert.ToInt32(E_expire.Text.Trim().Substring(6, 4) + E_expire.Text.Trim().Substring(3, 2) + E_expire.Text.Trim().Substring(0, 2));
            int appdate = Convert.ToInt32(E_appdate.Text.Trim().Substring(6, 4) + E_appdate.Text.Trim().Substring(3, 2) + E_appdate.Text.Trim().Substring(0, 2));
            int faxdate = Convert.ToInt32(E_faxdate.Text.Trim().Substring(6, 4) + E_faxdate.Text.Trim().Substring(3, 2) + E_faxdate.Text.Trim().Substring(0, 2));

            if (expiredate <= birthdate)
            {
                L_message.Text = "Expire Date ต้องมากกว่า Birth Date";

                return;
            }
            if (appdate > Convert.ToInt32(G_date97.Text.Trim()))
            {
                L_message.Text = "Application Date ต้องน้อยกว่าหรือเท่ากับวันที่ปัจจุบัน";

                return;
            }

            string CalcDate = "";
            bool call_GNP023 = iLDataSubroutine.Call_GNP023(G_date97.Text, "YMD", "B", "30", "D", "-",
                                          ref CalcDate, ref Error, m_userInfo.BizInit, m_userInfo.BranchNo);
            //call_GNP023 = busobj.Call_GNP023(G_date97.Text, "YMD", "B", "30", "D", "-",
            //                                      ref CalcDate, ref Error, m_userInfo.BizInit, m_userInfo.BranchNo);

            if (expiredate < Convert.ToInt32(G_date97.Text.Trim()))
            {
                if ((expiredate >= Convert.ToInt32(CalcDate)) & (expiredate < Convert.ToInt32(G_date97.Text.Trim())))
                {
                    L_message.Text = "บัตรหมดอายุแล้ว โปรดตรวจสอบ";
                }
                if (expiredate < Convert.ToInt32(CalcDate))
                {
                    L_message.Text = "บัตรหมดอายุ > 30 วัน ไม่สามารถอนุมัติได้";

                }
            }
            else
            {
                Error = "";
                string formatdmy = "DMY", yeartype = "B";
                bool call_ILP036 = iLDataSubroutine.Call_ILP036(E_expire.Text.Replace("/", "").Trim(),
                                          E_birthdate.Text.Replace("/", "").Trim(),
                                          E_appdate.Text.Replace("/", "").Trim(),
                                          formatdmy.ToString(), yeartype.ToString(),
                                          ref Error, m_userInfo.BizInit, m_userInfo.BranchNo);


                if (Error.ToString().Trim() != "")
                {
                    L_message.Text = "วันหมดอายุบัตรมากกว่า 9 ปี โปรดตรวจสอบ";
                }
            }

            call_GNP023 = iLDataSubroutine.Call_GNP023(G_date97.Text.Trim(), "YMD", "B", "75", "D", "-",
                                                  ref CalcDate, ref Error, m_userInfo.BizInit, m_userInfo.BranchNo);
            //call_GNP023 = busobj.Call_GNP023(G_date97.Text.Trim(), "YMD", "B", "75", "D", "-",
            //                                      ref CalcDate, ref Error, m_userInfo.BizInit, m_userInfo.BranchNo);

            if (appdate < Convert.ToInt32(CalcDate))
            {
                L_message.Text = "Application Date ย้อนหลังมากกว่า 75 วัน ไม่สามารถบันทึกข้อมูลได้";

                return;
            }
            if (faxdate > Convert.ToInt32(G_date97.Text.Trim()))
            {
                L_message.Text = "Receive fax date ต้องน้อยกว่าหรือเท่ากับวันที่ปัจจุบัน";

                return;
            }
            if (faxdate < Convert.ToInt32(CalcDate))
            {
                L_message.Text = "Receive Fax Date ย้อนหลังมากกว่า 75 วัน ไม่สามารถบันทึกข้อมูลได้";

                return;
            }

            if (Convert.ToInt32(E_faxtime.Text.Replace(":", "").Trim()) == 0)
            {
                L_message.Text = "Please key fax time";

                return;
            }

            int currenttime = Convert.ToInt32(m_UpdTime.ToString().PadLeft(6, '0').Substring(0, 4));
            int faxtime = Convert.ToInt32(E_faxtime.Text.Trim().Substring(0, 2) + E_faxtime.Text.Trim().Substring(3, 2));
            if ((faxdate == Convert.ToInt32(G_date97.Text.Trim())) & (faxtime > currenttime))
            {
                L_message.Text = "Please Verify Receive Fax Time <= " + m_UpdTime.ToString().PadLeft(6, '0').Substring(0, 2) + ":" + m_UpdTime.ToString().PadLeft(6, '0').Substring(2, 2) + " ";

                return;
            }

            if (D_applyvia.Text.Trim() == "")
            {
                L_message.Text = "กรุณาระบุ ''Apply Via'' ";

                return;
            }
            if (D_applytype.Text.Trim() == "")
            {
                L_message.Text = "กรุณาระบุ ''Apply Type'' ";

                return;
            }
            if (D_applychannel.Text.Trim() == "")
            {
                L_message.Text = "กรุณาระบุ ''Apply Channel'' ";

                return;
            }
            if (D_subchannel.Items.Count > 0)
            {
                if (D_subchannel.Text.Trim() == "")
                {
                    L_message.Text = "กรุณาระบุ ''Sub Apply Channel'' ";

                    return;
                }
            }
            if (D_totalterm.Text.Trim() == "")
            {
                L_message.Text = "กรุณาระบุ ''Total Term'' ";

                return;
            }

            if ((D_vendor.Text.Trim() == "--- Select ---") || (D_vendor.Text.Trim() == "") || (D_vendor.Value == null))
            {
                L_message.Text = "กรุณาระบุ ''Vendor'' ";

                return;
            }
            if ((D_campaign.Text.Trim() == "--- Select ---") || (D_campaign.Text.Trim() == "") || (D_campaign.Value == null || D_campaign.SelectedIndex <= 0))
            {
                L_message.Text = "กรุณาระบุ ''Campaign'' ";

                return;
            }
            if ((D_product.Text.Trim() == "--- Select ---") || (D_product.Text.Trim() == "") || (D_product.Value == null) || D_product.SelectedIndex < 0)
            {
                L_message.Text = "กรุณาระบุ ''Product'' ";

                return;
            }

            if (E_mobile_H.Text.Trim() != "")
            {
                string prmOTYPE = "";
                bool call_GNSR48 = iLDataSubroutine.Call_GNSR48(E_mobile_H.Text.Trim(), "3", ref Error, ref ErrorMsg, m_userInfo.BizInit, m_userInfo.BranchNo, ref prmOTYPE);

                if (Error.ToString().Trim() == "Y")
                {
                    L_message.Text = "เบอร์ Mobile รูปแบบไม่ถูกต้อง";

                    return;
                }
                if (prmOTYPE != "M")
                {
                    L_message.Text = "เบอร์ Mobile รูปแบบไม่ถูกต้อง";

                    return;
                }

            }
            P_data1.Enabled = false;
            P_data2.Enabled = false;
            G_appno_show.Text = "";
            L_resultbureau.Text = "";
            L_resulcrewview.Text = "";
            dataCenter.CloseConnectSQL();

            L_confirm.Text = "Do you want to Save KEY-IN STEP1?";
            P_confirmHead.ClientVisible = true;
            B_confirm_show.Text = "Confirm";
            B_cancelconfirm.Enabled = true;
        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //L_message.Text = ex.Message.ToString();
        }

    }

    public string CalCTel(string strPhone)
    {
        string aa = "", bb = "", strtext = "", maxtel = "";
        int i = 0, j = 0, jj = 0, jjj = 0, maxtelno = 0, TelDiff = 0;

        for (i = 1; i <= 10; i++)
        {
            telno[i] = "";
        }
        aa = strPhone;
        strtext = "";
        j = 1;
        for (i = 1; i < aa.Length + 1; i++)
        {
            bb = aa.Substring(i - 1, 1);
            if (bb == "-")
            {
                telno[j] = strtext;
                break;
            }
            else
            {
                if (bb == ",")
                {
                    telno[j] = strtext;
                    j = j + 1;
                    bb = "";
                    strtext = "";
                }
            }
            strtext = strtext + bb;
        }

        telno[j] = strtext;

        if (bb == "-")
        {
            for (jjj = i + 1; jjj <= aa.Length; jjj++)
            {
                maxtel = maxtel + aa.Substring(jjj - 1, 1);
            }

            TelDiff = Convert.ToInt32(aa.Substring(0, 9 - maxtel.Length) + maxtel) - Convert.ToInt32(telno[j]);
            maxtelno = Convert.ToInt32(telno[j]) + TelDiff;

            for (jj = j + 1; jj <= 10; jj++)
            {
                maxtel = "0" + (Convert.ToInt32(telno[jj - 1]) + 1).ToString();
                if (Convert.ToInt32(maxtel) > maxtelno)
                {
                    break;
                }
                else
                {
                    telno[jj] = "0" + (Convert.ToInt32(telno[jj - 1]) + 1).ToString();
                }
            }
        }
        return "";
    }

    void InsertTel(string TelText, string TelAdr, string TelType, string TelExt, string refType, string refSEQ, int i_addr, ILDataCenter busobj1)
    {
        int i = 0;
        if (TelText != "0")
        {
            CalCTel(TelText);
            for (i = 1; i <= 99; i++)
            {
                if ((i == 1) || (telno[i] != ""))
                {
                    InsertCSMS12(telno[i], TelAdr, TelType, TelExt, refType, refSEQ, i, i_addr, busobj1);
                }
            }
        }
    }

    async void InsertCSMS12(string Teleno, string AddCode, string TelType, string TeleExt, string refType, string refSEQ, int iSeq, int cnt_addr, ILDataCenter busobj2)
    {
        if (E_sub_succuss.Text == "")
        {
            //waiting reduce user connection
            ILDataCenter busobj_csms12 = new ILDataCenter();
            DataCenter dataCenter = new DataCenter();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            busobj_csms12.UserInfomation = m_userInfo;
            DataSet DS = new DataSet();
            iDB2Command cmd1 = new iDB2Command();

            int w_icnt = 0, affectedRows = 0;
            E_sub_succuss.Text = "";
            //Todo : Custelephone
            string cmdCusTelephone = $@"SELECT a.ID,a.CustID,a.CustRefID,a.AddressCodeID,a.TelephoneTypeID,TelephoneNumber,ExtensionNumber
                                          ,Sequence,RecordStatus,Application,CreateBy,CreateDate,UpdateBy,UpdateDate,IsDelete
                                          ,SysStartTime,SysEndTime,ChangedBy,Seq,TelephoneTypeOtherID
                                      FROM CustomerDB01.CustomerInfo.CustomerTelephone a WITH (NOLOCK)
                                        LEFT JOIN CustomerDB01.CustomerInfo.CustomerGenerl b WITH (NOLOCK) ON (a.CustID = b.ID)
                                        LEFT JOIN CustomerDB01.CustomerInfo.CustomerReference c WITH (NOLOCK) ON (a.CustRefID = c.ID AND a.CustID = c.CustID)
                                        WHERE b.CISNumber = {G_csn.Text.Trim()} 
                                        AND c.ReferenceID = (SELECT TOP(1) ID FROM GeneralDB01.GeneralInfo.GeneralCenter WITH (NOLOCK) WHERE code = {refType} AND Type = 'ReferenceID') 
                                        AND c.Sequence = {refSEQ}
                                        AND a.AddressCodeID = (SELECT TOP(1) ID FROM GeneralDB01.GeneralInfo.GeneralCenter WITH (NOLOCK) WHERE code = {AddCode} AND Type = 'AddressCodeID')
                                        AND a.TelephoneTypeID = (SELECT TOP(1) ID FROM GeneralDB01.GeneralInfo.GeneralCenter WITH (NOLOCK) WHERE code = {TelType} AND Type = 'TelephoneTypeID')";

            if ((cnt_addr == 1) & (iSeq == 1))
            {
                try
                {
                    var resSel = await dataCenter.GetDataset<DataTable>(cmdCusTelephone, CommandType.Text);
                    if (resSel.success)
                        DS = resSel.data;
                }
                catch (Exception ex)
                {
                    Utility.WriteLog(ex);
                    E_sub_succuss.Text = "Error";
                    //L_message.Text = ex.Message.ToString();
                    dataCenter.CloseConnectSQL();
                }
                if (DS != null)
                {
                    if (DS.Tables[0].Rows.Count > 0)
                    {
                        cmdCusTelephone = $@"DELETE FROM CustomerDB01.CustomerInfo.CustomerTelephone WITH (NOLOCK)
                                            WHERE CustID = (SELECT TOP(1) ID FROM CustomerDB01.CustomerInfo.CustomerGenerl WITH (NOLOCK) WHERE CISNumber = {G_csn.Text.Trim()})
                                            AND CustRefID = (SELECT TOP(1) ID FROM CustomerDB01.CustomerInfo.CustomerReference WITH (NOLOCK) WHERE Sequence = {refSEQ} 
                                            AND ReferenceID = (SELECT TOP(1) ID FROM GeneralDB01.GeneralInfo.GeneralCenter WITH (NOLOCK) WHERE code = {refType} AND Type = 'ReferenceID'))
                                            AND AddressCodeID = (SELECT TOP(1) ID FROM GeneralDB01.GeneralInfo.GeneralCenter WITH (NOLOCK) WHERE code = {AddCode} AND Type = 'AddressCodeID')
                                            AND TelephoneTypeID = (SELECT TOP(1) ID FROM GeneralDB01.GeneralInfo.GeneralCenter WITH (NOLOCK) WHERE code = {TelType} AND Type = 'TelephoneTypeID')";

                        affectedRows = -1;
                        try
                        {
                            //if (dataCenter.SqlCon.State != ConnectionState.Open)
                            //    dataCenter.SqlCon.Open();
                            //dataCenter.Sqltr = dataCenter.SqlCon.BeginTransaction();
                            var resDel = await dataCenter.Execute(cmdCusTelephone, CommandType.Text, true);
                            affectedRows = resDel.afrows;
                            if (affectedRows < 0)
                            {
                                Utility.WriteLogString(resDel.message.ToString(), cmdCusTelephone);
                                E_sub_succuss.Text = "Error";
                                L_message.Text = "Error on delete CustomerTelephone ";
                                dataCenter.RollbackMssql();
                                dataCenter.CloseConnectSQL();
                            }
                        }
                        catch (Exception ex)
                        {
                            Utility.WriteLog(ex);
                            E_sub_succuss.Text = "Error";
                            L_message.Text = "Error on delete CustomerTelephone ";
                            dataCenter.RollbackMssql();
                            dataCenter.CloseConnectSQL();
                        }

                    }
                }
            }
            w_icnt = 0;
            cmdCusTelephone = $@"SELECT MAX([Sequence]) as max_seq FROM CustomerDB01.CustomerInfo.CustomerTelephone a WITH (NOLOCK)
                                 WHERE a.CustID = (SELECT TOP(1) ID FROM CustomerDB01.CustomerInfo.CustomerGenerl WITH (NOLOCK) WHERE CISNumber = {G_csn.Text.Trim()})
                                 AND a.CustRefID = (SELECT TOP(1) ID FROM CustomerDB01.CustomerInfo.CustomerReference b WITH (NOLOCK) WHERE Sequence = {refSEQ} AND a.CustID = b.CustID 
                                 AND a.ReferenceID = (SELECT TOP(1) ID FROM GeneralDB01.GeneralInfo.GeneralCenter WITH (NOLOCK) WHERE code = {refType} AND Type = 'ReferenceID'))
                                 AND a.AddressCodeID = (SELECT TOP(1) ID FROM GeneralDB01.GeneralInfo.GeneralCenter WITH (NOLOCK) WHERE code = {AddCode} AND Type = 'AddressCodeID')
                                 AND a.TelephoneTypeID = (SELECT TOP(1) ID FROM GeneralDB01.GeneralInfo.GeneralCenter WITH (NOLOCK) WHERE code = {TelType} AND Type = 'TelephoneTypeID')";
            try
            {
                var resMAX = await dataCenter.GetDataset<DataTable>(cmdCusTelephone, CommandType.Text);
                DS = resMAX.data;
            }
            catch (Exception ex)
            {
                Utility.WriteLog(ex);
                //L_message.Text = ex.Message.ToString();
                dataCenter.CloseConnectSQL();
            }
            if (DS != null)
            {
                if (DS.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in DS.Tables[0].Rows)
                    {
                        if (dr["max_seq"].ToString().Trim() == "")
                        {
                            w_icnt = 1;
                        }
                        else
                        {
                            w_icnt = Convert.ToInt16(dr["max_seq"].ToString().Trim()) + 1;
                        }
                    }
                    DS.Clear();
                }
            }
            if ((Teleno != "**") & (Teleno != ""))
            {
                cmdCusTelephone = $@"INSERT INTO CustomerDB01.CustomerInfo.CustomerTelephone 
                                    (CustID,CustRefID,AddressCodeID,TelephoneTypeID
                                    ,Sequence,TelephoneNumber,ExtensionNumber,UpdateDate,UpdateBy
                                    ,Application)
                                    VALUES((SELECT TOP(1) ID FROM CustomerDB01.CustomerInfo.CustomerGeneral WHERE CISNumber = {G_csn.Text.Trim()}),
                                    (SELECT TOP(1) ID FROM CustomerDB01.CustomerInfo.CustomerReference a 
                                    LEFT JOIN CustomerDB01.CustomerInfo.CustomerReference b ON (a.CustID = b.ID) 
                                    LEFT JOIN GeneralDB01.GeneralInfo.GeneralCenter c ON (a.ReferenceID = c.ID AND c.Type = 'ReferenceID')
                                    LEFT JOIN CustomerDB01.CustomerInfo.CustomerGeneral d ON (a.CustID = d.ID) 
                                    WHERE c.Code = {refType} AND a.Sequence = {refSEQ} AND ),
                                    (SELECT TOP(1) ID FROM  CustomerDB01.CustomerInfo.CustomerAddress a
                                    LEFT JOIN GeneralDB01.GeneralInfo.GeneralCenter b ON (a.AddressCodeID = c.ID AND b.Type = 'AddressCodeID')
                                    WHERE b.Code = {AddCode}),
                                    (SELECT TOP(1) ID FROM GeneralDB01.GeneralInfo.GeneralCenter)
                                    WHERE Code = {TelType} AND Type = 'TelephoneTypeID'),
                                    {w_icnt.ToString()},{Teleno},{TeleExt},
                                    '{(int.Parse(G_date97.Text.Trim().Substring(6, 4)) - 543).ToString()}-{G_date97.Text.Trim().Substring(3, 2)}-{G_date97.Text.Trim().Substring(0, 2)} {m_UpdTime.ToString().PadLeft(6, '0').Substring(0, 2)}:{m_UpdTime.ToString().PadLeft(6, '0').Substring(3, 2)}:{m_UpdTime.ToString().PadLeft(6, '0').Substring(5, 2)}',
                                    '{m_userInfo.Username}','CHGDATA')";

                affectedRows = -1;
                try
                {
                    var resInsert = await dataCenter.Execute(cmdCusTelephone, CommandType.Text);
                    affectedRows = resInsert.afrows;
                    if (affectedRows < 0)
                    {
                        Utility.WriteLogString(resInsert.message.ToString(), cmdCusTelephone);
                        E_sub_succuss.Text = "Error";
                        L_message.Text = "Error on Insert CustomerTelephone ";
                        dataCenter.RollbackMssql();
                        dataCenter.CloseConnectSQL();
                    }
                }
                catch (Exception ex)
                {
                    Utility.WriteLog(ex);
                    E_sub_succuss.Text = "Error";
                    L_message.Text = "Error on Insert CustomerTelephone ";
                    dataCenter.RollbackMssql();
                    dataCenter.CloseConnectSQL();
                }

            }
            dataCenter.CommitMssql();
            dataCenter.CloseConnectSQL();
        }
    }

    protected void B_notecancel_Click(object sender, EventArgs e)
    {
        if (G_appno.Text.Trim() != "")
        {
            P_noteHead.ShowOnPageLoad = false;
            P_confirmHead.ClientVisible = true;
            B_confirm_show.Text = "Confirm";
            B_cancelconfirm.Enabled = true;
            return;
        }
        P_noteHead.ShowOnPageLoad = false;
        P_data1.Enabled = true;
        P_data2.Enabled = true;
    }

    protected async void B_note_Click(object sender, EventArgs e)
    {
        if (D_action.Text.Trim() == "")
        {
            L_message.Text = "Please select Action code for Pending Case";
            return;
        }
        if (D_reason.Text.Trim() == "")
        {
            L_message.Text = "Please select Reason code for Pending Case";
            return;
        }
        if (E_note.Text.Trim() == "")
        {
            L_message.Text = "Please Key Note for Pending Case";
            return;
        }

        ILDataCenter busobj = new ILDataCenter();
        DataCenter dataCenter = new DataCenter();
        ILDataSubroutine iLDataSubroutine = new ILDataSubroutine();
        UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
        busobj.UserInfomation = m_userInfo;
        DataSet DS = new DataSet();
        iDB2Command cmd = new iDB2Command();
        bool success = true;
        int affectedRows = 0;

        bool AddNote = false;
        string note1 = "", note2 = "", ErrMsgNote = "", PendingCode = "";

        cmd.Parameters.Clear();

        if (L_pending1.Text.Trim() == "Pending Code : PD11-เอกสาร Consent ไม่สมบูรณ์")
        {
            PendingCode = "PD11";
        }
        if (L_pending1.Text.Trim() == "Pending Code : PD08-ขอเอกสารเพิ่มเติมจากลูกค้า")
        {
            PendingCode = "PD08";
        }

        //Pending Consent                        
        cmd.Parameters.Clear();
        string cmdInsertILMS01 = @"Update AS400DB01.ILOD0001.ILMS01 set " +
                          "p1aprj = 'PD', " +
                          "p1loca = '150', " +
                          "p1auth = '" + m_userInfo.Username.ToString() + "', " +
                          "p1avdt = " + E_appdate.Text.Trim().Substring(6, 4) + E_appdate.Text.Trim().Substring(3, 2) + E_appdate.Text.Trim().Substring(0, 2) + ", " +
                          "p1avtm = " + m_UpdTime + ", " +
                          "p1resn = '" + PendingCode.ToString().Trim() + "', " +
                          "p1fill = CONCAT(SUBSTRING(p1fill,1,24),'1'), " +
                          "p1updt = " + G_date97.Text.Trim() + ", " +
                          "p1uptm = " + m_UpdTime + ", " +
                          "p1upus = '" + m_userInfo.Username.ToString() + "', " +
                          "p1prog = 'KEYINSTEP1', " +
                          "p1wsid = '" + m_userInfo.LocalClient + "' " +
                          "where p1brn = " + m_userInfo.BranchApp.ToString() + " and p1apno = " + G_appno.Text.Trim() + " ";

        affectedRows = -1;
        try
        {
            //if (dataCenter.SqlCon.State != ConnectionState.Open)
            //    dataCenter.SqlCon.Open();
            //dataCenter.Sqltr = dataCenter.SqlCon.BeginTransaction();
            var res = await dataCenter.Execute(cmdInsertILMS01, CommandType.Text, true);
            affectedRows = res.afrows;
            if (affectedRows < 0)
            {
                Utility.WriteLogString(res.message.ToString(), cmdInsertILMS01);
                success = false;
                L_message.Text = "Error on Update Pending ILMS01 ";
                goto commit_rollback;
            }
        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            success = false;
            L_message.Text = "Error on Update Pending ILMS01 ";
            goto commit_rollback;
        }


        if (E_note.Text.Trim().Length <= 100)
        {
            note1 = E_note.Text.Trim().Substring(0, E_note.Text.Trim().Length);
        }
        else
        {
            note1 = E_note.Text.Trim().Substring(0, 100);
        }
        if (E_note.Text.Trim().Length > 100)
        {
            note2 = E_note.Text.Trim().Substring(100, E_note.Text.Trim().Length - 100);
        }


    commit_rollback:
        if (success)
        {
            dataCenter.CommitMssql();
            dataCenter.CloseConnectSQL();
        }
        else
        {
            dataCenter.RollbackMssql();
            dataCenter.CloseConnectSQL();
            return;
        }
        try
        {
            Connect_NoteAPI noteAPI = new Connect_NoteAPI();
            //AddNote = iLDataSubroutine.CALL_CSSRW11("IL", E_idcard.Text.Trim(), D_action.Value.ToString(), D_reason.Value.ToString(),
            //                 E_note.Text.Trim(), note2, ref ErrMsgNote, m_userInfo.BizInit, m_userInfo.BranchNo);
            var resNote = noteAPI.AddNote(G_csn.Text.Trim(), "0", D_action.Value.ToString(), D_reason.Value.ToString(), E_note.Text.Trim() + note2, G_date97.Text.Trim(), m_UpdTime.ToString().PadLeft(6, '0').Trim()).Result;

            if (!resNote.success || ErrMsgNote.Trim() != "")
            {
                L_message.Text = "Cannot Save note : " + ErrMsgNote.ToString().Trim();
                return;
            }
            G_appno_show.Text = "";
            L_resultbureau.Text = "";
            L_resulcrewview.Text = "";
            if (L_pending1.Text.Trim() == "Pending Code : PD11-เอกสาร Consent ไม่สมบูรณ์")
            {
                L_confirm.Text = "Completed Pending Code : PD11";
            }
            if (L_pending1.Text.Trim() == "Pending Code : PD08-ขอเอกสารเพิ่มเติมจากลูกค้า")
            {
                L_confirm.Text = "Completed Pending Code : PD08";
            }
            B_confirm_show.Text = "OK";
            B_cancelconfirm.Enabled = false;
            P_noteHead.ShowOnPageLoad = false;
            P_confirmHead.ClientVisible = true;
        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //L_message.Text = ex.Message.ToString();
        }

    }

    protected async void B_cancelconfirm_Click(object sender, EventArgs e)
    {
        if (L_confirm.Text.Trim() == "Do you want to Save KEY-IN STEP1?")
        {
            P_confirmHead.ClientVisible = false;
            P_data1.Enabled = true;
            P_data2.Enabled = true;
            return;
        }
        string pending_date = G_date97.Text.Trim().Substring(6, 2) + "/" + G_date97.Text.Trim().Substring(4, 2) + "/" + G_date97.Text.Trim().Substring(0, 4);
        if (L_confirm.Text.Trim() == "Have Consent & Check CREDIT BUREAU?")
        {
            D_action.Items.Clear();
            D_reason.Items.Clear();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            L_pending1.Text = "Pending Code : PD11-เอกสาร Consent ไม่สมบูรณ์";
            L_pending2.Text = "Pending Date : " + pending_date.ToString() + ", Pending By : " + m_userInfo.Username.ToString();
            D_action.Items.Add(new ListEditItem("ADD" + " : " + "โน๊ตข้อความทั่วไป", "ADD"));
            D_reason.Items.Add(new ListEditItem("PD11" + " : " + "เอกสาร Consent ไม่สมบูรณ์", "PD11"));
            E_note.Text = "เอกสาร Consent ไม่สมบูรณ์";
            D_action.SelectedIndex = 1;
            D_reason.SelectedIndex = 1;
            P_confirmHead.ClientVisible = false;
            P_noteHead.ShowOnPageLoad = true;
            return;
        }
        if (L_confirm.Text.Trim() == "Credit Model Complete ?")//Pact 20170717 
        {
            B_confirm_show.Text = "Confirm";
            B_cancelconfirm.Text = "Cancel";
            ILDataCenter busobj = new ILDataCenter();
            DataCenter dataCenter = new DataCenter();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            busobj.UserInfomation = m_userInfo;
            DataSet DS = new DataSet();
            iDB2Command cmd = new iDB2Command();
            G_CRMD.Text = "N";
            int affectedRows;
            cmd.Parameters.Clear();
            string cmdUpdateCSMS13;
            if (G_CRRW.Text == "")
            {    // Up Credit Model Only
                cmdUpdateCSMS13 = @"Update AS400DB01.CSOD0001.CSMS13 set " +
                                "M13FIL = CONCAT(SUBSTRING(M13FIL,1,28), '" + G_CRMD.Text.Trim() + "', SUBSTRING(M13FIL, 30, LEN(M13FIL))) " +
                                "where m13app = 'IL'" + " and m13csn = '" + G_csn.Text.Trim() + "' and m13brn = '" + m_userInfo.BranchApp.ToString() + "' and m13apn = '" + G_appno.Text.Trim() + "' ";

            }
            else
            {   // Up Credit Reveiew and Credit Model
                cmdUpdateCSMS13 = @"Update AS400DB01.CSOD0001.CSMS13 set " +
                                "M13FIL = CONCAT(SUBSTRING(M13FIL,1,27), '" + G_CRRW.Text.Trim() + G_CRMD.Text.Trim() + "', SUBSTRING(M13FIL, 30, LEN(M13FIL))) " +
                                "where m13app = 'IL'" + " and m13csn = '" + G_csn.Text.Trim() + "' and m13brn = '" + m_userInfo.BranchApp.ToString() + "' and m13apn = '" + G_appno.Text.Trim() + "' ";

            }

            affectedRows = -1;
            try
            {
                var res = await dataCenter.Execute(cmdUpdateCSMS13, CommandType.Text);
                affectedRows = res.afrows;
                if (affectedRows < 0)
                {
                    Utility.WriteLogString(res.message.ToString(), cmdUpdateCSMS13);
                    L_message.Text = "Error on Update CSMS13 ";
                    dataCenter.RollbackMssql();
                    dataCenter.CloseConnectSQL();
                    return;
                }
            }
            catch (Exception ex)
            {
                Utility.WriteLog(ex);
                L_message.Text = "Error on Update CSMS13 ";
                dataCenter.RollbackMssql();
                dataCenter.CloseConnectSQL();
                return;
            }

            dataCenter.CommitMssql();
            dataCenter.CloseConnectSQL();


            if (G_REJECT.Text != "")  ////Auto Reject Bureau Pact 20170717
            {
                L_confirm.Text = G_REJECT.Text;// Pact 20170717 message reject                 
                B_confirm_show.Text = "OK";
                B_cancelconfirm.Enabled = false;
                G_aprj.Text = "";
                G_REJECT.Text = "";
                L_resultbureau.Text = "";
                L_resulcrewview.Text = "";
            }
            else
            {
                G_CRMD.Text = "N";
                L_confirm.Text = "Send Document Completed ?";
                L_resultbureau.Text = "";
                L_resulcrewview.Text = "";
            }
            return;
        }
        if (L_confirm.Text.Trim() == "Send Document Completed ?")
        {
            D_action.Items.Clear();
            D_reason.Items.Clear();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            L_pending1.Text = "Pending Code : PD08-ขอเอกสารเพิ่มเติมจากลูกค้า";
            L_pending2.Text = "Pending Date : " + pending_date.ToString() + ", Pending By : " + m_userInfo.Username.ToString();
            D_action.Items.Add(new ListEditItem("ADD" + " : " + "โน๊ตข้อความทั่วไป", "ADD"));
            D_reason.Items.Add(new ListEditItem("PD08" + " : " + "ขอเอกสารเพิ่มเติมจากลูกค้า", "PD08"));
            E_note.Text = "ขอเอกสารเพิ่มเติมจากลูกค้า";
            D_action.SelectedIndex = 1;
            D_reason.SelectedIndex = 1;
            P_confirmHead.ClientVisible = false;
            P_noteHead.ShowOnPageLoad = true;
            return;
        }
    }

    protected async void B_confirm_Click(object sender, EventArgs e)
    {
        if (B_confirm_show.Text == "OK") //กรณีพวก Auto Reject แล้วแสดงให้เลือกเฉพาะ OK
        {
            Clear_Screen();
            Key_IDCard();
            return;
        }

        Check_AMLO();
        Check_RF_CM();

        ILDataCenter busobj = new ILDataCenter();
        DataCenter dataCenter = new DataCenter();
        ILDataSubroutine iLDataSubroutine = new ILDataSubroutine();
        Connect_NcbAPI ncbAPI = new Connect_NcbAPI();
        UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
        busobj.UserInfomation = m_userInfo;
        DataSet DS = new DataSet();
        iDB2Command cmd = new iDB2Command();

        string Error = "", ErrorMsg = "";
        L_message.Text = "";
        L_resultbureau.Text = "";
        L_resulcrewview.Text = "";
        int birthdate = Convert.ToInt32(E_birthdate.Text.Trim().Substring(6, 4) + E_birthdate.Text.Trim().Substring(3, 2) + E_birthdate.Text.Trim().Substring(0, 2));
        try
        {
            if (L_confirm.Text.Trim() == "Do you want to Save KEY-IN STEP1?")
            {

                //Check Auto Reject Call RLSRAUR            
                string WPRJAC = "", WPRJCD = "", WPRJDS = "";
                Error = "";
                bool call_RLSRAUR = iLDataSubroutine.Call_RLSRAUR(E_idcard.Text.Trim(), birthdate.ToString(), E_thainame.Text.Trim(), E_thaisurname.Text.Trim(),
                                            "", "", "", "", "", "", "", ref WPRJAC, ref WPRJCD, ref WPRJDS, ref Error, "IL",
                                            m_userInfo.BizInit, m_userInfo.BranchNo);

                if ((WPRJAC.ToString().Trim() == "ID") & (WPRJCD.ToString().Trim() == "ID01"))
                {
                    L_message.Text = "ID Format incorrect.";

                    return;
                }
                if ((WPRJAC.ToString().Trim() == "AN") & (WPRJCD.ToString().Trim() == "CL4"))
                {
                    G_aprj.Text = "RJ";
                    G_loca.Text = "210";
                    G_reason.Text = WPRJCD.ToString().Trim();
                }
                if ((WPRJAC.ToString().Trim() == "B4") & (WPRJCD.ToString().Trim() == "BL4"))
                {
                    G_rsts.Text = "B";
                    G_aprj.Text = "RJ";
                    G_loca.Text = "210";
                    G_reason.Text = WPRJCD.ToString().Trim();
                }

                if ((WPRJAC.ToString().Trim() == "B1") & (WPRJCD.ToString().Trim() == "BL2"))
                {
                    G_rsts.Text = "B";
                    G_aprj.Text = "RJ";
                    G_loca.Text = "210";
                    G_reason.Text = WPRJCD.ToString().Trim();
                }

                //**  Check ID **//
                if ((WPRJAC.ToString().Trim() == "I1") & (WPRJCD.ToString().Trim() == "LL5"))
                {
                    G_aprj.Text = "RJ";
                    G_loca.Text = "210";
                    G_reason.Text = WPRJCD.ToString().Trim();
                }
                if ((WPRJAC.ToString().Trim() == "I2") & (WPRJCD.ToString().Trim() == "SL35"))
                {

                    G_aprj.Text = "RJ";
                    G_loca.Text = "210";
                    G_reason.Text = WPRJCD.ToString().Trim();
                }
                //*****************************//

                if (((WPRJAC.ToString().Trim() == "WO") || (WPRJAC.ToString().Trim() == "WL") ||
                     (WPRJAC.ToString().Trim() == "WS") || (WPRJAC.ToString().Trim() == "LC"))
                    & (WPRJCD.ToString().Trim() == "BL2"))
                {
                    G_aprj.Text = "RJ";
                    G_loca.Text = "210";
                    G_reason.Text = WPRJCD.ToString().Trim();
                }
                if (((WPRJAC.ToString().Trim() == "PP") || (WPRJAC.ToString().Trim() == "FD") || (WPRJAC.ToString().Trim() == "LG"))
                    & (WPRJCD.ToString().Trim() == "IL9"))
                {
                    G_aprj.Text = "RJ";
                    G_loca.Text = "210";
                    G_reason.Text = WPRJCD.ToString().Trim();
                }
                if (((WPRJAC.ToString().Trim() == "03") || (WPRJAC.ToString().Trim() == "PH"))
                    & (WPRJCD.ToString().Trim() == "IL8"))
                {
                    G_aprj.Text = "RJ";
                    G_loca.Text = "210";
                    G_reason.Text = WPRJCD.ToString().Trim();
                }
                if (G_AMLO.Text.Trim() == "Y")
                {
                    G_aprj.Text = "RJ";
                    G_loca.Text = "210";
                    G_reason.Text = "BL4";
                }
                if (G_RFCM.Text.Trim() == "Y")
                {
                    G_aprj.Text = "RJ";
                    G_loca.Text = "210";
                    G_reason.Text = "IL9";
                }

                string NoteDesc_ILMS38 = "";
                var resGNTB25 = dataCenter.GetDataset<DataTable>("select g25des from AS400DB01.GNOD0000.gntb25 WITH (NOLOCK) where g25rcd = '" + G_reason.Text.Trim() + "' ", CommandType.Text).Result;
                if (resGNTB25.success)
                    DS = resGNTB25.data;
                if (DS != null && DS.Tables.Count > 0)
                {
                    foreach (DataRow dr in DS.Tables[0]?.Rows)
                    {
                        NoteDesc_ILMS38 = dr["g25des"].ToString().Trim();
                    }
                    DS.Clear();
                }

                //Get Application No.
                string G_appno_prm = "";
                bool call_ILSR01 = iLDataSubroutine.Call_ILSR01(m_userInfo.BranchApp.ToString().PadLeft(3, '0'), "01", ref G_appno_prm, ref Error, ref ErrorMsg, m_userInfo.BizInit, m_userInfo.BranchNo);

                if (Error.ToString().Trim() == "Y")
                {
                    L_message.Text = ErrorMsg.ToString();

                    return;
                }
                G_appno.Text = G_appno_prm.ToString().Trim();

                //Get CSN No.
                string G_CSN_prm = "";
                bool call_CSSR10 = iLDataSubroutine.Call_CSSR10(E_idcard.Text.Trim(), ref G_CSN_prm, ref Error, ref ErrorMsg, m_userInfo.BizInit, m_userInfo.BranchNo);


                if (Error.ToString().Trim() == "Y")
                {
                    L_message.Text = ErrorMsg.ToString();

                    return;
                }
                if (G_CSN_prm.ToString() == "0")
                {
                    L_message.Text = "CSN = 0 Result from CSSR10";

                    return;
                }
                G_csn.Text = G_CSN_prm.ToString().Trim();


                //SAVE CSMS00, CSMS11, CSMS13, ILMS01
                bool success = true;
                int affectedRows = 0;

                //CSMS00
                bool Found_CSMS00 = false;
                var resFound_CSMS00 = await dataCenter.GetDataset<DataTable>("SELECT CISNumber as m00csn FROM CustomerDB01.CustomerInfo.CustomerGeneral WITH (NOLOCK) WHERE CISNumber = " + G_csn.Text.Trim() + " ", CommandType.Text);
                if (resFound_CSMS00.success)
                    DS = resFound_CSMS00.data;
                if (DS != null && DS.Tables.Count > 0)
                {
                    foreach (DataRow dr in DS.Tables[0].Rows)
                    {
                        if (dr["m00csn"].ToString().Trim() != "")
                        {
                            Found_CSMS00 = true;
                        }
                    }
                    DS.Clear();
                }
                dataCenter.CloseConnectSQL();


                bool Found_CSMS11 = false;
                string cmdFound_CSMS11 = @"SELECT CISNumber as m11csn FROM [CustomerDB01].[CustomerInfo].[CustomerAddress] a WITH (NOLOCK)
                                      LEFT JOIN [CustomerDB01].[CustomerInfo].CustomerGeneral b WITH (NOLOCK) ON a.CustID = b.ID
                                      LEFT JOIN [GeneralDB01].GeneralInfo.GeneralCenter c WITH (NOLOCK) ON a.AddressCodeID = c.ID
                                      WHERE b.CISNumber = " + G_csn.Text.Trim() + " and a.CustRefID = 0 and c.Code ='H' ";
                var resFound_CSMS11 = await dataCenter.GetDataset<DataTable>(cmdFound_CSMS11, CommandType.Text);
                if (resFound_CSMS11.success)
                    DS = resFound_CSMS11.data;
                if (DS != null && DS.Tables.Count > 0)
                {
                    foreach (DataRow dr in DS.Tables[0].Rows)
                    {
                        if (dr["m11csn"].ToString().Trim() != "")
                        {
                            Found_CSMS11 = true;
                        }
                    }
                    DS.Clear();
                }
                dataCenter.CloseConnectSQL();


                bool Found_ILMD01 = false;
                string cmdFound_ILMD01 = @"select FORMAT(d1fxtm,'000000') as d1fxtm, d1idno " +
                                            "from AS400DB01.ILOD0001.ILMD01 WITH (NOLOCK) where d1idno = '" + E_idcard.Text.Trim() + "' and d1srno = '' " +
                                            "and SUBSTRING(FORMAT(d1fxtm,'000000'),1,4) = '" + E_faxtime.Text.Trim().Substring(0, 2) + E_faxtime.Text.Trim().Substring(3, 2) + "' ";
                var resFound_ILMD01 = await dataCenter.GetDataset<DataTable>(cmdFound_ILMD01, CommandType.Text);
                if (resFound_ILMD01.success)
                    DS = resFound_ILMD01.data;

                if (DS != null && DS.Tables.Count > 0)
                {
                    foreach (DataRow dr in DS.Tables[0].Rows)
                    {
                        if (dr["d1idno"].ToString().Trim() != "")
                        {
                            Found_ILMD01 = true;
                        }
                    }
                    DS.Clear();
                }
                dataCenter.CloseConnectSQL();


                cmd.Parameters.Clear();
                string cmdCustomerGeneral;
                if (Found_CSMS00)
                {

                    cmdCustomerGeneral = $@"Update [CustomerDB01].[CustomerInfo].[CustomerGeneral] set
                                  IDCardExpiredDate = CAST('{(int.Parse(E_expire.Text.Replace("/", "").Trim().Substring(4, 4)) - 543).ToString()}-{E_expire.Text.Replace("/", "").Trim().Substring(2, 2)}-{E_expire.Text.Replace("/", "").Trim().Substring(0, 2)}' as DATE),
                                  TitleID = (SELECT CustomerDB01.CustomerInfo.fnGetTitleIDByCode('{D_titlethai.Value.ToString()}') as TitleID),
                                  NameInTHAI = '{E_thainame.Text.Trim()}', 
                                  SurnameInTHAI = '{E_thaisurname.Text.Trim()}',
                                  BirthDate = CAST('{(int.Parse(E_birthdate.Text.Trim().Replace("/", "").Substring(4, 4)) - 543).ToString()}-{E_birthdate.Text.Replace("/", "").Trim().Substring(2, 2)}-{E_birthdate.Text.Replace("/", "").Trim().Substring(0, 2) }' as DATE),
                                  SexID = (SELECT TOP(1) ID FROM GeneralDB01.GeneralInfo.GeneralCenter WHERE [Type] ='SexID' AND Code = '{G_sex.Text.Trim()}'),
                                  UpdateDate = '{(int.Parse(G_date97.Text.Trim().Substring(0, 4)) - 543).ToString()}-{G_date97.Text.Trim().Substring(4, 2)}-{G_date97.Text.Trim().Substring(6, 2)} {m_UpdTime.ToString().PadLeft(6, '0').Substring(0, 2)}:{m_UpdTime.ToString().PadLeft(6, '0').Substring(2, 2)}:{m_UpdTime.ToString().PadLeft(6, '0').Substring(4, 2)}',
                                  UpdateBy = '{m_userInfo.Username}',
                                  Application = 'KEYINSTEP1' where CISNumber = {G_csn.Text.Trim()}";
                }
                else
                {
                    cmdCustomerGeneral = "insert into [CustomerDB01].[CustomerInfo].[CustomerGeneral] " +
                                      "(CISNumber, IDCard, CardTypeID, IDCardExpiredDate, CustomerTypeID, " +
                                      "TitleID, MaritalStatusID, NameInTHAI, SurnameInTHAI, BirthDate, SexID, " +
                                      "UpdateDate, UpdateBy, RecordStatus,Application ) " +
                                      //CISNumber, IDCard
                                      "Values(" + G_csn.Text.Trim() + ", '" + E_idcard.Text.Trim() + "', " +
                                      //CardTypeID
                                      "(SELECT TOP(1) ID FROM GeneralDB01.GeneralInfo.GeneralCenter WITH (NOLOCK) WHERE [Type] = 'CardTypeID' AND Code = '1'), " +
                                      //IDCardExpiredDate
                                      "CAST('" + (int.Parse(E_expire.Text.Trim().Substring(6, 4)) - 543).ToString() + "-" + E_expire.Text.Trim().Substring(3, 2) + "-" + E_expire.Text.Trim().Substring(0, 2) + "' as DATE), " +
                                      //CustomerTypeID
                                      "(SELECT TOP(1) ID FROM GeneralDB01.GeneralInfo.GeneralCenter WITH (NOLOCK) WHERE [Type] = 'CustomerTypeID' AND Code = '1'), " +
                                      //TitleID
                                      "(SELECT TOP(1) ID FROM GeneralDB01.GeneralInfo.GeneralCenter WITH (NOLOCK) WHERE [Type] = 'TitleID' AND Code = '" + D_titlethai.Value.ToString() + "')," +
                                      //MaritalStatusID
                                      "0," +
                                      //NameInTHAI, SurnameInTHAI
                                      "'" + E_thainame.Text.Trim() + "','" + E_thaisurname.Text.Trim() + "'," +
                                      //BirthDate
                                      "CAST('" + (int.Parse(E_birthdate.Text.Trim().Substring(6, 4)) - 543).ToString() + "-" + E_birthdate.Text.Trim().Substring(3, 2) + "-" + E_birthdate.Text.Trim().Substring(0, 2) + "' as DATE), " +
                                      //SexID
                                      "(SELECT TOP(1) ID FROM GeneralDB01.GeneralInfo.GeneralCenter WITH (NOLOCK) WHERE [Type] ='SexID' AND Code = '" + G_sex.Text.Trim() + "'), " +
                                      //UpdateDate
                                      "'" + (int.Parse(G_date97.Text.Trim().Substring(0, 4)) - 543).ToString() + "-" + G_date97.Text.Trim().Substring(4, 2) + "-" + G_date97.Text.Trim().Substring(6, 2) + " " + m_UpdTime.ToString().PadLeft(6, '0').Substring(0, 2) + ":" + m_UpdTime.ToString().PadLeft(6, '0').Substring(2, 2) + ":" + m_UpdTime.ToString().PadLeft(6, '0').Substring(4, 2) + "', " +
                                      //UpdateBy, RecordStatus,Application
                                      "'" + m_userInfo.Username + "',' ', 'KEYINSTEP1')";

                }

                affectedRows = -1;
                try
                {
                    //if (dataCenter.SqlCon.State != ConnectionState.Open)
                    //    dataCenter.SqlCon.Open();
                    //dataCenter.Sqltr = dataCenter.SqlCon.BeginTransaction();
                    var res = await dataCenter.Execute(cmdCustomerGeneral, CommandType.Text, true);
                    affectedRows = res.afrows;

                    if (affectedRows < 0)
                    {
                        Utility.WriteLogString(res.message.ToString(), cmdCustomerGeneral);
                        success = false;
                        L_message.Text = "Error on Insert CSMS00 ";
                        goto commit_rollback;
                    }

                    //BOT Report ================================================
                    //SaveCustomerGeneral_CSMS00();
                }
                catch (Exception ex)
                {
                    Utility.WriteLog(ex);
                    success = false;
                    L_message.Text = "Error on Insert CSMS00 ";
                    goto commit_rollback;
                }


                //Insert csms11 
                string cmdCustomerAddress;
                if (E_mobile_H.Text.Trim() != "")
                {
                    cmd.Parameters.Clear();
                    if (Found_CSMS11)
                    {


                        cmd.Parameters.Clear();
                        cmdCustomerAddress = "update CustomerDB01.CustomerInfo.CustomerAddress set " +
                                          "Mobile = '" + E_mobile_H.Text.Trim() + "', " +
                                          "UpdateDate = '" + (int.Parse(G_date97.Text.Trim().Substring(0, 4)) - 543).ToString() + "-" + G_date97.Text.Trim().Substring(4, 2) + "-" + G_date97.Text.Trim().Substring(6, 2) + " " + m_UpdTime.ToString().PadLeft(6, '0').Substring(0, 2) + ":" + m_UpdTime.ToString().PadLeft(6, '0').Substring(2, 2) + ":" + m_UpdTime.ToString().PadLeft(6, '0').Substring(4, 2) + "', " +
                                          "UpdateBy = '" + m_userInfo.Username + "', " +
                                          "Application = 'KEYINSTEP1' " +
                                          "where CustID = (SELECT TOP(1) ID FROM [CustomerDB01].[CustomerInfo].[CustomerGeneral] WHERE CISNumber = '" + G_csn.Text.Trim() + "')" +
                                          "and CustRefID = 0 and AddressCodeID = (SELECT TOP(1) ID FROM GeneralDB01.GeneralInfo.GeneralCenter WHERE Type = 'AddressCodeID' AND Code = 'H') ";

                    }
                    else
                    {
                        cmdCustomerAddress = "insert into CustomerDB01.CustomerInfo.CustomerAddress " +
                                            "(CustID, CustRefID, AddressCodeID, BuildingTitleID , AmphurID, TambolID, ProvinceID, Mobile, UpdateDate, UpdateBy, Application) " +
                                            "Values(" +
                                            "(SELECT TOP(1) ID FROM [CustomerDB01].[CustomerInfo].[CustomerGeneral] WITH (NOLOCK) WHERE CISNumber = '" + G_csn.Text.Trim() + "')," + " 0," +
                                            "(SELECT TOP(1) ID FROM GeneralDB01.GeneralInfo.GeneralCenter WITH (NOLOCK) WHERE Type = 'AddressCodeID' AND Code = 'H'), " +
                                            "(SELECT TOP(1) ID FROM GeneralDB01.GeneralInfo.GeneralCenter WITH (NOLOCK) WHERE Type = 'OtherID' AND Code = '9999999999'), " +
                                            "(SELECT TOP(1) ID FROM GeneralDB01.GeneralInfo.AddrAumphur WITH (NOLOCK) WHERE Code = '0'), " +
                                            "(SELECT TOP(1) ID FROM GeneralDB01.GeneralInfo.AddrTambol WITH (NOLOCK) WHERE Code = '0'), " +
                                            "(SELECT TOP(1) ID FROM GeneralDB01.GeneralInfo.AddrProvince WITH (NOLOCK) WHERE Code = '0'), '" +
                                            E_mobile_H.Text.Trim() + "', " +
                                            "'" + (int.Parse(G_date97.Text.Trim().Substring(0, 4)) - 543).ToString() + "-" + G_date97.Text.Trim().Substring(4, 2) + "-" + G_date97.Text.Trim().Substring(6, 2) + " " + m_UpdTime.ToString().PadLeft(6, '0').Substring(0, 2) + ":" + m_UpdTime.ToString().PadLeft(6, '0').Substring(2, 2) + ":" + m_UpdTime.ToString().PadLeft(6, '0').Substring(4, 2) + "', " +
                                            "'" + m_userInfo.Username + "', 'KEYINSTEP1')";

                    }
                    affectedRows = -1;
                    try
                    {
                        var res = await dataCenter.Execute(cmdCustomerAddress, CommandType.Text);
                        affectedRows = res.afrows;
                        if (affectedRows < 0)
                        {
                            Utility.WriteLogString(res.message.ToString(), cmdCustomerAddress);
                            success = false;
                            L_message.Text = "Error on Insert CSMS11 ";
                            goto commit_rollback;
                        }
                    }
                    catch (Exception ex)
                    {
                        Utility.WriteLog(ex);
                        success = false;
                        L_message.Text = "Error on Insert CSMS11 ";
                        goto commit_rollback;
                    }

                    CSSR16 callCSSR16 = new CSSR16();
                    try
                    {
                        callCSSR16.checkTelType("C", "M", G_csn.Text.Trim(), "0", "H", "M", E_mobile_H.Text.Trim(), "", ref Error);

                    }
                    catch (Exception)
                    {
                        success = false;
                        L_message.Text = "Error on save InsertMobile(Home)";
                        throw;
                    }


                    //// Check  save InsertMobile(Home)
                    //try
                    //{
                    //bool call_CSSR16 = iLDataSubroutine.CALL_CSSR16("C", "M", G_csn.Text.Trim(), "0", "H", "M", E_mobile_H.Text.Trim(), "",
                    //                                      ref Error, m_userInfo.BizInit, m_userInfo.BranchNo);
                    //    call_CSSR16 = busobj.CALL_CSSR16("C", "M", G_csn.Text.Trim(), "0", "H", "M", E_mobile_H.Text.Trim(), "",
                    //                                          ref Error, m_userInfo.BizInit, m_userInfo.BranchNo);
                    //    //InsertTel(E_mobile_H.Text.Trim(), "H", "M", "", "", "0", 1, busobj);
                    //}
                    //catch
                    //{
                    //    success = false;
                    //    L_message.Text = "Error on save InsertMobile(Home)";
                    //    goto commit_rollback;
                    //}
                }

                //Insert csms13
                string subapply = "";
                string cmdCSMS13;
                if (D_subchannel.Text.Trim() != "")
                {
                    subapply = D_subchannel.Value.ToString().Trim();
                }
                cmd.Parameters.Clear();
                cmdCSMS13 = "insert into AS400DB01.CSOD0001.CSMS13 " +
                            "(m13app, m13csn, m13brn, m13apn, m13apt, m13apv, m13cha, m13sch, m13sex, m13mtl, m13bdt, m13upg, m13udt, m13utm, m13usr, m13wks) " +
                            "Values('IL', " + G_csn.Text.Trim() + ", " + m_userInfo.BranchApp.ToString() + ", " + G_appno.Text.Trim() + ", '" + D_applytype.Value.ToString().Trim() + "', " +
                            "'" + D_applyvia.Value.ToString().Trim() + "', '" + D_applychannel.Value.ToString().Trim() + "', '" + subapply + "'," +
                            "'" + G_sex.Text.Trim() + "', '" + E_mobile_H.Text.Trim() + "', " +
                            "" + E_birthdate.Text.Trim().Substring(6, 4) + E_birthdate.Text.Trim().Substring(3, 2) + E_birthdate.Text.Trim().Substring(0, 2) + ", " +
                            "'KEYINSTEP1', " + G_date97.Text.Trim() + ", " + m_UpdTime + ", '" + m_userInfo.Username + "', '" + m_userInfo.LocalClient + "') ";

                affectedRows = -1;
                try
                {
                    var res = await dataCenter.Execute(cmdCSMS13, CommandType.Text);
                    affectedRows = res.afrows;
                    if (affectedRows < 0)
                    {
                        Utility.WriteLogString(res.message.ToString(), cmdCSMS13);
                        success = false;
                        L_message.Text = "Error on Insert CSMS13 ";
                        goto commit_rollback;
                    }
                }
                catch (Exception ex)
                {
                    Utility.WriteLog(ex);
                    success = false;
                    L_message.Text = "Error on Insert CSMS13 ";
                    goto commit_rollback;
                }


                //Insert ilms01
                string applychannel = Convert.ToInt16(D_applychannel.Value.ToString().Trim()).ToString();
                cmd.Parameters.Clear();
                string cmdILMS01;
                if (G_aprj.Text.Trim() == "MI")
                {
                    cmdILMS01 = "Insert into AS400DB01.ILOD0001.ilms01 " +
                      "(p1brn, p1apno, p1ltyp, p1appt, p1apvs, p1apdt, p1aprj, p1csno, " +
                      "p1loca, p1resn, p1kusr, p1kdte, p1ktim, p1stdt, p1sttm, p1fill, " +
                      "p1term, p1vdid, p1camp, p1item, " +
                      "p1updt, p1uptm, p1upus, p1prog, p1wsid, p1rsts) " +
                      "Values(" + m_userInfo.BranchApp.ToString() + ", " + G_appno.Text.Trim() + ", '02', '01', '" + applychannel.ToString().Trim() + "', " +
                      "" + E_appdate.Text.Trim().Substring(6, 4) + E_appdate.Text.Trim().Substring(3, 2) + E_appdate.Text.Trim().Substring(0, 2) + ", " +
                      "'PD', " + G_csn.Text.Trim() + ", '" + G_loca.Text.Trim() + "', 'PD11', " +
                      "'" + m_userInfo.Username + "', " + G_date97.Text.Trim() + ", " + m_UpdTime + ", " + G_date97.Text.Trim() + ", " + m_UpdTime + ", " +
                      "'                        1', " +
                      "" + D_totalterm.Value.ToString() + ", " + D_vendor.Value.ToString() + ", " + L_camp.Text.Trim() + ", " + D_product.Value.ToString() + ", " +
                      "" + G_date97.Text.Trim() + ", " + m_UpdTime + ", '" + m_userInfo.Username + "', 'KEYINSTEP1', '" + m_userInfo.LocalClient + "', '" + G_rsts.Text.Trim() + "') ";

                }
                else //Auto Reject
                {
                    cmdILMS01 = "Insert into AS400DB01.ILOD0001.ILMS01 " +
                      "(p1brn, p1apno, p1ltyp, p1appt, p1apvs, p1apdt, p1aprj, p1csno, " +
                      "p1loca, p1resn, p1kusr, p1kdte, p1ktim, p1stdt, p1sttm, p1fill, p1crcd, p1avdt, p1avtm, " +
                      "p1term, p1vdid, p1camp, p1item, " +
                      "p1updt, p1uptm, p1upus, p1prog, p1wsid, p1rsts) " +
                      "Values(" + m_userInfo.BranchApp.ToString() + ", " + G_appno.Text.Trim() + ", '02', '01', '" + applychannel.ToString().Trim() + "', " +
                      "" + E_appdate.Text.Trim().Substring(6, 4) + E_appdate.Text.Trim().Substring(3, 2) + E_appdate.Text.Trim().Substring(0, 2) + ", " +
                      "'" + G_aprj.Text.Trim() + "', " + G_csn.Text.Trim() + ", '" + G_loca.Text.Trim() + "', '" + G_reason.Text.Trim() + "', " +
                      "'" + m_userInfo.Username + "', " + G_date97.Text.Trim() + ", " + m_UpdTime + ", " + G_date97.Text.Trim() + ", " + m_UpdTime + ", " +
                      "'                        1', " +
                      "'" + m_userInfo.Username + "', " + G_date97.Text.Trim() + ", " + m_UpdTime + ", " +
                      "" + D_totalterm.Value.ToString() + ", " + D_vendor.Value.ToString() + ", " + L_camp.Text.Trim() + ", " + D_product.Value.ToString() + ", " +
                      "" + G_date97.Text.Trim() + ", " + m_UpdTime + ", '" + m_userInfo.Username + "', 'KEYINSTEP1', '" + m_userInfo.LocalClient + "', '" + G_rsts.Text.Trim() + "') ";

                }
                affectedRows = -1;
                try
                {
                    var res = await dataCenter.Execute(cmdILMS01, CommandType.Text);
                    affectedRows = res.afrows;
                    if (affectedRows < 0)
                    {
                        Utility.WriteLogString(res.message.ToString(), cmdILMS01);
                        success = false;
                        L_message.Text = "Error on Insert ILMS01 ";
                        goto commit_rollback;
                    }
                }
                catch (Exception ex)
                {
                    Utility.WriteLog(ex);
                    success = false;
                    L_message.Text = "Error on Insert ILMS01 ";
                    goto commit_rollback;
                }


                //Insert ILMD01
                string Fax_Completed = "N";
                if (G_aprj.Text.Trim() == "RJ")
                {
                    Fax_Completed = "Y";
                }

                string name_fax = E_thainame.Text.Trim() + ' ' + E_thaisurname.Text.Trim();
                if (name_fax.Length > 80)
                {
                    name_fax = name_fax.Substring(0, 80);
                }
                else
                {
                    name_fax = name_fax.Substring(0, name_fax.Length);
                }
                string cmdILMD01;
                if (Found_ILMD01)
                {
                    cmdILMD01 = "update AS400DB01.ILOD0001.ilmd01 set d1srno = '" + G_appno.Text.Trim().PadLeft(11, '0') + "', d1dccm = '" + Fax_Completed.ToString() + "', " +
                                      "d1vnid = " + D_vendor.Value.ToString() + " " +
                                      "where d1idno = '" + E_idcard.Text.Trim() + "' and d1srno = '' and " +
                                      "digits(d1fxtm) = '" + E_faxtime.Text.Trim().Substring(0, 2) + E_faxtime.Text.Trim().Substring(3, 2) + "00 '";

                }
                else
                {
                    cmdILMD01 = "Insert into AS400DB01.ILOD0001.ilmd01 (D1APDT,D1SRNO,D1IDNO,D1ABRN,D1FXTM,D1DCCM,D1TNAM,D1VNID, " +
                                      "D1UPDT,D1UPTM,D1UPUS,D1PROG,D1WSID) " +
                                      "values (" + E_appdate.Text.Trim().Substring(6, 4) + E_appdate.Text.Trim().Substring(3, 2) + E_appdate.Text.Trim().Substring(0, 2) + ", " +
                                      "'" + G_appno.Text.Trim().PadLeft(11, '0') + "','" + E_idcard.Text.Trim() + "', " + m_userInfo.BranchApp.ToString() + "," +
                                      "'" + E_faxtime.Text.Trim().Substring(0, 2) + E_faxtime.Text.Trim().Substring(3, 2) + "00', " +
                                      "'" + Fax_Completed + "','" + name_fax.ToString().Trim() + "'," + D_vendor.Value.ToString() + ", " +
                                      "" + G_date97.Text.Trim() + ", " + m_UpdTime + ", '" + m_userInfo.Username + "', 'KEYINSTEP1', '" + m_userInfo.LocalClient + "') ";

                }
                affectedRows = -1;
                try
                {
                    var res = await dataCenter.Execute(cmdILMD01, CommandType.Text);
                    affectedRows = res.afrows;
                    if (affectedRows < 0)
                    {
                        Utility.WriteLogString(res.message.ToString(), cmdILMD01);
                        success = false;
                        L_message.Text = "Error on Insert ILMD01 ";
                        goto commit_rollback;
                    }
                }
                catch (Exception ex)
                {
                    Utility.WriteLog(ex);
                    success = false;
                    L_message.Text = "Error on Insert ILMD01 ";
                    goto commit_rollback;
                }


                if (G_aprj.Text.Trim() == "RJ")
                {
                    cmd.Parameters.Clear();
                    Connect_NoteAPI noteAPI = new Connect_NoteAPI();

                    affectedRows = -1;
                    try
                    {
                        var resNote = await noteAPI.AddNote(G_csn.Text.Trim(), "0", "ADD", G_reason.Text.Trim(), NoteDesc_ILMS38.ToString().Trim(), G_date97.Text.Trim(), m_UpdTime.ToString().PadLeft(6, '0').Trim());
                        affectedRows = Convert.ToInt32(resNote.success);
                        if (affectedRows < 0)
                        {
                            success = false;
                            L_message.Text = "Error on Insert AddNote " + resNote.message;
                            goto commit_rollback;
                        }
                    }
                    catch (Exception ex)
                    {
                        Utility.WriteLog(ex);
                        success = false;
                        L_message.Text = "Error on Insert AddNote ";
                        goto commit_rollback;
                    }

                    ////Not migrate to JAPI
                    if (E_mobile_H.Text.Trim().Length == 10)
                    {
                        string poerrc = "";
                        string poerrm = "";
                        //bool sms = true;
                        ILSRSMS iLSRSMS = new ILSRSMS();
                        bool sms = iLSRSMS.Call_ILSRSMS(dataCenter, "C", "IL", m_userInfo.BranchApp.ToString().PadLeft(3, '0'),
                                                              G_appno.Text.Trim(), E_mobile_H.Text.Trim(), ref poerrc, ref poerrm);
                        //sms = busobj.Call_ILSRSMS("C", "IL", m_userInfo.BranchApp.ToString().PadLeft(3, '0'),
                        //                              G_appno.Text.Trim(), E_mobile_H.Text.Trim(), ref poerrc, ref poerrm
                        //                              , m_userInfo.BizInit, m_userInfo.BranchNo);
                        //ilObj.CloseConnectioDAL();
                        if (!sms || poerrc == "Y")
                        {
                            success = false;
                            L_message.Text = "Error send SMS";
                            goto commit_rollback;
                        }
                    }
                }


            commit_rollback:
                if (success)
                {
                    dataCenter.CommitMssql();
                    dataCenter.CloseConnectSQL();
                }
                else
                {
                    G_appno.Text = "";
                    dataCenter.RollbackMssql();
                    dataCenter.CloseConnectSQL();
                    return;
                }
                //Auto note กรณีมีการเปลี่ยนชื่อ-นามสกุล
                string note_chg_name = "";
                if ((G_Mem_Name_T.Text != "") & (G_Mem_Surname_T.Text != ""))
                {
                    if ((E_thainame.Text.Trim() != G_Mem_Name_T.Text.Trim()) || (E_thaisurname.Text.Trim() != G_Mem_Surname_T.Text.Trim()))
                    {
                        if ((E_thainame.Text.Trim() != G_Mem_Name_T.Text.Trim()) & (E_thaisurname.Text.Trim() != G_Mem_Surname_T.Text.Trim()))
                        {
                            note_chg_name = "Change Name : from " + G_Mem_Name_T.Text.Trim() + " to " + E_thainame.Text.Trim() + " / Surname : from " + G_Mem_Surname_T.Text.Trim() + " to " + E_thaisurname.Text.Trim();
                        }
                        if ((E_thainame.Text.Trim() != G_Mem_Name_T.Text.Trim()) & (E_thaisurname.Text.Trim() == G_Mem_Surname_T.Text.Trim()))
                        {
                            note_chg_name = "Change Name : from " + G_Mem_Name_T.Text.Trim() + " to " + E_thainame.Text.Trim();
                        }
                        if ((E_thainame.Text.Trim() == G_Mem_Name_T.Text.Trim()) & (E_thaisurname.Text.Trim() != G_Mem_Surname_T.Text.Trim()))
                        {
                            note_chg_name = "Change Surname : from " + G_Mem_Surname_T.Text.Trim() + " to " + E_thaisurname.Text.Trim();
                        }
                    }
                    if (note_chg_name.ToString().Trim() != "")
                    {
                        bool AddNote = false;
                        string note1 = "", note2 = "", ErrMsgNote = "";
                        if (note_chg_name.ToString().Trim().Length <= 100)
                        {
                            note1 = note_chg_name.ToString().Substring(0, note_chg_name.ToString().Trim().Length);
                        }
                        else
                        {
                            note1 = note_chg_name.ToString().Trim().Substring(0, 100);
                        }
                        if (note_chg_name.ToString().Trim().Length > 100)
                        {
                            note2 = note_chg_name.ToString().Trim().Substring(100, note_chg_name.ToString().Trim().Length - 100);
                        }
                        Connect_NoteAPI noteAPI = new Connect_NoteAPI();
                        //AddNote = iLDataSubroutine.CALL_CSSRW11("CS", E_idcard.Text.Trim(), "ADD", "NTE",
                        //                      note1, note2, ref ErrMsgNote, m_userInfo.BizInit, m_userInfo.BranchNo);
                        var resNote = noteAPI.AddNote(G_csn.Text.Trim(), "0", "ADD", "NTE", note1 + note2, G_date97.Text.Trim(), m_UpdTime.ToString().PadLeft(6, '0').Trim()).Result;

                        if (!resNote.success || ErrMsgNote.Trim() != "")
                        {
                            L_message.Text = "Cannot Save note : " + ErrMsgNote.ToString().Trim();
                            return;
                        }
                    }
                }

                dataCenter.CloseConnectSQL();

                G_appno_show.Text = "Application No. " + G_appno.Text.Trim();
                if (G_aprj.Text.Trim() == "RJ") //Auto Reject
                {
                    //G_appno_show.Text = "";
                    L_resultbureau.Text = "";
                    L_resulcrewview.Text = "";
                    L_confirm.Text = "Auto Reject : " + G_reason.Text + "-" + NoteDesc_ILMS38.ToString();
                    B_confirm_show.Text = "OK";
                    B_cancelconfirm.Enabled = false;
                    dataCenter.CloseConnectSQL();

                    return;
                }
                else
                {
                    P_confirmHead.ClientVisible = true;
                    B_confirm_show.Text = "Confirm";
                    B_cancelconfirm.Enabled = true;
                    L_confirm.Text = "Have Consent & Check CREDIT BUREAU?";
                    dataCenter.CloseConnectSQL();
                    return;
                }
            }//End if (L_confirm.Text.Trim() == "Do you want to Save KEY-IN STEP1?")

            if (L_confirm.Text.Trim() == "Have Consent & Check CREDIT BUREAU?")
            {
                string NoteDesc_ILMS38 = "";
                if ((G_aprj.Text.Trim() == "MI") || (G_aprj.Text.Trim() == "PD"))
                {
                    if (G_AMLO.Text.Trim() == "Y")
                    {
                        G_aprj.Text = "RJ";
                        G_loca.Text = "210";
                        G_reason.Text = "BL4";
                    }
                    if (G_RFCM.Text.Trim() == "Y")
                    {
                        G_aprj.Text = "RJ";
                        G_loca.Text = "210";
                        G_reason.Text = "IL9";
                    }

                    if ((G_aprj.Text.Trim() == "MI") || (G_aprj.Text.Trim() == "PD"))
                    {
                        //Check Credit Bureau
                        Error = "";
                        string ErrorCode = "", G_bureau_prm = "", G_crreview_prm = "";

                        var resBureau = await ncbAPI.CheckNCBGateway("IL", m_userInfo.BranchApp.ToString().Trim(), G_appno.Text.Trim(), E_idcard.Text.Trim(), G_csn.Text.Trim(),
                                                              E_thainame.Text.Trim() + " " + E_thaisurname.Text.Trim(),
                                                              E_birthdate.Text.Trim().Substring(6, 4) + E_birthdate.Text.Trim().Substring(3, 2) + E_birthdate.Text.Trim().Substring(0, 2), "", m_userInfo.Username.Trim());

                        L_resultbureau.Text = "";
                        L_resulcrewview.Text = "";
                        G_CRMD.Text = "";
                        G_CRRW.Text = "";
                        G_bureau.Text = G_bureau_prm.ToString().Trim();
                        G_CRRW.Text = G_crreview_prm.ToString().Trim();
                        G_bureau.Text = "";
                        G_CRRW.Text = "";
                        if (resBureau.success)
                        {
                            var jsonData = JsonConvert.SerializeObject(resBureau.data);
                            var resData = (JObject)JsonConvert.DeserializeObject(jsonData, typeof(JObject));
                            G_bureau.Text = resData["resultNCB"].ToString().Trim();
                            G_CRRW.Text = resData["resultNCBCreditReview"].ToString().Trim();
                        }
                        if (G_bureau.Text.Trim() == "")  // เพิ่ม Req:61756 Resend NCB  09/06/2558 
                        {
                            L_resultbureau.Text = "Result bureau Error, Please try again";


                            return;
                        }


                        if ((G_bureau.Text.Trim() == "N") || (G_bureau.Text.Trim() == "P") ||
                            (G_bureau.Text.Trim() == "C") || (G_bureau.Text.Trim() == "D") ||
                            (G_bureau.Text.Trim() == "T")
                            )
                        {
                            G_aprj.Text = "MI";
                            G_loca.Text = "150";
                            G_reason.Text = "";
                        }
                        if ((G_bureau.Text.Trim() == "B") || (G_bureau.Text.Trim() == "R") ||
                            (G_bureau.Text.Trim() == "O") || (G_bureau.Text.Trim() == "S"))
                        {
                            G_aprj.Text = "RJ";
                            G_loca.Text = "210";
                            G_reason.Text = "IL3";
                            if (G_bureau.Text.Trim() == "B")
                            {
                                G_rsts.Text = "B";
                                G_reason.Text = "BL3";
                            }
                            if (G_bureau.Text.Trim() == "S")
                            {
                                G_reason.Text = "SL24";
                            }
                        }
                        if (G_bureau.Text.Trim() == "L")
                        {
                            G_aprj.Text = "RJ";
                            G_loca.Text = "210";
                            G_reason.Text = "IL9";
                        }
                        var resGNTB101 = await dataCenter.GetDataset<DataTable>("select G101CD, G101ED from AS400DB01.GNOD0000.gntb101 WITH (NOLOCK) where g101cd = '" + G_bureau.Text.Trim() + "' ", CommandType.Text);
                        if (resGNTB101.success)
                            DS = resGNTB101.data;
                        if (DS.Tables != null && DS.Tables.Count > 0)
                        {
                            foreach (DataRow dr in DS.Tables?[0].Rows)
                            {
                                L_resultbureau.Text = "Result from Credit Bureau = " + G_reason.Text.Trim() + "-" + dr["G101ED"].ToString().Trim();
                            }
                            DS.Clear();
                        }
                        // Pass Bureau >> check Old cust & credit Review
                        if (G_aprj.Text != "RJ")
                        {
                            string WPHSTS = "", WPMSG = "", WPERR = "";
                            bool res_cs = iLDataSubroutine.Call_GNSRCS(E_idcard.Text.Trim(), "IL", m_userInfo.BranchApp.ToString(), "1", m_userInfo.BizInit.ToString(), m_userInfo.BranchNo, ref WPHSTS, ref WPERR, ref WPMSG);

                            if (WPHSTS == "N")
                            {
                                G_CRRW.Text = "";
                                L_resulcrewview.Text = "";
                            }
                            else
                            {
                                // Pact 20170714 check credit review
                                string outSTS = "", outMSG = "", outFLG = "";
                                bool CALL_CSSR36 = iLDataSubroutine.CALL_CSSR36(G_csn.Text.Trim(), ref outSTS, ref outMSG, ref outFLG, m_userInfo.BizInit.ToString(), m_userInfo.BranchNo.ToString());

                                if (outSTS != "Y" && outFLG == "Y")
                                {
                                    G_CRRW.Text = "";
                                    L_resulcrewview.Text = "";
                                }
                                if (G_CRRW.Text == "N")
                                {
                                    G_aprj.Text = "RJ";
                                    G_loca.Text = "210";
                                    G_reason.Text = "CR01";
                                }
                            }

                            if (G_CRRW.Text == "E")
                            {
                                L_resulcrewview.Text = "Credit Review : Not Found";
                            }
                            else if (G_CRRW.Text == "Y")
                            {
                                L_resulcrewview.Text = "Credit Review : Pass";
                            }
                            else if (G_CRRW.Text == "N")
                            {
                                L_resulcrewview.Text = "Credit Review : Not Pass";
                            }
                            else
                            {
                                G_CRRW.Text = "";
                                L_resulcrewview.Text = "";
                            }
                        }
                        var resGNTB25 = await dataCenter.GetDataset<DataTable>("select g25des from AS400DB01.GNOD0000.gntb25 WITH (NOLOCK) where g25rcd = '" + G_reason.Text.Trim() + "' ", CommandType.Text);
                        if (resGNTB25.success)
                            DS = resGNTB25.data;
                        if (DS != null && DS.Tables.Count > 0)
                        {
                            foreach (DataRow dr in DS.Tables[0]?.Rows)
                            {
                                NoteDesc_ILMS38 = dr["g25des"].ToString().Trim();
                            }
                            DS.Clear();
                        }
                        //G_CRMD.Text = "Y";
                        //G_crreview_prm = "Y";

                    }
                    dataCenter.CloseConnectSQL();


                    if (G_bureau.Text.Trim() == "") //ใส่เพื่อให้ตำแหน่งใน P1FILL ไม่ร่นลงมา
                    {
                        G_bureau.Text = " ";
                    }
                    G_REJECT.Text = "";// Pact 20170717 message reject                 
                                       //G_aprj.Text = "RJ"
                    if (G_aprj.Text == "RJ")  ////Auto Reject Bureau
                    {
                        string cmdILMS01;
                        bool success = true;
                        int affectedRows = 0;



                        cmd.Parameters.Clear();
                        cmdILMS01 = "Update AS400DB01.ILOD0001.ILMS01 set " +
                                          "p1aprj = '" + G_aprj.Text.Trim() + "', " +
                                          "p1loca = '" + G_loca.Text.Trim() + "', " +
                                          "p1fill = '                    " + G_bureau.Text.Trim() + "   1', " +
                                          "p1resn = '" + G_reason.Text + "', " +
                                          "p1crcd = '" + m_userInfo.Username + "', " +
                                          "p1avdt = " + G_date97.Text.Trim() + ", " +
                                          "p1avtm = " + m_UpdTime + ", " +
                                          "p1updt = " + G_date97.Text.Trim() + ", " +
                                          "p1uptm = " + m_UpdTime + ", " +
                                          "p1upus = '" + m_userInfo.Username.ToString() + "', " +
                                          "p1prog = 'KEYINSTEP1', " +
                                          "p1rsts = '" + G_rsts.Text.Trim() + "', " +
                                          "p1wsid = '" + m_userInfo.LocalClient + "' " +
                                          "where p1brn = " + m_userInfo.BranchApp.ToString() + " and p1apno = " + G_appno.Text.Trim() + " ";

                        affectedRows = -1;
                        try
                        {
                            //if (dataCenter.SqlCon.State != ConnectionState.Open)
                            //    dataCenter.SqlCon.Open();
                            //dataCenter.Sqltr = dataCenter.SqlCon.BeginTransaction();
                            var res = await dataCenter.Execute(cmdILMS01, CommandType.Text, true);
                            affectedRows = res.afrows;
                            if (affectedRows < 0)
                            {
                                Utility.WriteLogString(res.message.ToString(), cmdILMS01);
                                success = false;
                                L_message.Text = "Error on Update Bureau ILMS01 ";
                                goto commit_rollback;
                            }
                        }
                        catch (Exception ex)
                        {
                            Utility.WriteLog(ex);
                            success = false;
                            L_message.Text = "Error on Update Bureau ILMS01 ";
                            goto commit_rollback;
                        }


                        //if ((G_aprj.Text.Trim() == "MI") || (G_aprj.Text.Trim() == "PD"))
                        if (G_aprj.Text.Trim() == "RJ")
                        {
                            cmd.Parameters.Clear();
                            Connect_NoteAPI noteAPI = new Connect_NoteAPI();
                            affectedRows = -1;
                            try
                            {
                                var resNote = await noteAPI.AddNote(G_csn.Text.Trim(), "0", "ADD", G_reason.Text.Trim(), NoteDesc_ILMS38.ToString().Trim(), G_date97.Text.Trim(), m_UpdTime.ToString().PadLeft(6, '0').Trim());
                                affectedRows = Convert.ToInt32(resNote.success);
                                if (affectedRows < 0)
                                {
                                    success = false;
                                    L_message.Text = "Error on Insert ILMS38 ";
                                    goto commit_rollback;
                                }
                            }
                            catch (Exception ex)
                            {
                                Utility.WriteLog(ex);
                                success = false;
                                L_message.Text = "Error on Insert AddNote ";
                                goto commit_rollback;
                            }


                            //*** update document completed when auto reject  10/02/2558  req no. ***//
                            cmd.Parameters.Clear();
                            string cmdILMD01 = "update AS400DB01.ILOD0001.ilmd01 set d1dccm = 'Y' " +
                                              "where d1idno = '" + E_idcard.Text.Trim() + "' and d1srno = '" + G_appno.Text.Trim().PadLeft(11, '0') + "' ";

                            affectedRows = -1;
                            try
                            {
                                var res = await dataCenter.Execute(cmdILMD01, CommandType.Text);
                                affectedRows = res.afrows;
                                if (affectedRows < 0)
                                {
                                    Utility.WriteLogString(res.message.ToString(), cmdILMD01);
                                    success = false;
                                    L_message.Text = "Error on Insert ILMD01 ";
                                    goto commit_rollback;
                                }
                            }
                            catch (Exception ex)
                            {
                                Utility.WriteLog(ex);
                                success = false;
                                L_message.Text = "Error on Insert ILMD01 ";
                                goto commit_rollback;
                            }

                        }

                    commit_rollback:
                        if (success)
                        {
                            dataCenter.CommitMssql();
                            dataCenter.CloseConnectSQL();
                            L_message.Text = "";
                        }
                        else
                        {
                            dataCenter.RollbackMssql();
                            dataCenter.CloseConnectSQL();
                            return;
                        }

                        if (G_aprj.Text.Trim() == "RJ")
                        {
                            if (G_bureau.Text.Trim() == "B")
                            {
                                string Error_GNSRBLC = "", ErrorMsg_GNSRBLC = "";
                                bool call_GNSRBLC = iLDataSubroutine.Call_GNSRBLC(E_idcard.Text.Trim(), "0", "IL", "005", "15",
                                                                        ref Error_GNSRBLC, ref ErrorMsg_GNSRBLC, m_userInfo.BizInit, m_userInfo.BranchNo);

                                if (ErrorMsg_GNSRBLC.ToString().Trim() != "")
                                {
                                    success = false;
                                    L_message.Text = "Call GNSRBLC Error";
                                    return;
                                    //goto commit_rollback;
                                }
                            }
                        }
                        //G_appno_show.Text = "";
                        L_confirm.Text = "Credit Model Complete ?";// Pact 20170717
                        B_confirm_show.Text = "YES";
                        B_cancelconfirm.Text = "NO";
                        if (G_reason.Text != "CR01")
                        {
                            G_REJECT.Text = "Auto Reject Bureau : " + NoteDesc_ILMS38; //L_resultbureau.Text;
                        }
                        else
                        {
                            G_REJECT.Text = "Auto Reject Credit Review : " + NoteDesc_ILMS38;
                        }

                        //B_confirm_show.Text = "OK";
                        //B_cancelconfirm.Enabled = false;


                        if (G_bureau.Text.Trim() == "B" || G_bureau.Text.Trim() == "R" || G_bureau.Text.Trim() == "O")
                        {
                            string idLetter = E_idcard.Text.Trim();
                            string nameLetter = E_thainame.Text.Trim() + " " + E_thaisurname.Text.Trim();
                            string URL_setting = WebConfigurationManager.AppSettings["Link_ChangeCust"].ToString() + "?acn=" + m_userInfo.AccessKey + "&param5=" + idLetter + "&param4=&param3=" + G_appno.Text.Trim().PadLeft(11, '0') + "&param6=T&v=keyAddressforrejectletter" + "&param2=" + m_userInfo.BranchApp.ToString() + "&param1=IL&UserName=" + m_userInfo.Username + "&Password=" + HttpUtility.UrlEncode(Utility.EncryptPassWord(m_userInfo.Password));
                            string ScriptNCB = "window.open('" + URL_setting + "','Address_Reject','width=1200,height=550,left=45,top=0,scrollbars=yes,resizable=yes')";
                            ScriptManager.RegisterStartupScript(this, GetType(), "script_NCB", ScriptNCB, true);
                        }
                        return;
                    }
                    else
                    {
                        bool success = true;
                        int affectedRows = 0;
                        cmd.Parameters.Clear();
                        string cmdILMS01 = "Update AS400DB01.ILOD0001.ILMS01 set " +
                                          "p1aprj = 'PD', " +
                                          "p1loca = '" + G_loca.Text.Trim() + "', " +
                                          "p1fill = '                    " + G_bureau.Text.Trim() + "   1', " +
                                          "p1resn = 'PD08', " +
                                          "p1updt = " + G_date97.Text.Trim() + ", " +
                                          "p1uptm = " + m_UpdTime + ", " +
                                          "p1upus = '" + m_userInfo.Username.ToString() + "', " +
                                          "p1prog = 'KEYINSTEP1', " +
                                          "p1wsid = '" + m_userInfo.LocalClient + "' " +
                                          "where p1brn = " + m_userInfo.BranchApp.ToString() + " and p1apno = " + G_appno.Text.Trim() + " ";

                        affectedRows = -1;
                        try
                        {
                            //if (dataCenter.SqlCon.State != ConnectionState.Open)
                            //    dataCenter.SqlCon.Open();
                            //dataCenter.Sqltr = dataCenter.SqlCon.BeginTransaction();
                            var res = await dataCenter.Execute(cmdILMS01, CommandType.Text, true);
                            affectedRows = res.afrows;
                            if (affectedRows < 0)
                            {
                                Utility.WriteLogString(res.message.ToString(), cmdILMS01);
                                success = false;
                                L_message.Text = "Error on Update Bureau ILMS01 ";
                                goto commit_rollback;
                            }
                        }
                        catch (Exception ex)
                        {
                            Utility.WriteLog(ex);
                            success = false;
                            L_message.Text = "Error on Update Bureau ILMS01 ";
                            goto commit_rollback;
                        }


                    commit_rollback:
                        if (success)
                        {
                            dataCenter.CommitMssql();
                            dataCenter.CloseConnectSQL();


                            L_confirm.Text = "Credit Model Complete ?";// Pact 20170717
                            B_confirm_show.Text = "YES";
                            B_cancelconfirm.Text = "NO";
                            return;
                        }
                        else
                        {
                            dataCenter.RollbackMssql();
                            dataCenter.CloseConnectSQL();
                            return;
                        }
                    }
                }
                L_confirm.Text = "Credit Model Complete ?";// Pact 20170717
                B_confirm_show.Text = "YES";
                B_cancelconfirm.Text = "NO";
                //
                return;
            } //if (L_confirm.Text.Trim() == "Have Consent & Check CREDIT BUREAU?")

            //Start Pact 20170717 Begin Send Document Completed
            if (L_confirm.Text.Trim() == "Credit Model Complete ?")
            {
                B_confirm_show.Text = "Confirm";
                B_cancelconfirm.Text = "Cancel";
                //Start Pact 20170717 Update CSMS13   
                G_CRMD.Text = "Y";
                int affectedRows;
                string cmdCSMS13;
                cmd.Parameters.Clear();
                if (G_CRRW.Text == "")
                {    // Up Credit Model Only
                    cmdCSMS13 = "Update AS400DB01.CSOD0001.CSMS13 set " +
                                "M13FIL = SUBSTRING(M13FIL,1,28) + '" + G_CRMD.Text.Trim() + "' + SUBSTRING(M13FIL, 30, LEN(M13FIL)) " +
                                "where m13app = 'IL'" + " and m13csn = '" + G_csn.Text.Trim() + "' and m13brn = '" + m_userInfo.BranchApp.ToString() + "' and m13apn = '" + G_appno.Text.Trim() + "' ";

                }
                else
                {   // Up Credit Reveiew and Credit Model
                    cmdCSMS13 = "Update AS400DB01.CSOD0001.CSMS13 set " +
                                    "M13FIL = SUBSTRING(M13FIL,1,27) + '" + G_CRRW.Text.Trim() + G_CRMD.Text.Trim() + "' + SUBSTRING(M13FIL, 30, LEN(M13FIL)) " +
                                    "where m13app = 'IL'" + " and m13csn = '" + G_csn.Text.Trim() + "' and m13brn = '" + m_userInfo.BranchApp.ToString() + "' and m13apn = '" + G_appno.Text.Trim() + "' ";

                }

                affectedRows = -1;
                try
                {
                    //if (dataCenter.SqlCon.State != ConnectionState.Open)
                    //    dataCenter.SqlCon.Open();
                    //dataCenter.Sqltr = dataCenter.SqlCon.BeginTransaction();
                    var res = await dataCenter.Execute(cmdCSMS13, CommandType.Text, true);
                    affectedRows = res.afrows;
                    if (affectedRows < 0)
                    {
                        Utility.WriteLogString(res.message.ToString(), cmdCSMS13);
                        L_message.Text = "Error on Update CSMS13 ";
                        dataCenter.RollbackMssql();
                        dataCenter.CloseConnectSQL();
                        return;
                    }
                }
                catch (Exception ex)
                {
                    Utility.WriteLog(ex);
                    L_message.Text = "Error on Update CSMS13 ";
                    dataCenter.RollbackMssql();
                    dataCenter.CloseConnectSQL();
                    return;
                }

                dataCenter.CommitMssql();
                dataCenter.CloseConnectSQL();


                if (G_REJECT.Text != "")  ////Auto Reject Bureau Pact 20170717
                {
                    L_confirm.Text = G_REJECT.Text;// Pact 20170717 message reject                 
                    B_confirm_show.Text = "OK";
                    B_cancelconfirm.Enabled = false;
                    G_aprj.Text = "";
                    G_REJECT.Text = "";
                    L_resultbureau.Text = "";
                    L_resulcrewview.Text = "";
                }
                else
                {
                    L_confirm.Text = "Send Document Completed ?";
                    L_resultbureau.Text = "";
                    L_resulcrewview.Text = "";

                }
                return;
            }
            //End Pact 20170717 Begin Send Document Completed
            if (L_confirm.Text.Trim() == "Send Document Completed ?")
            {
                bool success = true;
                int affectedRows = 0;


                cmd.Parameters.Clear();
                string cmdILMS01 = "Update AS400DB01.ILOD0001.ILMS01 set " +
                                    "p1aprj = 'PD', " +
                                    "p1loca = '" + G_loca.Text.Trim() + "', " +
                                    "p1fill = SUBSTRING(p1fill,1,24)+'1', " +
                                    "p1resn = 'PD19', " +
                                    "p1updt = " + G_date97.Text.Trim() + ", " +
                                    "p1uptm = " + m_UpdTime + ", " +
                                    "p1upus = '" + m_userInfo.Username.ToString() + "', " +
                                    "p1prog = 'KEYINSTEP1', " +
                                    "p1wsid = '" + m_userInfo.LocalClient + "' " +
                                    "where p1brn = " + m_userInfo.BranchApp.ToString() + " and p1apno = " + G_appno.Text.Trim() + " ";

                affectedRows = -1;
                try
                {
                    //if (dataCenter.SqlCon.State != ConnectionState.Open)
                    //    dataCenter.SqlCon.Open();
                    //dataCenter.Sqltr = dataCenter.SqlCon.BeginTransaction();
                    var res = await dataCenter.Execute(cmdILMS01, CommandType.Text, true);
                    affectedRows = res.afrows;
                    if (affectedRows < 0)
                    {
                        Utility.WriteLogString(res.message.ToString(), cmdILMS01);
                        success = false;
                        L_message.Text = "Error on Update Completed Document ILMS01 ";
                        goto commit_rollback;
                    }
                }
                catch (Exception ex)
                {
                    Utility.WriteLog(ex);
                    success = false;
                    L_message.Text = "Error on Update Completed Document ILMS01 ";
                    goto commit_rollback;
                }


            commit_rollback:
                if (success)
                {
                    dataCenter.CommitMssql();
                    dataCenter.CloseConnectSQL();


                    P_data1.Visible = true;
                    P_data2.Visible = true;
                    P_confirmHead.ClientVisible = false;
                    L_message.Text = "";
                    L_pendingstatus.Text = "";

                    //Send Value to Judgment
                    UC_Judgment.Visible = true;
                    UC_Judgment.CSN = G_csn.Text.Trim();
                    UC_Judgment.BrnNo = m_userInfo.BranchApp.ToString();
                    UC_Judgment.AppNo = G_appno.Text.Trim();
                    UC_Judgment.appDate = E_appdate.Text.Trim().Substring(6, 4) + E_appdate.Text.Trim().Substring(3, 2) + E_appdate.Text.Trim().Substring(0, 2);
                    UC_Judgment.Status = "STEP1";
                    UC_Judgment.bindData();
                    P_judgment.ClientVisible = true;
                    //Response.Redirect(string.Format("IL_Normal_judgment.aspx?param1={0}&param2={1}&param3={2}&param4={3}"
                    //                            , E_idcard.Text.Trim(), m_userInfo.BranchApp.ToString(), G_appno.Text.Trim(), "INTERVIEW"));
                }
                else
                {
                    dataCenter.RollbackMssql();
                    dataCenter.CloseConnectSQL();


                    return;
                }

            } //if (L_confirm.Text.Trim() == "Send Document Completed ?")
        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //L_message.Text = ex.Message.ToString();
        }
    }
    protected async void D_totalterm_SelectedIndexChanged(object sender, EventArgs e)
    {
        D_vendor.Items.Clear();
        D_campaign.Items.Clear();
        D_product.Items.Clear();

        ILDataCenter busobj = new ILDataCenter();
        DataCenter dataCenter = new DataCenter();
        UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
        busobj.UserInfomation = m_userInfo;
        DataSet DS = new DataSet();

        D_vendor.Items.Clear();
        D_vendor.Items.Add("--- Select ---");
        DataTable dtVendor = (DataTable)Cache["dt_Vendor"];
        try
        {
            if (dtVendor == null)
            {
                string cmdILMS10 = "select FORMAT(p10ven,'000000000000') as p10ven, p10nam, p10fi1 from AS400DB01.ILOD0001.ilms10 as a WITH (NOLOCK)" +
                         "where p10brn = " + m_userInfo.BranchApp.ToString() + " and p10del = '' " +
                         "and " + G_date97.Text.Trim() + " between p10fjd and p10edt " +
                         "and exists (select D10BRN, D10LTY, D10VEN, D10APT, D10EXP, D10FIL, D10UPD, D10TIM" +
                         ", D10USR, D10PGM, D10DSP, D10DEL from AS400DB01.ILOD0001.ilmd10 WITH (NOLOCK) where a.p10ven = d10ven and d10apt = '01') " +
                         "order by p10nam, p10ven ";
                var resILMS10 = await dataCenter.GetDataset<DataTable>(cmdILMS10, CommandType.Text);
                if (resILMS10.success)
                {
                    dtVendor = resILMS10.data.Tables[0];
                    HttpContext.Current.Cache["dt_Vendor"] = dtVendor;
                }
            }
            DS.Tables.Add(dtVendor);
            if (DS != null)
            {
                foreach (DataRow dr in DS.Tables[0].Rows)
                {
                    D_vendor.Items.Add(
                           new ListEditItem(dr["p10ven"].ToString().Trim() + " : " + dr["p10nam"].ToString().Trim() + " [" + dr["p10fi1"].ToString().Trim() + "]",
                               dr["p10ven"].ToString().Trim()));
                }
                D_vendor.SelectedIndex = 0;
                DS.Clear();
            }
            dataCenter.CloseConnectSQL();
        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //L_message.Text = ex.Message.ToString();
        }
    }

    async void Check_AMLO()
    {
        ILDataCenter busobj = new ILDataCenter();
        Connect_AmloAPI _AmloAPI = new Connect_AmloAPI();
        UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
        busobj.UserInfomation = m_userInfo;
        DataSet DS = new DataSet();

        if (E_birthdate.Text.Trim() == "")
        {
            return;
        }

        G_AMLO.Text = "";
        string birthdate = (Convert.ToInt32(E_birthdate.Text.Trim().Substring(6, 4)) - 543).ToString() + "-" + E_birthdate.Text.Trim().Substring(3, 2) + "-" + E_birthdate.Text.Trim().Substring(0, 2);
        try
        {
            var res = await _AmloAPI.CheckAmloAPI(E_idcard.Text.Trim(), E_thainame.Text.Trim(), E_thaisurname.Text.Trim(),
                                                         birthdate.ToString());
            if (res.success)
            {
                var jsonData = JsonConvert.SerializeObject(res.data);
                var resData = (AmloRespone)JsonConvert.DeserializeObject(jsonData, typeof(AmloRespone));
                if (resData?.errorFlag.ToString().ToUpper().Trim() == "Y")
                {
                    G_AMLO.Text = "Y";
                    L_message.Text = L_message.Text = "CAN NOT PROCESS AMLO";
                    return;
                }
            }

        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            L_message.Text = "Error on Call AmloAPI ";
            return;
        }

    }

    void Check_RF_CM()
    {
        ILDataCenter busobj = new ILDataCenter();
        ILDataSubroutine iLDataSubroutine = new ILDataSubroutine();
        UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
        busobj.UserInfomation = m_userInfo;
        DataSet DS = new DataSet();

        if (G_csn.Text.Trim() == "")
        {
            return;
        }
        try
        {
            G_RFCM.Text = "";
            string Error_CSSRRFAM = "", ErrorMsg_CSSRRFAM = "";
            bool CALL_CSSRRFAM = iLDataSubroutine.CALL_CSSRRFAM(G_csn.Text.Trim(), ref Error_CSSRRFAM, ref ErrorMsg_CSSRRFAM, m_userInfo.BizInit, m_userInfo.BranchNo);
            if (Error_CSSRRFAM.ToString().Trim() == "Y")
            {
                if (ErrorMsg_CSSRRFAM.ToString().Trim() != "")
                {
                    G_RFCM.Text = "Y";
                    if (ErrorMsg_CSSRRFAM.ToString().Trim().Substring(0, 1) == "R")
                    {
                        L_message.Text = "Refinance";
                    }
                    if (ErrorMsg_CSSRRFAM.ToString().Trim().Substring(0, 1) == "C")
                    {
                        L_message.Text = "Compromise";
                    }
                    if (ErrorMsg_CSSRRFAM.ToString().Trim() == "WR")
                    {
                        L_message.Text = "Wait Refinance";
                    }
                    if (ErrorMsg_CSSRRFAM.ToString().Trim() == "WC")
                    {
                        L_message.Text = "Wait Compromise";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            L_message.Text = "Error on Call CSSRRFCM";
            return;
        }
    }

    protected void D_totalterm_TextChanged(object sender, EventArgs e)
    {
        Load_Vendor();
    }
    protected async void btnNote_Click(object sender, EventArgs e)
    {
        if (L_csn.Text.Trim() == "")
        {
            L_message.Text = "ยังไม่มีข้อมูล Customer ในระบบ";
            return;
        }
        else
        {
            ILDataCenter busobj = new ILDataCenter();
            DataCenter dataCenter = new DataCenter();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            busobj.UserInfomation = m_userInfo;
            DataSet DS = new DataSet();
            try
            {
                string cmdILMS01 = $@"SELECT P1BRN,P1APNO,P1LTYP,P1APPT,P1APVS,P1SAPC,P1APDT,P1PBCD,P1PBRN,P1PATY
                              ,P1PANO,P1PAYT,P1VDID,P1MKID,P1CAMP,P1CMSQ,P1ITEM,P1PDGP,P1PRIC,P1QTY
                              ,P1PURC,P1VATR,P1VATA,P1DOWN,P1DISC,P1TERM,P1RANG,P1NDUE,P1LNDR,P1DUTR
                              ,P1INFR,P1INTR,P1CRUR,P1PRAM,P1INTA,P1CRUA,P1INFA,P1DUTY,P1DIFF,P1COAM
                              ,P1FDAM,P1FRTM,P1FRDT,P1FRAM,P1APRJ,P1STDT,P1STTM,P1AVDT,P1AVTM,P1CONT
                              ,P1CNDT,P1FDUE,P1CSNO,P1LOCA,P1CRCD,P1AUTH,P1RESN,P1DCCD,P1DOCR,P1CONC
                              ,P1COOT,P1KUSR,P1KDTE,P1KTIM,P1FAX,P1FILL,P1UPDT,P1UPTM,P1UPUS,P1PROG,P1WSID,P1RSTS
                              FROM AS400DB01.ILOD0001.ILMS01 WITH (NOLOCK) WHERE P1CSNO = {L_csn.Text.Trim()}";
                var res = await dataCenter.GetDataset<DataTable>(cmdILMS01, CommandType.Text);
                DS = res.data;
                int count_ilms01 = 0;
                if (DS != null)
                {
                    foreach (DataRow dr in DS.Tables[0].Rows)
                    {
                        count_ilms01 = 1;
                    }
                    DS.Clear();
                }
                if (count_ilms01 == 0)
                {
                    L_message.Text = "ยังไม่มีข้อมูล Customer ในระบบ IL ";
                    dataCenter.CloseConnectSQL();
                    return;
                }
                dataCenter.CloseConnectSQL();
            }
            catch (Exception ex)
            {
                Utility.WriteLog(ex);
                //L_message.Text = ex.Message.ToString();
            }
        }

        string url = @"window.open('" + "../Note/Note.aspx?param1=" + G_csn.Text.Trim() + "&param2=" + "', 'home', 'width=900,height=550,left=45,top=150,scrollbars=yes,resizable=yes');";
        ScriptManager.RegisterStartupScript(this, typeof(string), "script_note", url, true);

    }
    protected void btn_cancel_Save_Click(object sender, EventArgs e)
    {
        Popup_AddNote.ShowOnPageLoad = false;
    }
    protected void btn_saveNote_Click(object sender, EventArgs e)
    {
        ILDataCenter busobj = new ILDataCenter();
        ILDataSubroutine iLDataSubroutine = new ILDataSubroutine();
        DataCenter dataCenter = new DataCenter();
        try
        {
            lblMsg.Text = "";

            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            busobj.UserInfomation = m_userInfo;
            string[] AppDateS = E_appdate.Text.Trim().Split('/');
            string appDate = (AppDateS[2] + AppDateS[1] + AppDateS[0]).PadLeft(8, '0');

            if (G_csn.Text.Trim() == "")
            {
                lblMsg.Text = "Cannot add note before search customer ";
                lblMsg.Visible = true;
                return;
            }
            //Check Input Error Format 
            if (txt_memoReason.Text.Trim().IndexOf("'") >= 0 || txt_memoReason.Text.Trim().IndexOf("\"") >= 0
                || txt_memoReason.Text.Trim().IndexOf("?") >= 0 || txt_memoReason.Text.Trim().IndexOf("+") >= 0
                || txt_memoReason.Text.Trim().IndexOf("%") >= 0 || txt_memoReason.Text.Trim().IndexOf("!") >= 0
                || txt_memoReason.Text.Trim().IndexOf("=") >= 0
                || txt_memoReason.Text.Trim().IndexOf(":") >= 0 || txt_memoReason.Text.Trim().IndexOf(";") >= 0
                || txt_memoReason.Text.Trim().IndexOf("<") >= 0 || txt_memoReason.Text.Trim().IndexOf(">") >= 0
                )
            {
                lblMsg.Text = "Err Input Data Main Topic Name had Spceial Character ' \\ ? + % ! = : ; < > ";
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

            Connect_NoteAPI noteAPI = new Connect_NoteAPI();
            string ErrMsgNote = "";
            //bool AddNote = iLDataSubroutine.CALL_CSSRW11("IL", E_idcard.Text.Trim(), dd_ActionCode.Value.ToString(), dd_ResCode.Value.ToString(),
            //                          desc1, desc2, ref ErrMsgNote, m_userInfo.BizInit, m_userInfo.BranchNo);
            var resNote = noteAPI.AddNote(G_csn.Text.Trim(), "0", "ADD", dd_ResCode.Value.ToString(), desc1 + desc2, G_date97.Text.Trim(), m_UpdTime.ToString().PadLeft(6, '0').Trim()).Result;

            if (!resNote.success || ErrMsgNote.Trim() != "")
            {
                lblMsg.Text = "Cannot Save note  : " + ErrMsgNote.ToString().Trim();
                dataCenter.RollbackMssql();
                dataCenter.CloseConnectSQL();
                return;
            }
            dataCenter.CommitMssql();
            dataCenter.CloseConnectSQL();
            lblMsg.Text = "Save note success ";
            lblMsg.Visible = true;
            bindAddNote();


            return;

        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            lblMsg.Text = "Save note not success ";
            lblMsg.Visible = true;
            dataCenter.RollbackMssql();
            dataCenter.CloseConnectSQL();
            return;
        }
    }
    protected void gvNote_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvNote.PageIndex = e.NewPageIndex;
        gvNote.DataSource = (DataSet)Session["ds_Note"];
        gvNote.DataBind();
    }
    private async void bindAddNote()
    {
        try
        {
            //lblMsg.Text = "";
            txt_memoReason.Text = "";
            ILDataCenter ilObj = new ILDataCenter();
            DataCenter dataCenter = new DataCenter();
            DataSet ds_resCode = new DataSet();
            DataSet ds_ActCode = new DataSet();
            string cmdResultCode = "SELECT g25rcd, g25des FROM AS400DB01.GNOD0000.gntb25 WITH (NOLOCK) ORDER BY g25rcd ";
            var resResultCode = await dataCenter.GetDataset<DataTable>(cmdResultCode, CommandType.Text);
            ds_resCode = resResultCode.data;
            string cmdActionCode = "SELECT G24ACD,G24DES FROM AS400DB01.GNOD0000.GNTB24 WITH (NOLOCK) ";
            var resActionCode = await dataCenter.GetDataset<DataTable>(cmdActionCode, CommandType.Text);
            ds_ActCode = resActionCode.data;

            if (!ilObj.check_dataset(ds_resCode) || !ilObj.check_dataset(ds_ActCode))
            {
                dataCenter.CloseConnectSQL();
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
                    new ListEditItem(dr["g25rcd"].ToString().Trim() + " : " + dr["g25des"].ToString().Trim(), dr["g25rcd"].ToString().Trim()));
            }
            dd_ResCode.Value = "";
            Session["ds_Note"] = null;
            //TODO:call API GETNOTE

            ILDataCenterMssql iLDataCenterMssql = new ILDataCenterMssql();
            Connect_NoteAPI noteAPI = new Connect_NoteAPI();
            var resultGetnote = noteAPI.GetNote(G_csn.Text.Trim()).Result;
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
            dataCenter.CloseConnectSQL();
            return;

        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //L_message.Text = ex.Message.ToString(); 
        }
    }

    //****************  Popup Product ********************//
    protected void btn_vendorScr_Click(object sender, EventArgs e)
    {
        try
        {
            if (D_totalterm.Text.Trim() == "" || D_vendor.Value == null || D_campaign.Value == null)
            {
                lb_res_search.Text = "กรุณาระบุ Total term , Vendor , Campaign ก่อนทำการค้นหา Product ให้ครบถ้วน";

                return;
            }

            dd_prodType.SelectedIndex = -1;

            dd_prodcode.Value = "";
            dd_prodcode.Items.Clear();
            dd_prodcode.SelectedIndex = -1;

            dd_prodBrand.Value = "";
            dd_prodBrand.Items.Clear();
            dd_prodBrand.SelectedIndex = -1;


            gv_item.DataSource = null;
            gv_item.DataBind();

            Popup_ScrProd.ShowOnPageLoad = true;


        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //L_message.Text = ex.Message.ToString(); 
        }
    }

    #region "Old : Bind_s the type of the product"
    private async void bind_ProductType()
    {
        try
        {
            DataCenter dataCenter = new DataCenter();
            DataTable dtProductType = (DataTable)Cache["dt_ProductType"];
            if (dtProductType == null)
            {
                string cmdILTB40 = "SELECT T40TYP, T40DES, T40TYP FROM AS400DB01.ILOD0001.ILTB40 WITH (NOLOCK) LEFT JOIN  AS400DB01.ILOD0001.ILTB00 WITH (NOLOCK) ON T40LTY=T00LTY WHERE t40del = '' ";
                var resILTB40 = await dataCenter.GetDataset<DataTable>(cmdILTB40, CommandType.Text);
                if (resILTB40.success)
                {
                    dtProductType = resILTB40.data.Tables[0];
                    HttpContext.Current.Cache["dt_ProductType"] = dtProductType;
                }
            }
            dd_prodType.Items.Clear();
            dd_prodType.Items.Add("--- Select ---", "");
            foreach (DataRow dr in dtProductType.Rows)
            {
                dd_prodType.Items.Add(
                    new ListEditItem(dr["T40TYP"].ToString().Trim() + " : " + dr["T40DES"].ToString().Trim(), dr["T40TYP"].ToString().Trim()));
            }
            dd_prodType.SelectedIndex = -1;
            dataCenter.CloseConnectSQL();
        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //L_message.Text = ex.Message.ToString();
        }
    }
    private async void bindProductBrand(string desc)
    {
        try
        {
            string brand = dd_prodBrand.Text.Trim();
            ILDataCenter ilObj = new ILDataCenter();
            DataCenter dataCenter = new DataCenter();
            DataSet ds = new DataSet();
            string cmdILTB42 = $@"SELECT T42BRD,T42DES,T42RSV,T42UDD,T42UDT,T42PGM,T42USR,T42DSP,T42DEL
                                FROM AS400DB01.ILOD0001.ILTB42 WITH (NOLOCK) ";
            if (desc.Trim() != "")
                cmdILTB42 += $@"WHERE UPPER(T42BRD) like '{brand.ToUpper()}%' OR UPPER(T42DES) like '{brand.ToUpper()}%'";
            //DataSet ds = ilObj.getILTB42(brand);
            var resILTB42 = await dataCenter.GetDataset<DataTable>(cmdILTB42, CommandType.Text);
            ds = resILTB42.data;
            dd_prodBrand.Items.Clear();
            if (ilObj.check_dataset(ds))
            {
                dd_prodBrand.Items.Add("--- Select ---", "");
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    dd_prodBrand.Items.Add(
                        new ListEditItem(dr["T42BRD"].ToString().Trim() + " : " + dr["T42DES"].ToString().Trim(), dr["T42BRD"].ToString().Trim()));
                }
            }
            dd_prodBrand.SelectedIndex = -1;
            dataCenter.CloseConnectSQL();

        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //L_message.Text = ex.Message.ToString();
        }
    }
    private async void bindProductCode(string desc, string Type)
    {
        try
        {

            ILDataCenter ilObj = new ILDataCenter();
            DataCenter dataCenter = new DataCenter();
            DataSet ds = new DataSet();
            string cmdILTB41 = $@"SELECT T41LTY,T41TYP,T41COD,T41DES,T41RSV,T41UDD
                                  ,T41UDT,T41PGM,T41USR,T41DSP,T41DEL
                                  FROM AS400DB01.ILOD0001.ILTB41 WITH (NOLOCK) WHERE T41TYP = {Type} AND T41DEL = '' ";
            if (desc.Trim() != "")
                cmdILTB41 += $@" AND UPPER(T40TYP)  like '{desc.ToUpper()}%' OR UPPER(T40DES) like '{desc.ToUpper()}%'";
            //DataSet ds = ilObj.getILTB41(desc, Type);
            var resILTB41 = await dataCenter.GetDataset<DataTable>(cmdILTB41, CommandType.Text);
            ds = resILTB41.data;
            dd_prodcode.Items.Clear();
            if (ilObj.check_dataset(ds))
            {
                dd_prodcode.Items.Add("--- Select ---", "");
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    dd_prodcode.Items.Add(
                        new ListEditItem(dr["T41COD"].ToString().Trim() + " : " + dr["T41DES"].ToString().Trim(), dr["T41COD"].ToString().Trim()));
                }
            }
            dd_prodcode.SelectedIndex = -1;
            dataCenter.CloseConnectSQL();

        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //L_message.Text = ex.Message.ToString();
        }
    }
    protected void dd_prodBrand_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string brand = dd_prodBrand.Text.Trim();
            if (brand.Length < 10)
            {
                bindProductBrand(brand);
            }
            else
            {
                return;
            }

        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //L_message.Text = ex.Message.ToString(); 
        }
    }
    protected void dd_prodBrand_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //L_message.Text = ex.Message.ToString(); 
        }

    }
    protected void dd_prodcode_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //L_message.Text = ex.Message.ToString();
        }
    }

    protected void dd_prodcode_TextChanged(object sender, EventArgs e)
    {
        try
        {
            string desc = dd_prodcode.Text.Trim();
            if (desc.Length < 7)
            {
                string type = dd_prodType.Value.ToString();
                bindProductCode(desc, type);
            }
            else
            {
                return;
            }

        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //L_message.Text = ex.Message.ToString();
        }
    }

    protected void gv_item_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            int dataItem = int.Parse(e.CommandArgument.ToString());
            ILDataCenter ilObj = new ILDataCenter();
            if (e.CommandName.Trim() == "SEL")
            {
                Label itm = (Label)gv_item.Rows[dataItem].Cells[5].FindControl("lb_item_code");
                Label itmDes = (Label)gv_item.Rows[dataItem].Cells[6].FindControl("lb_item_Desc");
                Label itmMin = (Label)gv_item.Rows[dataItem].Cells[12].FindControl("lb_item_MIN");
                Label itmMax = (Label)gv_item.Rows[dataItem].Cells[13].FindControl("lb_item_MAX");
                Label itmPGP = (Label)gv_item.Rows[dataItem].Cells[11].FindControl("lb_item_Group");
                string t44itm = itm.Text.Trim();
                string t44des = itmDes.Text.Trim();
                string c07min = itmMin.Text.Trim();
                string c07max = itmMax.Text.Trim();
                string T44PGP = itmPGP.Text.Trim();

                D_product.Items.Clear();
                D_product.Items.Add(
                            new ListEditItem(t44itm + " : " + t44des, t44itm));
                D_product.SelectedIndex = 1;

                Popup_ScrProd.ShowOnPageLoad = false;


            }
        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //L_message.Text = ex.Message.ToString();
        }
    }

    protected async void btn_src_pdItem_Click(object sender, EventArgs e)
    {
        try
        {
            lb_res_search.Text = "";
            if (dd_prodType.Value == null)
            {
                lb_res_search.Text = "กรุณาระบุ Product Type";
                return;
            }
            if ((!dd_prodType.Value.Equals("")) && (dd_prodBrand.Value == null && dd_prodcode.Value == null))
            {
                lb_res_search.Text = "กรุณาระบุ Produc type, Brand หรือ Product code อย่างน้อย 2 ช่อง";
                return;
            }


            //ILDataCenter ilObj = new ILDataCenter();
            ILDataCenterMssqlKeyinStep1 iLDataCenterMssql = new ILDataCenterMssqlKeyinStep1();
            string prodType = dd_prodType.SelectedItem.Value.ToString();
            string prodCode = "";
            if (dd_prodcode.Value != null && !dd_prodcode.Value.Equals(""))
            {
                prodCode = dd_prodcode.Value.ToString();
            }

            //dd_prodcode.Value.Equals("") ? dd_prodcode.Text : dd_prodcode.Value.ToString();
            string brand_name = "";//dd_prodBrand.Value.Equals("")?dd_prodBrand.Text:dd_prodBrand.Value.ToString();
            if (dd_prodBrand.Value != null && !dd_prodBrand.Value.Equals(""))
            {
                brand_name = dd_prodBrand.Value.ToString();
            }


            string[] vendor = D_vendor.SelectedItem.Value.ToString().Split('|');
            string campaign = D_campaign.Value.ToString().Trim().Substring(0, 13).Trim();
            string campaign_seq = "";


            if (D_campaign.Value.ToString().Trim().Length == 14)
            {
                campaign_seq = D_campaign.Value.ToString().Trim().Substring(13, 1).Trim();
            }
            if (D_campaign.Value.ToString().Trim().Length == 15)
            {
                campaign_seq = D_campaign.Value.ToString().Trim().Substring(13, 2).Trim();
            }

            //string campaign = //D_campaign.SelectedItem.Value.ToString().Trim().Split('|');

            DataSet ds = new DataSet();



            if (prodType != "" && brand_name != "" && prodCode != "")
            {
                //ds = ilObj.getProduct_(vendor[0], campaign, campaign_seq, prodType, brand_name, prodCode);
                ds = await iLDataCenterMssql.getProduct_<DataSet>(vendor[0], campaign, campaign_seq, prodType, brand_name, prodCode);
            }
            else if (prodType != "" && brand_name != "" && prodCode == "")
            {
                //ds = ilObj.getProduct_(vendor[0], campaign, campaign_seq, prodType, brand_name);
                ds = await iLDataCenterMssql.getProduct_<DataSet>(vendor[0], campaign, campaign_seq, prodType, brand_name);
            }
            else if (prodType != "" && brand_name == "" && prodCode != "")
            {
                //ds = ilObj.getProduct_(vendor[0], campaign, campaign_seq, prodType, "", prodCode);
                ds = await iLDataCenterMssql.getProduct_<DataSet>(vendor[0], campaign, campaign_seq, prodType, "", prodCode);
            }
            gv_item.DataSource = ds;
            gv_item.DataBind();

        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            lb_res_search.Text = "Error กรุณาทำการค้นหาใหม่อีกครั้ง ";
        }
    }

    protected void btn_cancel_prod_Click(object sender, EventArgs e)
    {
        dd_prodType.SelectedIndex = -1;

        dd_prodcode.Value = "";
        dd_prodcode.Items.Clear();
        dd_prodcode.SelectedIndex = -1;

        dd_prodBrand.Value = "";
        dd_prodBrand.Items.Clear();
        dd_prodBrand.SelectedIndex = -1;


        gv_item.DataSource = null;
        gv_item.DataBind();
    }
    #endregion
    protected void E_appdate_TextChanged(object sender, EventArgs e)
    {
        D_totalterm.Text = "";

        D_vendor.Items.Clear();
        D_campaign.Items.Clear();
        D_product.Items.Clear();
        D_vendor.Text = "";
        D_campaign.Text = "";
        D_product.Text = "";
        L_prodcount.Text = "";
    }
    //BOT Report
    #region "BOT Report"
    private void SaveCustomerGeneral_CSMS00()
    {
        try
        {
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            string accessKey = m_userInfo.AccessKey;

            var connect = new Connect();
            Hashtable header = new Hashtable();
            header.Add("AccessKey", accessKey);
            string urlGeneralData = WebConfigurationManager.AppSettings["GeneralDataCenterAPIURL"].ToString().Trim();

            //Title
            string actionTitle = "/GeneralTitle/GetTitleNameByCode?id=" + D_titlethai.Value.ToString().Trim();
            var resTitle = connect.ConnectAPI(urlGeneralData, actionTitle, "", "GET", header);
            var jsonTitle = JsonConvert.SerializeObject(resTitle.data);
            //var dt_title = (DataTable)JsonConvert.DeserializeObject(jsonTitle, typeof(DataTable));

            DataSet ds = new DataSet();
            ds.Tables.Add((DataTable)JsonConvert.DeserializeObject(jsonTitle, typeof(DataTable)));
            DataRow dr = ds.Tables[0].Rows[0];

            //Sex
            string actionSex = "/GeneralSex/GetGeneralSex";
            var resSex = connect.ConnectAPI(urlGeneralData, actionSex, "", "GET", header);
            var jsonSex = JsonConvert.SerializeObject(resSex.data);
            //var dt_sex = (DataTable)JsonConvert.DeserializeObject(jsonSex, typeof(DataTable));

            DataSet ds_sex = new DataSet();
            if (Cache["ds_sex"] != null)
            {
                ds_sex = (DataSet)Cache["ds_sex"];
            }
            else
            {
                ds_sex.Tables.Add((DataTable)JsonConvert.DeserializeObject(jsonSex, typeof(DataTable)));
                Cache["ds_title"] = ds_sex;
                Cache.Insert("ds_title", ds_sex, null, DateTime.Now.AddHours(12), TimeSpan.Zero);
            }
            var S_sex = "";
            if (G_sex.Text.Trim() != "")
            {
                S_sex = G_sex.Text.Trim();
            }
            else
            {
                S_sex = "O";
            }
            //var dt_00 = ds_sex.Tables[0].Select("Code = '" + S_sex + "'").CopyToDataTable();
            //DataSet ds_00 = new DataSet()
            //ds_00.Tables.Add(ds_sex.Tables[0].Select("Code = '" + S_sex + "'").CopyToDataTable());

            DataRow[] dr_sex = ds_sex.Tables[0].Select("Code = '" + S_sex + "'");
            var sex_ID = dr_sex[0]["ID"].ToString().Trim();

            var BDYear = (int.Parse(E_birthdate.Text.Trim().Substring(6, 4)) - 543).ToString();
            var IDCardExpiredYear = (int.Parse(E_expire.Text.Trim().Substring(6, 4)) - 543).ToString();
            JObject jsonData = new JObject();
            jsonData.Add("ID", 0);
            jsonData.Add("CustomerTypeID", 1);
            jsonData.Add("BirthDate", BDYear + '-' + E_birthdate.Text.Trim().Substring(3, 2) + '-' + E_birthdate.Text.Trim().Substring(0, 2));
            jsonData.Add("CISNumber", G_csn.Text.Trim());
            jsonData.Add("TitleID", dr["titleID"].ToString().Trim());//D_titlethai.Value.ToString()
            jsonData.Add("NameInENG", "");
            jsonData.Add("SurnameInENG", "");
            jsonData.Add("NickName", "");
            jsonData.Add("NameInTHAI", E_thainame.Text.Trim());
            jsonData.Add("SurnameInTHAI", E_thaisurname.Text.Trim());
            jsonData.Add("SexID", sex_ID);//G_sex.Text.Trim()
            jsonData.Add("MaritalStatusID", 0);
            jsonData.Add("CardTypeID", 445);
            jsonData.Add("IDCard", E_idcard.Text.Trim());
            jsonData.Add("IDCardIssued", "");
            jsonData.Add("IDCardExpiredDate", IDCardExpiredYear + '-' + E_expire.Text.Trim().Substring(3, 2) + '-' + E_expire.Text.Trim().Substring(0, 2));
            jsonData.Add("EmailAddress", "");
            jsonData.Add("ResidentalStatusID", 0);
            jsonData.Add("ResidentalYear", 0);
            jsonData.Add("ResidentalMonth", 0);
            jsonData.Add("NoOfChildren", 0);
            jsonData.Add("NoOfFamily", 0);
            jsonData.Add("ContactTime", "");
            jsonData.Add("RecordStatus", "");
            jsonData.Add("Application", "ILSystem");
            jsonData.Add("CreateBy", m_userInfo.Username.ToString());
            jsonData.Add("CreateDate", DateTime.Now);
            jsonData.Add("UpdateBy", m_userInfo.Username.ToString());
            jsonData.Add("UpdateDate", DateTime.Now);
            jsonData.Add("IsDelete", "");
            jsonData.Add("OccupationID", 0);

            string url = WebConfigurationManager.AppSettings["CustomerServiceAPIURL"].ToString().Trim();
            string action = "/CustomerGeneral/InsertOrUpdateCustomerGeneralForBotReport";

            var response = connect.ConnectAPI(url, action, JsonConvert.SerializeObject(jsonData), "POST", header);

            var json = JsonConvert.SerializeObject(response.data);
            var ReturnDt = (DataTable)JsonConvert.DeserializeObject(json, typeof(DataTable));
        }
        catch (Exception ex)
        {
            Utility.WriteLog(ex);
            //L_message.Text = ex.Message.ToString();
        }
    }
    #endregion
}