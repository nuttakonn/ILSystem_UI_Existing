using EB_Service.Commons;
using ILSystem.App_Code.BLL.DataCenter;
using ILSystem.App_Code.Commons;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ILSystem.ManageData.WorkProcess.Report.Inquiry_RejectLetter
{
    public partial class Inquiry_RejectLetter : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ILDataCenter ilObj = new ILDataCenter();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            ilObj.UserInfomation = m_userInfo;
            string URL_setting = WebConfigurationManager.AppSettings["Link_InqChgCust"].ToString() + "?InBiz= IL" + "&InBranch=" + m_userInfo.BranchApp + "&InType= 1" + "&UserName=" + m_userInfo.Username + "&Password=" + HttpUtility.UrlEncode(Utility.EncryptPassWord(m_userInfo.Password));
            string ScriptNCB = "window.open('" + URL_setting + "','Inquiry_Reject_Letter','width=1000,height=600,left=45,top=0,scrollbars=yes,resizable=yes')";
            ScriptManager.RegisterStartupScript(this, GetType(), "script_NCB", ScriptNCB, true);
        }
    }
}