<%@ Page Title="" Language="C#" MasterPageFile="~/ManageData/MasterSite/ChgManage_BlankSite.Master" AutoEventWireup="true" CodeBehind="Resend_bureau.aspx.cs" Inherits="ManageData_WorkProcess_Resend_bureau" %>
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
<%@ Register assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxLoadingPanel" tagprefix="dx1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="phContents" Runat="Server">
<script type="text/javascript" src='<%=ResolveUrl("~/Js/shortcut.js")%>' ></script>
<script  type="text/javascript"  src='<%=ResolveUrl("~/Js/ProtectJs.js")%>' ></script>
    

    <table style="width: 100%">
        <tr>
            <td style="text-align: left; width: 100%; height: 100%;">
                <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" 
                    CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua" 
                    GroupBoxCaptionOffsetY="-28px" 
                    SpriteCssFilePath="~/App_Themes/Aqua/{0}/sprite.css" Width="100%" 
                    Height="136px">
                    <ContentPaddings Padding="5px" />
                   
<ContentPaddings Padding="5px"></ContentPaddings>
                   
                    <HeaderTemplate>
                        Resend Bureau
                    </HeaderTemplate>
                    <PanelCollection>
<dx:PanelContent runat="server" SupportsDisabledAttribute="True">
    
    <table width="100%">
        <tr>
            <td style="text-align: left; font-family: Tahoma; font-size: small; width:100px;height:24px;">
                 <asp:Button ID="btn_refresh" runat="server" BackColor="#66CCFF" Height="24px" 
                     Text="Refresh" Width="70px" OnClick="btn_refresh_Click" />
            </td>
             <td style="text-align: left; font-family: Tahoma; font-size: small; width:600px;height:24px;" >
                &nbsp; 
                 <asp:Label ID="lb_msg" runat="server" Font-Bold="True" Font-Size="Medium" width="600px" ></asp:Label>
             </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; width:100px;height:24px;">
               &nbsp; 
            </td>
             <td style="text-align: left; font-family: Tahoma; font-size: small; width:400px;height:24px;" colspan="2" >
                &nbsp; 
             </td>
             <td style="text-align: left; font-family: Tahoma; font-size: small; width:200px;height:24px;">   
                 &nbsp;</td>
        </tr>
    </table>
    <br/>
    <asp:Panel ID="pn_cust" ScrollBars="Vertical" runat="server" Height="100%">
        <asp:GridView ID="gv_cust" runat="server" AutoGenerateColumns="False" BackColor="White"  
        BorderColor="#DEDFDE" BorderStyle="Solid" BorderWidth="1px" CellPadding="4" 
        EnableModelValidation="True" ForeColor="Black"  GridLines="Vertical" Width="95%" 
        EmptyDataText="No records found" OnRowCommand="gv_cust_RowCommand" >
        <emptydatarowstyle backcolor="#D4668D" forecolor="#FFFFFF" Font-Bold="true" HorizontalAlign="center"/>
        <AlternatingRowStyle BackColor="White" />
        <FooterStyle BackColor="#CCCC99" />
        <HeaderStyle BackColor="#87CEFA" Font-Bold="True" ForeColor="Black" />
        <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
        <RowStyle BackColor="#F7F7DE" />
        <SelectedRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
        <Columns>
            <asp:TemplateField HeaderText="Select">
                <ItemTemplate>
                    <asp:LinkButton ID="LinkButton_Sel" runat="server" CausesValidation="False" 
                            CommandName="Sel" Text="Resend" CommandArgument='<%# Container.DataItemIndex %>'></asp:LinkButton>
                </ItemTemplate>
                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="50px" />
                <ItemStyle HorizontalAlign="Center" VerticalAlign="Top" />
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Branch">
                <ItemTemplate>
                    <asp:Label ID="lb_Branch" runat="server" Text='<%#Eval("brname")%>' ></asp:Label>
                </ItemTemplate>
                <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"  />
            </asp:TemplateField>
            <asp:TemplateField HeaderText="App No">
                <ItemTemplate>
                    <asp:Label ID="lb_AppNo" runat="server" Text='<%#Eval("g76apn")%>' ></asp:Label>
                </ItemTemplate>
                <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
            </asp:TemplateField> 
            <asp:TemplateField HeaderText="ID Card">
                <ItemTemplate>
                    <asp:Label ID="lb_ID" runat="server" Text='<%#Eval("g76idn")%>' ></asp:Label>
                </ItemTemplate>
                <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
            </asp:TemplateField> 
            <asp:TemplateField HeaderText="Name">
                <ItemTemplate>
                    <asp:Label ID="lb_name" runat="server" Text='<%#Eval("m00tnm")%>' ></asp:Label>
                </ItemTemplate>
                <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Surname">
                <ItemTemplate>
                    <asp:Label ID="lb_Surname" runat="server" Text='<%#Eval("m00tsn")%>' ></asp:Label>
                </ItemTemplate>
                <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
            </asp:TemplateField>  
            <asp:TemplateField HeaderText="App Date">
                <ItemTemplate>
                    <asp:Label ID="lb_AppDate" runat="server" Text='<%#Eval("appdate")%>' ></asp:Label>
                </ItemTemplate>
                <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
            </asp:TemplateField> 
            <asp:TemplateField Visible="false">
                <ItemTemplate>
                    <asp:Label ID="lb_brn_code" runat="server" Text='<%#Eval("g76brn")%>' ></asp:Label>
                    <asp:Label ID="lb_csn" runat="server" Text='<%#Eval("m00csn")%>' ></asp:Label>
                    <asp:Label ID="lb_bdt" runat="server" Text='<%#Eval("m00bdt")%>' ></asp:Label>
                    <asp:Label ID="lb_gnb2td" runat="server" Text='<%#Eval("gnb2td")%>' ></asp:Label>
                    <asp:Label ID="lb_ebc" runat="server" Text='<%#Eval("m00ebc")%>' ></asp:Label>
                </ItemTemplate>
            
                <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
            </asp:TemplateField>                                              
    </Columns>
    </asp:GridView>
</asp:Panel>
<br/>
                                   
    <asp:HiddenField ID="hid_brn" runat="server" />
    <asp:HiddenField ID="hid_appNo" runat="server" />
    <asp:HiddenField ID="hid_nameCust" runat="server" />
    <asp:HiddenField ID="hid_IDCust" runat="server" />
                                        
                        <br />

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
                                <dx:ASPxLabel ID="lblConfirmMsgEn" runat="server" Font-Names="Tahoma" 
                                    Font-Size="Small" Style="color: #800000"></dx:ASPxLabel>
                            </td>
                        </tr>
                       
                    </table>
                    <br />
                    <asp:HiddenField ID="HiddenField1" runat="server" />
                  
                    <br />
                    
                    <br /><br />
                    <table width="100%" align="center">
                        <tr>                            
                            <td align="right" width="50%" >
                                <dx:ASPxButton ID="btnConfirmSave" runat="server" Text="OK" Width="100px" 
                                    OnClick="btnConfirmSave_Click" >
<ClientSideEvents Click="function(s, e) { LoadingPanel.Show();PopupConfirmSave.Hide(); }"></ClientSideEvents>
                                </dx:ASPxButton>
                            </td>
                            <td align="left" width="50%" >
                                <dx:ASPxButton ID="btnConfirmCancel" runat="server" Text="Cancel" Width="100px" 
                                    OnClick="btnConfirmCancel_Click" >
                                    <ClientSideEvents Click="function(s, e) { PopupConfirmSave.Hide(); }" />
<ClientSideEvents Click="function(s, e) { PopupConfirmSave.Hide();}"></ClientSideEvents>
                                </dx:ASPxButton>
                            </td>                            
                        </tr>
                    </table>
                </dx:PopupControlContentControl>
            </ContentCollection>
        </dx:ASPxPopupControl>
      <dx1:ASPxLoadingPanel ID="ASPxLoadingPanel1" runat="server" 
          ClientInstanceName="LoadingPanel" Height="150px" Width="250px">
      </dx1:ASPxLoadingPanel>
    

   
                        </dx:PanelContent>
</PanelCollection>
                </dx:ASPxRoundPanel>

            </td>
            </tr>
        </table>
</asp:Content>


