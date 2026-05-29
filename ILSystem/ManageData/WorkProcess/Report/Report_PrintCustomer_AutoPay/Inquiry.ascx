<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Inquiry.ascx.cs" Inherits="ILSystem.ManageData.WorkProcess.Report.Report_PrintCustomer_AutoPay.Inquiry1" %>
<%@ Register Assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxRoundPanel" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxPanel" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxEditors.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxEditors" TagPrefix="dx" %>
<%@ Register Assembly="DevExpress.Web.ASPxGridView.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxGridView" TagPrefix="dx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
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
            <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" CssFilePath="~/App_Themes/Aqua/{0}/styles.css"
                CssPostfix="Aqua" GroupBoxCaptionOffsetY="-28px" SpriteCssFilePath="~/App_Themes/Aqua/{0}/sprite.css"
                Width="100%" Height="136px" Style="text-align: left">
                <ContentPaddings Padding="14px" />
                <ContentPaddings Padding="14px"></ContentPaddings>
                <HeaderTemplate>
                    Report Print customer pay by Auto pay
                </HeaderTemplate>
                <PanelCollection>
                    <dx:PanelContent ID="PanelContent1" runat="server" SupportsDisabledAttribute="True">
                        <table style="border: thin dotted #CCCCCC; width: 100%">
                            <tr>
                                <td style="text-align: left; height: 18px;">
                                    <asp:Label ID="Label2" runat="server" Style="font-family: Tahoma; font-size: small;
                                        font-weight: 700;" Text="Booking Date From :" Width="130px"></asp:Label>
                                </td>
                                <td align="left" style="width: 800px">
                                    <table width="45%">
                                        <tr>
                                            <td style="width: 15%;">
                                                <asp:TextBox ID="txt_DateF" runat="server" Width="92px"></asp:TextBox>
                                                <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Enabled="True" Format="dd/MM/eeee"
                                                    PopupButtonID="ImageButton1" TargetControlID="txt_DateF">
                                                </cc1:CalendarExtender>
                                                <asp:ImageButton ID="ImageButton1" runat="server" ImageAlign="Bottom" ImageUrl="~/Images/CalendarBtn.gif" />
                                            </td>
                                            <td style="width: 2%" align="left">
                                                To
                                            </td>
                                            <td style="width: 17%" align="center">
                                                <asp:TextBox ID="txt_DateT" runat="server" Width="92px"></asp:TextBox>
                                                <cc1:CalendarExtender ID="CalendarExtender2" runat="server" Enabled="True" Format="dd/MM/eeee"
                                                    PopupButtonID="ImageButton2" TargetControlID="txt_DateT">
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
                                    &nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td style="text-align: left; height: 18px;">
                                    <asp:Label ID="Label32" runat="server" Style="font-family: Tahoma; font-size: small;
                                        font-weight: 700;" Text="Branch :" Width="150px"></asp:Label>
                                </td>
                                <td align="left" style="width: 850px">
                                    <div style="float: left;">
                                        <asp:DropDownList ID="dd_brn" runat="server" Width="300px">
                                        </asp:DropDownList>
                                    </div>
                                    <div style="float: right">
                                        <dx:ASPxButton ID="btn_refresh" runat="server" RenderMode="Link" Text="Refresh Branch"
                                            Width="130px" Height="15px" AutoPostBack="true" ImagePosition="Right" Image-Url="~/Images/refresh.png"
                                            Image-Height="15" Image-Width="15" OnClick="btnLinkImageAndText_Click">
                                            <Image Height="15px" Url="~/Images/refresh.png" Width="15px">
                                            </Image>
                                        </dx:ASPxButton>
                                    </div>
                                </td>
                                <td style="text-align: left; height: 18px;">
                                    &nbsp;
                                </td>
                                <td style="text-align: left; height: 18px;">
                                    &nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td style="text-align: left; height: 18px;">
                                    <asp:Label ID="Label8" runat="server" Style="font-family: Tahoma; font-size: small;
                                        font-weight: 700;" Text="Type :" Width="150px"></asp:Label>
                                </td>
                                <td align="left" style="width: 850px">
                                    <div style="float: left;">
                                        <asp:DropDownList ID="dd_type" runat="server" Width="300px">
                                            <asp:ListItem Text="W : Waiting approve" Value="W" Selected="True"></asp:ListItem>
                                            <asp:ListItem Text="4 : Ready auto pay" Value="4"></asp:ListItem>
                                            <asp:ListItem Text="R : Reject" Value="R"></asp:ListItem>
                                            <asp:ListItem Text="2 : Bill Pay" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="3 : CS/Pay Point" Value="3"></asp:ListItem>
                                            <asp:ListItem Text="5 : Cheque" Value="5"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </td>
                                <td style="text-align: left; height: 18px;">
                                    &nbsp;
                                </td>
                                <td style="text-align: left; height: 18px;">
                                    &nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td style="text-align: left; height: 18px;">
                                    <asp:Label ID="Label34" runat="server" Style="font-family: Tahoma; font-size: small;
                                        font-weight: 700;" Text="Bank code :" Width="150px"></asp:Label>
                                </td>
                                <td align="left" style="width: 850px">
                                    <div style="float: left;">
                                    </div>
                                    <asp:DropDownList ID="dd_Debit" runat="server" Width="300px">
                                    </asp:DropDownList>
                                </td>
                                <td style="text-align: left; height: 18px;">
                                    &nbsp;
                                </td>
                                <td style="text-align: left; height: 18px;">
                                    &nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td style="text-align: left; height: 18px;">
                                </td>
                                <td align="left" style="width: 850px">
                                    <div style="float: left">
                                        <div style="display: none;">
                                            <asp:Button ID="B_print_report_dis" runat="server" Height="24px" OnClick="B_confirm_Click"
                                                Text="Preview" Width="74px" />
                                        </div>
                                        <asp:Button ID="B_print_report" runat="server" BackColor="LightSkyBlue" BorderColor="LightSkyBlue"
                                            BorderStyle="Outset" ForeColor="#0040FF" Height="24px" OnClick="B_confirm_Click"
                                            OnClientClick="javascript:return CheckRemarkLength_(this);" Text="Preview" Width="135px" />
                                        <script type="text/javascript">

                                            function CheckRemarkLength_(me) {
                                                me.disabled = true;
                                                btn = document.getElementById('<%= B_print_report_dis.ClientID%>');
                                                btn.click();
                                                return false;
                                            }
                                        </script>
                                    </div>
                                    <div style="float: left">
                                        &nbsp;&nbsp;</div>
                                    <div style="float: left">
                                        <div style="display: none;">
                                            <asp:Button ID="B_confirm" runat="server" Height="24px" OnClick="B_confirm_show_Click"
                                                Text="Print Report" Width="74px" />
                                        </div>
                                        <asp:Button ID="B_confirm_show" runat="server" BackColor="LightSkyBlue" BorderColor="LightSkyBlue"
                                            BorderStyle="Outset" ForeColor="#0040FF" Height="24px" Text="Print Report" Width="135px"
                                            OnClick="B_confirm_show_Click" OnClientClick="javascript:return CheckRemarkLength(this);" />
                                        <script type="text/javascript">

                                            function CheckRemarkLength(me) {
                                                me.disabled = true;
                                                btn = document.getElementById('<%= B_confirm.ClientID%>');
                                                btn.click();
                                                return false;
                                            }
                                        </script>
                                        &nbsp; &nbsp;
                                        <asp:Button ID="btnReset" runat="server" BackColor="LightSkyBlue" BorderColor="LightSkyBlue"
                                            BorderStyle="Outset" ForeColor="#0040FF" Height="24px" OnClick="btnReset_Click"
                                            Text="Reset" Width="135px" />
                                    </div>
                                </td>
                                <td style="text-align: left; height: 18px;">
                                    &nbsp;
                                </td>
                                <td style="text-align: left; height: 18px;">
                                    &nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td style="text-align: left; height: 18px;" colspan="4">
                                    <dx:ASPxLabel ID="lblMsg" runat="server" Font-Bold="True" Font-Size="Medium" ForeColor="Red">
                                    </dx:ASPxLabel>
                                </td>
                            </tr>
                        </table>
                        <br />
                        <asp:GridView ID="gv_cust" runat="server" AutoGenerateColumns="False" BackColor="White"
                            PageSize="15" BorderColor="#DEDFDE" BorderStyle="Solid" BorderWidth="1px" CellPadding="4"
                            EnableModelValidation="True" ForeColor="Black" GridLines="Vertical" Width="99%"
                            EmptyDataText="No records found">
                            <EmptyDataRowStyle BackColor="#D4668D" ForeColor="#FFFFFF" Font-Bold="true" HorizontalAlign="center" />
                            <AlternatingRowStyle BackColor="White" />
                            <FooterStyle BackColor="#CCCC99" />
                            <HeaderStyle BackColor="#87CEFA" Font-Bold="True" ForeColor="Black" />
                            <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
                            <RowStyle BackColor="#F7F7DE" />
                            <SelectedRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
                            <Columns>
                                <asp:TemplateField HeaderText="Status">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_Status" runat="server" Text='<%#Eval("p00bst")%>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Document No.">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_Doc" runat="server" Text='<%#Eval("p00doc")%>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Customer No.">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_Cust" runat="server" Text='<%#Eval("m00ebc1")%>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Customer name">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_custName" runat="server" Text='<%#Eval("name_")%>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Contract No.">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_contractNo" runat="server" Text='<%#Eval("p1cont1")%>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Bank">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_Bank" runat="server" Text='<%#Eval("p1pbcd")%>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="A/C No.">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_AC_No" runat="server" Text='<%#Eval("p1pano")%>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Type">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_Type" runat="server" Text='<%#Eval("gn13ed")%>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" />
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <br />
                        <dx:ASPxPopupControl ID="PopupAfterSave" ClientInstanceName="PopupAfterSave" runat="server"
                            PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="TopSides" HeaderText="After Save"
                            AllowDragging="True" AutoUpdatePosition="True" Modal="True" Width="450px" CssFilePath="~/App_Themes/BlackGlass/{0}/styles.css"
                            CssPostfix="BlackGlass" SpriteCssFilePath="~/App_Themes/BlackGlass/{0}/sprite.css"
                            EnableHierarchyRecreation="True">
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
                                <dx:PopupControlContentControl ID="PopupControlContentControl6" runat="server" SupportsDisabledAttribute="True">
                                    <table width="100%" align="center">
                                        <tr>
                                            <td align="center">
                                                <dx:ASPxLabel ID="lblMsgTH_AfterSave" runat="server" Font-Names="Tahoma" Font-Size="Small"
                                                    Style="color: #CC0000">
                                                </dx:ASPxLabel>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <dx:ASPxLabel ID="lblMsgEN_AfterSave" runat="server" Font-Names="Tahoma" Font-Size="Small"
                                                    Style="color: #800000">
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
                                                <dx:ASPxButton ID="btnCloseAfterSave" runat="server" Text="OK" Width="100px" ClientInstanceName="btnCloseAfterSave">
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