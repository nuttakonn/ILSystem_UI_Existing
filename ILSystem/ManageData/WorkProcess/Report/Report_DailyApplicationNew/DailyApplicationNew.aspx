<%@ Page Title="" Language="C#" MasterPageFile="~/ManageData/MasterSite/ChgManage_BlankSite.Master" AutoEventWireup="true" CodeBehind="DailyApplicationNew.aspx.cs" Inherits="ILSystem.ManageData.WorkProcess.Report.Report_DailyApplicationNew.DailyApplicationNew" %>
<%@ Register Src="~/ManageData/WorkProcess/UserControl/UC_Judgment.ascx" TagName="UC_Judgment"
    TagPrefix="uc1" %>
<%@ Register Assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxPopupControl" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxSplitter" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxRoundPanel" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxPanel" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxTabControl" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxClasses" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxGridView.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxGridView" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxEditors.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxLoadingPanel" TagPrefix="dx1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="phContents" runat="Server">
    <script type="text/javascript" src="../../../Js/ValidateNumber.js"></script>
    <script type="text/javascript">
        function TRANFER_EXPORT() {
            window.open("/ManageData/WorkProcess/Report/Report_DailyApplicationNew/EXCEL/Export_DaliyApplicationNew.aspx");
        }
        function TRANFER_REPORT_PRINT() {
            window.open("/ManageData/WorkProcess/Report/Report_DailyApplicationNew/REPORT/reportDaliyApplicationNew.aspx");
        }
    </script>

    <table style="width: 100%">
        <tr>
            <td style="text-align: left; width: 100%; height: 100%;">
                <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" CssFilePath="~/App_Themes/Aqua/{0}/styles.css"
                    CssPostfix="Aqua" GroupBoxCaptionOffsetY="-28px" SpriteCssFilePath="~/App_Themes/Aqua/{0}/sprite.css"
                    Width="100%" Height="136px">
                    <ContentPaddings Padding="5px" />
                    <HeaderTemplate>
                       Daily Application Analysis (New)
                    </HeaderTemplate>
                    <PanelCollection>
                        <dx:PanelContent ID="PanelContent1" runat="server" SupportsDisabledAttribute="True">
                            <table width="100%" border="0">
                                <tr style="height: 30px;">
                                    <td width="110">
                                        <asp:Label ID="Label30" runat="server"
                                            Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                            Text="Appl Date" Width="80px"></asp:Label></td>
                                    <td width="10" align="center">:</td>
                                    <td width="80px">
                                        <asp:TextBox ID="startDate" runat="server" Width="100px"></asp:TextBox>
                                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server"
                                            Format="dd/MM/eeee" PopupButtonID="calendarStart" TargetControlID="startDate">
                                        </cc1:CalendarExtender>
                                    </td>
                                    <td width="30" align="left">
                                        <%--<dx:ASPxButton ID="calendarStart" runat="server" EnableDefaultAppearance="False" Cursor="pointer">
                                            <Image Url="~/ManageData/Images/CalendarBtn.gif"></Image>

                                            <Border BorderStyle="None" />
                                            <DisabledStyle CssClass="calendars"></DisabledStyle>
                                        </dx:ASPxButton>--%>
                                        <asp:ImageButton ID="calendarStart" runat="server" ImageAlign="Bottom" 
                        ImageUrl="~/ManageData/Images/CalendarBtn.gif" />
                                    </td>
                                    <td align="left" style="width: 30px">-</td>
                                    <td width="90">
                                        <asp:TextBox ID="endDate" runat="server" Width="100px"></asp:TextBox>
                                        <cc1:CalendarExtender ID="CalendarExtender2" runat="server" Enabled="True"
                                            Format="dd/MM/eeee" PopupButtonID="calendarEnd" TargetControlID="endDate">
                                        </cc1:CalendarExtender>
                                    </td>
                                    <td width="40">
                                        <%--<dx:ASPxButton ID="calendarEnd" runat="server" EnableDefaultAppearance="False" Cursor="pointer">
                                            <Image Url="~/ManageData/Images/CalendarBtn.gif"></Image>

                                            <Border BorderStyle="None" />
                                            <DisabledStyle CssClass="calendars"></DisabledStyle>
                                        </dx:ASPxButton>--%>
                                         <asp:ImageButton ID="calendarEnd" runat="server" ImageAlign="Bottom" 
                        ImageUrl="~/ManageData/Images/CalendarBtn.gif" />
                                    </td>
                                    <td width="115">
                                        <asp:Label ID="Label36" runat="server"
                                            Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                            Text="Department" Width="80px"></asp:Label></td>
                                    <td width="10" align="center">:</td>
                                    <td width="150">
                                        <asp:DropDownList ID="ddlDepartment" runat="server"  Width="155px">
                                        </asp:DropDownList></td>
                                    <%--<td width="20"></td>--%>
                                    <%--<td width="75">
                                        </td>--%>
                                    <td style="width: 15px">
                                        <asp:Label ID="Label40" runat="server"
                                            Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                            Text="Using Type" Width="90px"></asp:Label>
                                    </td>
                                    <td width="10" align="center">:</td>
                                    <td width="200">
                                        <asp:DropDownList ID="ddlUsingType" runat="server"  Width="155px">
                                        </asp:DropDownList></td>
                                    <td width="130">
                                        <dx:ASPxButton ID="btnExport" runat="server" value="modeSave" Text="Export to Excel" CssClass="imgNormal2" Cursor="pointer" OnClick="EXPORT_EXCEL">
                                            <Image Url="~\Images\icon\excel.png" Width="16"></Image>
                                            <%--<ClientSideEvents Click="function(s, e) { LoadingPanel.Show();}" />--%>
                                            <DisabledStyle CssClass="imgGreyscal">
                                            </DisabledStyle>
                                        </dx:ASPxButton>

                                    </td>
                                    <td></td>
                                </tr>
                                <tr style="height: 30px;">
                                    <td>
                                        <asp:Label ID="Label31" runat="server"
                                            Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                            Text="Interview User" Width="105px"></asp:Label></td>
                                    <td width="10" align="center">:</td>
                                    <td width="90" colspan="2">
                                        <asp:TextBox runat="server" autocomplete="off"  Width="155px" ID="interviewUser"></asp:TextBox></td>
                                    <td align="center" style="width: 30px">&nbsp;</td>
                                    <td width="90" colspan="2">
                                        <asp:CheckBoxList ID="chbAllInterview" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ONCHANGE_CHB_INTERVIEW">
                                            <asp:ListItem Value="1">ALL INTERVIEW</asp:ListItem>
                                        </asp:CheckBoxList>
                                    </td>
                                    <td>
                                        <asp:Label ID="Label37" runat="server"
                                            Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                            Text="Branch" Width="80px"></asp:Label></td>
                                    <td width="10" align="center">:</td>
                                    <td>
                                        <asp:DropDownList ID="ddlBranch" runat="server"  Width="155px">
                                        </asp:DropDownList></td>

                                    <td style="width: 15px">
                                        <asp:Label ID="Label41" runat="server"
                                            Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                            Text="CL Branch" Width="80px"></asp:Label></td>
                                    <td width="10" align="center">:</td>
                                    <td>
                                        <asp:DropDownList ID="ddlClBranch" runat="server"  Width="155px">
                                        </asp:DropDownList></td>
                                    <td width="130">
                                        <dx:ASPxButton ID="btnPrint" runat="server" value="modeSave" Text="Report Preview" CssClass="imgNormal2" Cursor="pointer" OnClick="REPORT_PRINT">
                                            <Image Url="~\Images\icon\print.png" Width="16"></Image>
                                            <ClientSideEvents Click="function(s, e) { LoadingPanel.Show();}" />
                                            <DisabledStyle CssClass="imgGreyscal">
                                            </DisabledStyle>
                                        </dx:ASPxButton>
                                    </td>
                                    <td></td>
                                </tr>
                                <tr style="height: 30px;">
                                    <td>
                                        <asp:Label ID="Label32" runat="server"
                                            Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                            Text="Kessai User" Width="90px"></asp:Label></td>
                                    <td width="10" align="center">:</td>
                                    <td width="90" colspan="2">
                                        <asp:TextBox runat="server" autocomplete="off"  Width="155px" ID="kessaiUser"></asp:TextBox></td>
                                    <td align="center" style="width: 30px">&nbsp;</td>
                                    <td width="90" colspan="2">

                                        <asp:CheckBoxList ID="chbAllKessai" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ONCHANGE_CHB_KESSAI">
                                            <asp:ListItem Value="1">ALL KESSAI</asp:ListItem>
                                        </asp:CheckBoxList>

                                    </td>
                                    <td>
                                        <asp:Label ID="Label38" runat="server"
                                            Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                            Text="Telephone Type" Width="110px"></asp:Label></td>
                                    <td width="10" align="center">:</td>
                                    <td>
                                        <asp:DropDownList ID="ddlTelephoneType" runat="server"  Width="155px">
                                        </asp:DropDownList></td>


                                    <td style="width: 15px">
                                        <asp:Label ID="Label42" runat="server"
                                            Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                            Text="Status" Width="80px"></asp:Label>
                                    </td>
                                    <td width="10" align="center">:</td>
                                    <td>
                                        <asp:DropDownList ID="ddlStatus" runat="server"  Width="155px">
                                        </asp:DropDownList></td>
                                    <td width="130">
                                        <dx:ASPxButton ID="btnSearchData" runat="server" value="modeSave" Text="Search Data&nbsp;&nbsp;&nbsp;&nbsp;" CssClass="imgNormal2" Cursor="pointer" OnClick="SEARCH_DATA">
                                            <Image Url="~\Images\icon\find.png" Width="16"></Image>
                                            <ClientSideEvents Click="function(s, e) { LoadingPanel.Show();}" />
                                            <DisabledStyle CssClass="imgGreyscal">
                                            </DisabledStyle>
                                        </dx:ASPxButton>
                                    </td>
                                    <td></td>
                                </tr>
                                <tr style="height: 30px;">
                                    <td>
                                        <asp:Label ID="Label33" runat="server"
                                            Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                            Text="App Type" Width="80px"></asp:Label></td>
                                    <td width="10" align="center">:</td>
                                    <td width="90" colspan="2">
                                        <asp:DropDownList ID="ddlAppType" runat="server"  Width="159px">
                                        </asp:DropDownList></td>
                                    <td align="center" style="width: 30px">&nbsp;</td>
                                    <td width="90" colspan="2"></td>
                                    <td>
                                        <asp:Label ID="Label39" runat="server"
                                            Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                            Text="Vendor" Width="80px"></asp:Label></td>
                                    <td width="10" align="center">:</td>
                                    <td>
                                        <asp:TextBox runat="server"  Width="151px" autocomplete="off" ID="txtVendor" MaxLength="13" OnKeyPress="return chkNumber(this)"></asp:TextBox></td>
                                    <td>
                                        <dx:ASPxButton ID="btnAddRank" runat="server" CssClass="button_bg_withe" OnClick="CLICK_SELECT_VENDOR" BackColor="White" EnableDefaultAppearance="False" Cursor="pointer">
                                            <Image Url="~\Images\icon\search.png" Width="20"></Image>
                                            <ClientSideEvents Click="function(s, e) { LoadingPanel.Show();}" />
                                            <Border BorderStyle="None" />
                                            <DisabledStyle CssClass="imgGreyscal"></DisabledStyle>
                                        </dx:ASPxButton>
                                    </td>
                                    <td width="10" align="center"></td>
                                    <%--   <td align="center" style="padding-left: 100px;">&nbsp;</td>--%>
                                    <%--  <td></td>--%>
                                    <td></td>
                                    <td width="130">
                                        <dx:ASPxButton ID="btnClear" runat="server" Text="Clear Data &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" CssClass="imgNormal2" Cursor="pointer" OnClick="CLEAR_DATA_LIST">
                                            <Image Url="~\Images\icon\refresh.png" Width="16"></Image>
                                            <%--   <ClientSideEvents Click="function(s, e) { LoadingPanel.Show();}" />--%>
                                            <DisabledStyle CssClass="imgGreyscal">
                                            </DisabledStyle>
                                        </dx:ASPxButton>
                                    </td>
                                    <td>&nbsp;</td>
                                </tr>
                            </table>
                            <br />
                            <hr />
                            <table width="100%" style="display: inline-block; white-space: nowrap;">

                                <tr>
                                    <td align="left">


                                        <div style="height: 500px; width: 1300px; overflow-y: scroll; overflow-x: scroll;">
                                            <%--  <table width="100%" class="bg1" border="1" style="border-collapse: collapse;">
                                                                    <tr align="center" style="height: 20px;">
                                                                        <td>
                                                                            <asp:Label ID="Label27" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                                                                Text="No" Height="16px"></asp:Label></td>
                                                                        <td>
                                                                            <asp:Label ID="Label28" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                                                                Text="App date" Height="16px"></asp:Label></td>
                                                                        <td >
                                                                            <asp:Label ID="Label34" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                                                                Text="type"  Height="16px"></asp:Label></td>
                                                                        <td>
                                                                            <asp:Label ID="Label35" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                                                                Text="Apv date"  Height="16px"></asp:Label></td>
                                                                         <td>
                                                                            <asp:Label ID="Label6" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                                                                Text="Contract" Height="16px"></asp:Label></td>
                                                                        <td>
                                                                            <asp:Label ID="Label7" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                                                                Text="Vendor" Height="16px"></asp:Label></td>
                                                                        <td >
                                                                            <asp:Label ID="Label8" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                                                                Text="Loan amt"  Height="16px"></asp:Label></td>
                                                                        <td>
                                                                            <asp:Label ID="Label9" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                                                                Text="Down"  Height="16px"></asp:Label></td>
                                                                         <td>
                                                                            <asp:Label ID="Label10" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                                                                Text="Cont Amt" Height="16px"></asp:Label></td>
                                                                        <td>
                                                                            <asp:Label ID="Label11" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                                                                Text="Key in" Height="16px"></asp:Label></td>
                                                                        <td >
                                                                            <asp:Label ID="Label12" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                                                                Text="TO User"  Height="16px"></asp:Label></td>
                                                                        <td>
                                                                            <asp:Label ID="Label13" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                                                                Text="TH User"  Height="16px"></asp:Label></td>
                                                                         <td>
                                                                            <asp:Label ID="Label14" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                                                                Text="TM User" Height="16px"></asp:Label></td>
                                                                        <td>
                                                                            <asp:Label ID="Label15" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                                                                Text="TE User" Height="16px"></asp:Label></td>
                                                                        <td >
                                                                            <asp:Label ID="Label16" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                                                                Text="Int Judg"  Height="16px"></asp:Label></td>
                                                                        <td>
                                                                            <asp:Label ID="Label20" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                                                                Text="Kes Judg"  Height="16px"></asp:Label></td>
                                                                         <td>
                                                                            <asp:Label ID="Label21" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                                                                Text="Credit" Height="16px"></asp:Label></td>
                                                                        <td>
                                                                            <asp:Label ID="Label22" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                                                                Text="Result" Height="16px"></asp:Label></td>
                                                                        <td >
                                                                            <asp:Label ID="Label23" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                                                                Text="TCL"  Height="16px"></asp:Label></td>
                                                                        <td>
                                                                            <asp:Label ID="Label24" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                                                                Text="Tel type"  Height="16px"></asp:Label></td>
                                                                         <td>
                                                                            <asp:Label ID="Label25" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                                                                Text="Sign" Height="16px"></asp:Label></td>
                                                                        <td>
                                                                            <asp:Label ID="Label26" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                                                                Text="Name" Height="16px"></asp:Label></td>
                                                                        <td >
                                                                            <asp:Label ID="Label29" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                                                                Text="CL"  Height="16px"></asp:Label></td>
                                                               

                                                                    </tr>

                                                                   
                                                                </table>--%>
                                            <asp:GridView ID="gvListData" runat="server" CssClass="Grid" EmptyDataText="No records found" OnRowDataBound="GV_LIST_DATA_ROWDATABOUND" AutoGenerateColumns="False" Width="1900"
                                                EnableModelValidation="True" ForeColor="#333333" ShowHeaderWhenEmpty="True">
                                                <AlternatingRowStyle BackColor="White" />

                                                <Columns>
                                                    <asp:TemplateField HeaderText="No." ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <%# Container.DataItemIndex + 1 %>
                                                        </ItemTemplate>

                                                        <HeaderStyle HorizontalAlign="Center"></HeaderStyle>

                                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                                    </asp:TemplateField>
                                                    <asp:BoundField DataField="APP_DATE" HeaderText="App date">
                                                        <HeaderStyle HorizontalAlign="Center" Width="80"></HeaderStyle>
                                                        <ItemStyle Width="80px" HorizontalAlign="Center"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="TYPE" HeaderText="Type">
                                                        <HeaderStyle HorizontalAlign="Center" Width="20"></HeaderStyle>
                                                        <ItemStyle Width="20px" HorizontalAlign="Center"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="APPROVE_DATE" HeaderText="Apv date">
                                                        <HeaderStyle HorizontalAlign="Center" Width="80"></HeaderStyle>
                                                        <ItemStyle Width="80px" HorizontalAlign="Center"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="CONTRACT" HeaderText="Contract">
                                                        <HeaderStyle HorizontalAlign="Center" Width="150"></HeaderStyle>
                                                        <ItemStyle Width="150px" HorizontalAlign="Center"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="VENDOR" HeaderText="Vendor">
                                                        <HeaderStyle HorizontalAlign="Center" Width="120"></HeaderStyle>
                                                        <ItemStyle Width="120px" HorizontalAlign="Center"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="LOAN_AMT" HeaderText="Loan amt">
                                                        <HeaderStyle HorizontalAlign="Center" Width="100"></HeaderStyle>
                                                        <ItemStyle Width="100px" HorizontalAlign="right"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="DOWN" HeaderText="Down">
                                                        <HeaderStyle HorizontalAlign="Center" Width="100"></HeaderStyle>
                                                        <ItemStyle Width="100px" HorizontalAlign="right"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="CONT_AMT" HeaderText="Count Amt">
                                                        <HeaderStyle HorizontalAlign="Center" Width="100"></HeaderStyle>
                                                        <ItemStyle Width="100px" HorizontalAlign="right"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="KEY_IN" HeaderText="Key in">
                                                        <HeaderStyle HorizontalAlign="Center" Width="120"></HeaderStyle>
                                                        <ItemStyle Width="120px" HorizontalAlign="left"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="TO_USER" HeaderText="TO User">
                                                        <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                        <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="TH_USER" HeaderText="TH User">
                                                        <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                        <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="TM_USER" HeaderText="TM User">
                                                        <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                        <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="TE_USER" HeaderText="TE User">
                                                        <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                        <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="INT_JUDG" HeaderText="Int judg">
                                                        <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                        <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="KES_JUDG" HeaderText="Kes judg">
                                                        <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                        <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="CREDIT" HeaderText="Credit">
                                                        <HeaderStyle HorizontalAlign="Center" Width="120"></HeaderStyle>
                                                        <ItemStyle Width="120px" HorizontalAlign="left"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="RESULT" HeaderText="Result">
                                                        <HeaderStyle HorizontalAlign="Center" Width="40"></HeaderStyle>
                                                        <ItemStyle Width="40px" HorizontalAlign="Center"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="TCL" HeaderText="TCL">
                                                        <HeaderStyle HorizontalAlign="Center" Width="100"></HeaderStyle>
                                                        <ItemStyle Width="100px" HorizontalAlign="right"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="TEL_TYPE" HeaderText="Tel type">
                                                        <HeaderStyle HorizontalAlign="Center" Width="100"></HeaderStyle>
                                                        <ItemStyle Width="100px" HorizontalAlign="Center"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="SIGN" HeaderText="Sign">
                                                        <HeaderStyle HorizontalAlign="Center" Width="30"></HeaderStyle>
                                                        <ItemStyle Width="30px" HorizontalAlign="Center"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="NAME" HeaderText="Name">
                                                        <HeaderStyle HorizontalAlign="Center"></HeaderStyle>
                                                        <ItemStyle HorizontalAlign="left"></ItemStyle>
                                                    </asp:BoundField>
                                                    <asp:BoundField DataField="CLBRN" HeaderText="CL Brn">
                                                        <HeaderStyle HorizontalAlign="Center" Width="60"></HeaderStyle>
                                                        <ItemStyle Width="60px" HorizontalAlign="Center"></ItemStyle>
                                                    </asp:BoundField>

                                                </Columns>
                                                <EmptyDataRowStyle BackColor="#A8A8A8" ForeColor="#FFFFFF" Font-Bold="true" HorizontalAlign="center" />
                                                <FooterStyle BackColor="#990000" ForeColor="White" />
                                                <HeaderStyle BackColor="#83B2D1" ForeColor="#000000" />
                                                <PagerStyle BackColor="#CAFFE3" ForeColor="#333333" HorizontalAlign="Center" />

                                                <SelectedRowStyle BackColor="#CAFFE3" />


                                                <SortedDescendingCellStyle BackColor="#FCF6C0" />

                                            </asp:GridView>
                                        </div>
                                    </td>
                                </tr>

                            </table>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxRoundPanel>
            </td>
        </tr>
    </table>
    <dx1:ASPxLoadingPanel ID="LoadingPanel" runat="server"
        ClientInstanceName="LoadingPanel" Height="170px" Width="320px">
    </dx1:ASPxLoadingPanel>
    <dx:ASPxPopupControl ID="POPUP_ALERT" ClientInstanceName="POPUP_ALERT"
        ShowPageScrollbarWhenModal="true" runat="server" PopupHorizontalAlign="WindowCenter"
        PopupVerticalAlign="Middle" HeaderText=""
        AllowDragging="True" Modal="True" Width="300px" CssFilePath="~/App_Themes/BlackGlass/{0}/styles.css"
        CssPostfix="BlackGlass" SpriteCssFilePath="~/App_Themes/BlackGlass/{0}/sprite.css" CloseAction="CloseButton">
        <LoadingPanelImage Url="~/App_Themes/BlackGlass/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentStyle HorizontalAlign="center" VerticalAlign="Top">
        </ContentStyle>
        <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="15px" PaddingRight="6px" PaddingTop="3px" />
            <Paddings PaddingLeft="15px" PaddingTop="3px" PaddingRight="6px" PaddingBottom="6px"></Paddings>
        </HeaderStyle>
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopupControlContentControl10" runat="server" SupportsDisabledAttribute="True">
                <table width="100%" align="center">
                    <tr>
                        <td align="center">
                            <asp:Image ID="Image6" runat="server" ImageUrl="~/Images/icon/question.png" />

                        </td>
                    </tr>
                    <tr>
                        <td align="center">

                            <dx:ASPxLabel ID="lblMsgAlertApp" runat="server" Font-Names="Tahoma" Font-Size="Small" Style="color: #800000">
                            </dx:ASPxLabel>
                        </td>
                    </tr>
                </table>


                <br />
                <table width="100%" align="center">
                    <tr>
                        <td align="center" width="100%">
                            <dx:ASPxButton ID="ASPxButton4" runat="server" Text="OK" Width="100px" OnClick="CLICK_ALERT">
                                <ClientSideEvents Click="function(s, e) { POPUP_ALERT.Hide(); }" />

                            </dx:ASPxButton>
                        </td>

                    </tr>

                </table>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="POPUP_ALERT_CHECK" ClientInstanceName="POPUP_ALERT_CHECK"
        ShowPageScrollbarWhenModal="true" runat="server" PopupHorizontalAlign="WindowCenter"
        PopupVerticalAlign="Middle" HeaderText=""
        AllowDragging="True" Modal="True" Width="300px" CssFilePath="~/App_Themes/BlackGlass/{0}/styles.css"
        CssPostfix="BlackGlass" SpriteCssFilePath="~/App_Themes/BlackGlass/{0}/sprite.css" CloseAction="CloseButton">
        <LoadingPanelImage Url="~/App_Themes/BlackGlass/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentStyle HorizontalAlign="center" VerticalAlign="Top">
        </ContentStyle>
        <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="15px" PaddingRight="6px" PaddingTop="3px" />
            <Paddings PaddingLeft="15px" PaddingTop="3px" PaddingRight="6px" PaddingBottom="6px"></Paddings>
        </HeaderStyle>
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopupControlContentControl1" runat="server" SupportsDisabledAttribute="True">
                <table width="100%" align="center">
                    <tr>
                        <td align="center">
                            <asp:Image ID="Image1" runat="server" ImageUrl="~/Images/icon/alert.png" />

                        </td>
                    </tr>
                    <tr>
                        <td align="center">

                            <dx:ASPxLabel ID="lblMsgAlert" runat="server" Font-Names="Tahoma" Font-Size="Small" Style="color: #800000">
                            </dx:ASPxLabel>
                        </td>
                    </tr>
                </table>


                <br />
                <table width="100%" align="center">
                    <tr>
                        <td align="center" width="50%">
                            <dx:ASPxButton ID="popupAlerCheck" runat="server" Text="OK" Width="100px" OnClick="CLICK_CHECK_DATE">

                                <ClientSideEvents Click="function(s, e) { POPUP_ALERT_CHECK.Hide(); }"></ClientSideEvents>
                            </dx:ASPxButton>
                        </td>

                    </tr>

                </table>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="PopupSearchAlert" ClientInstanceName="PopupSearchAlert"
        ShowPageScrollbarWhenModal="true" runat="server" PopupHorizontalAlign="WindowCenter"
        PopupVerticalAlign="Middle" HeaderText="คำแนะนำ"
        AllowDragging="True" Modal="True" Width="300px" CssFilePath="~/App_Themes/BlackGlass/{0}/styles.css"
        CssPostfix="BlackGlass" SpriteCssFilePath="~/App_Themes/BlackGlass/{0}/sprite.css" CloseAction="CloseButton">
        <LoadingPanelImage Url="~/App_Themes/BlackGlass/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentStyle HorizontalAlign="Left" VerticalAlign="Top">
        </ContentStyle>
        <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="15px" PaddingRight="6px" PaddingTop="3px" />
            <Paddings PaddingLeft="15px" PaddingTop="3px" PaddingRight="6px" PaddingBottom="6px"></Paddings>
        </HeaderStyle>
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopupControlContentControl7" runat="server" SupportsDisabledAttribute="True">
                <table width="100%" align="center">
                    <tr>
                        <td align="center">
                            <asp:Image ID="Image4" runat="server" ImageUrl="~/Images/icon/alert.png" />
                        </td>
                    </tr>
                </table>
                <br />
                <table>
                    <tr>
                        <td>หากไม่ระบุตัวเลขของร้านค้าเลย อาจทำให้การค้นหาใช้เวลานาน เพื่อเป็นการหลีกเลี่ยงกรุณากรอกข้อมูลตัวเลขตั้งแต่ 3 ตัวขึ้นไป
                        </td>
                    </tr>
                </table>
                <br />
                <table width="100%" align="center">
                    <tr>
                        <td align="right" width="50%">
                            <dx:ASPxButton ID="okSearch" runat="server" Text="OK" Width="100px" OnClick="BTN_CONFIRM_SEARCH_CLICK">
                                <ClientSideEvents Click="function(s, e) { PopupSearchAlert.Hide(); }" />

                            </dx:ASPxButton>
                        </td>
                        <td align="left" width="50%">
                            <dx:ASPxButton ID="popUpCancel" runat="server" value="Cancel" Text="Cancel" Width="100px"
                                OnClick="BTN_CONFIRM_SEARCH_CANCEL_CLICK">
                                <ClientSideEvents Click="function(s, e) { PopupSearchAlert.Hide();LoadingPanel.Show();}" />

                            </dx:ASPxButton>
                        </td>
                    </tr>

                </table>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="POPUP_MSG_ERROR" ClientInstanceName="POPUP_MSG_ERROR" ShowPageScrollbarWhenModal="true"
        HeaderText="" runat="server" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="TopSides"
        CloseAction="CloseButton" AllowDragging="True" AutoUpdatePosition="True" Modal="True"
        Width="300px" CssFilePath="~/App_Themes/BlackGlass/{0}/styles.css" CssPostfix="BlackGlass"
        SpriteCssFilePath="~/App_Themes/BlackGlass/{0}/sprite.css" RenderMode="Lightweight">
        <LoadingPanelImage Url="~/App_Themes/BlackGlass/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentStyle HorizontalAlign="Left" VerticalAlign="Top">
        </ContentStyle>
        <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="15px" PaddingRight="6px" PaddingTop="3px" />
            <Paddings PaddingLeft="15px" PaddingTop="3px" PaddingRight="6px" PaddingBottom="6px"></Paddings>
        </HeaderStyle>
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopupControlContentControl5" runat="server" SupportsDisabledAttribute="True">
                <table width="100%" align="center">
                    <tr>
                        <td align="center">
                            <asp:Image ID="Image2" runat="server" ImageUrl="~/Images/icon/alertRed.png" />
                        </td>
                    </tr>
                    <tr>
                        <td align="center">
                            <dx:ASPxLabel ID="lblMsg" runat="server" Font-Names="Tahoma" Font-Size="Small" Style="color: #800000">
                            </dx:ASPxLabel>
                        </td>
                    </tr>
                </table>

                <table width="100%" align="center">
                    <tr>
                        <td align="center" width="50%">
                            <br />
                            <dx:ASPxButton ID="btnOK" runat="server" Text="OK" Width="100px">
                                <ClientSideEvents Click="function(s, e) { POPUP_MSG_ERROR.Hide(); }" />

                            </dx:ASPxButton>
                        </td>
                    </tr>
                </table>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
    <dx:ASPxPopupControl ID="POPUP_SELECT_VENDOR" ClientInstanceName="Popup_SelectVendor"
        ShowPageScrollbarWhenModal="true" runat="server" PopupHorizontalAlign="WindowCenter"
        PopupVerticalAlign="TopSides" HeaderText="Vendor Code" CloseAction="CloseButton"
        AllowDragging="True" AutoUpdatePosition="True" Modal="True" Width="900px" Height="500px"
        CssFilePath="~/App_Themes/BlackGlass/{0}/styles.css" CssPostfix="BlackGlass"
        SpriteCssFilePath="~/App_Themes/BlackGlass/{0}/sprite.css">
        <LoadingPanelImage Url="~/App_Themes/BlackGlass/Web/Loading.gif">
        </LoadingPanelImage>
        <ContentStyle HorizontalAlign="Left" VerticalAlign="Top">
        </ContentStyle>
        <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="15px" PaddingRight="6px" PaddingTop="3px" />
        </HeaderStyle>
        <ContentCollection>
            <dx:PopupControlContentControl ID="PopupControlContentControl3" runat="server" SupportsDisabledAttribute="True">
                <table width="100%">
                    <tr>
                        <td style="text-align: left; font-family: Tahoma; font-size: small; width: 90px; height: 24px;">
                            <asp:Label ID="Label5" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                Text="Search By" Width="70px"></asp:Label>
                        </td>
                        <td style="text-align: left; font-family: Tahoma; font-size: small; width: 5px; height: 24px;">
                            <asp:Label ID="Label11" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700; text-align: center;"
                                Width="5px" Height="16px">:</asp:Label>
                        </td>
                        <td style="text-align: left; font-family: Tahoma; font-size: small; width: 15px; width: 170px; height: 24px;">
                            <asp:DropDownList ID="ddl_popup_SearchBy" runat="server" Width="150px" Height="24">
                                <asp:ListItem Value="CV" Selected="True">Code</asp:ListItem>

                                <asp:ListItem Value="DV">Description</asp:ListItem>
                            </asp:DropDownList>
                            &nbsp;&nbsp;
                        </td>
                        <td style="text-align: left; font-family: Tahoma; font-size: small; width: 100px; height: 24px;">
                            <asp:Label ID="lbl_SelectProductType" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700;"
                                Text="Text Search" Width="100px"></asp:Label>
                        </td>
                        <td style="text-align: left; font-family: Tahoma; font-size: small; width: 5px; height: 24px;">
                            <asp:Label ID="Label12" runat="server" Style="font-family: Tahoma; font-size: small; font-weight: 700; text-align: center;"
                                Width="5px" Height="16px">:</asp:Label>
                        </td>
                        <td style="text-align: left; font-family: Tahoma; font-size: small; width: 190px; height: 24px;">
                            <asp:TextBox ID="txt_Detail" runat="server" Width="160px" Height="18"></asp:TextBox>
                        </td>
                        <td style="text-align: left; font-family: Tahoma; font-size: small; width: 200px; height: 24px;"
                            colspan="2">
                            <asp:Button ID="btn_popup_search" runat="server" Text="Search" Width="80px" Height="24px" OnClick="CLICK_SEARCH_VENDOR"
                                CssClass="cursorPointer" />&nbsp;&nbsp;
                                                    <asp:Button ID="Button5" runat="server" Text="Clear" Width="80px" Height="24px" CssClass="cursorPointer" OnClick="CLEAR_POPUP_VENDOR" />
                        </td>
                    </tr>
                </table>

                <br />
                <div style="width: 100%; height: 450px; overflow: scroll">


                    <asp:GridView ID="psVendor" runat="server" AutoGenerateColumns="False" BackColor="White"
                        PageSize="15" BorderColor="#DEDFDE" BorderStyle="Solid" BorderWidth="1px" CellPadding="4"
                        EnableModelValidation="True" ForeColor="Black" GridLines="Vertical" Width="99%"
                        AllowPaging="True" EmptyDataText="No records found" OnPageIndexChanging="PS_VENDOR_SELECTED_PAGEINDEX_CHANGE"
                        OnSelectedIndexChanging="PS_VENDOR_SELECTED_INDEX_CHANGE">
                        <Columns>

                            <asp:BoundField DataField="P10VEN" HeaderText="Code" ReadOnly="True" SortExpression="P10VEN" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                <HeaderStyle HorizontalAlign="Center"></HeaderStyle>

                                <ItemStyle Width="90px" />
                            </asp:BoundField>

                            <asp:BoundField DataField="P10NAM" HeaderText="Description" ReadOnly="True" SortExpression="P10NAM" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left">
                                <HeaderStyle HorizontalAlign="Center"></HeaderStyle>

                                <ItemStyle Width="300px" />
                            </asp:BoundField>
                            <asp:BoundField></asp:BoundField>
                            <asp:BoundField DataField="T71DES" Visible="false"></asp:BoundField>
                            <asp:BoundField DataField="P10CPD" Visible="false"></asp:BoundField>
                            <asp:BoundField DataField="P10PTY" Visible="false"></asp:BoundField>


                            <asp:ButtonField CommandName="Select" HeaderText="Select" Text="Select" ButtonType="Image" ImageUrl="~\Images\icon\click_select.png" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                <HeaderStyle HorizontalAlign="Center"></HeaderStyle>

                                <ItemStyle Width="70px" HorizontalAlign="Center" />
                            </asp:ButtonField>

                        </Columns>
                        <EmptyDataRowStyle BackColor="#D4668D" ForeColor="#FFFFFF" Font-Bold="true" HorizontalAlign="center" />
                        <AlternatingRowStyle BackColor="White" />
                        <FooterStyle BackColor="#CCCC99" />
                        <HeaderStyle BackColor="#87CEFA" Font-Bold="True" ForeColor="Black" />
                        <PagerSettings FirstPageText="First" LastPageText="Last" Mode="NumericFirstLast"
                            PageButtonCount="4" />
                        <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
                        <RowStyle BackColor="#F7F7DE" />
                    </asp:GridView>
                </div>
            </dx:PopupControlContentControl>
        </ContentCollection>
    </dx:ASPxPopupControl>
</asp:Content>
