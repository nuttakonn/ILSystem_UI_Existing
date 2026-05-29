using EB_Service.DAL;
using IBM.Data.DB2.iSeries;
using ILSystem.App_Code.BLL.DataCenter;
using ILSystem.App_Code.Commons;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ILSystem.ManageData.WorkProcess.Campaign
{
    public partial class CampaignSearchVendor : System.Web.UI.Page
    {
        protected DateTimeFormatInfo m_DThai = new CultureInfo("th-TH", false).DateTimeFormat;
        protected ulong m_UpdDate = Convert.ToUInt32(DateTime.Now.ToString("yyyyMMdd", new CultureInfo("th-TH")));
        protected ulong m_UpdTime = Convert.ToUInt32(DateTime.Now.ToString("HHmmss", new CultureInfo("th-TH")));
        protected ILDataCenter ilObj = new ILDataCenter();
        protected DataCenter dataCenter = new DataCenter();

        protected string SqlAll = "";
        protected string Msg = "";
        protected string MsgHText = "";
        protected string checkMode = "";

        protected string sqlBetween = "";
        protected string sqlCondition = "";
        protected string sqlChooseCampaign = "";
        protected string sqlRank = "";
        protected string rankVendor = "";


        protected int startDateNews = 0;
        protected int endDateNews = 0;
        protected int closingDateNews = 0;

        protected void Page_Load(object sender, EventArgs e)
        {

            if (Page.IsPostBack)
            {
                //SetSelectButton();

                return;
            }
            DEFAULT_CHB();
            DISIBLE_BOX_CAMPAIGN();
            DISIBLE_BOX_PRODUCT();
            //DISIBLE_BOX_VENDOR();
            DISIBLE_BOX_Note();

            btnMainSearch.Enabled = true;
            btnMainDetail.Enabled = false;
            //rdbAllBranch.Enabled = false;
            //rdbAllMybranch.Checked = true;

            CLEAR_LIST_CAMPAIGN();

            txtTitleCampaign.Text = "";
            Session["dt_Popup_Vendorlistselected"] = null;

            LoaddataFromgvselectlistvendor();
            PopupAlertCenter();
        }


        #region  Function show popup alert
        private void PopupAlertCenter()
        {
            PopupAlertApp.PopupHorizontalAlign = DevExpress.Web.ASPxClasses.PopupHorizontalAlign.WindowCenter;
            PopupAlertApp.PopupVerticalAlign = DevExpress.Web.ASPxClasses.PopupVerticalAlign.WindowCenter;
            popupAlert.PopupHorizontalAlign = DevExpress.Web.ASPxClasses.PopupHorizontalAlign.WindowCenter;
            popupAlert.PopupVerticalAlign = DevExpress.Web.ASPxClasses.PopupVerticalAlign.WindowCenter;
            Popup_ProductType.PopupHorizontalAlign = DevExpress.Web.ASPxClasses.PopupHorizontalAlign.WindowCenter;
            Popup_ProductType.PopupVerticalAlign = DevExpress.Web.ASPxClasses.PopupVerticalAlign.WindowCenter;
            Popup_ProductCode.PopupHorizontalAlign = DevExpress.Web.ASPxClasses.PopupHorizontalAlign.WindowCenter;
            Popup_ProductCode.PopupVerticalAlign = DevExpress.Web.ASPxClasses.PopupVerticalAlign.WindowCenter;
            Popup_Brand.PopupHorizontalAlign = DevExpress.Web.ASPxClasses.PopupHorizontalAlign.WindowCenter;
            Popup_Brand.PopupVerticalAlign = DevExpress.Web.ASPxClasses.PopupVerticalAlign.WindowCenter;
            Popup_Vendor.PopupHorizontalAlign = DevExpress.Web.ASPxClasses.PopupHorizontalAlign.WindowCenter;
            Popup_Vendor.PopupVerticalAlign = DevExpress.Web.ASPxClasses.PopupVerticalAlign.WindowCenter;
            Popup_Model.PopupHorizontalAlign = DevExpress.Web.ASPxClasses.PopupHorizontalAlign.WindowCenter;
            Popup_Model.PopupVerticalAlign = DevExpress.Web.ASPxClasses.PopupVerticalAlign.WindowCenter;
            Popup_ProductItem.PopupHorizontalAlign = DevExpress.Web.ASPxClasses.PopupHorizontalAlign.WindowCenter;
            Popup_ProductItem.PopupVerticalAlign = DevExpress.Web.ASPxClasses.PopupVerticalAlign.WindowCenter;
            PopupMsg.PopupHorizontalAlign = DevExpress.Web.ASPxClasses.PopupHorizontalAlign.WindowCenter;
            PopupMsg.PopupVerticalAlign = DevExpress.Web.ASPxClasses.PopupVerticalAlign.WindowCenter;

        }
        #endregion

        #region Function control form on change
        private void DEFAULT_CHB()
        {
            btnMainDetail.Enabled = false;
            DATA_ILMS16();
            CLEAR_LIST_CAMPAIGN();
            DISIBLE_BOX_CAMPAIGN();
            DISIBLE_BOX_PRODUCT();
            ENABLE_BOX_VENDOR();
            foreach (ListItem itemCampaign in chbCampaign.Items)
            {
                itemCampaign.Selected = false;
            }
            foreach (ListItem itemProduct in chbProduct.Items)
            {
                itemProduct.Selected = false;
            }
            foreach (ListItem itemProduct in chbVendor.Items)
            {
                itemProduct.Selected = true;
            }
        }
        protected void ONCHANGE_CHB_CAMPAIGN(object sender, EventArgs e)
        {
            btnMainDetail.Enabled = false;
            if (chbCampaign.SelectedIndex == 0)
            {
                CLEAR_LIST_CAMPAIGN();
                ENABLE_BOX_CAMPAIGN();
                DISIBLE_BOX_PRODUCT();
                DISIBLE_BOX_VENDOR();
                foreach (ListItem itemProduct in chbProduct.Items)
                {
                    itemProduct.Selected = false;
                }
                foreach (ListItem itemVendor in chbVendor.Items)
                {
                    itemVendor.Selected = false;
                }
            }
            else
            {
                CLEAR_LIST_CAMPAIGN();
                DISIBLE_BOX_CAMPAIGN();
                DISIBLE_BOX_PRODUCT();
                DISIBLE_BOX_VENDOR();
            }
        }
        protected void ONCHANGE_CHB_PRODUCT(object sender, EventArgs e)
        {
            btnMainDetail.Enabled = false;
            if (chbProduct.SelectedIndex == 0)
            {
                CLEAR_LIST_CAMPAIGN();
                DISIBLE_BOX_CAMPAIGN();
                ENABLE_BOX_PRODUCT();
                DISIBLE_BOX_VENDOR();
                foreach (ListItem itemCampaign in chbCampaign.Items)
                {
                    itemCampaign.Selected = false;
                }
                foreach (ListItem itemVendor in chbVendor.Items)
                {
                    itemVendor.Selected = false;
                }
            }
            else
            {
                CLEAR_LIST_CAMPAIGN();
                DISIBLE_BOX_CAMPAIGN();
                DISIBLE_BOX_PRODUCT();
                DISIBLE_BOX_VENDOR();
            }
        }
        protected void ONCHANGE_CHB_VENDOR(object sender, EventArgs e)
        {
            btnMainDetail.Enabled = false;
            if (chbVendor.SelectedIndex == 0)
            {
                DATA_ILMS16();
                CLEAR_LIST_CAMPAIGN();
                DISIBLE_BOX_CAMPAIGN();
                DISIBLE_BOX_PRODUCT();
                ENABLE_BOX_VENDOR();
                foreach (ListItem itemCampaign in chbCampaign.Items)
                {
                    itemCampaign.Selected = false;
                }
                foreach (ListItem itemProduct in chbProduct.Items)
                {
                    itemProduct.Selected = false;
                }
            }
            else
            {
                CLEAR_LIST_CAMPAIGN();
                DISIBLE_BOX_CAMPAIGN();
                DISIBLE_BOX_PRODUCT();
                DISIBLE_BOX_VENDOR();
            }
        }

        private void DISIBLE_BOX_CAMPAIGN()
        {
            ListItem campaignStatusCampaignNew = campaignStatusCampaign.Items.FindByValue("ALL");
            campaignStatusCampaignNew.Selected = true;
            campaignID.Enabled = false;
            campaingName.Enabled = false;
            campaignStatusCampaign.Enabled = false;
            startDate.Enabled = false;
            CalendarExtender1.Enabled = false;
            calendarStart.Enabled = false;
            endDate.Enabled = false;
            CalendarExtender2.Enabled = false;
            calendarEnd.Enabled = false;
            closingDate.Enabled = false;
            CalendarExtender3.Enabled = false;
            calendarClosing.Enabled = false;
            serachCampaign.Enabled = false;

            campaignID.Text = "";
            campaingName.Text = "";

            startDate.Text = "";
            endDate.Text = "";
            closingDate.Text = "";

        }
        private void ENABLE_BOX_CAMPAIGN()
        {
            campaignID.Enabled = true;
            campaingName.Enabled = true;
            campaignStatusCampaign.Enabled = true;
            //ListItem campaignStatusCampaignAll = campaignStatusCampaign.Items.FindByValue("ALL");
            //campaignStatusCampaignAll.Selected = true;
            //ListItem campaignStatusCampaignNew = campaignStatusCampaign.Items.FindByValue("N");
            //campaignStatusCampaignNew.Enabled = true;
            //ListItem campaignStatusCampaignX = campaignStatusCampaign.Items.FindByValue("X");
            //campaignStatusCampaignX.Enabled = true;
            //ListItem campaignStatusCampaignA = campaignStatusCampaign.Items.FindByValue("A");
            //campaignStatusCampaignA.Enabled = true;

            startDate.Enabled = true;
            CalendarExtender1.Enabled = true;
            calendarStart.Enabled = true;
            endDate.Enabled = true;
            CalendarExtender2.Enabled = true;
            calendarEnd.Enabled = true;
            closingDate.Enabled = true;
            CalendarExtender3.Enabled = true;
            calendarClosing.Enabled = true;
            serachCampaign.Enabled = true;
        }
        private void DISIBLE_BOX_PRODUCT()
        {


            productType.Enabled = false;
            serachProductType.Enabled = false;
            typeName.Enabled = false;
            productCode.Enabled = false;
            searchProductCode.Enabled = false;
            codeName.Enabled = false;
            brandTxt.Enabled = false;
            searchBranchTxt.Enabled = false;
            brandName.Enabled = false;
            modelTxt.Enabled = false;
            searchModel.Enabled = false;
            modelName.Enabled = false;
            productItem.Enabled = false;
            productItemDes.Enabled = false;
            searchProductItem.Enabled = false;
            productType.Text = "";
            typeName.Text = "";
            productCode.Text = "";
            codeName.Text = "";
            brandTxt.Text = "";
            brandName.Text = "";
            modelTxt.Text = "";
            modelName.Text = "";
            productItem.Text = "";
            productItemDes.Text = "";
        }
        private void ENABLE_BOX_PRODUCT()
        {


            productType.Enabled = true;
            serachProductType.Enabled = true;
            typeName.Enabled = true;
            productCode.Enabled = true;
            searchProductCode.Enabled = true;
            codeName.Enabled = true;
            brandTxt.Enabled = true;
            searchBranchTxt.Enabled = true;
            brandName.Enabled = true;
            modelTxt.Enabled = true;
            searchModel.Enabled = true;
            modelName.Enabled = true;
            productItem.Enabled = true;
            productItemDes.Enabled = true;
            searchProductItem.Enabled = true;
        }
        private void DISIBLE_BOX_VENDOR()
        {

            //ListItem CampaigStatusAll = CampaigStatus.Items.FindByValue("ALL");
            //CampaigStatusAll.Selected = true;
            //ListItem CampaigStatusAlls = CampaigStatus.Items.FindByValue("ALL");
            //CampaigStatusAlls.Enabled = false;
            //ListItem CampaigStatusNew = CampaigStatus.Items.FindByValue("N");
            //CampaigStatusNew.Enabled = false;
            //ListItem CampaigStatusX = CampaigStatus.Items.FindByValue("X");
            //CampaigStatusX.Enabled = false;
            //ListItem CampaigStatusA = CampaigStatus.Items.FindByValue("A");
            //CampaigStatusA.Enabled = false;
            vendorCode.Text = "";
            vendorName.Text = "";
            odTxt.Text = "";
            wqTxt.Text = "";
            oldVendorCode.Text = "";
            ddlRank.Items.Clear();
            //CampaigStatus.Enabled = false;
            searchVendor.Enabled = false;
            vendorCode.Enabled = false;
            vendorName.Enabled = false;
            odTxt.Enabled = false;
            wqTxt.Enabled = false;
            oldVendorCode.Enabled = false;
            ddlRank.Enabled = false;
            //startDateRank.Text = "";
            //endDateRank.Text = "";
            //startDateRank.Enabled = false;
            //endDateRank.Enabled = false;
            //calendarStartRank.Enabled = false;
            //calendarEndRank.Enabled = false;
        }
        private void ENABLE_BOX_VENDOR()
        {

            //ListItem CampaigStatusAll = CampaigStatus.Items.FindByValue("ALL");
            //CampaigStatusAll.Selected = true;
            //ListItem CampaigStatusAlls = CampaigStatus.Items.FindByValue("ALL");
            //CampaigStatusAlls.Enabled = true;
            //ListItem CampaigStatusNew = CampaigStatus.Items.FindByValue("N");
            //CampaigStatusNew.Enabled = true;
            //ListItem CampaigStatusX = CampaigStatus.Items.FindByValue("X");
            //CampaigStatusX.Enabled = true;
            //ListItem CampaigStatusA = CampaigStatus.Items.FindByValue("A");
            //CampaigStatusA.Enabled = true;

            vendorCode.Enabled = true;
            vendorName.Enabled = true;
            odTxt.Enabled = true;
            wqTxt.Enabled = true;
            oldVendorCode.Enabled = true;
            //CampaigStatus.Enabled = true;
            searchVendor.Enabled = true;
            ddlRank.Enabled = true;
            //startDateRank.Enabled = true;
            //endDateRank.Enabled = true;
            //calendarStartRank.Enabled = true;
            //calendarEndRank.Enabled = true;

        }
        private void DISIBLE_BOX_Note()
        {
            //searchNote.Enabled = false;
            //closeNote.Enabled = false;
        }
        #endregion

        #region Function about select campaign (FROM CAMPAIGN)
        protected void TEXT_CHANGE_CAMPAIGN(object sender, EventArgs e)
        {
            if (campaignID.Text == "")
            {
                campaingName.Text = "";
            }
        }
        protected void CLICK_SEARCH_CAMPAIGN_POPUP(object sender, EventArgs e)
        {
            popupCampaign();
        }
        protected void CLICK_SEARCH_CAMPAIGN(object sender, EventArgs e)
        {
            popupCampaign();
            Popup_Campaign.ShowOnPageLoad = true;

        }
        protected void CLEAR_POPUP_CAMPAIGN(object sender, EventArgs e)
        {
            ddlSearchCampaign.SelectedIndex = 0;
            txtSearchCampaign.Text = "";
            popupCampaign();
        }
        protected void campaign_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gv_Campaign.PageIndex = e.NewPageIndex;
            gv_Campaign.DataSource = (DataSet)Session["ds_gvCampaign"];
            gv_Campaign.DataBind();
        }
        protected void campaign_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            DataSet ds_campaign = (DataSet)Session["ds_gvCampaign"];
            DataRow drCampaign = ds_campaign.Tables[0].Rows[(gv_Campaign.PageIndex * Convert.ToInt16(gv_Campaign.PageSize)) + e.NewSelectedIndex];
            campaignID.Text = drCampaign[0].ToString().Trim();
            campaingName.Text = drCampaign[1].ToString().Trim();

            Popup_Campaign.ShowOnPageLoad = false;

            return;
        }
        private void popupCampaign()
        {
            string sqlwhere = "";
            if (productType.Text != "")
            {
                SqlAll = "SELECT C01CMP, C01CNM FROM AS400DB01.ILOD0001.ILCP01 WITH (NOLOCK) WHERE C01CMP LIKE '" + productType.Text.Trim() + "%' AND  C01LTY = '01'";
            }
            else
            {
                SqlAll = "SELECT C01CMP, C01CNM FROM AS400DB01.ILOD0001.ILCP01 WITH (NOLOCK) WHERE C01LTY = '01'";
            }


            if (ddlSearchCampaign.SelectedValue == "CCP" && txtSearchCampaign.Text.Trim() != "")
            {
                sqlwhere += " AND CAST(C01CMP as nvarchar) = '" + txtSearchCampaign.Text.Trim() + "' AND C01LTY = '01' ORDER BY C01CMP ";
            }
            else if (ddlSearchCampaign.SelectedValue == "DCP" && txtSearchCampaign.Text.Trim() != "")
            {
                sqlwhere += " AND C01CNM like '" + txtSearchCampaign.Text.ToUpper().Trim() + "%' AND C01LTY = '01' ORDER BY C01CMP ";
            }
            else
            {
                sqlwhere += " ORDER BY C01CMP ";
            }
            SqlAll = SqlAll + sqlwhere;

            DataSet DS = new DataSet();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            CheckUserSessionTimeout(m_userInfo);
            ilObj.UserInfomation = m_userInfo;

            DS = dataCenter.GetDataset<DataTable>(SqlAll, CommandType.Text).Result.data;
            Session["ds_gvCampaign"] = DS;
            gv_Campaign.DataSource = DS;
            gv_Campaign.DataBind();

            if (gv_Campaign.Rows.Count == 0)
            {
                dataCenter.CloseConnectSQL();
                return;
            }
            dataCenter.CloseConnectSQL();
        }
        #endregion

        #region Function about select product type (FROM PRODUCT)
        protected void TEXT_CHANGE_PRODUCT_TYPE(object sender, EventArgs e)
        {
            if (productType.Text == "")
            {
                typeName.Text = "";
            }
        }
        protected void CLICK_SEARCH_PRODUCT_TYPE_POPUP(object sender, EventArgs e)
        {
            popupProductType();
        }
        protected void CLICK_SELECT_PRODUCT_TYPE(object sender, EventArgs e)
        {
            popupProductType();
            Popup_ProductType.ShowOnPageLoad = true;

        }
        protected void CLEAR_POPUP_PRODUCTTYPE(object sender, EventArgs e)
        {
            ddlSearchProducttype.SelectedIndex = 0;
            txtSearchProducttype.Text = "";
            popupProductType();
        }
        protected void productType_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gv_ProductType.PageIndex = e.NewPageIndex;
            gv_ProductType.DataSource = (DataSet)Session["ds_gvProductType"];
            gv_ProductType.DataBind();
        }
        protected void productType_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            DataSet ds_productType = (DataSet)Session["ds_gvProductType"];
            DataRow drProduct = ds_productType.Tables[0].Rows[(gv_ProductType.PageIndex * Convert.ToInt16(gv_ProductType.PageSize)) + e.NewSelectedIndex];
            productType.Text = drProduct[0].ToString().Trim();
            typeName.Text = drProduct[1].ToString().Trim();

            Popup_ProductType.ShowOnPageLoad = false;

            return;
        }
        private void popupProductType()
        {
            string sqlwhere = "";
            if (productType.Text != "")
            {
                SqlAll = "SELECT T40TYP, T40DES FROM AS400DB01.ILOD0001.ILTB40WITH (NOLOCK) WHERE T40TYP LIKE '" + productType.Text.Trim() + "%'";
            }
            else
            {
                SqlAll = "SELECT T40TYP, T40DES FROM ILTB40 WITH (NOLOCK) WHERE T40DEL = '' ";
            }


            if (ddlSearchProducttype.SelectedValue == "CPT" && txtSearchProducttype.Text.Trim() != "")
            {
                sqlwhere += " AND CAST(T40TYP as nvarchar) = '" + txtSearchProducttype.Text.Trim() + "' AND T40DEL = '' ORDER BY T40TYP ";
            }
            else if (ddlSearchProducttype.SelectedValue == "DPT" && txtSearchProducttype.Text.Trim() != "")
            {
                sqlwhere += " AND T40DES like '" + txtSearchProducttype.Text.ToUpper().Trim() + "%' AND T40DEL = '' ORDER BY T40TYP ";
            }
            else
            {
                sqlwhere += " ORDER BY T40TYP ";
            }
            SqlAll = SqlAll + sqlwhere;

            DataSet DS = new DataSet();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            CheckUserSessionTimeout(m_userInfo);
            ilObj.UserInfomation = m_userInfo;

            DS = dataCenter.GetDataset<DataTable>(SqlAll, CommandType.Text).Result.data;
            Session["ds_gvProductType"] = DS;
            gv_ProductType.DataSource = DS;
            gv_ProductType.DataBind();

            if (gv_ProductType.Rows.Count == 0)
            {
                dataCenter.CloseConnectSQL();
                return;
            }
            dataCenter.CloseConnectSQL();
        }
        #endregion

        #region Function about select product code (FROM PRODUCT)
        protected void TEXT_CHANGE_PRODUCT_CODE(object sender, EventArgs e)
        {
            if (productCode.Text == "")
            {
                codeName.Text = "";
            }
        }
        protected void CLICK_SEARCH_PRODUCT_CODE(object sender, EventArgs e)
        {
            popupProductCode();
        }
        protected void CLICK_SELECT_PRODUCT_CODE(object sender, EventArgs e)
        {
            popupProductCode();
            Popup_ProductCode.ShowOnPageLoad = true;

        }
        protected void CLEAR_POPUP_PRODUCTCODE(object sender, EventArgs e)
        {
            ddlSearchProductCode.SelectedIndex = 0;
            txtSearchProductCode.Text = "";
            popupProductCode();
        }
        protected void productCode_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gv_ProductCode.PageIndex = e.NewPageIndex;
            gv_ProductCode.DataSource = (DataSet)Session["ds_gvProductCode"];
            gv_ProductCode.DataBind();
        }
        protected void productCode_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            DataSet ds_productCode = (DataSet)Session["ds_gvProductCode"];
            DataRow drProductCode = ds_productCode.Tables[0].Rows[(gv_ProductCode.PageIndex * Convert.ToInt16(gv_ProductCode.PageSize)) + e.NewSelectedIndex];
            productCode.Text = drProductCode[1].ToString().Trim();
            codeName.Text = drProductCode[2].ToString().Trim();
            Popup_ProductCode.ShowOnPageLoad = false;

            return;
        }
        private void popupProductCode()
        {
            string sqlwhere = "";
            if (productType.Text != "")
            {
                SqlAll = "SELECT T41TYP, T41COD, T41DES FROM AS400DB01.ILOD0001.ILTB41 WITH (NOLOCK) WHERE T41COD LIKE'" + productCode.Text + "%' AND T41TYP = " + productType.Text + "";
            }
            else
            {
                SqlAll = "SELECT T41TYP, T41COD, T41DES FROM AS400DB01.ILOD0001.ILTB41 WITH (NOLOCK) WHERE T41COD LIKE'" + productCode.Text + "%'";
            }



            if (ddlSearchProductCode.SelectedValue == "CPC" && txtSearchProductCode.Text.Trim() != "")
            {
                sqlwhere += " AND CAST(T41COD as nvarchar) = '" + txtSearchProductCode.Text.Trim() + "' AND T41DEL = '' ORDER BY T41TYP";
            }
            else if (ddlSearchProductCode.SelectedValue == "DPC" && txtSearchProductCode.Text.Trim() != "")
            {
                sqlwhere += " AND T41DES like '" + txtSearchProductCode.Text.ToUpper().Trim() + "%' AND T41DEL = '' ORDER BY T41TYP";
            }
            else
            {
                sqlwhere += " AND T41DEL = '' ORDER BY T41TYP";
            }

            SqlAll = SqlAll + sqlwhere;

            DataSet DS = new DataSet();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            CheckUserSessionTimeout(m_userInfo);
            ilObj.UserInfomation = m_userInfo;

            DS = dataCenter.GetDataset<DataTable>(SqlAll, CommandType.Text).Result.data;
            Session["ds_gvProductCode"] = DS;
            gv_ProductCode.DataSource = DS;
            gv_ProductCode.DataBind();

            if (gv_ProductCode.Rows.Count == 0)
            {
                dataCenter.CloseConnectSQL();
                return;
            }

            dataCenter.CloseConnectSQL();
        }
        #endregion

        #region Function about select brand (FROM PRODUCT)
        protected void TEXT_CHANGE_BRAND(object sender, EventArgs e)
        {
            if (brandTxt.Text == "")
            {
                brandName.Text = "";
            }
        }
        protected void CLICK_SEARCH_BRAND_POPUP(object sender, EventArgs e)
        {
            popupBrand();
        }
        protected void CLICK_SELECT_BRAND(object sender, EventArgs e)
        {
            popupBrand();
            Popup_Brand.ShowOnPageLoad = true;

        }
        protected void CLEAR_POPUP_BRAND(object sender, EventArgs e)
        {
            ddlSearchBrands.SelectedIndex = 0;
            txtSearchBrands.Text = "";
            popupBrand();
        }
        protected void brand_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gv_Brand.PageIndex = e.NewPageIndex;
            gv_Brand.DataSource = (DataSet)Session["ds_gvProductType"];
            gv_Brand.DataBind();
        }
        protected void brand_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            DataSet ds_Brand = (DataSet)Session["ds_gvProductType"];
            DataRow drBrand = ds_Brand.Tables[0].Rows[(gv_Brand.PageIndex * Convert.ToInt16(gv_Brand.PageSize)) + e.NewSelectedIndex];
            brandTxt.Text = drBrand[0].ToString().Trim();
            brandName.Text = drBrand[1].ToString().Trim();

            Popup_Brand.ShowOnPageLoad = false;

            return;
        }
        private void popupBrand()
        {
            string sqlwhere = "";
            SqlAll = "SELECT T42BRD, T42DES FROM AS400DB01.ILOD0001.ILTB42 WITH (NOLOCK)";

            if (ddlSearchBrands.SelectedValue == "CB" && txtSearchBrands.Text.Trim() != "")
            {
                sqlwhere += " WHERE CAST(T42BRD as nvarchar) = " + txtSearchBrands.Text.Trim() + " AND T42DEL = '' ORDER BY T42BRD ";
            }
            else if (ddlSearchBrands.SelectedValue == "DB" && txtSearchBrands.Text.Trim() != "")
            {
                sqlwhere += " WHERE T42DES like '" + txtSearchBrands.Text.ToUpper().Trim() + "%' AND T42DEL = '' ORDER BY T42BRD ";
            }
            else
            {
                sqlwhere += " WHERE T42DEL = '' ORDER BY T42BRD ";
            }
            SqlAll = SqlAll + sqlwhere;

            DataSet DS = new DataSet();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            CheckUserSessionTimeout(m_userInfo);
            ilObj.UserInfomation = m_userInfo;

            DS = dataCenter.GetDataset<DataTable>(SqlAll, CommandType.Text).Result.data;
            Session["ds_gvProductType"] = DS;
            gv_Brand.DataSource = DS;
            gv_Brand.DataBind();

            if (gv_Brand.Rows.Count == 0)
            {
                dataCenter.CloseConnectSQL();
                return;
            }
            dataCenter.CloseConnectSQL();
        }
        #endregion

        #region Function about select model (FROM PRODUCT)
        protected void TEXT_CHANGE_MODEL(object sender, EventArgs e)
        {
            if (modelTxt.Text == "")
            {
                modelName.Text = "";
            }
        }
        protected void CLICK_SEARCH_MODEL_POPUP(object sender, EventArgs e)
        {
            popupModel();
        }
        protected void CLICK_SELECT_MODEL(object sender, EventArgs e)
        {
            popupModel();
            Popup_Model.ShowOnPageLoad = true;

        }
        protected void CLEAR_POPUP_MODEL(object sender, EventArgs e)
        {
            ddlSearchProducttype.SelectedIndex = 0;
            txtSearchProducttype.Text = "";
            popupModel();
        }
        protected void model_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gv_Model.PageIndex = e.NewPageIndex;
            gv_Model.DataSource = (DataSet)Session["ds_gvModel"];
            gv_Model.DataBind();
        }
        protected void model_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            DataSet ds_Model = (DataSet)Session["ds_gvModel"];
            DataRow drModel = ds_Model.Tables[0].Rows[(gv_Model.PageIndex * Convert.ToInt16(gv_Model.PageSize)) + e.NewSelectedIndex];
            modelTxt.Text = drModel[0].ToString().Trim();
            modelName.Text = drModel[1].ToString().Trim();

            Popup_Model.ShowOnPageLoad = false;

            return;
        }
        private void popupModel()
        {
            string sqlwhere = "";
            if (productType.Text != "" && productCode.Text != "" && brandTxt.Text != "")
            {
                SqlAll = "SELECT T43MDL, T43DES FROM AS400DB01.ILOD0001.ILTB43 WITH (NOLOCK) WHERE T43MDL LIKE '" + modelTxt.Text.Trim() + "%' AND CAST(T43TYP as nvarchar) ='" + productType.Text.Trim() + "' AND T43COD =" + productCode.Text.Trim() + " AND T43BRD =" + brandTxt.Text.Trim() + "";
            }
            else if (productType.Text != "" && productCode.Text == "" && brandTxt.Text == "")
            {
                SqlAll = "SELECT T43MDL, T43DES FROM AS400DB01.ILOD0001.ILTB43 WITH (NOLOCK) WHERE T43MDL LIKE '" + modelTxt.Text.Trim() + "%' AND CAST(T43TYP as nvarchar) ='" + productType.Text.Trim() + "'";
            }
            else if (productType.Text == "" && productCode.Text != "" && brandTxt.Text == "")
            {
                SqlAll = "SELECT T43MDL, T43DES FROM AS400DB01.ILOD0001.ILTB43 WITH (NOLOCK) WHERE T43MDL LIKE '" + modelTxt.Text.Trim() + "%' AND CAST(T43COD as nvarchar) ='" + productCode.Text.Trim() + "'";
            }
            else if (productType.Text == "" && productCode.Text == "" && brandTxt.Text != "")
            {
                SqlAll = "SELECT T43MDL, T43DES FROM AS400DB01.ILOD0001.ILTB43 WITH (NOLOCK) WHERE T43MDL LIKE '" + modelTxt.Text.Trim() + "%' AND CAST(T43BRD as nvarchar) ='" + brandTxt.Text.Trim() + "'";
            }
            else if (productType.Text == "" && productCode.Text != "" && brandTxt.Text != "")
            {
                SqlAll = "SELECT T43MDL, T43DES FROM AS400DB01.ILOD0001.ILTB43 WITH (NOLOCK) WHERE T43MDL LIKE '" + modelTxt.Text.Trim() + "%' AND CAST(T43COD as nvarchar) ='" + productCode.Text.Trim() + "' AND CAST(T43BRD as nvarchar) ='" + brandTxt.Text.Trim() + "'";
            }
            else if (productType.Text != "" && productCode.Text == "" && brandTxt.Text != "")
            {
                SqlAll = "SELECT T43MDL, T43DES FROM AS400DB01.ILOD0001.ILTB43 WITH (NOLOCK) WITH (NOLOCK)WHERE T43MDL LIKE '" + modelTxt.Text.Trim() + "%' AND CAST(T43TYP as nvarchar) ='" + productType.Text.Trim() + "' AND CAST(T43BRD as nvarchar) ='" + brandTxt.Text.Trim() + "'";
            }
            else if (productType.Text != "" && productCode.Text != "" && brandTxt.Text == "")
            {
                SqlAll = "SELECT T43MDL, T43DES FROM AS400DB01.ILOD0001.ILTB43 WITH (NOLOCK) WHERE T43MDL LIKE '" + modelTxt.Text.Trim() + "%' AND CAST(T43TYP as nvarchar) ='" + productType.Text.Trim() + "' AND CAST(T43COD as nvarchar) ='" + productCode.Text.Trim() + "'";
            }
            else
            {
                SqlAll = "SELECT T43MDL, T43DES FROM AS400DB01.ILOD0001.ILTB43 WITH (NOLOCK) WHERE T43MDL LIKE '" + modelTxt.Text.Trim() + "%'";
            }


            if (ddlSearchModel.SelectedValue == "CMD" && txtSearchModel.Text.Trim() != "")
            {
                sqlwhere += " AND T43MDL= " + txtSearchModel.Text.Trim() + " AND T43DEL = '' ORDER BY T43MDL ";
            }
            else if (ddlSearchModel.SelectedValue == "DMD" && txtSearchModel.Text.Trim() != "")
            {
                sqlwhere += " AND T43DES like '" + txtSearchModel.Text.ToUpper().Trim() + "%' AND T43DEL = '' ORDER BY T43MDL ";
            }
            else
            {
                sqlwhere += " AND T43DEL = '' ORDER BY T43MDL ";
            }
            SqlAll = SqlAll + sqlwhere;

            DataSet DS = new DataSet();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            CheckUserSessionTimeout(m_userInfo);
            ilObj.UserInfomation = m_userInfo;

            DS = dataCenter.GetDataset<DataTable>(SqlAll, CommandType.Text).Result.data;
            Session["ds_gvModel"] = DS;
            gv_Model.DataSource = DS;
            gv_Model.DataBind();

            if (gv_Model.Rows.Count == 0)
            {
                dataCenter.CloseConnectSQL();
                return;
            }
            dataCenter.CloseConnectSQL();
        }
        #endregion

        #region Function about select product item (FROM PRODUCT)
        protected void TEXT_CHANGE_PRODUCT_ITEM(object sender, EventArgs e)
        {
            if (productItem.Text == "")
            {
                productItemDes.Text = "";
            }
        }
        protected void CLICK_SEARCH_PRODUCT_ITEM_POPUP(object sender, EventArgs e)
        {
            popupProductItem();
        }
        protected void CLICK_SELECT_PRODUCT_ITEM(object sender, EventArgs e)
        {
            popupProductItem();
            Popup_ProductItem.ShowOnPageLoad = true;

        }
        protected void CLEAR_POPUP_PRODUCT_ITEM(object sender, EventArgs e)
        {
            ddlSearchProductItem.SelectedIndex = 0;
            txtSearchProductItem.Text = "";
            popupProductItem();
        }
        protected void productItem_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gv_productItem.PageIndex = e.NewPageIndex;
            gv_productItem.DataSource = (DataSet)Session["ds_gvProductItem"];
            gv_productItem.DataBind();
        }
        protected void productItem_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            DataSet ds_PoductItem = (DataSet)Session["ds_gvProductItem"];
            DataRow drProductItem = ds_PoductItem.Tables[0].Rows[(gv_productItem.PageIndex * Convert.ToInt16(gv_productItem.PageSize)) + e.NewSelectedIndex];
            productItem.Text = drProductItem[0].ToString().Trim();
            productItemDes.Text = drProductItem[1].ToString().Trim();

            Popup_ProductItem.ShowOnPageLoad = false;

            return;
        }
        private void popupProductItem()
        {

            string sqlwhere = "";
            if (productType.Text != "" && productCode.Text != "" && brandTxt.Text != "" && modelTxt.Text != "")
            {
                SqlAll = "SELECT T44ITM, T44DES FROM AS400DB01.ILOD0001.ILTB44 WITH (NOLOCK) WHERE T44ITM LIKE '" + productItem.Text.Trim() + "%' AND T44PGP = 'N' AND CAST(T44TYP as nvarchar) ='" + productType.Text.Trim() + "' AND CAST(T44COD as nvarchar) ='" + productCode.Text.Trim() + "' AND CAST(T44BRD as nvarchar) ='" + brandTxt.Text.Trim() + "' AND CAST(T44MDL as nvarchar) ='" + modelTxt.Text.Trim() + "'";
            }
            else if (productType.Text != "" && productCode.Text == "" && brandTxt.Text == "" && modelTxt.Text == "")
            {
                SqlAll = "SELECT T44ITM, T44DES FROM AS400DB01.ILOD0001.ILTB44 WITH (NOLOCK) WHERE T44ITM LIKE '" + productItem.Text.Trim() + "%' AND T44PGP = 'N' AND CAST(T44TYP as nvarchar) ='" + productType.Text.Trim() + "'";
            }
            else if (productType.Text == "" && productCode.Text != "" && brandTxt.Text == "" && modelTxt.Text == "")
            {
                SqlAll = "SELECT T44ITM, T44DES FROM AS400DB01.ILOD0001.ILTB44 WITH (NOLOCK) WHERE T44ITM LIKE '" + productItem.Text.Trim() + "%' AND T44PGP = 'N' AND CAST(T44COD as nvarchar) ='" + productCode.Text.Trim() + "'";
            }
            else if (productType.Text == "" && productCode.Text == "" && brandTxt.Text != "" && modelTxt.Text == "")
            {
                SqlAll = "SELECT T44ITM, T44DES FROM AS400DB01.ILOD0001.ILTB44 WITH (NOLOCK) WHERE T44ITM LIKE '" + productItem.Text.Trim() + "%' AND T44PGP = 'N' AND CAST(T44BRD as nvarchar) ='" + brandTxt.Text.Trim() + "'";
            }
            else if (productType.Text == "" && productCode.Text == "" && brandTxt.Text == "" && modelTxt.Text != "")
            {
                SqlAll = "SELECT T44ITM, T44DES FROM AS400DB01.ILOD0001.ILTB44 WITH (NOLOCK) WHERE T44ITM LIKE '" + productItem.Text.Trim() + "%' AND T44PGP = 'N' AND CAST(T44MDL as nvarchar) ='" + modelTxt.Text.Trim() + "'";
            }



            else if (productType.Text != "" && productCode.Text != "" && brandTxt.Text == "" && modelTxt.Text == "")
            {
                SqlAll = "SELECT T44ITM, T44DES FROM AS400DB01.ILOD0001.ILTB44 WITH (NOLOCK) WHERE T44ITM LIKE '" + productItem.Text.Trim() + "%' AND T44PGP = 'N' AND CAST(T44TYP as nvarchar) ='" + productType.Text.Trim() + "' AND CAST(T44COD as nvarchar) ='" + productCode.Text.Trim() + "'";
            }
            else if (productType.Text != "" && productCode.Text == "" && brandTxt.Text != "" && modelTxt.Text == "")
            {
                SqlAll = "SELECT T44ITM, T44DES FROM AS400DB01.ILOD0001.ILTB44 WITH (NOLOCK) WHERE T44ITM LIKE '" + productItem.Text.Trim() + "%' AND T44PGP = 'N' AND CAST(T44TYP as nvarchar) ='" + productType.Text.Trim() + "' AND CAST(T44COD as nvarchar) ='" + brandTxt.Text.Trim() + "'";
            }
            else if (productType.Text != "" && productCode.Text == "" && brandTxt.Text == "" && modelTxt.Text != "")
            {
                SqlAll = "SELECT T44ITM, T44DES FROM AS400DB01.ILOD0001.ILTB44 WITH (NOLOCK) WHERE T44ITM LIKE '" + productItem.Text.Trim() + "%' AND T44PGP = 'N' AND CAST(T44TYP as nvarchar) ='" + productType.Text.Trim() + "' AND CAST(T44MDL as nvarchar) ='" + modelTxt.Text.Trim() + "'";
            }
            else if (productType.Text == "" && productCode.Text != "" && brandTxt.Text != "" && modelTxt.Text == "")
            {
                SqlAll = "SELECT T44ITM, T44DES FROM AS400DB01.ILOD0001.ILTB44 WITH (NOLOCK) WHERE T44ITM LIKE '" + productItem.Text.Trim() + "%' AND T44PGP = 'N' AND CAST(T44COD as nvarchar) ='" + productCode.Text.Trim() + "' AND CAST(T44BRD as nvarchar) ='" + brandTxt.Text.Trim() + "'";
            }
            else if (productType.Text == "" && productCode.Text != "" && brandTxt.Text == "" && modelTxt.Text != "")
            {
                SqlAll = "SELECT T44ITM, T44DES FROM AS400DB01.ILOD0001.ILTB44 WITH (NOLOCK) WHERE T44ITM LIKE '" + productItem.Text.Trim() + "%' AND T44PGP = 'N' AND CAST(T44COD as nvarchar) ='" + productCode.Text.Trim() + "' AND CAST(T44MDL as nvarchar) ='" + modelTxt.Text.Trim() + "'";
            }
            else if (productType.Text == "" && productCode.Text == "" && brandTxt.Text != "" && modelTxt.Text != "")
            {
                SqlAll = "SELECT T44ITM, T44DES FROM AS400DB01.ILOD0001.ILTB44 WITH (NOLOCK) WHERE T44ITM LIKE '" + productItem.Text.Trim() + "%' AND T44PGP = 'N' AND CAST(T44BRD as nvarchar) ='" + brandTxt.Text.Trim() + "' AND CAST(T44MDL as nvarchar) ='" + modelTxt.Text.Trim() + "'";
            }



            else if (productType.Text != "" && productCode.Text != "" && brandTxt.Text != "" && modelTxt.Text == "")
            {
                SqlAll = "SELECT T44ITM, T44DES FROM AS400DB01.ILOD0001.ILTB44 WITH (NOLOCK) WHERE T44ITM LIKE '" + productItem.Text.Trim() + "%' AND T44PGP = 'N' AND T44TYP =" + productType.Text.Trim() + " AND CAST(T44COD as nvarchar) ='" + productCode.Text.Trim() + "' AND CAST(T44BRD as nvarchar) ='" + brandTxt.Text.Trim() + "'";
            }
            else if (productType.Text != "" && productCode.Text != "" && brandTxt.Text == "" && modelTxt.Text != "")
            {
                SqlAll = "SELECT T44ITM, T44DES FROM AS400DB01.ILOD0001.ILTB44 WITH (NOLOCK) WHERE T44ITM LIKE '" + productItem.Text.Trim() + "%' AND T44PGP = 'N' AND T44TYP =" + productType.Text.Trim() + " AND CAST(T44COD as nvarchar) ='" + productCode.Text.Trim() + "' AND CAST(T44MDL as nvarchar) ='" + modelTxt.Text.Trim() + "'";
            }
            else if (productType.Text != "" && productCode.Text == "" && brandTxt.Text != "" && modelTxt.Text != "")
            {
                SqlAll = "SELECT T44ITM, T44DES FROM AS400DB01.ILOD0001.ILTB44 WITH (NOLOCK) WHERE T44ITM LIKE '" + productItem.Text.Trim() + "%' AND T44PGP = 'N' AND T44TYP =" + productType.Text.Trim() + " AND CAST(T44COD as nvarchar) ='" + brandTxt.Text.Trim() + "' AND CAST(T44MDL as nvarchar) ='" + modelTxt.Text.Trim() + "'";
            }
            else if (productType.Text == "" && productCode.Text != "" && brandTxt.Text != "" && modelTxt.Text != "")
            {
                SqlAll = "SELECT T44ITM, T44DES FROM AS400DB01.ILOD0001.ILTB44 WITH (NOLOCK) WHERE T44ITM LIKE '" + productItem.Text.Trim() + "%' AND T44PGP = 'N' AND CAST(T44COD as nvarchar) ='" + productCode.Text.Trim() + "' AND CAST(T44BRD as nvarchar) ='" + brandTxt.Text.Trim() + "' AND CAST(T44MDL as nvarchar) ='" + modelTxt.Text.Trim() + "'";
            }
            else
            {
                SqlAll = "SELECT T44ITM, T44DES FROM AS400DB01.ILOD0001.ILTB44 WITH (NOLOCK) WHERE T44ITM LIKE '" + productItem.Text.Trim() + "%' AND T44PGP = 'N'";
            }


            if (ddlSearchProductItem.SelectedValue == "CPI" && txtSearchProductItem.Text.Trim() != "")
            {
                sqlwhere += " AND T44ITM = " + txtSearchProductItem.Text.Trim() + " AND T44PGP = 'N' AND T44DEL = '' ORDER BY T44ITM ";
            }
            else if (ddlSearchProductItem.SelectedValue == "DPI" && txtSearchProductItem.Text.Trim() != "")
            {
                sqlwhere += " AND T44DES like '" + txtSearchProductItem.Text.ToUpper().Trim() + "%' AND T44PGP = 'N' AND T44DEL = '' ORDER BY T44ITM ";
            }
            else
            {
                sqlwhere += " AND T44PGP = 'N' AND T44DEL = '' ORDER BY T44ITM ";
            }
            SqlAll = SqlAll + sqlwhere;

            DataSet DS = new DataSet();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            CheckUserSessionTimeout(m_userInfo);
            ilObj.UserInfomation = m_userInfo;

            DS = dataCenter.GetDataset<DataTable>(SqlAll, CommandType.Text).Result.data;
            Session["ds_gvProductItem"] = DS;
            gv_productItem.DataSource = DS;
            gv_productItem.DataBind();

            if (gv_productItem.Rows.Count == 0)
            {
                dataCenter.CloseConnectSQL();
                return;
            }
            dataCenter.CloseConnectSQL();
        }
        #endregion

        #region Function about select vendor (FROM VENDOR)
        protected void TEXT_CHANGE_VENDOR(object sender, EventArgs e)
        {
            if (vendorCode.Text == "")
            {
                vendorName.Text = "";
                odTxt.Text = "";
                wqTxt.Text = "";
                oldVendorCode.Text = "";
                ddlRank.Items.Clear();
                //startDateRank.Text = "";
                //endDateRank.Text = "";
            }
            //else if (vendorCode.Text != "" && int.Parse(vendorCode.Text.Length.ToString()) >= 9)
            //{

            //        SqlAll = "SELECT P16RNK,SubStr(P16STD, 7, 2)|| '/' ||SubStr(P16STD, 5, 2)|| '/' ||SubStr(P16STD, 1, 4)|| '@' ||SubStr(P16END, 7, 2)|| '/' ||SubStr(P16END, 5, 2)|| '/' ||SubStr(P16END, 1, 4) AS txtDateRank " +
            //              " FROM ILMS16 WHERE P16VEN ='" + vendorCode.Text + "' ORDER BY  P16STD ASC ";
            //        DataSet ds_RankVendor = new DataSet();
            //        UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            //        ilObj.UserInfomation = m_userInfo;
            //        ds_RankVendor = dataCenter.GetDataset<DataTable>(SqlAll, CommandType.Text).Result.data;
            //        if (ds_RankVendor.Tables[0].Rows.Count > 0)
            //        {
            //            DataRow drVendorRank = ds_RankVendor.Tables[0].Rows[0];
            //            string[] dateRanks = drVendorRank[1].ToString().Trim().Split('@');
            //            startDateRank.Text = "";
            //            endDateRank.Text = "";
            //            //startDateRank.Text = dateRanks[0];
            //            //endDateRank.Text = dateRanks[1];
            //            //ListItem lst = new ListItem("Add New", "0");

            //            //ddlRank.Items.Insert(ddlRank.Items.Count - 1, lst);
            //            ddlRank.DataSource = ds_RankVendor;
            //            ddlRank.DataTextField = "P16RNK";
            //            ddlRank.DataValueField = "txtDateRank";
            //            ddlRank.DataBind();
            //            ddlRank.Items.Insert(0, "All Rank");
            //            ddlRank.Enabled = true;
            //        }
            //        else
            //        {
            //            ddlRank.Enabled = false;
            //        }

            //        dataCenter.CloseConnectSQL();
            //}
        }
        protected void ONCHANGE_DATE_RANK(object sender, EventArgs e)
        {
            string[] dateRanks = ddlRank.SelectedValue.ToString().Trim().Split('@');
            if (ddlRank.SelectedIndex > 0)
            {
                //startDateRank.Text = dateRanks[0];
                //endDateRank.Text = dateRanks[1];
            }
            else if (ddlRank.SelectedIndex == 0)
            {
                //startDateRank.Text = "";
                //endDateRank.Text = "";
            }
        }
        protected void CLICK_SEARCH_VENDOR_POPUP(object sender, EventArgs e)
        {
            popupVendor();
        }
        protected void CLICK_SEARCH_VENDOR(object sender, EventArgs e)
        {
            popupVendor();
            Popup_Vendor.ShowOnPageLoad = true;

        }
        protected void CLEAR_POPUP_VENDOR(object sender, EventArgs e)
        {
            ddlSearchVendor.SelectedIndex = 0;
            txtSearchVendor.Text = "";
            popupVendor();
        }
        protected void gvVendor_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvVendor.PageIndex = e.NewPageIndex;
            gvVendor.DataSource = (DataSet)Session["ds_gvVendor"];
            gvVendor.DataBind();
        }
        protected void gvVendor_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
        {
            DataSet ds_Vendor = (DataSet)Session["ds_gvVendor"];
            DataRow drVendor = ds_Vendor.Tables[0].Rows[(gvVendor.PageIndex * Convert.ToInt16(gvVendor.PageSize)) + e.NewSelectedIndex];
            vendorCode.Text = drVendor[0].ToString().Trim();
            //vendorName.Text = drVendor[1].ToString().Trim();
            //oldVendorCode.Text = drVendor[2].ToString().Trim();
            //odTxt.Text = drVendor[3].ToString().Trim();
            //wqTxt.Text = drVendor[4].ToString().Trim();

            //SqlAll = "SELECT P16RNK,SubStr(P16STD, 7, 2)|| '/' ||SubStr(P16STD, 5, 2)|| '/' ||SubStr(P16STD, 1, 4)|| '@' ||SubStr(P16END, 7, 2)|| '/' ||SubStr(P16END, 5, 2)|| '/' ||SubStr(P16END, 1, 4) AS txtDateRank " +
            //         " FROM ILMS16 WHERE P16VEN ='" + vendorCode.Text + "' ORDER BY  P16STD ASC ";
            //DataSet ds_RankVendor = new DataSet();
            //UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            //CheckUserSessionTimeout(m_userInfo);
            //ilObj.UserInfomation = m_userInfo;
            //ds_RankVendor = dataCenter.GetDataset<DataTable>(SqlAll, CommandType.Text).Result.data;
            //if (ds_RankVendor.Tables[0].Rows.Count > 0)
            //{
            //    DataRow drVendorRank = ds_RankVendor.Tables[0].Rows[0];
            //    string[] dateRanks = drVendorRank[1].ToString().Trim().Split('@');
            //    startDateRank.Text = "";
            //    endDateRank.Text = "";
            //    //startDateRank.Text = dateRanks[0];
            //    //endDateRank.Text = dateRanks[1];
            //    //ListItem lst = new ListItem("Add New", "0");

            //    //ddlRank.Items.Insert(ddlRank.Items.Count - 1, lst);
            //    ddlRank.DataSource = ds_RankVendor;
            //    ddlRank.DataTextField = "P16RNK";
            //    ddlRank.DataValueField = "txtDateRank";
            //    ddlRank.DataBind();
            //    ddlRank.Items.Insert(0, "All Rank");
            //    ddlRank.Enabled = true;
            //}
            //else
            //{
            //    ddlRank.Enabled = false;
            //}

            dataCenter.CloseConnectSQL();
            Popup_Vendor.ShowOnPageLoad = false;

            return;
        }
        private void popupVendor()
        {
            string sqlwhere = "";
            if (vendorCode.Text != "")
            {
                SqlAll = "SELECT P10VEN,P10NAM,P10FIL,P12ODR,P12WOR FROM AS400DB01.ILOD0001.ILMS10 WITH (NOLOCK) LEFT JOIN AS400DB01.ILOD0001.ILMS12 WITH (NOLOCK) ON P10VEN = P12VEN WHERE P10VEN LIKE'" + vendorCode.Text + "%'";
            }
            else
            {
                SqlAll = "SELECT P10VEN,P10NAM,P10FIL,P12ODR,P12WOR FROM AS400DB01.ILOD0001.ILMS10 WITH (NOLOCK) LEFT JOIN AS400DB01.ILOD0001.ILMS12 WITH (NOLOCK) ON P10VEN = P12VEN WHERE P10VEN LIKE'" + vendorCode.Text + "%'";
            }


            if (ddlSearchVendor.SelectedValue == "CV" && txtSearchVendor.Text.Trim() != "")
            {
                sqlwhere += " AND P10VEN = " + txtSearchVendor.Text.Trim() + " AND P10DEL = ''  ORDER BY P10NAM, P10VEN";
            }
            else if (ddlSearchVendor.SelectedValue == "DV" && txtSearchVendor.Text.Trim() != "")
            {
                sqlwhere += " AND P10NAM like '" + txtSearchVendor.Text.ToUpper().Trim() + "%' AND P10DEL = ''  ORDER BY P10NAM, P10VEN";
            }
            else
            {
                sqlwhere += " AND P10DEL = '' ORDER BY P10NAM, P10VEN ";
            }
            SqlAll = SqlAll + sqlwhere;

            DataSet DS = new DataSet();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            CheckUserSessionTimeout(m_userInfo);
            ilObj.UserInfomation = m_userInfo;

            DS = dataCenter.GetDataset<DataTable>(SqlAll, CommandType.Text).Result.data;
            Session["ds_gvVendor"] = DS;
            gvVendor.DataSource = DS;
            gvVendor.DataBind();

            if (gvVendor.Rows.Count == 0)
            {
                dataCenter.CloseConnectSQL();
                return;
            }
            dataCenter.CloseConnectSQL();
        }
        #endregion

        #region Function about not select form
        private void LIST_DATA_NOT_SELECT()
        {
            string date97 = "";
            iDB2Command cmd = new iDB2Command();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            CheckUserSessionTimeout(m_userInfo);
            ilObj.UserInfomation = m_userInfo;
            ILDataSubroutine iLDataSubroutine = new ILDataSubroutine();
            iLDataSubroutine.Call_ILSR97("01", "YMD", m_userInfo.BizInit.ToString(), m_userInfo.BranchNo.ToString(), ref date97);


            SqlAll = "SELECT DISTINCT C01CMP,C01BRN,C01CTY,C01CNM,C01SDT, C01EDT, C01CLD,C01CST,C01LTY " +
                     " FROM AS400DB01.ILOD0001.ILCP01 WITH (NOLOCK) " +
                     " JOIN AS400DB01.ILOD0001.ILCP09 WITH (NOLOCK) ON C01CMP = C09CMP ";

            SqlAll = SqlAll + sqlChooseCampaign + sqlCondition;

            DataSet DS = new DataSet();
            CheckUserSessionTimeout(m_userInfo);
            ilObj.UserInfomation = m_userInfo;

            DS = dataCenter.GetDataset<DataTable>(SqlAll, CommandType.Text).Result.data;

            //cmd.CommandText = SqlAll;
            //try
            //{
            //    bool transaction = dataCenter.Sqltr == null ? true : false;
            //    var insertILCM01 = dataCenter.Execute(cmd.CommandText, CommandType.Text, transaction).Result.afrows;
            //    if (insertILCM01 == -1)
            //    {
            //        dataCenter.RollbackMssql();
            //        dataCenter.CloseConnectSQL();

            //        Msg = "Please check command query ! Condition : " + sqlCondition + "";
            //        MsgHText = "Error Query";
            //        SET_MSG();

            //        return;
            //    }

            //}
            //catch (Exception)
            //{

            //    dataCenter.RollbackMssql();
            //    dataCenter.CloseConnectSQL();

            //    Msg = "The data cannot be select";
            //    MsgHText = "Error";
            //    SET_MSG();


            //    return;
            //}
            Session["ds_gvListVendor"] = DS;
            gv_listVendor.DataSource = Session["ds_gvListVendor"];
            gv_listVendor.DataBind();

            if (gv_listVendor.Rows.Count == 0)
            {
                lblMsgAlertApp.Text = "Data not found for searching ";
                PopupAlertApp.ShowOnPageLoad = true;
            }

            dataCenter.CloseConnectSQL();

        }
        #endregion

        #region Function search main for page
        protected void BindDataGridSelected()
        {
            DataTable dtSeleted;
            if (Session["dt_Popup_Vendorlistselected"] != null)
            {
                dtSeleted = (DataTable)Session["dt_Popup_Vendorlistselected"];
            }
            else
            {
                dtSeleted = new DataTable();
                dtSeleted.Columns.Add("P10VEN");
                dtSeleted.Columns.Add("P10NAM");
            }

            foreach (GridViewRow gvRow in gv_listVendor.Rows)
            {
                CheckBox chk = (CheckBox)gvRow.FindControl("CheckBoxSelectVendor");
                if (chk.Checked)
                {
                    DataRow dr = dtSeleted.NewRow();
                    dr["P10VEN"] = gvRow.Cells[1].Text;
                    dr["P10NAM"] = gvRow.Cells[2].Text;

                    dtSeleted.Rows.Add(dr);
                }
            }

            DataView dv = new DataView(dtSeleted);
            dtSeleted = dv.ToTable(true);

            Session["dt_Popup_Vendorlistselected"] = dtSeleted;
        }
        protected void BindCheckboxfromSelected()
        {
            if (Session["dt_Popup_Vendorlistselected"] != null)
            {
                DataTable dt = (DataTable)Session["dt_Popup_Vendorlistselected"];
                foreach (DataRow dr in dt.Rows)
                {
                    string code = dr["P10VEN"].ToString();
                    foreach (GridViewRow gvRow in gv_listVendor.Rows)
                    {
                        if (gvRow.Cells[1].Text == code)
                        {
                            CheckBox chk = (CheckBox)gvRow.FindControl("CheckBoxSelectVendor");
                            chk.Checked = true;
                            break;
                        }
                    }
                }
            }
        }
        protected void CLICK_MAIN_SEARCH(object sender, EventArgs e)
        {
            BindDataGridSelected();

            if (chbCampaign.SelectedValue == "" && chbProduct.SelectedValue == "" && chbVendor.SelectedValue == "")
            {
                LIST_VENDOR();
            }
            else if (chbCampaign.SelectedValue == "1" && chbProduct.SelectedValue == "" && chbVendor.SelectedValue == "")
            {
                LIST_DATA_SELECT_CAMPAIGN();
            }
            else if (chbCampaign.SelectedValue == "" && chbProduct.SelectedValue == "1" && chbVendor.SelectedValue == "")
            {
                LIST_DATA_SELECT_PRODUCT();
            }
            else if (chbCampaign.SelectedValue == "" && chbProduct.SelectedValue == "" && chbVendor.SelectedValue == "1")
            {
                LIST_DATA_SELECT_VENDOR();
            }
            else
            {
                gv_listVendor.DataSource = null;
                gv_listVendor.DataBind();
            }

            BindCheckboxfromSelected();

            //if (Session["ds_gv_selectlistvendor"] != null)
            //{
            //    DataTable dt = ((DataSet)Session["ds_gv_selectlistvendor"]).Tables[0].Copy();
            //    //P10VEN
            //    foreach (DataRow dr in dt.Rows)
            //    {
            //        foreach (GridViewRow gvRow in gv_listVendor.Rows)
            //        {
            //            if (gvRow.Cells[1].Text == dr["P10VEN"].ToString())
            //            {
            //                CheckBox chk = (CheckBox)gvRow.FindControl("CheckBoxSelectVendor");
            //                chk.Checked = true;
            //                break;
            //            }
            //        }
            //    }
            //}

            btnMainDetail.Enabled = true;
            gv_listVendor.SetPageIndex(0);
        }

        private void SET_MSG()
        {
            lblMsg.Text = Msg;
            PopupMsg.HeaderText = MsgHText;
            PopupMsg.ShowOnPageLoad = true;
        }


        protected void GV_LIST_CAMPAIGN_ROWDATABOUND(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    e.Row.Attributes["onclick"] = ClientScript.GetPostBackClientHyperlink(this.gv_listVendor, "Select$" + e.Row.RowIndex);
                }

                GridViewRow gv_listVendor = e.Row;
                gv_listVendor.Cells[0].Text = String.Format("{0:#-######-##-####}", Convert.ToInt64(gv_listVendor.Cells[0].Text.ToString().Trim()));
                gv_listVendor.Cells[1].Text = gv_listVendor.Cells[1].Text.ToString().PadLeft(3, '0');

                DateTime dtime1;
                DateTime.TryParseExact(gv_listVendor.Cells[4].Text.ToString(), "yyyyMMdd", CultureInfo.InvariantCulture,
                                          DateTimeStyles.None, out dtime1);
                string formattedDate1 = dtime1.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                gv_listVendor.Cells[4].Text = formattedDate1;

                DateTime dtime2;
                DateTime.TryParseExact(gv_listVendor.Cells[5].Text.ToString(), "yyyyMMdd", CultureInfo.InvariantCulture,
                                          DateTimeStyles.None, out dtime2);
                string formattedDate2 = dtime2.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                gv_listVendor.Cells[5].Text = formattedDate2;

                DateTime dtime3;
                DateTime.TryParseExact(gv_listVendor.Cells[6].Text.ToString(), "yyyyMMdd", CultureInfo.InvariantCulture,
                                          DateTimeStyles.None, out dtime3);
                string formattedDate3 = dtime3.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                gv_listVendor.Cells[6].Text = formattedDate3;



                if (gv_listVendor.Cells[7].Text == "E")
                {
                    e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#fedcda");
                    e.Row.ForeColor = System.Drawing.ColorTranslator.FromHtml("#cc0a00");
                    e.Row.Attributes["onmouseover"] = "this.style.cursor='pointer';this.style.backgroundColor='#9E9E9E';this.style.color='#000A0F';";
                    e.Row.Attributes["onmouseout"] = "this.style.backgroundColor='#fedcda';this.style.color='#cc0a00';";

                }
                else if (gv_listVendor.Cells[7].Text == "A")
                {
                    e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#c9fecc");
                    e.Row.ForeColor = System.Drawing.ColorTranslator.FromHtml("#004123");
                    e.Row.Attributes["onmouseover"] = "this.style.cursor='pointer';this.style.backgroundColor='#9E9E9E';this.style.color='#000A0F';";
                    e.Row.Attributes["onmouseout"] = "this.style.backgroundColor='#c9fecc';this.style.color='#004123';";
                }
                else if (gv_listVendor.Cells[7].Text == "N")
                {
                    e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#65ACE4");
                    e.Row.ForeColor = System.Drawing.ColorTranslator.FromHtml("#004123");
                    e.Row.Attributes["onmouseover"] = "this.style.cursor='pointer';this.style.backgroundColor='#9E9E9E';this.style.color='#000A0F';";
                    e.Row.Attributes["onmouseout"] = "this.style.backgroundColor='#65ACE4';this.style.color='#004123';";
                }

            }
            catch (Exception)
            { }
        }

        protected void GV_LIST_CAMPAIGN_SELECTED_INDEX_CHANGE(object sender, GridViewSelectEventArgs e)
        {
            var txtProductTypeDescription = new TextBox();
            txtProductTypeDescription.Text = "";
            btnMainDetail.Enabled = true;
            DataSet ds_listCampaign = (DataSet)Session["ds_gvListVendor"];
            DataRow drlistCampaign = ds_listCampaign.Tables[0].Rows[(gv_listVendor.PageIndex * Convert.ToInt16(gv_listVendor.PageSize)) + e.NewSelectedIndex];
            //txtProductTypeDescription.Text = drlistCampaign[0].ToString().Trim();

            DataSet ds_listCampaignSqev = new DataSet();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            CheckUserSessionTimeout(m_userInfo);
            ilObj.UserInfomation = m_userInfo;
            lblCopyCampaign.Text = String.Format("{0:#-######-##-####}", Convert.ToInt64(drlistCampaign[0].ToString().Trim()));
            txtTitleCampaign.Text = "Copy Campaign : ";

            SqlAll = "SELECT C11NSQ, C11UDT, C11UTM, C11UUS, C11NOT, C11NSQ, C11NOT FROM AS400DB01.ILOD0001.ILCP11 WITH (NOLOCK) WHERE C11CMP = " + drlistCampaign[0] + "";
            ds_listCampaign = dataCenter.GetDataset<DataTable>(SqlAll, CommandType.Text).Result.data;

            int i = 0;
            int countList = ds_listCampaign.Tables[0].Rows.Count;
            string[] dateList = new string[countList];
            string[] timeList = new string[countList];
            string[] userList = new string[countList];
            string[] dashess = new string[countList];
            string[] detailCampaign1 = new string[countList];
            string[] detailCampaign2 = new string[countList];
            string[] sumDetail = new string[countList];


            foreach (DataRow row in ds_listCampaign.Tables[0].Rows)
            {

                DateTime dtimeListCmapaign;
                DateTime.TryParseExact(row["C11UDT"].ToString(), "yyyyMMdd", CultureInfo.InvariantCulture,
                                          DateTimeStyles.None, out dtimeListCmapaign);
                string dateListCmapaign = dtimeListCmapaign.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);


                dateList[i] = dateListCmapaign;
                timeList[i] = String.Format("{0:##:##:##}", Convert.ToInt64(row["C11UTM"].ToString().Trim()));
                userList[i] = row["C11UUS"].ToString().Trim();
                detailCampaign1[i] = "<br><span style=\"margin-top:5px;margin-left:10px;\">" + row["C11NOT"].ToString() + "</span><br>";
                detailCampaign2[i] = "<span style=\"color:#0061C1;margin-top:5px;margin-left:10px;font-weight: bold;\">NOTE TIME:</span> " + dateList[i] + "<span style=\"color:#0061C1;font-weight: bold;\"> NOTE TIME: </span> " + timeList[i] + "<span style=\"color:#0061C1;font-weight: bold;\"> USER: </span>" + userList[i] + "<br>";
                dashess[i] = "<span style=\"margin-top:5px;margin-left:10px;\">------------------------------------------------------------------------------------------------------</span><br>";
                sumDetail[i] = detailCampaign1[i] + detailCampaign2[i] + dashess[i];

                txtProductTypeDescription.Text += sumDetail[i];
                txtProductTypeDescription.ForeColor = Color.Red;


                i++;
            }

            string dataTextList = txtProductTypeDescription.Text.ToString();
            ScriptManager.RegisterStartupScript(this, this.GetType(), "Javascript", "javascript:dataListNote('" + dataTextList + "');", true);
            Popup_ProductType.ShowOnPageLoad = false;
            return;
        }

        #endregion

        #region List data from campaign
        private void LIST_DATA_SELECT_CAMPAIGN()
        {
            #region new
            try
            {
                string date97 = "";
                iDB2Command cmd = new iDB2Command();
                UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
                CheckUserSessionTimeout(m_userInfo);
                ilObj.UserInfomation = m_userInfo;
                ILDataSubroutine iLDataSubroutine = new ILDataSubroutine();
                iLDataSubroutine.Call_ILSR97("01", "YMD", m_userInfo.BizInit.ToString(), m_userInfo.BranchNo.ToString(), ref date97);

                DataSet DS = new DataSet();

                //SqlAll = "SELECT P10VEN,P10NAM FROM ILMS10 WHERE P10BCD = 'SCB'";
                //SqlAll = "SELECT P10VEN,P10NAM FROM ILMS10 ";

                if (startDate.Text.Trim() != "")
                {
                    string[] startSplitDate = startDate.Text.Trim().Split('/');
                    string startDateNew = startSplitDate[2] + startSplitDate[1] + startSplitDate[0];
                    startDateNews = int.Parse(startDateNew);
                }

                if (endDate.Text.Trim() != "")
                {
                    string[] endtSplitDate = endDate.Text.Trim().Split('/');
                    string endDateNew = endtSplitDate[2] + endtSplitDate[1] + endtSplitDate[0];
                    endDateNews = int.Parse(endDateNew);
                }

                if (closingDate.Text.Trim() != "")
                {
                    string[] closingSplitDate = closingDate.Text.Trim().Split('/');
                    string closingDateNew = closingSplitDate[2] + closingSplitDate[1] + closingSplitDate[0];
                    closingDateNews = int.Parse(closingDateNew);
                }

                if (campaignStatusCampaign.SelectedValue.ToString() == "ALL")
                {
                    sqlBetween = " AND C01SDT >=  " + startDateNews + " AND C01SDT <= " + endDateNews + "";
                    sqlChooseCampaign = " AND C01SDT != 0 AND C01EDT != 0";
                }
                else if (campaignStatusCampaign.SelectedValue.ToString() == "N")
                {
                    //sqlChooseCampaign = " AND C01CST = '" + campaignStatusCampaign.SelectedValue.ToString() + "'";
                    sqlBetween = " AND C01SDT >=  " + startDateNews + " AND C01SDT <= " + endDateNews + "";
                    sqlChooseCampaign = " AND C01CST = '" + campaignStatusCampaign.SelectedValue.ToString() + "'";
                }
                else if (campaignStatusCampaign.SelectedValue.ToString() == "A")
                {
                    //sqlChooseCampaign = " AND C01CST = '" + campaignStatusCampaign.SelectedValue.ToString() + "'";
                    sqlBetween = " AND C01SDT >=  " + startDateNews + " AND C01SDT <= " + endDateNews + "";
                    sqlChooseCampaign = " AND C01CST = '" + campaignStatusCampaign.SelectedValue.ToString() + "'";
                }
                else if (campaignStatusCampaign.SelectedValue.ToString() == "E")
                {
                    //sqlChooseCampaign = " AND C01CST = '" + campaignStatusCampaign.SelectedValue.ToString() + "'";
                    sqlBetween = " AND C01SDT >=  " + startDateNews + " AND C01SDT <= " + endDateNews + "";
                    sqlChooseCampaign = " AND C01CST = '" + campaignStatusCampaign.SelectedValue.ToString() + "' OR C01EDT < " + date97 + "";
                }

                //update defect(AC-0044) 04 / 01 / 2564
                if (campaingName.Text.Trim() != "")
                {
                    //1
                    if ((campaignID.Text.Trim() == "") && (startDate.Text.Trim() == "") && (endDate.Text.Trim() == "") && (closingDate.Text.Trim() == "") && (campaingName.Text.Trim() != ""))
                    {
                        sqlCondition = " AND UPPER(C01CNM) LIKE '%" + campaingName.Text.ToUpper().Trim() + "%'";
                    }
                    //2
                    else if ((campaignID.Text.Trim() == "") && (startDate.Text.Trim() == "") && (endDate.Text.Trim() == "") && (closingDate.Text.Trim() != "") && (campaingName.Text.Trim() != ""))
                    {
                        sqlCondition = " AND UPPER(C01CNM) LIKE '%" + campaingName.Text.ToUpper().Trim() + "%' AND C01CLD = " + closingDateNews + "";
                    }
                    else if ((campaignID.Text.Trim() == "") && (startDate.Text.Trim() == "") && (endDate.Text.Trim() != "") && (closingDate.Text.Trim() == "") && (campaingName.Text.Trim() != ""))
                    {
                        sqlCondition = " AND UPPER(C01CNM) LIKE '%" + campaingName.Text.ToUpper().Trim() + "%' AND C01SDT <= " + endDateNews + "";
                    }
                    else if ((campaignID.Text.Trim() == "") && (startDate.Text.Trim() != "") && (endDate.Text.Trim() == "") && (closingDate.Text.Trim() == "") && (campaingName.Text.Trim() != ""))
                    {
                        sqlCondition = " AND UPPER(C01CNM) LIKE '%" + campaingName.Text.ToUpper().Trim() + "%' AND C01SDT >=  " + startDateNews + "";
                    }
                    else if ((campaignID.Text.Trim() != "") && (startDate.Text.Trim() == "") && (endDate.Text.Trim() == "") && (closingDate.Text.Trim() == "") && (campaingName.Text.Trim() != ""))
                    {
                        sqlCondition = " AND UPPER(C01CNM) LIKE '%" + campaingName.Text.ToUpper().Trim() + "%' AND C01CMP = " + campaignID.Text.Trim() + "";
                    }
                    //3
                    else if ((campaignID.Text.Trim() == "") && (startDate.Text.Trim() == "") && (endDate.Text.Trim() != "") && (closingDate.Text.Trim() != "") && (campaingName.Text.Trim() != ""))
                    {
                        sqlCondition = " AND UPPER(C01CNM) LIKE '%" + campaingName.Text.ToUpper().Trim() + "%'  AND C01SDT <= " + endDateNews + "  AND C01CLD = " + closingDateNews + "";
                    }
                    else if ((campaignID.Text.Trim() == "") && (startDate.Text.Trim() != "") && (endDate.Text.Trim() != "") && (closingDate.Text.Trim() == "") && (campaingName.Text.Trim() != ""))
                    {
                        sqlCondition = " AND UPPER(C01CNM) LIKE '%" + campaingName.Text.ToUpper().Trim() + "%' " + sqlBetween + "";
                    }
                    else if ((campaignID.Text.Trim() != "") && (startDate.Text.Trim() != "") && (endDate.Text.Trim() == "") && (closingDate.Text.Trim() == "") && (campaingName.Text.Trim() != ""))
                    {
                        sqlCondition = " AND UPPER(C01CNM) LIKE '%" + campaingName.Text.ToUpper().Trim() + "%'  AND C01CMP = " + campaignID.Text.Trim() + " AND C01SDT >=  " + startDateNews + "";
                    }
                    else if ((campaignID.Text.Trim() == "") && (startDate.Text.Trim() != "") && (endDate.Text.Trim() == "") && (closingDate.Text.Trim() != "") && (campaingName.Text.Trim() != ""))
                    {
                        sqlCondition = " AND UPPER(C01CNM) LIKE '%" + campaingName.Text.ToUpper().Trim() + "%' AND C01SDT >=  " + startDateNews + " AND C01CLD = " + closingDateNews + "";
                    }
                    else if ((campaignID.Text.Trim() != "") && (startDate.Text.Trim() == "") && (endDate.Text.Trim() == "") && (closingDate.Text.Trim() != "") && (campaingName.Text.Trim() != ""))
                    {
                        sqlCondition = " AND UPPER(C01CNM) LIKE '%" + campaingName.Text.ToUpper().Trim() + "%' AND C01CMP = " + campaignID.Text.Trim() + " AND C01CLD = " + closingDateNews + "";
                    }
                    //4
                    else if ((campaignID.Text.Trim() == "") && (startDate.Text.Trim() != "") && (endDate.Text.Trim() != "") && (closingDate.Text.Trim() != "") && (campaingName.Text.Trim() != ""))
                    {
                        sqlCondition = " AND UPPER(C01CNM) LIKE '%" + campaingName.Text.ToUpper().Trim() + "%' " + sqlBetween + " AND C01CLD = " + closingDateNews + "";
                    }
                    else if ((campaignID.Text.Trim() != "") && (startDate.Text.Trim() == "") && (endDate.Text.Trim() != "") && (closingDate.Text.Trim() != "") && (campaingName.Text.Trim() != ""))
                    {
                        sqlCondition = " AND UPPER(C01CNM) LIKE '%" + campaingName.Text.ToUpper().Trim() + "%' AND C01CMP = " + campaignID.Text.Trim() + " AND C01SDT <= " + endDateNews + "  AND C01CLD = " + closingDateNews + "";
                    }
                    else if ((campaignID.Text.Trim() != "") && (startDate.Text.Trim() != "") && (endDate.Text.Trim() == "") && (closingDate.Text.Trim() != "") && (campaingName.Text.Trim() != ""))
                    {
                        sqlCondition = " AND UPPER(C01CNM) LIKE '%" + campaingName.Text.ToUpper().Trim() + "%' AND C01CMP = " + campaignID.Text.Trim() + " AND C01SDT >=  " + startDateNews + " AND C01CLD = " + closingDateNews + "";
                    }
                    else if ((campaignID.Text.Trim() != "") && (startDate.Text.Trim() != "") && (endDate.Text.Trim() != "") && (closingDate.Text.Trim() == "") && (campaingName.Text.Trim() != ""))
                    {
                        sqlCondition = " AND UPPER(C01CNM) LIKE '%" + campaingName.Text.ToUpper().Trim() + "%' AND C01CMP = " + campaignID.Text.Trim() + "" + sqlBetween + "";
                    }

                    //5
                    else if ((campaignID.Text.Trim() != "") && (startDate.Text.Trim() != "") && (endDate.Text.Trim() != "") && (closingDate.Text.Trim() != "") && (campaingName.Text.Trim() != ""))
                    {
                        sqlCondition = " AND UPPER(C01CNM) LIKE '%" + campaingName.Text.ToUpper().Trim() + "%' AND C01CMP = " + campaignID.Text.Trim() + "" + sqlBetween + " AND C01CLD = " + closingDateNews + "";
                    }
                }
                //#

                else if ((campaignID.Text.Trim() != "") && (startDate.Text.Trim() != "") && (endDate.Text.Trim() != "") && (closingDate.Text.Trim() != ""))
                {
                    sqlCondition = " AND C01CMP = " + campaignID.Text.Trim() + "" + sqlBetween + " AND C01CLD = " + closingDateNews + "";
                }
                else if ((campaignID.Text.Trim() != "") && (startDate.Text.Trim() == "") && (endDate.Text.Trim() == "") && (closingDate.Text.Trim() == ""))
                {
                    sqlCondition = " AND C01CMP = " + campaignID.Text.Trim() + "";
                }
                else if ((campaignID.Text.Trim() == "") && (startDate.Text.Trim() != "") && (endDate.Text.Trim() == "") && (closingDate.Text.Trim() == ""))
                {
                    sqlCondition = " AND C01SDT >=  " + startDateNews + "";
                }
                else if ((campaignID.Text.Trim() == "") && (startDate.Text.Trim() == "") && (endDate.Text.Trim() != "") && (closingDate.Text.Trim() == ""))
                {
                    sqlCondition = " AND C01SDT <= " + endDateNews + "";
                }
                else if ((campaignID.Text.Trim() == "") && (startDate.Text.Trim() == "") && (endDate.Text.Trim() == "") && (closingDate.Text.Trim() != ""))
                {
                    sqlCondition = " AND C01CLD = " + closingDateNews + "";
                }
                else if ((campaignID.Text.Trim() != "") && (startDate.Text.Trim() != "") && (endDate.Text.Trim() == "") && (closingDate.Text.Trim() == ""))
                {
                    sqlCondition = " AND C01CMP = " + campaignID.Text.Trim() + " AND C01SDT >=  " + startDateNews + "";
                }
                else if ((campaignID.Text.Trim() != "") && (startDate.Text.Trim() == "") && (endDate.Text.Trim() != "") && (closingDate.Text.Trim() == ""))
                {
                    sqlCondition = " AND C01CMP = " + campaignID.Text.Trim() + " AND C01SDT <= " + endDateNews + "";
                }
                else if ((campaignID.Text.Trim() != "") && (startDate.Text.Trim() == "") && (endDate.Text.Trim() == "") && (closingDate.Text.Trim() != ""))
                {
                    sqlCondition = " AND C01CMP = " + campaignID.Text.Trim() + " AND C01CLD = " + closingDateNews + "";
                }
                else if ((campaignID.Text.Trim() == "") && (startDate.Text.Trim() != "") && (endDate.Text.Trim() != "") && (closingDate.Text.Trim() == ""))
                {
                    sqlCondition = sqlBetween;
                }
                else if ((campaignID.Text.Trim() == "") && (startDate.Text.Trim() != "") && (endDate.Text.Trim() == "") && (closingDate.Text.Trim() != ""))
                {
                    sqlCondition = " AND C01SDT >=  " + startDateNews + " AND C01CLD = " + closingDateNews + "";
                }
                else if ((campaignID.Text.Trim() == "") && (startDate.Text.Trim() == "") && (endDate.Text.Trim() != "") && (closingDate.Text.Trim() != ""))
                {
                    sqlCondition = " AND C01SDT <= " + endDateNews + " AND C01CLD = " + closingDateNews + "";
                }
                else if ((campaignID.Text.Trim() != "") && (startDate.Text.Trim() != "") && (endDate.Text.Trim() != "") && (closingDate.Text.Trim() == ""))
                {
                    sqlCondition = " AND C01CMP = " + campaignID.Text.Trim() + "" + sqlBetween;
                }
                else if ((campaignID.Text.Trim() != "") && (startDate.Text.Trim() != "") && (endDate.Text.Trim() == "") && (closingDate.Text.Trim() != ""))
                {
                    sqlCondition = " AND C01CMP = " + campaignID.Text.Trim() + " AND C01SDT >=  " + startDateNews + " AND C01CLD = " + closingDateNews + "";
                }
                else if ((campaignID.Text.Trim() != "") && (startDate.Text.Trim() == "") && (endDate.Text.Trim() != "") && (closingDate.Text.Trim() != ""))
                {
                    sqlCondition = " AND C01CMP = " + campaignID.Text.Trim() + " AND C01SDT <= " + endDateNews + " AND C01CLD = " + closingDateNews + "";
                }
                else if ((campaignID.Text.Trim() == "") && (startDate.Text.Trim() != "") && (endDate.Text.Trim() != "") && (closingDate.Text.Trim() != ""))
                {
                    sqlCondition = sqlBetween + " AND C01CLD = " + closingDateNews + "";
                }


                //SqlAll = @"SELECT DISTINCT T44ITM AS T42BRD,T44DES AS T42DES 
                //            FROM ILCP07
                //            JOIN ILTB44 ON C07LNT = T44LTY AND C07PIT = T44ITM AND T44DEL = ''
                //            JOIN ILTB40 ON T44TYP = T40TYP AND T40DEL = ''
                //            JOIN ILTB41 ON T44COD = T41COD AND T44TYP = T41TYP AND T41DEL = ''
                //            JOIN ILTB42 ON T44BRD = T42BRD AND T42DEL = ''
                //            JOIN ILTB43 ON T44TYP = T43TYP AND T44BRD = T43BRD AND
                //            T44COD = T43COD AND T44MDL = T43MDL AND T43DEL = ''
                //            WHERE C07CMP IN(SELECT C01CMP FROM ILCP01 WHERE C01CMP != '0' ";


                //SqlAll = SqlAll + sqlChooseCampaign + sqlCondition + ")";

                SqlAll = "SELECT DISTINCT P10VEN,P10NAM FROM AS400DB01.ILOD0001.ILCP08 WITH (NOLOCK) " +
                         "LEFT JOIN AS400DB01.ILOD0001.ILMS10 WITH (NOLOCK) ON C08VEN = P10VEN " +
                         "LEFT JOIN AS400DB01.ILOD0001.ILMS12 WITH (NOLOCK) ON P10VEN = P12VEN " +
                         "LEFT JOIN AS400DB01.ILOD0001.ILMS16 WITH (NOLOCK) ON P10VEN = P16VEN AND " + date97 + " BETWEEN P16STD AND P16END " +
                         "WHERE C08CMP IN (SELECT DISTINCT C01CMP FROM AS400DB01.ILOD0001.ILCP01 WITH (NOLOCK) WHERE C01BRN = " + Session["BranchApps"] + "";

                SqlAll = SqlAll + sqlChooseCampaign + sqlCondition + ")";

                DS = dataCenter.GetDataset<DataTable>(SqlAll, CommandType.Text).Result.data;

                Session["ds_gvListVendor"] = DS;
                gv_listVendor.DataSource = DS;
                gv_listVendor.DataBind();

            }
            catch (Exception)
            {
                dataCenter.RollbackMssql();
                dataCenter.CloseConnectSQL();
                return;
            }

            dataCenter.CloseConnectSQL();
            #endregion

            #region old
            //string date97 = "";
            //iDB2Command cmd = new iDB2Command();
            //UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            //ilObj.UserInfomation = m_userInfo;
            //ilObj.Call_ILSR97("01", "YMD", m_userInfo.BizInit.ToString(), m_userInfo.BranchNo.ToString(), ref date97);

            //if (startDate.Text.Trim() != "")
            //{
            //    string[] startSplitDate = startDate.Text.Trim().Split('/');
            //    string startDateNew = startSplitDate[2] + startSplitDate[1] + startSplitDate[0];
            //    startDateNews = int.Parse(startDateNew);
            //}

            //if (endDate.Text.Trim() != "")
            //{
            //    string[] endtSplitDate = endDate.Text.Trim().Split('/');
            //    string endDateNew = endtSplitDate[2] + endtSplitDate[1] + endtSplitDate[0];
            //    endDateNews = int.Parse(endDateNew);
            //}

            //if (closingDate.Text.Trim() != "")
            //{
            //    string[] closingSplitDate = closingDate.Text.Trim().Split('/');
            //    string closingDateNew = closingSplitDate[2] + closingSplitDate[1] + closingSplitDate[0];
            //    closingDateNews = int.Parse(closingDateNew);
            //}

            //if (campaignStatusCampaign.SelectedValue.ToString() == "ALL")
            //{
            //    sqlChooseCampaign = "";
            //    sqlBetween = " AND C01SDT >=  " + startDateNews + " AND C01SDT <= " + endDateNews + "";
            //}
            //else
            //{
            //    sqlChooseCampaign = " AND C01CST = '" + campaignStatusCampaign.SelectedValue.ToString() + "'";
            //    sqlBetween = " AND C01SDT >=  " + startDateNews + " AND C01SDT <= " + endDateNews + "";
            //}

            //if ((campaignID.Text.Trim() != "") && (startDate.Text.Trim() != "") && (endDate.Text.Trim() != "") && (closingDate.Text.Trim() != ""))
            //{
            //    sqlCondition = " AND C01CMP = " + campaignID.Text.Trim() + "" + sqlBetween + " AND C01CLD = " + closingDateNews + "";
            //}
            //else if ((campaignID.Text.Trim() != "") && (startDate.Text.Trim() == "") && (endDate.Text.Trim() == "") && (closingDate.Text.Trim() == ""))
            //{
            //    sqlCondition = " AND C01CMP = " + campaignID.Text.Trim() + "";
            //}
            //else if ((campaignID.Text.Trim() == "") && (startDate.Text.Trim() != "") && (endDate.Text.Trim() == "") && (closingDate.Text.Trim() == ""))
            //{
            //    sqlCondition = " AND C01SDT >=  " + startDateNews + "";
            //}
            //else if ((campaignID.Text.Trim() == "") && (startDate.Text.Trim() == "") && (endDate.Text.Trim() != "") && (closingDate.Text.Trim() == ""))
            //{
            //    sqlCondition = " AND C01SDT <= " + endDateNews + "";
            //}
            //else if ((campaignID.Text.Trim() == "") && (startDate.Text.Trim() == "") && (endDate.Text.Trim() == "") && (closingDate.Text.Trim() != ""))
            //{
            //    sqlCondition = " AND C01CLD = " + closingDateNews + "";
            //}
            //else if ((campaignID.Text.Trim() != "") && (startDate.Text.Trim() != "") && (endDate.Text.Trim() == "") && (closingDate.Text.Trim() == ""))
            //{
            //    sqlCondition = " AND C01CMP = " + campaignID.Text.Trim() + " AND C01SDT >=  " + startDateNews + "";
            //}
            //else if ((campaignID.Text.Trim() != "") && (startDate.Text.Trim() == "") && (endDate.Text.Trim() != "") && (closingDate.Text.Trim() == ""))
            //{
            //    sqlCondition = " AND C01CMP = " + campaignID.Text.Trim() + " AND C01SDT <= " + endDateNews + "";
            //}
            //else if ((campaignID.Text.Trim() != "") && (startDate.Text.Trim() == "") && (endDate.Text.Trim() == "") && (closingDate.Text.Trim() != ""))
            //{
            //    sqlCondition = " AND C01CMP = " + campaignID.Text.Trim() + " AND C01CLD = " + closingDateNews + "";
            //}
            //else if ((campaignID.Text.Trim() == "") && (startDate.Text.Trim() != "") && (endDate.Text.Trim() != "") && (closingDate.Text.Trim() == ""))
            //{
            //    sqlCondition = sqlBetween;
            //}
            //else if ((campaignID.Text.Trim() == "") && (startDate.Text.Trim() != "") && (endDate.Text.Trim() == "") && (closingDate.Text.Trim() != ""))
            //{
            //    sqlCondition = " AND C01SDT >=  " + startDateNews + " AND C01CLD = " + closingDateNews + "";
            //}
            //else if ((campaignID.Text.Trim() == "") && (startDate.Text.Trim() == "") && (endDate.Text.Trim() != "") && (closingDate.Text.Trim() != ""))
            //{
            //    sqlCondition = " AND C01SDT <= " + endDateNews + " AND C01CLD = " + closingDateNews + "";
            //}
            //else if ((campaignID.Text.Trim() != "") && (startDate.Text.Trim() != "") && (endDate.Text.Trim() != "") && (closingDate.Text.Trim() == ""))
            //{
            //    sqlCondition = " AND C01CMP = " + campaignID.Text.Trim() + "" + sqlBetween;
            //}
            //else if ((campaignID.Text.Trim() != "") && (startDate.Text.Trim() != "") && (endDate.Text.Trim() == "") && (closingDate.Text.Trim() != ""))
            //{
            //    sqlCondition = " AND C01CMP = " + campaignID.Text.Trim() + " AND C01SDT >=  " + startDateNews + " AND C01CLD = " + closingDateNews + "";
            //}
            //else if ((campaignID.Text.Trim() != "") && (startDate.Text.Trim() == "") && (endDate.Text.Trim() != "") && (closingDate.Text.Trim() != ""))
            //{
            //    sqlCondition = " AND C01CMP = " + campaignID.Text.Trim() + " AND C01SDT <= " + endDateNews + " AND C01CLD = " + closingDateNews + "";
            //}
            //else if ((campaignID.Text.Trim() == "") && (startDate.Text.Trim() != "") && (endDate.Text.Trim() != "") && (closingDate.Text.Trim() != ""))
            //{
            //    sqlCondition = sqlBetween + " AND C01CLD = " + closingDateNews + "";
            //}
            //else
            //{

            //}

            //SqlAll = "SELECT C01CMP, C01BRN, C01CTY, C01CNM, C01SDT, C01EDT, C01CLD, CASE WHEN C01EDT < " + date97 + " THEN 'E' ELSE C01CST END AS C01CST, C01LTY FROM ILCP01 WHERE C01BRN = " + Session["BranchApps"] + " AND C01EDT < " + date97 + "";

            //SqlAll = SqlAll + sqlChooseCampaign + sqlCondition;

            //DataSet DS = new DataSet();

            //ilObj.UserInfomation = m_userInfo;

            //DS = dataCenter.GetDataset<DataTable>(SqlAll, CommandType.Text).Result.data;

            //cmd.CommandText = SqlAll;
            //try
            //{
            //    int insertILCM01 = ilObj.ExecuteNonQuery(cmd);

            //    if (insertILCM01 == -1)
            //    {
            //        dataCenter.RollbackMssql();
            //        dataCenter.CloseConnectSQL();

            //        Msg = "Please check command query ! Condition : " + sqlCondition + "";
            //        MsgHText = "Error Query";
            //        SET_MSG();

            //        return;
            //    }

            //}
            //catch (Exception)
            //{

            //    dataCenter.RollbackMssql();
            //    dataCenter.CloseConnectSQL();

            //    Msg = "The data cannot be select";
            //    MsgHText = "Error";
            //    SET_MSG();


            //    return;
            //}
            //Session["ds_gvListVendor"] = DS;
            //gv_listVendor.DataSource = Session["ds_gvListVendor"];
            //gv_listVendor.DataBind();

            //if (gv_listVendor.Rows.Count == 0)
            //{
            //    lblMsgAlertApp.Text = "Data not found for searching ";
            //    PopupAlertApp.ShowOnPageLoad = true;
            //}

            //dataCenter.CloseConnectSQL();
            #endregion
        }
        #endregion

        #region List data from product
        private void LIST_DATA_SELECT_PRODUCT()
        {
            string date97 = "";
            iDB2Command cmd = new iDB2Command();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            CheckUserSessionTimeout(m_userInfo);
            ilObj.UserInfomation = m_userInfo;
            ILDataSubroutine iLDataSubroutine = new ILDataSubroutine();
            iLDataSubroutine.Call_ILSR97("01", "YMD", m_userInfo.BizInit.ToString(), m_userInfo.BranchNo.ToString(), ref date97);
            //case sql search 1 unit
            if ((productType.Text.Trim() != "") && (productCode.Text.Trim() == "") && (brandTxt.Text.Trim() == "") && (modelTxt.Text.Trim() == "") && (productItem.Text.Trim() == ""))
            {
                sqlCondition = " WHERE CHAR(T44TYP) LIKE '%" + productType.Text.Trim() + "%'  AND UPPER(T40DES) LIKE '" + typeName.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() == "") && (productCode.Text.Trim() != "") && (brandTxt.Text.Trim() == "") && (modelTxt.Text.Trim() == "") && (productItem.Text.Trim() == ""))
            {
                sqlCondition = " WHERE CHAR(T44COD) LIKE '%" + productCode.Text.Trim() + "%'  AND UPPER(T41DES) LIKE '" + codeName.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() == "") && (productCode.Text.Trim() == "") && (brandTxt.Text.Trim() != "") && (modelTxt.Text.Trim() == "") && (productItem.Text.Trim() == ""))
            {
                sqlCondition = " WHERE CHAR(T44BRD) LIKE '%" + brandTxt.Text.Trim() + "%'  AND UPPER(T42DES) LIKE '" + brandName.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() == "") && (productCode.Text.Trim() == "") && (brandTxt.Text.Trim() == "") && (modelTxt.Text.Trim() != "") && (productItem.Text.Trim() == ""))
            {
                sqlCondition = " WHERE CHAR(T44MDL) LIKE '%" + modelTxt.Text.Trim() + "%'  AND UPPER(T43DES) LIKE '" + modelName.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() == "") && (productCode.Text.Trim() == "") && (brandTxt.Text.Trim() == "") && (modelTxt.Text.Trim() == "") && (productItem.Text.Trim() != ""))
            {
                sqlCondition = " WHERE CHAR(T44ITM) LIKE '%" + productItem.Text.Trim() + "%'  AND UPPER(T44DES) LIKE '" + productItemDes.Text.ToUpper().Trim() + "%'";
            }

            //case sql search 2 unit
            else if ((productType.Text.Trim() != "") && (productCode.Text.Trim() != "") && (brandTxt.Text.Trim() == "") && (modelTxt.Text.Trim() == "") && (productItem.Text.Trim() == ""))
            {
                sqlCondition += " WHERE CHAR(T44TYP) LIKE '%" + productType.Text.Trim() + "%'  AND UPPER(T40DES) LIKE '" + typeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44COD) LIKE '%" + productCode.Text.Trim() + "%'  AND UPPER(T41DES) LIKE '" + codeName.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() != "") && (productCode.Text.Trim() == "") && (brandTxt.Text.Trim() != "") && (modelTxt.Text.Trim() == "") && (productItem.Text.Trim() == ""))
            {
                sqlCondition += " WHERE CHAR(T44TYP) LIKE '%" + productType.Text.Trim() + "%'  AND UPPER(T40DES) LIKE '" + typeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44BRD) LIKE '%" + brandTxt.Text.Trim() + "%'  AND UPPER(T42DES) LIKE '" + brandName.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() != "") && (productCode.Text.Trim() == "") && (brandTxt.Text.Trim() == "") && (modelTxt.Text.Trim() != "") && (productItem.Text.Trim() == ""))
            {
                sqlCondition += " WHERE CHAR(T44TYP) LIKE '%" + productType.Text.Trim() + "%'  AND UPPER(T40DES) LIKE '" + typeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44MDL) LIKE '%" + modelTxt.Text.Trim() + "%'  AND UPPER(T43DES) LIKE '" + modelName.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() != "") && (productCode.Text.Trim() == "") && (brandTxt.Text.Trim() == "") && (modelTxt.Text.Trim() == "") && (productItem.Text.Trim() != ""))
            {
                sqlCondition += " WHERE CHAR(T44TYP) LIKE '%" + productType.Text.Trim() + "%'  AND UPPER(T40DES) LIKE '" + typeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44ITM) LIKE '%" + productItem.Text.Trim() + "%'  AND UPPER(T44DES) LIKE '" + productItemDes.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() == "") && (productCode.Text.Trim() != "") && (brandTxt.Text.Trim() != "") && (modelTxt.Text.Trim() == "") && (productItem.Text.Trim() == ""))
            {
                sqlCondition += " WHERE CHAR(T44COD) LIKE '%" + productCode.Text.Trim() + "%'  AND UPPER(T41DES) LIKE '" + codeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44BRD) LIKE '%" + brandTxt.Text.Trim() + "%'  AND UPPER(T42DES) LIKE '" + brandName.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() == "") && (productCode.Text.Trim() != "") && (brandTxt.Text.Trim() == "") && (modelTxt.Text.Trim() != "") && (productItem.Text.Trim() == ""))
            {
                sqlCondition += " WHERE CHAR(T44COD) LIKE '%" + productCode.Text.Trim() + "%'  AND UPPER(T41DES) LIKE '" + codeName.Text.ToUpper().Trim() + "%'";
                sqlCondition += " AND CHAR(T44MDL) LIKE '%" + modelTxt.Text.Trim() + "%'  AND UPPER(T43DES) LIKE '" + modelName.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() == "") && (productCode.Text.Trim() != "") && (brandTxt.Text.Trim() == "") && (modelTxt.Text.Trim() == "") && (productItem.Text.Trim() != ""))
            {
                sqlCondition += " WHERE CHAR(T44COD) LIKE '%" + productCode.Text.Trim() + "%'  AND UPPER(T41DES) LIKE '" + codeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44ITM) LIKE '%" + productItem.Text.Trim() + "%'  AND UPPER(T44DES) LIKE '" + productItemDes.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() == "") && (productCode.Text.Trim() == "") && (brandTxt.Text.Trim() != "") && (modelTxt.Text.Trim() != "") && (productItem.Text.Trim() == ""))
            {
                sqlCondition += " WHERE CHAR(T44BRD) LIKE '%" + brandTxt.Text.Trim() + "%'  AND UPPER(T42DES) LIKE '" + brandName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44MDL) LIKE '%" + modelTxt.Text.Trim() + "%'  AND UPPER(T43DES) LIKE '" + modelName.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() == "") && (productCode.Text.Trim() == "") && (brandTxt.Text.Trim() != "") && (modelTxt.Text.Trim() == "") && (productItem.Text.Trim() != ""))
            {
                sqlCondition += " WHERE CHAR(T44BRD) LIKE '%" + brandTxt.Text.Trim() + "%'  AND UPPER(T42DES) LIKE '" + brandName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44ITM) LIKE '%" + productItem.Text.Trim() + "%'  AND UPPER(T44DES) LIKE '" + productItemDes.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() == "") && (productCode.Text.Trim() == "") && (brandTxt.Text.Trim() == "") && (modelTxt.Text.Trim() != "") && (productItem.Text.Trim() != ""))
            {
                sqlCondition += " WHERE CHAR(T44MDL) LIKE '%" + modelTxt.Text.Trim() + "%'  AND UPPER(T43DES) LIKE '" + modelName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44ITM) LIKE '%" + productItem.Text.Trim() + "%'  AND UPPER(T44DES) LIKE '" + productItemDes.Text.ToUpper().Trim() + "%'";
            }

            //case sql search 3 unit
            else if ((productType.Text.Trim() != "") && (productCode.Text.Trim() != "") && (brandTxt.Text.Trim() != "") && (modelTxt.Text.Trim() == "") && (productItem.Text.Trim() == ""))
            {
                sqlCondition += " WHERE CHAR(T44TYP) LIKE '%" + productType.Text.Trim() + "%'  AND UPPER(T40DES) LIKE '" + typeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44COD) LIKE '%" + productCode.Text.Trim() + "%'  AND UPPER(T41DES) LIKE '" + codeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44BRD) LIKE '%" + brandTxt.Text.Trim() + "%'  AND UPPER(T42DES) LIKE '" + brandName.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() != "") && (productCode.Text.Trim() != "") && (brandTxt.Text.Trim() == "") && (modelTxt.Text.Trim() != "") && (productItem.Text.Trim() == ""))
            {
                sqlCondition += " WHERE CHAR(T44TYP) LIKE '%" + productType.Text.Trim() + "%'  AND UPPER(T40DES) LIKE '" + typeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44COD) LIKE '%" + productCode.Text.Trim() + "%'  AND UPPER(T41DES) LIKE '" + codeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44MDL) LIKE '%" + modelTxt.Text.Trim() + "%'  AND UPPER(T43DES) LIKE '" + modelName.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() != "") && (productCode.Text.Trim() != "") && (brandTxt.Text.Trim() == "") && (modelTxt.Text.Trim() == "") && (productItem.Text.Trim() != ""))
            {
                sqlCondition += " WHERE CHAR(T44TYP) LIKE '%" + productType.Text.Trim() + "%'  AND UPPER(T40DES) LIKE '" + typeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44COD) LIKE '%" + productCode.Text.Trim() + "%'  AND UPPER(T41DES) LIKE '" + codeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44ITM) LIKE '%" + productItem.Text.Trim() + "%'  AND UPPER(T44DES) LIKE '" + productItemDes.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() != "") && (productCode.Text.Trim() == "") && (brandTxt.Text.Trim() != "") && (modelTxt.Text.Trim() != "") && (productItem.Text.Trim() == ""))
            {
                sqlCondition += " WHERE CHAR(T44TYP) LIKE '%" + productType.Text.Trim() + "%'  AND UPPER(T40DES) LIKE '" + typeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44BRD) LIKE '%" + brandTxt.Text.Trim() + "%'  AND UPPER(T42DES) LIKE '" + brandName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44MDL) LIKE '%" + modelTxt.Text.Trim() + "%'  AND UPPER(T43DES) LIKE '" + modelName.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() != "") && (productCode.Text.Trim() == "") && (brandTxt.Text.Trim() != "") && (modelTxt.Text.Trim() == "") && (productItem.Text.Trim() != ""))
            {
                sqlCondition += " WHERE CHAR(T44TYP) LIKE '%" + productType.Text.Trim() + "%'  AND UPPER(T40DES) LIKE '" + typeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44BRD) LIKE '%" + brandTxt.Text.Trim() + "%'  AND UPPER(T42DES) LIKE '" + brandName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44ITM) LIKE '%" + productItem.Text.Trim() + "%'  AND UPPER(T44DES) LIKE '" + productItemDes.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() != "") && (productCode.Text.Trim() == "") && (brandTxt.Text.Trim() == "") && (modelTxt.Text.Trim() != "") && (productItem.Text.Trim() != ""))
            {
                sqlCondition += " WHERE CHAR(T44TYP) LIKE '%" + productType.Text.Trim() + "%'  AND UPPER(T40DES) LIKE '" + typeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44MDL) LIKE '%" + modelTxt.Text.Trim() + "%'  AND UPPER(T43DES) LIKE '" + modelName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44ITM) LIKE '%" + productItem.Text.Trim() + "%'  AND UPPER(T44DES) LIKE '" + productItemDes.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() == "") && (productCode.Text.Trim() != "") && (brandTxt.Text.Trim() != "") && (modelTxt.Text.Trim() != "") && (productItem.Text.Trim() == ""))
            {
                sqlCondition += " WHERE CHAR(T44COD) LIKE '%" + productCode.Text.Trim() + "%'  AND UPPER(T41DES) LIKE '" + codeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44BRD) LIKE '%" + brandTxt.Text.Trim() + "%'  AND UPPER(T42DES) LIKE '" + brandName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44MDL) LIKE '%" + modelTxt.Text.Trim() + "%'  AND UPPER(T43DES) LIKE '" + modelName.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() == "") && (productCode.Text.Trim() != "") && (brandTxt.Text.Trim() != "") && (modelTxt.Text.Trim() == "") && (productItem.Text.Trim() != ""))
            {
                sqlCondition += " WHERE CHAR(T44COD) LIKE '%" + productCode.Text.Trim() + "%'  AND UPPER(T41DES) LIKE '" + codeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44BRD) LIKE '%" + brandTxt.Text.Trim() + "%'  AND UPPER(T42DES) LIKE '" + brandName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44ITM) LIKE '%" + productItem.Text.Trim() + "%'  AND UPPER(T44DES) LIKE '" + productItemDes.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() == "") && (productCode.Text.Trim() != "") && (brandTxt.Text.Trim() == "") && (modelTxt.Text.Trim() != "") && (productItem.Text.Trim() != ""))
            {
                sqlCondition += " WHERE CHAR(T44COD) LIKE '%" + productCode.Text.Trim() + "%'  AND UPPER(T41DES) LIKE '" + codeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44MDL) LIKE '%" + modelTxt.Text.Trim() + "%'  AND UPPER(T43DES) LIKE '" + modelName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44ITM) LIKE '%" + productItem.Text.Trim() + "%'  AND UPPER(T44DES) LIKE '" + productItemDes.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() == "") && (productCode.Text.Trim() == "") && (brandTxt.Text.Trim() != "") && (modelTxt.Text.Trim() != "") && (productItem.Text.Trim() != ""))
            {
                sqlCondition += " WHERE CHAR(T44BRD) LIKE '%" + brandTxt.Text.Trim() + "%'  AND UPPER(T42DES) LIKE '" + brandName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44MDL) LIKE '%" + modelTxt.Text.Trim() + "%'  AND UPPER(T43DES) LIKE '" + modelName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44ITM) LIKE '%" + productItem.Text.Trim() + "%'  AND UPPER(T44DES) LIKE '" + productItemDes.Text.ToUpper().Trim() + "%'";
            }

            //case sql search 4 unit
            else if ((productType.Text.Trim() != "") && (productCode.Text.Trim() != "") && (brandTxt.Text.Trim() != "") && (modelTxt.Text.Trim() != "") && (productItem.Text.Trim() == ""))
            {
                sqlCondition += " WHERE CHAR(T44TYP) LIKE '%" + productType.Text.Trim() + "%'  AND UPPER(T40DES) LIKE '" + typeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44COD) LIKE '%" + productCode.Text.Trim() + "%'  AND UPPER(T41DES) LIKE '" + codeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44BRD) LIKE '%" + brandTxt.Text.Trim() + "%'  AND UPPER(T42DES) LIKE '" + brandName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44MDL) LIKE '%" + modelTxt.Text.Trim() + "%'  AND UPPER(T43DES) LIKE '" + modelName.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() != "") && (productCode.Text.Trim() != "") && (brandTxt.Text.Trim() != "") && (modelTxt.Text.Trim() == "") && (productItem.Text.Trim() != ""))
            {
                sqlCondition += " WHERE CHAR(T44TYP) LIKE '%" + productType.Text.Trim() + "%'  AND UPPER(T40DES) LIKE '" + typeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44COD) LIKE '%" + productCode.Text.Trim() + "%'  AND UPPER(T41DES) LIKE '" + codeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44BRD) LIKE '%" + brandTxt.Text.Trim() + "%'  AND UPPER(T42DES) LIKE '" + brandName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44ITM) LIKE '%" + productItem.Text.Trim() + "%'  AND UPPER(T44DES) LIKE '" + productItemDes.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() != "") && (productCode.Text.Trim() != "") && (brandTxt.Text.Trim() == "") && (modelTxt.Text.Trim() != "") && (productItem.Text.Trim() != ""))
            {
                sqlCondition += " WHERE CHAR(T44TYP) LIKE '%" + productType.Text.Trim() + "%'  AND UPPER(T40DES) LIKE '" + typeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44COD) LIKE '%" + productCode.Text.Trim() + "%'  AND UPPER(T41DES) LIKE '" + codeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44MDL) LIKE '%" + modelTxt.Text.Trim() + "%'  AND UPPER(T43DES) LIKE '" + modelName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44ITM) LIKE '%" + productItem.Text.Trim() + "%'  AND UPPER(T44DES) LIKE '" + productItemDes.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() != "") && (productCode.Text.Trim() == "") && (brandTxt.Text.Trim() != "") && (modelTxt.Text.Trim() != "") && (productItem.Text.Trim() != ""))
            {
                sqlCondition += " WHERE CHAR(T44TYP) LIKE '%" + productType.Text.Trim() + "%'  AND UPPER(T40DES) LIKE '" + typeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44BRD) LIKE '%" + brandTxt.Text.Trim() + "%'  AND UPPER(T42DES) LIKE '" + brandName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44MDL) LIKE '%" + modelTxt.Text.Trim() + "%'  AND UPPER(T43DES) LIKE '" + modelName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44ITM) LIKE '%" + productItem.Text.Trim() + "%'  AND UPPER(T44DES) LIKE '" + productItemDes.Text.ToUpper().Trim() + "%'";
            }
            else if ((productType.Text.Trim() == "") && (productCode.Text.Trim() != "") && (brandTxt.Text.Trim() != "") && (modelTxt.Text.Trim() != "") && (productItem.Text.Trim() != ""))
            {
                sqlCondition += " WHERE CHAR(T44COD) LIKE '%" + productCode.Text.Trim() + "%'  AND UPPER(T41DES) LIKE '" + codeName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44BRD) LIKE '%" + brandTxt.Text.Trim() + "%'  AND UPPER(T42DES) LIKE '" + brandName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44MDL) LIKE '%" + modelTxt.Text.Trim() + "%'  AND UPPER(T43DES) LIKE '" + modelName.Text.ToUpper().Trim() + "%' ";
                sqlCondition += " AND CHAR(T44ITM) LIKE '%" + productItem.Text.Trim() + "%'  AND UPPER(T44DES) LIKE '" + productItemDes.Text.ToUpper().Trim() + "%'";
            }

            //case sql search 5 unit
            else if ((productType.Text.Trim() != "") && (productCode.Text.Trim() != "") && (brandTxt.Text.Trim() != "") && (modelTxt.Text.Trim() != "") && (productItem.Text.Trim() != ""))
            {
                sqlCondition += " WHERE CHAR(T44TYP) LIKE '%" + productType.Text.Trim() + "%' AND UPPER(T40DES) LIKE '" + typeName.Text.ToUpper().Trim() + "%'";
                sqlCondition += " AND CHAR(T44COD) LIKE '%" + productCode.Text.Trim() + "%' AND UPPER(T41DES) LIKE '" + codeName.Text.ToUpper().Trim() + "%'";
                sqlCondition += " AND CHAR(T44BRD) LIKE '%" + brandTxt.Text.Trim() + "%' AND UPPER(T42DES) LIKE '" + brandName.Text.ToUpper().Trim() + "%'";
                sqlCondition += " AND CHAR(T44MDL) LIKE '%" + modelTxt.Text.Trim() + "%' AND UPPER(T43DES) LIKE '" + modelName.Text.ToUpper().Trim() + "%'";
                sqlCondition += " AND CHAR(T44ITM) LIKE '%" + productItem.Text.Trim() + "%'  AND UPPER(T44DES) LIKE '" + productItemDes.Text.ToUpper().Trim() + "%'";
            }

            //case sql search 1 unit
            //update defect(AC-0044) 04 / 01 / 2564
            else if ((typeName.Text.Trim() != "") || (codeName.Text.Trim() != "") || (brandName.Text.Trim() != "") || (modelName.Text.Trim() != "") || (productItemDes.Text.Trim() != ""))
            {
                sqlCondition += " WHERE T44DEL = '' ";
                if (typeName.Text.Trim() != "")
                {
                    sqlCondition += " AND UPPER(T40DES) LIKE '%" + typeName.Text.ToUpper().Trim() + "%'";
                }
                if (codeName.Text.Trim() != "")
                {
                    sqlCondition += " AND UPPER(T41DES) LIKE '%" + codeName.Text.ToUpper().Trim() + "%'";
                }
                if (brandName.Text.Trim() != "")
                {
                    sqlCondition += " AND UPPER(T42DES) LIKE '%" + brandName.Text.ToUpper().Trim() + "%'";
                }
                if (modelName.Text.Trim() != "")
                {
                    sqlCondition += " AND UPPER(T43DES) LIKE '%" + modelName.Text.ToUpper().Trim() + "%'";
                }
                if (productItemDes.Text.Trim() != "")
                {
                    sqlCondition += " AND UPPER(T44DES) LIKE '%" + productItemDes.Text.ToUpper().Trim() + "%'";
                }
            }
            //#

            //SqlAll = "SELECT C01CMP, C01BRN, C01CTY, C01CNM, C01SDT, C01EDT, C01CLD, CASE WHEN C01EDT < " + date97 + " THEN 'E' ELSE C01CST END AS C01CST, C01LTY FROM ILCP01" +
            //   " WHERE C01CMP IN(SELECT DISTINCT C07CMP FROM ILCP07 " +
            //   " JOIN ILCP09 ON C07CMP = C09CMP AND C09BRN = '" + Session["BranchApps"] + "'" +
            //   " LEFT JOIN ILTB44 ON C07LNT = T44LTY AND C07PIT = T44ITM AND T44DEL = '' " +
            //   " LEFT JOIN ILTB40 ON T44TYP = T40TYP AND T40DEL = '' " +
            //   " LEFT JOIN ILTB41 ON T44COD = T41COD AND T44TYP = T41TYP AND T41DEL = '' " +
            //   " LEFT JOIN ILTB42 ON T44BRD = T42BRD AND T42DEL = '' " +
            //   " LEFT JOIN ILTB43 ON T44TYP = T43TYP AND T44BRD = T43BRD AND " +
            //   " T44COD = T43COD AND T44MDL = T43MDL AND T43DEL = ''";

            SqlAll = "SELECT DISTINCT P10VEN,P10NAM FROM AS400DB01.ILOD0001.ILCP08 WITH (NOLOCK) " +
                     " LEFT JOIN AS400DB01.ILOD0001.ILMS10 WITH (NOLOCK) ON C08VEN = P10VEN " +
                     " LEFT JOIN AS400DB01.ILOD0001.ILMS12 WITH (NOLOCK) ON P10VEN = P12VEN " +
                     " LEFT JOIN AS400DB01.ILOD0001.ILMS16 WITH (NOLOCK) ON P10VEN = P16VEN AND " + date97 + " BETWEEN P16STD AND P16END " +
                     " WHERE C08CMP IN (SELECT DISTINCT C07CMP FROM AS400DB01.ILOD0001.ILCP07 WITH (NOLOCK) " +
                     " LEFT JOIN AS400DB01.ILOD0001.ILCP09 WITH (NOLOCK) ON C07CMP = C09CMP AND C09BRN = '" + Session["BranchApps"] + "' " +
                     " LEFT JOIN AS400DB01.ILOD0001.ILTB44 WITH (NOLOCK) ON C07LNT = T44LTY AND C07PIT = T44ITM " +
                     " LEFT JOIN AS400DB01.ILOD0001.ILTB40 WITH (NOLOCK) ON T44TYP = T40TYP AND T40DEL = '' " +
                     " LEFT JOIN AS400DB01.ILOD0001.ILTB41 WITH (NOLOCK) ON T44COD = T41COD AND T44TYP = T41TYP AND T41DEL = '' " +
                     " LEFT JOIN AS400DB01.ILOD0001.ILTB42 WITH (NOLOCK) ON T44BRD = T42BRD AND T42DEL = '' " +
                     " LEFT JOIN AS400DB01.ILOD0001.ILTB43 WITH (NOLOCK) ON T44TYP = T43TYP AND T44BRD = T43BRD AND " +
                     " T44COD = T43COD AND T44MDL = T43MDL AND T43DEL = ''";

            if (String.IsNullOrEmpty(sqlCondition.Trim()))
            {
                SqlAll = SqlAll + ") ";
            }
            else
            {
                SqlAll = SqlAll + sqlCondition + ") ";
            }
            //SqlAll = SqlAll + sqlChooseCampaign + sqlCondition;

            DataSet DS = new DataSet();
            CheckUserSessionTimeout(m_userInfo);
            ilObj.UserInfomation = m_userInfo;

            DS = dataCenter.GetDataset<DataTable>(SqlAll, CommandType.Text).Result.data;

            //cmd.CommandText = SqlAll;
            //try
            //{
            //    bool transaction = dataCenter.Sqltr == null ? true : false;
            //    var insertILCM01 = dataCenter.Execute(cmd.CommandText, CommandType.Text, transaction).Result.afrows;
            //    if (insertILCM01 == -1)
            //    {
            //        dataCenter.RollbackMssql();
            //        dataCenter.CloseConnectSQL();

            //        Msg = "Please check command query ! Condition : " + sqlCondition + "";
            //        MsgHText = "Error Query";
            //        SET_MSG();

            //        return;
            //    }

            //}
            //catch (Exception)
            //{

            //    dataCenter.RollbackMssql();
            //    dataCenter.CloseConnectSQL();

            //    Msg = "The data cannot be select";
            //    MsgHText = "Error";
            //    SET_MSG();


            //    return;
            //}

            Session["ds_gvListVendor"] = DS;
            gv_listVendor.DataSource = DS; //Session["ds_gvListVendor"];
            gv_listVendor.DataBind();

            if (gv_listVendor.Rows.Count == 0)
            {
                lblMsgAlertApp.Text = "Data not found for searching ";
                PopupAlertApp.ShowOnPageLoad = true;
            }

            dataCenter.CloseConnectSQL();

        }
        #endregion

        #region List data from vendor
        private void DATA_ILMS16()
        {
            SqlAll = "SELECT DISTINCT UPPER(P16RNK) AS P16RNK FROM AS400DB01.ILOD0001.ILMS16 WITH (NOLOCK) ORDER BY P16RNK";
            DataSet DS_ILMS16 = new DataSet();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            CheckUserSessionTimeout(m_userInfo);
            ilObj.UserInfomation = m_userInfo;

            DS_ILMS16 = dataCenter.GetDataset<DataTable>(SqlAll, CommandType.Text).Result.data;

            ddlRank.DataSource = DS_ILMS16;
            ddlRank.DataTextField = "P16RNK";
            ddlRank.DataValueField = "P16RNK";
            ddlRank.Items.Insert(0, new ListItem("- -Select- -", ""));
            ddlRank.DataBind();
        }
        private void LIST_DATA_SELECT_VENDOR()
        {

            iDB2Command cmd = new iDB2Command();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            CheckUserSessionTimeout(m_userInfo);
            ilObj.UserInfomation = m_userInfo;
            try
            {
                if (vendorCode.Text.Trim() != "")
                {
                    sqlCondition += " AND P10VEN = " + vendorCode.Text.Trim();
                }
                if (vendorName.Text.Trim() != "")
                {
                    sqlCondition += " AND UPPER(P10NAM) LIKE '%" + vendorName.Text.ToUpper().Trim() + "%'";
                }
                if (oldVendorCode.Text.Trim() != "")
                {
                    sqlCondition += " AND UPPER(P10FIL) LIKE '%" + oldVendorCode.Text.ToUpper().Trim() + "%'";
                }
                if (odTxt.Text.Trim() != "")
                {
                    sqlCondition += " AND P12ODR = " + odTxt.Text.Trim();
                }
                if (wqTxt.Text.Trim() != "")
                {
                    sqlCondition += " AND P12WOR = " + wqTxt.Text.Trim();
                }
                if (ddlRank.SelectedValue.ToString() != "")
                {
                    sqlCondition += " AND P16RNK ='" + ddlRank.SelectedValue.ToString() + "'";
                }


                SqlAll = @"SELECT DISTINCT P10VEN,P10NAM FROM AS400DB01.ILOD0001.ILMS10 WITH (NOLOCK)
                            LEFT JOIN AS400DB01.ILOD0001.ILMS12 WITH (NOLOCK) ON P10VEN = P12VEN 
                            LEFT JOIN AS400DB01.ILOD0001.ILMS16 WITH (NOLOCK) ON P10VEN = P16VEN 
                            WHERE  P16STS = ''  AND P10DEL = '' " + sqlCondition + "";


                DataSet DS = new DataSet();
                CheckUserSessionTimeout(m_userInfo);
                ilObj.UserInfomation = m_userInfo;

                DS = dataCenter.GetDataset<DataTable>(SqlAll, CommandType.Text).Result.data;

                cmd.CommandText = SqlAll;
                Session["ds_gvListVendor"] = DS;
                gv_listVendor.DataSource = DS;
                gv_listVendor.DataBind();

                if (gv_listVendor.Rows.Count == 0)
                {
                    lblMsgAlertApp.Text = "Data not found for searching ";
                    PopupAlertApp.ShowOnPageLoad = true;
                }

            }
            catch (Exception)
            {
                dataCenter.RollbackMssql();
                dataCenter.CloseConnectSQL();

                Msg = "The data cannot be searching";
                MsgHText = "Error";
                SET_MSG();


                return;
            }
            dataCenter.CloseConnectSQL();
        }
        //private void LIST_DATA_SELECT_VENDOR()
        //{
        //try
        //{
        //    DataSet DS = new DataSet();
        //    UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
        //    ilObj.UserInfomation = m_userInfo;

        //    //SqlAll = "SELECT P10VEN,P10NAM FROM ILMS10 WHERE P10BCD = 'SCB'";
        //    SqlAll = "SELECT P10VEN,P10NAM FROM ILMS10 ";

        //    if (!String.IsNullOrEmpty(vendorCode.Text))
        //    {
        //        SqlAll += "WHERE P10VEN LIKE '" + vendorCode.Text + "%'";
        //    }

        //    DS = dataCenter.GetDataset<DataTable>(SqlAll, CommandType.Text).Result.data;

        //    gv_listVendor.DataSource = DS;
        //    gv_listVendor.DataBind();

        //    string date97 = "";
        //    iDB2Command cmd = new iDB2Command();
        //    UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
        //    CheckUserSessionTimeout(m_userInfo);
        //    ilObj.UserInfomation = m_userInfo;
        //    ilObj.Call_ILSR97("01", "YMD", m_userInfo.BizInit.ToString(), m_userInfo.BranchNo.ToString(), ref date97);

        //    string sqlwhere = "";
        //    if (vendorCode.Text != "")
        //    {
        //        SqlAll = "SELECT DISTINCT P10VEN,P10NAM,P10FIL,P12ODR,P12WOR FROM ILMS10 LEFT JOIN ILMS12 ON P10VEN = P12VEN " +
        //                 "LEFT JOIN ILMS16 ON P10VEN = P16VEN AND " + date97 + " BETWEEN P16STD AND P16END " +
        //                 " WHERE P10VEN LIKE'" + vendorCode.Text + "%'";
        //    }
        //    else
        //    {
        //        SqlAll = "SELECT DISTINCT P10VEN,P10NAM,P10FIL,P12ODR,P12WOR FROM ILMS10 LEFT JOIN ILMS12 ON P10VEN = P12VEN " +
        //                 "LEFT JOIN ILMS16 ON P10VEN = P16VEN AND " + date97 + " BETWEEN P16STD AND P16END " +
        //                 " WHERE P10VEN LIKE'" + vendorCode.Text + "%'";
        //    }

        //    if (ddlSearchVendor.SelectedValue == "CV" && txtSearchVendor.Text.Trim() != "")
        //    {
        //        sqlwhere += " AND P10VEN = " + txtSearchVendor.Text.Trim() + " AND P10DEL = ''  ORDER BY P10NAM, P10VEN";
        //    }
        //    else if (ddlSearchVendor.SelectedValue == "DV" && txtSearchVendor.Text.Trim() != "")
        //    {
        //        sqlwhere += " AND P10NAM like '" + txtSearchVendor.Text.ToUpper().Trim() + "%' AND P10DEL = ''  ORDER BY P10NAM, P10VEN";
        //    }
        //    else
        //    {
        //        sqlwhere += " AND P10DEL = '' ORDER BY P10NAM, P10VEN ";
        //    }
        //    SqlAll = SqlAll + sqlwhere;

        //    DataSet DS = new DataSet();
        //    //UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
        //    //ilObj.UserInfomation = m_userInfo;

        //    DS = dataCenter.GetDataset<DataTable>(SqlAll, CommandType.Text).Result.data;

        //    Session["ds_gvListVendor"] = DS;
        //    gv_listVendor.DataSource = DS;
        //    gv_listVendor.DataBind();
        //}
        //catch (Exception)
        //{
        //    dataCenter.RollbackMssql();
        //    dataCenter.CloseConnectSQL();
        //    return;
        //}

        //dataCenter.CloseConnectSQL();


        //}

        protected void SELECT_VENDOR_ONCHANGE(object sender, EventArgs e)
        {
            if (int.Parse(vendorCode.Text.Length.ToString()) >= 9)
            {
                SqlAll = " SELECT P16RNK,SUBSTRING(CAST(P16STD AS varchar), 7, 2) + '/' + SUBSTRING(CAST(P16STD AS varchar), 5, 2) + '/' + SUBSTRING(CAST(P16STD AS varchar), 1, 4) + '@' + SUBSTRING(CAST(P16END AS varchar), 7, 2) + '/' + SUBSTRING(CAST(P16END AS varchar), 5, 2) + '/' + SUBSTRING(CAST(P16END AS varchar), 1, 4) AS txtDateRank " +
                      " FROM AS400DB01.ILOD0001.ILMS16 WITH (NOLOCK) WHERE P16VEN ='" + vendorCode.Text + "' ORDER BY  P16STD ASC ";
                DataSet ds_RankVendor = new DataSet();
                UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
                CheckUserSessionTimeout(m_userInfo);
                ilObj.UserInfomation = m_userInfo;
                ds_RankVendor = dataCenter.GetDataset<DataTable>(SqlAll, CommandType.Text).Result.data;
                if (ds_RankVendor.Tables[0].Rows.Count > 0)
                {
                    //DataRow drVendorRank = ds_RankVendor.Tables[0].Rows[0];
                    //string[] dateRanks = drVendorRank[1].ToString().Trim().Split('@');
                    //startDateRank.Text = "";
                    //endDateRank.Text = "";
                    //startDateRank.Text = dateRanks[0];
                    //endDateRank.Text = dateRanks[1];
                    //ListItem lst = new ListItem("Add New", "0");

                    //ddlRank.Items.Insert(ddlRank.Items.Count - 1, lst);
                    ddlRank.DataSource = ds_RankVendor;
                    ddlRank.DataTextField = "P16RNK";
                    ddlRank.DataValueField = "txtDateRank";
                    ddlRank.DataBind();
                    ddlRank.Items.Insert(0, "All Rank");
                    ddlRank.Enabled = true;
                }
                else
                {
                    ddlRank.Enabled = false;
                }

                dataCenter.CloseConnectSQL();


            }
            return;
        }
        #endregion

        #region clear data list campaign
        private void CLEAR_LIST_CAMPAIGN()
        {
            //ViewState["ds_gvListVendor"] = null;
            DataTable dtListCampaign = new DataTable();
            dtListCampaign.Columns.AddRange(new DataColumn[9] { new DataColumn("C01CMP"),
                new DataColumn("C01BRN"),
                new DataColumn("C01CTY"),
                new DataColumn("C01CNM"),
                new DataColumn("C01SDT"),
                new DataColumn("C01EDT"),
                new DataColumn("C01CLD"),
                new DataColumn("C01CST"),
                new DataColumn("C01LTY") });

            DataSet ds = new DataSet();
            ds.Tables.Add(dtListCampaign);
            Session["ds_gvListVendor"] = ds;
            //ViewState["ds_gvListVendor"] = dtListCampaign;
            gv_listVendor.DataSource = dtListCampaign;
            gv_listVendor.DataBind();
        }
        #endregion

        #region List verdor
        private void LIST_VENDOR()
        {
            try
            {
                string date97 = "";
                iDB2Command cmd = new iDB2Command();
                UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
                CheckUserSessionTimeout(m_userInfo);
                ilObj.UserInfomation = m_userInfo;
                ILDataSubroutine iLDataSubroutine = new ILDataSubroutine();
                iLDataSubroutine.Call_ILSR97("01", "YMD", m_userInfo.BizInit.ToString(), m_userInfo.BranchNo.ToString(), ref date97);
                DataSet DS = new DataSet();

                //SqlAll = "SELECT P10VEN,P10NAM FROM ILMS10 WHERE P10BCD = 'SCB'";
                SqlAll = "SELECT DISTINCT P10VEN,P10NAM,P16RNK,P12ODR,P12WOR,P16END FROM AS400DB01.ILOD0001.ILMS10 WITH (NOLOCK) " +
                         "LEFT JOIN AS400DB01.ILOD0001.ILMS12 WITH (NOLOCK) ON P10VEN = P12VEN " +
                         "LEFT JOIN AS400DB01.ILOD0001.ILMS16 WITH (NOLOCK) ON P10VEN = P16VEN AND " + date97 + " BETWEEN P16STD AND P16END ";
                //"LEFT JOIN ILMS16 ON P10VEN = P16VEN ";

                DS = dataCenter.GetDataset<DataTable>(SqlAll, CommandType.Text).Result.data;

                Session["ds_gvListVendor"] = DS;
                gv_listVendor.DataSource = DS;
                gv_listVendor.DataBind();

            }
            catch (Exception)
            {
                dataCenter.RollbackMssql();
                dataCenter.CloseConnectSQL();
                return;
            }

            dataCenter.CloseConnectSQL();
            return;
        }
        #endregion
        protected void CLICK_MAIN_DETAIL(object sender, EventArgs e)
        {
            Bindgv_listVendorToVendorList();
            //ScriptManager.RegisterStartupScript(this, this.GetType(), "scriptid", "window.parent.location.href='CreateCampaign.aspx'", true);
            ScriptManager.RegisterStartupScript(this, this.GetType(), "scriptid", "window.parent.popupSearchVendor.Hide()", true);
        }

        protected void Bindgv_listVendorToVendorList()
        {
            //DataTable dt = new DataTable();
            //dt.Columns.Add("P10VEN");
            //dt.Columns.Add("P10NAM");

            //foreach (GridViewRow gvRow in gv_listVendor.Rows)
            //{
            //    CheckBox chk = (CheckBox)gvRow.FindControl("CheckBoxSelectVendor");
            //    if (chk.Checked)
            //    {
            //        DataRow dr = dt.NewRow();

            //        dr["P10VEN"] = gvRow.Cells[1].Text;
            //        dr["P10NAM"] = gvRow.Cells[2].Text;

            //        dt.Rows.Add(dr);
            //    }
            //}

            BindDataGridSelected();

            DataTable dt = (DataTable)Session["dt_Popup_Vendorlistselected"];

            DataSet ds = new DataSet();
            ds.Tables.Add(dt);
            Session["ds_gv_selectlistvendor"] = ds;
        }

        protected void CheckBoxSelectVendor_CheckedChanged(object sender, EventArgs e)
        {
            //SetSelectButton();
        }

        protected void LoaddataFromgvselectlistvendor()
        {
            if (Session["ds_gv_selectlistvendor"] != null)
            {
                DataTable dt = ((DataSet)Session["ds_gv_selectlistvendor"]).Tables[0].Copy();
                Session["dt_Popup_Vendorlistselected"] = dt;
                gv_listVendor.DataSource = dt;
                gv_listVendor.DataBind();

                //P10VEN
                foreach (DataRow dr in dt.Rows)
                {
                    foreach (GridViewRow gvRow in gv_listVendor.Rows)
                    {
                        if (gvRow.Cells[1].Text == dr["P10VEN"].ToString())
                        {
                            CheckBox chk = (CheckBox)gvRow.FindControl("CheckBoxSelectVendor");
                            chk.Checked = true;
                            break;
                        }
                    }
                }
            }
        }

        protected void SetSelectButton()
        {
            foreach (GridViewRow gvRow in gv_listVendor.Rows)
            {
                if (gvRow.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chk = (CheckBox)gvRow.FindControl("CheckBoxSelectVendor");
                    if (chk.Checked)
                    {
                        btnMainDetail.Enabled = true;
                        break;
                    }
                    else
                    {
                        btnMainDetail.Enabled = false;
                    }
                }
            }
        }

        protected void gv_listVendor_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            BindDataGridSelected();
            gv_listVendor.PageIndex = e.NewPageIndex;
            DataSet ds = (DataSet)Session["ds_gvListVendor"];
            if (ds.Tables[0].Rows.Count == 0)
            {

                gv_listVendor.DataSource = (DataTable)Session["dt_Popup_Vendorlistselected"];
            }
            else
            {
                gv_listVendor.DataSource = ds;
            }
            //gv_listVendor.DataSource = (DataSet)Session["ds_gvListVendor"];
            gv_listVendor.DataBind();
            BindCheckboxfromSelected();
        }

        protected void CheckUserSessionTimeout(UserInfo userInfo)
        {
            if (userInfo == null)
            {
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
}