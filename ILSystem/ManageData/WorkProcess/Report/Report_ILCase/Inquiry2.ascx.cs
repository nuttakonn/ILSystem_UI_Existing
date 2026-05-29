using DevExpress.Web.ASPxEditors;
using EB_Service.DAL;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static ILSystem.App_Code.Model.AS400DB01.AS400DB01Model;


    public partial class UC_Inquiry2 : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        if (Page.IsPostBack)
            return;
        Page.RegisterAsyncTask(
                new PageAsyncTask(
                    () => Branch()));
    }

        public async Task Branch()
        {
            await Task.Delay(1).ConfigureAwait(false);
            DataCenter dataCenter = new DataCenter();

            #region ListBranch
            D_branch.Items.Clear();
            D_branch.Items.Add("All Branch", "ALL");
            DataTable dtBranch = (DataTable)Cache["dt_Branch"];
            if (dtBranch == null)
            {
                string cmdILTB01 = "select t1brn, t1bnme from [AS400DB01].[ILOD0001].[ILTB01] order by t1brn ";
                var resILTB01 = await dataCenter.Get<List<ILTB01>>(cmdILTB01, CommandType.Text);
                if (resILTB01.success)
                {
                    var jsonData = JsonConvert.SerializeObject(resILTB01.data);
                    dtBranch = (DataTable)JsonConvert.DeserializeObject(jsonData, typeof(DataTable));
                    HttpContext.Current.Cache["dt_Branch"] = dtBranch;
                }
            }

            foreach (DataRow res in dtBranch.Rows)
            {
                D_branch.Items.Add(
                       new ListEditItem(res["T1BRN"].ToString().Trim() + " : " + res["T1BNME"].ToString().Trim(), res["T1BRN"].ToString().Trim()));
            }
            D_branch.SelectedIndex = 0;

            dataCenter.CloseConnectSQL();
            #endregion
            return;
        }

    protected void Button1_Click(object sender, EventArgs e)
    {

    }

    protected async void B_confirm_Click(object sender, EventArgs e)
    {
    }

    protected void B_preview_Click(object sender, EventArgs e)
    {

    }

    protected void B_reset_Click(object sender, EventArgs e)
    {

    }

    protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
    }

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
    }
    }



