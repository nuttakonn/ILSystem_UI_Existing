using EB_Service.Commons;
using EB_Service.ProxySecurity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CSScreen_FullAddr_AddrHis : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["UserInfo"] != null)
            {
                UserInfo m_UserInfo = (UserInfo)Session["UserInfo"];
                //CustInfo m_CustInfo = ((CustInfo)Session["CustInfo"]);

                string sUser = m_UserInfo.Username.ToString().Trim();
                string sPassword = m_UserInfo.Password.ToString().Trim();
                //string sIdno = m_CustInfo.IDNo;

                Session["UserInfo"] = m_UserInfo;
                //Session["CustInfo"] = m_CustInfo;

                string mode = "";
                try
                {
                    mode = WebConfigurationManager.AppSettings["Mode"].ToString().Trim();
                }
                catch
                {
                    mode = "O";
                }

                string URL = "";
                if (mode != "O")
                {
                    URL = ConfigurationManager.AppSettings["Link_CSScreen_test"]
                               + "?UserName=" + sUser.Trim() + "&Password=" + HttpUtility.UrlEncode(Utility.EncryptPassWord(sPassword.Trim())) + "&PortalID=19";
                }
                else
                {
                    URL = ConfigurationManager.AppSettings["Link_CSScreen"]
                               + "?UserName=" + sUser.Trim() + "&Password=" + HttpUtility.UrlEncode(Utility.EncryptPassWord(sPassword.Trim())) + "&PortalID=19";
                }

                CSScreen.Attributes.Add("src", URL);
                Page.ClientScript.RegisterStartupScript(GetType(), "resizeFrameAddr", "autoResize('" + CSScreen.ClientID + "')", true);
            }
        }
        catch (Exception ex)
        {
        }
    }
}