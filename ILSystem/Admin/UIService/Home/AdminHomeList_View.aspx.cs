using EB_Service.Commons;
using EB_Service.DAL;
using EB_Service.ProxySecurity;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Admin_UIService_Home_AdminHomeList_View : BasePage //System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                //Peak 08/6/2010 Comment
                //if ( (Request.QueryString["PortalID"] != null) && (Request.QueryString["UserName"] != null && Request.QueryString["Password"] != null) )
                //{
                //    Response.Redirect("AdminHomeList_View.aspx");
                //}

                if (Request["PortalID"] != null) //Peak 11/03/2010 สลับเอา Loop การเช็ค QueryString PortalID ขึ้นมาอยู่ก่อนการเช็ค Session["UserInfo"]
                {
                    UserInfo usInfo = new UserInfo();  //Peak 11/03/2010 Comment  //UserInfo usInfo = (UserInfo)Session["UserInfo"];                
                    usInfo.PortalID = Convert.ToInt32(Request["PortalID"]);

                    //Peak 19/3/2010 Comment
                    if (Request["UserName"] != null)
                        usInfo.Username = (string)Request["UserName"];
                    if (Request["Password"] != null)
                        usInfo.Password = (string)Request["Password"];

                    ////Peak 19/3/2010 Chage value for Decrypt
                    //if (Request["UserName"] != null)
                    //{
                    //    byte[] toDecodedDataAsBytesUser = System.Convert.FromBase64String((string)Request["UserName"]);
                    //    usInfo.Username = System.Text.ASCIIEncoding.ASCII.GetString(toDecodedDataAsBytesUser);
                    //}
                    //if (Request["Password"] != null)
                    //{
                    //    byte[] toDecodedDataAsBytesPwd = System.Convert.FromBase64String((string)Request["Password"]);
                    //    usInfo.Password = System.Text.ASCIIEncoding.ASCII.GetString(toDecodedDataAsBytesPwd);
                    //}


                    //Peak 11/03/2010 เพิ่มเติมสำหรับการ Add ค่าให้กับ UserInfo กรณีที่รับ State มาจากต่าง Server
                    ArrayList ar = new ArrayList();
                    if (WebConfigurationManager.AppSettings["AuthenticationBy"] == "0")
                    {
                        As400DAL dal = new As400DAL(usInfo.Username.Trim().ToUpper(), usInfo.Password.Trim(),
                            AppConfig.GNLib, EB_Service.DAL.Providor400Types.PriSeries);

                        dal.ConnectAs400();
                        if (!dal.As400Authentication(ref ar))
                        {
                            FormsAuthentication.SignOut();
                            Response.Redirect(FormsAuthentication.LoginUrl);
                        }
                        dal.CloseConnect();

                        IBM.Data.DB2.iSeries.iDB2Numeric iAdmin = new IBM.Data.DB2.iSeries.iDB2Numeric(1);

                        if (ar.IndexOf(iAdmin) != -1)
                            usInfo.IsAdmin = true;
                    }

                    usInfo.RolesID = ar;

                    try
                    {
                        usInfo.LocalClient = (System.Net.Dns.GetHostEntry(Context.Request.UserHostAddress)).HostName.Split('.')[0].ToUpper();
                    }
                    catch { }
                    Session["UserInfo"] = usInfo;

                    //Peak 11/03/2010 เพิ่มการ Set Form Authenticate
                    FormsAuthenticationTicket Ticket = new FormsAuthenticationTicket(
                    1,  // version
                    usInfo.Username.Trim(),      // login
                    DateTime.Now,               // date de création
                    DateTime.Now.AddMinutes(120),// expiration au bout de 20 minutes
                    false,                      // dans un cookie non persistant
                    "SysAuthenAS400",          // on sauvegarde les rôles dans le ticket
                    FormsAuthentication.FormsCookiePath);
                    // crypte le ticket
                    string EncryptedTicket =
                    FormsAuthentication.Encrypt(Ticket);
                    // création d'un cookie d'authentification contenant le ticket
                    HttpCookie Cookie = new HttpCookie(FormsAuthentication.FormsCookieName, EncryptedTicket);

                    FormsAuthentication.SetAuthCookie(usInfo.Username.Trim(), true);
                    Response.Cookies.Add(Cookie);


                    Response.Redirect("AdminHomeList_View.aspx");
                }

            }
        }
        catch (Exception ex)
        {
            string alertScript = "<script>alert('" + ex.Message + ex.StackTrace + "');</script>";
            Response.Write(alertScript);
        }

    }
}