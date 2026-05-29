<%@ Page Title="" Async="true"  Language="C#" MasterPageFile="~/ManageData/MasterSite/ChgManage_BlankSite.Master" AutoEventWireup="true" CodeBehind="IL_Key_IN_Step1.aspx.cs" Inherits="ManageData_WorkProcess_IL_System_Keyin_Step1" %>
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
    <script type="text/javascript" src='<%=ResolveUrl("~/Js/shortcut.js")%>' ></script>
<script  type="text/javascript"  src='<%=ResolveUrl("~/Js/ProtectJs.js")%>' ></script>
    <![CDATA[
        function ShowDocType() {
            pop_DocScr.Show();
        }
        function HideDocType() {
            pop_DocScr.Hide();
        }
        function HidePopup() {
            pop_Vendor.Hide();
        }



        function OnUniteChanged(dd_vendor) {
            txt_vendorBrn.SetText(dd_vendor.GetSelectedItem().GetColumnText('p10FI1'));
            dd_campaign.SetSelectedIndex(2);

        }

        function OnCampaignChange(dd_campaign) {
            txt_campSeq.SetText(dd_campaign.GetSelectedItem().GetColumnText('C02RSQ'));


        }
        function OnProductChange(dd_product) {
            txt_minPrice.SetText(dd_campaign.GetSelectedItem().GetColumnText('C02RSQ'));
            txt_maxPrice.SetText(dd_campaign.GetSelectedItem().GetColumnText('C02RSQ'));
        }

        
       
    // ]]>
    </script>
    <table style="width: 100%">
        <tr>
            <td style="text-align: left; width: 100%; height: 100%;">
                <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" CssFilePath="~/App_Themes/Aqua/{0}/styles.css"
                    CssPostfix="Aqua" GroupBoxCaptionOffsetY="-28px" SpriteCssFilePath="~/App_Themes/Aqua/{0}/sprite.css"
                    Width="100%" Height="136px">
                    <ContentPaddings Padding="5px" />
                    <HeaderTemplate>
                        KEY-IN STEP1
                    </HeaderTemplate>
                    <PanelCollection>
                        <dx:PanelContent runat="server" SupportsDisabledAttribute="True">
                            <table style="border: thin dotted #CCCCCC; width: 100%">
                                <tr>
                                    <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;
                                        width: 592px;">
                                        <asp:Label ID="L_message" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red"
                                            Height="18px" Style="font-size: small"></asp:Label>
                                    </td>
                                    <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;">
                                        <div style="float: left;">
                                            <asp:Label ID="L_pendingstatus" runat="server" Style="font-family: Tahoma; font-size: medium;
                                                font-weight: 700; color: Blue; background: #FFFF99"></asp:Label>
                                        </div>
                                        <div style="float: right;">
                                        </div>
                                    </td>
                                </tr>
                            </table>
                            <asp:Panel ID="P_data1" runat="server">
                                <table style="border: thin dotted #CCCCCC; width: 100%">
                                    <tr>
                                        <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;
                                            width: 270px;">
                                            <div style="float: left">
                                                <asp:Label ID="Label120" runat="server" Style="font-family: Tahoma; font-size: small;
                                                    font-weight: 700;" Text="Customer Type :" Width="120px"></asp:Label>
                                            </div>
                                            <div style="float: left">
                                                <asp:Label ID="Label121" runat="server" ForeColor="Blue" Style="font-family: Tahoma;
                                                    font-size: medium;" Text="1:บุคคลธรรมดา" Width="110px"></asp:Label>
                                            </div>
                                        </td>
                                        <td style="width: 163px; height: 18px; width: 80px;">
                                            <asp:Label ID="Label122" runat="server" Style="font-family: Tahoma; font-size: small;
                                                font-weight: 700;" Text="ID Card :" Width="80px"></asp:Label>
                                        </td>
                                        <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;
                                            width: 370px;">
                                            <div style="float: left;">
                                                <dx:ASPxTextBox ID="E_idcard_pw" runat="server" Font-Size="Medium" ForeColor="Black"
                                                    Height="24px" TabIndex="1" Width="150px" ClientInstanceName="E_idcard_pw" Password="True">
                                                </dx:ASPxTextBox>
                                            </div>
                                            <div style="float: left;">
                                                &nbsp;&nbsp;</div>
                                            <div style="float: left;">
                                                <dx:ASPxTextBox ID="E_idcard" runat="server" Font-Bold="True" Font-Size="Medium"
                                                    Height="24px" TabIndex="2" Width="150px">
                                                    <MaskSettings AllowMouseWheel="False" Mask="9999999999999" />
                                                    <ValidationSettings ErrorDisplayMode="ImageWithTooltip" ErrorText="">
                                                    </ValidationSettings>
                                                </dx:ASPxTextBox>
                                            </div>
                                        </td>
                                        <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;
                                            width: 342px;">
                                            <div style="float: left;">
                                                <dx:ASPxButton ID="btn_search" runat="server" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css"
                                                    CssPostfix="Office2003Blue" Height="18px" OnClick="btn_search_Click" SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css"
                                                    TabIndex="3" Text="Search" Width="100px">
                                                    <ClientSideEvents Click="function(s, e) {
    
}" />
                                                </dx:ASPxButton>
                                            </div>
                                            <div style="float: left">
                                                &nbsp; &nbsp;
                                            </div>
                                            <div style="float: left;">
                                                <dx:ASPxButton ID="btn_clear" runat="server" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css"
                                                    CssPostfix="Office2003Blue" Height="18px" OnClick="btn_clear_Click" SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css"
                                                    Text="Clear" Width="100px">
                                                    <ClientSideEvents Click="function(s, e) {
	
    LoadingPanel_Step1.Show();
}" />
                                                </dx:ASPxButton>
                                            </div>
                                            &nbsp;<asp:Label ID="L_csn" runat="server" ForeColor="Blue" Style="font-family: Tahoma;
                                                font-size: small; font-weight: 700;" Width="70px"></asp:Label>
                                        </td>
                                        <td>
                                            <dx:ASPxButton ID="btnNote" runat="server" CausesValidation="False" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css"
                                                CssPostfix="Office2003Blue" EnableTheming="False" Font-Bold="True" Height="30px"
                                                ImagePosition="Top" OnClick="btnNote_Click" SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css"
                                                Text="Add note" Width="70px" Wrap="False">
                                                <ClientSideEvents Click="function(s, e) {
                                            LoadingPanel_Step1.Show(); }" />
                                                <Image Width="30px">
                                                </Image>
                                            </dx:ASPxButton>
                                        </td>
                                        <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;
                                            width: 183px;">
                                            <asp:Label ID="E_custtype" runat="server" Font-Bold="True" Font-Size="Medium" Height="16px"
                                                Style="background-color: #FFFF99"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                            <asp:Panel ID="P_data2" runat="server" Enabled="false">
                                <table width="100%">
                                    <tr>
                                        <td style="width: 100px; text-align: left;">
                                            <asp:Label ID="Label123" runat="server" Style="font-family: Tahoma; font-size: small;
                                                font-weight: 700;" Text="Title name :" Width="100px"></asp:Label>
                                        </td>
                                        <td style="width: 162px; text-align: left;">
                                            <dx:ASPxComboBox ID="D_titlethai" runat="server" DropDownRows="15" TabIndex="3" ValueType="System.String"
                                                Width="170px">
                                            </dx:ASPxComboBox>
                                        </td>
                                        <td style="width: 120px; text-align: left;">
                                            <asp:Label ID="Label124" runat="server" Style="font-family: Tahoma; font-size: small;
                                                font-weight: 700;" Text="Name-Surname :" Width="120px"></asp:Label>
                                        </td>
                                        <td style="width: 224px; text-align: left;">
                                            <div style="float: left;">
                                                <dx:ASPxTextBox ID="E_thainame" runat="server" AutoCompleteType="Disabled" TabIndex="4"
                                                    Width="80px">
                                                </dx:ASPxTextBox>
                                            </div>
                                            <div style="float: left;">
                                                &nbsp;</div>
                                            <div style="float: left;">
                                                <dx:ASPxTextBox ID="E_thaisurname" runat="server" AutoCompleteType="Disabled" TabIndex="5"
                                                    Width="130px">
                                                </dx:ASPxTextBox>
                                            </div>
                                        </td>
                                        <td style="width: 120px; text-align: left;">
                                            <asp:Label ID="Label125" runat="server" Style="font-family: Tahoma; font-size: small;
                                                font-weight: 700;" Text="Application No :" Width="120px"></asp:Label>
                                        </td>
                                        <td align="left" style="width: 200px;">
                                            <asp:Label ID="G_appno" runat="server" Font-Size="Medium" ForeColor="Red" Style="font-family: Tahoma;
                                                font-size: medium; font-weight: 700;"></asp:Label>
                                            &nbsp;
                                            <asp:Label ID="G_brn" runat="server" Font-Size="Medium" ForeColor="Red" Style="font-family: Tahoma;
                                                font-size: small; font-weight: 700;" Width="70px" Visible="False"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 100px; text-align: left;">
                                            <asp:Label ID="Label126" runat="server" Style="font-family: Tahoma; font-size: small;
                                                font-weight: 700;" Text="Birth date :" Width="80px"></asp:Label>
                                        </td>
                                        <td style="width: 162px; text-align: left;">
                                            <table width="100%">
                                                <tr>
                                                    <td style="text-align: left; width: 90px; height: 19px;">
                                                        <dx:ASPxTextBox ID="E_birthdate_pw" runat="server" AutoCompleteType="Disabled" ForeColor="Black"
                                                            MaxLength="8" TabIndex="6" Width="90px" ClientInstanceName="E_birthdate_pw" Password="True">
                                                        </dx:ASPxTextBox>
                                                    </td>
                                                    <td style="text-align: left; width: 90px; height: 19px;">
                                                        <dx:ASPxTextBox ID="E_birthdate" runat="server" AutoCompleteType="Disabled" TabIndex="7"
                                                            Width="90px">
                                                            <MaskSettings Mask="99/99/9999" />
                                                        </dx:ASPxTextBox>
                                                    </td>
                                                    <td style="text-align: left; width: 40px; height: 19px;">
                                                        <div style="float: left">
                                                        </div>
                                                    </td>
                                                    <td style="text-align: left; width: 40px; height: 19px;">
                                                        &nbsp;
                                                    </td>
                                                    <td style="text-align: left; width: 35%; height: 19px;">
                                                        &nbsp;
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                        <td style="width: 120px; text-align: left;">
                                            <asp:Label ID="Label127" runat="server" Style="font-family: Tahoma; font-size: small;
                                                font-weight: 700;" Text="Expire date :" Width="100px"></asp:Label>
                                        </td>
                                        <td style="width: 224px; text-align: left;">
                                            <div style="float: left">
                                                <dx:ASPxTextBox ID="E_expire" runat="server" TabIndex="8" Width="90px">
                                                    <MaskSettings Mask="99/99/9999" />
                                                </dx:ASPxTextBox>
                                            </div>
                                            <div style="float: left">
                                                &nbsp;</div>
                                        </td>
                                        <td style="width: 120px; text-align: left;">
                                            <asp:Label ID="Label128" runat="server" Style="font-family: Tahoma; font-size: small;
                                                font-weight: 700;" Text="Application date :" Width="120px"></asp:Label>
                                        </td>
                                        <td style="width: 200px; text-align: left;">
                                            <div style="float: left">
                                                <dx:ASPxTextBox ID="E_appdate" runat="server" Width="100px" AutoPostBack="true" OnTextChanged="E_appdate_TextChanged">
                                                    <MaskSettings Mask="99/99/9999" />
                                                </dx:ASPxTextBox>
                                            </div>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="6" style="width: 100px; text-align: left; background-color: #82CAFA">
                                            <asp:Label ID="Label129" runat="server" ForeColor="Blue" Style="font-family: Tahoma;
                                                font-size: small; font-weight: 700;" Text="----- General -----" Width="300px"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 100px; text-align: left;">
                                            <asp:Label ID="Label130" runat="server" Style="font-family: Tahoma; font-size: small;
                                                font-weight: 700;" Text="Apply via :" Width="80px"></asp:Label>
                                        </td>
                                        <td style="width: 162px; text-align: left; font-weight: 700;">
                                            <dx:ASPxComboBox ID="D_applyvia" runat="server" DropDownRows="15" ValueType="System.String"
                                                Width="200px" TabIndex="9">
                                            </dx:ASPxComboBox>
                                        </td>
                                        <td style="width: 120px; text-align: left;">
                                            <asp:Label ID="Label131" runat="server" Style="font-family: Tahoma; font-size: small;
                                                font-weight: 700;" Text="Apply Type :" Width="100px"></asp:Label>
                                        </td>
                                        <td align="left" style="width: 224px;">
                                            <dx:ASPxComboBox ID="D_applytype" runat="server" DropDownRows="15" ValueType="System.String"
                                                Width="200px" TabIndex="10">
                                            </dx:ASPxComboBox>
                                        </td>
                                        <td style="width: 120px; text-align: left;">
                                            <asp:Label ID="Label132" runat="server" Style="font-family: Tahoma; font-size: small;
                                                font-weight: 700;" Text="Recieve Fax Date/Time :" Width="160px"></asp:Label>
                                        </td>
                                        <td style="width: 200px; text-align: left;">
                                            <table width="90%">
                                                <tr>
                                                    <td align="left" style="width: 80px">
                                                        <dx:ASPxTextBox ID="E_faxdate" runat="server" HorizontalAlign="Left" TabIndex="13"
                                                            Width="80px">
                                                            <MaskSettings Mask="99/99/9999" />
                                                            <ValidationSettings ErrorDisplayMode="ImageWithTooltip" ErrorText="">
                                                            </ValidationSettings>
                                                        </dx:ASPxTextBox>
                                                    </td>
                                                    <td style="width: 50px">
                                                        <dx:ASPxTextBox ID="E_faxtime" runat="server" HorizontalAlign="Left" TabIndex="14"
                                                            Width="50px">
                                                            <MaskSettings Mask="HH:mm" />
                                                        </dx:ASPxTextBox>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 100px; text-align: left;">
                                            <asp:Label ID="Label133" runat="server" Style="font-family: Tahoma; font-size: small;
                                                font-weight: 700;" Text="Apply channel :" Width="100px"></asp:Label>
                                        </td>
                                        <td style="width: 162px; text-align: left;">
                                            <dx:ASPxComboBox ID="D_applychannel" runat="server" AutoPostBack="True" DropDownRows="10"
                                                OnSelectedIndexChanged="D_applychannel_SelectedIndexChanged" ValueType="System.String"
                                                Width="200px" TabIndex="11">
                                            </dx:ASPxComboBox>
                                        </td>
                                        <td style="width: 120px; text-align: left;">
                                            <asp:Label ID="Label134" runat="server" Style="font-family: Tahoma; font-size: small;
                                                font-weight: 700;" Text="Sub apply channel:" Width="122px"></asp:Label>
                                        </td>
                                        <td align="left" style="width: 224px;">
                                            <dx:ASPxComboBox ID="D_subchannel" runat="server" DropDownRows="15" ValueType="System.String"
                                                Width="200px" TabIndex="12">
                                            </dx:ASPxComboBox>
                                        </td>
                                        <td style="width: 120px; text-align: left;">
                                            <asp:Label ID="Label135" runat="server" Style="font-family: Tahoma; font-size: small;
                                                font-weight: 700;" Text="Mobile No:" Width="100px"></asp:Label>
                                        </td>
                                        <td align="left" style="width: 200px;">
                                            <dx:ASPxTextBox ID="E_mobile_H" runat="server" AutoCompleteType="Disabled" HorizontalAlign="Left"
                                                TabIndex="15" Width="100px" MaxLength="10">
                                                <MaskSettings AllowMouseWheel="False" Mask="9999999999" />
                                                <ValidationSettings ErrorDisplayMode="ImageWithTooltip" ErrorText="">
                                                </ValidationSettings>
                                            </dx:ASPxTextBox>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 100px; text-align: left;">
                                            <asp:Label ID="Label137" runat="server" Style="font-family: Tahoma; font-size: small;
                                                font-weight: 700;" Text="Total Term:" Width="100px"></asp:Label>
                                        </td>
                                        <td align="left" colspan="3">
                                            <dx:ASPxTextBox ID="D_totalterm" runat="server" AutoPostBack="True" Font-Bold="True"
                                                OnTextChanged="D_totalterm_TextChanged" TabIndex="16" Width="30px" MaxLength="2">
                                            </dx:ASPxTextBox>
                                        </td>
                                        <td style="width: 120px; text-align: left;">
                                            &nbsp;
                                        </td>
                                        <td align="left" style="width: 200px;">
                                            &nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 100px; text-align: left;">
                                            <asp:Label ID="Label136" runat="server" Style="font-family: Tahoma; font-size: small;
                                                font-weight: 700;" Text="Vendor :" Width="100px"></asp:Label>
                                        </td>
                                        <td align="left" colspan="3">
                                            <dx:ASPxComboBox ID="D_vendor" runat="server" AutoPostBack="True" DropDownRows="10"
                                                DropDownStyle="DropDown" IncrementalFilteringMode="Contains" OnTextChanged="D_vendor_TextChanged"
                                                TabIndex="17" ValueType="System.String" Width="550px">
                                            </dx:ASPxComboBox>
                                        </td>
                                        <td style="width: 120px; text-align: left;">
                                            &nbsp;
                                        </td>
                                        <td align="left" style="width: 200px;">
                                            &nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 100px; text-align: left;">
                                            <asp:Label ID="Label138" runat="server" Style="font-family: Tahoma; font-size: small;
                                                font-weight: 700;" Text="Campaign code:" Width="120px"></asp:Label>
                                        </td>
                                        <td align="left" colspan="3">
                                            <dx:ASPxComboBox ID="D_campaign" runat="server" AutoPostBack="True" DropDownRows="10"
                                                DropDownStyle="DropDown" IncrementalFilteringMode="Contains" OnSelectedIndexChanged="D_campaign_SelectedIndexChanged"
                                                TabIndex="17" ValueType="System.String" Width="550px">
                                            </dx:ASPxComboBox>
                                        </td>
                                        <td style="width: 120px; text-align: left;">
                                            &nbsp;
                                        </td>
                                        <td style="width: 200px; text-align: left;">
                                            &nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 100px; text-align: left;">
                                            <asp:Label ID="Label139" runat="server" Style="font-family: Tahoma; font-size: small;
                                                font-weight: 700;" Text="Product code:" Width="100px"></asp:Label>
                                        </td>
                                        <td align="left" colspan="3" style="font-size: small">
                                            <div style="float: left;">
                                                <dx:ASPxComboBox ID="D_product" runat="server" AutoPostBack="True" BackColor="#FFFFB7"
                                                    DropDownRows="10" DropDownStyle="DropDown" IncrementalFilteringMode="Contains"
                                                    OnTextChanged="D_product_TextChanged" TabIndex="18" ValueType="System.String"
                                                    Width="550px">
                                                </dx:ASPxComboBox>
                                            </div>
                                            <div style="float: left;">
                                                <dx:ASPxButton ID="btn_vendorScr" runat="server" Text="..." Width="50px" AutoPostBack="true"
                                                    OnClick="btn_vendorScr_Click">
                                                    <ClientSideEvents Click="function(s, e) {LoadingPanel_Step1.Show(); }"></ClientSideEvents>
                                                </dx:ASPxButton>
                                            </div>
                                        </td>
                                        <td style="width: 120px; text-align: left;">
                                            &nbsp;
                                        </td>
                                        <td align="left" style="width: 200px;">
                                            <dx:ASPxButton ID="B_save" runat="server" CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css"
                                                CssPostfix="Office2003Blue" Height="18px" OnClick="B_save_Click" SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css"
                                                TabIndex="19" Text="Save Data" Width="150px" Enabled="false">
                                            </dx:ASPxButton>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width: 100px; text-align: left;">
                                            &nbsp;
                                        </td>
                                        <td align="left" colspan="3" style="font-size: small">
                                            <asp:Label ID="L_prodcount" runat="server" ForeColor="Blue" Height="16px" Style="font-family: Tahoma;
                                                font-size: small; font-weight: 700;" Width="500px"></asp:Label>
                                        </td>
                                        <td style="width: 120px; text-align: left;">
                                            &nbsp;
                                        </td>
                                        <td align="left" style="width: 200px;">
                                            &nbsp;
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                            <dx:ASPxRoundPanel ID="P_confirmHead" runat="server" BackColor="White" ClientVisible="False"
                                ShowHeader="False" Width="100%">
                                <HeaderStyle BackColor="#DEDEDE">
                                    <BorderLeft BorderStyle="None" />
                                    <BorderRight BorderStyle="None" />
                                    <BorderBottom BorderStyle="None" />
                                </HeaderStyle>
                                <TopLeftCorner Height="5px" Url="~/Images/ASPxRoundPanel/1824753023/TopLeftCorner.png"
                                    Width="5px">
                                </TopLeftCorner>
                                <NoHeaderTopLeftCorner Height="5px" Url="~/Images/ASPxRoundPanel/1824753023/NoHeaderTopLeftCorner.png"
                                    Width="5px">
                                </NoHeaderTopLeftCorner>
                                <TopRightCorner Height="5px" Url="~/Images/ASPxRoundPanel/1824753023/TopRightCorner.png"
                                    Width="5px">
                                </TopRightCorner>
                                <NoHeaderTopRightCorner Height="5px" Url="~/Images/ASPxRoundPanel/1824753023/NoHeaderTopRightCorner.png"
                                    Width="5px">
                                </NoHeaderTopRightCorner>
                                <BottomRightCorner Height="5px" Url="~/Images/ASPxRoundPanel/1824753023/BottomRightCorner.png"
                                    Width="5px">
                                </BottomRightCorner>
                                <BottomLeftCorner Height="5px" Url="~/Images/ASPxRoundPanel/1824753023/BottomLeftCorner.png"
                                    Width="5px">
                                </BottomLeftCorner>
                                <HeaderLeftEdge>
                                    <BackgroundImage HorizontalPosition="left" ImageUrl="~/Images/ASPxRoundPanel/1824753023/HeaderLeftEdge.png"
                                        Repeat="NoRepeat" VerticalPosition="bottom" />
                                </HeaderLeftEdge>
                                <HeaderContent>
                                    <BackgroundImage HorizontalPosition="left" ImageUrl="~/Images/ASPxRoundPanel/1824753023/HeaderContent.png"
                                        Repeat="RepeatX" VerticalPosition="bottom" />
                                </HeaderContent>
                                <HeaderRightEdge>
                                    <BackgroundImage HorizontalPosition="right" ImageUrl="~/Images/ASPxRoundPanel/1824753023/HeaderRightEdge.png"
                                        Repeat="NoRepeat" VerticalPosition="bottom" />
                                </HeaderRightEdge>
                                <PanelCollection>
                                    <dx:PanelContent runat="server" SupportsDisabledAttribute="True">
                                        <table class="style1" style="font-family: Verdana; font-size: small; width: 1156px;
                                            margin-left: 0px;">
                                            <tr>
                                                <td style="width: 22%; height: 113px;">
                                                </td>
                                                <td style="width: 28%; height: 113px;">
                                                    <asp:Panel ID="P_confirm" runat="server" BackColor="#D5FFFF" BorderStyle="Double"
                                                        Height="120px" Style="text-align: left" Width="100%" Wrap="False">
                                                        <asp:Label ID="G_appno_show" runat="server" Font-Size="Medium" ForeColor="Red" Style="font-family: Tahoma;
                                                            font-size: small; font-weight: 700;" Width="143px"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="L_resultbureau" runat="server" Font-Bold="True" Font-Size="Medium"
                                                            ForeColor="Blue" Height="18px" Style="text-align: center"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="L_resulcrewview" runat="server" Font-Bold="True" Font-Size="Medium"
                                                            ForeColor="Blue" Height="18px" Style="text-align: center"></asp:Label>
                                                        <br />
                                                        &nbsp;<asp:Label ID="L_confirm" runat="server" Font-Bold="True" ForeColor="Black"
                                                            Font-Size="Medium">XXXXX</asp:Label>
                                                        <br />
                                                        <br />
                                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                        <div style="display: none;">
                                                            <asp:Button ID="B_confirm" runat="server" Height="24px" OnClick="B_confirm_Click"
                                                                Text="Confirm" Width="74px" />
                                                        </div>                                                        
                                                        <asp:Button ID="B_confirm_show" runat="server" Height="24px" OnClick="B_confirm_Click"
                                                            OnClientClick="javascript:return CheckRemarkLength(this);" Text="Confirm" Width="74px" />
                                                        <script type="text/javascript">
                                                            function CheckRemarkLength(me) {
                                                                me.disabled = true;
                                                                btn = document.getElementById('<%= B_confirm.ClientID%>');
                                                                btn.click();
                                                                return false;
                                                            }
                                                        </script>
                                                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                        <asp:Button ID="B_cancelconfirm" runat="server" Height="24px" OnClick="B_cancelconfirm_Click"
                                                            Text="Cancel" Width="66px" />
                                                        <br />
                                                        <br />
                                                    </asp:Panel>
                                                </td>
                                                <td style="height: 113px" width="25%">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="3">
                                                    <asp:TextBox ID="G_aprj" runat="server" Visible="False" Width="50px"></asp:TextBox>
                                                    <asp:TextBox ID="G_loca" runat="server" Visible="False" Width="50px"></asp:TextBox>
                                                    <asp:TextBox ID="G_rsts" runat="server" Visible="False" Width="50px"></asp:TextBox>
                                                    <asp:TextBox ID="G_reason" runat="server" Visible="False" Width="50px"></asp:TextBox>
                                                    <asp:TextBox ID="G_bureau" runat="server" Visible="False" Width="50px"></asp:TextBox>
                                                    <asp:TextBox ID="G_csn" runat="server" Visible="False" Width="50px"></asp:TextBox>
                                                    <asp:TextBox ID="G_birthdate" runat="server" Visible="False" Width="50px"></asp:TextBox>
                                                    <asp:TextBox ID="G_sex" runat="server" Visible="False" Width="50px"></asp:TextBox>
                                                    <asp:TextBox ID="E_sub_succuss" runat="server" Visible="False" Width="50px"></asp:TextBox>
                                                    <asp:TextBox ID="G_date97" runat="server" Visible="False" Width="50px"></asp:TextBox>
                                                    <asp:TextBox ID="G_AMLO" runat="server" Visible="False" Width="50px"></asp:TextBox>
                                                    <asp:TextBox ID="G_RFCM" runat="server" Visible="False" Width="50px"></asp:TextBox>
                                                    <asp:TextBox ID="G_Mem_Name_T" runat="server" Visible="False" Width="50px"></asp:TextBox>
                                                    <asp:TextBox ID="G_Mem_Surname_T" runat="server" Visible="False" Width="50px"></asp:TextBox>
                                                    <asp:TextBox ID="G_CRMD" runat="server" Visible="False" Width="50px"></asp:TextBox>
                                                    <asp:TextBox ID="G_CRRW" runat="server" Visible="False" Width="50px"></asp:TextBox>
                                                    <asp:TextBox ID="G_REJECT" runat="server" Visible="False" Width="50px"></asp:TextBox>
                                                    <asp:Label ID="L_camp" runat="server" Style="font-family: Tahoma; font-size: small;"
                                                        Visible="False" Width="70px"></asp:Label>
                                                    <asp:Label ID="L_campseq" runat="server" Style="font-family: Tahoma; font-size: small;"
                                                        Visible="False" Width="70px"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </dx:PanelContent>
                                </PanelCollection>
                                <Border BorderColor="#8B8B8B" BorderStyle="Solid" BorderWidth="2px" />
                            </dx:ASPxRoundPanel>
                            <dx:ASPxRoundPanel ID="P_judgment" runat="server" ClientVisible="False">
                                <HeaderTemplate>
                                    JUDGMENT (KEY-IN STEP1)
                                </HeaderTemplate>
                                <PanelCollection>
                                    <dx:PanelContent runat="server" SupportsDisabledAttribute="True">
                                        <uc1:UC_Judgment ID="UC_Judgment" runat="server" Visible="false" />
                                    </dx:PanelContent>
                                </PanelCollection>
                            </dx:ASPxRoundPanel>
                            <br />
                            <dx:ASPxPopupControl ID="P_noteHead" runat="server" AllowDragging="True" AutoUpdatePosition="True"
                                ClientInstanceName="P_noteHead" CloseAction="CloseButton" Height="129px" Modal="True"
                                PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="WindowCenter" ShowPageScrollbarWhenModal="true"
                                Width="515px">
                                <HeaderTemplate>
                                    PENDING NOTE
                                </HeaderTemplate>
                                <ContentCollection>
                                    <dx:PopupControlContentControl runat="server" SupportsDisabledAttribute="True">
                                        <table align="center" width="100%">
                                            <tr>
                                                <td align="center" colspan="2" style="text-align: left">
                                                    <asp:Label ID="L_pending1" runat="server" ForeColor="Blue" Style="font-family: Tahoma;
                                                        font-size: small; font-weight: 700;" Width="460px"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="center" colspan="2" style="text-align: left">
                                                    <asp:Label ID="L_pending2" runat="server" ForeColor="Blue" Style="font-family: Tahoma;
                                                        font-size: small; font-weight: 700;" Width="460px"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="center" style="text-align: left; width: 113px">
                                                    <asp:Label ID="Label142" runat="server" Style="font-family: Tahoma; font-size: small;
                                                        font-weight: 700;" Text="Action Code :" Width="89px"></asp:Label>
                                                </td>
                                                <td align="center" style="text-align: left">
                                                    <dx:ASPxComboBox ID="D_action" runat="server" AutoPostBack="True" BackColor="#FFFFB7"
                                                        DropDownRows="10" DropDownStyle="DropDown" IncrementalFilteringMode="Contains"
                                                        OnTextChanged="D_action_TextChanged" TabIndex="14" ValueType="System.String"
                                                        Width="300px">
                                                    </dx:ASPxComboBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="center" style="text-align: left; width: 113px">
                                                    <asp:Label ID="Label143" runat="server" Style="font-family: Tahoma; font-size: small;
                                                        font-weight: 700;" Text="Reason Code :" Width="100px"></asp:Label>
                                                </td>
                                                <td align="center" style="text-align: left">
                                                    <dx:ASPxComboBox ID="D_reason" runat="server" AutoPostBack="True" BackColor="#FFFFB7"
                                                        DropDownRows="10" DropDownStyle="DropDown" IncrementalFilteringMode="Contains"
                                                        OnTextChanged="D_reason_TextChanged" TabIndex="14" ValueType="System.String"
                                                        Width="300px">
                                                    </dx:ASPxComboBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="center" colspan="2" style="text-align: left">
                                                    <asp:TextBox ID="E_note" runat="server" Height="35px" Width="400px"></asp:TextBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="center" style="text-align: left; width: 113px">
                                                    &nbsp;
                                                </td>
                                                <td align="center" style="text-align: left">
                                                    <asp:Button ID="B_note" runat="server" Height="24px" OnClick="B_note_Click" Text="Save"
                                                        Width="66px" />
                                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                                    <asp:Button ID="B_notecancel" runat="server" Height="24px" OnClick="B_notecancel_Click"
                                                        Text="Cancel" Width="66px" />
                                                </td>
                                            </tr>
                                        </table>
                                    </dx:PopupControlContentControl>
                                </ContentCollection>
                            </dx:ASPxPopupControl>
                            <dx:ASPxPopupControl ID="Popup_AddNote" ClientInstanceName="Popup_AddNote" ShowPageScrollbarWhenModal="true"
                                runat="server" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="TopSides"
                                HeaderText="Add Note" CloseAction="CloseButton" AllowDragging="True" AutoUpdatePosition="True"
                                Modal="True" Width="900px" Height="500px" CssFilePath="~/App_Themes/BlackGlass/{0}/styles.css"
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
                                    <dx:PopupControlContentControl ID="PopupControlContentControl2" runat="server" SupportsDisabledAttribute="True">
                                        <table width="100%" align="center">
                                            <tr>
                                                <td align="right" class="style2" style="text-align: right; width: 100px;">
                                                    <asp:Label ID="Label4" runat="server" Style="font-family: Tahoma; font-size: small;
                                                        font-weight: 700;" Text="Action code:" Width="100px"></asp:Label>
                                                </td>
                                                <td class="style6" style="text-align: left;">
                                                    <dx:ASPxComboBox ID="dd_ActionCode" runat="server" AutoPostBack="True" DropDownRows="15"
                                                        DropDownStyle="DropDown" IncrementalFilteringMode="Contains" BackColor="#FFFFC4"
                                                        ValueType="System.String" Width="300px">
                                                    </dx:ASPxComboBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="right" class="style2" style="text-align: right; width: 100px;">
                                                    <asp:Label ID="Label6" runat="server" Style="font-family: Tahoma; font-size: small;
                                                        font-weight: 700;" Text="Result code:" Width="100px"></asp:Label>
                                                </td>
                                                <td class="style6" style="text-align: left;">
                                                    <dx:ASPxComboBox ID="dd_ResCode" runat="server" AutoPostBack="True" DropDownRows="15"
                                                        DropDownStyle="DropDown" IncrementalFilteringMode="Contains" BackColor="#FFFFC4"
                                                        ValueType="System.String" Width="300px">
                                                    </dx:ASPxComboBox>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="right" class="style2" style="text-align: right; width: 100px;">
                                                    &nbsp;
                                                </td>
                                                <td class="style6" style="text-align: left;">
                                                    <dx:ASPxMemo ID="txt_memoReason" runat="server" Width="500px" Height="80px">
                                                    </dx:ASPxMemo>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="left">
                                                    &nbsp;
                                                </td>
                                                <td align="left">
                                                    <div style="float: left">
                                                        <dx:ASPxButton ID="btn_saveNote" runat="server" Text="OK" Width="100px" AutoPostBack="true"
                                                            OnClick="btn_saveNote_Click">
                                                            <ClientSideEvents Click="function(s, e) {LoadingPanel_Step1.Show(); }"></ClientSideEvents>
                                                        </dx:ASPxButton>
                                                    </div>
                                                    <div style="float: left">
                                                        &nbsp;&nbsp;</div>
                                                    <div style="float: left">
                                                        <dx:ASPxButton ID="btn_cancel_Save" runat="server" Text="Cancel" Width="100px" AutoPostBack="true"
                                                            CausesValidation="false" OnClick="btn_cancel_Save_Click">
                                                        </dx:ASPxButton>
                                                    </div>
                                                    <div style="float: left">
                                                        <asp:Label ID="lblMsg" runat="server" ForeColor="red" Font-Bold="true" Width="200px"></asp:Label>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="center" colspan="2">
                                                    <asp:GridView ID="gvNote" runat="server" AutoGenerateColumns="False" BackColor="White"
                                                        BorderColor="#DEDFDE" BorderStyle="Solid" BorderWidth="1px" CellPadding="4" EnableModelValidation="True"
                                                        ForeColor="Black" GridLines="Vertical" Width="100%" AllowPaging="True" EmptyDataText="No records found"
                                                        OnPageIndexChanging="gvNote_PageIndexChanging">
                                                        <EmptyDataRowStyle BackColor="#D4668D" ForeColor="#FFFFFF" Font-Bold="true" HorizontalAlign="center" />
                                                        <AlternatingRowStyle BackColor="White" />
                                                        <FooterStyle BackColor="#CCCC99" />
                                                        <HeaderStyle BackColor="#87CEFA" Font-Bold="True" ForeColor="Black" />
                                                        <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
                                                        <RowStyle BackColor="#F7F7DE" />
                                                        <SelectedRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="Note date">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lb_M38DAT" runat="server" Text='<%#Eval("M38DAT_")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="80px" />
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Note time">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lb_M38TIM" runat="server" Text='<%#Eval("M38TIM")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="80px" />
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Note By">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lb_M38USR" runat="server" Text='<%#Eval("M38USR")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="80px" />
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Action code">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lb_M38ACD" runat="server" Text='<%#Eval("M38ACD")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="80px" />
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Result code">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lb_M38RCD" runat="server" Text='<%#Eval("M38RCD")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="100px" />
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Description">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lb_M38DES" runat="server" Text='<%#Eval("M38DES")%>'></asp:Label>
                                                                </ItemTemplate>
                                                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="600px" />
                                                            </asp:TemplateField>
                                                        </Columns>
                                                    </asp:GridView>
                                                </td>
                                            </tr>
                                        </table>
                                    </dx:PopupControlContentControl>
                                </ContentCollection>
                            </dx:ASPxPopupControl>
                            <!--  Product Popup -->
                            <dx:ASPxPopupControl ID="Popup_ScrProd" ClientInstanceName="Popup_ScrProd" ShowPageScrollbarWhenModal="true"
                                runat="server" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="TopSides"
                                HeaderText="Search Product" CloseAction="CloseButton" AllowDragging="True" AutoUpdatePosition="false"
                                Modal="True" Width="1200px" Height="100%" CssFilePath="~/App_Themes/BlackGlass/{0}/styles.css"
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
                                    <dx:PopupControlContentControl ID="PopupControlContentControl3" runat="server" SupportsDisabledAttribute="True">
                                        <table width="100%" align="left">
                                            <tr>
                                                <td align="left" class="style2" style="text-align: right; width: 120px;">
                                                    <asp:Label ID="Label114" runat="server" Style="font-family: Tahoma; font-size: small;
                                                        font-weight: 700;" Text="Product Type" Width="100px"></asp:Label>
                                                </td>
                                                <td class="style6" style="text-align: left;">
                                                    <div style="float: left">
                                                        <dx:ASPxComboBox runat="server" Width="250px" ID="dd_prodType" DropDownRows="30">
                                                        </dx:ASPxComboBox>
                                                        <%--<dx:ASPxTextBox runat="server" Width="150px" ID="txt_prodType"></dx:ASPxTextBox>  --%>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="left" class="style2" style="text-align: right; width: 120px;">
                                                    <asp:Label ID="Label115" runat="server" Style="font-family: Tahoma; font-size: small;
                                                        font-weight: 700;" Text="Brand" Width="110px"></asp:Label>
                                                </td>
                                                <td class="style6" style="text-align: left;">
                                                    <div style="float: left">
                                                        <dx:ASPxComboBox runat="server" Width="250px" ID="dd_prodBrand" OnSelectedIndexChanged="dd_prodBrand_SelectedIndexChanged"
                                                            OnTextChanged="dd_prodBrand_TextChanged" AutoPostBack="True" DropDownRows="30"
                                                            DropDownStyle="DropDown" IncrementalFilteringMode="Contains" BackColor="#FFFFC4"
                                                            ValueType="System.String">
                                                        </dx:ASPxComboBox>
                                                        <%-- <dx:ASPxTextBox runat="server" Width="150px" ID="txt_prodBrand"></dx:ASPxTextBox> --%>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="left" class="style2" style="text-align: right; width: 120px;">
                                                    <asp:Label ID="Label7" runat="server" Style="font-family: Tahoma; font-size: small;
                                                        font-weight: 700;" Text="Product code" Width="110px"></asp:Label>
                                                </td>
                                                <td class="style6" style="text-align: left;">
                                                    <div style="float: left">
                                                        <dx:ASPxComboBox runat="server" Width="250px" ID="dd_prodcode" OnSelectedIndexChanged="dd_prodcode_SelectedIndexChanged"
                                                            OnTextChanged="dd_prodcode_TextChanged" AutoPostBack="True" DropDownRows="30"
                                                            DropDownStyle="DropDown" IncrementalFilteringMode="Contains" BackColor="#FFFFC4"
                                                            ValueType="System.String">
                                                        </dx:ASPxComboBox>
                                                        <%--<dx:ASPxTextBox runat="server" Width="150px" ID="txt_prodcode"></dx:ASPxTextBox>--%>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="left" class="style2" style="text-align: right; width: 120px;">
                                                    &nbsp;
                                                </td>
                                                <td class="style6" style="text-align: left;">
                                                    <div style="float: left;">
                                                        <dx:ASPxButton ID="btn_src_pdItem" runat="server" Text="Search" Width="100px" OnClick="btn_src_pdItem_Click"
                                                            CausesValidation="true">
                                                            <ClientSideEvents Click="function(s, e) {LoadingPanel_Step1.Show(); }"></ClientSideEvents>
                                                        </dx:ASPxButton>
                                                    </div>
                                                    <div style="float: left">
                                                        &nbsp;&nbsp;</div>
                                                    <div style="float: left">
                                                        <dx:ASPxButton ID="btn_cancel_prod" runat="server" Text="Cancel" Width="100px" OnClick="btn_cancel_prod_Click">
                                                        </dx:ASPxButton>
                                                    </div>
                                                    <asp:Label ID="lb_res_search" runat="server" Style="font-family: Tahoma; font-size: small;
                                                        font-weight: 700; color: red;" Width="300px"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="left" class="style2" style="text-align: left; width: 120px;" colspan="2">
                                                    &nbsp;
                                                </td>
                                                <td class="style6" style="text-align: left;">
                                                </td>
                                            </tr>
                                            <tr>
                                                <td align="left" colspan="2">
                                                    <div style="overflow-y: scroll; height: 300px">
                                                        <asp:GridView ID="gv_item" runat="server" AutoGenerateColumns="False" BackColor="White"
                                                            BorderColor="#DEDFDE" BorderStyle="Solid" BorderWidth="1px" CellPadding="4" EnableModelValidation="True"
                                                            ForeColor="Black" GridLines="Vertical" Width="100%" EmptyDataText="No records found"
                                                            OnRowCommand="gv_item_RowCommand">
                                                            <EmptyDataRowStyle BackColor="#D4668D" ForeColor="#FFFFFF" Font-Bold="true" HorizontalAlign="center" />
                                                            <AlternatingRowStyle BackColor="White" />
                                                            <FooterStyle BackColor="#CCCC99" />
                                                            <HeaderStyle BackColor="#87CEFA" Font-Bold="True" ForeColor="Black" />
                                                            <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
                                                            <RowStyle BackColor="#F7F7DE" />
                                                            <SelectedRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
                                                            <Columns>
                                                                <asp:TemplateField HeaderText="Select">
                                                                    <ItemTemplate>
                                                                        <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="False" CommandName="SEL"
                                                                            Text="SEL" CommandArgument='<%# Container.DataItemIndex %>'></asp:LinkButton>
                                                                    </ItemTemplate>
                                                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="50px" />
                                                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Top" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Campaign">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lb_item_Campaign" runat="server" Text='<%#Eval("C07CMP")%>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="80px" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Camp Seq">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lb_item_Campaign_sql" runat="server" Text='<%#Eval("C07CSQ")%>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="50px" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Price">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lb_item_Price" runat="server" Text='<%#Eval("C07PRC")%>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="80px" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Down">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lb_item_Down" runat="server" Text='<%#Eval("C07DOW")%>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="80px" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="item code">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lb_item_code" runat="server" Text='<%#Eval("T44ITM")%>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="80px" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Description">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lb_item_Desc" runat="server" Text='<%#Eval("T44DES")%>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" Wrap="false" />
                                                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="150px" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Type">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lb_item_Type" runat="server" Text='<%#Eval("T44TYP")%>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="80px" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Brand">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lb_item_Brand" runat="server" Text='<%#Eval("T44BRD")%>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="100px" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Code">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lb_item_Code44" runat="server" Text='<%#Eval("T44COD")%>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="80px" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Model">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lb_item_Model" runat="server" Text='<%#Eval("T44MDL")%>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="80px" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="Group">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lb_item_Group" runat="server" Text='<%#Eval("T44PGP")%>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="80px" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="MIN Price">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lb_item_MIN" runat="server" Text='<%#Eval("C07MIN")%>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="80px" />
                                                                </asp:TemplateField>
                                                                <asp:TemplateField HeaderText="MAX Price">
                                                                    <ItemTemplate>
                                                                        <asp:Label ID="lb_item_MAX" runat="server" Text='<%#Eval("C07MAX")%>'></asp:Label>
                                                                    </ItemTemplate>
                                                                    <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="80px" />
                                                                </asp:TemplateField>
                                                            </Columns>
                                                        </asp:GridView>
                                                    </div>
                                                </td>
                                            </tr>
                                        </table>
                                    </dx:PopupControlContentControl>
                                </ContentCollection>
                            </dx:ASPxPopupControl>
                            <br />
                            <dx1:ASPxLoadingPanel ID="ASPxLoadingPanel1" runat="server" ClientInstanceName="LoadingPanel_Step1"
                                Height="150px" Width="250px">
                            </dx1:ASPxLoadingPanel>
                        </dx:PanelContent>
                    </PanelCollection>
                </dx:ASPxRoundPanel>
            </td>
        </tr>
    </table>
</asp:Content>
