using EB_Service.DAL;
using ILSystem.App_Code.Commons;
using IBM.Data.DB2.iSeries;
using ILSystem.App_Code.BLL.DataCenter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using EB_Service.Commons;

public partial class ManageData_WorkProcess_VendorProduct : System.Web.UI.Page
{
    private DateTimeFormatInfo m_DThai = new CultureInfo("th-TH", false).DateTimeFormat;
    private ulong m_UpdDate = Convert.ToUInt32(DateTime.Now.ToString("yyyyMMdd", new CultureInfo("th-TH")));
    private ulong m_UpdTime = Convert.ToUInt32(DateTime.Now.ToString("HHmmss", new CultureInfo("th-TH")));
    protected ILDataCenter ilObj = new ILDataCenter();
    protected DataCenter dataCenter = new DataCenter();


    protected string sqlAll = "";
    protected string vendorId = "";
    protected string vendorName = "";
    protected string loanType = "";
    protected string loanTypeName = "";

    protected string Message = "";
    protected string MessageHeadText = "";

    protected string ConfirmSaveMessage = "";
    protected string ConfirmSaveMessageHeadText = "";

    protected string programName = "IL_VENPRO";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Page.IsPostBack)
        {
            return;
        }

        SetDefault();
    }

    #region Default
    protected void SetDefault()
    {
        Session["ds_product_type_select"] = null;
        Session["ds_product_type"] = null;

        txtVendorID.Text = "";
        txtVendorName.Text = "";
        txtLoanType.Text = "";
        txtLoanTypeDesc.Text = "";

        gvProductType.DataSource = null;
        gvProductType.DataBind();

        gvProductTypeSelected.DataSource = null;
        gvProductTypeSelected.DataBind();

        btnAdd.Enabled = false;
        btnDelete.Enabled = false;
    }

    protected void ProductTypeBindData()
    {
        string productTypeSelect = "";
        List<string> productTypeSelectList = new List<string>();

        DataSet dsProductTypeSelect = (DataSet)Session["ds_product_type_select"];
        if (dsProductTypeSelect == null)
        {
            dsProductTypeSelect = LoadProductTypeSelect();
            Session["ds_product_type_select"] = dsProductTypeSelect;
        }

        if (dsProductTypeSelect != null && dsProductTypeSelect.Tables.Count > 0)
        {
            Session["ds_product_type_select"] = dsProductTypeSelect;
            gvProductTypeSelected.DataSource = dsProductTypeSelect;
            gvProductType.DataBind();

            DataTable dt = dsProductTypeSelect.Tables[0];
            foreach (DataRow dr in dt.Rows)
            {
                productTypeSelectList.Add(dr["P13TYP"].ToString().Trim());
            }
            productTypeSelect = string.Join(", ", productTypeSelectList);

            btnDelete.Enabled = true;
        }
        else
        {
            btnDelete.Enabled = false;
        }

        gvProductTypeSelected.DataSource = dsProductTypeSelect;
        gvProductTypeSelected.DataBind();

        DataSet dsProductType = LoadProductType(productTypeSelect);
        Session["ds_product_type"] = dsProductType;
        gvProductType.DataSource = dsProductType;
        gvProductType.DataBind();

        if (dsProductType != null && dsProductType.Tables[0].Rows.Count > 0)
        {
            btnAdd.Enabled = true;
        }
        else
        {
            btnAdd.Enabled = false;
        }
    }

    private DataSet LoadProductType(string productTypeSelect)
    {
        vendorId = txtVendorID.Text;
        DataSet ds = new DataSet();
        UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
        CheckUserSessionTimeout(m_userInfo);
        ilObj.UserInfomation = m_userInfo;

        string sqlWhere = "";
        if (!string.IsNullOrEmpty(productTypeSelect))
        {
            sqlWhere = "AND T40TYP NOT IN ( " + productTypeSelect.Trim() + " )";
        }

        sqlAll = @"SELECT
	                   T40TYP,
	                   T40DES
                   FROM
	                   AS400DB01.ILOD0001.ILTB40 WITH (NOLOCK)
                   WHERE
	                   T40DEL = ''
	                   " + sqlWhere + @"
                   ORDER BY
	                   T40TYP";
        ds = dataCenter.GetDataset<DataTable>(sqlAll, CommandType.Text).Result.data;

        return ds;
    }

    private DataSet LoadProductTypeSelect()
    {
        vendorId = txtVendorID.Text;
        DataSet ds = new DataSet();
        UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
        CheckUserSessionTimeout(m_userInfo);
        ilObj.UserInfomation = m_userInfo;

        sqlAll = @"SELECT
	                   P13TYP,
	                   T40DES
                   FROM
	                   AS400DB01.ILOD0001.ILMS13 WITH (NOLOCK)
                   INNER JOIN AS400DB01.ILOD0001.ILTB40 WITH (NOLOCK)
                   ON	P13TYP = T40TYP
                   WHERE
                        P13DEL <> 'X'
	               AND  P13VEN = " + vendorId;

        ds = dataCenter.GetDataset<DataTable>(sqlAll, CommandType.Text).Result.data;

        return ds;
    }
    #endregion

    #region Popup Vendor
    protected void btnSelectVendorClick(object sender, EventArgs e)
    {
        ddl_popup_SearchBy.SelectedIndex = 0;
        txt_Vendor.Text = "";
        PopupAddVendor.Text = "";
        LoadDataPopup();
        PopupAddVendor.ShowOnPageLoad = true;
    }

    private void LoadDataPopup()
    {
        string sqlwhere = "";

        sqlAll = @"SELECT
	                    DISTINCT P11VEN
	                    ,P10NAM
	                    ,T00LTY
	                    ,T00TNM
                    FROM
	                    AS400DB01.ILOD0001.ILMS10 WITH (NOLOCK)
                    LEFT JOIN
	                    AS400DB01.ILOD0001.ILMS11 WITH (NOLOCK)
                    ON
	                    P10VEN = P11VEN
                    LEFT JOIN
	                    AS400DB01.ILOD0001.ILTB00 WITH (NOLOCK)
                    ON
	                    P11LTY = T00LTY
                    WHERE
	                    P11DEL = ''  ";

        if (ddl_popup_SearchBy.SelectedValue == "V" && txt_Vendor.Text.Trim() != "")
        {
            sqlwhere += " AND P10VEN = " + txt_Vendor.Text.Trim() + "";
        }

        if (ddl_popup_SearchBy.SelectedValue == "D" && txt_Vendor.Text.Trim() != "")
        {
            sqlwhere += " AND P10TNM LIKE '" + txt_Vendor.Text.ToUpper().Trim() + "%' ";
        }

        sqlAll = sqlAll + sqlwhere;

        DataSet DS = new DataSet();
        UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
        CheckUserSessionTimeout(m_userInfo);
        ilObj.UserInfomation = m_userInfo;

        DS = dataCenter.GetDataset<DataTable>(sqlAll, CommandType.Text).Result.data;

        Session["ds_popup"] = DS;
        GridView1.DataSource = DS;
        GridView1.DataBind();

        if (GridView1.Rows.Count == 0)
        {
            dataCenter.CloseConnectSQL();
            return;
        }

        dataCenter.CloseConnectSQL();
        ResetGrid(GridView1, "ds_popup");
    }

    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        GridView1.PageIndex = e.NewPageIndex;
        GridView1.DataSource = (DataSet)Session["ds_popup"];
        GridView1.DataBind();
    }

    protected void GridView1_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        DataSet ds_grid = (DataSet)Session["ds_popup"];
        DataRow dr = ds_grid.Tables[0].Rows[(GridView1.PageIndex * Convert.ToInt16(GridView1.PageSize)) + e.NewSelectedIndex];
        txtVendorID.Text = dr[0].ToString().Trim();
        txtVendorName.Text = dr[1].ToString().Trim();
        txtLoanType.Text = dr[2].ToString().Trim();
        txtLoanTypeDesc.Text = dr[3].ToString().Trim();

        Session["ds_product_type_select"] = null;
        Session["ds_product_type"] = null;
        ProductTypeBindData();
        PopupAddVendor.ShowOnPageLoad = false;
        ResetGrid(GridView1, "ds_popup");
    }

    private void ResetGrid(GridView GridView, string ds)
    {
        GridView.PageIndex = 0;
        GridView.DataSource = (DataSet)Session[ds];
        GridView.DataBind();
    }

    protected void btnPopupAddVendorSearchClick(object sender, EventArgs e)
    {
        LoadDataPopup();
    }

    protected void btnPopupAddVendorClearClick(object sender, EventArgs e)
    {
        ddl_popup_SearchBy.SelectedIndex = 0;
        txt_Vendor.Text = "";
        PopupAddVendor.Text = "";
        LoadDataPopup();
    }
    #endregion

    #region Popup Message
    private void SetMessage()
    {
        lblMsg.Text = Message;
        PopupMsg.HeaderText = MessageHeadText;
        PopupMsg.ShowOnPageLoad = true;
    }
    private void SetMessageSuccess()
    {
        lblMsgSuccess.Text = Message;
        PopupMsgSuccess.HeaderText = MessageHeadText;
        PopupMsgSuccess.ShowOnPageLoad = true;
    }

    protected void btnOK_Click(object sender, EventArgs e)
    {
        btnVendor.Focus();
    }
    #endregion

    #region Add/Delete Temp
    protected void CheckBoxSelectAllProductTypeChanged(object sender, EventArgs e)
    {
        CheckBox cbSelectAll = (CheckBox)gvProductType.HeaderRow.FindControl("cbSelectAll");

        foreach (GridViewRow row in gvProductType.Rows)
        {
            CheckBox cbSelext = (CheckBox)row.FindControl("cbSelect");

            if (cbSelectAll.Checked == true)
            {
                cbSelext.Checked = true;
            }
            else
            {
                cbSelext.Checked = false;
            }
        }
    }

    protected void CheckBoxSelectAllProductTypeSelectChanged(object sender, EventArgs e)
    {
        CheckBox cbSelectAll = (CheckBox)gvProductTypeSelected.HeaderRow.FindControl("cbSelectAll");

        foreach (GridViewRow row in gvProductTypeSelected.Rows)
        {
            CheckBox cbSelext = (CheckBox)row.FindControl("cbSelect");

            if (cbSelectAll.Checked == true)
            {
                cbSelext.Checked = true;
            }
            else
            {
                cbSelext.Checked = false;
            }
        }
    }

    protected void btnAddClick(object sender, EventArgs e)
    {
        DataSet ds = (DataSet)Session["ds_product_type_select"];
        DataTable dt = ds.Tables[0];

        int countSelected = 0;
        foreach (GridViewRow gvRow in gvProductType.Rows)
        {
            CheckBox cbSelect = (CheckBox)gvRow.FindControl("cbSelect");
            if (cbSelect != null && cbSelect.Checked)
            {
                string productTypeCode = gvProductType.DataKeys[gvRow.RowIndex].Value.ToString();
                string productTypeDescription = gvRow.Cells[2].Text.Trim();

                DataRow dr = dt.NewRow();
                dr["P13TYP"] = productTypeCode;
                dr["T40DES"] = productTypeDescription;
                dt.Rows.Add(dr);
                countSelected++;
            }
        }

        if (countSelected > 0)
        {
            dt.DefaultView.Sort = "P13TYP";
            dt = dt.DefaultView.ToTable();
            dt.AcceptChanges();

            Session["ds_product_type_select"] = ds;
            ProductTypeBindData();
        }
        else
        {
            MessageHeadText = "Validsate";
            Message = "Please Select Product Type to Add";
            SetMessage();
        }
    }

    protected void btnDeleteClick(object sender, EventArgs e)
    {
        DataSet ds = (DataSet)Session["ds_product_type_select"];
        DataTable dt = ds.Tables[0];
        List<string> productTypeCodeList = new List<string>();

        int countSelected = 0;
        foreach (GridViewRow gvRow in gvProductTypeSelected.Rows)
        {
            CheckBox cbSelect = (CheckBox)gvRow.FindControl("cbSelect");
            if (cbSelect != null && cbSelect.Checked)
            {
                string productTypeCode = gvProductTypeSelected.DataKeys[gvRow.RowIndex].Value.ToString();
                productTypeCodeList.Add(productTypeCode);
                countSelected++;
            }
        }

        if (countSelected > 0)
        {
            foreach (string productTypeCode in productTypeCodeList)
            {
                DataRow[] drProcuctType = dt.Select("P13TYP = '" + productTypeCode + "'");
                foreach (DataRow dr in drProcuctType)
                {
                    if (dr["P13TYP"].ToString().Trim().ToUpper().Contains(productTypeCode.ToUpper()))
                    {
                        dt.Rows.Remove(dr);
                    }
                }
            }

            dt.AcceptChanges();
            Session["ds_product_type_select"] = ds;
            ProductTypeBindData();
        }
        else
        {
            MessageHeadText = "Validsate";
            Message = "Please Select Product Type to Delete";
            SetMessage();
        }
    }
    #endregion

    #region Save/Clear
    protected void btnSave_Click(object sender, EventArgs e)
    {
        string vendorID = txtVendorID.Text.Trim();
        if (string.IsNullOrEmpty(vendorID))
        {
            Message = "Please Select Vendor";
            MessageHeadText = "Validate";
            SetMessage();

            return;
        }

        ConfirmSaveMessageHeadText = "Confirm";
        ConfirmSaveMessage = "Comfirm to Save Vendor Product?";
        SetConfirmSaveMessage();
    }

    protected void SaveVendorProduct()
    {
        List<string> productTypeCodeSelectList = new List<string>();
        foreach (GridViewRow gvRow in gvProductTypeSelected.Rows)
        {
            string productTypeCode = gvProductTypeSelected.DataKeys[gvRow.RowIndex].Value.ToString();
            productTypeCodeSelectList.Add(productTypeCode);
        }

        UserInfo userInfo = (UserInfo)Session["UserInfo"];
        CheckUserSessionTimeout(userInfo);
        ilObj.UserInfomation = userInfo;
        string currentUser = userInfo.Username.ToString();
        string userWorkStation = userInfo.LocalClient;
        vendorId = txtVendorID.Text.Trim();
        loanType = txtLoanType.Text.Trim();

        /*** Comment for Test ***/
        string currentDate = DateTime.Now.ToString("yyyyMMdd", m_DThai);
        string currentTime = DateTime.Now.ToString("HHmmss", m_DThai);
        //string Curtime = "";
        //ilObj.Call_ILSR97("01", "YMD", m_userInfo.BizInit.ToString(), m_userInfo.BranchNo.ToString(), ref Curtime);
        //ilObj.CloseConnectioDAL();
        /************************/

        List<string> sqlList = new List<string>();
        string sql = "";
        string productTypeCodeSelect = string.Join(",", productTypeCodeSelectList);

        #region Delete
        sql = @"UPDATE
                    AS400DB01.ILOD0001.ILMS13
                SET 
                    P13DEL = 'X',
                    P13UPD = " + currentDate + @",
                    P13TIM = " + currentTime + @",
                    P13USR = '" + currentUser + @"',
                    P13PGM = '" + programName + @"',
                    P13DSP = '" + userWorkStation + @"'
                WHERE
                    P13LTY = '" + loanType + @"' 
                AND P13VEN = " + vendorId;

        if (!string.IsNullOrEmpty(productTypeCodeSelect))
        {
            sql += " AND P13TYP NOT IN(" + productTypeCodeSelect + ")";
        }
        sqlList.Add(sql);
        #endregion

        #region Add/Edit
        if (productTypeCodeSelectList.Count > 0)
        {
            //Select for Check Exist Data
            sql = @"SELECT
                    P13RRNO, P13VEN, P13LTY, P13TYP, P13FIL, P13UPD, P13TIM, P13USR, P13PGM, P13DSP, P13DEL
                FROM
                    AS400DB01.ILOD0001.ILMS13 WITH (NOLOCK)
                WHERE
                    P13LTY = '" + loanType + @"'
                AND P13VEN = " + vendorId + @"
                AND P13TYP IN (" + productTypeCodeSelect + ")";

            DataSet ds = new DataSet();
            CheckUserSessionTimeout(userInfo);
            ilObj.UserInfomation = userInfo;
            ds = dataCenter.GetDataset<DataTable>(sql,CommandType.Text).Result.data;
            DataTable dt = new DataTable();
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                dt = ds.Tables[0];
            }

            List<string> productTypeCodeUpdateList = new List<string>();
            List<string> productTypeCodeInsertList = new List<string>();

            if (dt.Rows.Count > 0)
            {
                foreach (string productTypeCode in productTypeCodeSelectList)
                {
                    decimal code = Convert.ToDecimal(productTypeCode);
                    var existData = dt.AsEnumerable().FirstOrDefault(x => x.Field<decimal>("P13TYP") == code);

                    if (existData != null)
                    {
                        productTypeCodeUpdateList.Add(productTypeCode);
                    }
                    else
                    {
                        productTypeCodeInsertList.Add(productTypeCode);
                    }
                }
            }
            else
            {
                productTypeCodeInsertList.Add(productTypeCodeSelect);
            }

            if (productTypeCodeUpdateList.Count > 0)
            {
                string productTypeCodeUpdate = string.Join(",", productTypeCodeUpdateList);

                sql = @"UPDATE
                            AS400DB01.ILOD0001.ILMS13
                        SET
                            P13DEL = '',
                            P13UPD = " + currentDate + @",
                            P13TIM = " + currentTime + @",
                            P13USR = '" + currentUser + @"',
                            P13PGM = '" + programName + @"',
                             P13DSP = '" + userWorkStation + @"'
                        WHERE
                            P13LTY = '" + loanType + @"'
                        AND P13VEN = " + vendorId + @"
                        AND P13TYP in (" + productTypeCodeUpdate + ")";

                sqlList.Add(sql);
            }

            if (productTypeCodeInsertList.Count > 0)
            {
                string productTypeCodeInsert = string.Join(",", productTypeCodeInsertList);

                sql = @"INSERT INTO AS400DB01.ILOD0001.ILMS13
                        (
                           P13TYP,
                           P13LTY,
                           P13VEN,
                           P13UPD,
                           P13TIM,
                           P13USR,
                           P13PGM,
                           P13DSP
                        )             
                           SELECT
                               T40TYP,
                               '" + loanType + @"',
                               " + vendorId + @",
                               " + currentDate + @",
                               " + currentTime + @",
                               '" + currentUser + @"',
                               '" + programName + @"',
                               '" + userWorkStation + @"'
                           FROM
                               AS400DB01.ILOD0001.ILTB40 WITH (NOLOCK)
                           WHERE
                               T40TYP IN (" + productTypeCodeInsert + ")";

                sqlList.Add(sql);
            }
        }
        #endregion

        SaveDB(sqlList);
    }

    private void SaveDB(List<string> sql)
    {
        UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
        CheckUserSessionTimeout(m_userInfo);
        ilObj.UserInfomation = m_userInfo;
        iDB2Command cmd = new iDB2Command();
        //if (dataCenter.SqlCon.State != ConnectionState.Open)
        //    dataCenter.OpenConnectSQL();
        //dataCenter.Sqltr = dataCenter.SqlCon.BeginTransaction();

        try
        {
            foreach (var sqlCommand in sql)
            {
                cmd.CommandText = sqlCommand;
                int result = dataCenter.Execute(cmd.CommandText,CommandType.Text, true).Result.afrows;
                if (result == -1)
                {
                    dataCenter.RollbackMssql();
                    Message = "Save Product Type Not Complete.";
                    SetMessage();
                    return;
                }
                dataCenter.CommitMssql();
            }

            Message = "Save Product Type Complete.";
            SetMessageSuccess();

            Session["ds_product_type_select"] = null;
            Session["ds_product_type"] = null;
            ProductTypeBindData();
        }
        catch (Exception ex)
        {
            dataCenter.RollbackMssql();
            Message = "Save Product Type Not Complete";
            SetMessage();
        }
        finally
        {
            dataCenter.CloseConnectSQL();
            cmd.Parameters.Clear();
        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        SetDefault();
    }
    #endregion

    #region Popup Confirm Save
    protected void SetConfirmSaveMessage()
    {
        PopupConfirmSave.HeaderText = ConfirmSaveMessageHeadText;
        lblPopupConfirmSaveMessage.Text = ConfirmSaveMessage;
        PopupConfirmSave.ShowOnPageLoad = true;
    }

    protected void btnPopupConfirmSaveOK_Click(object sender, EventArgs e)
    {
        SaveVendorProduct();
    }
    #endregion
    private void PopupMsgCenter()
    {

        //PopupMsg.PopupHorizontalAlign = DevExpress.Web.ASPxClasses.PopupHorizontalAlign.WindowCenter;
        //PopupMsg.PopupVerticalAlign = DevExpress.Web.ASPxClasses.PopupVerticalAlign.WindowCenter;
        //PopupConfirm.PopupHorizontalAlign = DevExpress.Web.ASPxClasses.PopupHorizontalAlign.WindowCenter;
        //PopupConfirm.PopupVerticalAlign = DevExpress.Web.ASPxClasses.PopupVerticalAlign.WindowCenter;
        //PopupConfirmDelete.PopupHorizontalAlign = DevExpress.Web.ASPxClasses.PopupHorizontalAlign.WindowCenter;
        //PopupConfirmDelete.PopupVerticalAlign = DevExpress.Web.ASPxClasses.PopupVerticalAlign.WindowCenter;
        PopupMsgSuccess.PopupHorizontalAlign = DevExpress.Web.ASPxClasses.PopupHorizontalAlign.WindowCenter;
        PopupMsgSuccess.PopupVerticalAlign = DevExpress.Web.ASPxClasses.PopupVerticalAlign.WindowCenter;

    }

    protected void CheckUserSessionTimeout(UserInfo userInfo)
    {
        if (userInfo == null)
        {
            Utility.WriteLogString("VendorProduct Session_Removed ==> ");

            Session.RemoveAll();
            Session.Abandon();
            FormsAuthentication.SignOut();
            Response.Redirect(FormsAuthentication.LoginUrl);
        }
        else
        {
            return;
        }
    }
}