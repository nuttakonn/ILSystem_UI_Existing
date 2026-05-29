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
using EB_Service.DAL;

namespace ILSystem.ManageData.WorkProcess.Report.Inquiry_Closing_Payment
{
    public partial class Closing_Payment : System.Web.UI.Page
    {
        private DateTimeFormatInfo m_DThai = new CultureInfo("th-TH", false).DateTimeFormat;
        private ulong m_UpdDate = Convert.ToUInt32(DateTime.Now.ToString("yyyyMMdd"));
        private ulong m_UpdTime = Convert.ToUInt32(DateTime.Now.ToString("HHmmss"));
        private ILDataCenter ilObj;
        ILDataSubroutine iLDataSubroutine;
        DataCenter dataCenter = new DataCenter();
        ILDataCenterMssql iLDataCenterMssql;
        ILDataCenterClosingPayment CallEntClosePayment;
        protected void Page_Load(object sender, EventArgs e)
        {


            if (!IsPostBack)
            {
                bind_branch();
            }



        }


        #region ****--- function ---****


        // ***  Business Process ***//

        //***  calculate Installment ***//
        private bool calculateInstallment(string contract, string appNo, ref string err, ref DataSet ds)
        {

            try
            {
                ILDataSubroutine iLDataSubroutine = new ILDataSubroutine();
                ilObj = new ILDataCenter();
                UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
                ilObj.UserInfomation = m_userInfo;
                CallEntClosePayment = new ILDataCenterClosingPayment();
                string AppDate_ = "";
                iLDataSubroutine.Call_ILSR97("01", "YMD", m_userInfo.BizInit.ToString(), m_userInfo.BranchNo.ToString(), ref AppDate_);
               // ilObj.CloseConnectioDAL();
                string AppDate = AppDate_.PadLeft(8, '0');

                DataSet ds_012 = CallEntClosePayment.get_ilmd012(contract, appNo);
                dataCenter.CloseConnectSQL();
                string allTerm = "";
                string allInterest_rate = "";
                string allCreditUsage = "";
                if (ilObj.check_dataset(ds_012))
                {
                    DataRow dr_012 = ds_012.Tables[0].Rows[0];
                    string terms = dr_012["d012tt"].ToString();
                    string interest_rate = "";
                    string credit_Usage = "";

                    foreach (DataRow dr in ds_012.Tables[0].Rows)
                    {
                        for (int i = 1; i < 3; i++)
                        {
                            if (terms.Length < 3)
                            {
                                terms = "0" + terms;
                            }
                        }
                        allTerm = allTerm + terms;

                        if (dr["d012ir"].ToString().Trim().Substring(0, 1) == "-")
                        {
                            interest_rate = convCurrency(dr["d012ir"].ToString().Trim()).Replace(".", "");
                        }
                        else
                        {
                            interest_rate = "0" + convCurrency(dr["d012ir"].ToString().Trim()).Replace(".", "");
                        }

                        for (int j = 1; j < 5; j++)
                        {
                            if (interest_rate.Length < 5)
                            {
                                interest_rate = "0" + interest_rate;
                            }
                        }
                        allInterest_rate = allInterest_rate + interest_rate;
                        if (dr["d012cr"].ToString().Trim().Substring(0, 1) == "-")
                        {
                            credit_Usage = convCurrency(dr["d012cr"].ToString().Trim()).Replace(".", "");
                        }
                        else
                        {
                            credit_Usage = "0" + convCurrency(dr["d012cr"].ToString().Trim()).Replace(".", "");
                        }

                        for (int j = 1; j < 5; j++)
                        {
                            if (credit_Usage.Length < 5)
                            {
                                credit_Usage = "0" + credit_Usage;
                            }
                        }
                        allCreditUsage = allCreditUsage + credit_Usage;


                    }
                    //***  end for ***//
                    string contract_date = "";
                    string app_date = "";
                    string contNo = "";

                    //***** compound string *****//


                    //DataRow dr_iltb06 = ds_ilTB06.Tables[0].Rows[0];
                    //DataRow dr_campaign = ds_camp.Tables[0].Rows[0];
                    DataSet ds_01 = CallEntClosePayment.get_contractIL(appNo, dr_012["D012BR"].ToString());
                    dataCenter.CloseConnectSQL();
                    if (ilObj.check_dataset(ds_01))
                    {
                        DataRow dr_01 = ds_01.Tables[0].Rows[0];
                        string contDate = dr_01["p2cndt"].ToString().Trim().Substring(6, 2).PadLeft(2, '0') + dr_01["p2cndt"].ToString().Trim().Substring(4, 2).PadLeft(2, '0') + dr_01["p2cndt"].ToString().Trim().Substring(0, 4).PadLeft(4, '0');
                        string approveDate = (dr_01["p1avdt"].ToString().Trim().Substring(6, 2) + dr_01["p1avdt"].ToString().Trim().Substring(4, 2) + dr_01["p1avdt"].ToString().Trim().Substring(0, 4)).PadLeft(8, '0');
                        string totalTerm = dr_01["p2term"].ToString().Trim();
                        string totalRange = dr_01["p2rang"].ToString().Trim();
                        string nondue = dr_01["p2ndue"].ToString().Trim();
                        string p2frtm = dr_01["p2frtm"].ToString().Trim();
                        string p2infr = dr_01["p2infr"].ToString().Trim();
                        string p2lndr = dr_01["p2lndr"].ToString().Trim();
                        string p2dutr = dr_01["p2dutr"].ToString().Trim();
                        string P2CONT = dr_01["p1cont"].ToString().Trim();




                        string compound = dr_01["p1pram"].ToString().Trim().Replace(".", "").PadLeft(13, '0') + " " +
                                          contDate + " " +
                                          totalTerm.PadLeft(3, '0') + " " +
                                          totalRange.PadLeft(2, '0') + " " +
                                          nondue.Trim().PadLeft(2, '0') + " " +
                                          p2frtm.ToString().Replace(".", "").PadLeft(2, '0') + " " +
                                          p2infr.Replace(".", "").PadLeft(5, '0') + " " +
                                          p2lndr.Replace(".", "").PadLeft(4, '0') + " " +
                                          p2dutr.Replace(".", "").PadLeft(2, '0') + " " +
                                          approveDate + P2CONT + " ";

                        string PITEXT = compound;
                        string PITERM = allTerm;
                        string PIINTR = allInterest_rate;
                        string PICRUR = allCreditUsage;


                        // out parameter 
                        string POPCAM = "";
                        string POINTR = "";
                        string POCRUR = "";
                        string POINFR = "";
                        string PODIFR = ""; string POINST = ""; string POTOAM = ""; string PODUTY = "";
                        string POINTB = ""; string POCRUB = ""; string POINFB = ""; string POCONA = "";
                        string POFDAT = ""; string POAINR = ""; string POACRU = ""; string PODDAT = "";
                        string POPPRN = ""; string POINSD = ""; string POINTD = ""; string POCRUD = "";
                        string POINFD = ""; string POCDAT = ""; string POINCM = ""; string POREBT = "";
                        string POCLSA = ""; string POFLAG = "";



                        bool res24 = iLDataSubroutine.Call_ILSYD24D(PITEXT, PITERM, PIINTR, PICRUR,
                                  ref POPCAM, ref POINTR, ref POCRUR, ref POINFR,
                                  ref PODIFR, ref POINST, ref POTOAM, ref PODUTY,
                                  ref POINTB, ref POCRUB, ref POINFB, ref POCONA,
                                  ref POFDAT, ref POAINR, ref POACRU, ref PODDAT,
                                  ref POPPRN, ref POINSD, ref POINTD, ref POCRUD,
                                  ref POINFD, ref POCDAT, ref POINCM, ref POREBT,
                                  ref POCLSA, ref POFLAG, m_userInfo.BizInit, m_userInfo.BranchNo);
                    //    ilObj.CloseConnectioDAL();

                        if (res24)
                        {
                            //*** compute data into grid ***//
                            int row = 1;
                            DataTable dt = new DataTable("Term");
                            DataTable dt_installment = new DataTable("Installment");
                            DataTable dt_data = new DataTable("Data_use");

                            //************** table  data term *********************************//

                            int total_range = int.Parse(dr_01["p2rang"].ToString().Trim());
                            dt.Columns.Add("from_T", typeof(string));
                            dt.Columns.Add("to_T", typeof(string));
                            dt.Columns.Add("int_p", typeof(string));
                            dt.Columns.Add("int_amt", typeof(string));
                            dt.Columns.Add("cru_p", typeof(string));
                            dt.Columns.Add("cru_amt", typeof(string));
                            dt.Columns.Add("int_free", typeof(string));
                            dt.Columns.Add("total_amt", typeof(string));
                            dt.Columns.Add("oth", typeof(string));


                            dt.Columns.Add("PRINCIPAL", typeof(string));
                            dt.Columns.Add("INSTALL", typeof(string));
                            dt.Columns.Add("DUTY_STAMP", typeof(string));
                            dt.Columns.Add("INTEREST_BASE", typeof(string));
                            dt.Columns.Add("CR_USAGE_BASE", typeof(string));
                            dt.Columns.Add("INIT_FEE_BASE", typeof(string));
                            dt.Columns.Add("CONTRACT_AMOUNT", typeof(string));
                            dt.Columns.Add("FIRST_DATE", typeof(string));
                            dt.Columns.Add("AVG_INTEREST", typeof(string));
                            dt.Columns.Add("AVG_CR_USAGE", typeof(string));
                            dt.Columns.Add("CREDIT_BUREAU", typeof(string));



                            int len_1 = 0;
                            int len_3 = 0;
                            int len_4 = 0;
                            int len_5 = 0;
                            int len_6 = 0;
                            int len_7 = 0;
                            int len_8 = 0;
                            int len_9 = 0;
                            int len_10 = 0;
                            int len_11 = 0;
                            int len_12 = 0;
                            int nextTerm = 0;


                            decimal int_p_sum = 0;
                            decimal int_amt_sum = 0; // cell 3
                            decimal cru_p_sum = 0;  // cell 4
                            decimal cru_amt_sum = 0; // cell 5
                            decimal int_free_sum = 0; // cell 6
                            decimal total_amt_sum = 0; // cell 7
                            decimal oth_sum = 0; // cell 8
                            while (row <= total_range)
                            {
                                string from_t = "0";  // cell 0
                                string to_t = "0";   // cell 1
                                string int_p = "0";  // cell 2
                                string int_amt = "0"; // cell 3
                                string cru_p = "0";  // cell 4
                                string cru_amt = "0"; // cell 5
                                string int_free = "0"; // cell 6
                                string total_amt = "0"; // cell 7
                                string oth = "0"; // cell 8
                                string principal = "0";
                                string install = "0";

                                from_t = (1 + nextTerm).ToString(); // 0
                                if (row == 1)
                                {
                                    to_t = int.Parse(PITERM.Substring(0, 3)).ToString(); // 1
                                    int_p = PIINTR.Substring(0, 1) == "-" ? "-" + PIINTR.Substring(1, 2) + "." + PIINTR.Substring(3, 2) : PIINTR.Substring(1, 2) + "." + PIINTR.Substring(3, 2);//2 // **  substring เพราะว่า แต่ละ Row มีค่าไม่เท่ากัน  
                                    cru_p = PICRUR.Substring(0, 1) == "-" ? "-" + PICRUR.Substring(1, 2) + "." + PICRUR.Substring(3, 2) : PICRUR.Substring(1, 2) + "." + PICRUR.Substring(3, 2); //4

                                }
                                else if (row == 2)
                                {
                                    to_t = (nextTerm + int.Parse(PITERM.Substring(3, 3))).ToString();
                                    int_p = PIINTR.Substring(5, 1) == "-" ? "-" + PIINTR.Substring(6, 2) + "." + PIINTR.Substring(8, 2) : PIINTR.Substring(6, 2) + "." + PIINTR.Substring(8, 2); // **  substring เพราะว่า แต่ละ Row มีค่าไม่เท่ากัน  
                                    cru_p = PICRUR.Substring(5, 1) == "-" ? "-" + PICRUR.Substring(6, 2) + "." + PICRUR.Substring(8, 2) : PICRUR.Substring(6, 2) + "." + PICRUR.Substring(8, 2);
                                }
                                else if (row == 3)
                                {
                                    to_t = (nextTerm + int.Parse(PITERM.Substring(6, 3))).ToString();
                                    int_p = PIINTR.Substring(10, 1) == "-" ? "-" + PIINTR.Substring(11, 2) + "." + PIINTR.Substring(13, 2) : PIINTR.Substring(11, 2) + "." + PIINTR.Substring(13, 2); // **  substring เพราะว่า แต่ละ Row มีค่าไม่เท่ากัน  
                                    cru_p = PICRUR.Substring(10, 1) == "-" ? "-" + PICRUR.Substring(11, 2) + "." + PICRUR.Substring(13, 2) : PICRUR.Substring(11, 2) + "." + PICRUR.Substring(13, 2);
                                }
                                else if (row == 4)
                                {
                                    to_t = (nextTerm + int.Parse(PITERM.Substring(9, 3))).ToString();
                                    int_p = PIINTR.Substring(15, 1) == "-" ? "-" + PIINTR.Substring(16, 2) + "." + PIINTR.Substring(18, 2) : PIINTR.Substring(16, 2) + "." + PIINTR.Substring(18, 2); // **  substring เพราะว่า แต่ละ Row มีค่าไม่เท่ากัน  
                                    cru_p = PICRUR.Substring(15, 1) == "-" ? "-" + PICRUR.Substring(16, 2) + "." + PICRUR.Substring(18, 2) : PICRUR.Substring(16, 2) + "." + PICRUR.Substring(18, 2);
                                }
                                else if (row == 5)
                                {
                                    to_t = (nextTerm + int.Parse(PITERM.Substring(13, 3))).ToString();
                                    int_p = PIINTR.Substring(20, 1) == "-" ? "-" + PIINTR.Substring(21, 2) + "." + PIINTR.Substring(23, 2) : PIINTR.Substring(21, 2) + "." + PIINTR.Substring(23, 2); // **  substring เพราะว่า แต่ละ Row มีค่าไม่เท่ากัน  
                                    cru_p = PICRUR.Substring(20, 1) == "-" ? "-" + PICRUR.Substring(21, 2) + "." + PICRUR.Substring(23, 2) : PICRUR.Substring(21, 2) + "." + PICRUR.Substring(23, 2);
                                }

                                // v_5  //** cell 3 **//
                                int_amt = POINTR.Substring(len_3, 1) == "-" ? "-" + convCurrency(POINTR.Substring(len_3 + 1, 9) + "." + POINTR.Substring(len_3 + 10, 2))
                                                                            : convCurrency(POINTR.Substring(len_3, 10) + "." + POINTR.Substring(len_3 + 10, 2));

                                // V_6  //** cell5 **//
                                cru_amt = POCRUR.Substring(len_5, 1) == "-" ? "-" + convCurrency(POCRUR.Substring(len_5 + 1, 9) + "." + POCRUR.Substring(len_5 + 10, 2))
                                                                            : convCurrency(POCRUR.Substring(len_5, 10) + "." + POCRUR.Substring(len_5 + 10, 2));

                                //V_7  //** cell 6**//
                                int_free = POINFR.Substring(len_6, 1) == "-" ? "-" + convCurrency(POINFR.Substring(len_6 + 1, 9) + "." + POINFR.Substring(len_6 + 10, 2))
                                                                            : convCurrency(POINFR.Substring(len_6, 10) + "." + POINFR.Substring(len_6 + 10, 2));

                                //V_8  //** cell 8 **//
                                oth = PODIFR.Substring(len_8, 1) == "-" ? "-" + convCurrency(PODIFR.Substring(len_8 + 1, 2) + "." + PODIFR.Substring(len_8 + 3, 2))
                                                                            : convCurrency(PODIFR.Substring(len_8, 3) + "." + PODIFR.Substring(len_8 + 3, 2));

                                // V10  //** cell 7  **//
                                total_amt = convCurrency((decimal.Parse(POTOAM.Substring(len_7, 9) + "." + POTOAM.Substring(len_7 + 9, 2)) - decimal.Parse(oth)).ToString());

                                // Principal //**cell 9 **//
                                principal = convCurrency((decimal.Parse(POPCAM.Substring(len_9, 11) + "." + POPCAM.Substring(len_9 + 11, 2))).ToString());

                                //  Install // ** cell 10 **// 
                                install = convCurrency(decimal.Parse(POINST.Substring(len_10, 7)) + "." + "00").ToString();

                                dt.Rows.Add(from_t, to_t, int_p, int_amt, cru_p, cru_amt, int_free, total_amt, oth, principal, install);

                                //***  sum data ***//
                                int_p_sum += decimal.Parse(int_p);
                                int_amt_sum += decimal.Parse(int_amt);
                                cru_p_sum += decimal.Parse(cru_p);
                                cru_amt_sum += decimal.Parse(cru_amt);
                                int_free_sum += decimal.Parse(int_free);
                                total_amt_sum += decimal.Parse(total_amt);
                                oth_sum += decimal.Parse(oth);


                                nextTerm = int.Parse(to_t);
                                row += 1;
                                len_3 += 12;
                                len_5 += 12;
                                len_6 += 12;
                                len_7 += 11;
                                len_8 += 5;
                                len_9 += 13;
                                len_10 += 7;

                            }
                            dt.Rows.Add("", "", convCurrency(int_p_sum.ToString()), convCurrency(int_amt_sum.ToString()), convCurrency(cru_p_sum.ToString()),
                                        convCurrency(cru_amt_sum.ToString()), convCurrency(int_free_sum.ToString()), convCurrency(total_amt_sum.ToString()),
                                        convCurrency(oth_sum.ToString()), "", "",
                                        PODUTY, POINTB, POCRUB, POINFB, POCONA, POFDAT.Substring(6, 2) + "/" + POFDAT.Substring(4, 2) + "/" + POFDAT.Substring(0, 4),
                                        POAINR, POACRU, "");

                            //******************** Installment *********************//
                            //clear variable and declare field
                            row = 1;
                            len_1 = 0;
                            len_3 = 0;
                            len_4 = 0;
                            len_5 = 0;
                            len_6 = 0;
                            len_7 = 0;
                            len_8 = 0;
                            len_9 = 0;
                            len_10 = 0;
                            len_11 = 0;
                            len_12 = 0;
                            nextTerm = 0;
                            float term = PODDAT.Length / 8;

                            dt_installment.Columns.Add("term", typeof(string));
                            dt_installment.Columns.Add("begin", typeof(string));
                            dt_installment.Columns.Add("princ", typeof(string));
                            dt_installment.Columns.Add("intstallment", typeof(string));
                            dt_installment.Columns.Add("interest", typeof(string));
                            dt_installment.Columns.Add("cr_use", typeof(string));
                            dt_installment.Columns.Add("income", typeof(string));
                            dt_installment.Columns.Add("cur_princ", typeof(string));
                            dt_installment.Columns.Add("amt", typeof(string));
                            dt_installment.Columns.Add("INIT_FREE", typeof(string));
                            dt_installment.Columns.Add("closing_date", typeof(string));
                            dt_installment.Columns.Add("closing_rebate", typeof(string));
                            dt_installment.Columns.Add("amount", typeof(string));


                            //**   **//
                            decimal amt_next = 0;
                            while (row <= term)
                            {
                                string term_ = "";
                                string begin = "";
                                string princ = "";
                                string installment = "";
                                string interest = "";
                                string cr_use = "";
                                string income = "";
                                string cur_princ = "";
                                string amt = "";
                                // add 
                                string init_free = "";
                                string closing_date = "";
                                string closing_rebate = "";
                                string amount_ = "";

                                term_ = row.ToString();
                                begin = (PODDAT.Substring(len_1, 8)).Substring(6, 2) + "/" + (PODDAT.Substring(len_1, 8)).Substring(4, 2) + "/" + (PODDAT.Substring(len_1, 8)).Substring(0, 4);
                                princ = row == 1 ? dr_01["p1pram"].ToString().Trim() : amt_next.ToString();
                                installment = convCurrency(POINSD.Substring(len_3, 7));
                                interest = convCurrency(POINTD.Substring(len_4, 10) + "." + POINTD.Substring(len_4 + 10, 2));
                                cr_use = convCurrency(POCRUD.Substring(len_5, 10) + "." + POCRUD.Substring(len_5 + 10, 2));
                                cur_princ = convCurrency(POPPRN.Substring(len_7, 9) + "." + POPPRN.Substring(len_7 + 9, 2));
                                amt = (decimal.Parse(princ) - decimal.Parse(cur_princ)).ToString();
                                amt_next = decimal.Parse(amt);
                                init_free = convCurrency(POINFD.Substring(len_6, 10) + "." + POINFD.Substring(len_6 + 10, 2));
                                income = convCurrency(POINCM.Substring(len_10, 10) + "." + POINCM.Substring(len_10 + 10, 2));
                                closing_date = (POCDAT.Substring(len_9, 8)).Substring(6, 2) + "/" + (POCDAT.Substring(len_9, 8)).Substring(4, 2) + "/" + (POCDAT.Substring(len_9, 8)).Substring(0, 4);
                                amount_ = convCurrency(POCLSA.Substring(len_12, 9) + "." + POCLSA.Substring(len_12 + 9, 2));
                                closing_rebate = convCurrency(POREBT.Substring(len_11, 10) + "." + POREBT.Substring(len_11 + 10, 2));


                                len_1 += 8;
                                len_3 += 7;
                                len_4 += 12;
                                len_5 += 12;
                                len_6 += 12;
                                len_7 += 11;
                                len_9 += 8;
                                len_10 += 12;
                                len_11 += 12;
                                len_12 += 11;
                                row += 1;
                                dt_installment.Rows.Add(term_, begin, convCurrency(princ), convCurrency(installment), convCurrency(interest), convCurrency(cr_use), convCurrency(income),
                                                        convCurrency(cur_princ), convCurrency(amt), convCurrency(init_free), closing_date, closing_rebate, convCurrency(amount_));

                            }
                            //******************** Data for use *********************//
                            dt_data.Columns.Add("Duty", typeof(string));
                            dt_data.Columns.Add("Inst", typeof(string));
                            dt_data.Columns.Add("FdueDate", typeof(string));
                            dt_data.Columns.Add("ContAmt", typeof(string));
                            dt_data.Columns.Add("FdueAmt", typeof(string));
                            dt_data.Columns.Add("loanRequest", typeof(string));
                            dt_data.Columns.Add("Bureau", typeof(string));
                            //dt_data.Columns.Add("Total_pur", typeof(string));

                            string duty = convCurrency(PODUTY);
                            string inst = convCurrency(POINST.Substring(0, 7));
                            string fdueDate = dt_installment.Rows[0]["begin"].ToString();
                            string contAmt = convCurrency(POCONA);
                            string fdueAmt = dt_installment.Rows[0]["intstallment"].ToString();
                            string loanRequest_ = dr_01["p1pram"].ToString().Trim();  //  อย่าลืม  เอา total purche - down
                            string Bureau = "0.00";

                            //***  ncb ***//



                            if (AppDate.Trim() != "")
                            {
                              
                                DataSet ds_ncb = CallEntClosePayment.get_ExpenseType(AppDate.PadLeft(8, '0').Substring(4, 4) + AppDate.PadLeft(8, '0').Substring(2, 2) + AppDate.PadLeft(8, '0').Substring(0, 2));
                                dataCenter.CloseConnectSQL();
                                if (ilObj.check_dataset(ds_ncb))
                                {
                                    DataRow dr_ncb = ds_ncb.Tables[0].Rows[ds_ncb.Tables[0].Rows.Count - 1];
                                    Bureau = dr_ncb["G00AMT"].ToString();

                                }
                            }
                            else
                            {
                                return false;
                            }
                            dt.Rows[0]["CREDIT_BUREAU"] = Bureau;
                            dt_data.Rows.Add(duty, inst, fdueDate, contAmt, fdueAmt, loanRequest_, Bureau);
                            ds = new DataSet();
                            ds.Tables.Add(dt);
                            ds.Tables.Add(dt_installment);
                            ds.Tables.Add(dt_data);
                            return true;

                        }

                        return false;
                    }
                    return false;
                }
                return false;
            }
            catch (Exception ex)
            {
                return false;
            }


            //return ds;

        }

        private void bind_branch()
        {
            try
            {

                ilObj = new ILDataCenter();
                DataSet ds = new DataSet();
                iLDataCenterMssql = new ILDataCenterMssql();
                if (Cache["dsBranch"] != null)
                {
                    ds = (DataSet)Cache["dsBranch"];
                }
                else
                {
                    ds = iLDataCenterMssql.getILTB01();
                    Cache["dsBranch"] = ds;
                    Cache.Insert("dsBranch", ds, null, DateTime.Now.AddHours(12), TimeSpan.Zero);

                }

                //DataSet ds = ilObj.getILTB01();
                dd_branch.Items.Clear();
                dd_branch.Items.Add(new ListItem("All Branch", "999"));

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    dd_branch.Items.Add(
                    new ListItem(dr["T1BRN"].ToString().Trim() + " : " + dr["T1BNME"].ToString().Trim(), dr["T1BRN"].ToString().Trim()));
                }
            }
            catch (Exception ex)
            {

            }
        }


        private void searchDataCustomer()
        {
            try
            {
                CallEntClosePayment = new ILDataCenterClosingPayment();
                ILDataCenter ilObj = new ILDataCenter();
                ilObj = new ILDataCenter();
                UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
                ilObj.UserInfomation = m_userInfo;

                DataSet ds = new DataSet();

                if (dd_searchType.SelectedValue == "1")
                {
                    ds = CallEntClosePayment.get_ILClosingPayment(dd_branch.SelectedValue.ToString().Trim(), txt_search.Text.Trim(), "", "", "");
                }
                else if (dd_searchType.SelectedValue == "2")
                {
                    ds = CallEntClosePayment.get_ILClosingPayment(dd_branch.SelectedValue.ToString().Trim(), "", txt_search.Text.Trim(), "", "");
                }
                else if (dd_searchType.SelectedValue == "3")
                {
                    ds = CallEntClosePayment.get_ILClosingPayment(dd_branch.SelectedValue.ToString().Trim(), "", "", txt_search.Text.Trim(), "");
                }
                else if (dd_searchType.SelectedValue == "4")
                {
                    ds = CallEntClosePayment.get_ILClosingPayment(dd_branch.SelectedValue.ToString().Trim(), "", "", "", txt_search.Text.Trim());
                }


                if (!ilObj.check_dataset(ds))
                {
                    lb_rescard.Text = "Not found Data";
                }
                else
                {
                    lb_rescard.Text = "";
                }

                GridView_Cust.DataSource = ds;
                GridView_Cust.DataBind();



            }
            catch (Exception ex)
            {

            }
        }


        private string convCurrency(string currency)
        {
            try
            {
                string cur = string.Format("{0:n}", decimal.Parse(currency));
                return cur;
            }
            catch (Exception ex)
            {

                return "0.00";
            }
        }

        #endregion

        protected void btn_scr_Click(object sender, EventArgs e)
        {

        }
        protected void btnConfirmCancel_Click(object sender, EventArgs e)
        {

        }
        protected void btn_clear_Click(object sender, EventArgs e)
        {
            txt_search.Text = "";
            fn_clear();
        }
        protected void btn_search_Click(object sender, EventArgs e)
        {

            fn_clear();
            if (txt_search.Text.Trim() == "")
            {
                lb_rescard.Text = "กรุณาระบุข้อมูลที่ต้องการค้นหา";
                return;
            }
            searchDataCustomer();
        }
        private void fn_clear()
        {
            GridView_Cust.DataSource = null;
            GridView_Cust.DataBind();

            gv_install.DataSource = null;
            gv_install.DataBind();

            gvTerm.DataSource = null;
            gvTerm.DataBind();

            lb_csn.Text = "";
            lb_name.Text = "";
            lb_ID.Text = "";
            lb_appNo_SH.Text = "";
            lb_conNo_SH.Text = "";
            lb_vendor_sh.Text = "";
            lb_product_sh.Text = "";

            lb_keyBy.Text = "";
            lb_intBy.Text = "";
            lb_kesBy.Text = "";
            lb_app_date.Text = "";
            lb_duty_Stamp.Text = "";
            lb_Fdue_amt.Text = "";
            lb_cust_due.Text = "";
            lb_contDate.Text = "";
            lb_pur_AMT.Text = "";
            lb_down_AMT.Text = "";
            lb_princ.Text = "";
            lb_recieve.Text = "";
            lb_AppType.Text = "";
            lb_status.Text = "";

        }


        protected void GridView_Cust_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                iLDataSubroutine = new ILDataSubroutine();
                //**  Clear data **//
                lb_csn.Text = "";
                lb_name.Text = "";
                lb_ID.Text = "";
                lb_appNo_SH.Text = "";
                lb_conNo_SH.Text = "";
                lb_vendor_sh.Text = "";
                lb_product_sh.Text = "";

                lb_keyBy.Text = "";
                lb_intBy.Text = "";
                lb_kesBy.Text = "";
                lb_app_date.Text = "";
                lb_duty_Stamp.Text = "";
                lb_Fdue_amt.Text = "";
                lb_cust_due.Text = "";
                lb_contDate.Text = "";
                lb_pur_AMT.Text = "";
                lb_down_AMT.Text = "";
                lb_princ.Text = "";
                lb_recieve.Text = "";
                lb_AppType.Text = "";
                lb_status.Text = "";
                //*************************



                int dataItem = int.Parse(e.CommandArgument.ToString());
                if (e.CommandName.ToString() == "Sel")
                {
                    Label lb_appNo = (Label)GridView_Cust.Rows[dataItem].Cells[3].FindControl("lb_appNo");
                    Label lb_contract = (Label)GridView_Cust.Rows[dataItem].Cells[4].FindControl("lb_contract");
                    Label lb_name_ = (Label)GridView_Cust.Rows[dataItem].Cells[2].FindControl("lb_name_");
                    Label lb_ID_ = (Label)GridView_Cust.Rows[dataItem].Cells[1].FindControl("lb_ID_");
                    Label lb_CSN_ = (Label)GridView_Cust.Rows[dataItem].Cells[1].FindControl("lb_CSN_");

                    Label lb_p1aprj = (Label)GridView_Cust.Rows[dataItem].Cells[5].FindControl("lb_p1aprj");
                    Label lb_p1loca = (Label)GridView_Cust.Rows[dataItem].Cells[5].FindControl("lb_p1loca");
                    Label lb_p1rsts = (Label)GridView_Cust.Rows[dataItem].Cells[5].FindControl("lb_p1rsts");

                    Label lb_vendor_code = (Label)GridView_Cust.Rows[dataItem].Cells[5].FindControl("lb_vendor_code");
                    Label lb_vendor = (Label)GridView_Cust.Rows[dataItem].Cells[5].FindControl("lb_vendor");
                    Label lb_product = (Label)GridView_Cust.Rows[dataItem].Cells[5].FindControl("lb_product");

                    Label lb_key_inSH = (Label)GridView_Cust.Rows[dataItem].Cells[5].FindControl("lb_p1kusr");
                    Label lb_INT_BySH = (Label)GridView_Cust.Rows[dataItem].Cells[5].FindControl("lb_p1crcd");
                    Label lb_KES_BySH = (Label)GridView_Cust.Rows[dataItem].Cells[5].FindControl("lb_p1auth");
                    Label lb_appDateSH = (Label)GridView_Cust.Rows[dataItem].Cells[5].FindControl("lb_appDate_");
                    Label lb_dutySH = (Label)GridView_Cust.Rows[dataItem].Cells[5].FindControl("lb_p2duty");
                    Label lb_FD_amtSH = (Label)GridView_Cust.Rows[dataItem].Cells[5].FindControl("lb_p2fdam");
                    Label lb_FD_DateSH = (Label)GridView_Cust.Rows[dataItem].Cells[5].FindControl("lb_p2frdt");
                    Label lb_appTypeSH = (Label)GridView_Cust.Rows[dataItem].Cells[1].FindControl("lb_appType");

                    Label lb_p2cndtSH = (Label)GridView_Cust.Rows[dataItem].Cells[5].FindControl("lb_p2cndt");
                    Label lb_p1purcSH = (Label)GridView_Cust.Rows[dataItem].Cells[5].FindControl("lb_p1purc");
                    Label lb_p1downSH = (Label)GridView_Cust.Rows[dataItem].Cells[5].FindControl("lb_p1down");
                    Label lb_p2pcblSH = (Label)GridView_Cust.Rows[dataItem].Cells[5].FindControl("lb_p2pcbl");
                    Label lb_p1paytSH = (Label)GridView_Cust.Rows[dataItem].Cells[5].FindControl("lb_p1payt");




                    lb_csn.Text = lb_CSN_.Text.Trim();
                    lb_name.Text = lb_name_.Text.Trim();
                    lb_ID.Text = lb_ID_.Text.Trim();
                    lb_appNo_SH.Text = lb_appNo.Text.Trim();
                    lb_conNo_SH.Text = lb_contract.Text.Trim();
                    lb_vendor_sh.Text = lb_vendor_code.Text.Trim() + ":" + lb_vendor.Text.Trim();
                    lb_product_sh.Text = lb_product.Text.Trim();


                    lb_keyBy.Text = lb_key_inSH.Text.Trim();
                    lb_intBy.Text = lb_INT_BySH.Text.Trim();
                    lb_kesBy.Text = lb_KES_BySH.Text.Trim();
                    lb_app_date.Text = lb_appDateSH.Text.Trim();
                    lb_duty_Stamp.Text = convCurrency(lb_dutySH.Text.Trim());
                    lb_Fdue_amt.Text = convCurrency(lb_FD_amtSH.Text.Trim());
                    lb_cust_due.Text = lb_FD_DateSH.Text.Trim().Substring(6, 2) + "/" + lb_FD_DateSH.Text.Trim().Substring(4, 2) + "/" + lb_FD_DateSH.Text.Trim().Substring(0, 4);
                    lb_contDate.Text = lb_p2cndtSH.Text.Trim().Substring(6, 2) + "/" + lb_p2cndtSH.Text.Trim().Substring(4, 2) + "/" + lb_p2cndtSH.Text.Trim().Substring(0, 4);
                    lb_pur_AMT.Text = convCurrency(lb_p1purcSH.Text.Trim());
                    lb_down_AMT.Text = convCurrency(lb_p1downSH.Text.Trim());
                    lb_princ.Text = convCurrency(lb_p2pcblSH.Text.Trim());
                    lb_recieve.Text = lb_p1paytSH.Text.Trim();


                    string appType = "";
                    if (lb_appTypeSH.Text.Trim() == "01")
                    {
                        appType = "01 : สมัครแบบปกติ";
                    }
                    else if (lb_appTypeSH.Text.Trim() == "02")
                    {
                        appType = "02 : สมัครโดยใช้บัตร Easy buy";
                    }

                    lb_AppType.Text = appType;







                    ILDataCenter ilObj = new ILDataCenter();

                    ilObj = new ILDataCenter();
                    UserInfo m_userInfo = (UserInfo)Session["UserInfo"];
                    ilObj.UserInfomation = m_userInfo;
                    string POTEXT = "";

                    bool res37 = iLDataSubroutine.CALL_ILSR37(lb_p1aprj.Text.Trim(), lb_p1loca.Text.Trim(), lb_p1rsts.Text.Trim(), ref POTEXT, m_userInfo.BizInit, m_userInfo.BranchNo);
                 //   ilObj.CloseConnectioDAL();
                    if (res37)
                    {
                        lb_status.Text = POTEXT.Trim();
                    }



                    if (lb_conNo_SH.Text.Trim() == "" || lb_conNo_SH.Text.Trim() == "0000000000000000")
                    {
                        gvTerm.DataSource = null;
                        gvTerm.DataBind();

                        gv_install.DataSource = null;
                        gv_install.DataBind();
                        return;
                    }

                    string err = "";
                    DataSet ds = new DataSet();
                    bool resCal = calculateInstallment(lb_contract.Text.Trim(), lb_appNo.Text.Trim(), ref err, ref ds);
                    if (resCal)
                    {
                        gvTerm.DataSource = ds.Tables[0];
                        gvTerm.DataBind();

                        gv_install.DataSource = ds.Tables[1];
                        gv_install.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
        protected void btnLinkImageAndText_Click(object sender, EventArgs e)
        {
            try
            {
                Cache.Remove("dsBranch");
                bind_branch();
            }
            catch (Exception ex)
            {

            }
        }



    }
}