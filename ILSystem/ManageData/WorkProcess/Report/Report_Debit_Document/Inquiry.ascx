<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Inquiry.ascx.cs" Inherits="ILSystem.ManageData.WorkProcess.Report.Report_Debit_Document.Inquiry1" %>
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
                        รายการนำส่งหนังสือขอให้หักบัญชีเงินฝาก
                    </HeaderTemplate>
                    <PanelCollection>
<dx:PanelContent ID="PanelContent1" runat="server" SupportsDisabledAttribute="True">
    <table style="border: thin dotted #CCCCCC; width: 100%">
        
        <tr>
            <td style="text-align: left; height: 18px;"> 
               
                <asp:Label ID="Label2" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Booking Date From :" Width="130px"></asp:Label>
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
                    <dx:ASPxButton ID="btn_refresh" runat="server" RenderMode="Link" Text="Refresh code"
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
                <asp:Label ID="Label34" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Bank code :" Width="150px"></asp:Label>
            </td>
            <td align="left" style="width:850px">
                <div style="float:left; ">
                </div>
                <asp:DropDownList ID="dd_Debit" runat="server" Width="300px">
                </asp:DropDownList>
            </td>
            <td style="text-align: left; height: 18px;">
                &nbsp;</td>
            <td style="text-align: left; height: 18px;">
                &nbsp;</td>
        </tr>
        <tr>
            <td style="text-align: left; height: 18px;">
            </td>
            <td align="left" style="width:850px">
                <div style="float:left">
                   <asp:Button ID="B_print_report" runat="server" BackColor="LightSkyBlue" 
                        BorderColor="LightSkyBlue" BorderStyle="Outset" ForeColor="#0040FF" 
                        Height="24px" OnClick="B_confirm_Click" 
                        Text="Preview Report" 
                        Width="135px" /></div>
                <div style="float:left">
                    &nbsp;&nbsp;</div>
                <div style="float:left">
                    <div style="display:none;">
                        <asp:Button ID="B_confirm" runat="server" Height="24px" 
                            OnClick="B_confirm_Click" Text="Confirm" Width="74px" />
                    </div>
                    <asp:Button ID="B_confirm_show" runat="server" BackColor="LightSkyBlue" 
                        BorderColor="LightSkyBlue" BorderStyle="Outset" ForeColor="#0040FF" 
                        Height="24px" OnClick="B_confirm_show_Click" 
                        Text="Print Preview" 
                        Width="135px" />
                    <script type="text/javascript">

                            function CheckRemarkLength(me) {
                                me.disabled = true;
                                btn = document.getElementById('');
                                btn.click();
                                return false;
                            }
                        </script>
                    &nbsp;
                    <asp:Button ID="btnReset" runat="server" BackColor="LightSkyBlue" 
                        BorderColor="LightSkyBlue" BorderStyle="Outset" ForeColor="#0040FF" 
                        Height="24px" OnClick="btnReset_Click" Text="Reset" Width="135px" />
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
       
    </table>
    <br />
    <asp:GridView ID="gv_cust" runat="server" AutoGenerateColumns="False" BackColor="White" PageSize="15" 
    BorderColor="#DEDFDE" BorderStyle="Solid" BorderWidth="1px" CellPadding="4" 
    EnableModelValidation="True" ForeColor="Black"  GridLines="Vertical" Width="99%"  
    EmptyDataText="No records found" >
    <emptydatarowstyle backcolor="#D4668D" forecolor="#FFFFFF" Font-Bold="true" HorizontalAlign="center"/>
    <AlternatingRowStyle BackColor="White" />
    <FooterStyle BackColor="#CCCC99" />
    <HeaderStyle BackColor="#87CEFA" Font-Bold="True" ForeColor="Black" />
    <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
    <RowStyle BackColor="#F7F7DE" />
    <SelectedRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
    <Columns>
        <asp:TemplateField HeaderText="ลำดับที่">
            <ItemTemplate>
                <asp:Label ID="lb_Status" runat="server" Text='<%# Container.DataItemIndex + 1 %>' ></asp:Label>
            </ItemTemplate>
            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"  />
        </asp:TemplateField>
        <asp:TemplateField HeaderText="เลขที่บัญชี">
            <ItemTemplate>
                <asp:Label ID="lb_accNo" runat="server" Text='<%#Eval("p1pano")%>' ></asp:Label>
            </ItemTemplate>
            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="ลำดับที่สำหรับธนาคารกรอก">
            <ItemTemplate>
                <asp:Label ID="lb_bank_" runat="server" Text='<%#Eval("bank_")%>' ></asp:Label>
            </ItemTemplate>
            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
        </asp:TemplateField>   
        <asp:TemplateField HeaderText="เลขที่อ้างอิง">
            <ItemTemplate>
                <asp:Label ID="lb_cont" runat="server" Text='<%#Eval("m00ebc1")%>' ></asp:Label>
            </ItemTemplate>
            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
        </asp:TemplateField>   
         <asp:TemplateField HeaderText="ชื่อ-นามสกุลเจ้าของบัญชี">
            <ItemTemplate>
                <asp:Label ID="lb_name" runat="server" Text='<%#Eval("name_")%>' ></asp:Label>
            </ItemTemplate>
            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
        </asp:TemplateField>   
        <asp:TemplateField HeaderText="สาขาเจ้าของบัญชี">
            <ItemTemplate>
                <asp:Label ID="lb_Bank" runat="server" Text='<%#Eval("gnb31d")%>' ></asp:Label>
            </ItemTemplate>
            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="หมายเหตุ">
            <ItemTemplate>
                <asp:Label ID="lb_remark" runat="server" Text='<%#Eval("remark_")%>' ></asp:Label>
            </ItemTemplate>
            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
        </asp:TemplateField>   
                                               
</Columns>
</asp:GridView>
    
    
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
