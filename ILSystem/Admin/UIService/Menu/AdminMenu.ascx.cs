using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;

using DevExpress.Web.ASPxMenu;
using EB_Service.ProxySecurity;

namespace EBWebTemplate.Admin.Menu
{
    public partial class AdminMenu : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //multiMainMenu.TopMenuGroup.MultiMenuItems. = CreateMainMenu_OnProject();
            //if (!Page.IsPostBack)
            //{
            ASPxAdminMenu.Items.Clear();
            CreateMenu();
            //}
        }

        private void CreateMenu()
        {
            //DataSecurityMenuBLL obj = new DataSecurityMenuBLL();
            AdminMenuTO obj = new AdminMenuTO();
            obj.UserInfomation = (UserInfo)Session["UserInfo"];
            DataSet DS = obj.GetDataMenuFromUserID_PortalID();

            //string strCssHover = "background-color:#C0D6F4;border-bottom-color:#000080;border-bottom-style:solid;border-bottom-width:1px;border-left-color:#000080;border-left-style:solid;border-left-width:1px;border-right-color:#000080;border-right-style:solid;border-right-width:1px;border-top-color:#000080;border-top-style:solid;border-top-width:1px;padding-left:4px;padding-right:4px;padding-top:0px;padding-bottom:0px;";
            //string strCssNormal = "background-color:transparent;border-bottom-style:none;border-left-style:none;border-right-style:none;border-top-style:none;padding-bottom:1px;padding-left:5px;padding-right:5px;padding-top:1px;";
            //string strCssSubMenu = "background-color:#FFFFE1;border-bottom-color:#002D96;border-bottom-style:solid;border-bottom-width:1px;border-left-color:#002D96;border-left-style:solid;border-left-width:1px;border-right-color:#002D96;border-right-style:solid;border-right-width:1px;border-top-color:#002D96;border-top-style:solid;border-top-width:1px;color:black;cursor:hand;font-family:Tahoma;font-size:8pt;padding-bottom:1px;padding-left:1px;padding-right:1px;padding-top:1px;";
            //// Put user code to initialize the page here
            //ASPxDataSecurityMenu

            // Home menu
            DevExpress.Web.ASPxMenu.MenuItem imnu = new DevExpress.Web.ASPxMenu.MenuItem();
            imnu.Text = "Home";

            imnu.NavigateUrl = Request.ApplicationPath + "/DesktopService/Home/Home.aspx";
            ASPxAdminMenu.Items.Add(imnu);

            if (DS == null || DS.Tables.Count == 0)
                return;

            foreach (DataRow dr in DS.Tables[0].Rows)
            {
                imnu = new DevExpress.Web.ASPxMenu.MenuItem();
                //imnu.HoverStyle.CssText = strCssHover;
                //imnu.NormalStyle.CssText = strCssNormal;
                //imnu.SubMenu.ExpandEffect.Type = EffectType.GlideTopToBottom;
                //imnu.SubMenu.CollapseEffect.Type = EffectType.GlideTopToBottom;
                //imnu.SubMenu.Style.CssText = strCssSubMenu;
                //imnu.SubMenu.SideImage = "Office2003SideBar2";
                ////imnu.SubMenu.Style.Font.Size = FontUnit.XSmall;  
                //imnu.SubMenu.LeftIconCellWidth = 25;
                ////Peak 05/02/2550 แก้ไข Query เปลี่ยนจาก Lib HM เป็น Lib GN
                ////imnu.Text = dr["T63ALI"].ToString();	
                ////CreateSubMenu(ref imnu, dr["T62MID"].ToString()); 
                imnu.Text = dr["T02ALI"].ToString().Trim();
                CreateSubMenu(ref imnu, dr["T01MID"].ToString().Trim());
                ASPxAdminMenu.Items.Add(imnu);
            }
            imnu = new DevExpress.Web.ASPxMenu.MenuItem();
            //imnu.HoverStyle.CssText = strCssHover;
            //imnu.NormalStyle.CssText = strCssNormal;
            imnu.Text = "Sign Out";
            imnu.NavigateUrl = Request.ApplicationPath + "/DesktopService/Home/Home.aspx?SignOut=true";
            ASPxAdminMenu.Items.Add(imnu);
            return;
        }

        private bool CreateSubMenu(ref DevExpress.Web.ASPxMenu.MenuItem mnuParent, string strParentID)
        {
            bool bRet = false;
            //DataSecurityMenuBLL obj = new DataSecurityMenuBLL();
            AdminMenuTO obj = new AdminMenuTO();
            obj.UserInfomation = (UserInfo)Session["UserInfo"];
            DataSet DS = obj.GetDataSubMenuByParentID(strParentID);

            if (DS != null || DS.Tables.Count > 0)
            {
                if (DS.Tables[0].Rows.Count > 0)
                    bRet = true;
            }
            //string strCssHover = "background-color:#C0D6F4;border-bottom-color:#000080;border-bottom-style:solid;border-bottom-width:1px;border-left-color:#000080;border-left-style:solid;border-left-width:1px;border-right-color:#000080;border-right-style:solid;border-right-width:1px;border-top-color:#000080;border-top-style:solid;border-top-width:1px;padding-left:4px;padding-right:4px;padding-top:0px;padding-bottom:0px;";
            //string strCssSubMenu = "background-color:#FFFFE1;border-bottom-color:#002D96;border-bottom-style:solid;border-bottom-width:1px;border-left-color:#002D96;border-left-style:solid;border-left-width:1px;border-right-color:#002D96;border-right-style:solid;border-right-width:1px;border-top-color:#002D96;border-top-style:solid;border-top-width:1px;color:black;cursor:hand;font-family:Tahoma;font-size:8pt;padding-bottom:1px;padding-left:1px;padding-right:1px;padding-top:1px;";
            foreach (DataRow dr in DS.Tables[0].Rows)
            {

                DevExpress.Web.ASPxMenu.MenuItem simnu = new DevExpress.Web.ASPxMenu.MenuItem();

                if (CreateSubMenu(ref simnu, dr["T01MID"].ToString().Trim()))
                {

                    //simnu.HoverStyle.CssText = strCssHover;
                    //simnu.SubMenu.ExpandEffect.Type = EffectType.GlideTopToBottom;
                    //simnu.SubMenu.CollapseEffect.Type = EffectType.GlideTopToBottom;
                    //simnu.SubMenu.Style.CssText = strCssSubMenu;
                    //simnu.SubMenu.SideImage = "Office2003SideBar2";
                    //simnu.SubMenu.LeftIconCellWidth = 25;

                }
                else
                {
                    //simnu.HoverStyle.CssText = strCssHover;
                    //Peak 05/02/2550 แก้ไข Query เปลี่ยนจาก Lib HM เป็น Lib GN
                    //					simnu.NavigateUrl = Request.ApplicationPath + dr["T63SOU"].ToString().Trim();
                    simnu.NavigateUrl = Request.ApplicationPath + dr["T02SOU"].ToString().Trim();
                }
                //Peak 05/02/2550 แก้ไข Query เปลี่ยนจาก Lib HM เป็น Lib GN
                //				simnu.Text = dr["T63ALI"].ToString().Trim();
                simnu.Text = dr["T02ALI"].ToString().Trim();
                mnuParent.Items.Add(simnu);

            }
            return bRet;
        }


    }



}