using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using CrystalDecisions.Web;
using IBM.Data.DB2.iSeries;
using ILSystem.App_Code.BLL.DataCenter;
using ILSystem.App_Code.Commons;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ILSystem.ManageData.WorkProcess.Report.Report_DailyApplicationNew.REPORT
{
    public partial class reportDaliyApplicationNew : System.Web.UI.Page
    {
        protected ILDataCenter ilObj = new ILDataCenter();
        ReportDocument rpt = new ReportDocument();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
            {
                return;
            }

            crpDaliyApplicationNew.ToolPanelView = ToolPanelViewType.None;
        }
        protected void Page_PreInit(object sender, EventArgs e)
        {
            iDB2Command cmd = new iDB2Command();
            ILDataSubroutine dataSubroutine = new ILDataSubroutine();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            ilObj.UserInfomation = m_userInfo;
            string textGNSRCONM = "";
            //call procedures GNSRCONM
            dataSubroutine.CALL_GNSRCONM("E", "F", "0", ref textGNSRCONM);

            crpDaliyApplicationNew.RefreshReport();

            ParameterFields paramFields = new ParameterFields();
            ParameterField pfItemYr = new ParameterField();

            pfItemYr.ParameterFieldName = "FormNo";

            ParameterDiscreteValue dcItemYr = new ParameterDiscreteValue();

            dcItemYr.Value = textGNSRCONM;

            pfItemYr.CurrentValues.Add(dcItemYr);

            paramFields.Add(pfItemYr);

            crpDaliyApplicationNew.ParameterFieldInfo = paramFields;


            DataSet dsList = (DataSet)Session["ds_gvListData"];
            rpt.Load(Server.MapPath("rpDaliyApplicationNew.rpt"));
            dsList.Tables[0].TableName = "dtListData";

            //rpt.SetDataSource(dsCall_GNSRCONM);
            rpt.SetDataSource(dsList);
            crpDaliyApplicationNew.ReportSource = rpt;


        }
    }
}