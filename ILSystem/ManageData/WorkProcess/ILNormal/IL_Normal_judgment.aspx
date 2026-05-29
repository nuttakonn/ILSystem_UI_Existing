<%@ Page Title="" Language="C#" MasterPageFile="~/ManageData/MasterSite/ChgManage_BlankSite.Master" AutoEventWireup="true" CodeBehind="IL_Normal_judgment.aspx.cs" Inherits="ManageData_WorkProcess_ILNormal" Async="true"  %>
<%@ Register src="~/ManageData/WorkProcess/UserControl/UC_Verify_Call.ascx" TagName="UC_VerifyCall" TagPrefix="uc1" %> 
<%@ Register src="~/ManageData/WorkProcess/UserControl/UC_Product_Search.ascx" TagName="UC_Product" TagPrefix="uc2" %> 
<%@ Register src="~/ManageData/WorkProcess/UserControl/UC_Judgment.ascx" TagName="UC_Judgment" TagPrefix="uc3" %> 
<%@ Register src="~/ManageData/WorkProcess/UserControl/UC_TCL.ascx" TagName="UC_TCL" TagPrefix="uc4" %> 
<%@ Register Assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxPopupControl" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxSplitter" TagPrefix="dx" %>

<%@ Register assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxRoundPanel" tagprefix="dx" %>
<%@ Register assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxPanel" tagprefix="dx" %>

<%@ Register assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxTabControl" tagprefix="dx" %>
<%@ Register assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxClasses" tagprefix="dx" %>

<%@ Register assembly="DevExpress.Web.ASPxGridView.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxGridView" tagprefix="dx" %>
<%@ Register assembly="DevExpress.Web.ASPxEditors.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxEditors" tagprefix="dx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<%@ Register Assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxLoadingPanel" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxCallbackPanel" TagPrefix="dx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="phContents" Runat="Server">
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
            <td style="text-align: left; width: 100%; height: 23px;">
                <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" 
                    CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua" 
                    GroupBoxCaptionOffsetY="-28px" 
                    SpriteCssFilePath="~/App_Themes/Aqua/{0}/sprite.css" Width="100%" 
                    Height="136px">
                    <ContentPaddings Padding="5px" />
                   
<ContentPaddings Padding="5px"></ContentPaddings>
                   
                    <HeaderTemplate>
                        <span style="font-size: small"><asp:Label ID="lb_header" Font-Bold="true" Font-Size="Medium" runat="server" Text="Step 2/Interview"></asp:Label>
                           
                        </span>
                    </HeaderTemplate>
                    <PanelCollection>
<dx:PanelContent runat="server" SupportsDisabledAttribute="True">
    
    <table style="border: thin dotted #CCCCCC; width: 100%">
        <tr>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:194px;">
                <div style="float:left">
                    <asp:Label ID="Label4" runat="server" 
                        style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                        Text="ID Card :" Width="68px"></asp:Label>
                </div>
                <div style="float:left;">
                    <asp:Label ID="E_idcard" runat="server" ForeColor="Blue" 
                        style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                        Text="3100800600375" Width="113px"></asp:Label>
                </div>
            </td>
            <td style="width: 163px; height: 18px; width:80px;">
                <asp:Label ID="Label6" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Application No :" Width="108px"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:213px; ">
                <div style="float:left;">
                    <asp:Label ID="E_brn" runat="server" ForeColor="Blue" 
                        style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                        Width="30px"></asp:Label>
                    &nbsp;<asp:Label ID="E_appno" runat="server" ForeColor="Blue" 
                        style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                        Width="90px"></asp:Label>
                </div>
                <asp:Label ID="E_appdate" runat="server" ForeColor="Blue" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" Width="80px"></asp:Label>
            </td>
            <td style="width: 163px; height: 18px; width:41px;">
                <asp:Label ID="Label5" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" Text="CSN :" 
                    Width="38px"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:70px; ">
                <div style="float:left;">
                    <asp:Label ID="G_CSN" runat="server" ForeColor="Blue" 
                        style="font-family: Tahoma; font-size: small; font-weight: 700;" Width="50px"></asp:Label>
                </div>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:200px;">
                <div style="float:left;">
                    <asp:Label ID="Label50" runat="server" 
                        style="font-family: Tahoma; font-size: small; font-weight: 700;" Text="Name :" 
                        Width="50px"></asp:Label>
                </div>
                <div style="float:left;">
                    &nbsp;&nbsp;
                </div>
                <div style="float:left;">
                    <asp:Label ID="E_name" runat="server" ForeColor="Blue" 
                        style="font-family: Tahoma; font-size: small; font-weight: 700;"></asp:Label>
                </div>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:78px;">
                <div style="float:left;">
                    <asp:Label ID="Label3" runat="server" 
                        style="font-family: Tahoma; font-size: small; font-weight: 700;" Text="Risk :" 
                        Width="30px"></asp:Label>
                </div>
                <div style="float:left;">
                    &nbsp;&nbsp;
                </div>
                <div style="float:left;">
                    <asp:Label ID="E_risk" runat="server" ForeColor="Blue" 
                        style="font-family: Tahoma; font-size: small; font-weight: 700;"></asp:Label>
                </div>
            </td>
            <td align="right" 
                style="text-align: right; font-family: Tahoma; font-size: small; height: 18px; width:200px;">
                <div style="float:left;"> 
                    <asp:Label ID="L_message" runat="server" BackColor="Yellow" Font-Bold="True" 
                    Font-Size="Medium" ForeColor="Red" Height="18px" 
                    style="margin-left: 41px; font-size: small;"></asp:Label>
                </div>
                <div style="float:right;"> 
                <dx:ASPxButton ID="btnNote" runat="server" AutoPostBack="true" 
                                    CausesValidation="false" Width="30px"
                                 CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css" CssPostfix="Office2003Blue" 
                                 SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css" 
                                     OnClick="btnNote_Click" EnableTheming="False" Height="30px" 
                                        ImagePosition="Top" Font-Bold="True" Text="Add Note" Wrap="False">
                                     <ClientSideEvents Click="function(s, e) {
                                            Callback.PerformCallback();LoadingPanel.Show(); }">
                                     </ClientSideEvents>
                                      <Image Width="30px">
                                     </Image>
                                 </dx:ASPxButton>
                </div>

            </td>
        </tr>
    </table>
    
                <table style="width:99%;border: 1px solid #87CEFA;">
                    <tr style="border: 1px solid black; background-color:#87CEFA;">
                        <th style="text-align: center;border:1px solid black;">KEYIN</th>
                        <th style="text-align: center;border:1px solid black;">I-TYPE</th>
                        <th style="text-align: center;border:1px solid black;">I-TO</th>
                        <th style="text-align: center;border:1px solid black;">I-TH</th>
                        <th style="text-align: center;border:1px solid black;">I-TM</th>
                        <th style="text-align: center;border:1px solid black;">I-TE</th> 
                        <th style="text-align: center;border:1px solid black;">I-JUD</th>
                        <th style="text-align: center;border:1px solid black;">I-TCL</th>
                        <th style="text-align: center;border:1px solid black;">K-TYPE</th>
                        <th style="text-align: center;border:1px solid black;">K-TO</th>
                        <th style="text-align: center;border:1px solid black;">K-TH</th>
                        <th style="text-align: center;border:1px solid black;">K-TM</th>
                        <th style="text-align: center;border:1px solid black;">K-TE</th>
                        <th style="text-align: center;border:1px solid black;">K-JUD</th> 
                        <th style="text-align: center;border:1px solid black;">K-TCL</th>
                        <th style="text-align: center;border:1px solid black;"></th>
                    </tr> 
                    <tr>        
                        <td style="text-align: center;border:1px solid black;">
                            <asp:Label ID="E_keyin" runat="server" style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                            Text="xx" Width="100%"></asp:Label>
                        </td>                
                        <td style="text-align: center;border:1px solid black;">
                            <asp:Label ID="E_itype" runat="server" style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                            Text="xx" Width="100%"></asp:Label>
                        </td>
                        <td style="text-align: center;border:1px solid black;">
                             <asp:Label ID="E_ito" runat="server" style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                            Text="xx" Width="100%"></asp:Label>
                        </td>
                        <td style="text-align: center;border:1px solid black;">
                             <asp:Label ID="E_ith" runat="server" style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                            Text="xx" Width="100%"></asp:Label>
                        </td>
                        <td style="text-align: center;border:1px solid black;">
                             <asp:Label ID="E_itm" runat="server" style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                            Text="xx" Width="100%"></asp:Label>
                        </td>
                        <td style="text-align: center;border:1px solid black;">
                             <asp:Label ID="E_ite" runat="server" style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                            Text="xx" Width="100%"></asp:Label>
                        </td> 
                        <td style="text-align: center;border:1px solid black;">
                             <asp:Label ID="E_ijud" runat="server" style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                            Text="xx" Width="100%"></asp:Label>
                        </td>
                        <td style="text-align: center;border:1px solid black;">
                             <asp:Label ID="E_itcl" runat="server" style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                            Text="xx" Width="100%"></asp:Label>
                        </td>
                        <td style="text-align: center;border:1px solid black;">
                             <asp:Label ID="E_ktype" runat="server" style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                            Text="xx" Width="100%"></asp:Label>
                        </td>
                        <td style="text-align: center;border:1px solid black;">
                             <asp:Label ID="E_kto" runat="server" style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                            Text="xx" Width="100%"></asp:Label>
                        </td>
                        <td style="text-align: center;border:1px solid black;">
                             <asp:Label ID="E_kth" runat="server" style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                            Text="xx" Width="100%"></asp:Label>
                        </td>
                        <td style="text-align: center;border:1px solid black;">
                             <asp:Label ID="E_ktm" runat="server" style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                            Text="xx" Width="100%"></asp:Label>
                        </td>
                        <td style="text-align: center;border:1px solid black;">
                             <asp:Label ID="E_kte" runat="server" style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                            Text="xx" Width="100%"></asp:Label>
                        </td>
                        <td style="text-align: center;border:1px solid black;">
                             <asp:Label ID="E_kjud" runat="server" style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                            Text="xx" Width="100%"></asp:Label>
                        </td>
                        <td style="text-align: center;border:1px solid black;">
                             <asp:Label ID="E_ktcl" runat="server" style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                            Text="xx" Width="100%"></asp:Label>
                        </td>
                        <td style="text-align: left;border:1px solid black;width:70px;">
                            <dx:ASPxButton ID="btn_pending" runat="server" Text="Pending" Width="70px"  
                                            CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css" CssPostfix="Office2003Blue" 
                                            SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css" 
                                            OnClick="btn_pending_Click">
                            <ClientSideEvents Click="function(s, e) {  Callback.PerformCallback();
                                                                       LoadingPanel.Show();
                                                                     }" />
                            </dx:ASPxButton>
                              
                        </td> 
                    </tr>
                </table>           
                <dx:ASPxPageControl Width="100%" Height="100%" ID="tabDetail" runat="server" 
                    ActiveTabIndex="0" EnableHierarchyRecreation="True" 
                    CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css" CssPostfix="Office2003Blue" 
                    SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css" 
                    OnActiveTabChanged="tabDetail_ActiveTabChanged" 
                    AutoPostBack="true"   ActivateTabPageAction="Click" LoadingPanelImagePosition="Top"
                    >
                <TabPages>
                <dx:TabPage Text="View Customer" Name="View_Customer" >
                    <ActiveTabStyle BackColor="#3399FF">
                    </ActiveTabStyle>
                    <TabStyle Font-Bold="True"></TabStyle>
                        <ContentCollection>
                            <dx:ContentControl ID="ContentControl1" runat="server" SupportsDisabledAttribute="True">
                            <table width="100%">
                                <tr>
                                    <td style="width:485px;" align="left">
                                        <%--<div style="float:right;">&nbsp;&nbsp;&nbsp;</div>
                                         <div style="float:right;">
                                            <dx:ASPxButton ID="ASPxButton9" runat="server" Text="Load customer data" Width="150px" Height="18px" 
                                            CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css" CssPostfix="Office2003Blue" 
                                            SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css">
                                            </dx:ASPxButton>
                                        </div>   --%> 
                                        <div style="float:right;">
                                        </div>
                                        <dx:ASPxButton ID="btn_loadCustomer" runat="server" BackColor="#99FF99" 
                                            CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css" 
                                            CssPostfix="Office2003Blue" Font-Bold="True" Height="18px" 
                                            OnClick="btn_loadCustomer_Click" 
                                            SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css" 
                                            Text="View inquiry contract by appl No." Width="255px">
                                        </dx:ASPxButton>
                                        <asp:Label ID="L_message_loadCust" runat="server" Font-Bold="True" 
                                            Font-Size="Medium" ForeColor="Red" Height="18px"></asp:Label>
                                    </td>
                                    <td align="left" style="width:500px;">
                                        <dx:ASPxButton ID="btn_linktocsscreen" runat="server" BackColor="#FF99CC" 
                                            CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css" 
                                            CssPostfix="Office2003Blue" Font-Bold="True" Height="18px" 
                                            OnClick="btn_linktocsscreen_Click" 
                                            SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css" 
                                            Text="Link to CSScreen" Width="140px">
                                        </dx:ASPxButton>
                                        <asp:Label ID="L_message_viewcust" runat="server" Font-Bold="True" 
                                            Font-Size="Medium" ForeColor="Red" Height="18px"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width:485px;vertical-align:top" align="left">
                                        <asp:GridView ID="G_viewbyapp" runat="server" AutoGenerateSelectButton="True" 
                                            BorderStyle="Groove" CellPadding="4" ForeColor="Blue" 
                                            OnSelectedIndexChanging="G_viewbyapp_SelectedIndexChanging" PageSize="5">
                                            <AlternatingRowStyle BackColor="White" />
                                            <EditRowStyle BackColor="#2461BF" />
                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <PagerSettings FirstPageText="First" LastPageText="Last" />
                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Left" />
                                            <RowStyle BackColor="#EFF3FB" />
                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />

<SortedAscendingCellStyle BackColor="#F5F7FB"></SortedAscendingCellStyle>

<SortedAscendingHeaderStyle BackColor="#6D95E1"></SortedAscendingHeaderStyle>

<SortedDescendingCellStyle BackColor="#E9EBEF"></SortedDescendingCellStyle>

<SortedDescendingHeaderStyle BackColor="#4870BE"></SortedDescendingHeaderStyle>
                                        </asp:GridView>
                                    </td>
                                    <td align="left" style="width:500px; vertical-align:top">
                                        <asp:GridView ID="G_viewbyapp_detail" runat="server" BorderStyle="Groove" 
                                            CellPadding="4" ForeColor="#333333" AllowPaging="True" 
                                            OnPageIndexChanging="G_viewbyapp_detail_PageIndexChanging" 
                                            OnSelectedIndexChanging="G_viewbyapp_detail_SelectedIndexChanging">
                                            <AlternatingRowStyle BackColor="White" />
                                            <EditRowStyle BackColor="#2461BF" />
                                            <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                            <PagerSettings FirstPageText="First" LastPageText="Last" />
                                            <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                            <RowStyle BackColor="#EFF3FB" />
                                            <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" />
                                            <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                            <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                            <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                            <SortedDescendingHeaderStyle BackColor="#4870BE" />

<SortedAscendingCellStyle BackColor="#F5F7FB"></SortedAscendingCellStyle>

<SortedAscendingHeaderStyle BackColor="#6D95E1"></SortedAscendingHeaderStyle>

<SortedDescendingCellStyle BackColor="#E9EBEF"></SortedDescendingCellStyle>

<SortedDescendingHeaderStyle BackColor="#4870BE"></SortedDescendingHeaderStyle>
                                        </asp:GridView>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left">
                                        &nbsp;</td>
                                    <td align="left">
                                        &nbsp;</td>
                                </tr>
                                <tr>
                                    <td align="left">
                                        <dx:ASPxButton ID="btn_loadStatus" runat="server" BackColor="#99FF99" 
                                            CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css" 
                                            CssPostfix="Office2003Blue" Font-Bold="True" Height="18px" 
                                            OnClick="btn_loadStatus_Click" 
                                            SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css" 
                                            Text="View inquiry contract by Status" Width="255px">
                                        </dx:ASPxButton>
                                        <asp:Label ID="L_message_LoadStatus" runat="server" Font-Bold="True" 
                                            Font-Size="Medium" ForeColor="Red" Height="18px"></asp:Label>
                                    </td>
                                    <td align="left">
                                        &nbsp;</td>
                                </tr>
                                <tr>
                                    <td style="width:485px;vertical-align:top" align="left">
                                        <asp:GridView ID="G_viewbystatus" runat="server" 
                                            AutoGenerateSelectButton="True" BackColor="White" BorderColor="White" 
                                            BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" CellSpacing="1" 
                                            GridLines="None" OnSelectedIndexChanging="G_viewbystatus_SelectedIndexChanging" 
                                            PageSize="5">
                                            <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
                                            <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#E7E7FF" />
                                            <PagerSettings FirstPageText="First" LastPageText="Last" />
                                            <PagerStyle BackColor="#C6C3C6" ForeColor="Black" HorizontalAlign="Right" />
                                            <RowStyle BackColor="#DEDFDE" ForeColor="Black" />
                                            <SelectedRowStyle BackColor="#9471DE" Font-Bold="True" ForeColor="White" />
                                            <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                            <SortedAscendingHeaderStyle BackColor="#594B9C" />
                                            <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                            <SortedDescendingHeaderStyle BackColor="#33276A" />

<SortedAscendingCellStyle BackColor="#F1F1F1"></SortedAscendingCellStyle>

<SortedAscendingHeaderStyle BackColor="#594B9C"></SortedAscendingHeaderStyle>

<SortedDescendingCellStyle BackColor="#CAC9C9"></SortedDescendingCellStyle>

<SortedDescendingHeaderStyle BackColor="#33276A"></SortedDescendingHeaderStyle>
                                        </asp:GridView>
                                    </td>
                                    <td align="left" style="width:500px; vertical-align:top">
                                        <asp:GridView ID="G_viewbystatus_detail" runat="server" BackColor="White" 
                                            BorderColor="White" BorderStyle="Ridge" BorderWidth="2px" CellPadding="3" 
                                            CellSpacing="1" GridLines="None" AllowPaging="True" 
                                            OnPageIndexChanging="G_viewbystatus_detail_PageIndexChanging" 
                                            OnSelectedIndexChanging="G_viewbystatus_detail_SelectedIndexChanging">
                                            <FooterStyle BackColor="#C6C3C6" ForeColor="Black" />
                                            <HeaderStyle BackColor="#4A3C8C" Font-Bold="True" ForeColor="#E7E7FF" />
                                            <PagerSettings FirstPageText="First" LastPageText="Last" />
                                            <PagerStyle BackColor="#C6C3C6" ForeColor="Black" HorizontalAlign="Right" />
                                            <RowStyle BackColor="#DEDFDE" ForeColor="Black" />
                                            <SelectedRowStyle BackColor="#9471DE" Font-Bold="True" ForeColor="White" />
                                            <SortedAscendingCellStyle BackColor="#F1F1F1" />
                                            <SortedAscendingHeaderStyle BackColor="#594B9C" />
                                            <SortedDescendingCellStyle BackColor="#CAC9C9" />
                                            <SortedDescendingHeaderStyle BackColor="#33276A" />

<SortedAscendingCellStyle BackColor="#F1F1F1"></SortedAscendingCellStyle>

<SortedAscendingHeaderStyle BackColor="#594B9C"></SortedAscendingHeaderStyle>

<SortedDescendingCellStyle BackColor="#CAC9C9"></SortedDescendingCellStyle>

<SortedDescendingHeaderStyle BackColor="#33276A"></SortedDescendingHeaderStyle>
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </table>
                            </dx:ContentControl>
                        </ContentCollection>
                </dx:TabPage>
                <dx:TabPage Text="Verify Call" Name="Verify_Call" >
                    <ActiveTabStyle BackColor="#3399FF">
                    </ActiveTabStyle>
                    <TabStyle Font-Bold="True"></TabStyle>
                        <ContentCollection>
                            <dx:ContentControl ID="Content_Verify_call" runat="server" SupportsDisabledAttribute="True"> 
                                <uc1:UC_VerifyCall  ID="UC_verify" runat="server"  Visible="false"   />
                            </dx:ContentControl>
                        </ContentCollection>
                </dx:TabPage>
                <dx:TabPage Text="Judgment Form" Name="Judgment_Form" >
                    
                    <ActiveTabStyle BackColor="#3399FF">
                    </ActiveTabStyle>
                    
                    <TabStyle Font-Bold="True"></TabStyle>
                        <ContentCollection>
                            <dx:ContentControl ID="ContentControl1_" runat="server" SupportsDisabledAttribute="True">
                            <uc3:UC_Judgment ID="UC_Judgment" runat="server" Visible="false" />
                            </dx:ContentControl>
                        </ContentCollection>
                </dx:TabPage>
                <dx:TabPage Text="Product" Name="Product">
                    <ActiveTabStyle BackColor="#3399FF">
                    </ActiveTabStyle>
                    <TabStyle Font-Bold="True"></TabStyle>
                        <ContentCollection>
                            <dx:ContentControl ID="ContentControl2" runat="server" SupportsDisabledAttribute="True">
                            <uc2:UC_Product ID="UC_Product" runat="server"  Visible="false" />
                            </dx:ContentControl>
                        </ContentCollection>
                    </dx:TabPage>
                     <dx:TabPage Text="TCL" Name="TCL">
                         <ActiveTabStyle BackColor="#3399FF">
                         </ActiveTabStyle>
                    <TabStyle Font-Bold="True"></TabStyle>
                        <ContentCollection>
                            <dx:ContentControl ID="Content_TCA" runat="server" SupportsDisabledAttribute="True">
                            <uc4:UC_TCL ID="UC_TCL" runat="server" />
                                <br />                                
                            </dx:ContentControl>
                        </ContentCollection>
                    </dx:TabPage>
            </TabPages>   
                               
                    <ClientSideEvents TabClick="function(s, e) {
	
     LoadingPanel.Show();
}" />
                               
        </dx:ASPxPageControl>
               
    <br />
    <asp:TextBox ID="G_date97" runat="server" ReadOnly="True" Visible="False" 
        Width="77px"></asp:TextBox>
    <asp:TextBox ID="G_appdate" runat="server" ReadOnly="True" Visible="False" 
        Width="77px"></asp:TextBox>
    <asp:TextBox ID="G_mode" runat="server" ReadOnly="True" Visible="False" 
        Width="77px"></asp:TextBox>
               
    <asp:TextBox ID="G_birthdate" runat="server" ReadOnly="True" Visible="False" 
        Width="77px"></asp:TextBox>
               
    <asp:HiddenField ID="hid_oper_note" runat="server" />
     <asp:HiddenField ID="hid_loan_type" runat="server" />        
    <br />
      <dx:ASPxPopupControl ID="PopupMsg" ClientInstanceName="PopupMsg" ShowPageScrollbarWhenModal="true"
            runat="server" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="TopSides"
            HeaderText="Popup Msg" CloseAction="CloseButton" AllowDragging="True" 
        AutoUpdatePosition="True" Modal="True" Width="450px" 
        CssFilePath="~/App_Themes/BlackGlass/{0}/styles.css" CssPostfix="BlackGlass" 
        SpriteCssFilePath="~/App_Themes/BlackGlass/{0}/sprite.css" 
        RenderMode="Lightweight">                        
            <LoadingPanelImage Url="~/App_Themes/BlackGlass/Web/Loading.gif">
            </LoadingPanelImage>
            <ContentStyle HorizontalAlign="Left" VerticalAlign="Top">
            </ContentStyle>
            <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="15px" PaddingRight="6px" 
                PaddingTop="3px" />
<Paddings PaddingLeft="15px" PaddingTop="3px" PaddingRight="6px" PaddingBottom="6px"></Paddings>
            </HeaderStyle>
            <ContentCollection>
                <dx:PopupControlContentControl ID="PopupControlContentControl4" runat="server" SupportsDisabledAttribute="True">
                    <table width="100%" align="center" >
                        <tr>
                            <td align="center">
                                <dx:ASPxLabel ID="lblMsgTH" runat="server" Font-Names="Tahoma" Font-Size="Small" Style="color: #CC0000"></dx:ASPxLabel>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <dx:ASPxLabel ID="lblMsgEN" runat="server" Font-Names="Tahoma" Font-Size="Small" Style="color: #800000"></dx:ASPxLabel>
                            </td>
                        </tr>
                    </table>
                    <br />
                    <br />
                    <br /><br />
                    <table width="100%" align="center">
                        <tr>                            
                            <td align="center" >
                                <dx:ASPxButton ID="btnClosePopupMsg" runat="server" Text="OK" Width="100px" >
                                    <ClientSideEvents Click="function(s, e) { PopupMsg.Hide(); }" />
<ClientSideEvents Click="function(s, e) { PopupMsg.Hide(); }"></ClientSideEvents>
                                </dx:ASPxButton>
                            </td>                            
                        </tr>
                    </table>
                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl>

       

   <dx:ASPxPopupControl ID="PopupConfirmSave" ClientInstanceName="PopupConfirmSave" ShowPageScrollbarWhenModal="true"
            runat="server" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="TopSides"
            HeaderText="Confirm Save" CloseAction="CloseButton" AllowDragging="True" 
        AutoUpdatePosition="True" Modal="True" Width="450px" 
        CssFilePath="~/App_Themes/BlackGlass/{0}/styles.css" CssPostfix="BlackGlass" 
        SpriteCssFilePath="~/App_Themes/BlackGlass/{0}/sprite.css" 
        RenderMode="Lightweight">                        
            <LoadingPanelImage Url="~/App_Themes/BlackGlass/Web/Loading.gif">
            </LoadingPanelImage>
            <ContentStyle HorizontalAlign="Left" VerticalAlign="Top">
            </ContentStyle>
            <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="15px" PaddingRight="6px" 
                PaddingTop="3px" />
<Paddings PaddingLeft="15px" PaddingTop="3px" PaddingRight="6px" PaddingBottom="6px"></Paddings>
            </HeaderStyle>
            <ContentCollection>
                <dx:PopupControlContentControl ID="PopupControlContentControl5" runat="server" 
                    SupportsDisabledAttribute="True">
                    <table width="100%" align="center" >
                        <tr>
                            <td align="center">
                                <dx:ASPxLabel ID="lblConfirmMsgTH" runat="server" Font-Names="Tahoma" 
                                    Font-Size="Small" Style="color: #CC0000"></dx:ASPxLabel>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <dx:ASPxLabel ID="lblConfirmMsgEN" runat="server" Font-Names="Tahoma" 
                                    Font-Size="Small" Style="color: #800000"></dx:ASPxLabel>
                            </td>
                        </tr>
                    </table>
                    <br />
                    <asp:HiddenField ID="hid_oper" runat="server" />
                  
                    <br />
                    
                    <br /><br />
                    <table width="100%" align="center">
                        <tr>                            
                            <td align="right" width="50%" >
                                <dx:ASPxButton ID="btnConfirmSave" runat="server" Text="OK" Width="100px" 
                                    OnClick="btnConfirmSave_Click" >
                                    <ClientSideEvents Click="function(s, e) { PopupConfirmSave.Hide(); }" />
<ClientSideEvents Click="function(s, e) { PopupConfirmSave.Hide(); }"></ClientSideEvents>
                                </dx:ASPxButton>
                            </td>
                            <td align="left" width="50%" >
                                <dx:ASPxButton ID="btnConfirmCancel" runat="server" Text="Cancel" Width="100px" 
                                    OnClick="btnConfirmCancel_Click">
                                    <ClientSideEvents Click="function(s, e) { PopupConfirmSave.Hide(); }" />
<ClientSideEvents Click="function(s, e) { PopupConfirmSave.Hide();}"></ClientSideEvents>
                                </dx:ASPxButton>
                            </td>                            
                        </tr>
                    </table>
                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl> 
        
        <dx:ASPxPopupControl ID="Popup_AddNote" ClientInstanceName="Popup_AddNote" ShowPageScrollbarWhenModal="true"
            runat="server" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="TopSides"
            HeaderText="Add Note" CloseAction="CloseButton" AllowDragging="True" 
        AutoUpdatePosition="True" Modal="True" Width="900px" Height="500px" 
        CssFilePath="~/App_Themes/BlackGlass/{0}/styles.css" CssPostfix="BlackGlass" 
        SpriteCssFilePath="~/App_Themes/BlackGlass/{0}/sprite.css">                        
            <LoadingPanelImage Url="~/App_Themes/BlackGlass/Web/Loading.gif">
            </LoadingPanelImage>
            <ContentStyle HorizontalAlign="Left" VerticalAlign="Top">
            </ContentStyle>
            <HeaderStyle>
            <Paddings PaddingBottom="6px" PaddingLeft="15px" PaddingRight="6px" 
                PaddingTop="3px" />
            </HeaderStyle>
            <ContentCollection>
                <dx:PopupControlContentControl ID="PopupControlContentControl2" runat="server" SupportsDisabledAttribute="True">
                   
                    <table width="100%" align="center">
                        <tr>
                            <td align="right" class="style2" style="text-align: right; width: 100px;">
                                <asp:Label ID="Label1" runat="server" 
                                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                                    Text="Action code:" Width="100px"></asp:Label>
                            </td>
                            <td class="style6" style="text-align: left;">
                                <div style="float:left">
                                    <dx:ASPxComboBox ID="dd_ActionCode" runat="server" dropdownrows="15" 
                                    dropdownstyle="DropDown" incrementalfilteringmode="StartsWith"  
                                    backcolor="#FFFFC4" valuetype="System.String" width="300px">
                                    </dx:ASPxComboBox>
                                </div>
                                <div style="float:right">
                                     <dx:ASPxButton ID="btn_refresh" runat="server" RenderMode="Link" Text="Refresh code"
                                        Width="120px" Height="15px" AutoPostBack="true" ImagePosition="Right" 
                                         Image-Url="~/Images/refresh.png" Image-Height="15" Image-Width="15" 
                                         OnClick="btnLinkImageAndText_Click">
                                         
                                         <Image Height="15px" Url="~/Images/refresh.png" Width="15px">
                                         </Image>
                                         
                                     </dx:ASPxButton>
                                </div>
                            </td>
                        </tr>
                        <tr>
                            <td align="right" class="style2" style="text-align: right; width: 100px;">
                                <asp:Label ID="Label2" runat="server" 
                                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                                    Text="Result code:" Width="100px"></asp:Label>
                            </td>
                            <td class="style6" style="text-align: left;">
                                <div style="float:left">
                                  <dx:ASPxComboBox ID="dd_ResCode" runat="server"  dropdownrows="15" 
                                    dropdownstyle="DropDown" incrementalfilteringmode="StartsWith"   
                                    backcolor="#FFFFC4" valuetype="System.String" width="300px">
                                    </dx:ASPxComboBox>
                                </div>
                            </td>
                          
                        </tr>
                        <tr>
                            <td align="right" class="style2" style="text-align: right; width: 100px;">
                                &nbsp;
                            </td>
                            <td class="style6" style="text-align: left;">
                               <div style="float:left">
                                    <dx:ASPxMemo ID="txt_memoReason" runat="server" Width="500px" Height="80px">
                                    </dx:ASPxMemo>
                               </div>
                            </td>
                        </tr>
                        <tr>         
                           <td align="left">
                                &nbsp;
                           </td>                   
                            <td align="left">
                                <div style="float:left">
                                    <dx:ASPxButton ID="btn_saveNote" runat="server" Text="OK" Width="100px" AutoPostBack="true" 
                                         OnClick="btn_saveNote_Click" >
                                         <ClientSideEvents Click="function(s, e) { 
                                                                       LoadingPanel.Show();
                                                                     }" />
                                    </dx:ASPxButton>
                                </div>
                                <div style="float:left">&nbsp;&nbsp;</div>
                                <div style="float:left">
                                    <dx:ASPxButton ID="btn_cancel_Save" runat="server" Text="Cancel" Width="100px" AutoPostBack="true" 
                                        CausesValidation="false" OnClick="btn_cancel_Save_Click">

                                    </dx:ASPxButton>
                                </div>
                                <div style="float:left">
                                    &nbsp;&nbsp;
                                    <asp:Label ID="lblMsg" runat="server" ForeColor="red" Font-Bold="true" 
                                        Width="300px"></asp:Label>
                                </div>
                                
                            </td>                            
                        </tr>
                        <tr>                            
                            <td align="center" colspan="2" >
                              <asp:GridView ID="gvNote" runat="server" AutoGenerateColumns="False" 
                               BackColor="White" BorderColor="#DEDFDE" BorderStyle="Solid" BorderWidth="1px" 
                               CellPadding="4" EnableModelValidation="True" ForeColor="Black" 
                               GridLines="Vertical" Width="100%" AllowPaging="True" 
                                EmptyDataText="No records found" 
                                    OnPageIndexChanging="gvNote_PageIndexChanging">
                                                    <emptydatarowstyle backcolor="#D4668D" forecolor="#FFFFFF" Font-Bold="true" HorizontalAlign="center"/>
                                                    <AlternatingRowStyle BackColor="White" />
                                                    <FooterStyle BackColor="#CCCC99" />
                                                    <HeaderStyle BackColor="#87CEFA" Font-Bold="True" ForeColor="Black" />
                                                    <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
                                                    <RowStyle BackColor="#F7F7DE" />
                                                    <SelectedRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
                                                    <Columns>
                                                          <asp:TemplateField HeaderText="Note date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_M38DAT" runat="server" Text='<%#Eval("M38DAT_")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                             <ItemStyle HorizontalAlign = "Left" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="80px" />
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Note time">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_M38TIM" runat="server" Text='<%#Eval("M38TIM")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Left" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="80px"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Note By">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_M38USR" runat="server" Text='<%#Eval("M38USR")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Left" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="80px"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Action code">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_M38ACD" runat="server" Text='<%#Eval("M38ACD")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Left" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="80px"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Result code">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_M38RCD" runat="server" Text='<%#Eval("M38RCD")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Left" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="100px"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Description">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_M38DES" runat="server" Text='<%#Eval("M38DES")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Left" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="600px"/>
                                                          </asp:TemplateField>
                                                    </Columns>
                                                 </asp:GridView>
                            </td>                            
                        </tr>
                    </table>
                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl>    

        
        
       <dx:ASPxCallbackPanel ID="ASPxCallback1" runat="server" ClientInstanceName="Callback"  >
        <ClientSideEvents EndCallback="function(s, e) { LoadingPanel.Hide(); }"></ClientSideEvents>
            <PanelCollection>
                <dx:PanelContent runat="server" SupportsDisabledAttribute="True"></dx:PanelContent>
            </PanelCollection>
    </dx:ASPxCallbackPanel>
    <dx:ASPxLoadingPanel ID="ASPxLoadingPanel1" ClientInstanceName="LoadingPanel" runat="server" Width="250px" Height="150px"   
    CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua" SpriteCssFilePath="~/App_Themes/Aqua/{0}/sprite.css" >
    </dx:ASPxLoadingPanel>
    

   
                        </dx:PanelContent>
</PanelCollection>
                </dx:ASPxRoundPanel>

            </td>
            </tr>
        </table>
</asp:Content>
