<%@ Page Title="" Language="C#" MasterPageFile="~/ManageData/MasterSite/ChgManage_BlankSite.Master" AutoEventWireup="true" CodeBehind="Closing_Payment.aspx.cs" Inherits="ILSystem.ManageData.WorkProcess.Report.Inquiry_Closing_Payment.Closing_Payment" MaintainScrollPositionOnPostback="true" %>

<%@ Register Assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxLoadingPanel" TagPrefix="dx" %>

<%@ Register Assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a"
    Namespace="DevExpress.Web.ASPxCallbackPanel" TagPrefix="dx" %>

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
<%@ Register src="~/ManageData/WorkProcess/UserControl/UC_Product_Search.ascx" TagName="UC_ProductSearch" TagPrefix="uc1" %> 
<asp:Content ID="Content1" ContentPlaceHolderID="phContents" Runat="Server">
    <script type="text/javascript" src='<%=ResolveUrl("~/Js/shortcut.js")%>' ></script>
<script  type="text/javascript"  src='<%=ResolveUrl("~/Js/ProtectJs.js")%>' ></script>
   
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
                        <span style="font-size: small">Customer Inquiry</span>
                    </HeaderTemplate>
                    <PanelCollection>
<dx:PanelContent ID="PanelContent1" runat="server" SupportsDisabledAttribute="True">
    <table style="border: thin dotted #CCCCCC; width: 100%">
        <tr>
            <td style="width: 163px; height: 18px; width:103px;">
                <asp:Label ID="Label6" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Branch :" Width="103px"></asp:Label>
            </td>
            <td style="width:163px; height: 18px;">
                <div style="float:left">
                <asp:DropDownList ID="dd_branch" runat="server" Width="150px">
                   
                </asp:DropDownList>
                </div>
                
            </td>
           <td style="height: 18px;" colspan="4">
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
        </tr>
        <tr>
            <td style="width: 163px; height: 18px; width:103px;">
                <asp:Label ID="Label5" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Search by :" Width="103px"></asp:Label>
            </td>
            <td style="width: 163px; height: 18px; width:103px;">
                <asp:DropDownList ID="dd_searchType" runat="server">
                    <asp:ListItem Text="ID" Value="1"></asp:ListItem>
                    <asp:ListItem Text="CONTRACT" Value="2"></asp:ListItem>
                    <asp:ListItem Text="APPLICATION No." Value="3"></asp:ListItem>
                    <asp:ListItem Text="CSN" Value="4"></asp:ListItem>
                </asp:DropDownList>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:160px; ">
                <dx:ASPxTextBox ID="txt_search" runat="server" Width="150px" Height="24px" TabIndex="1"></dx:ASPxTextBox>
            </td>
           
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:250px;">
               <div style="float:left;">
                <dx:ASPxButton ID="btn_search" runat="server" Text="Search" Width="100px" Height="18px" 
                CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css" CssPostfix="Office2003Blue" 
                SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css" 
                OnClick="btn_search_Click" CausesValidation="true" ValidationGroup="v_card" 
                       TabIndex="1" >
               
<ClientSideEvents Click="function(s, e) {ASPxClientEdit.ValidateGroup(&#39;v_card&#39;);
                Callback.PerformCallback();
                LoadingPanel.Show(); }"></ClientSideEvents>
                 </dx:ASPxButton>
               </div>
               <div style="float:left">
                     &nbsp; &nbsp; 
                </div>
               <div style="float:left;">
                <dx:ASPxButton ID="btn_clear" runat="server" Text="Clear" Width="100px" Height="18px" 
                CssFilePath="~/App_Themes/Office2003Blue/{0}/styles.css" CssPostfix="Office2003Blue" 
                 SpriteCssFilePath="~/App_Themes/Office2003Blue/{0}/sprite.css" 
                       OnClick="btn_clear_Click" ValidationGroup="v_clear">
                 </dx:ASPxButton>
               </div>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:350px;">
                 <asp:Label ID="lb_rescard" runat="server" Width="300px"  
                Height="18px" Font-Size="Medium" ForeColor="Red" Font-Bold="true" 
                    BackColor="White">
                </asp:Label>
            </td>
            
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px; width:150px;">
               
            </td>
        </tr>
    </table>
    <br />
    <%--<table style="width: 100%;background-color:Aqua;">
        <tr>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:100px;">
                <asp:Label ID="Label1" runat="server" Text="ชื่อ-นามสกุล" Font-Bold="true" Width="100px"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:150px;">
                <asp:Label ID="lb_name" runat="server" Font-Size="Small" ForeColor="Blue" Font-Bold="true"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:70px;">
                <asp:Label ID="Label2" runat="server" Text="CSN" Font-Bold="true"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:75px;">
                <asp:Label ID="lb_csn" runat="server" Font-Size="Small" ForeColor="Blue" Font-Bold="true"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:50px;">
                <asp:Label ID="Label3" runat="server" Text="ID No" Font-Bold="true"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:150px;">
                <asp:Label ID="lb_ID" runat="server" Font-Size="Small" ForeColor="Blue" Font-Bold="true"></asp:Label>
            </td>
        </tr>
    </table>--%>
    



    <asp:Panel runat="server" ID="p_show" ScrollBars="Vertical" Height="150px">
    <table  style="width: 100%" >
        <tr>
            <td style="height: 18px;">
                <asp:GridView ID="GridView_Cust" runat="server" AutoGenerateColumns="False" 
                BackColor="White" BorderColor="#DEDFDE" BorderStyle="Solid" BorderWidth="1px" 
                CellPadding="4" EnableModelValidation="True" ForeColor="Black" 
                GridLines="Vertical" Width="99%" 
                AllowPaging="false" 
                EmptyDataText="No records found" OnRowCommand="GridView_Cust_RowCommand"  >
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
                                    CommandName="Sel" Text="Sel" CommandArgument='<%# Container.DataItemIndex %>'></asp:LinkButton>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="50px" />
                        <ItemStyle HorizontalAlign="Center" VerticalAlign="Top" />
                    </asp:TemplateField>
                        <asp:TemplateField HeaderText="ID No.">
                            <ItemTemplate>
                                <asp:Label ID="lb_ID_" runat="server" Text='<%#Eval("m00idn")%>' ></asp:Label>
                            </ItemTemplate>
                                <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="70px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Name-Surname">
                            <ItemTemplate>
                                <asp:Label ID="lb_name_" runat="server" Text='<%#Eval("name_")%>' ></asp:Label>
                            </ItemTemplate>
                                <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="120px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="CSN">
                            <ItemTemplate>
                                <asp:Label ID="lb_CSN_" runat="server" Text='<%#Eval("p1csno")%>' ></asp:Label>
                            </ItemTemplate>
                                <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="50px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Application date">
                            <ItemTemplate>
                                <asp:Label ID="lb_appDate" runat="server" Text='<%#Eval("appDate")%>' ></asp:Label>
                            </ItemTemplate>
                                <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="50px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Application type">
                            <ItemTemplate>
                                <asp:Label ID="lb_appType" runat="server" Text='<%#Eval("P1APPT")%>' ></asp:Label>
                            </ItemTemplate>
                                <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="50px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Branch">
                            <ItemTemplate>
                                <asp:Label ID="lb_Branch" runat="server" Text='<%#Eval("p1brn")%>' ></asp:Label>
                            </ItemTemplate>
                                <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="50px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Application No">
                            <ItemTemplate>
                                <asp:Label ID="lb_appNo" runat="server" Text='<%#Eval("P1APNO")%>' ></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"  Width="70px"/>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Contract No">
                            <ItemTemplate>
                                <asp:Label ID="lb_contract" runat="server" Text='<%#Eval("P1CONT")%>' ></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"  Width="70px"/>
                        </asp:TemplateField>
                        <asp:TemplateField Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lb_p1aprj" runat="server" Text='<%#Eval("p1aprj")%>' ></asp:Label>
                                <asp:Label ID="lb_p1loca" runat="server" Text='<%#Eval("p1loca")%>' ></asp:Label>
                                <asp:Label ID="lb_p1rsts" runat="server" Text='<%#Eval("p1rsts")%>' ></asp:Label>
                                <asp:Label ID="lb_vendor_code" runat="server" Text='<%#Eval("p1vdid")%>' ></asp:Label>
                                <asp:Label ID="lb_vendor" runat="server" Text='<%#Eval("P10TNM")%>' ></asp:Label>
                                <asp:Label ID="lb_product" runat="server" Text='<%#Eval("T44DES")%>' ></asp:Label>
                                <asp:Label ID="lb_p1kusr" runat="server" Text='<%#Eval("p1kusr")%>' ></asp:Label>
                                <asp:Label ID="lb_p1avdt" runat="server" Text='<%#Eval("p1avdt")%>' ></asp:Label>
                                <asp:Label ID="lb_p1crcd" runat="server" Text='<%#Eval("p1crcd")%>' ></asp:Label>
                                <asp:Label ID="lb_p1stdt" runat="server" Text='<%#Eval("p1stdt")%>' ></asp:Label>
                                <asp:Label ID="lb_p1auth" runat="server" Text='<%#Eval("p1auth")%>' ></asp:Label>
                                <asp:Label ID="lb_p2cndt" runat="server" Text='<%#Eval("p2cndt")%>' ></asp:Label>
                                <asp:Label ID="lb_p2fdam" runat="server" Text='<%#Eval("p2fdam")%>' ></asp:Label>
                                <asp:Label ID="lb_appDate_" runat="server" Text='<%#Eval("appDate")%>' ></asp:Label>
                                <asp:Label ID="lb_p2duty" runat="server" Text='<%#Eval("p2duty")%>' ></asp:Label>
                                <asp:Label ID="lb_p2frdt" runat="server" Text='<%#Eval("p2frdt")%>' ></asp:Label>
                                <asp:Label ID="lb_p1purc" runat="server" Text='<%#Eval("p1purc")%>' ></asp:Label>
                                <asp:Label ID="lb_p1down" runat="server" Text='<%#Eval("p1down")%>' ></asp:Label>
                                <asp:Label ID="lb_p2pcbl" runat="server" Text='<%#Eval("p2pcbl")%>' ></asp:Label>
                                <asp:Label ID="lb_p1payt" runat="server" Text='<%#Eval("recieve")%>' ></asp:Label>
                                

                                

                             
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"  Width="70px"/>
                        </asp:TemplateField>
                        
                </Columns>
                </asp:GridView>
            </td>              
        </tr>
    </table>
    </asp:Panel>
 
  <dx:ASPxSplitter runat="server" ID="SP_1" Width="100%" Height="1150px" Orientation="Vertical">
        <Panes>
             <dx:SplitterPane ScrollBars="Vertical" Size="175px"  ShowCollapseBackwardButton="True" MinSize="30px">
<Separator>
<ButtonStyle>
<Border BorderColor="Aqua"></Border>
</ButtonStyle>
</Separator>
            <ContentCollection>
                <dx:SplitterContentControl ID="SplitterContentControl1" runat="server" Height="175px" BackColor="#E0F8F1" >
                

    <table style="width: 100%;"border="0">
        <tr>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:100px;">
                <asp:Label ID="Label1" runat="server" Text="ชื่อ-นามสกุล" Font-Bold="true" Width="100px"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:150px;">
                <asp:Label ID="lb_name" runat="server" Font-Size="Small" ForeColor="Blue" Font-Bold="false"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:70px;">
                <asp:Label ID="Label2" runat="server" Text="CSN" Font-Bold="true"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:75px;">
                <asp:Label ID="lb_csn" runat="server" Font-Size="Small" ForeColor="Blue" Font-Bold="false"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:50px;">
                <asp:Label ID="Label3" runat="server" Text="ID No" Font-Bold="true"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:150px;">
                <asp:Label ID="lb_ID" runat="server" Font-Size="Small" ForeColor="Blue" Font-Bold="false"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:100px;">
                <asp:Label ID="Label4" runat="server" Text="Application No." Font-Bold="true" Width="100px"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:150px;">
                <asp:Label ID="lb_appNo_SH" runat="server" Font-Size="Small" ForeColor="Blue" Font-Bold="false"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:70px;">
                <asp:Label ID="Label8" runat="server" Text="Cont No." Font-Bold="true"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:75px;">
                <asp:Label ID="lb_conNo_SH" runat="server" Font-Size="Small" ForeColor="Blue" Font-Bold="false"></asp:Label>
            </td>
        </tr>
        <tr style="background-color:#FFFFFF;">
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:100px;">
                <asp:Label ID="Label7" runat="server" Text="Status" Font-Bold="true" Width="100px"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:120px;">
                <asp:Label ID="lb_status" runat="server" Font-Size="Small" ForeColor="Blue" Font-Bold="false"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:70px;">
                <asp:Label ID="Label10" runat="server" Text="Vendor" Font-Bold="true"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:250px;" colspan="3" >
                <asp:Label ID="lb_vendor_sh" runat="server" Font-Size="Small" ForeColor="Blue" Font-Bold="false"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:70px;">
                <asp:Label ID="Label9" runat="server" Text="Product" Font-Bold="true"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:250px;" colspan="3">
                <asp:Label ID="lb_product_sh" runat="server" Font-Size="Small" ForeColor="Blue" Font-Bold="false"></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:120px;">
                <asp:Label ID="Label12" runat="server" Font-Bold="True" Text="Application Date" 
                    Width="120px"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:120px;">
                <asp:Label ID="lb_app_date" runat="server" Font-Bold="False" Font-Size="Small" 
                    ForeColor="Blue"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:120px;">
                <asp:Label ID="Label19" runat="server" Font-Bold="True" Text="Approve Date" 
                    Width="120px"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:250px;" colspan="3" >
                <asp:Label ID="lb_contDate" runat="server" Font-Bold="False" Font-Size="Small" 
                    ForeColor="Blue"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:120px;">
                <asp:Label ID="Label17" runat="server" Font-Bold="True" Text="App Type" 
                    Width="100px"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:250px;" colspan="3">
                <asp:Label ID="lb_AppType" runat="server" Font-Bold="False" Font-Size="Small" 
                    ForeColor="Blue"></asp:Label>
            </td>
        </tr>
        <tr style="background-color:#FFFFFF;">
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:100px;">
                <asp:Label ID="Label11" runat="server" Font-Bold="True" Text="Key-In Step1 by" 
                    Width="120px"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:120px;">
                <asp:Label ID="lb_keyBy" runat="server" Font-Bold="False" Font-Size="Small" 
                    ForeColor="Blue"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:120px;">
                <asp:Label ID="Label13" runat="server" Font-Bold="True" Text="Int.Approve by" 
                    Width="120px"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:250px;" colspan="3" >
                <asp:Label ID="lb_intBy" runat="server" Font-Bold="False" Font-Size="Small" 
                    ForeColor="Blue"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:120px;">
                <asp:Label ID="Label15" runat="server" Font-Bold="True" Text="Kes.Approve By" 
                    Width="120px"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:250px;" colspan="3">
                <asp:Label ID="lb_kesBy" runat="server" Font-Bold="False" Font-Size="Small" 
                    ForeColor="Blue"></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:100px;">
                <asp:Label ID="Label16" runat="server" Font-Bold="True" Text="Duty Stamp" 
                    Width="120px"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:120px;">
                <asp:Label ID="lb_duty_Stamp" runat="server" Font-Bold="False" 
                    Font-Size="Small" ForeColor="Blue"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:70px;">
                <asp:Label ID="Label18" runat="server" Font-Bold="True" Text="First Due Amt" Width="120px"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:250px;" colspan="3" >
                <asp:Label ID="lb_Fdue_amt" runat="server" Font-Bold="False" Font-Size="Small" 
                    ForeColor="Blue"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:70px;">
            
                <asp:Label ID="Label14" runat="server" Font-Bold="True" Text="First cust Due" 
                    Width="100px"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:250px;" colspan="3">
        
                <asp:Label ID="lb_cust_due" runat="server" Font-Bold="False" Font-Size="Small" 
                    ForeColor="Blue"></asp:Label>
            </td>
        </tr>
        <tr style="background-color:#FFFFFF;">
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:100px;">
                <asp:Label ID="Label20" runat="server" Font-Bold="True" Text="Purchase Amt" 
                    Width="120px"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:120px;">
                <asp:Label ID="lb_pur_AMT" runat="server" Font-Bold="False" 
                    Font-Size="Small" ForeColor="Blue"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:70px;">
                <asp:Label ID="Label22" runat="server" Font-Bold="True" Text="Down Amt" Width="120px"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:250px;" colspan="3" >
                <asp:Label ID="lb_down_AMT" runat="server" Font-Bold="False" Font-Size="Small" 
                    ForeColor="Blue"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:70px;">
            
                <asp:Label ID="Label24" runat="server" Font-Bold="True" Text="Principle Bal." 
                    Width="100px"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:250px;" colspan="3">
        
                <asp:Label ID="lb_princ" runat="server" Font-Bold="False" Font-Size="Small" 
                    ForeColor="Blue"></asp:Label>
            </td>
        </tr>
        <tr>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:100px;">
                <asp:Label ID="Label21" runat="server" Font-Bold="True" Text="Received Type" 
                    Width="120px"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:120px;">
                <asp:Label ID="lb_recieve" runat="server" Font-Bold="False" 
                    Font-Size="Small" ForeColor="Blue"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:70px;">
                &nbsp;
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:250px;" colspan="3" >
                 &nbsp;
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:70px;">
                &nbsp;
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:250px;" colspan="3">
                &nbsp;
            </td>
        </tr>





        

    </table>
    </dx:SplitterContentControl>
            </ContentCollection>
        </dx:SplitterPane>
      
        <dx:SplitterPane ScrollBars="Vertical">
            <ContentCollection>
                <dx:SplitterContentControl ID="SplitterContentControl2" runat="server" Height="975px">
    

   
    <br />
              
                                                    <table width="100%">
                                                        <tr>
                                                            <td style="text-align: left; font-family: Tahoma; font-size: small; width:250px;height:24px;">
                                                                <asp:Label ID="Label91" runat="server" 
                                                                 style="font-family: Tahoma; font-size: medium; font-weight: 700;" 
                                                                 Text="Description term and rate" Width="250px" Font-Underline="true" ForeColor="Blue"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                    <asp:GridView ID="gvTerm" runat="server" AutoGenerateColumns="False" 
                                                            BackColor="White" BorderColor="#DEDFDE" BorderStyle="Solid" BorderWidth="1px" 
                                                            CellPadding="4" EnableModelValidation="True" ForeColor="Black" 
                                                            GridLines="Vertical" Width="99%" 
                                                            AllowPaging="false" 
                                                            EmptyDataText="No records found" >
                                                    <emptydatarowstyle backcolor="#D4668D" forecolor="#FFFFFF" Font-Bold="true" HorizontalAlign="center"/>
                                                    <AlternatingRowStyle BackColor="White" />
                                                    <FooterStyle BackColor="#CCCC99" />
                                                    <HeaderStyle BackColor="#87CEFA" Font-Bold="True" ForeColor="Black" />
                                                    <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
                                                    <RowStyle BackColor="#F7F7DE" />
                                                    <SelectedRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
                                                    <Columns>
                                                          <asp:TemplateField HeaderText="From Term">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_Fterm" runat="server" Text='<%#Eval("from_T")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                             <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="50px" />
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="To Term">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_Tterm" runat="server" Text='<%#Eval("to_T")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Int%">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_intP" runat="server" Text='<%#Eval("int_p")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Int Amount">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_intAMT" runat="server" Text='<%#Eval("int_amt")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Cru%">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_cru_p" runat="server" Text='<%#Eval("cru_p")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Cru Amonth">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_cruAmonth" runat="server" Text='<%#Eval("cru_amt")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Init. Free">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_InitFree" runat="server" Text='<%#Eval("int_free")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Total Amonth">
                                                             <ItemTemplate>
                                                                <asp:Label ID="lb_totalAmt" runat="server" Text='<%#Eval("total_amt")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField> 
                                                          <asp:TemplateField HeaderText="Oth">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_OTH" runat="server" Text='<%#Eval("oth")%>'></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="PRINCIPAL" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_PRINCIPAL" runat="server" Text='<%#Eval("PRINCIPAL")%>'></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="INSTALL" >
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_INSTALL" runat="server" Text='<%#Eval("INSTALL")%>'></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="DUTY STAMP" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="Label23" runat="server" Text='<%#Eval("DUTY_STAMP")%>'></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="INTEREST_BASE" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_INTEREST_BASE" runat="server" Text='<%#Eval("INTEREST_BASE")%>'></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="CR.USAGE BASE" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_CR_USAGE" runat="server" Text='<%#Eval("CR_USAGE_BASE")%>'></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="INIT.FEE BASE" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_INIT_FEE_BASE" runat="server" Text='<%#Eval("INIT_FEE_BASE")%>'></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="CONTRACT" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_CONTRACT" runat="server" Text='<%#Eval("CONTRACT_AMOUNT")%>'></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="FIRSTDUE" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_FIRSTDUE" runat="server" Text='<%#Eval("FIRST_DATE")%>'></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="AVG_INTERATE" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_AVG_INTERATE" runat="server" Text='<%#Eval("AVG_INTEREST")%>'></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="AVG_CREDIT_USAGE" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_AVG_CREDIT_USAGE" runat="server" Text='<%#Eval("AVG_CR_USAGE")%>'></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="CREDIT BUREAU" >
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_CREDIT_BUREAU" runat="server" Text='<%#Eval("CREDIT_BUREAU")%>'></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                    </Columns>
                                                 </asp:GridView>
                                                 <table width="100%">
                                                        <tr>
                                                            <td style="text-align: left; font-family: Tahoma; font-size: small; width:250px;height:24px;">
                                                                <asp:Label ID="Label93" runat="server" 
                                                                 style="font-family: Tahoma; font-size: medium; font-weight: 700;" 
                                                                 Text="Description Installment" Width="250px" Font-Underline="true" ForeColor="Blue"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                    <asp:GridView ID="gv_install" runat="server" AutoGenerateColumns="False" 
                                                            BackColor="White" BorderColor="#DEDFDE" BorderStyle="Solid" BorderWidth="1px" 
                                                            CellPadding="4" EnableModelValidation="True" ForeColor="Black" 
                                                            GridLines="Vertical" Width="99%" 
                                                            AllowPaging="false" 
                                                            EmptyDataText="No records found" >
                                                    <emptydatarowstyle backcolor="#D4668D" forecolor="#FFFFFF" Font-Bold="true" HorizontalAlign="center" />
                                                    <AlternatingRowStyle BackColor="White" />
                                                    <FooterStyle BackColor="#CCCC99" />
                                                    <HeaderStyle BackColor="#87CEFA" Font-Bold="True" ForeColor="Black" />
                                                    <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
                                                    <RowStyle BackColor="#F7F7DE" />
                                                    <SelectedRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
                                                    <Columns>
                                                          <asp:TemplateField HeaderText="Term">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_term" runat="server" Text='<%#Eval("term")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                             <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="50px" />
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Begin">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_begin" runat="server" Text='<%#Eval("begin")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Principal">
                                                            <ItemTemplate>
                                                                <asp:Label ID="Label25" runat="server" Text='<%#Eval("princ")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Installment">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_Installment" runat="server" Text='<%#Eval("intstallment")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Interest">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_interest" runat="server" Text='<%#Eval("interest")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Cr. Usage">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_CrUsg" runat="server" Text='<%#Eval("cr_use")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="INIT. FEE">
                                                             <ItemTemplate>
                                                                <asp:Label ID="Label26" runat="server" Text='<%#Eval("INIT_FREE")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField> 
                                                          <asp:TemplateField HeaderText="Pay Principal">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_CPrincipal" runat="server" Text='<%#Eval("cur_princ")%>'  ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                           <asp:TemplateField HeaderText="New Principal">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lb_amonth" runat="server" Text='<%#Eval("amt")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Income">
                                                             <ItemTemplate>
                                                                <asp:Label ID="lb_income" runat="server" Text='<%#Eval("income")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Closing Date">
                                                             <ItemTemplate>
                                                                <asp:Label ID="lb_closing_date" runat="server" Text='<%#Eval("closing_date")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Closing rebate">
                                                             <ItemTemplate>
                                                                <asp:Label ID="lb_closing_rebate" runat="server" Text='<%#Eval("closing_rebate")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                          <asp:TemplateField HeaderText="Amount">
                                                             <ItemTemplate>
                                                                <asp:Label ID="lb_amount_2" runat="server" Text='<%#Eval("amount")%>' ></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign = "Right" VerticalAlign="Middle" />
                                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                                          </asp:TemplateField>
                                                           
                                                          
                                                         
                                                    </Columns>
                                                 </asp:GridView>
                                                 <table  style="width: 100%" >
                                                    <tr>
                                                        <td style="width: 120px; height: 18px;">
                                                            &nbsp;
                                                        </td>
                                                        <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px; ">
                                                            &nbsp;
                                                        </td>
                           
                                                        <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px; width:100px;">
                                                           &nbsp;
                               
                                                        </td>
                                                        <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:250px;">
                                                            &nbsp;
                                                        </td>
                          
                           
                                                        <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px; ">
                                                                &nbsp;</td>
                                                        <td style="text-align: right; font-family: Tahoma; font-size: small; height: 18px;">
                                                            
                                                        </td>
                                                    </tr>
                                                 </table>
             </dx:SplitterContentControl>
            </ContentCollection>
        </dx:SplitterPane>
        </Panes>
    </dx:ASPxSplitter>
                                              
    <br />
    <dx:ASPxCallbackPanel ID="ASPxCallback1" runat="server" ClientInstanceName="Callback" >
        <ClientSideEvents EndCallback="function(s, e) { LoadingPanel.Hide(); }" />
<ClientSideEvents EndCallback="function(s, e) { LoadingPanel.Hide(); }"></ClientSideEvents>
            <PanelCollection>
                <dx:PanelContent ID="PanelContent2" runat="server" SupportsDisabledAttribute="True"></dx:PanelContent>
            </PanelCollection>
    </dx:ASPxCallbackPanel>
    <dx:ASPxLoadingPanel ID="ASPxLoadingPanel1" ClientInstanceName="LoadingPanel" runat="server" Width="250px" Height="150px" 
    CssFilePath="~/App_Themes/Aqua/{0}/styles.css" CssPostfix="Aqua" SpriteCssFilePath="~/App_Themes/Aqua/{0}/sprite.css" >
    </dx:ASPxLoadingPanel>

    <dx:ASPxPopupControl ID="PopupMsg" ClientInstanceName="PopupMsg"
            runat="server" PopupHorizontalAlign="WindowCenter" PopupVerticalAlign="TopSides"
            HeaderText="Popup Msg" CloseAction="CloseButton" AllowDragging="True" 
        AutoUpdatePosition="True" Modal="True" Width="450px" 
        CssFilePath="~/App_Themes/BlackGlass/{0}/styles.css" CssPostfix="BlackGlass" 
        SpriteCssFilePath="~/App_Themes/BlackGlass/{0}/sprite.css">                        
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
                        <tr>
                            <td align="center">
                                <dx:ASPxLabel ID="lblAppNo" runat="server" Font-Names="Tahoma" Font-Size="Medium" Font-Bold="true" Style="color: #006633"></dx:ASPxLabel>
                            </td>
                        </tr>
                        <tr>
                            <td align="center">
                                <dx:ASPxLabel ID="lblContract" runat="server" Font-Names="Tahoma" Font-Size="Medium" Font-Bold="true" Style="color: blue"></dx:ASPxLabel>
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

       

         <!--  Product Popup -->
        <!--  Note Popup -->
                
                
                        </dx:PanelContent>
</PanelCollection>
                </dx:ASPxRoundPanel>
                
            </td>
        </table>
</asp:Content>

