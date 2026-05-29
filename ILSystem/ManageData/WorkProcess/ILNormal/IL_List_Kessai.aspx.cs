using ILSystem.App_Code.Commons;
using ILSystem.App_Code.BLL.DataCenter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ManageData_WorkProcess_ChangeData_Received_Case_Kessai : System.Web.UI.Page
{
    private DateTimeFormatInfo m_DThai = new CultureInfo("th-TH", false).DateTimeFormat;
    private ulong m_UpdDate = Convert.ToUInt32(DateTime.Now.ToString("yyyyMMdd"));
    private ulong m_UpdTime = Convert.ToUInt32(DateTime.Now.ToString("HHmmss"));

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack)
            return;

        Search_Data();
    }

    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView1.PageIndex = e.NewPageIndex;
        GridView1.DataSource = (DataSet)Session["ds_grid"];
        GridView1.DataBind();
    }

    protected void btn_search_Click(object sender, EventArgs e)
    {
        Search_Data();
    }

    async void Search_Data()
    {
        E_error.Text = "";
        string sqlwhere = "";
        if (E_idno.Text.Trim() != "")
        {
            sqlwhere += "and cg.IDCard = '" + E_idno.Text.Trim() + "' ";
        }
        if (E_appno.Text.Trim() != "")
        {
            sqlwhere += "and p1apno = '" + E_appno.Text.Trim() + "' ";
        }

        ILDataCenter busobj = new ILDataCenter();
        UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
        busobj.UserInfomation = m_userInfo;
        DataSet DS = new DataSet();

        Mem_User.Text = m_userInfo.Username.ToUpper().Trim();

        EB_Service.DAL.DataCenter MSSQL = new EB_Service.DAL.DataCenter();

        var rs = await MSSQL.GetDataset<DataSet>($@" select cg.IDCard as IDNO, 
            p1brn as Brn, p1apno as App_No,
            SUBSTRING(CAST(p1apdt AS nvarchar), 7, 2) + '/' + SUBSTRING(CAST(p1apdt  AS nvarchar), 5, 2) + '/' + SUBSTRING(CAST(p1apdt  AS nvarchar), 1, 4) as App_Date,
            gc.DescriptionTHAI + trim(trim(NameInTHAI) + ' ' + trim(SurnameInTHAI)) as Name, p1kusr as Key_Step1_by,
            w5cusr as I_Type,
            case when w5fvto = 'Y' then w5ousr else '' end I_TO,
            case when w5fvth = 'Y' then w5husr else '' end I_TH,
            case when w5fvtm = 'Y' then w5musr else '' end I_TM,
            case when w5fvte = 'Y' then w5eusr else '' end I_TE,
            m13cru as I_JUD, 
            case when trim(SUBSTRING(CAST(p1fill as nvarchar),26,2)) <> '' then p1crcd else '' end as I_TCL, 
            w5caus as K_Type, 
            case when w5fvto = 'Y' then w5oaus else '' end K_TO,
            case when w5fvth = 'Y' then w5haus else '' end K_TH,
            case when w5fvtm = 'Y' then w5maus else '' end K_TM,
            case when w5fvte = 'Y' then w5eaus else '' end K_TE,
            m13aus as K_JUD, 
            '' as K_TCL, 
            case when(SUBSTRING(CAST(p1fill as nvarchar), 25, 1) = '3') and(trim(SUBSTRING(CAST(p1fill as nvarchar), 26, 2)) <> '') then 'KESSAI'
            when(SUBSTRING(CAST(p1fill as nvarchar), 25, 1) = '3') and(trim(SUBSTRING(CAST(p1fill as nvarchar), 26, 2)) = '') then 'TCL0' else '' end as Status, 
            p1resn as Pending
            from AS400DB01.ILOD0001.ilms01 WITH (NOLOCK)
            left join CUSTOMERDB01.CustomerInfo.CustomerGeneral cg WITH(NOLOCK) on (CAST(p1csno as nvarchar) = cg.CISNumber)
            left join GeneralDB01.GeneralInfo.GeneralCenter gc WITH(NOLOCK) on (CAST(cg.TitleID as nvarchar) = gc.ID and gc.[Type] = 'TitleID')
            left join AS400DB01.ILOD0001.ilwk05 on(p1brn = w5brn and p1apno = w5apno)
            left join  AS400DB01.CSOD0001.csms13 on(m13app = 'IL' and m13csn = p1csno and m13brn = p1brn and m13apn = p1apno)
            where CAST(p1brn as nvarchar)= '{m_userInfo.BranchApp.ToString()}' and p1appt = '01' and
            SUBSTRING(CAST(p1fill as nvarchar), 25, 1) in ('3') and p1aprj in ('MI', 'PD') 
             {sqlwhere.ToString().Trim()} 
            order by p1apno desc ", CommandType.Text);

        DS = rs.data.Tables.Count > 0 ? rs.data : new DataSet();

        //DS = busobj.RetriveAsDataSet("select m00idn as IDNO, " +
        //    "p1brn as Brn, p1apno as App_No, " +
        //    "substr(p1apdt,7,2)||'/'||substr(p1apdt,5,2)||'/'||substr(p1apdt,1,4) as App_Date, " +
        //    "gnb2td||trim(trim(m00tnm)||' '||trim(m00tsn)) as Name, p1kusr as Key_Step1_by, " +
        //    "w5cusr as I_Type, " +
        //    "case when w5fvto = 'Y' then w5ousr else '' end I_TO, " +
        //    "case when w5fvth = 'Y' then w5husr else '' end I_TH, " +
        //    "case when w5fvtm = 'Y' then w5musr else '' end I_TM, " +
        //    "case when w5fvte = 'Y' then w5eusr else '' end I_TE, " +
        //    "m13cru as I_JUD, " +
        //    "case when trim(substr(p1fill,26,2)) <> '' then p1crcd else '' end as I_TCL, " +
        //    "w5caus as K_Type, " +
        //    "case when w5fvto = 'Y' then w5oaus else '' end K_TO, " +
        //    "case when w5fvth = 'Y' then w5haus else '' end K_TH, " +
        //    "case when w5fvtm = 'Y' then w5maus else '' end K_TM, " +
        //    "case when w5fvte = 'Y' then w5eaus else '' end K_TE, " +
        //    "m13aus as K_JUD, " +
        //    "'' as K_TCL, " +
        //    "case when (substr(p1fill,25,1) = '3') and (trim(substr(p1fill,26,2)) <> '') then 'KESSAI' " +
        //    "when (substr(p1fill,25,1) = '3') and (trim(substr(p1fill,26,2)) = '') then 'TCL0' else '' end as Status, " +
        //    "p1resn as Pending " +
        //    "from ilms01 " +
        //    "left join csms00 on(p1csno = m00csn and m00sts = '') " +
        //    "left join gnmb20 on(m00ttl = gnb2tc) " +
        //    "left join ilwk05 on(p1brn = w5brn and p1apno = w5apno) " +
        //    "left join csms13 on(m13app = 'IL' and m13csn = p1csno and m13brn = p1brn and m13apn = p1apno) " +
        //    "where p1brn=" + m_userInfo.BranchApp.ToString() + " and p1appt = '01' and " +
        //    "substr(p1fill,25,1) in ('3') and p1aprj in ('MI','PD') " +
        //    "" + sqlwhere.ToString().Trim() + " " +
        //    "order by p1apno desc ");

        Session["ds_grid"] = DS;
        if (DS.Tables.Count == 0)
        {
            GridView1.DataSource = DS.Tables.Add();
            GridView1.DataBind();
            if (GridView1.Rows.Count == 0)
            {
                E_error.Text = "Data not found";
                MSSQL.CloseConnectSQL();
                return;
            }
        }
        else
        {
            GridView1.DataSource = DS;
            GridView1.DataBind();
        }
        MSSQL.CloseConnectSQL();
    }

    protected void GridView1_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        DataSet ds_grid = (DataSet)Session["ds_grid"];
        DataRow dr = ds_grid.Tables[0].Rows[(GridView1.PageIndex * Convert.ToInt16(GridView1.PageSize)) + e.NewSelectedIndex];

        E_error.Text = "";
        if ((dr[5].ToString().ToUpper().Trim() == Mem_User.Text.Trim()) ||
           (dr[6].ToString().ToUpper().Trim() == Mem_User.Text.Trim()) || (dr[7].ToString().ToUpper().Trim() == Mem_User.Text.Trim()) ||
           (dr[8].ToString().ToUpper().Trim() == Mem_User.Text.Trim()) || (dr[9].ToString().ToUpper().Trim() == Mem_User.Text.Trim()) ||
           (dr[10].ToString().ToUpper().Trim() == Mem_User.Text.Trim()) || (dr[11].ToString().ToUpper().Trim() == Mem_User.Text.Trim()))
        {
            E_error.Text = "User : " + Mem_User.Text.Trim() + " has data on Interview Process. ";
            return;
        }

        Response.Redirect(string.Format("IL_Normal_judgment.aspx?param1={0}&param2={1}&param3={2}&param4={3}"
                                       , dr[0].ToString().Trim(), dr[1].ToString().Trim(), dr[2].ToString().Trim(), dr[20].ToString().Trim()));
    }

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            TableCell cell = new TableCell();
            for (int i = 0; i < e.Row.Cells.Count; i++)
            {
                cell = e.Row.Cells[i];

                cell.Wrap = false;

            }
        }
    }
    protected void btn_clear_Click(object sender, EventArgs e)
    {
        E_idno.Text = "";
        E_appno.Text = "";
    }
}