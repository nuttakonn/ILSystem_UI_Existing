using EB_Service.ProxySecurity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EBWebTemplate.DesktopService
{
    public partial class AdminSite : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserInfo"] == null || !Request.IsAuthenticated)
            {
                FormsAuthentication.SignOut();
                Response.Redirect(FormsAuthentication.LoginUrl);
            }

            lblUser.Text = "User: " + ((UserInfo)Session["UserInfo"]).Username;
            if (Session["EnFullName"] != null)
                lblUser.Text += "<br>" + Session["EnFullName"].ToString().Trim().Replace("|", " ");

            lblClientHost.Text = "[" + ((UserInfo)Session["UserInfo"]).LocalClient + "]";
            spLabel.Visible = true;





        }
        protected void lbtnSignOut_Command(object sender, CommandEventArgs e)
        {
            if (e.CommandArgument == "SignOut")
            {
                FormsAuthentication.SignOut();
                Response.Redirect(FormsAuthentication.LoginUrl);
            }
        }

    }
}