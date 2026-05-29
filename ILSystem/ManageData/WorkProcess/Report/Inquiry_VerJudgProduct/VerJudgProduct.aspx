<%@ Page Title="" Language="C#" MasterPageFile="~/ManageData/MasterSite/ChgManage_BlankSite.Master" AutoEventWireup="true" CodeBehind="VerJudgProduct.aspx.cs" Inherits="ILSystem.ManageData.WorkProcess.Report.Inquiry_VerJudgProduct.VerJudgProduct" %>

<%@ Register assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxRoundPanel" tagprefix="dx" %>
<%@ Register assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxPanel" tagprefix="dx" %>

<%@ Register assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxTabControl" tagprefix="dx" %>
<%@ Register assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxClasses" tagprefix="dx" %>

<%@ Register assembly="DevExpress.Web.ASPxGridView.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxGridView" tagprefix="dx" %>
<%@ Register assembly="DevExpress.Web.ASPxEditors.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxEditors" tagprefix="dx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<script runat="server">    
</script>

<asp:Content ID="Content1" ContentPlaceHolderID="phContents" runat="server">
     <table style="width: 100%">
        <tr>
            <td style="text-align: left; width: 100%; height: 23px;">
                <dx:ASPxRoundPanel ID="ASPxRoundPanel1" runat="server" 
                    CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua" 
                    GroupBoxCaptionOffsetY="-28px" 
                    SpriteCssFilePath="~/App_Themes/Aqua/{0}/sprite.css" Width="100%" 
                    Height="136px">
                    <ContentPaddings Padding="5px" />
                    <HeaderTemplate>
                        Veriy Call &amp; Judgment &amp; Product
                    </HeaderTemplate>
                    <PanelCollection>
<dx:PanelContent runat="server" SupportsDisabledAttribute="True">
    <table style="border: thin dotted #CCCCCC; width: 100%">
        <tr>
            <td style="text-align: left; height: 18px;" colspan="6">
                <asp:Label ID="E_error" runat="server" BorderStyle="None" Font-Bold="True" 
                    Font-Size="Small" ForeColor="Red"></asp:Label>
                </td>
            <td style="text-align: left; height: 18px;">
                &nbsp;</td>
            <td style="text-align: left; height: 18px;">
                &nbsp;</td>
        </tr>
        <tr>
            <td style="text-align: left; width: 53px; height: 18px;">
                <asp:Label ID="Label2" runat="server" Text="ID Card"></asp:Label>
            </td>
            <td style="text-align: left; height: 18px; width: 250px;">
                <div style="float:left;">
                    <dx:ASPxTextBox ID="E_idno" runat="server" Width="120px" MaxLength="13">
                        <MaskSettings AllowMouseWheel="False" Mask="9999999999999" />
                        <ValidationSettings ErrorDisplayMode="None">
                        </ValidationSettings>
                    </dx:ASPxTextBox>
                </div>
                 <div style="float:left;">&nbsp;</div>
              <div style="float:left;">
               <asp:Button runat="server" Text="Find ID" 
                BackColor="LightSkyBlue" BorderColor="LightSkyBlue" BorderStyle="Outset" 
                ForeColor="#0040FF" ID="btn_search_ID" Width="60px" 
                    OnClick="btn_search_ID_Click"></asp:Button>
                    </div>

                
                
            </td>
            <td style="text-align: left; height: 18px; width: 74px;">
                <asp:Label ID="Label3" runat="server" Text="App No"></asp:Label>
            </td>
            <td style="width: 156px">
                <dx:ASPxComboBox ID="E_appno" runat="server" dropdownstyle="DropDown" AutoPostBack="true" 
                    OnSelectedIndexChanged="E_appno_SelectedIndexChanged" ></dx:ASPxComboBox>
                <%--<asp:TextBox ID="E_appno" runat="server"></asp:TextBox>--%>
            </td>
            <td style="width: 70px">
                <asp:Label ID="Label4" runat="server" Text="Contract"></asp:Label>
            </td>
            <td style="width: 183px">
                <asp:TextBox ID="E_contract" runat="server"></asp:TextBox>
            </td>
            <td>
                <asp:Button ID="B_find" runat="server" OnClick="B_find_Click"
                    Text="Find Data" BackColor="#87CEFA" BorderColor="#87CEFA" ForeColor="#0040FF" BorderStyle="Outset"/>
                &nbsp;&nbsp;
                <asp:Button ID="B_clear" runat="server" OnClick="B_clear_Click" Text="Clear" BackColor="#87CEFA" BorderColor="#87CEFA" ForeColor="#0040FF" BorderStyle="Outset" />
                <asp:Label ID="E_csn" runat="server" Text="E_csn" Visible="False"></asp:Label>
                <asp:Label ID="G_TO" runat="server" Text="G_TO" Visible="False"></asp:Label>
                <asp:Label ID="G_TH" runat="server" Text="G_TH" Visible="False"></asp:Label>
                <asp:Label ID="G_TM" runat="server" Text="G_TM" Visible="False"></asp:Label>
                <asp:Label ID="G_TE" runat="server" Text="G_TE" Visible="False"></asp:Label>
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td style="text-align: left; width: 53px; height: 18px;">
                <asp:Label ID="Label5" runat="server" Text="Name"></asp:Label>
            </td>
            <td style="text-align: left; height: 18px; width: 177px;">
                <asp:TextBox ID="E_name" runat="server" BackColor="Silver" ReadOnly="True" 
                    Width="175px"></asp:TextBox>
            </td>
            <td style="text-align: left; height: 18px; width: 74px;">
                <asp:Label ID="Label6" runat="server" Text="Cust Type"></asp:Label>
            </td>
            <td colspan="3">
                <asp:TextBox ID="E_custtype" runat="server" BackColor="Silver" ReadOnly="True" 
                    Width="354px"></asp:TextBox>
            </td>
            <td>
                <asp:Label ID="lb_found" runat="server" Text="" Font-Bold="true" Font-Size="Medium" ForeColor="Blue"></asp:Label>
            </td>
            <td>
                &nbsp;</td>
        </tr>
    </table>
                        <dx:ASPxPageControl ID="ASPxPageControl1" runat="server" 
        ActiveTabIndex="0" CssFilePath="~/App_Themes/Office2010Blue/{0}/styles.css" 
        CssPostfix="Office2010Blue" Height="600px" 
        SpriteCssFilePath="~/App_Themes/Office2010Blue/{0}/sprite.css" 
        Width="100%" AutoPostBack="True" 
        OnActiveTabChanged="ASPxPageControl1_ActiveTabChanged">
                            <TabPages>
                                <dx:TabPage Text="TO">
                                    <ContentCollection>
                                        <dx:ContentControl runat="server" SupportsDisabledAttribute="True">
                                            <asp:GridView ID="G_Verify_TO" runat="server" BorderStyle="Groove" 
                                                CellPadding="4" ForeColor="Blue" PageSize="5">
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
                                            </asp:GridView>
                                        </dx:ContentControl>
                                    </ContentCollection>
                                </dx:TabPage>
                                <dx:TabPage Text="TH">
                                    <ContentCollection>
                                        <dx:ContentControl runat="server" SupportsDisabledAttribute="True">
                                            <asp:GridView ID="G_Verify_TH" runat="server" BorderStyle="Groove" 
                                                CellPadding="4" ForeColor="Blue" 
                                                PageSize="5">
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
                                            </asp:GridView>
                                        </dx:ContentControl>
                                    </ContentCollection>
                                </dx:TabPage>
                                <dx:TabPage Text="TM">
                                    <ContentCollection>
                                        <dx:ContentControl runat="server" SupportsDisabledAttribute="True">
                                            <asp:GridView ID="G_Verify_TM" runat="server" BorderStyle="Groove" CellPadding="4" 
                                                PageSize="5" 
                                                Width="500px" ForeColor="Blue">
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
                                            </asp:GridView>
                                            <br />
                                            <strong>
                                            <br />
                                            </strong><br />
                                        </dx:ContentControl>
                                    </ContentCollection>
                                </dx:TabPage>
                                <dx:TabPage Text="TE">
                                    <ContentCollection>
                                        <dx:ContentControl runat="server" SupportsDisabledAttribute="True">
                                            <asp:GridView ID="G_Verify_TE" runat="server" BorderStyle="Groove" CellPadding="4" 
                                                ForeColor="Blue" PageSize="5" Width="100%">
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
                                            </asp:GridView>
                                        </dx:ContentControl>
                                    </ContentCollection>
                                </dx:TabPage>
                                <dx:TabPage Text="Judgment Form">
                                    <ContentCollection>
                                        <dx:ContentControl runat="server" SupportsDisabledAttribute="True">
                                            <asp:GridView ID="G_judgment" runat="server" BorderStyle="Groove" CellPadding="4" 
                                                ForeColor="Blue" PageSize="5">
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
                                            </asp:GridView>
                                        </dx:ContentControl>
                                    </ContentCollection>
                                </dx:TabPage>
                                <dx:TabPage Text="Product & ผล Bureau">
                                    <ContentCollection>
                                        <dx:ContentControl runat="server" SupportsDisabledAttribute="True">
                                            <asp:GridView ID="G_product" runat="server" BorderStyle="Groove" 
                                                CellPadding="4" ForeColor="Blue" PageSize="5">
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
                                            </asp:GridView>
                                        </dx:ContentControl>
                                    </ContentCollection>
                                </dx:TabPage>
                            </TabPages>
                            <LoadingPanelImage Url="~/App_Themes/Office2010Blue/Web/Loading.gif">
                            </LoadingPanelImage>
                            <LoadingPanelStyle ImageSpacing="5px">
                            </LoadingPanelStyle>
                            <Paddings Padding="2px" PaddingLeft="5px" PaddingRight="5px" />
                            <ContentStyle>
                                <Paddings Padding="12px" />
                                <Border BorderColor="#859EBF" BorderStyle="Solid" BorderWidth="1px" />
                            </ContentStyle>
    </dx:ASPxPageControl>
                        <br />
                        </dx:PanelContent>
</PanelCollection>
                </dx:ASPxRoundPanel>

            </td>
            </tr>
        </table>
</asp:Content>
