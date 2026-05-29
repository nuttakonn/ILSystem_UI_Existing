<%@ Page Title="" Language="C#" MasterPageFile="~/ManageData/MasterSite/ChgManage_BlankSite.Master" AutoEventWireup="true" CodeBehind="Set_Receive_Fax_Document.aspx.cs" Inherits="ManageData_WorkProcess_Set_Receive_Fax" %>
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
                        Set Receive Fax Document 
                    </HeaderTemplate>
                    <PanelCollection>
<dx:PanelContent runat="server" SupportsDisabledAttribute="True">
    <table width="100%">
        <tr>
            <td style="text-align: left; font-family: Tahoma; font-size: small; width:150px;height:24px;">
                <asp:Label ID="Label1" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Select Application date" Width="150px"></asp:Label>
            </td>
             <td style="text-align: left; font-family: Tahoma; font-size: small; width:500px;height:24px;" >
                <div style="float:left;">
                <dx:ASPxTextBox ID="txt_date" runat="server" Width="100px" >
                    <MaskSettings AllowMouseWheel="False" Mask="99/99/9999" />
                 </dx:ASPxTextBox>
                    <asp:HiddenField ID="Hid_date_97" runat="server" />
                 </div>
                 <%--<asp:TextBox ID="txt_date" runat="server" Width="100px"></asp:TextBox>&nbsp;&nbsp;--%>
                <%-- <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Enabled="True" 
                                Format="dd/MM/eeee" PopupButtonID="ImageButton1" 
                                TargetControlID="txt_date">
                 </cc1:CalendarExtender>
                 <asp:ImageButton ID="ImageButton1" runat="server" ImageAlign="Bottom" ImageUrl="~/Images/CalendarBtn.gif" />--%>
                 <div style="float:left;">
                 <asp:Button ID="btn_find_date" runat="server" Text="Search" Width="120px" 
                     BackColor="#87CEFA" BorderColor="#87CEFA" ForeColor="#0040FF" 
                     BorderStyle="Outset" OnClick="btn_find_date_Click"></asp:Button> 
                 </div>            
             </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; width:500px;height:24px;" >
                &nbsp;
            </td>
        </tr>
    </table>
    <br />
    <br />
    <dx:ASPxSplitter runat="server" ID="SP_1" Width="100%" Height="150px" Orientation="Horizontal">
        <Panes>
             <dx:SplitterPane ScrollBars="Horizontal" Size="50%"  ShowCollapseBackwardButton="True">
                <Separator>
                    <ButtonStyle><Border BorderColor="Aqua"></Border></ButtonStyle>
                </Separator>
                <ContentCollection>
                    <dx:SplitterContentControl ID="SplitterContentControl1" runat="server" Height="300px" Width="400px">
                        <asp:GridView ID="gv_Date" runat="server" AutoGenerateColumns="False" 
                            BackColor="White" PageSize="15" 
                            BorderColor="#DEDFDE" BorderStyle="Solid" BorderWidth="1px" CellPadding="4" 
                            EnableModelValidation="True" ForeColor="Black"  GridLines="Vertical" 
                            Width="99%"  
                            EmptyDataText="No records found" >
                            <emptydatarowstyle backcolor="#D4668D" forecolor="#FFFFFF" Font-Bold="true" HorizontalAlign="center"/>
                            <AlternatingRowStyle BackColor="White" />
                            <FooterStyle BackColor="#CCCC99" />
                            <HeaderStyle BackColor="#87CEFA" Font-Bold="True" ForeColor="Black" />
                            <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
                            <RowStyle BackColor="#F7F7DE" />
                            <SelectedRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
                            <Columns>  
                                <asp:TemplateField HeaderText="HQ">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_HQ" runat="server" Text='<%#Eval("SUMHQ")%>' ></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle"  />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="50px"  />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="URT">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_URT" runat="server" Text='<%#Eval("SUMURT")%>' ></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="50px"/>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Completed document">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_compl" runat="server" Text='<%#Eval("SUMCOMP")%>' ></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="50px"/>
                                </asp:TemplateField>   
                                <asp:TemplateField HeaderText="Incompleted document">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_inComplete" runat="server" Text='<%#Eval("SUMNOTCOMP")%>' ></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="50px"/>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Total Application In">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_total_App" runat="server" Text='<%#Eval("TOTALCASE")%>' ></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="50px"/>
                                </asp:TemplateField>                                                   
                        </Columns>
                        </asp:GridView>    
                    </dx:SplitterContentControl>
                </ContentCollection>
            </dx:SplitterPane>
             <dx:SplitterPane ScrollBars="Both">
                <ContentCollection>
                    <dx:SplitterContentControl ID="SplitterContentControl2" runat="server" Height="300px" Width="100%">
                        <asp:GridView ID="gv_time" runat="server" AutoGenerateColumns="False" BackColor="White" PageSize="15" 
                            BorderColor="#DEDFDE" BorderStyle="Solid" BorderWidth="1px" CellPadding="4" 
                            EnableModelValidation="True" ForeColor="Black"  GridLines="Vertical" Width="99%" AllowPaging="True" 
                            EmptyDataText="No records found" >
                            <emptydatarowstyle backcolor="#D4668D" forecolor="#FFFFFF" Font-Bold="true" HorizontalAlign="center"/>
                            <AlternatingRowStyle BackColor="White" />
                            <FooterStyle BackColor="#CCCC99" />
                            <HeaderStyle BackColor="#87CEFA" Font-Bold="True" ForeColor="Black" />
                            <PagerStyle BackColor="#F7F7DE" ForeColor="Black" HorizontalAlign="Right" />
                            <RowStyle BackColor="#F7F7DE" />
                            <SelectedRowStyle BackColor="#CE5D5A" Font-Bold="True" ForeColor="White" />
                            <Columns>  
                                <asp:TemplateField HeaderText="Time">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_FXTM" runat="server" Text='<%#Eval("FXTM_")%>' ></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"  />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Total Applcation In : Day">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_Day" runat="server" Text='<%#Eval("TOTALCASE_DAY")%>' ></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="Application In: 1 Hour">
                                    <ItemTemplate>
                                        <asp:Label ID="lb_TOTALCASE" runat="server" Text='<%#Eval("TOTALCASE")%>' ></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
                                    <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
                                </asp:TemplateField>                                                   
                        </Columns>
                        </asp:GridView>   
                    </dx:SplitterContentControl>
                </ContentCollection>
            </dx:SplitterPane>
        </Panes>
    </dx:ASPxSplitter>
    <br />
   <%-- <table width="100%">
        <tr>
            <td style="text-align: left; font-family: Tahoma; font-size: small; width:150px;height:24px;">
                <asp:Label ID="Label2" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Find Name" Width="150px"></asp:Label>
            </td>
             <td style="text-align: left; font-family: Tahoma; font-size: small; width:500px;height:24px;" >
                 <asp:TextBox ID="txt_find_name" runat="server" Width="100px"></asp:TextBox>&nbsp;&nbsp;
                 <asp:Button ID="btn_search_name" runat="server" Text="Search" Width="120px" BackColor="#87CEFA" BorderColor="#87CEFA" ForeColor="#0040FF" BorderStyle="Outset"></asp:Button>             </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; width:500px;height:24px;" >
                &nbsp;
            </td>
        </tr>
    </table>--%>
    <br />
    <asp:Panel runat="server" ID="PN_1" ScrollBars="Vertical" Height="150px">
    <asp:GridView ID="gv_cust" runat="server" AutoGenerateColumns="False" 
        BackColor="White" PageSize="15" 
    BorderColor="#DEDFDE" BorderStyle="Solid" BorderWidth="1px" CellPadding="4" 
    EnableModelValidation="True" ForeColor="Black"  GridLines="Vertical" 
        Width="99%" AllowPaging="false" 
    EmptyDataText="No records found" ro OnRowCommand="gv_cust_RowCommand">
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
                        CommandName="Sel" Text="Edit" CommandArgument='<%# Container.DataItemIndex %>'></asp:LinkButton>
            </ItemTemplate>
            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="50px" />
            <ItemStyle HorizontalAlign="Center" VerticalAlign="Top" />
        </asp:TemplateField>
       <%-- <asp:TemplateField HeaderText="Delete">
            <ItemTemplate>
                <asp:LinkButton ID="LinkButton_Del" runat="server" CausesValidation="False" 
                        CommandName="Del" Text="Del" CommandArgument='<%# Container.DataItemIndex %>'></asp:LinkButton>
            </ItemTemplate>
            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="50px" />
            <ItemStyle HorizontalAlign="Center" VerticalAlign="Top" />
        </asp:TemplateField>--%>
        <asp:TemplateField HeaderText="App Date">
            <ItemTemplate>
                <asp:Label ID="lb_appDate" runat="server" Text='<%#Eval("D1APDT")%>' ></asp:Label>
            </ItemTemplate>
            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"  />
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Name - Surname">
            <ItemTemplate>
                <asp:Label ID="lb_name" runat="server" Text='<%#Eval("D1TNAM")%>' ></asp:Label>
            </ItemTemplate>
            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="App No">
            <ItemTemplate>
                <asp:Label ID="lb_AppNo" runat="server" Text='<%#Eval("D1SRNO")%>' ></asp:Label>
            </ItemTemplate>
            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
        </asp:TemplateField>   
        <asp:TemplateField HeaderText="ID Number">
            <ItemTemplate>
                <asp:Label ID="lb_ID_Number" runat="server" Text='<%#Eval("D1IDNO")%>' ></asp:Label>
            </ItemTemplate>
            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Vendor Code">
            <ItemTemplate>
                <asp:Label ID="lb_vendor_code" runat="server" Text='<%#Eval("D1VNID")%>' ></asp:Label>
            </ItemTemplate>
            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
        </asp:TemplateField>  
        <asp:TemplateField HeaderText="Receive Fax Time">
            <ItemTemplate>
                <asp:Label ID="lb_receive_fax_time" runat="server" Text='<%#Eval("D1FXTM1")%>' ></asp:Label>
            </ItemTemplate>
            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="Completed Document">
            <ItemTemplate>
                <asp:Label ID="lb_compleated_doc" runat="server" Text='<%#Eval("D1DCCM")%>' ></asp:Label>
            </ItemTemplate>
            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
        </asp:TemplateField>
        <asp:TemplateField HeaderText="Remark">
            <ItemTemplate>
                <asp:Label ID="lb_Remark" runat="server" Text='<%#Eval("D1RMAK")%>' ></asp:Label>
            </ItemTemplate>
            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
        </asp:TemplateField> 
        <asp:TemplateField HeaderText="User">
            <ItemTemplate>
                <asp:Label ID="lb_User" runat="server" Text='<%#Eval("D1UPUS")%>' ></asp:Label>
            </ItemTemplate>
            <ItemStyle HorizontalAlign = "Center" VerticalAlign="Middle" />
            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top"/>
        </asp:TemplateField>                                              
</Columns>
</asp:GridView>
</asp:Panel>
<br/>
<table width="100%">
        <tr>
            <td style="text-align: left; font-family: Tahoma; font-size: small; width:150px;height:24px; background-color:#87CEFA" colspan="4" >
                <asp:Label ID="lb_oper" runat="server" Font-Bold="true" Font-Size="Medium" ForeColor="Blue">Insert Data</asp:Label>
            </td>
        </tr>
        <tr>
            <td style="text-align: left; font-family: Tahoma; font-size: small; width:150px;height:24px;">
                <asp:Label ID="Label3" runat="server" style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Application Date" Width="150px"></asp:Label>
            </td>
             <td style="text-align: left; font-family: Tahoma; font-size: small; width:500px;height:24px;" >
                 <dx:ASPxTextBox ID="txt_appDate" runat="server" Width="100px" >
                    <MaskSettings AllowMouseWheel="False" Mask="99/99/9999" />
                 </dx:ASPxTextBox>
                 <%--<asp:TextBox ID="txt_appDate" runat="server" Width="100px"></asp:TextBox>--%>            
             </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; width:150px;height:24px;" >
               <asp:Label ID="Label5" runat="server" style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Application No." Width="150px"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; width:500px;height:24px;" >
                 <dx:ASPxTextBox ID="txt_AppNo" runat="server" Width="100px" Enabled ="false"  >
                     <MaskSettings Mask="99999999999" />
                 </dx:ASPxTextBox>          
             </td>
        </tr>
        
        <tr>
            <td style="text-align: left; font-family: Tahoma; font-size: small; width:150px;height:24px;">
                <asp:Label ID="Label8" runat="server" style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="ID No." Width="150px"></asp:Label>
            </td>
             <td style="text-align: left; font-family: Tahoma; font-size: small; width:500px;height:24px;" >
                 <dx:ASPxTextBox ID="txt_Id" runat="server" Width="120px">
                     <MaskSettings AllowMouseWheel="False" Mask="9999999999999" />
                 </dx:ASPxTextBox>            
                 <asp:HiddenField ID="hid_id_No" runat="server" />
             </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; width:150px;height:24px;" >
               <asp:Label ID="Label9" runat="server" style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Thai Name-Surname" Width="150px"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; width:500px;height:24px;" >
                 <asp:TextBox ID="txt_name" runat="server" Width="200px"></asp:TextBox>            
             </td>
        </tr>
        <tr>
            <td style="text-align: left; font-family: Tahoma; font-size: small; width:150px;height:24px;">
                <asp:Label ID="Label10" runat="server" style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Vendor" Width="150px"></asp:Label>
            </td>
             <td style="text-align: left; font-family: Tahoma; font-size: small; width:600px;height:24px;" colspan="3" >
                <div style="float:left;">
                    <dx:ASPxComboBox ID="D_vendor" runat="server" AutoPostBack="True" 
                    DropDownRows="10" DropDownStyle="DropDown" IncrementalFilteringMode="Contains" 
                              TabIndex="17" ValueType="System.String" 
                              Width="450px" OnTextChanged="D_vendor_TextChanged">
                              <ClientSideEvents TextChanged="function(s, e) {LoadingPanel_Step1.Show();}" />
                    </dx:ASPxComboBox>
                </div>
                <div style="float:left;">
                    <asp:Label ID="lb_count_vendor" runat="server" Width="250" Font-Size="Small" Font-Bold="true"  ForeColor="blue"></asp:Label>
                 </div>
                 <asp:Label ID="Label2" runat="server" Width="300" Font-Size="Small" Font-Bold="false"  ForeColor="blue" Text="ระบุตัวอักษรอย่างน้อย 3 ตัวและกดปุ่ม[ENTER]"></asp:Label>
             </td>
           
        </tr>
        <tr>
            <td style="text-align: left; font-family: Tahoma; font-size: small; width:150px;height:24px;">
                <asp:Label ID="Label12" runat="server" style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Receive fax time" Width="150px"></asp:Label>
            </td>
             <td style="text-align: left; font-family: Tahoma; font-size: small; width:100px;height:24px;" >
                 <dx:ASPxTextBox ID="txt_recFax" runat="server" Width="70">
                     <MaskSettings AllowMouseWheel="False" Mask="HH:mm" />
                 </dx:ASPxTextBox>           
                 <asp:HiddenField ID="HiddenField2" runat="server" />
             </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; width:150px;height:24px;" >
               <asp:Label ID="Label13" runat="server" style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Document" Width="150px"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; width:500px;height:24px;" >
                <asp:RadioButtonList ID="rb_document" runat="server" RepeatDirection= "Horizontal">
                    <asp:ListItem Text="Complete" Value="Y"></asp:ListItem>
                    <asp:ListItem Text="Incomplete" Value="N"></asp:ListItem>
                </asp:RadioButtonList>           
             </td>
        </tr>
        <tr>
            <td style="text-align: left; font-family: Tahoma; font-size: small; width:150px;height:24px;">
                <asp:Label ID="Label14" runat="server" style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Remark" Width="150px"></asp:Label>
                <asp:HiddenField ID="hid_oper" runat="server" />
            </td>
             <td style="text-align: left; font-family: Tahoma; font-size: small; width:500px;height:24px;" >
                 <asp:TextBox ID="txt_remark" runat="server" Width="300px"></asp:TextBox>            
             </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; width:150px;height:24px;" >
               <asp:Button ID="btn_add" runat="server" Text="Add" Width="120px"  
                    BackColor="#87CEFA" BorderColor="#87CEFA" ForeColor="#0040FF" 
                    BorderStyle="Outset" OnClick="btn_add_Click"></asp:Button> 
               
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; width:500px;height:24px;" >
                     <asp:Button ID="btn_clear" runat="server" Text="Clear" Width="120px" 
                    BackColor="#87CEFA" BorderColor="#87CEFA" ForeColor="#0040FF" 
                    BorderStyle="Outset" OnClick="btn_clear_Click"  ></asp:Button> 
                    &nbsp;&nbsp;
                     <asp:Button ID="btn_delete" runat="server" Text="Delete" Width="120px" 
                    BackColor="#87CEFA" BorderColor="#87CEFA" ForeColor="#0040FF" 
                    BorderStyle="Outset" OnClick="btn_delete_Click" ></asp:Button>     
                    
                    

             </td>
        </tr>
    </table>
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
                    <asp:HiddenField ID="HiddenField1" runat="server" />
                  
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

     
                                                       
                        <br />
      <dx1:ASPxLoadingPanel ID="ASPxLoadingPanel1" runat="server" 
          ClientInstanceName="LoadingPanel_Step1" Height="150px" Width="250px">
      </dx1:ASPxLoadingPanel>
    

   
                        </dx:PanelContent>
</PanelCollection>
                </dx:ASPxRoundPanel>

            </td>
            </tr>
        </table>
</asp:Content>

