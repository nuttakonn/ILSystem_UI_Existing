<%@ Page Title="" Language="C#" MasterPageFile="~/ManageData/MasterSite/ChgManage_BlankSite.Master" AutoEventWireup="true" CodeBehind="IL_CalculatorEIR.aspx.cs" Inherits="ManageData_WorkProcess_ILNormal_IL_CalculatorEIR" %>
<%@ Register Assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxLoadingPanel" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxCallbackPanel" TagPrefix="dx" %>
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

<asp:Content ID="Content1" ContentPlaceHolderID="phContents" runat="Server">
<style type="text/css">
    input
    {
        text-align: right;
        margin-left:0px!important;
    }
    </style>
    <script src="../../../Js/shortcut.js"></script>
    <script src="../../../Js/ProtectJs.js"></script>
    <script type="text/javascript">
        function ShowDocType() {
            pop_DocScr.Show();
        }
        function HideDocType() {
            pop_DocScr.Hide();
        }
        function HidePopup() {
            pop_Vendor.Hide();
        }

        function hide_Password() {

        }


        function disableSelect(el) {

            if (el.addEventListener) {
                el.addEventListener("mousedown", disabler, "false");
            } else {
                el.attachEvent("onselectstart", disabler);
            }
        }

        function enableSelect(el) {
            if (el.addEventListener) {
                el.removeEventListener("mousedown", disabler, "false");
            } else {
                el.detachEvent("onselectstart", disabler);
            }
        }

        function disabler(e) {
            if (e.preventDefault) { e.preventDefault(); }
            return false;
        }


        function OnSumbitAll(s, e) {
            var groupsToValidate = ["v_card", "v_cal_prod", "v_SaveCr"];
            var success = true;
            for (var i = 0; i < groupsToValidate.length; i++)
                success = ASPxClientEdit.ValidateGroup(groupsToValidate[i]) && success;
            e.processOnServer &= success;
        }
    </script>    
    <table style="width: 100%">
        <tr>
            <td>
                <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" CssFilePath="~/App_Themes/Aqua/{0}/styles.css"
                    CssPostfix="Aqua" GroupBoxCaptionOffsetY="-28px" SpriteCssFilePath="~/App_Themes/Aqua/{0}/sprite.css"
                    Width="100%" Height="136px">
                    <ContentPaddings Padding="5px" />
                    <ContentPaddings Padding="5px"></ContentPaddings>
                    <HeaderTemplate>
                        <span style="font-size:16px;font-weight:bold;">Convert from Flat Rate To Effective Interest Rate</span>
                    </HeaderTemplate>
                    <PanelCollection>
                        <dx:PanelContent ID="PanelContent1" runat="server" SupportsDisabledAttribute="True">
                            <table style="border: thin dotted #CCCCCC; width: 100%">
                                <tr>
                                    <td style="width:20%">
                                        &nbsp;</td>
                                         <td style="text-align: center;" colspan="3">
                                             <asp:Label ID="LblMsgErr" runat="server" 
                                                 style="font-weight: 700; font-size: large; color: #FF0000; text-align: center;"></asp:Label>
                                    </td>
                                  <td style="width:20%">
                                        &nbsp;</td>
                                </tr>
                                <tr>
                                    <td style="text-align:center;">
                                        &nbsp;</td>
                                    <td style="text-align:center;width:12%">
                                        &nbsp;</td>
                                    <td style="text-align:left;width:12%">
                                        <asp:Label ID="Label1" runat="server" 
                                            style="font-weight: 700; font-size: large;" 
                                            Text="Flat Rate Per Month"></asp:Label>
                                        &nbsp;</td>
                                    <td style="text-align: left;width:12%;">
                                        <asp:Label ID="Label3" runat="server" Text=" EIR Per Year" 
                                            style="font-size: large; color: #0000FF; font-weight: 700;"></asp:Label>
                                    </td>
                                    <td>
                                        &nbsp;</td>
                                </tr>
                                <tr>
                                   <td style="text-align:center; height: 28px;">
                                        &nbsp;</td>
                                    <td style="text-align:center; ">
                                        <b>
                                        <asp:Label ID="Label11" runat="server"  
                                            Text="Contract date"></asp:Label>
                                        </b>
                                    </td>
                                   <td style="text-align:left; ">
                                        <asp:TextBox ID="txt_contract_date" runat="server" Width="120px" 
                                            BackColor="#FFFFC4"></asp:TextBox>
                                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Enabled="True" 
                                            Format="dd/MM/eeee" PopupButtonID="ImageButton1" 
                                            TargetControlID="txt_contract_date">
                                        </cc1:CalendarExtender>
                                    </td>
                                    <td style="text-align:left; ">
                                        &nbsp;</td>
                                    <td style="text-align:left; height: 28px;">
                                        &nbsp;</td>
                                </tr>
                                <tr>
                                    <td style="text-align:center; height: 28px;">
                                    </td>
                                    <td style="text-align:center; ">
                                        <b>
                                        <asp:Label ID="Label4" runat="server" Text="INT "></asp:Label>
                                        </b>
                                    </td>
                                    <td style="text-align:left; ">
                                        <dx:ASPxTextBox ID="txt_int" runat="server" Height="24px" Width="120px" 
                                            BackColor="#FFFFC4">
                                            <MaskSettings AllowMouseWheel="False" 
                                                Mask="&lt;0..9999999g&gt;.&lt;00..99&gt;" />
                                            <ValidationSettings ErrorText="" ValidationGroup="v_cal_prod">
                                                <RequiredField ErrorText="" IsRequired="True" />
                                            </ValidationSettings>
                                        </dx:ASPxTextBox>
                                    </td>
                                    <td style="text-align:left; ">
                                        <dx:ASPxTextBox ID="txt_int_eir" runat="server" Enabled="False" 
                                            Font-Bold="True" Font-Size="12px" ForeColor="Blue" Height="24px" Width="120px">
                                            <MaskSettings AllowMouseWheel="False" 
                                                Mask="&lt;0..9999999g&gt;.&lt;00..99&gt;" />
                                            <ValidationSettings ErrorText="" ValidationGroup="v_cal_prod">
                                                <RequiredField ErrorText="" IsRequired="True" />
                                            </ValidationSettings>
                                        </dx:ASPxTextBox>
                                    </td>
                                    <td style="text-align:left; height: 28px;">
                                    </td>
                                </tr>
                                <tr>
                                  <td style="text-align:center;">
                                        &nbsp;</td>
                                    <td style="text-align:center;">
                                        <b>
                                        <asp:Label ID="Label5" runat="server"  Text="CRU "></asp:Label>
                                        </b>
                                    </td>
                                <td style="text-align:left;">
                                        <dx:ASPxTextBox ID="txt_cru" runat="server" Height="24px" Width="120px" 
                                            BackColor="#FFFFC4">
                                            <MaskSettings AllowMouseWheel="False" 
                                                Mask="&lt;0..9999999g&gt;.&lt;00..99&gt;" />
                                            <ValidationSettings ErrorText="" ValidationGroup="v_cal_prod">
                                                <RequiredField ErrorText="" IsRequired="True" />
                                            </ValidationSettings>
                                        </dx:ASPxTextBox>
                                    </td>
                                     <td style="text-align:left">
                                        <dx:ASPxTextBox ID="txt_cru_eir" runat="server" Height="24px" Width="120px" 
                                             Enabled="False" Font-Bold="True" Font-Size="12px" ForeColor="Blue">
                                            <MaskSettings AllowMouseWheel="False" 
                                                Mask="&lt;0..9999999g&gt;.&lt;00..99&gt;" />
                                            <ValidationSettings ErrorText="" ValidationGroup="v_cal_prod">
                                                <RequiredField ErrorText="" IsRequired="True" />
                                            </ValidationSettings>
                                        </dx:ASPxTextBox>
                                    </td>
                                    <td style="text-align:left">
                                        &nbsp;</td>
                                </tr>
                                <tr>
                               <td style="text-align:center;">
                                        &nbsp;</td>
                                    <td style="text-align:center;">
                                        <b>
                                        <asp:Label ID="Label6" runat="server" Text="TOT "></asp:Label>
                                        </b>
                                    </td>
                                  <td style="text-align:left;">
                                        <dx:ASPxTextBox ID="txt_tot" runat="server" Enabled="False" Height="24px" 
                                            Width="120px" Font-Bold="True">
                                            <MaskSettings AllowMouseWheel="False" 
                                                Mask="&lt;0..9999999g&gt;.&lt;00..99&gt;" />
                                            <ValidationSettings ErrorText="" ValidationGroup="v_cal_prod">
                                                <RequiredField ErrorText="" IsRequired="True" />
                                            </ValidationSettings>
                                        </dx:ASPxTextBox>
                                    </td>
                                   <td style="text-align:left">
                                        <dx:ASPxTextBox ID="txt_tot_eir" runat="server" Height="24px" Width="120px" 
                                            Enabled="False" Font-Bold="True" Font-Size="12px" ForeColor="Blue">
                                            <MaskSettings AllowMouseWheel="False" 
                                                Mask="&lt;0..9999999g&gt;.&lt;00..99&gt;" />
                                            <ValidationSettings ErrorText="" ValidationGroup="v_cal_prod">
                                                <RequiredField ErrorText="" IsRequired="True" />
                                            </ValidationSettings>
                                        </dx:ASPxTextBox>
                                    </td>
                                    <td style="text-align:left">
                                        &nbsp;</td>
                                </tr>
                                <tr>
                                   <td style="text-align:center;">
                                        &nbsp;</td>
                                    <td style="text-align:center;">
                                        <b>
                                        <asp:Label ID="Label7" runat="server"  Text="Principal "></asp:Label>
                                        </b>
                                    </td>
                                  <td style="text-align:left;">
                                        <dx:ASPxTextBox ID="txt_principal" runat="server" Height="24px" Width="120px" 
                                            BackColor="#FFFFC4">
                                            <MaskSettings AllowMouseWheel="False" 
                                                Mask="&lt;0..9999999g&gt;.&lt;00..99&gt;" />
                                            <ValidationSettings ErrorText="" ValidationGroup="v_cal_prod">
                                                <RequiredField ErrorText="" IsRequired="True" />
                                            </ValidationSettings>
                                        </dx:ASPxTextBox>
                                    </td>
                                    <td style="text-align: right">
                                        &nbsp;</td>
                                    <td style="text-align:left;">
                                        &nbsp;</td>
                                </tr>
                                <tr>
                                   <td style="text-align:center;">
                                        &nbsp;</td>
                                    <td style="text-align:center;">
                                        <b>
                                        <asp:Label ID="Label8" runat="server" Text="Term "></asp:Label>
                                        </b>
                                    </td>
                                 <td style="text-align:left;">
                                        <dx:ASPxTextBox ID="txt_term" runat="server" Height="24px" Width="120px" 
                                            BackColor="#FFFFC4">
                                            <MaskSettings AllowMouseWheel="False" 
                                                Mask="&lt;0..9999999g&gt;" />
                                            <ValidationSettings ErrorText="" ValidationGroup="v_cal_prod">
                                                <RequiredField ErrorText="" IsRequired="True" />
                                            </ValidationSettings>
                                        </dx:ASPxTextBox>
                                    </td>
                                    <td style="text-align: right">
                                        &nbsp;</td>
                                    <td>
                                        &nbsp;</td>
                                </tr>
                                <tr>
                                   <td style="text-align:center;">
                                        &nbsp;</td>
                                    <td style="text-align:center;">
                                        <b>
                                        <asp:Label ID="Label9" runat="server" Text="Installment &gt;&gt; "></asp:Label>
                                        </b>
                                    </td>
                                  <td style="text-align:left;">
                                        <dx:ASPxTextBox ID="txt_intallment" runat="server" Height="24px" Width="120px" 
                                            Enabled="False" Font-Bold="True" Visible="False">
                                            <MaskSettings AllowMouseWheel="False" 
                                                Mask="&lt;0..9999999g&gt;.&lt;00..99&gt;" />
                                            <ValidationSettings ErrorText="" ValidationGroup="v_cal_prod">
                                                <RequiredField ErrorText="" IsRequired="True" />
                                            </ValidationSettings>
                                        </dx:ASPxTextBox>
                                    </td>
                                    <td style="text-align: left;">
                                        <b>
                                        <dx:ASPxTextBox ID="txt_intallment_eir" runat="server" Enabled="False" 
                                            Font-Bold="True" Height="24px" Width="120px" Font-Size="12px" 
                                            ForeColor="Blue">
                                            <MaskSettings AllowMouseWheel="False" 
                                                Mask="&lt;0..9999999g&gt;.&lt;00..99&gt;" />
                                            <ValidationSettings ErrorText="" ValidationGroup="v_cal_prod">
                                                <RequiredField ErrorText="" IsRequired="True" />
                                            </ValidationSettings>
                                        </dx:ASPxTextBox>
                                        </b></td>
                                    <td style="text-align: left;">
                                        &nbsp;</td>
                                </tr>
                                <tr>
                                    <td style="text-align:center;">
                                        &nbsp;</td>
                                    <td style="text-align:center;">
                                        <asp:Label ID="Label10" runat="server" Text="Duty Stamp" 
                                            style="font-weight: 700"></asp:Label>
                                    </td>
                                    <td style="text-align:left;">
                                          <b style="text-align: left;">
                                          <dx:ASPxTextBox ID="txtdutystamp" runat="server" Enabled="False" 
                                              Font-Bold="True" Font-Size="12px" ForeColor="Blue" Height="24px" 
                                              ToolTip="Duty Stamp" Width="120px">
                                              <MaskSettings AllowMouseWheel="False" 
                                                  Mask="&lt;0..9999999g&gt;.&lt;00..99&gt;" />
                                              <ValidationSettings ErrorText="" ValidationGroup="v_cal_prod">
                                                  <RequiredField ErrorText="" IsRequired="True" />
                                              </ValidationSettings>
                                          </dx:ASPxTextBox>
                                          </b>
                                    </td>
                                    <td style="text-align: left;">
                                        &nbsp;</td>
                                    <td style="text-align: left;">
                                        &nbsp;</td>
                                </tr>
                                <tr>
                                    <td style="text-align:center;">
                                        &nbsp;</td>
                                    <td style="text-align:center;">
                                        &nbsp;</td>
                                    <td style="text-align:left;">
                                        <dx:ASPxButton ID="btnConvert" runat="server" 
                                            CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css" 
                                            CssPostfix="Office2003Blue" Height="18px" OnClick="btnConvert_Click" 
                                            SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css" TabIndex="3" 
                                            Text="Convert" Width="100px">
                                            <ClientSideEvents Click="function(s, e) { PopupConfirmSave.Hide();LoadingPanel.Show(); }" />
                                        </dx:ASPxButton>
                                    </td>
                                    <td style="text-align: left;">
                                        <dx:ASPxButton ID="btnClear" runat="server" 
                                            CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css" 
                                            CssPostfix="Office2003Blue" Height="18px" OnClick="btnClear_Click" 
                                            SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css" TabIndex="4" 
                                            Text="Clear" Width="100px">
                                            <ClientSideEvents Click="function(s, e) { PopupConfirmSave.Hide();LoadingPanel.Show(); }" />
                                        </dx:ASPxButton>
                                    </td>
                                    <td style="text-align: left;">
                                        &nbsp;</td>
                                </tr>
                            </table>
                            <table style="width:100%;border:thin dotted #CCCCCC">
                            <tr>
                          <td style="width:10%"></td>
                                    <td></td>
                                              <td style="width:10%"></td>
                            </tr>
                            <tr>
                            <td colspan="3" width="100%" style="text-align:center;">
                                <asp:GridView ID="dgvInstallment" runat="server" AllowPaging="True"  ShowHeaderWhenEmpty="true"  
                                    AutoGenerateColumns="False"  GridLines="Vertical" BackColor="White" BorderColor="#DEDFDE" BorderWidth="1px"
                                     BorderStyle="Solid" CellPadding="4" 
                                    ForeColor="Black" OnPageIndexChanging="dgvInstallment_PageIndexChanging" 
                                    PageSize="12" Width="99%">
                                    <AlternatingRowStyle BackColor="White" />
                                    <Columns>
                                        <asp:BoundField DataField="Term" HeaderText="Term">
                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Duedate" HeaderText="Due.date">
                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Date_From" HeaderText="Date From">
                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Date_To" HeaderText="Date To" >
                                          <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Day" HeaderText="Day">
                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="BF_Princ" HeaderText="BF.Principal">
                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Minimum" HeaderText="Minimum" >
                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Cr_Usage" HeaderText="Cr.Usage">
                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Interest" HeaderText="Interest">
                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Princ" HeaderText="Principal">
                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
                                        </asp:BoundField>
                                        <asp:BoundField DataField="Princ_Bal" HeaderText="Principal Balance">
                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"></HeaderStyle>
                                            <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle"></ItemStyle>
                                        </asp:BoundField>
                                    </Columns>
                                    <EditRowStyle BackColor="#2461BF" />
                                    <EmptyDataRowStyle HorizontalAlign="Center" />
                                    <FooterStyle BackColor="LightSkyBlue" Font-Bold="True" ForeColor="White"></FooterStyle>
                                    <HeaderStyle BackColor="LightSkyBlue" Font-Bold="True" ForeColor="Black"></HeaderStyle>
                                    <PagerSettings FirstPageText="First" LastPageText="Last" />
                                    <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                      <RowStyle BackColor="#F7F7DE"></RowStyle>
                                    <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                    <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                    <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                    <SortedDescendingHeaderStyle BackColor="#4870BE" />
                                </asp:GridView>
                                </td>
                            </tr>
                            </table>                             
                            <br />
                            <dx:ASPxCallbackPanel ID="ASPxCallback1" runat="server" ClientInstanceName="Callback">
                                <ClientSideEvents EndCallback="function(s, e) { LoadingPanel.Hide(); }" />
                                <ClientSideEvents EndCallback="function(s, e) { LoadingPanel.Hide(); }"></ClientSideEvents>
                                <PanelCollection>
                                    <dx:PanelContent ID="PanelContent2" runat="server" SupportsDisabledAttribute="True">
                                    </dx:PanelContent>
                                </PanelCollection>
                            </dx:ASPxCallbackPanel>
                            <dx:ASPxLoadingPanel ID="ASPxLoadingPanel1" ClientInstanceName="LoadingPanel" runat="server"
                                Width="250px" Height="150px" CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua"
                                SpriteCssFilePath="~/App_Themes/Aqua/{0}/sprite.css">
                            </dx:ASPxLoadingPanel>
                            <dx:ASPxPopupControl ID="PopupMsg" ClientInstanceName="PopupMsg" runat="server" PopupHorizontalAlign="WindowCenter"
                                PopupVerticalAlign="TopSides" HeaderText="Popup Msg" CloseAction="CloseButton"
                                AllowDragging="True" AutoUpdatePosition="True" Modal="True" Width="450px" CssFilePath="~/App_Themes/BlackGlass/{0}/styles.css"
                                CssPostfix="BlackGlass" SpriteCssFilePath="~/App_Themes/BlackGlass/{0}/sprite.css">
                                <LoadingPanelImage Url="~/App_Themes/BlackGlass/Web/Loading.gif">
                                </LoadingPanelImage>
                                <ContentStyle HorizontalAlign="Left" VerticalAlign="Top">
                                </ContentStyle>
                                <HeaderStyle>
                                    <Paddings PaddingBottom="6px" PaddingLeft="15px" PaddingRight="6px" PaddingTop="3px" />
                                    <Paddings PaddingLeft="15px" PaddingTop="3px" PaddingRight="6px" PaddingBottom="6px">
                                    </Paddings>
                                </HeaderStyle>
                                <ContentCollection>
                                    <dx:PopupControlContentControl ID="PopupControlContentControl4" runat="server" SupportsDisabledAttribute="True">
                                        <table width="100%" align="center">
                                            <tr>
                                                <td align="center">
                                                    <dx:ASPxLabel ID="lblMsgTH" runat="server" Font-Names="Tahoma" Font-Size="Small"
                                                        Style="color: #CC0000">
                                                    </dx:ASPxLabel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="center">
                                                    <dx:ASPxLabel ID="lblMsgEN" runat="server" Font-Names="Tahoma" Font-Size="Small"
                                                        Style="color: #800000">
                                                    </dx:ASPxLabel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="center">
                                                    <dx:ASPxLabel ID="lblAppNo" runat="server" Font-Names="Tahoma" Font-Size="Medium"
                                                        Font-Bold="true" Style="color: #006633">
                                                    </dx:ASPxLabel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="center">
                                                    <dx:ASPxLabel ID="lblContract" runat="server" Font-Names="Tahoma" Font-Size="Medium"
                                                        Font-Bold="true" Style="color: blue">
                                                    </dx:ASPxLabel>
                                                </td>
                                            </tr>
                                        </table>
                                        <br />
                                        <br />
                                        <br />
                                        <br />
                                        <table width="100%" align="center">
                                            <tr>
                                                <td align="center">
                                                    <dx:ASPxButton ID="btnClosePopupMsg" runat="server" Text="OK" Width="100px">
                                                        <ClientSideEvents Click="function(s, e) { PopupMsg.Hide(); }" />
                                                        <ClientSideEvents Click="function(s, e) { PopupMsg.Hide(); }"></ClientSideEvents>
                                                    </dx:ASPxButton>
                                                </td>
                                            </tr>
                                        </table>
                                    </dx:PopupControlContentControl>
                                </ContentCollection>
                            </dx:ASPxPopupControl>
                            <dx:ASPxPopupControl ID="PopupConfirmSave" ClientInstanceName="PopupConfirmSave"
                                runat="server" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="TopSides"
                                HeaderText="Confirm Save" CloseAction="CloseButton" AllowDragging="True" AutoUpdatePosition="True"
                                Modal="True" Width="450px" CssFilePath="~/App_Themes/BlackGlass/{0}/styles.css"
                                CssPostfix="BlackGlass" SpriteCssFilePath="~/App_Themes/BlackGlass/{0}/sprite.css">
                                <LoadingPanelImage Url="~/App_Themes/BlackGlass/Web/Loading.gif">
                                </LoadingPanelImage>
                                <ContentStyle HorizontalAlign="Left" VerticalAlign="Top">
                                </ContentStyle>
                                <HeaderStyle>
                                    <Paddings PaddingBottom="6px" PaddingLeft="15px" PaddingRight="6px" PaddingTop="3px" />
                                    <Paddings PaddingLeft="15px" PaddingTop="3px" PaddingRight="6px" PaddingBottom="6px">
                                    </Paddings>
                                </HeaderStyle>
                                <ContentCollection>
                                    <dx:PopupControlContentControl ID="PopupControlContentControl5" runat="server" SupportsDisabledAttribute="True">
                                        <table width="100%" align="center">
                                            <tr>
                                                <td align="center">
                                                    &nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="center">
                                                    <dx:ASPxLabel ID="lblConfirmMsgTH" runat="server" Font-Names="Tahoma" Font-Size="Small"
                                                        Style="color: #CC0000">
                                                    </dx:ASPxLabel>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="center">
                                                    &nbsp;
                                                </td>
                                            </tr>
                                        </table>
                                        <br />
                                        <br />
                                        <br />
                                        <table width="100%" align="center">
                                            <tr>
                                                <td align="right" width="50%">
                                                    <dx:ASPxButton ID="btnConfirmSave" runat="server" Text="OK" Width="100px" OnClick="btnConfirmSave_Click">
                                                        <ClientSideEvents Click="function(s, e) { PopupConfirmSave.Hide();LoadingPanel.Show(); }">
                                                        </ClientSideEvents>
                                                    </dx:ASPxButton>
                                                </td>
                                                <td align="left" width="50%">
                                                    <dx:ASPxButton ID="btnConfirmCancel" runat="server" Text="Cancel" Width="100px" OnClick="btnConfirmCancel_Click">
                                                        <%--<ClientSideEvents Click="function(s, e) { PopupConfirmSave.Hide();LoadingPanel.Show();}" />--%>
                                                        <ClientSideEvents Click="function(s, e) { PopupConfirmSave.Hide();LoadingPanel.Show();}">
                                                        </ClientSideEvents>
                                                    </dx:ASPxButton>
                                                </td>
                                            </tr>
                                        </table>
                                    </dx:PopupControlContentControl>
                                </ContentCollection>
                            </dx:ASPxPopupControl>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxRoundPanel>
            </td>
        </tr>
    </table>
</asp:Content>