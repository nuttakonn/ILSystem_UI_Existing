<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Inquiry.ascx.cs" Inherits="ILSystem.ManageData.WorkProcess.Report.Report_Print_Sticker.Inquiry" %>
<%@ Register assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxRoundPanel" tagprefix="dx" %>
<%@ Register assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxPanel" tagprefix="dx" %>
<%@ Register assembly="DevExpress.Web.ASPxEditors.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxEditors" tagprefix="dx" %>

<%@ Register assembly="DevExpress.Web.ASPxGridView.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxGridView" tagprefix="dx" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc1" %>
<%@ Register Assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxPopupControl" TagPrefix="dx" %>

<style type="text/css">
        
select
{
    font-family: Verdana, Arial, Helvetica, sans-serif;
    font-size: 90%;
}

    .style80
    {
        height: 18px;
        width: 165px;
    }
    </style>

                    <table width="100%">
                        <tr>
                            <td align="center" style="text-align: center">
                <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" 
                    CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua" 
                    GroupBoxCaptionOffsetY="-28px" 
                    SpriteCssFilePath="~/App_Themes/Aqua/{0}/sprite.css" Width="100%" 
                    Height="136px" style="text-align: left">
                    <ContentPaddings Padding="14px" />
<ContentPaddings Padding="14px"></ContentPaddings>
                    <HeaderTemplate>
                        Report print sticker contract
                    </HeaderTemplate>
                    <PanelCollection>
<dx:PanelContent ID="PanelContent1" runat="server" SupportsDisabledAttribute="True">
    <table style="border: thin dotted #CCCCCC; width: 100%">
        
        <tr>
            <td style="text-align: left; height: 18px;"> 
               
                <asp:Label ID="Label2" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Date From :" Width="130px"></asp:Label>
            </td>
            <td align="left" style="width:800px">
                <table width="45%">
                    <tr>
                        <td style="width:15%;" >
                            <asp:TextBox ID="txt_DateF" runat="server" Width="92px" ></asp:TextBox>
                            <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Enabled="True" 
                                Format="dd/MM/eeee" PopupButtonID="ImageButton1" 
                                TargetControlID="txt_DateF">
                            </cc1:CalendarExtender>
                            <asp:ImageButton ID="ImageButton1" runat="server" ImageAlign="Bottom" ImageUrl="~/Images/CalendarBtn.gif" />
                        </td>
                        <td style="width:2%" align="left">To</td>
                        <td style="width:17%" align="center">
                           <asp:TextBox ID="txt_DateT" runat="server" Width="92px" ></asp:TextBox>
                            <cc1:CalendarExtender ID="CalendarExtender2" runat="server" Enabled="True" 
                                Format="dd/MM/eeee" PopupButtonID="ImageButton2" 
                                TargetControlID="txt_DateT">
                            </cc1:CalendarExtender>
                            <asp:ImageButton ID="ImageButton2" runat="server" ImageAlign="Bottom" ImageUrl="~/Images/CalendarBtn.gif" />
                        </td>
                    </tr>
                </table>
            </td>
            <td style="text-align: left; height: 18px;">
                &nbsp;
            </td>
            <td style="text-align: left; height: 18px;">
                &nbsp;</td>
        </tr>
        <tr>
            <td style="text-align: left; height: 18px;"> 
                <asp:Label ID="Label32" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Branch :" Width="150px"></asp:Label>
            </td>
            <td align="left" style="width:850px">
                <div style="float:left; ">
                <asp:DropDownList ID="dd_brn" runat="server" Width="300px">
                </asp:DropDownList>
                </div>
                <div style="float:right">
                    <dx:ASPxButton ID="btn_refresh" runat="server" RenderMode="Link" Text="Refresh Branch"
                    Width="130px" Height="15px" AutoPostBack="true" ImagePosition="Right" 
                        Image-Url="~/Images/refresh.png" Image-Height="15" Image-Width="15" 
                        OnClick="btnLinkImageAndText_Click">
                                         
                        <Image Height="15px" Url="~/Images/refresh.png" Width="15px">
                        </Image>
                                         
                    </dx:ASPxButton>
               </div>
               
            </td>
            <td style="text-align: left; height: 18px;">&nbsp;</td>
            <td style="text-align: left; height: 18px;">
                &nbsp;</td>
        </tr>
        <tr>
            <td style="text-align: left; height: 18px;"> 
                <asp:Label ID="Label8" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Report Type :" Width="150px"></asp:Label>
            </td>
            <td align="left" style="width:850px">
                <div style="float:left; ">
                <asp:DropDownList ID="dd_type" runat="server" Width="300px">
                    <asp:ListItem Text="Contract" Value="1">
                    </asp:ListItem>
                     <asp:ListItem Text="Application" Value="2">
                    </asp:ListItem>
                     <asp:ListItem Text="Custodian" Value="3">
                    </asp:ListItem>
                     <asp:ListItem Text="Copy" Value="4">
                    </asp:ListItem>
                </asp:DropDownList>
                </div>
               
            </td>
            <td style="text-align: left; height: 18px;">&nbsp;</td>
            <td style="text-align: left; height: 18px;">
                &nbsp;</td>
        </tr>
        <tr>
            <td style="text-align: left; height: 18px;"> 
              &nbsp;
            </td>
            <td align="left" style="width:850px">
               <%-- <asp:CheckBox ID="cb_Transfer" runat="server" Text="Transfer file for sticker" /> &nbsp;
                <asp:CheckBox ID="cb_book" runat="server" Text="Report new contract by booking date" />--%>
                <asp:RadioButtonList ID="Rb_transfer" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem Value="T" Text="Transfer file for sticker" Selected="True"></asp:ListItem>
                    <asp:ListItem Value="R" Text="Report new contract by booking date"></asp:ListItem>
                </asp:RadioButtonList>
            </td>
            <td style="text-align: left; height: 18px;">&nbsp;</td>
            <td style="text-align: left; height: 18px;">
                &nbsp;</td>
        </tr>


        <tr>
            <td style="text-align: left; height: 18px;"> 
            </td>
            <td align="left" style="width:850px">
            
              
                <div style="float:left">&nbsp;&nbsp;</div>  
                <div style="float:left">

                <div style="display:none;">
            
                <asp:Button ID="B_confirm" runat="server" Height="24px" 
                    OnClick="B_confirm_Click" 
                        Text="Confirm" 
                    Width="74px" />
                    
                </div>
                    <asp:Button ID="B_confirm_show" runat="server" Height="24px" 
                        OnClick="B_confirm_Click" 
                        OnClientClick="javascript:return CheckRemarkLength(this);" 
                        Text="Preview" Width="135px" BackColor="#87CEFA" BorderColor="#87CEFA" ForeColor="#0040FF" BorderStyle="Outset" />
                  
                        <script type="text/javascript">
                            function CheckRemarkLength(me) {
                                me.disabled = true;
                                btn = document.getElementById('<%= B_confirm.ClientID%>');
                                btn.click();
                                return false;
                            }
                        </script>
                        &nbsp;
                    <%--<dx:ASPxButton ID="btnReset" runat="server" CausesValidation="False" 
                    CssFilePath="~/App_Themes/RedWine/{0}/styles.css" CssPostfix="RedWine" 
                    SpriteCssFilePath="~/App_Themes/RedWine/{0}/sprite.css" 
                    OnClick="btnReset_Click" Text="Reset" Width="120px">
                    </dx:ASPxButton>--%>
                    <asp:Button ID="btnReset" runat="server" Height="24px" 
                    OnClick="btnReset_Click" Text="Reset" 
                    Width="135px" BackColor="#87CEFA" BorderColor="#87CEFA" ForeColor="#0040FF" BorderStyle="Outset" />
                </div>           
            </td>
            <td style="text-align: left; height: 18px;">
                &nbsp;
            </td>
            <td style="text-align: left; height: 18px;">
                &nbsp;</td>
        </tr>
        <tr>
            <td style="text-align: left; height: 18px;" colspan="4">
                <dx:ASPxLabel ID="lblMsg" runat="server" Font-Bold="True" Font-Size="Medium" 
                    ForeColor="Red">
                </dx:ASPxLabel>
            </td>
            
        </tr>
        <tr>
            <td style="text-align: left; " class="style80">
                &nbsp;</td>
            <td  style="text-align: left; ">
                
            </td>
            <td style="text-align: left;">
                
            </td>
            <td style="text-align: left; height: 18px;">
                &nbsp;</td>
        </tr>
    </table>
    
    
                        <br />
                         <dx:ASPxPopupControl ID="PopupAfterSave" ClientInstanceName="PopupAfterSave"
            runat="server" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="TopSides"
            HeaderText="After Save"  AllowDragging="True" 
        AutoUpdatePosition="True" Modal="True" Width="450px" 
        CssFilePath="~/App_Themes/BlackGlass/{0}/styles.css" CssPostfix="BlackGlass" 
        SpriteCssFilePath="~/App_Themes/BlackGlass/{0}/sprite.css" EnableHierarchyRecreation="True">                        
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
                <dx:PopupControlContentControl ID="PopupControlContentControl6" runat="server" 
                    SupportsDisabledAttribute="True">
                    <table width="100%" align="center" >
                        <tr>
                            <td align="center">
                                <dx:ASPxLabel ID="lblMsgTH_AfterSave" runat="server" Font-Names="Tahoma" 
                                    Font-Size="Small" Style="color: #CC0000"></dx:ASPxLabel>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <dx:ASPxLabel ID="lblMsgEN_AfterSave" runat="server" Font-Names="Tahoma" 
                                    Font-Size="Small" Style="color: #800000"></dx:ASPxLabel>
                            </td>
                        </tr>
                    </table>
                    <br />
                    <br />
                    <br /><br />
                    <table width="100%" align="center">
                        <tr>                            
                            <td align="center" >
                                <dx:ASPxButton ID="btnCloseAfterSave" runat="server" Text="OK" Width="100px" 
                                    ClientInstanceName="btnCloseAfterSave" >
                                    <ClientSideEvents Click="function(s, e) { PopupAfterSave.Hide();}" />
<ClientSideEvents Click="function(s, e) { PopupAfterSave.Hide();}"></ClientSideEvents>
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