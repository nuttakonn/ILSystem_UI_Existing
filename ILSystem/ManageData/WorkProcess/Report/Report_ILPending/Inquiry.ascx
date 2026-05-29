<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Inquiry.ascx.cs" Inherits="ILSystem.ManageData.WorkProcess.Report.Report_ILPending.Inquiry" %>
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
                        IL Pending Report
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
                <asp:Label ID="Label8" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Type : " Width="150px"></asp:Label>
            </td>
            <td align="left" style="width:850px">
                <div style="float:left; ">
                <asp:DropDownList ID="dd_type" runat="server" Width="300px">
                    
                     <asp:ListItem Text="Detail" Value="D">
                    </asp:ListItem>
                     <asp:ListItem Text="Summary" Value="S">
                    </asp:ListItem>
                </asp:DropDownList>
                </div>
                <div style="float:left; ">&nbsp;&nbsp;</div>
               <div style="float:left;">
                     <asp:CheckBox ID="cb_all" runat="server" Text="All Pending" TextAlign="Right" />
               </div>
            </td>
            <td style="text-align: left; height: 18px;">
               
            </td>
            <td style="text-align: left; height: 18px;">
                &nbsp;</td>
        </tr>
       
        <tr>
            <td style="text-align: left; height: 18px;">
                <asp:Label ID="Label33" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Pending Type : " Width="150px"></asp:Label>
            </td>
            <td align="left" style="width:850px">
                <asp:DropDownList ID="dd_pending" runat="server" Width="300px">
                    <asp:ListItem Text="ALL" Value=" "></asp:ListItem>
                    <asp:ListItem Text="Have pending code" Value="Y"></asp:ListItem>
                    <asp:ListItem Value="N">Not have pending code</asp:ListItem>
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
                 <asp:Button ID="B_Preview" runat="server" Height="24px" 
                 Text="Find" Width="135px" BackColor="#87CEFA" BorderColor="#87CEFA" 
                         ForeColor="#0040FF" BorderStyle="Outset" OnClick="B_Preview_Click" />
                </div>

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
                    OnClick="btnReset_Click" 
                        Text="Reset" 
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
    <asp:GridView ID="gvData_Detail" runat="server" AutoGenerateColumns="False" 
    BackColor="White" BorderColor="#DEDFDE" BorderStyle="Solid" BorderWidth="1px" 
    CellPadding="4" EnableModelValidation="True" ForeColor="Black" 
    GridLines="Vertical" Width="99%" 
    AllowPaging="false" 
    EmptyDataText="No records found" Visible="false"
    >
                                                    <emptydatarowstyle backcolor="#D4668D" forecolor="#FFFFFF" Font-Bold="true" HorizontalAlign="center"/>
                                                    <AlternatingRowStyle BackColor="White" />
                                                    <FooterStyle BackColor="#CCCC99" />
                                                    <HeaderStyle BackColor="#87CEFA" Font-Bold="True" ForeColor="Black" />
                                                    <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
                                                    <RowStyle BackColor="#F7F7DE" />
                                                    <SelectedRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
                                                    <Columns>
                                                          <asp:TemplateField HeaderText="No">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_No" runat="server" Text='<%#Container.DataItemIndex + 1%>' ></asp:Label>
                                                            </ItemTemplate>
                                                             <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="50px" />
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Application Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_appDate" runat="server" Text='<%#Eval("p1apdt")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Branch">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_brn" runat="server" Text='<%#Eval("p1brn")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Appl No">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_Appl_no" runat="server" Text='<%#Eval("p1apno")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Loan Amount">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_Loan_Amount" runat="server" Text='<%#Eval("p1pram")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Cont Amount">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_cont_Amount" runat="server" Text='<%#Eval("p1coam")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Processing">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_Processing" runat="server" Text='<%#Eval("Processing")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Pending Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_PendingDate" runat="server" Text='<%#Eval("Pending_Date")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Pending Time">
                                                             <ItemTemplate>
                                                                <asp:Label ID="lb_PendingTime" runat="server" Text='<%#Eval("Pending_Time")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField> 
                                                          <asp:TemplateField HeaderText="Pending User">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_PD_User" runat="server" Text='<%#Eval("Pending_user")%>'></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Pending Code">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_PendingCode" runat="server" Text='<%#Eval("Pending_code")%>'></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Pending Desc">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_PendingDesc" runat="server" Text='<%#Eval("Pending_desc")%>'></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                    </Columns>
                                                 </asp:GridView>
                        <br />
                        <asp:GridView ID="gv_dataSum" runat="server" AutoGenerateColumns="False" 
    BackColor="White" BorderColor="#DEDFDE" BorderStyle="Solid" BorderWidth="1px" 
    CellPadding="4" EnableModelValidation="True" ForeColor="Black" 
    GridLines="Vertical" Width="99%" 
    AllowPaging="false" 
    EmptyDataText="No records found" Visible="false" 
    >
                                                    <emptydatarowstyle backcolor="#D4668D" forecolor="#FFFFFF" Font-Bold="true" HorizontalAlign="center"/>
                                                    <AlternatingRowStyle BackColor="White" />
                                                    <FooterStyle BackColor="#CCCC99" />
                                                    <HeaderStyle BackColor="#87CEFA" Font-Bold="True" ForeColor="Black" />
                                                    <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
                                                    <RowStyle BackColor="#F7F7DE" />
                                                    <SelectedRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
                                                    <Columns>
                                                          <asp:TemplateField HeaderText="No">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_No" runat="server" Text='<%#Container.DataItemIndex + 1%>' ></asp:Label>
                                                            </ItemTemplate>
                                                             <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="50px" />
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Pending code">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_PD_CODE" runat="server" Text='<%#Eval("pending_code")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Pending Desc">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_PD_DESC" runat="server" Text='<%#Eval("pending_desc")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Case">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_case" runat="server" Text='<%#Eval("case", "{0:n2}") %>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="%Case">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_Percent_Case" runat="server" Text='<%#Eval("Percent_Case", "{0:n2}")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Loan AMT">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_Loan_amt" runat="server" Text='<%#Eval("Loan_amt")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="%Loan">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_Percent_Loan" runat="server" Text='<%#Eval("Percent_Loan")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                           <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Cont Amt">
                                                             <ItemTemplate>
                                                                <asp:Label ID="lb_Cont_amt" runat="server" Text='<%#Eval("Cont_amt")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField> 
                                                          <asp:TemplateField HeaderText="%Cont Amt">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_Percent_Cont" runat="server" Text='<%#Eval("Percent_Cont")%>'></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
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