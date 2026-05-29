<%@ Page Title="" Language="C#" MasterPageFile="~/ManageData/MasterSite/ChgManage_BlankSite.Master" Async="true"  AutoEventWireup="true" CodeBehind="IL_List_Interview.aspx.cs" Inherits="ManageData_WorkProcess_ChangeData_Received_Case" %>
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
<asp:Content ID="Content1" ContentPlaceHolderID="phContents" Runat="Server">
    <script type="text/javascript" src='<%=ResolveUrl("~/Js/shortcut.js")%>' ></script>
    <script type="text/javascript">
    // <![CDATA[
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
                        <span style="font-size: small">IL interview customer list</span>
                    </HeaderTemplate>
                    <PanelCollection>
<dx:PanelContent runat="server" SupportsDisabledAttribute="True">
      <table style="border: thin dotted #CCCCCC; width: 100%">
        <tr>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:106px;">
               <div style="float:left">
                    <asp:Label ID="Label1" runat="server" 
                     style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                     Text="ID Card :"></asp:Label>
               </div>
            </td>
            <td align="left" 
                style="font-family: Tahoma; font-size: small; height: 18px;width:138px;">
                <dx:ASPxTextBox ID="E_idno" runat="server" Height="24px" Width="120px">
                    <MaskSettings AllowMouseWheel="False" Mask="9999999999999" />
                </dx:ASPxTextBox>
            </td>
            <td style="width: 163px; height: 18px; width:36px;">
                <asp:Label ID="Label5" runat="server" 
                style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                Text="App No. :" Width="65px"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:212px; ">
                <dx:ASPxTextBox ID="E_appno" runat="server" Height="24px" Width="150px">
                    <MaskSettings AllowMouseWheel="False" Mask="9999999999" />
                </dx:ASPxTextBox>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:84px;">
                <asp:Label ID="Label8" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Status :"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:250px;">
                <dx:ASPxComboBox ID="D_status" runat="server" DropDownRows="15" 
                    SelectedIndex="0" TabIndex="3" ValueType="System.String" Width="200px">
                    <Items>
                        <dx:ListEditItem Selected="True" Text="All Status" Value="All Status" />
                        <dx:ListEditItem Text="Interview Process" Value="Interview Process" />
                        <dx:ListEditItem Text="PD11 : เอกสาร Consent ไม่สมบูรณ์" Value="PD11" />
                        <dx:ListEditItem Text="PD08 : ขอเอกสารเพิ่มเติมจากลูกค้า" Value="PD08" />
                        <dx:ListEditItem Text="PD19 : Waiting Judgment Step1" Value="PD19" />
                    </Items>
                </dx:ASPxComboBox>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px; width:200px;">
                <dx:ASPxButton ID="btn_search" runat="server" 
                    CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css" 
                    CssPostfix="Office2003Blue" Height="18px" OnClick="btn_search_Click" 
                    SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css" Text="Search" 
                    Width="100px">
                </dx:ASPxButton>
            </td> 
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px; width:200px;">
                <dx:ASPxButton ID="btn_clear" runat="server" 
                    CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css" 
                    CssPostfix="Office2003Blue" Height="18px" OnClick="btn_clear_Click" 
                    SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css" Text="Clear" 
                    Width="100px">
                </dx:ASPxButton>
            </td>
        </tr>
          <tr>
              <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;" 
                  colspan="7">
                  <div style="float:left">
                  </div>
                  <asp:Label ID="E_error" runat="server" Font-Bold="True" Font-Size="Medium" 
                      ForeColor="Red" Height="18px"></asp:Label>
              </td>
              <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;">
                  &nbsp;</td>
          </tr>
    </table>
    <asp:GridView ID="GridView1" runat="server" BorderStyle="Groove" 
                                CellPadding="4" EnableModelValidation="True" ForeColor="#333333" 
                                AllowPaging="True" AutoGenerateSelectButton="True" 
          OnPageIndexChanging="GridView1_PageIndexChanging" 
          OnSelectedIndexChanging="GridView1_SelectedIndexChanging" 
          OnRowDataBound="GridView1_RowDataBound" PageSize="15"    
                                >
                                <AlternatingRowStyle BackColor="White" />
                                <EditRowStyle BackColor="#2461BF" />
                                <FooterStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                <HeaderStyle BackColor="#507CD1" Font-Bold="True" ForeColor="White" />
                                <PagerSettings FirstPageText="First" LastPageText="Last" />
                                <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Center" />
                                <RowStyle BackColor="#EFF3FB" />
                               
                                <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333"  />
                                    <SortedAscendingCellStyle BackColor="#F5F7FB" />
                                <SortedAscendingHeaderStyle BackColor="#6D95E1" />
                                <SortedDescendingCellStyle BackColor="#E9EBEF" />
                                <SortedDescendingHeaderStyle BackColor="#4870BE" />

                                 </asp:GridView>
    
             
            
                      
           
         
                       
              
                      
                    
                                
                                
                                               
              
             
               
                                                    
                                                    
                                              
                     
       
         
        
           
         

              
    
    <br />
    

   
                        </dx:PanelContent>
</PanelCollection>
                </dx:ASPxRoundPanel>

            </td>
            </tr>
        </table>
</asp:Content>
