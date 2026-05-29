<%@ Control Language="C#"  AutoEventWireup="true" CodeBehind="IL_OnMobile.ascx.cs" Inherits="ILSystem.ManageData.WorkProcess.Report.Report_ILOnMobile.IL_OnMobile" %>
<%@ Register Assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxRoundPanel" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxPanel" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxEditors.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.ASPxGridView.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxGridView" TagPrefix="dx" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxPopupControl" TagPrefix="dx" %>

<style type="text/css">
    select {
        font-family: Verdana, Arial, Helvetica, sans-serif;
        font-size: 90%;
    }

    .style80 {
        height: 18px;
        width: 165px;
    }

    .td-Space {
        width: 30%;
    }

    .td-Name {
        width: 20%;
        text-align: left;
        font-family: Tahoma;
        font-size: small;
        font-weight: bold;
    }

    .td-Data {
        width: 50%;
        text-align: left;
        font-family: Tahoma;
        font-size: small;
    }

    .auto-style3 {
        width: 60%;
        font-family: Tahoma;
        font-weight: bold;
        font-size: 17px;
        text-align: center
    }

    .auto-style4 {
        width: 25%;
        text-align: center;
        font-size: small;
    }

    .auto-style5 {
        width: 25%;
        text-align: left;
        font-size: small;
    }

    .td-Space2 {
        width: 17%;
    }
    .td-Space12 {
        width: 17%;
    }
    .td-Space11 {
        width: 17%;
        text-align: center
    }

    .colorBlue {
        color: blue;
    }
    .colorRed {
        color: red;
    }

    .textAlignRight {
        text-align: right;
    }
    .textAlignleft {
        text-align: left;
    }
    .textAlignCenter {
        text-align: center;
    }
    .style81
    {
        width: 17%;
        height: 18px;
    }
    .style82
    {
        height: 18px;
    }

</style>

<table width="100%">
    <tr>
        <td align="center" style="text-align: center">
            <dx:aspxroundpanel id="ASPxRoundPanel1" runat="server"
                cssfilepath="~/App_Themes/Aqua/{0}/styles.css" csspostfix="Aqua"
                groupboxcaptionoffsety="-28px"
                spritecssfilepath="~/App_Themes/Aqua/{0}/sprite.css" width="100%"
                height="136px" style="text-align: left">
                <contentpaddings padding="14px"></contentpaddings>
                <contentpaddings padding="14px" />
                <headertemplate>
                    IL On Mobile Report
                </headertemplate>
                <panelcollection>
                    <dx:panelcontent id="PanelContent1" runat="server" supportsdisabledattribute="True">
                        <table id="tbSearch" runat="server" style="border: thin dotted #CCCCCC; width: 100%">
                            <tr>
                                <td style="text-align: left; height: 18px;">

                                    <asp:Label ID="Label2" runat="server"
                                        Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                        Text="Date From :" Width="130px"></asp:Label>
                                </td>
                                <td align="left" style="width: 800px">
                                    <table width="45%">
                                        <tr>
                                            <td style="width: 15%;">
                                                <asp:TextBox ID="txt_DateF" runat="server" Width="92px"></asp:TextBox>
                                                <cc1:calendarextender id="CalendarExtender1" runat="server" enabled="True"
                                                    format="dd/MM/eeee" popupbuttonid="ImageButton1"
                                                    targetcontrolid="txt_DateF">
                                                </cc1:calendarextender>
                                                <asp:ImageButton ID="ImageButton1" runat="server" ImageAlign="Bottom" ImageUrl="~/Images/CalendarBtn.gif" />
                                            </td>
                                            <td style="width: 2%" align="left">To</td>
                                            <td style="width: 17%" align="center">
                                                <asp:TextBox ID="txt_DateT" runat="server" Width="92px"></asp:TextBox>
                                                <cc1:calendarextender id="CalendarExtender2" runat="server" enabled="True"
                                                    format="dd/MM/eeee" popupbuttonid="ImageButton2"
                                                    targetcontrolid="txt_DateT">
                                                </cc1:calendarextender>
                                                <asp:ImageButton ID="ImageButton2" runat="server" ImageAlign="Bottom" ImageUrl="~/Images/CalendarBtn.gif" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                                <td style="text-align: left; height: 18px;">&nbsp;
                                </td>
                                <td style="text-align: left; height: 18px;">&nbsp;</td>
                            </tr>
                            <tr>
                                <td style="text-align: left; height: 18px;">
                                    <asp:Label ID="Label32" runat="server"
                                        Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                        Text="Contract :" Width="150px"></asp:Label>
                                </td>
                                <td align="left" style="width: 850px">
                                    <div style="float: left;">
                                        <table width="45%">
                                            <tr>
                                                <td style="width: 50%;">
                                                    <asp:TextBox ID="txtContractCust" runat="server" Width="124px" MaxLength="16"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                </td>
                                <td style="text-align: left; height: 18px;">&nbsp;</td>
                                <td style="text-align: left; height: 18px;">&nbsp;</td>
                            </tr>
                            <tr>
                                <td style="text-align: left; height: 18px;"></td>
                                <td align="left" style="width: 850px">
                                    <div style="float: left">
                                        <table width="45%">
                                            <tr>
                                                <td style="width: 50%;">
                                                    <asp:Button ID="B_Preview" runat="server" Height="24px"
                                                        Text="Find" Width="131px" BackColor="#87CEFA" BorderColor="#87CEFA"
                                                        ForeColor="#0040FF" BorderStyle="Outset" OnClick="B_Preview_Click" />
                                                </td>
                                                <td style="width: 50%;">
                                                    <asp:Button ID="btnReset" runat="server" Height="24px"
                                                        OnClick="btnReset_Click"
                                                        Text="Reset"
                                                        Width="135px" BackColor="#87CEFA" BorderColor="#87CEFA" ForeColor="#0040FF" BorderStyle="Outset" />
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                </td>
                                <td style="text-align: left; height: 18px;">&nbsp;
                                </td>
                                <td style="text-align: left; height: 18px;">&nbsp;</td>
                            </tr>
                            <tr>
                                <td style="text-align: left; height: 18px;" colspan="4">
                                    <dx:aspxlabel id="lblMsg" runat="server" font-bold="True" font-size="Medium"
                                        forecolor="Red">
                                    </dx:aspxlabel>
                                </td>

                            </tr>
                            <tr>
                                <td style="text-align: left;" class="style80">&nbsp;</td>
                                <td style="text-align: left;"></td>
                                <td style="text-align: left;"></td>
                                <td style="text-align: left; height: 18px;">&nbsp;</td>
                            </tr>
                        </table>

                        <asp:GridView ID="gvData" runat="server" AutoGenerateColumns="False"
                            BackColor="White" BorderColor="#DEDFDE" BorderStyle="Solid" BorderWidth="1px"
                            CellPadding="4" EnableModelValidation="True" ForeColor="Black"
                            GridLines="Vertical" Width="100%"
                            AllowPaging="True"
                            EmptyDataText="No records found" OnPageIndexChanging="gvData_PageIndexChanging">
                            <EmptyDataRowStyle BackColor="#D4668D" ForeColor="#FFFFFF" Font-Bold="true" HorizontalAlign="center" />
                            <AlternatingRowStyle BackColor="White" />
                            <FooterStyle BackColor="#CCCC99" />
                            <HeaderStyle BackColor="#87CEFA" Font-Bold="True" ForeColor="Black" />
                            <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
                            <RowStyle BackColor="#F7F7DE" />
                            <SelectedRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
                            <Columns>
                                <asp:TemplateField HeaderText="">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbtSelect" runat="server" OnClick="lbtSelect_Click">Select</asp:LinkButton>
                                        <asp:HiddenField ID="hdnCustId" runat="server" Value='<%#Eval("CustID")%>' />
                                        <asp:HiddenField ID="hdnContract" runat="server" Value='<%#Eval("ContractCust")%>' />
                                        <asp:HiddenField ID="hdnAppID" runat="server" Value='<%#Eval("AppID")%>' />
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Contract Number">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lb_ContractCust" runat="server" Text='<%#Eval("ContractCust")%>' OnClick="lbDetailContractNumber_Click"></asp:LinkButton>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Full Name">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_Prefix" runat="server" Text='<%#Eval("Prefix")%>'></asp:Label>
                                        <asp:Label ID="lb_Firstname" runat="server" Text='<%#Eval("Firstname")%>'></asp:Label>
                                        <asp:Label ID="lb_Surname" runat="server" Text='<%#Eval("Surname")%>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Term&Cond Version">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_TermCondVersion" runat="server" Text='<%#Eval("TermCondVersion")%>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Credit Model Status">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lb_CreditModelStatus" runat="server" Text='<%#Eval("CreditModelStatus")%>' OnClick="lbCreditModelStatust_Click"></asp:LinkButton>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Contract Status">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_ContractStatus" runat="server" Text='<%#Eval("ContractStatus")%>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Contract Description">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_DescriptionContSts" runat="server" Text='<%#Eval("DescriptionContSts")%>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Vendor Name">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_VendorName" runat="server" Text='<%#Eval("VendorName")%>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Vendor Scan QR">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_VendorQRCount" runat="server" Text='<%#Eval("VendorQRCount")%>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Delivery Product Status">
                                    <ItemTemplate>
                                        <asp:Label ID="lbq_DeliverProductStaus" runat="server" Text='<%#Eval("DeliverProductStatus")%>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Create Date Time">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_CreateDate" runat="server" Text='<%#Eval("CreateDate")%>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Update Date Time">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_UpdateDate" runat="server" Text='<%#Eval("UpdateDate")%>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" />
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>

                        <table id="tbDetail" runat="server" visible="false" style="width: 100%">
                            <tr>
                                <td class="td-Space"></td>
                                <td runat="server" class="td-Name">
                                    <label>
                                        Contract Number :</label>
                                </td>
                                <td class="td-Data">
                                    <asp:Label ID="lblContract" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="td-Space"></td>
                                <td runat="server" class="td-Name">
                                    <label>
                                        App ID :</label>
                                </td>
                                <td class="td-Data">
                                    <asp:Label ID="lblAppID" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="td-Space"></td>
                                <td runat="server" class="td-Name">
                                    <label>
                                        Umay Card Number :</label>
                                </td>
                                <td class="td-Data">
                                    <asp:Label ID="lblUmayCardNumber" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="td-Space"></td>
                                <td runat="server" class="td-Name">
                                    <label>
                                        Full Name :</label>
                                </td>
                                <td class="td-Data">
                                    <asp:Label ID="lblFullName" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="td-Space"></td>
                                <td runat="server" class="td-Name">
                                    <label>
                                        Product Type :</label>
                                </td>
                                <td class="td-Data">
                                    <asp:Label ID="lblProductType" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="td-Space">&nbsp;</td>
                                <td runat="server" class="td-Name">
                                    <label>
                                        Product Brand :</label>
                                </td>
                                <td class="td-Data">
                                    <asp:Label ID="lblProductBrand" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="td-Space"></td>
                                <td runat="server" class="td-Name">
                                    <label>
                                        Product Name :</label>
                                </td>
                                <td class="td-Data">
                                    <asp:Label ID="lblProductName" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="td-Space"></td>
                                <td runat="server" class="td-Name">
                                    <label>
                                        Product Price :</label>
                                </td>
                                <td class="td-Data">
                                    <asp:Label ID="lblProductPrice" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="td-Space"></td>
                                <td runat="server" class="td-Name">
                                    <label>
                                        Down Payment :</label>
                                </td>
                                <td class="td-Data">
                                    <asp:Label ID="lblDownPayment" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="td-Space"></td>
                                <td runat="server" class="td-Name">
                                    <label>
                                        Loan Request :</label>
                                </td>
                                <td class="td-Data">
                                    <asp:Label ID="lblLoanRequest" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="td-Space"></td>
                                <td runat="server" class="td-Name">
                                    <label>
                                        Stamp Duty Fee :</label>
                                </td>
                                <td class="td-Data">
                                    <asp:Label ID="lblStampDutyFee" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="td-Space"></td>
                                <td runat="server" class="td-Name">
                                    <label>
                                        NCB Fee :</label>
                                </td>
                                <td class="td-Data">
                                    <asp:Label ID="lblNCBFee" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="td-Space"></td>
                                <td runat="server" class="td-Name">
                                    <label>
                                        Interrest Rate :</label>
                                </td>
                                <td class="td-Data">
                                    <asp:Label ID="lblInterrestRate" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="td-Space"></td>
                                <td runat="server" class="td-Name">
                                    <label>
                                        Credit Usage Rate :</label>
                                </td>
                                <td class="td-Data">
                                    <asp:Label ID="lblCreditUsageRate" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="td-Space"></td>
                                <td runat="server" class="td-Name">
                                    <label>
                                        Total Term :</label>
                                </td>
                                <td class="td-Data">
                                    <asp:Label ID="lblTotalTerm" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="td-Space"></td>
                                <td runat="server" class="td-Name">
                                    <label>
                                        First Installment :</label>
                                </td>
                                <td class="td-Data">
                                    <asp:Label ID="lblFirstInstallment" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="td-Space"></td>
                                <td runat="server" class="td-Name">
                                    <label>
                                        Second Installment :</label>
                                </td>
                                <td class="td-Data">
                                    <asp:Label ID="lblSecondInstallment" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="td-Space"></td>
                                <td runat="server" class="td-Name">
                                    <label>
                                        Last Installment :</label>
                                </td>
                                <td class="td-Data">
                                    <asp:Label ID="lblLastInstallment" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="td-Space"></td>
                                <td runat="server" class="td-Name">
                                    <label>
                                        Vendor Name :</label>
                                </td>
                                <td class="td-Data">
                                    <asp:Label ID="lblVendorName" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="td-Space"></td>
                                <td runat="server" class="td-Name">
                                    <label>
                                        Create Date Time :</label>
                                </td>
                                <td class="td-Data">
                                    <asp:Label ID="lblCreateDateTime" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="td-Space"></td>
                                <td runat="server" class="td-Name"></td>
                                <td class="td-Data">
                                    <asp:Button ID="btnBack" runat="server" Height="24px"
                                        OnClick="btnBack_Click"
                                        Text="Back"
                                        Width="120px" BackColor="#87CEFA" BorderColor="#87CEFA" ForeColor="#0040FF" BorderStyle="Outset" />
                                </td>
                            </tr>
                        </table>
                        <div id="tbCreditModelStatus" runat="server" visible="false">
                            <div id="idCreditModelPrint">
                                <table style="width: 100%">
                                    <tr>
                                        <td class="td-Space2"></td>
                                        <td runat="server" class="auto-style3">
                                            <label>ความยินยอมในการนำข้อมูลที่ได้รับจากบริษัทข้อมูลเครดิตมาใช้จัดทำแบบจำลองด้านเครดิตโดยผ่านระบบอินเทอร์เน็ต</label>
                                        </td>
                                        <td class="td-Space2"></td>
                                    </tr>
                                    <tr>
                                        <td class="td-Space2"></td>
                                        <td>
                                            <label></label>
                                        </td>
                                        <td class="td-Space2"></td>
                                    </tr>
                                    <tr>
                                        <td class="td-Space2"></td>
                                        <td runat="server" class="auto-style4">
                                            <label>
                                                ข้าพเจ้า ชื่อ <span>
                                                    <asp:Label ID="lblName" Class="colorBlue" runat="server"></asp:Label></span> <span>นามสกุล </span><span>
                                                        <asp:Label ID="lblSurname" Class="colorBlue" runat="server"></asp:Label></span></label>
                                        </td>
                                        <td class="td-Space2"></td>
                                    </tr>
                                    <tr>
                                        <td class="td-Space2"></td>
                                        <td runat="server" class="auto-style4">
                                            <label>
                                                วัน/เดือน/ปีเกิด  <span>
                                                    <asp:Label ID="lblBirthday" Class="colorBlue" runat="server"></asp:Label></span> <span>เลขประจำตัวประชาชน </span><span>
                                                        <asp:Label ID="lblIDCard" Class="colorBlue" runat="server"></asp:Label></span></label>
                                        </td>
                                        <td class="td-Space2"></td>
                                    </tr>
                                    <tr>
                                        <td class="td-Space2"></td>
                                        <td runat="server" class="auto-style4">
                                            <label>
                                                วันเวลาที่ทำรายการความยินยอม  <span>
                                                    <asp:Label ID="lblCreateDate" Class="colorBlue" runat="server"></asp:Label></span> <span>เวลา </span><span>
                                                        <asp:Label ID="lblCreateTime" Class="colorBlue" runat="server"></asp:Label></span></label>
                                        </td>
                                        <td class="td-Space2"></td>
                                    </tr>
                                    <tr>
                                        <td class="td-Space2"></td>
                                        <td>
                                            <label></label>
                                        </td>
                                        <td class="td-Space2"></td>
                                    </tr>
                                    <tr>
                                        <td class="td-Space2"></td>
                                        <td runat="server" class="auto-style5">
                                            <label>
                                                <span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                                ข้าพเจ้ายินยอมให้บริษัท อีซี่ บาย จำกัด (มหาชน) ซึ่งเป็นสมาชิกของบริษัทข้อมูลเครดิต นำข้อมูลของ
                                                ข้าพเจ้าที่ได้รับจากบริษัทข้อมูลเครดิตเฉพาะส่วนที่ไม่สามารถระบุตัวตน เช่น ชื่อ นามสกุล เลขประจำตัวประชาชน รวมถึงข้อมูล
                                                อื่นใดที่สามารถระบุว่าเป็นข้าพเจ้าได้ ไปใช้เป็นปัจจัยหนึ่งในการจัดทำแบบจำลองด้านเครดิตตามกฎหมายว่าด้วยการประกอบธุรกิจ
                                                ข้อมูลเครดิตกำหนดเท่านั้น และให้คู่ฉบับและบรรดาสำเนา ภาพถ่าย ข้อมูลอิเล็กทรอนิกส์หรือโทรสาร ที่ได้ทำซ้ำขึ้นจากหนังสือให้
                                                ความยินยอมฉบับนี้ โดยการถ่ายสำเนา ถ่ายภาพ หรือบันทึกไว้ไม่ว่าในรูปแบบใดๆ ให้ถือเป็นหลักฐานในการให้ความยินยอมของ
                                                ข้าพเจ้าเช่นเดียวกัน ทั้งนี้ข้าพเจ้าทราบว่าเจ้าของข้อมูลมีสิทธิ์ที่จะให้ความยินยอมหรือไม่ก็ได้ และเมื่อให้ความยินยอมแล้ว
                                                เจ้าของ ข้อมูลจะแจ้งความประสงค์ไม่ให้ความยินยอมอีกต่อไปก็ได้
                                            </label>
                                        </td>
                                        <td class="td-Space2"></td>
                                    </tr>
                                    <tr>
                                        <td class="td-Space2"></td>
                                        <td>
                                            <label></label>
                                        </td>
                                        <td class="td-Space2"></td>
                                    </tr>
                                    <tr>
                                        <td class="td-Space2"></td>
                                        <td>
                                            <label></label>
                                        </td>
                                        <td class="td-Space2"></td>
                                    </tr>
                                </table>
                                <table style="width: 100%">
                                    <tr>
                                        <td class="td-Space12"></td>
                                        <td class="td-Space12"></td>
                                        <td class="td-Space12"></td>
                                        <td class="td-Space12"></td>
                                        <td class="td-Space12"></td>
                                    </tr>
                                    <tr>
                                        <td class="td-Space12"></td>
                                        <td class="td-Space12"></td>
                                        <td class="td-Space12"></td>
                                        <td class="td-Space11">
                                            <label>ข้าพเจ้าจึงได้ลงลายมือชื่อไว้เป็นสำคัญ</label>
                                        </td>
                                        <td class="td-Space12"></td>
                                    </tr>
                                    <tr>
                                        <td class="td-Space12"></td>
                                        <td class="td-Space12"></td>
                                        <td class="td-Space12"></td>
                                        <td class="td-Space12"></td>
                                        <td class="td-Space12"></td>
                                    </tr>
                                    <tr>
                                        <td class="td-Space12"></td>
                                        <td class="td-Space12"></td>
                                        <td class="td-Space12"></td>
                                        <td class="td-Space11">
                                            <label>
                                                 <asp:Label ID="lblFullNameinDetail" Class="colorBlue" runat="server"></asp:Label> 
                                            </label>
                                        </td>
                                        <td class="td-Space12"></td>
                                    </tr>
                                    <tr>
                                        <td class="td-Space12"></td>
                                        <td class="td-Space12"></td>
                                        <td class="td-Space12"></td>
                                        <td class="td-Space11">
                                             <label>ลงนามด้วยลายมือชื่ออิเล็กทรอนิกส์</label>
                                        </td>
                                        <td class="td-Space12"></td>
                                    </tr>
                                </table>
                            </div>
                            <table style="width: 100%">
                                <tr>
                                    <td class="td-Space2"></td>
                                    <td class="td-Space2"></td>
                                    <td class="td-Space11">
                                        <asp:Button ID="ButtonBackCreditModelStatus" runat="server" Height="24px"
                                            OnClick="btnBackCreditModelStatus_Click"
                                            Text="Back"
                                            Width="120px" BackColor="#87CEFA" BorderColor="#87CEFA" ForeColor="#0040FF" BorderStyle="Outset" />
                                        <span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                        <span>
                                            <asp:Button ID="ButtonPrintCreditModelStatus" runat="server" Height="24px"
                                                OnClick="btnPrintCreditModelStatus_Click"
                                                Text="Print"
                                                Width="120px" BackColor="#87CEFA" BorderColor="#87CEFA" ForeColor="#0040FF" BorderStyle="Outset" />
                                        </span>
                                    </td>
                                    <td class="td-Space2"></td>
                                    <td class="td-Space2"></td>
                                </tr>
                            </table>
                        </div>
                        <br />
                        <br />
                        <div id="detailContractNumber" runat="server" visible="false">
                            <div id="idDetailContractNumberPrint">
                                <div id="headingOnDetailContractNumber">
                                    <table style="width: 100%">
                                        <tr>
                                            <td class="td-Space11">
                                                <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/LogoReportILmobile.png" Height="102px" Width="137px" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style3">
                                                <label>ใบสมัคร/สัญญาสินเชื่อผ่อนชำระ</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style3">
                                                <label>[INSTALLMENT LOAN APPLICATION/AGREEMENT]</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style3">
                                               <label> </label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style4">
                                                <label>ทำที่ บริษัท อีซี่ บาย จำกัด (มหาชน) อาคาร รสา ทู ชั้น 8-11</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style4">
                                                <label>เลขที่ 1818 ถนนเพชรบุรี แขวงมักกะสัน เขตราชเทวี กรุงเทพมหานคร 10400</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style3">
                                               <label> </label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style4">
                                                <label>ฝ่ายลูกค้าสัมพันธ์ โทรศัพท์ 0-2695-0000 โทรสาร 0-2621-4381</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style4">
                                                <label>ทะเบียนเลขที่/เลขประจำตัวผู้เสียภาษีอากร 01075480000251</label>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                                <div class="ibBodyDetailContractNumber">
                                    <table style="width: 100%">
                                        <tr>
                                            <td class="auto-style5">
                                                <label>1.ร้านค้า/สาขา</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                 <asp:Label ID="lbl_DetailContractNumber_VendorName" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5">
                                                <label>2.วัน เดือน ปีทีสมัคร</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                <asp:Label ID="lbl_DetailContractNumber_CreateDateTime" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5">
                                                <label>3.เลขที่ลูกค้า</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                <asp:Label ID="lbl_DetailContractNumber_UmayCardNumber" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5">
                                                <label>4.ชื่อ-นามสกุล</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                <asp:Label ID="lbl_DetailContractNumber_FullName" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5">
                                                <label>5.เลขที่บัตรประชาชน</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                <asp:Label ID="lbl_DetailContractNumber_IDCard" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5">
                                                <label>6.เลขที่สัญญา</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                <asp:Label ID="lbl_DetailContractNumber_Contract" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5">
                                                <label>7.รหัสกิจกรรม</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                <asp:Label ID="lbl_DetailContractNumber_ProductBrandCode" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5">
                                                <label>8.ยี่ห้อ</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                <asp:Label ID="lbl_DetailContractNumber_ProductBrand" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5">
                                                <label>9.สินค้า</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                <asp:Label ID="lbl_DetailContractNumber_ProductName" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5">
                                                <label>10.ราคาสินค้า (รวม VAT.)</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                <asp:Label ID="lbl_DetailContractNumber_ProductPrice" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5">
                                                <label>11.ชำระเงินสด (เงินดาวน์)</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                <asp:Label ID="lbl_DetailContractNumber_DownPayment" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5">
                                                <label>12.ยอดเงินกู้</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                <asp:Label ID="lbl_DetailContractNumber_LoanRequest" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5">
                                                <label>13.ค่าอากรแสตบป์(บาท)*มีทศนิยมปัดขึ้นเป็น 1 บาท</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                <asp:Label ID="lbl_DetailContractNumber_StampDutyFee" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5">
                                                <label>14.ค่าใช้จ่ายในการตรวจสอบข้อมูลเครดิต(บาท)</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                <asp:Label ID="lbl_DetailContractNumber_NCBFee" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5">
                                                <label>15.อัตราดอกเบี้ย</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                <asp:Label ID="lbl_DetailContractNumber_InterrestRate" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5">
                                                <label>16.ค่าธรรมเนียบการใช้วงเงิน</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                <asp:Label ID="lbl_DetailContractNumber_CreditUsageRate" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5">
                                                <label>17.ระยะเวลา</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                <asp:Label ID="lbl_DetailContractNumber_TotalTerm" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5">
                                                <label>18.ยอดชำระรายเดือน</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                <asp:Label ID="lbl_DetailContractNumber_Installment" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5">
                                                <label>19.ค่างวด งวดที่ 1 งวดละ</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                <asp:Label ID="lbl_DetailContractNumber_FirstInstallment" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5">
                                                <label>20.ค่างวด งวดที่ 2 งวดละ</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                <asp:Label ID="lbl_DetailContractNumber_SecondInstallment" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5">
                                                <label>21.ค่างวด งวดที่ 3 ถึงงวดสุดท้าย งวดละ</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                <asp:Label ID="lbl_DetailContractNumber_LastInstallment" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5">
                                                <label>22.รหัสร้านค้า</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                <asp:Label ID="lbl_DetailContractNumber_VendorCode" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5 colorRed">
                                                <label>*ข้อควรระวัง!!</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                <label>- หากท่านผิดนัดชำระหนี้ จะถูกเรียกเก็บดอกเบี้ยและค่าติดตามทวงหนี้ จนกว่าจะชำระหนี้เสร้จสิ้น</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                <label>- ลูกค้าต้องเข้าใจเงื่อนไขและข้อตกลงทั่วไปก่อนตัดสินใจลงลายมือชื่อ หากสงสัย โปรดติดต่อฝ่ายลูกค้าสัมพันธ์ โทร. 0-2695-0000</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style5" >
                                                <label>- กู้เท่าที่จำเป็นและชำะคืนไหว</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style4" >
                                                <label>ยูมะ พลัส</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style4" >
                                                <label>ลงนามด้วยลายมือชื่ออิเล็กทรอนิกส์</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style4" >
                                                <asp:Label ID="lbl_DetailContractNumber_FullNameS" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style4" >
                                                <label>รับทราบข้อกำหนดและเงื่อนไขของสัญญาสินเชื่อผ่อนชำระ</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style4" >
                                                <asp:Label ID="lbl_DetailContractNumber_CreateDateTimeS" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style4" >
                                                <label>ข้าพเจ้าตกลงทำสัญญาสินเชื่อผ่อนชำระกับ</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style4" >
                                                <label>บริษัท อิซี่ บาย จำกัด (มหายน)</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style4" >
                                                <label>และให้ถือว่าข้อกำหนดและเงื่อนไขป็นส่วนหนึ่งของเสัญญาฉบับนี้</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style4" >
                                                <label></label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style4" >
                                                <label>ยืนยันการรีบสินคำผ่านระบบอินเตอร์เน็ต</label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="auto-style4" >
                                                <label>ข้าเจ้า (สมัคร/ผู้กู้ ขอให้ผู้ให้กู้ทำการชำระค่าสินค้า/ปริการที่ปรากฎหน้าในสมัคร/สัญญานี้อันเป็นหนี้ของข้าพเจ้าให้แก่ บริษัท/ร้านค้า/ห้างหุ่นส่วนจำกัดผู้ขายสินค้า/บริการข้างต้นตามยอดเงินกู้ที่ระบุทางต้นชื่ง ข้าพเจ้าได้รับสินค้าปริการเป็นที่เรียบร้อยแล้ว โคย ข้าพเจ้าถือว่าการชำระหนี้ของผู้ให้กู้ข้างต้นไม่ว่าโดยชำระ เป็นเงินสด เช็ค หรือการโอนเงินเป็นการยืนยันว่าผู้กู้ได้รับเงินกู้จากผู้ให้กู้ครบถ้วยแล้วนับแต่วันที่สั่งจ่ายเช็คหรือ วันที่ไอนเงิน ทั้งผู้กู้ตกลงยินยอมจำนวนเงินต้นค่าธรรมเนียนพร้อมค่าใช้จ่ายต่างๆ ตามที่ผู้ให้กู้กำหนด และปฏิบัติตามข้อตกลงและเงื่อนไขแห่งลัญญานี้รวมถึง เปิดเผยหรือแลกเปลี่ยนข้อมูลดังกว่าแก่บุคคลที่สามได้ ตามความเหมาะสม
                                                </label>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </div>
                            <div id="idFooterDetailContractNumber">
                                <table style="width: 100%">
                                    <tr>
                                        <td class="td-Space2"></td>
                                        <td class="td-Space2"></td>
                                        <td class="td-Space11">
                                            <asp:Button ID="ButtonBackPrintdetailContractNumber" runat="server" Height="24px"
                                                OnClick="btnBackDetailContractNumber_Click"
                                                Text="Back"
                                                Width="120px" BackColor="#87CEFA" BorderColor="#87CEFA" ForeColor="#0040FF" BorderStyle="Outset" />
                                            <span>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</span>
                                            <span>
                                                <asp:Button ID="ButtonPrintdetailContractNumber" runat="server" Height="24px"
                                                    OnClick="btnPrintdetailContractNumber_Click"
                                                    Text="Print"
                                                    Width="120px" BackColor="#87CEFA" BorderColor="#87CEFA" ForeColor="#0040FF" BorderStyle="Outset" />
                                            </span>
                                        </td>
                                        <td class="td-Space2"></td>
                                        <td class="td-Space2"></td>
                                    </tr>
                                </table>
                            </div>
                        </div>
                        <br />
                        <br />
                    </dx:panelcontent>
                </panelcollection>
            </dx:aspxroundpanel>
        </td>
    </tr>
</table>
