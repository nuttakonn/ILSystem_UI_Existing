using DevExpress.Web.ASPxEditors;
using ILSystem.App_Code.BLL.DataCenter;
using ILSystem.App_Code.Commons;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ILSystem.ManageData.WorkProcess.Report.Inquiry_VerJudgProduct
{
    public partial class VerJudgProduct : System.Web.UI.Page
    {
        public EB_Service.DAL.DataCenter _dataCenter = new EB_Service.DAL.DataCenter();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack)
                return;
        }

        protected void B_find_Click(object sender, EventArgs e)
        {
            Find_Data();
        }

        void Find_Data()
        {
            E_error.Text = "";
            lb_found.Text = "";
            E_contract.Text = "";
            //E_csn.Text = "";

            G_Verify_TO.DataSource = null;
            G_Verify_TH.DataSource = null;
            G_Verify_TM.DataSource = null;
            G_Verify_TE.DataSource = null;
            G_judgment.DataSource = null;
            G_product.DataSource = null;
            G_Verify_TO.DataBind();
            G_Verify_TH.DataBind();
            G_Verify_TM.DataBind();
            G_Verify_TE.DataBind();
            G_judgment.DataBind();
            G_product.DataBind();

            ILDataCenterMssql busobj = new ILDataCenterMssql();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            busobj.UserInfomation = m_userInfo;

            DataSet DS = new DataSet();

            //Check Authorize
            ASPxPageControl1.Visible = true;
            ASPxPageControl1.ActiveTabIndex = 0;

            if ((E_appno.Text.Trim() == "") & (E_contract.Text.Trim() == ""))
            {
                E_error.Text = "กรุณาระบุ App No, Contract ก่อนทำการค้นหาข้อมูล";
                return;
            }

            string SQL = "", StrWhere = "where w5brn = 1 ";
            if (E_appno.Text.Trim() != "")
            {
                StrWhere += "and w5apno = " + E_appno.Text.Trim() + " ";
            }
            if ((E_contract.Text.Trim() != "") & (E_contract.Text.Trim() != "0000000000000000"))
            {
                StrWhere += "and p1cont = " + E_contract.Text.Trim() + " ";
            }

            //SQL = "select w5csty, trim(ifnull(a.t71cd1,''))||' : '||trim(ifnull(a.t71dse,'')) as CustType, " +
            //      "w5sbcd, trim(ifnull(b.t71dse,'')) as SubCustType, " +
            //      "w5fvto, w5fvth, w5fvtm, w5fvte, m00csn, m00idn, p1apno, digits(p1cont) as Contract, " +
            //      "trim(ifnull(gnb2td,''))||trim(trim(ifnull(m00tnm,''))||' '||trim(ifnull(m00tsn,''))) as name " +
            //      "from ilwk05 " +
            //      "left join rltb71 a on(a.t71cd1 = w5csty and a.t71rcd = '98' and a.t71cd2 = '' and a.t71del='') " +
            //      "left join rltb71 b on(b.t71cd1 = w5csty and b.t71cd2 = w5sbcd) " +
            //      "left join ilms01 on(w5brn = p1brn and w5apno = p1apno) " +
            //      "left join csms00 on(w5csno = m00csn) " +
            //      "left join gnmb20 on(m00ttl = gnb2tc) " +
            //      "" + StrWhere + " ";

            SQL = $@"select w5csty, trim(ISNULL(a.t71cd1,''))+' : '+trim(ISNULL(a.t71dse,'')) as CustType, 
                  w5sbcd, trim(ISNULL(b.t71dse,'')) as SubCustType, 
                  w5fvto, w5fvth, w5fvtm, w5fvte, cg.CISNumber as m00csn, cg.IDCard as m00idn, p1apno, CAST(p1cont as bigint) as Contract, 
				  gc.DescriptionTHAI + trim(trim(NameInTHAI) + ' ' + trim(SurnameInTHAI)) as Name
                  from AS400DB01.ILOD0001.ILWK05 WITH (NOLOCK)
                  left join AS400DB01.RLOD0001.rltb71 a WITH (NOLOCK) on(a.t71cd1 = w5csty and a.t71rcd = '98' and a.t71cd2 = '' and a.t71del='') 
                  left join AS400DB01.RLOD0001.rltb71 b WITH (NOLOCK) on(b.t71cd1 = w5csty and b.t71cd2 = w5sbcd) 
                  left join AS400DB01.ILOD0001.ilms01 WITH (NOLOCK) on(w5brn = p1brn and w5apno = p1apno) 
				  left join CUSTOMERDB01.CustomerInfo.CustomerGeneral cg WITH (NOLOCK) on (CAST(w5csno as nvarchar) = cg.CISNumber)
				  left join GeneralDB01.GeneralInfo.GeneralCenter gc WITH (NOLOCK) on (CAST(cg.TitleID as nvarchar) = gc.ID and gc.[Type] = 'TitleID')
                   {StrWhere} ";
            //DS = busobj(SQL);

            var result = _dataCenter.GetDataset<DataTable>(SQL, CommandType.Text).Result;
            if (result.success)
            {
                DS = result.data;

            }
            //return DS;

            if (DS != null && DS.Tables.Count > 0)
            {
                foreach (DataRow dr in DS.Tables[0].Rows)
                {
                    E_custtype.Text = dr["CustType"].ToString() + ":" + dr["SubCustType"].ToString();
                    E_csn.Text = dr["m00csn"].ToString();
                    E_idno.Text = dr["m00idn"].ToString();
                    E_name.Text = dr["name"].ToString();
                    E_appno.Text = dr["p1apno"].ToString();
                    E_contract.Text = dr["Contract"].ToString();
                    G_TO.Text = dr["w5fvto"].ToString();
                    G_TH.Text = dr["w5fvth"].ToString();
                    G_TM.Text = dr["w5fvtm"].ToString();
                    G_TE.Text = dr["w5fvte"].ToString();
                    //lb_found.Text = "Found Data";

                }



            }
            else
            {
                E_error.Text = "Not found Data.";
                return;
            }


            //SQL = "select w5csno as u5csno, w5brn as u5brn, w5apno as u5apno, " +
            //    "w5salt as u5salt, trim(a.t71dst) as t71dst_a, " +
            //    "w5inet as u5inet, w5sso as u5sso, trim(b.t71dst) as t71dst_b, w5bol as u5bol, trim(c.t71dst) as t71dst_c, " +
            //    "w5hotl as u5hotl, w5hoex as u5hoex, w5wotl as u5wotl, w5woex as u5woex, w5motl as u5motl, " +
            //    "w5voot as u5voot, trim(d.t71dst) as t71dst_d, w5vonm as u5vonm, trim(e.t71dst) as t71dst_e, " +
            //    "w5voad as u5voad, trim(f.t71dst) as t71dst_f, w5emst as u5emst, trim(g.t71dst) as t71dst_g, " +
            //    "w5rvto as u5rvto, trim(h.t71dst) as t71dst_h, w5ipto as u5ipto, trim(i.t71dst) as t71dst_i, " +
            //    "w5tyem as u5tyem, trim(j.t71dst) as t71dst_j, w5letn as u5letn, w5letp as u5letp, w5letd as u5letd, " +
            //    "case when w5oupd > 0 then substr(w5oupd,7,2)||'/'||substr(w5oupd,5,2)||'/'||substr(w5oupd,1,4) else '' end as u5oupd, " +
            //    "case when w5oupt > 0 then substr(digits(w5oupt),1,2)||':'||substr(digits(w5oupt),3,2)||':'||substr(digits(w5oupt),5,2) else '' end as u5oupt, " +
            //    "w5ousr as u5ousr, w5owrk as u5owrk, " +
            //    "w5tonm as u5tonm, w5toad as u5toad, w5tito as u5tito,w5oupd oupd ,w5oupt oupt " +
            //    "from ilwk05 " +
            //    "left join rltb71 as a on(w5salt=a.t71cd1 and a.t71rcd='01') " +
            //    "left join rltb71 as b on(w5sso=b.t71cd1 and b.t71rcd='03') " +
            //    "left join rltb71 as c on(w5bol=c.t71cd1 and c.t71rcd='04') " +
            //    "left join rltb71 as d on(w5voot=d.t71cd1 and d.t71rcd='07') " +
            //    "left join rltb71 as e on(w5vonm=e.t71cd1 and e.t71rcd='08') " +
            //    "left join rltb71 as f on(w5voad=f.t71cd1 and f.t71rcd='09') " +
            //    "left join rltb71 as g on(w5emst=g.t71cd1 and g.t71rcd='10') " +
            //    "left join rltb71 as h on(w5rvto=h.t71cd1 and h.t71rcd='11') " +
            //    "left join rltb71 as i on(w5ipto=i.t71cd1 and i.t71rcd='12') " +
            //    "left join rltb71 as j on(w5tyem=j.t71cd1 and j.t71rcd='13') " +
            //    "where w5brn=1 and w5apno= " + E_appno.Text.Trim() + " and w5fvto = 'Y' and w5oupd > 0 " +
            //    "union " +
            //    "select l5csno as u5csno, l5brn as u5brn, l5apno as u5apno, " +
            //    "l5salt as u5salt, trim(a.t71dst) as t71dst_a, " +
            //    "l5inet as u5inet, l5sso as u5sso, trim(b.t71dst) as t71dst_b, l5bol as u5bol, trim(c.t71dst) as t71dst_c, " +
            //    "l5hotl as u5hotl, l5hoex as u5hoex, l5wotl as u5wotl, l5woex as u5woex, l5motl as u5motl, " +
            //    "l5voot as u5voot, trim(d.t71dst) as t71dst_d, l5vonm as u5vonm, trim(e.t71dst) as t71dst_e, " +
            //    "l5voad as u5voad, trim(f.t71dst) as t71dst_f, l5emst as u5emst, trim(g.t71dst) as t71dst_g, " +
            //    "l5rvto as u5rvto, trim(h.t71dst) as t71dst_h, l5ipto as u5ipto, trim(i.t71dst) as t71dst_i, " +
            //    "l5tyem as u5tyem, trim(j.t71dst) as t71dst_j, l5letn as u5letn, l5letp as u5letp, l5letd as u5letd, " +
            //    "case when l5oupd > 0 then substr(l5oupd,7,2)||'/'||substr(l5oupd,5,2)||'/'||substr(l5oupd,1,4) else '' end as u5oupd, " +
            //    "case when l5oupt > 0 then substr(digits(l5oupt),1,2)||':'||substr(digits(l5oupt),3,2)||':'||substr(digits(l5oupt),5,2) else '' end as u5oupt, " +
            //    "l5ousr as u5ousr, l5owrk as u5owrk, " +
            //    "l5tonm as u5tonm, l5toad as u5toad, l5tito as u5tito,l5oupd oupd ,l5oupt oupt " +
            //    "from ilwk05hs " +
            //    "left join rltb71 as a on(l5salt=a.t71cd1 and a.t71rcd='01') " +
            //    "left join rltb71 as b on(l5sso=b.t71cd1 and b.t71rcd='03') " +
            //    "left join rltb71 as c on(l5bol=c.t71cd1 and c.t71rcd='04') " +
            //    "left join rltb71 as d on(l5voot=d.t71cd1 and d.t71rcd='07') " +
            //    "left join rltb71 as e on(l5vonm=e.t71cd1 and e.t71rcd='08') " +
            //    "left join rltb71 as f on(l5voad=f.t71cd1 and f.t71rcd='09') " +
            //    "left join rltb71 as g on(l5emst=g.t71cd1 and g.t71rcd='10') " +
            //    "left join rltb71 as h on(l5rvto=h.t71cd1 and h.t71rcd='11') " +
            //    "left join rltb71 as i on(l5ipto=i.t71cd1 and i.t71rcd='12') " +
            //    "left join rltb71 as j on(l5tyem=j.t71cd1 and j.t71rcd='13') " +
            //    "where l5brn=1 and l5apno= " + E_appno.Text.Trim() + " and l5fvto = 'Y' and l5oupd > 0 " +
            //    "order by oupd desc, oupt desc ";

            SQL = $@"select w5csno as u5csno, w5brn as u5brn, w5apno as u5apno, 
                w5salt as u5salt, trim(a.t71dst) as t71dst_a, 
                w5inet as u5inet, w5sso as u5sso, trim(b.t71dst) as t71dst_b, w5bol as u5bol, trim(c.t71dst) as t71dst_c, 
                w5hotl as u5hotl, w5hoex as u5hoex, w5wotl as u5wotl, w5woex as u5woex, w5motl as u5motl, 
                w5voot as u5voot, trim(d.t71dst) as t71dst_d, w5vonm as u5vonm, trim(e.t71dst) as t71dst_e, 
                w5voad as u5voad, trim(f.t71dst) as t71dst_f, w5emst as u5emst, trim(g.t71dst) as t71dst_g, 
                w5rvto as u5rvto, trim(h.t71dst) as t71dst_h, w5ipto as u5ipto, trim(i.t71dst) as t71dst_i, 
                w5tyem as u5tyem, trim(j.t71dst) as t71dst_j, w5letn as u5letn, w5letp as u5letp, w5letd as u5letd, 
                case when w5oupd > 0 then SUBSTRING(CAST(w5oupd as nvarchar),7,2)+'/'+SUBSTRING(CAST(w5oupd as nvarchar),5,2)+'/'+SUBSTRING(CAST(w5oupd as nvarchar),1,4) else '' end as u5oupd, 
                case when w5oupt > 0 then SUBSTRING(CAST(w5oupt as nvarchar),1,2)+':'+SUBSTRING(CAST(w5oupt as nvarchar),3,2)+':'+SUBSTRING(CAST(w5oupt as nvarchar),5,2) else '' end as u5oupt, 
                w5ousr as u5ousr, w5owrk as u5owrk, 
                w5tonm as u5tonm, w5toad as u5toad, w5tito as u5tito,w5oupd oupd ,w5oupt oupt 
                from AS400DB01.ILOD0001.ilwk05 
                left join AS400DB01.RLOD0001.rltb71 as a on(w5salt=a.t71cd1 and a.t71rcd='01') 
                left join AS400DB01.RLOD0001.rltb71 as b on(w5sso=b.t71cd1 and b.t71rcd='03') 
                left join AS400DB01.RLOD0001.rltb71 as c on(w5bol=c.t71cd1 and c.t71rcd='04') 
                left join AS400DB01.RLOD0001.rltb71 as d on(w5voot=d.t71cd1 and d.t71rcd='07') 
                left join AS400DB01.RLOD0001.rltb71 as e on(w5vonm=e.t71cd1 and e.t71rcd='08') 
                left join AS400DB01.RLOD0001.rltb71 as f on(w5voad=f.t71cd1 and f.t71rcd='09') 
                left join AS400DB01.RLOD0001.rltb71 as g on(w5emst=g.t71cd1 and g.t71rcd='10') 
                left join AS400DB01.RLOD0001.rltb71 as h on(w5rvto=h.t71cd1 and h.t71rcd='11') 
                left join AS400DB01.RLOD0001.rltb71 as i on(w5ipto=i.t71cd1 and i.t71rcd='12') 
                left join AS400DB01.RLOD0001.rltb71 as j on(w5tyem=j.t71cd1 and j.t71rcd='13') 
                where w5brn=1 and CAST(w5apno as nvarchar)='{ E_appno.Text.Trim()}' and w5fvto = 'Y' and w5oupd > 0 
                union 
                select l5csno as u5csno, l5brn as u5brn, l5apno as u5apno, 
                l5salt as u5salt, trim(a.t71dst) as t71dst_a, 
                l5inet as u5inet, l5sso as u5sso, trim(b.t71dst) as t71dst_b, l5bol as u5bol, trim(c.t71dst) as t71dst_c, 
                l5hotl as u5hotl, l5hoex as u5hoex, l5wotl as u5wotl, l5woex as u5woex, l5motl as u5motl, 
                l5voot as u5voot, trim(d.t71dst) as t71dst_d, l5vonm as u5vonm, trim(e.t71dst) as t71dst_e, 
                l5voad as u5voad, trim(f.t71dst) as t71dst_f, l5emst as u5emst, trim(g.t71dst) as t71dst_g, 
                l5rvto as u5rvto, trim(h.t71dst) as t71dst_h, l5ipto as u5ipto, trim(i.t71dst) as t71dst_i, 
                l5tyem as u5tyem, trim(j.t71dst) as t71dst_j, l5letn as u5letn, l5letp as u5letp, l5letd as u5letd, 
                case when l5oupd > 0 then SUBSTRING(CAST(l5oupd as nvarchar),7,2)+'/'+SUBSTRING(CAST(l5oupd as nvarchar),5,2)+'/'+SUBSTRING(CAST(l5oupd as nvarchar),1,4) else '' end as u5oupd, 
                case when l5oupt > 0 then SUBSTRING(CAST(l5oupt as nvarchar),1,2)+':'+SUBSTRING(CAST(l5oupt as nvarchar),3,2)+':'+SUBSTRING(CAST(l5oupt as nvarchar),5,2) else '' end as u5oupt, 
                l5ousr as u5ousr, l5owrk as u5owrk, 
                l5tonm as u5tonm, l5toad as u5toad, l5tito as u5tito,l5oupd oupd ,l5oupt oupt 
                from AS400DB01.ILOD0001.ilwk05hs WITH (NOLOCK)
                left join AS400DB01.RLOD0001.rltb71 as a WITH (NOLOCK) on(l5salt=a.t71cd1 and a.t71rcd='01') 
                left join AS400DB01.RLOD0001.rltb71 as b WITH (NOLOCK) on(l5sso=b.t71cd1 and b.t71rcd='03') 
                left join AS400DB01.RLOD0001.rltb71 as c WITH (NOLOCK) on(l5bol=c.t71cd1 and c.t71rcd='04') 
                left join AS400DB01.RLOD0001.rltb71 as d WITH (NOLOCK) on(l5voot=d.t71cd1 and d.t71rcd='07') 
                left join AS400DB01.RLOD0001.rltb71 as e WITH (NOLOCK) on(l5vonm=e.t71cd1 and e.t71rcd='08') 
                left join AS400DB01.RLOD0001.rltb71 as f WITH (NOLOCK) on(l5voad=f.t71cd1 and f.t71rcd='09') 
                left join AS400DB01.RLOD0001.rltb71 as g WITH (NOLOCK) on(l5emst=g.t71cd1 and g.t71rcd='10') 
                left join AS400DB01.RLOD0001.rltb71 as h WITH (NOLOCK) on(l5rvto=h.t71cd1 and h.t71rcd='11') 
                left join AS400DB01.RLOD0001.rltb71 as i WITH (NOLOCK) on(l5ipto=i.t71cd1 and i.t71rcd='12') 
                left join AS400DB01.RLOD0001.rltb71 as j WITH (NOLOCK) on(l5tyem=j.t71cd1 and j.t71rcd='13') 
                where l5brn=1 and CAST(l5apno as nvarchar)= '{E_appno.Text.Trim()}'  and l5fvto = 'Y' and l5oupd > 0 
                order by oupd desc, oupt desc ";
            var resultds = _dataCenter.GetDataset<DataTable>(SQL, CommandType.Text).Result;
            if (resultds.success)
            {
                DS = resultds.data;

            }
            //DS = busobj.RetriveAsDataSet(SQL);
            Session["ds_to"] = DS;

            DataSet ds_verifyTO = new DataSet();
            if (DS != null && DS.Tables.Count > 0)
            {

                ds_verifyTO.Tables.Add(new DataTable());
                ds_verifyTO.Tables[0].Columns.Add(new DataColumn("01-02-03-04-05"));
                ds_verifyTO.Tables[0].Columns.Add(new DataColumn("06-35-08-09"));
                ds_verifyTO.Tables[0].Columns.Add(new DataColumn("10-11-12-13-14"));
                ds_verifyTO.Tables[0].Columns.Add(new DataColumn("Update Detail"));
                int GridRow = 1;
                foreach (DataRow dr in DS.Tables[0].Rows)
                {
                    //lb_found.Text = "Found Data";
                    ds_verifyTO.Tables[0].Rows.Add("01.ลักษณะการรับเงินเดือน : " + dr["u5salt"].ToString() + "-" + dr["t71dst_a"].ToString(),
                                                   "06.เบอร์ติดต่อสาขาที่ประจำ : " + dr["u5wotl"].ToString() + " Ext." + dr["u5woex"].ToString(),
                                                   "10.สถานภาพการเป็นพนักงาน : " + dr["u5emst"].ToString() + "-" + dr["t71dst_g"].ToString(),
                                                   "Update User : " + dr["u5ousr"].ToString());

                    ds_verifyTO.Tables[0].Rows.Add("02.รายได้ต่อเดือน : " + dr["u5inet"].ToString(),
                                                   "35.เบอร์ที่ทำงาน (Mobile) : " + dr["u5motl"].ToString(),
                                                   "11.ผลการติดต่อ TO : " + dr["u5rvto"].ToString() + "-" + dr["t71dst_h"].ToString(),
                                                   "Update Date : " + dr["u5oupd"].ToString());

                    ds_verifyTO.Tables[0].Rows.Add("03.ผลการเช็คประกันสังคม (SSO) " + dr["u5sso"].ToString() + "-" + dr["t71dst_b"].ToString(),
                                                   //"07.วิธีการตรวจสอบ 1133/ Internet : " + dr["u5voot"].ToString() + "-" + dr["t71dst_d"].ToString(),
                                                   "",
                                                   "12.ผู้ให้ข้อมูล (TO) : " + dr["u5ipto"].ToString() + "-" + dr["t71dst_i"].ToString() + "-" + dr["u5tito"].ToString(),
                                                   "Update Time : " + dr["u5oupt"].ToString());

                    ds_verifyTO.Tables[0].Rows.Add("04.ผลการเช็ค BOL : " + dr["u5bol"].ToString() + "-" + dr["t71dst_c"].ToString(),
                                                   "08.ผลการตรวจสอบ (ชื่อ) : " + dr["u5vonm"].ToString() + "-" + dr["t71dst_e"].ToString() + "-" + dr["u5tonm"].ToString(),
                                                   "13.ประเภทการจ้างงาน : " + dr["u5tyem"].ToString() + "-" + dr["t71dst_j"].ToString());

                    ds_verifyTO.Tables[0].Rows.Add("05.เบอร์ติดต่อที่ทำงาน (สนญ.) : " + dr["u5hotl"].ToString() + " Ext." + dr["u5hoex"].ToString(),
                                                   "09.ผลการตรวจสอบ (ที่อยู่) : " + dr["u5voad"].ToString() + "-" + dr["t71dst_f"].ToString() + "-" + dr["u5toad"].ToString(),
                                                   "14.ผู้มีอำนาจลงนามหนังสือรับรอง : ชื่อ " + dr["u5letn"].ToString() + "ตำแหน่ง" + dr["u5letp"].ToString() + " แผนก " + dr["u5letd"].ToString());

                    //ds_verifyTO.Tables[0].Rows.Add("Verity TO Log:" + GridRow.ToString(), "", "", "");
                    ds_verifyTO.Tables[0].Rows.Add("", "", "", "");
                    GridRow += 1;
                }
                Session["ds_to"] = ds_verifyTO;
                DS = (DataSet)Session["ds_to"];
                G_Verify_TO.DataSource = DS;
                G_Verify_TO.DataBind();
                //busobj.CloseConnectioDAL();
                _dataCenter.CloseConnectSQL();
                //Fill Color
                for (int i = 0; i < G_Verify_TO.Rows.Count - 7; i++)
                {
                    if (i < 5)
                    {
                        G_Verify_TO.Rows[i].BackColor = System.Drawing.Color.LightBlue;
                    }

                    for (int j = 0; j <= 3; j++)
                    {
                        if (G_Verify_TO.Rows[i].Cells[j].Text.Trim() != G_Verify_TO.Rows[i + 6].Cells[j].Text.Trim())
                        {
                            try
                            {
                                if (G_Verify_TO.Rows[i].Cells[j].Text.Trim().Substring(0, 3) != "Ver")
                                {
                                    G_Verify_TO.Rows[i].Cells[j].BackColor = System.Drawing.Color.Pink;
                                }
                            }
                            catch { }
                        }
                    }

                    if (i > 0)
                    {
                        if ((i % 6) == 0)
                        {
                            G_Verify_TO.Rows[i - 1].BackColor = System.Drawing.Color.Aqua;
                        }
                    }
                }
                //ที่่ทำอันนี้เพราะอันสุดท้ายมันไม่แสดงสีเลยมา Fix ตรงอันสุดท้ายลบ 12 แล้วใส่สี
                if (G_Verify_TO.Rows.Count > 7)
                {
                    G_Verify_TO.Rows[G_Verify_TO.Rows.Count - 7].BackColor = System.Drawing.Color.Aqua;
                }


            }
            else
            {
                E_error.Text = "Not found Data.";
            }
            try
            {
                G_Verify_TO.Rows[G_Verify_TO.Rows.Count - 1].BackColor = System.Drawing.Color.Blue;
            }
            catch
            {
                //lb_found.Text = "";
                //E_error.Text = "Error !! ";
            }
        }

        void Find_TH()
        {
            E_error.Text = "";
            lb_found.Text = "";
            if (G_TH.Text.Trim() != "Y")
            {
                return;
            }

            ILDataCenterMssql busobj = new ILDataCenterMssql();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            busobj.UserInfomation = m_userInfo;

            DataSet DS = new DataSet();

            if ((E_appno.Text.Trim() == "") & (E_contract.Text.Trim() == ""))
            {
                E_error.Text = "กรุณาระบุ App No, Contract ก่อนทำการค้นหาข้อมูล";
                return;
            }
            string SQL = "";
            SQL = "select w5htl as u5htl, w5htex as u5htex, " +
                "w5vhht as u5vhht, trim(a.t71dst) as t71dst_a, w5vhnm as u5vhnm, trim(b.t71dst) as t71dst_b, " +
                "w5vhad as u5vhad, trim(c.t71dst) as t71dst_c, w5tytl as u5tytl, trim(d.t71dst) as t71dst_d, " +
                "w5rvth as u5rvth, trim(e.t71dst) as t71dst_e, w5ipth as u5ipth, trim(f.t71dst) as t71dst_f, " +
                "case when w5hupd > 0 then SUBSTRING(CAST(w5hupd as nvarchar),7,2)+'/'+ SUBSTRING(CAST(w5hupd as nvarchar),5,2) +'/' + SUBSTRING(CAST(w5hupd as nvarchar),1,4) else '' end as u5hupd, " +
                "case when w5hupt > 0 then SUBSTRING(CAST(w5hupt as nvarchar),1,2)+':'+ SUBSTRING(CAST(w5hupt as nvarchar),3,2) + ':' + SUBSTRING(CAST(w5hupt as nvarchar),5,2) else '' end as u5hupt, " +
                "w5husr as u5husr, " +
                "w5thnm as u5thnm, w5thad as u5thad, w5tith as u5tith,w5hupd upd,w5hupt upt " +
                "from AS400DB01.ILOD0001.ilwk05 " +
                "left join AS400DB01.RLOD0001.rltb71 as a on(w5vhht=a.t71cd1 and a.t71rcd='16') " +
                "left join AS400DB01.RLOD0001.rltb71 as b on(w5vhnm=b.t71cd1 and b.t71rcd='17') " +
                "left join AS400DB01.RLOD0001.rltb71 as c on(w5vhad=c.t71cd1 and c.t71rcd='18') " +
                "left join AS400DB01.RLOD0001.rltb71 as d on(w5tytl=d.t71cd1 and d.t71rcd='19') " +
                "left join AS400DB01.RLOD0001.rltb71 as e on(w5rvth=e.t71cd1 and e.t71rcd='20') " +
                "left join AS400DB01.RLOD0001.rltb71 as f on(w5ipth=f.t71cd1 and f.t71rcd='21') " +
                "where w5brn=1 and w5apno= " + E_appno.Text.Trim() + " and w5fvth = 'Y' and w5hupd > 0 " +
                "union " +
                "select l5htl as u5htl, l5htex as u5htex, " +
                "l5vhht as u5vhht, trim(a.t71dst) as t71dst_a, l5vhnm as u5vhnm, trim(b.t71dst) as t71dst_b, " +
                "l5vhad as u5vhad, trim(c.t71dst) as t71dst_c, l5tytl as u5tytl, trim(d.t71dst) as t71dst_d, " +
                "l5rvth as u5rvth, trim(e.t71dst) as t71dst_e, l5ipth as u5ipth, trim(f.t71dst) as t71dst_f, " +
                "case when l5hupd > 0 then SUBSTRING(CAST(l5hupd as nvarchar),7,2)+'/' + SUBSTRING(CAST(l5hupd as nvarchar), 5, 2) + '/' + SUBSTRING(CAST(l5hupd as nvarchar), 1, 4) else '' end as u5hupd_, " +
                "case when l5hupt > 0 then SUBSTRING(CAST(l5hupt as nvarchar),1,2)+':' + SUBSTRING(CAST(l5hupt as nvarchar), 3, 2) + ':' + SUBSTRING(CAST(l5hupt as nvarchar), 5, 2) else '' end as u5hupt_,  " +

                "l5husr as u5husr, " +
                "l5thnm as u5thnm, l5thad as u5thad, l5tith as u5tith,l5hupd upd,l5hupt upt " +
                "from AS400DB01.ILOD0001.ilwk05hs " +
                "left join AS400DB01.RLOD0001.rltb71 as a on(l5vhht=a.t71cd1 and a.t71rcd='16') " +
                "left join AS400DB01.RLOD0001.rltb71 as b on(l5vhnm=b.t71cd1 and b.t71rcd='17') " +
                "left join AS400DB01.RLOD0001.rltb71 as c on(l5vhad=c.t71cd1 and c.t71rcd='18') " +
                "left join AS400DB01.RLOD0001.rltb71 as d on(l5tytl=d.t71cd1 and d.t71rcd='19') " +
                "left join AS400DB01.RLOD0001.rltb71 as e on(l5rvth=e.t71cd1 and e.t71rcd='20') " +
                "left join AS400DB01.RLOD0001.rltb71 as f on(l5ipth=f.t71cd1 and f.t71rcd='21') " +
                "where l5brn=1 and l5apno= " + E_appno.Text.Trim() + " and l5fvth = 'Y' and l5hupd > 0 " +
                "order by upd desc, upt desc ";

            //DS = busobj.RetriveAsDataSet(SQL);
            var resultds = _dataCenter.GetDataset<DataTable>(SQL, CommandType.Text).Result;
            if (resultds.success)
            {
                DS = resultds.data;

            }
            Session["ds_th"] = DS;

            DataSet ds_verifyTH = new DataSet();
            if (DS != null && DS.Tables.Count > 0)
            {
                //lb_found.Text = "Found Data";
                ds_verifyTH.Tables.Add(new DataTable());
                ds_verifyTH.Tables[0].Columns.Add(new DataColumn("15-17-18"));
                ds_verifyTH.Tables[0].Columns.Add(new DataColumn("19-20-21"));
                ds_verifyTH.Tables[0].Columns.Add(new DataColumn("Update Detail"));
                int GridRow = 1;
                foreach (DataRow dr in DS.Tables[0].Rows)
                {

                    ds_verifyTH.Tables[0].Rows.Add("15.เบอร์ติดต่อที่อยู่ปัจจุบัน : " + dr["u5htl"].ToString() + " Ext." + dr["u5htex"].ToString(),
                                                   "19.ลักษณะเบอร์โทร : " + dr["u5tytl"].ToString() + "-" + dr["t71dst_d"].ToString(),
                                                   "Update User : " + dr["u5husr"].ToString());

                    ds_verifyTH.Tables[0].Rows.Add("",
                                                   //"16.วิธีการตรวจสอบ 1133/Internet : " + dr["u5vhht"].ToString() + " Ext." + dr["t71dst_a"].ToString(),
                                                   "20.ผลการติดต่อ TH : " + dr["u5rvth"].ToString() + "-" + dr["t71dst_e"].ToString(),
                                                   "Update Date : " + dr["u5hupd"].ToString());

                    ds_verifyTH.Tables[0].Rows.Add("17.ผลการตรวจสอบ (ชื่อ) " + dr["u5vhnm"].ToString() + "-" + dr["t71dst_b"].ToString() + "-" + dr["u5thnm"].ToString(),
                                                   "21.ผู้ให้ข้อมูล (TH) : " + dr["u5ipth"].ToString() + "-" + dr["t71dst_f"].ToString() + "-" + dr["u5tith"].ToString(),
                                                   "Update Time : " + dr["u5hupt"].ToString());

                    ds_verifyTH.Tables[0].Rows.Add("18.ผลการตรวจสอบที่อยู่ : " + dr["u5vhad"].ToString() + "-" + dr["t71dst_c"].ToString() + "-" + dr["u5thad"].ToString());

                    //ds_verifyTH.Tables[0].Rows.Add("Verity TH Log:" + GridRow.ToString(), "", "");
                    ds_verifyTH.Tables[0].Rows.Add("", "", "");
                    GridRow += 1;
                }
                Session["ds_th"] = ds_verifyTH;
                DS = (DataSet)Session["ds_th"];
                G_Verify_TH.DataSource = DS;
                G_Verify_TH.DataBind();
                //busobj.CloseConnectioDAL();
                _dataCenter.CloseConnectSQL();
                //Fill Color
                for (int i = 0; i < G_Verify_TH.Rows.Count - 6; i++)
                {
                    if (i < 6)
                    {
                        G_Verify_TH.Rows[i].BackColor = System.Drawing.Color.LightBlue;
                    }

                    for (int j = 0; j <= 2; j++)
                    {
                        if (G_Verify_TH.Rows[i].Cells[j].Text.Trim() != G_Verify_TH.Rows[i + 5].Cells[j].Text.Trim())
                        {
                            try
                            {
                                if (G_Verify_TH.Rows[i].Cells[j].Text.Trim().Substring(0, 3) != "Ver")
                                {
                                    G_Verify_TH.Rows[i].Cells[j].BackColor = System.Drawing.Color.Pink;
                                }
                            }
                            catch { }
                        }
                    }

                    if (i > 0)
                    {
                        if ((i % 6) == 0)
                        {
                            G_Verify_TH.Rows[i - 1].BackColor = System.Drawing.Color.Aqua;
                        }
                    }
                }
                //ที่่ทำอันนี้เพราะอันสุดท้ายมันไม่แสดงสีเลยมา Fix ตรงอันสุดท้ายลบ 12 แล้วใส่สี
                if (G_Verify_TH.Rows.Count > 6)
                {
                    G_Verify_TH.Rows[G_Verify_TH.Rows.Count - 6].BackColor = System.Drawing.Color.Aqua;
                }
            }
            try
            {
                G_Verify_TH.Rows[G_Verify_TH.Rows.Count - 1].BackColor = System.Drawing.Color.Blue;
            }
            catch { }
        }

        void Find_TM()
        {
            E_error.Text = "";
            lb_found.Text = "";
            if (G_TM.Text.Trim() != "Y")
            {
                return;
            }

            ILDataCenter busobj = new ILDataCenter();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            busobj.UserInfomation = m_userInfo;

            DataSet DS = new DataSet();

            if ((E_appno.Text.Trim() == "") & (E_contract.Text.Trim() == ""))
            {
                E_error.Text = "กรุณาระบุ App No, Contract ก่อนทำการค้นหาข้อมูล";
                return;
            }
            string SQL = "";
            SQL = "select w5mbtl as u5mbtl, w5vmtl as u5vmtl, trim(a.t71dst) as t71dst_a, " +
                  "case when w5mupd > 0 then SUBSTRING(CAST(w5mupd as nvarchar),7,2)+ '/' + SUBSTRING(CAST(w5mupd as nvarchar),5,2)+ '/' + SUBSTRING(CAST(w5mupd as nvarchar),1,4) else '' end as u5mupd, " +
                  "case when w5mupt > 0 then SUBSTRING(CAST(w5mupt as nvarchar),1,2) + ':' + SUBSTRING(CAST(w5mupt as nvarchar),3,2) + ':' + SUBSTRING(CAST(w5mupt as nvarchar),5,2) else '' end as u5mupt, " +
                  "w5musr as u5musr,w5mupd upd,w5mupt upt " +
                  "from AS400DB01.ILOD0001.ilwk05 " +
                  "left join AS400DB01.RLOD0001.rltb71 as a on(w5vmtl=a.t71cd1 and a.t71rcd='23') " +
                  "where w5brn=1 and w5apno= " + E_appno.Text.Trim() + " and w5fvtm = 'Y' and w5mupd > 0 " +
                  "union " +
                  "select l5mbtl as u5mbtl, l5vmtl as u5vmtl, trim(a.t71dst) as t71dst_a, " +
                  "case when l5mupd > 0 then SUBSTRING(CAST(l5mupd as nvarchar),7,2) + '/' + SUBSTRING(CAST(l5mupd as nvarchar),5,2) + '/' + SUBSTRING(CAST(l5mupd as nvarchar),1,4) else '' end as u5mupd, " +
                  "case when l5mupt > 0 then SUBSTRING(CAST(l5mupt as nvarchar),1,2) + ':' + SUBSTRING(CAST(l5mupt as nvarchar),3,2) + ':' + SUBSTRING(CAST(l5mupt as nvarchar),5,2) else '' end as u5mupt, " +
                  "l5musr as u5musr,l5mupd upd ,l5mupt upt " +
                  "from AS400DB01.ILOD0001.ilwk05hs " +
                  "left join AS400DB01.RLOD0001.rltb71 as a on(l5vmtl=a.t71cd1 and a.t71rcd='23') " +
                  "where l5brn=1 and l5apno= " + E_appno.Text.Trim() + " and l5fvtm = 'Y' and l5mupd > 0 " +
                  "order by upd desc, upt desc ";

            //DS = busobj.RetriveAsDataSet(SQL);
            var resultds = _dataCenter.GetDataset<DataTable>(SQL, CommandType.Text).Result;
            if (resultds.success)
            {
                DS = resultds.data;

            }
            Session["ds_tm"] = DS;

            DataSet ds_verifyTM = new DataSet();
            if (DS != null && DS.Tables.Count > 0)
            {
                ds_verifyTM.Tables.Add(new DataTable());
                ds_verifyTM.Tables[0].Columns.Add(new DataColumn("22-23"));
                ds_verifyTM.Tables[0].Columns.Add(new DataColumn("Update Detail"));
                int GridRow = 1;
                foreach (DataRow dr in DS.Tables[0].Rows)
                {
                    //lb_found.Text = "Found Data";
                    ds_verifyTM.Tables[0].Rows.Add("22.เบอร์มือถือ : " + dr["u5mbtl"].ToString(),
                                                   "Update User : " + dr["u5musr"].ToString());

                    ds_verifyTM.Tables[0].Rows.Add("23.ผลการติดต่อ TM : " + dr["u5vmtl"].ToString() + "-" + dr["t71dst_a"].ToString(),
                                                   "Update Date : " + dr["u5mupd"].ToString());

                    ds_verifyTM.Tables[0].Rows.Add("", "Update Time : " + dr["u5mupt"].ToString());

                    //ds_verifyTM.Tables[0].Rows.Add("Verity TM Log:" + GridRow.ToString(), "");
                    ds_verifyTM.Tables[0].Rows.Add("", "");
                    GridRow += 1;
                }
                Session["ds_tm"] = ds_verifyTM;
                DS = (DataSet)Session["ds_tm"];
                G_Verify_TM.DataSource = DS;
                G_Verify_TM.DataBind();
                //busobj.CloseConnectioDAL();
                _dataCenter.CloseConnectSQL();
                //Fill Color
                for (int i = 0; i < G_Verify_TM.Rows.Count - 5; i++)
                {
                    if (i < 5)
                    {
                        G_Verify_TM.Rows[i].BackColor = System.Drawing.Color.LightBlue;
                    }

                    for (int j = 0; j <= 1; j++)
                    {
                        if (G_Verify_TM.Rows[i].Cells[j].Text.Trim() != G_Verify_TM.Rows[i + 4].Cells[j].Text.Trim())
                        {
                            try
                            {
                                if (G_Verify_TM.Rows[i].Cells[j].Text.Trim().Substring(0, 3) != "Ver")
                                {
                                    G_Verify_TM.Rows[i].Cells[j].BackColor = System.Drawing.Color.Pink;
                                }
                            }
                            catch { }
                        }
                    }

                    if (i > 0)
                    {
                        if ((i % 5) == 0)
                        {
                            G_Verify_TM.Rows[i - 1].BackColor = System.Drawing.Color.Aqua;
                        }
                    }
                }
                //ที่่ทำอันนี้เพราะอันสุดท้ายมันไม่แสดงสีเลยมา Fix ตรงอันสุดท้ายลบ 12 แล้วใส่สี
                if (G_Verify_TM.Rows.Count > 5)
                {
                    G_Verify_TM.Rows[G_Verify_TM.Rows.Count - 5].BackColor = System.Drawing.Color.Aqua;
                }
            }
            try
            {
                G_Verify_TM.Rows[G_Verify_TM.Rows.Count - 1].BackColor = System.Drawing.Color.Blue;
            }
            catch { }
        }

        void Find_TE()
        {
            E_error.Text = "";
            lb_found.Text = "";
            if (G_TE.Text.Trim() != "Y")
            {
                return;
            }

            ILDataCenter busobj = new ILDataCenter();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            busobj.UserInfomation = m_userInfo;

            DataSet DS = new DataSet();

            if ((E_appno.Text.Trim() == "") & (E_contract.Text.Trim() == ""))
            {
                E_error.Text = "กรุณาระบุ App No, Contract ก่อนทำการค้นหาข้อมูล";
                return;
            }
            string SQL = "";
            SQL = "select w12rsq as u12rsq, GR.DescriptionTHAI as gn14td, 'คุณ', w12nme as u12nme, w12snm as u12snm, " +
                "w12htl as u12htl, w12hex as u12hex, w12otl as u12otl, w12oex as u12oex, w12mob as u12mob, w12vte as u12vte, " +
                "case when w12udt > 0 then SUBSTRING(CAST(w12udt as nvarchar),7,2) + '/' + SUBSTRING(CAST(w12udt as nvarchar),5,2) + '/' + SUBSTRING(CAST(w12udt as nvarchar),1,4) else '' end as u12udt, " +
                "case when w12utm > 0 then SUBSTRING(CAST(w12utm as nvarchar),1,2) + ':' + SUBSTRING(CAST(w12utm as nvarchar),3,2) + ':' + SUBSTRING(CAST(w12utm as nvarchar),5,2) else '' end as u12utm, " +
                "w12uus as u12uus, w12udt udt,w12utm  utm " +
                "from AS400DB01.ILOD0001.ilwk12 " +
                "LEFT JOIN GeneralDB01.GeneralInfo.GeneralCenter GR on (GR.Code = w12rel and Type = 'RelationID') " +

                "where w12brn=1 and w12apn= " + E_appno.Text.Trim() + " " +
                "union " +
                "select l12rsq as u12rsq, GR.DescriptionTHAI as gn14td, 'คุณ', l12nme as u12nme, l12snm as u12snm, " +
                "l12htl as u12htl, l12hex as u12hex, l12otl as u12otl, l12oex as u12oex, l12mob as u12mob, l12vte as u12vte, " +
                "case when l12udt > 0 then SUBSTRING(CAST(l12udt as nvarchar),7,2) + '/' + SUBSTRING(CAST(l12udt as nvarchar),5,2) + '/' + SUBSTRING(CAST(l12udt as nvarchar),1,4) else '' end as u12udt, " +
                "case when l12utm > 0 then SUBSTRING(CAST(l12utm as nvarchar),1,2) + ':' + SUBSTRING(CAST(l12utm as nvarchar),3,2) + ':' + SUBSTRING(CAST(l12utm as nvarchar),5,2) else '' end as u12utm, " +
                "l12uus as u12uus , l12udt udt,l12utm  utm " +
                "from AS400DB01.ILOD0001.ilwk12hs " +
                "LEFT JOIN GeneralDB01.GeneralInfo.GeneralCenter GR on (GR.Code = l12rel and Type = 'RelationID') " +

                "where l12brn=1 and l12apn= " + E_appno.Text.Trim() + " " +
                "order by udt desc, utm desc ";

            //DS = busobj.RetriveAsDataSet(SQL);
            var resultds = _dataCenter.GetDataset<DataTable>(SQL, CommandType.Text).Result;
            if (resultds.success)
            {
                DS = resultds.data;

            }
            Session["ds_te"] = DS;

            string Mem_Record = "";
            DataSet ds_verifyTE = new DataSet();
            int GridRow = 1;
            if (DS != null && DS.Tables.Count > 0)
            {
                ds_verifyTE.Tables.Add(new DataTable());
                ds_verifyTE.Tables[0].Columns.Add(new DataColumn("Emergency Person"));
                ds_verifyTE.Tables[0].Columns.Add(new DataColumn("Update Detail"));
                foreach (DataRow dr in DS.Tables[0].Rows)
                {
                    //lb_found.Text = "Found Data";
                    if (GridRow == 1)
                    {
                        ds_verifyTE.Tables[0].Rows.Add(dr["u12rsq"].ToString() + ". คุณ" + dr["u12nme"].ToString() + dr["u12snm"].ToString() + "(" + dr["gn14td"].ToString() + ") " +
                                                   " Tel. " + dr["u12htl"].ToString() + " Ext." + dr["u12hex"].ToString() +
                                                   " Tel. " + dr["u12otl"].ToString() + " Ext." + dr["u12oex"].ToString() +
                                                   " Mobile." + dr["u12mob"].ToString() + " Verify : " + dr["u12vte"].ToString(),
                                                   "User : " + dr["u12uus"].ToString() + "Date : " + dr["u12udt"].ToString() + "Time : " + dr["u12utm"].ToString());
                    }
                    else
                    {
                        if (Mem_Record == dr["u12udt"].ToString() + dr["u12utm"].ToString() + dr["u12uus"].ToString())
                        {
                            ds_verifyTE.Tables[0].Rows.Add(dr["u12rsq"].ToString() + ". คุณ" + dr["u12nme"].ToString() + dr["u12snm"].ToString() + "(" + dr["gn14td"].ToString() + ") " +
                                                   " Tel. " + dr["u12htl"].ToString() + " Ext." + dr["u12hex"].ToString() +
                                                   " Tel. " + dr["u12otl"].ToString() + " Ext." + dr["u12oex"].ToString() +
                                                   " Mobile." + dr["u12mob"].ToString() + " Verify : " + dr["u12vte"].ToString(), "");
                        }
                        else
                        {
                            //ds_verifyTE.Tables[0].Rows.Add("Verity TM Log:" + GridRow.ToString(), "");
                            ds_verifyTE.Tables[0].Rows.Add("", "");
                            ds_verifyTE.Tables[0].Rows.Add(dr["u12rsq"].ToString() + ". คุณ" + dr["u12nme"].ToString() + dr["u12snm"].ToString() + "(" + dr["gn14td"].ToString() + ") " +
                                                   " Tel. " + dr["u12htl"].ToString() + " Ext." + dr["u12hex"].ToString() +
                                                   " Tel. " + dr["u12otl"].ToString() + " Ext." + dr["u12oex"].ToString() +
                                                   " Mobile." + dr["u12mob"].ToString() + " Verify : " + dr["u12vte"].ToString(),
                                                   "User : " + dr["u12uus"].ToString() + "Date : " + dr["u12udt"].ToString() + "Time : " + dr["u12utm"].ToString());
                        }
                    }
                    GridRow += 1;
                    Mem_Record = dr["u12udt"].ToString() + " " + dr["u12utm"].ToString() + " " + dr["u12uus"].ToString();
                }

                Session["ds_te"] = ds_verifyTE;
                DS = (DataSet)Session["ds_te"];
                G_Verify_TE.DataSource = DS;
                G_Verify_TE.DataBind();
                //busobj.CloseConnectioDAL();
                _dataCenter.CloseConnectSQL();
            }
            try
            {
                //if (GridRow > 2)
                //{
                //    G_Verify_TE.Rows[G_Verify_TE.Rows.Count - 1].BackColor = System.Drawing.Color.Blue;
                //}
            }
            catch { }
        }

        void Find_Judgment()
        {
            E_error.Text = "";
            lb_found.Text = "";

            ILDataCenter busobj = new ILDataCenter();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            busobj.UserInfomation = m_userInfo;

            DataSet DS = new DataSet();

            if ((E_appno.Text.Trim() == "") & (E_contract.Text.Trim() == ""))
            {
                E_error.Text = "กรุณาระบุ App No, Contract ก่อนทำการค้นหาข้อมูล";
                return;
            }

            string SQL = "";
            SQL = "select m13apt, gn61dt, m13apv, gn16dt, m13cha, gs16dt, m13sch, gs17dt, " +
                " SUBSTRING(CAST(m13bdt as varchar),7,2)+'/'+SUBSTRING(CAST(m13bdt as varchar),5,2)+'/'+SUBSTRING(CAST(m13bdt as varchar),1,4) as m13bdt,  " +
                "'06', m13mrt, G44.DescriptionTHAI as t44tds, m13smt, s44tds, m13sex, m13res, G32.DescriptionTHAI as g32tds, m13con, m13lyr, m13lmt,  " +
                " m13but, G22.DescriptionTHAI as gn22dt, m13occ, G27.DescriptionTHAI as  gn27dt, m13pos, G28.DescriptionTHAI as gn28dt, m13off, m13wky, m13wkm,  " +
                " m13slt, G17.DescriptionTHAI as gn17dt, m13net, m13ttl, m13mtl, m13hzp, m13ozp, m13emp, G68.DescriptionTHAI as gn68dt,  " +
                " m13chl, m13lna, m13pbl, m13sld, G71.DescriptionTHAI as gn71dt, m13rtl, gn70dt, gn67de,  " +
                " case when m13udt > 0 then SUBSTRING(CAST(m13udt as varchar),7,2)+'/'+SUBSTRING(CAST(m13udt as varchar),5,2)+'/'+SUBSTRING(CAST(m13udt as varchar),1,4) else '' end as m13udt_,  " +
                " case when m13utm > 0 then SUBSTRING(CAST(m13utm as varchar),1,2)+':'+SUBSTRING(CAST(m13utm as varchar),3,2)+':'+SUBSTRING(CAST(m13utm as varchar),5,2) else '' end as m13utm_,  " +
                " m13usr, m13upg, SUBSTRING(CAST(m13sno as varchar),13 ,8) as m13sno,  " +
                "case when m13upg = 'ILE002027F' then 'Prepare' " +
                "when m13upg = 'ILE002028I' then 'Interviw' " +
                "when m13upg = 'ILE002028K' then 'Kessai' " +
                "when m13upg = 'ILE002028C' then 'Credit' else '' end as Program  ,m13udt,m13utm " +
                "from AS400DB01.CSOD0001.csms13 " +
                " left join AS400DB01.GNOD0000.gntb61 G61 on(m13apt= G61.gn61cd and G61.GN61DL = '') " +
" left join AS400DB01.GNOD0000.gntb16 G16 on(m13apv= G16.gn16cd and SUBSTRING(CAST(g16.GN16FL as varchar),2,1) = '1') " +
" left join AS400DB01.GNOD0000.gnts16 on(m13cha=gs16cd) " +
" left join AS400DB01.GNOD0000.gnts17 on(m13cha=gs17cd and m13sch=gs17sc) " +
" left join GeneralDB01.GeneralInfo.GeneralCenter G44 on(m13mrt=G44.Code and G44.Type = 'MaritalStatusID') " +
" left join AS400DB01.GNOD0000.gnts44 on(m13smt=s44smt) " +
" left join GeneralDB01.GeneralInfo.GeneralCenter G32 on(m13res=G32.Code and G32.Type = 'ResidentalStatusID') " +
" left join GeneralDB01.GeneralInfo.GeneralCenter G22 on(m13but=G22.Code and G22.Type = 'CompanyBusinessID') " +
" left join GeneralDB01.GeneralInfo.GeneralCenter G27 on(m13occ=G27.Code and G27.Type = 'OccupationID') " +
" left join GeneralDB01.GeneralInfo.GeneralCenter G28 on(m13pos=G28.Code and G28.Type = 'PositionID') " +
" left join GeneralDB01.GeneralInfo.GeneralCenter G17 on(m13slt=G17.Code and G17.Type = 'SalaryTypeID') " +
" left join GeneralDB01.GeneralInfo.GeneralCenter G68 on(m13emp=G68.Code and G68.Type = 'EmploymentTypeID')" +
" left join GeneralDB01.GeneralInfo.GeneralCenter G71 on(m13emp=G71.Code and G71.Type = 'SalaryTimeID')" +
" left join AS400DB01.GNOD0000.gntb70 on(m13rtl=gn70cd) " +
" left join AS400DB01.GNOD0000.gntb67 on(m13ttl=gn67cd) " +
" where m13app='IL' and m13brn=1 and m13apn= " + E_appno.Text.Trim() + " " +
" union " +
" select m13apt, gn61dt, m13apv, gn16dt, m13cha, gs16dt, m13sch, gs17dt,  " +
" SUBSTRING(CAST(m13bdt as varchar),7,2)+'/'+SUBSTRING(CAST(m13bdt as varchar),5,2)+'/'+SUBSTRING(CAST(m13bdt as varchar),1,4) as m13bdt, " +
" '06', m13mrt, G44.DescriptionTHAI as t44tds, m13smt, s44tds, m13sex, m13res, G32.DescriptionTHAI as g32tds, m13con, m13lyr, m13lmt, " +
" m13but, G22.DescriptionTHAI as gn22dt, m13occ, G27.DescriptionTHAI as gn27dt, m13pos, G28.DescriptionTHAI as gn28dt, m13off, m13wky, m13wkm, " +
" m13slt, G17.DescriptionTHAI as gn17dt, m13net, m13ttl, m13mtl, m13hzp, m13ozp, m13emp, G68.DescriptionTHAI gn68dt, " +
" m13chl, m13lna, m13pbl, m13sld, G71.DescriptionTHAI gn71dt, m13rtl, gn70dt, gn67de, " +
" case when m13udt > 0 then SUBSTRING(CAST(m13udt as varchar),7,2)+'/'+SUBSTRING(CAST(m13udt as varchar),5,2)+'/'+SUBSTRING(CAST(m13udt as varchar),1,4) else '' end as m13udt_, " +
" case when m13utm > 0 then SUBSTRING(CAST(m13utm as varchar),1,2)+':'+SUBSTRING(CAST(m13utm as varchar),3,2)+':'+SUBSTRING(CAST(m13utm as varchar),5,2) else '' end as m13utm_, " +
" m13usr, m13upg, SUBSTRING(CAST(m13sno as varchar),13,8) as m13sno, " +
" case when m13upg = 'ILE002027F' then 'Prepare' " +
" when m13upg = 'ILE002028I' then 'Interviw' " +
" when m13upg = 'ILE002028K' then 'Kessai' " +
" when m13upg = 'ILE002028C' then 'Credit' else '' end as Program ,m13udt,m13utm " +
" from AS400DB01.CSOD0001.csms13hs " +
" left join AS400DB01.GNOD0000.gntb61 G61 on(m13apt= G61.gn61cd and G61.GN61DL = '') " +
" left join AS400DB01.GNOD0000.gntb16 G16 on(m13apv= G16.gn16cd and SUBSTRING(CAST(g16.GN16FL as varchar),2,1) = '1') " +
" left join AS400DB01.GNOD0000.gnts16 on(m13cha=gs16cd) " +
" left join AS400DB01.GNOD0000.gnts17 on(m13cha=gs17cd and m13sch=gs17sc) " +
" left join GeneralDB01.GeneralInfo.GeneralCenter G44 on(m13mrt=G44.Code and G44.Type = 'MaritalStatusID') " +
" left join AS400DB01.GNOD0000.gnts44 on(m13smt=s44smt) " +
" left join GeneralDB01.GeneralInfo.GeneralCenter G32 on(m13res=G32.Code and G32.Type = 'ResidentalStatusID') " +
" left join GeneralDB01.GeneralInfo.GeneralCenter G22 on(m13but=G22.Code and G22.Type = 'CompanyBusinessID')  " +
" left join GeneralDB01.GeneralInfo.GeneralCenter G27 on(m13occ=G27.Code and G27.Type = 'OccupationID') " +
" left join GeneralDB01.GeneralInfo.GeneralCenter G28 on(m13pos=G28.Code and G28.Type = 'PositionID') " +
" left join GeneralDB01.GeneralInfo.GeneralCenter G17 on(m13slt=G17.Code and G17.Type = 'SalaryTypeID') " +
" left join GeneralDB01.GeneralInfo.GeneralCenter G68 on(m13emp=G68.Code and G68.Type = 'EmploymentTypeID') " +
" left join GeneralDB01.GeneralInfo.GeneralCenter G71 on(m13emp=G71.Code and G71.Type = 'SalaryTimeID') " +
" left join AS400DB01.GNOD0000.gntb70 on(m13rtl=gn70cd) " +
" left join AS400DB01.GNOD0000.gntb67 on(m13ttl=gn67cd) " +
" where m13app='IL' and m13brn=1 and m13apn= " + E_appno.Text.Trim() + " " +
" order by m13udt desc, m13utm desc ";

            //DS = busobj.RetriveAsDataSet(SQL);
            var resultds = _dataCenter.GetDataset<DataTable>(SQL, CommandType.Text).Result;
            if (resultds.success)
            {
                DS = resultds.data;

            }
            Session["ds_judgment"] = DS;

            DataSet ds_judgment = new DataSet();
            if (DS != null && DS.Tables.Count > 0)
            {
                ds_judgment.Tables.Add(new DataTable());
                ds_judgment.Tables[0].Columns.Add(new DataColumn("1-10"));
                ds_judgment.Tables[0].Columns.Add(new DataColumn("11-20"));
                ds_judgment.Tables[0].Columns.Add(new DataColumn("21-28"));
                ds_judgment.Tables[0].Columns.Add(new DataColumn("Update Detail"));
                int GridRow = 1;
                foreach (DataRow dr in DS.Tables[0].Rows)
                {
                    //lb_found.Text = "Found Data";
                    ds_judgment.Tables[0].Rows.Add("01.Apply type : " + dr["m13apt"].ToString() + "-" + dr["gn61dt"].ToString(),
                                                   "11.จำนวนผู้ที่อยู่อาศัยด้วย : " + dr["m13con"].ToString(),//"11.ลักษณะที่อยู่อาศัย : " + dr["m13res"].ToString() + "-" + dr["g32tds"].ToString(),
                                                   "21.ลักษณะเบอร์บ้าน : " + dr["m13ttl"].ToString() + "-" + dr["gn67de"].ToString(),//"21.เบอร์มือถือ : " + dr["m13mtl"].ToString(), 
                                                   "Update User : " + dr["m13usr"].ToString());

                    ds_judgment.Tables[0].Rows.Add("02.Apply Via : " + dr["m13apv"].ToString() + "-" + dr["gn16dt"].ToString(),
                                                   "12.ลักษณะที่อยู่อาศัย : " + dr["m13res"].ToString() + "-" + dr["g32tds"].ToString(),//"12.ประเภทธุรกิจ : " + dr["m13but"].ToString() + "-" + dr["gn22dt"].ToString(),
                                                   "22.เบอร์มือถือ : " + dr["m13mtl"].ToString(), //"22.Post Code <Home> : " + dr["m13hzp"].ToString(),
                                                   "Update Date : " + dr["m13udt_"].ToString());

                    ds_judgment.Tables[0].Rows.Add("03.Apply Chanel : " + dr["m13cha"].ToString() + "-" + dr["gs16dt"].ToString(),
                                                   "13.ประเภทธุรกิจ : " + dr["m13but"].ToString() + "-" + dr["gn22dt"].ToString(),//"13.อาชีพ : " + dr["m13occ"].ToString() + "-" + dr["gn27dt"].ToString(),
                                                   "23.Post Code <Home> : " + dr["m13hzp"].ToString(),//"23.Post Code <Office> : " + dr["m13ozp"].ToString(),
                                                   "Update Time : " + dr["m13utm_"].ToString());

                    ds_judgment.Tables[0].Rows.Add("04.Sub Apply Chanel : " + dr["m13sch"].ToString() + "-" + dr["gs17dt"].ToString(),
                                                   "14.อาชีพ : " + dr["m13occ"].ToString() + "-" + dr["gn27dt"].ToString(),//"14.ตำแหน่ง : " + dr["m13pos"].ToString() + "-" + dr["gn28dt"].ToString(),
                                                   "24.Post Code <Office> : " + dr["m13ozp"].ToString(),//"24.No.of children : " + dr["m13chl"].ToString() + " Persons",
                                                   "Update Program : " + dr["m13upg"].ToString());

                    ds_judgment.Tables[0].Rows.Add("05.อายุ : " + dr["m13bdt"].ToString(),
                                                   "15.ตำแหน่ง : " + dr["m13pos"].ToString() + "-" + dr["gn28dt"].ToString(),//"15.จำนวนพนักงาน : " + dr["m13off"].ToString(),
                                                   "25.วงเงินที่ต้องการ : " + dr["m13lna"].ToString() + " บาท",
                                                   "Program : " + dr["Program"].ToString());
                    string noEmp = dr["m13off"].ToString().Trim() != "" ? (int.Parse(dr["m13off"].ToString())).ToString() : "-";
                    ds_judgment.Tables[0].Rows.Add("",
                                                   "16.จำนวนพนักงาน : " + noEmp,//"16.อายุงาน : " + dr["m13wky"].ToString() + " ปี" + dr["m13wkm"].ToString() + " เดือน",
                                                   "26.ความสามารถในการผ่อน : " + dr["m13pbl"].ToString() + " บาท");


                    ds_judgment.Tables[0].Rows.Add("07.สถานะภาพ : " + dr["m13mrt"].ToString() + "-" + dr["t44tds"].ToString() +
                                                               "(" + dr["m13smt"].ToString() + "-" + dr["s44tds"].ToString() + ")",
                                                   "17.อายุงาน : " + dr["m13wky"].ToString() + " ปี" + dr["m13wkm"].ToString() + " เดือน",//"17.ประเภทการจ้างงาน : " + dr["m13emp"].ToString() + "-" + dr["gn68dt"].ToString(),  
                                                   "27.วันที่เงินเดือนออก : " + dr["m13sld"].ToString() + "-" + dr["gn71dt"].ToString()
                                                   );

                    ds_judgment.Tables[0].Rows.Add("08.No.of children : " + dr["m13chl"].ToString() + " Persons",//"08.เพศ : " + dr["m13sex"].ToString(),
                                                   "18.ประเภทการจ้างงาน : " + dr["m13emp"].ToString() + "-" + dr["gn68dt"].ToString(), //"18.ลักษณะการรับเงินเดือน : " + dr["m13slt"].ToString() + "-" + dr["gn17dt"].ToString(),
                                                   "28.ความสามารถในการติดต่อ : " + dr["m13rtl"].ToString() + "-" + dr["gn70dt"].ToString()
                                                   );

                    ds_judgment.Tables[0].Rows.Add("09.เพศ : " + dr["m13sex"].ToString(),//"09.ระยะเวลาที่อยู่อาศัย : " + dr["m13lyr"].ToString() + " ปี" + dr["m13lmt"].ToString() + " เดือน",
                                                   "19.ลักษณะการรับเงินเดือน : " + dr["m13slt"].ToString() + "-" + dr["gn17dt"].ToString(),//"19.รายได้ต่อเดือน : " + dr["m13net"].ToString() + " บาท",
                                                   "Payment Ability : " + dr["m13sno"].ToString()
                                                   );

                    ds_judgment.Tables[0].Rows.Add(
                                                   "10.ระยะเวลาที่อยู่อาศัย : " + dr["m13lyr"].ToString() + " ปี" + dr["m13lmt"].ToString() + " เดือน",//"10.จำนวนผู้ที่อยู่อาศัยด้วย : " + dr["m13con"].ToString(),
                                                   "20.รายได้ต่อเดือน : " + dr["m13net"].ToString() + " บาท",//"20.ลักษณะเบอร์บ้าน : " + dr["m13ttl"].ToString() + "-" + dr["gn67de"].ToString()
                                                   ""// "20.เบอร์มือถือ : " + dr["m13mtl"].ToString()
                                                   );


                    /*ds_judgment.Tables[0].Rows.Add("01.Apply type : " + dr["m13apt"].ToString() + "-" + dr["gn61dt"].ToString(),
                                                   "11.ระยะเวลาที่อยู่อาศัย : " + dr["m13lyr"].ToString() + " ปี" + dr["m13lmt"].ToString() + " เดือน",
                                                   "21.Post Code <Home> : " + dr["m13hzp"].ToString(),
                                                   "Update User : " + dr["m13usr"].ToString());

                    ds_judgment.Tables[0].Rows.Add("02.Apply Via : " + dr["m13apv"].ToString() + "-" + dr["gn16dt"].ToString(),
                                                   "12.ประเภทธุรกิจ : " + dr["m13but"].ToString() + "-" + dr["gn22dt"].ToString(),
                                                   "22.Post Code <Office> : " + dr["m13ozp"].ToString(),
                                                   "Update Date : " + dr["m13udt"].ToString());

                    ds_judgment.Tables[0].Rows.Add("03.Apply Chanel : " + dr["m13cha"].ToString() + "-" + dr["gs16dt"].ToString(),
                                                   "13.อาชีพ : " + dr["m13occ"].ToString() + "-" + dr["gn27dt"].ToString(),
                                                   "23.ประเภทการจ้างงาน : " + dr["m13emp"].ToString() + "-" + dr["gn68dt"].ToString(),
                                                   "Update Time : " + dr["m13utm"].ToString());

                    ds_judgment.Tables[0].Rows.Add("04.Sub Apply Chanel : " + dr["m13sch"].ToString() + "-" + dr["gs17dt"].ToString(),
                                                   "14.ตำแหน่ง : " + dr["m13pos"].ToString() + "-" + dr["gn28dt"].ToString(),
                                                   "24.No.of children : " + dr["m13chl"].ToString() + " Persons",
                                                   "Update Program : " + dr["m13upg"].ToString());

                    ds_judgment.Tables[0].Rows.Add("05.อายุ : " + dr["m13bdt"].ToString(),
                                                   "15.จำนวนพนักงาน : " + dr["m13off"].ToString(),
                                                   "25.วงเงินที่ต้องการ : " + dr["m13lna"].ToString() + " บาท",
                                                   "Program : " + dr["Program"].ToString());

                    ds_judgment.Tables[0].Rows.Add("",
                                                   "16.อายุงาน : " + dr["m13wky"].ToString() + " ปี" + dr["m13wkm"].ToString() + " เดือน",
                                                   "26.ความสามารถในการผ่อน : " + dr["m13pbl"].ToString() + " บาท");

                    ds_judgment.Tables[0].Rows.Add("07.สถานะภาพ : " + dr["m13mrt"].ToString() + "-" + dr["t44tds"].ToString() + 
                                                               "(" + dr["m13smt"].ToString() + "-" + dr["s44tds"].ToString() + ")",
                                                   "17.ลักษณะการรับเงินเดือน : " + dr["m13slt"].ToString() + "-" + dr["gn17dt"].ToString(),
                                                   "27.วันที่เงินเดือนออก : " + dr["m13sld"].ToString() + "-" + dr["gn71dt"].ToString());

                    ds_judgment.Tables[0].Rows.Add("08.เพศ : " + dr["m13sex"].ToString(),
                                                   "18.รายได้ต่อเดือน : " + dr["m13net"].ToString() + " บาท",
                                                   "28.ความสามารถในการติดต่อ : " + dr["m13rtl"].ToString() + "-" + dr["gn70dt"].ToString());

                    ds_judgment.Tables[0].Rows.Add("09.ลักษณะที่อยู่อาศัย : " + dr["m13res"].ToString() + "-" + dr["g32tds"].ToString(),
                                                   "19.ลักษณะเบอร์บ้าน : " + dr["m13ttl"].ToString() + "-" + dr["gn67de"].ToString(),
                                                   "Payment Ability : " + dr["m13sno"].ToString());

                    ds_judgment.Tables[0].Rows.Add("10.จำนวนผู้ที่อยู่อาศัยด้วย : " + dr["m13con"].ToString(),
                                                   "20.เบอร์มือถือ : " + dr["m13mtl"].ToString());*/

                    //ds_judgment.Tables[0].Rows.Add("Judgment Log:" + GridRow.ToString(), "", "");
                    ds_judgment.Tables[0].Rows.Add("", "", "");
                    GridRow += 1;
                }
                Session["ds_judgment"] = ds_judgment;
                DS = (DataSet)Session["ds_judgment"];
                G_judgment.DataSource = DS;
                G_judgment.DataBind();
                //busobj.CloseConnectioDAL();
                _dataCenter.CloseConnectSQL();
                //Fill Color
                for (int i = 0; i < G_judgment.Rows.Count - 12; i++)
                {
                    if (i < 10)
                    {
                        G_judgment.Rows[i].BackColor = System.Drawing.Color.LightBlue;
                    }

                    for (int j = 0; j <= 3; j++)
                    {
                        if (G_judgment.Rows[i].Cells[j].Text.Trim() != G_judgment.Rows[i + 11].Cells[j].Text.Trim())
                        {
                            try
                            {
                                if (G_judgment.Rows[i].Cells[j].Text.Trim().Substring(0, 3) != "Jud")
                                {
                                    G_judgment.Rows[i].Cells[j].BackColor = System.Drawing.Color.Pink;
                                }
                            }
                            catch { }
                        }
                    }

                    if (i > 0)
                    {
                        if ((i % 11) == 0)
                        {
                            G_judgment.Rows[i - 1].BackColor = System.Drawing.Color.Aqua;
                        }
                    }
                }
                //ที่่ทำอันนี้เพราะอันสุดท้ายมันไม่แสดงสีเลยมา Fix ตรงอันสุดท้ายลบ 12 แล้วใส่สี
                if (G_judgment.Rows.Count > 13)
                {
                    G_judgment.Rows[G_judgment.Rows.Count - 12].BackColor = System.Drawing.Color.Aqua;
                }
            }
            try
            {
                G_judgment.Rows[G_judgment.Rows.Count - 1].BackColor = System.Drawing.Color.Blue;
            }
            catch { }
        }

        void Find_Product()
        {
            E_error.Text = "";
            lb_found.Text = "";
            ILDataCenter busobj = new ILDataCenter();
            UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
            busobj.UserInfomation = m_userInfo;

            DataSet DS = new DataSet();

            if ((E_appno.Text.Trim() == "") & (E_contract.Text.Trim() == ""))
            {
                E_error.Text = "กรุณาระบุ App No, Contract ก่อนทำการค้นหาข้อมูล";
                return;
            }
            string SQL = "";
            SQL = "select p1vdid, p10nam, c01cty, p1term, p1camp, c01cnm, p1item, t44des, " +
                  "p1pric, p1qty, p1pram, " +
                  "case when p1updt > 0 then SUBSTRING(CAST(p1updt as nvarchar),7,2) + '/' + SUBSTRING(CAST(p1updt as nvarchar),5,2) + '/' + SUBSTRING(CAST(p1updt as nvarchar),1,4) else '' end as p1updt_, " +
                  "case when p1uptm > 0 then SUBSTRING(CAST(p1uptm as nvarchar),1,2) + ':' + SUBSTRING(CAST(p1uptm as nvarchar),3,2) + ':' + SUBSTRING(CAST(p1uptm as nvarchar),5,2) else '' end as p1uptm_, " +
                  "p1upus, p1prog ,P1RESN, SUBSTRING(CAST(P1FILL as nvarchar),21,1) res_bureau, G101ED,G25DES,p1updt,p1uptm " +
                  "from AS400DB01.ILOD0001.ilms01 " +
                  "left join AS400DB01.ILOD0001.ilms10 on(p1vdid=p10ven) " +
                  "left join AS400DB01.ILOD0001.ilcp01 on(p1camp=c01cmp) " +
                  "left join AS400DB01.ILOD0001.iltb44 on(p1item=t44itm) " +
                  "left join AS400DB01.GNOD0000.gntb101 on(G101CD = SUBSTRING(CAST(P1FILL as nvarchar),21,1))  " +
                  "left join AS400DB01.GNOD0000.gntb25 on(P1RESN = G25RCD ) " +
                  "where p1brn=1 and p1apno=" + E_appno.Text.Trim() + " and p1vdid <> 0 " +
                  "union " +
                  "select p1vdid, p10nam, c01cty, p1term, p1camp, c01cnm, p1item, t44des, " +
                  "p1pric, p1qty, p1pram, " +
                  "case when p1updt > 0 then SUBSTRING(CAST(p1updt as nvarchar),7,2) + '/' + SUBSTRING(CAST(p1updt as nvarchar),5,2) + '/' + SUBSTRING(CAST(p1updt as nvarchar),1,4) else '' end as p1updt_, " +
                  "case when p1uptm > 0 then SUBSTRING(CAST(p1uptm as nvarchar),1,2) + ':' + SUBSTRING(CAST(p1uptm as nvarchar),3,2) + ':' + SUBSTRING(CAST(p1uptm as nvarchar),5,2) else '' end as p1uptm_, " +
                  "p1upus, p1prog ,P1RESN, SUBSTRING(CAST(P1FILL as nvarchar),21,1) res_bureau, G101ED,G25DES ,p1updt,p1uptm  " +
                  "from AS400DB01.ILOD0001.ilms01hs " +
                  "left join AS400DB01.ILOD0001.ilms10 on(p1vdid=p10ven) " +
                  "left join AS400DB01.ILOD0001.ilcp01 on(p1camp=c01cmp) " +
                  "left join AS400DB01.ILOD0001.iltb44 on(p1item=t44itm) " +
                  "left join AS400DB01.GNOD0000.gntb101 on(G101CD = substr(P1FILL,21,1))  " +
                  "left join AS400DB01.GNOD0000.gntb25 on(P1RESN = G25RCD ) " +
                  "where p1brn=1 and p1apno=" + E_appno.Text.Trim() + " and p1vdid <> 0 " +
                  "order by p1updt desc, p1uptm desc ";

            //DS = busobj.RetriveAsDataSet(SQL);
            var resultds = _dataCenter.GetDataset<DataTable>(SQL, CommandType.Text).Result;
            if (resultds.success)
            {
                DS = resultds.data;

            }
            Session["ds_product"] = DS;

            DataSet ds_product = new DataSet();
            if (DS != null && DS.Tables.Count > 0)
            {

                ds_product.Tables.Add(new DataTable());
                ds_product.Tables[0].Columns.Add(new DataColumn("Vendor-Campaign-Term"));
                ds_product.Tables[0].Columns.Add(new DataColumn("Product-Price-Quantity-LoanRequest"));
                ds_product.Tables[0].Columns.Add(new DataColumn("ผล Bureau & Reason"));
                ds_product.Tables[0].Columns.Add(new DataColumn("Update Detail"));


                int GridRow = 1;
                foreach (DataRow dr in DS.Tables[0].Rows)
                {
                    //lb_found.Text = "Found Data";
                    ds_product.Tables[0].Rows.Add("Vendor : " + dr["p1vdid"].ToString() + "-" + dr["p10nam"].ToString(),
                                                  "Product Item : " + dr["p1item"].ToString() + "-" + dr["t44des"].ToString(),
                                                  "ผล Bureau : " + dr["res_bureau"].ToString() + "-" + dr["G101ED"].ToString(),
                                                  "Update User : " + dr["p1upus"].ToString()
                                                  );

                    ds_product.Tables[0].Rows.Add("Campaign Type : " + dr["c01cty"].ToString(),
                                                  "Price/Item : " + dr["p1pric"].ToString(),
                                                  "Reason : " + dr["P1RESN"].ToString() + "-" + dr["G25DES"].ToString(),
                                                  "Update Date : " + dr["p1updt_"].ToString()

                                                  );

                    ds_product.Tables[0].Rows.Add("Total Term " + dr["p1term"].ToString(),
                                                  "Total Qty : " + dr["p1qty"].ToString(),
                                                  "",
                                                  "Update Time : " + dr["p1uptm_"].ToString()
                                                  );

                    ds_product.Tables[0].Rows.Add("Campaign " + dr["p1camp"].ToString() + "-" + dr["c01cnm"].ToString(),
                                                  "Loan Request : " + dr["p1pram"].ToString(),
                                                   "",
                                                  "Update Program : " + dr["p1prog"].ToString()

                                                  );

                    //ds_product.Tables[0].Rows.Add("Process Log:" + GridRow.ToString(), "", "");
                    ds_product.Tables[0].Rows.Add("", "", "");
                    GridRow += 1;
                }
                Session["ds_product"] = ds_product;
                DS = (DataSet)Session["ds_product"];
                G_product.DataSource = DS;
                G_product.DataBind();
                //busobj.CloseConnectioDAL();
                _dataCenter.CloseConnectSQL();

                //Fill Color
                for (int i = 0; i < G_product.Rows.Count - 6; i++)
                {
                    if (i < 5)
                    {
                        G_product.Rows[i].BackColor = System.Drawing.Color.LightBlue;
                    }

                    for (int j = 0; j <= 3; j++)
                    {
                        if (G_product.Rows[i].Cells[j].Text.Trim() != G_product.Rows[i + 5].Cells[j].Text.Trim())
                        {
                            try
                            {
                                if (G_product.Rows[i].Cells[j].Text.Trim().Substring(0, 3) != "Pro")
                                {
                                    G_product.Rows[i].Cells[j].BackColor = System.Drawing.Color.Pink;
                                }
                            }
                            catch { }
                        }
                    }

                    if (i > 0)
                    {
                        if ((i % 5) == 0)
                        {
                            G_product.Rows[i - 1].BackColor = System.Drawing.Color.Aqua;
                        }
                    }
                }

                if (G_product.Rows.Count > 6)
                {
                    G_product.Rows[G_product.Rows.Count - 6].BackColor = System.Drawing.Color.Aqua;
                }
            }
            try
            {
                G_product.Rows[G_product.Rows.Count - 1].BackColor = System.Drawing.Color.Blue;
            }
            catch { }
        }

        protected void ASPxPageControl1_ActiveTabChanged(object source, DevExpress.Web.ASPxTabControl.TabControlEventArgs e)
        {
            if (E_csn.Text.Trim() == "")
            {
                return;
            }

            //TH
            if ((ASPxPageControl1.ActiveTabIndex == 1) & (G_Verify_TM.Rows.Count == 0))
            {
                Find_TH();
            }

            //TM
            if ((ASPxPageControl1.ActiveTabIndex == 2) & (G_Verify_TM.Rows.Count == 0))
            {
                Find_TM();
            }

            //TE
            if ((ASPxPageControl1.ActiveTabIndex == 3) & (G_Verify_TE.Rows.Count == 0))
            {
                Find_TE();
            }

            //Judgment
            if ((ASPxPageControl1.ActiveTabIndex == 4) & (G_judgment.Rows.Count == 0))
            {
                Find_Judgment();
            }

            //Product
            if ((ASPxPageControl1.ActiveTabIndex == 5) & (G_product.Rows.Count == 0))
            {
                Find_Product();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            foreach (DataControlField field in G_Verify_TM.Columns)
            {
                field.HeaderStyle.Width = 50;
            }
        }
        protected void B_clear_Click(object sender, EventArgs e)
        {
            E_idno.Text = "";
            E_appno.Text = "";
            E_contract.Text = "";
            E_name.Text = "";
            E_custtype.Text = "";
            E_csn.Text = "";
            E_error.Text = "";
            G_Verify_TO.DataSource = null;
            G_Verify_TH.DataSource = null;
            G_Verify_TM.DataSource = null;
            G_Verify_TE.DataSource = null;
            G_judgment.DataSource = null;
            G_product.DataSource = null;
            G_Verify_TO.DataBind();
            G_Verify_TH.DataBind();
            G_Verify_TM.DataBind();
            G_Verify_TE.DataBind();
            G_judgment.DataBind();
            G_product.DataBind();
        }
        protected void btn_search_ID_Click(object sender, EventArgs e)
        {
            try
            {
                E_error.Text = "";
                if (E_idno.Text.Trim() == "" || E_idno.Text.Trim().Length < 13)
                {
                    E_error.Text = "Please input ID before search/ ID Length < 13 Characters ";
                }
                else
                {
                    ILDataCenter busobj = new ILDataCenter();
                    UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
                    busobj.UserInfomation = m_userInfo;

                    string SQL = "";
                    SQL = " SELECT p1apno , " +
                          " trim(ISNULL(GT.DescriptionTHAI,'')) + trim(trim(ISNULL(CG.NameInTHAI,'')) + ' ' + trim(ISNULL(CG.SurnameInTHAI,''))) as name " +
                          " FROM AS400DB01.ILOD0001.ilms01 WITH (NOLOCK) " +
                          " LEFT JOIN CustomerDB01.CustomerInfo.CustomerGeneral CG WITH (NOLOCK) ON(p1csno = CG.CISNumber)  " +
                          " left join GeneralDB01.GeneralInfo.GeneralCenter GT WITH (NOLOCK) on( CG.TitleID = GT.ID and  Type = 'TitleID')  " +
                          " WHERE CG.IdCard ='" + E_idno.Text.Trim() + "' AND " +
                          " (SUBSTRING(CAST(p1fill as varchar),25,1) IN ('1','2','3','4','5') or SUBSTRING(CAST( p1fill as varchar),25,1) IN ('P','R','I','B','K','C'))  ";

                    DataSet DS = new DataSet();
                    //busobj.RetriveAsDataSet(SQL);
                    var resultds = _dataCenter.GetDataset<DataTable>(SQL, CommandType.Text).Result;
                    if (resultds.success)
                    {
                        DS = resultds.data;

                    }
                    //busobj.CloseConnectioDAL();
                    _dataCenter.CloseConnectSQL();
                    E_appno.DataSource = DS;

                    E_appno.Items.Clear();
                    if (busobj.check_dataset(DS))
                    {
                        foreach (DataRow dr in DS.Tables[0].Rows)
                        {
                            E_appno.Items.Add(
                                new ListEditItem(dr["p1apno"].ToString().Trim(), dr["p1apno"].ToString().Trim()));

                            E_name.Text = dr["name"].ToString().Trim();
                        }

                    }
                    else
                    {
                        E_error.Text = " Data not found.";
                        E_appno.Text = "";
                        E_contract.Text = "";
                        E_name.Text = "";
                        E_custtype.Text = "";
                        lb_found.Text = "";


                    }
                    E_appno.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {

                E_error.Text = " Error , Please Try again.";
            }
        }
        protected void E_appno_SelectedIndexChanged(object sender, EventArgs e)
        {
            //E_csn.Text = "";
            E_contract.Text = "";
        }
    }
}