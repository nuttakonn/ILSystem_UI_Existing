<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Inquiry2.ascx.cs" Inherits="UC_Inquiry2"  %>

<%@ Register assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxRoundPanel" tagprefix="dx" %>
<%@ Register assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxPanel" tagprefix="dx" %>
<%@ Register assembly="DevExpress.Web.ASPxEditors.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxEditors" tagprefix="dx" %>

<%@ Register assembly="DevExpress.Web.ASPxGridView.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxGridView" tagprefix="dx" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="cc1" %>

<%@ Register assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.Web.ASPxPopupControl" tagprefix="dx1" %>

<style type="text/css">
        
select
{
    font-family: Verdana, Arial, Helvetica, sans-serif;
    font-size: 90%;
}

    .style1
    {
        height: 18px;
        width: 130px;
    }
    .style2
    {
        text-align: right;
        height: 18px;
        width: 130px;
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
                    <HeaderTemplate>
                        Report Daily Application
                    </HeaderTemplate>
                    <PanelCollection>
<dx:PanelContent runat="server" SupportsDisabledAttribute="True">
    <table style="border: thin dotted #CCCCCC; width: 100%">
        <tr>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:97px;">
                <asp:Label ID="Label7" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Appl Date :"></asp:Label>
            </td>
            <td style="width: 163px; height: 18px; width:9px;">
                <asp:Panel ID="Panel1" runat="server" Width="320px">
                    <asp:TextBox ID="E_datefrom" runat="server" Width="92px"></asp:TextBox>
                    <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Enabled="True" 
                        Format="dd/MM/eeee" PopupButtonID="ImageButton1" TargetControlID="E_datefrom">
                    </cc1:CalendarExtender>
                    <asp:ImageButton ID="ImageButton1" runat="server" ImageAlign="Bottom" 
                        ImageUrl="~/ManageData/Images/CalendarBtn.gif" />
                    &nbsp;-
                    <asp:TextBox ID="E_dateto" runat="server" Width="92px"></asp:TextBox>
                    <cc1:CalendarExtender ID="E_dateto_CalendarExtender" runat="server" 
                        Enabled="True" Format="dd/MM/eeee" PopupButtonID="ImageButton2" 
                        TargetControlID="E_dateto">
                    </cc1:CalendarExtender>
                    <asp:ImageButton ID="ImageButton2" runat="server" ImageAlign="Bottom" 
                        ImageUrl="~/ManageData/Images/CalendarBtn.gif" />
                </asp:Panel>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; " 
                class="style1">
                <asp:Label ID="Label15" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Branch :"></asp:Label>
            </td>
            <td align="left" 
                style="font-family: Tahoma; font-size: small; height: 18px;width:250px;">
                <dx:ASPxComboBox ID="D_branch" runat="server" ValueType="System.String">
                </dx:ASPxComboBox>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px; width:200px;">
                &nbsp;</td>
        </tr>
        <tr>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px; width: 97px;">
                <asp:Label ID="Label8" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Appl Type :"></asp:Label>
            </td>
            <td style="width: 163px; height: 18px; width:9px;">
                <dx:ASPxComboBox ID="D_apptype" runat="server" ValueType="System.String" 
                    Width="200px">
                    <Items>
                        <dx:ListEditItem Selected="True" Text="IL Normal" Value="01" />
                        <dx:ListEditItem Text="IL Using Card" Value="02" />
                        <dx:ListEditItem Text="IL EDC" Value="EDC" />
                    </Items>
                </dx:ASPxComboBox>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; " 
                class="style1">
                <asp:Label ID="Label11" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Vendor :"></asp:Label>
            </td>
            <td align="left" 
                style="font-family: Tahoma; font-size: small; height: 18px; width: 250px;">
                <dx:ASPxTextBox ID="E_vendor" runat="server" Width="170px">
                </dx:ASPxTextBox>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px; width: 200px;">
                &nbsp;</td>
        </tr>
        <tr>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px; width: 97px;">
                <asp:Label ID="Label6" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Status :"></asp:Label>
            </td>
            <td style="width: 163px; height: 18px; width:9px;">
                <dx:ASPxComboBox ID="D_status" runat="server" ValueType="System.String" 
                    DropDownRows="15" SelectedIndex="0" Width="200px">
                    <Items>
                        <dx:ListEditItem Selected="True" Text="ALL Status" Value=" " />
                        <dx:ListEditItem Text="PD11 : เอกสาร Consent ไม่สมบูรณ์" Value="PD11" />
                        <dx:ListEditItem Text="PD08 : ขอเอกสารเพิ่มเติมจากลูกค้า" Value="PD08" />
                        <dx:ListEditItem Text="PD19 : Waiting for Judgment Step1" Value="PD19" />
                        <dx:ListEditItem Text="KEY-IN STEP1" Value="STEP1" />
                        <dx:ListEditItem Text="Interview Process" Value="INT" />
                        <dx:ListEditItem Text="Interview Pending" Value="INTPD" />
                        <dx:ListEditItem Text="KESSAI Process" Value="KESSAI" />
                        <dx:ListEditItem Text="Approve" Value="AP" />
                        <dx:ListEditItem Text="Reject" Value="RJ" />
                        <dx:ListEditItem Text="Cancel" Value="CN" />
                    </Items>
                </dx:ASPxComboBox>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; " 
                class="style1">
                <asp:Label ID="Label17" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Interview Result :"></asp:Label>
            </td>
            <td align="left" 
                style="font-family: Tahoma; font-size: small; height: 18px; width: 250px;">
                <dx:ASPxTextBox ID="E_interview" runat="server" Width="100px">
                </dx:ASPxTextBox>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px; width: 200px;">
                &nbsp;</td>
        </tr>
        <tr>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:97px;">
                <div style="float:left;">
                </div>
                <asp:Label ID="Label16" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" Text="ID No :"></asp:Label>
            </td>
            <td style="width: 163px; height: 18px; width:9px;">
                <dx:ASPxTextBox ID="E_idno" runat="server" Width="170px">
                </dx:ASPxTextBox>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; " 
                class="style1">
                <asp:Label ID="Label18" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Kessai Result:"></asp:Label>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:250px;">
                <dx:ASPxTextBox ID="E_kessai" runat="server" Width="100px">
                </dx:ASPxTextBox>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px; width:200px;">
                &nbsp;</td>
        </tr>
        <tr>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:97px;">
                <asp:Label ID="Label19" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Export Excel :"></asp:Label>
            </td>
            <td style="width: 163px; height: 18px; width:9px;">
                <asp:CheckBox ID="C_excel" runat="server" Text="Export to Excel" 
                    Width="150px" />
            </td>
            <td class="style1" 
                style="text-align: left; font-family: Tahoma; font-size: small; ">
                &nbsp;</td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:250px;">
                &nbsp;</td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px; width:200px;">
                &nbsp;</td>
        </tr>
        <tr>
            <td class="dxtcRightAlignCell_Aqua" 
                style="font-family: Tahoma; font-size: small; height: 18px;width:97px;">
                <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Button" />
            </td>
            <td align="right" 
                style="width: 163px; height: 18px; width:9px; text-align: right;">
                
                <div style="display:none;">
                <asp:Button ID="B_confirm" runat="server" Height="24px" 
                    OnClick="B_confirm_Click" 
                        Text="Confirm" 
                    Width="74px" />
                    </div>

                <asp:Button ID="B_confirm_show" runat="server" Height="24px" 
                    OnClick="B_confirm_Click" 
                    OnClientClick="javascript:return CheckRemarkLength(this);" 
                    Text="Generate Report" 
                    BackColor="#87CEFA" BorderColor="#87CEFA" 
                    ForeColor="#0040FF" BorderStyle="Outset"/>

                <script type="text/javascript">
                    function CheckRemarkLength(me) {
                        me.disabled = true;
                        btn = document.getElementById('<%= B_confirm.ClientID%>');
                        btn.click();
                        return false;
                    }
                </script>

            </td>
            <td class="style2" 
                style="font-family: Tahoma; font-size: small; ">
                <asp:Button ID="B_preview" runat="server" OnClick="B_preview_Click" 
                    Text="Preview" Width="105px" BackColor="#87CEFA" BorderColor="#87CEFA" 
                         ForeColor="#0040FF" BorderStyle="Outset"/>
            </td>
            <td class="dxtcRightAlignCell_Aqua" 
                style="font-family: Tahoma; font-size: small; height: 18px;width:250px;">
                <asp:Button ID="B_reset" runat="server" OnClick="B_reset_Click" Text="Reset" 
                    Width="105px" BackColor="#87CEFA" BorderColor="#87CEFA" 
                         ForeColor="#0040FF" BorderStyle="Outset"/>
            </td>
            <td class="dxtcRightAlignCell_Aqua" 
                style="font-family: Tahoma; font-size: small; height: 18px; width:200px;">
                &nbsp;</td>
        </tr>
    </table>
    <asp:Label ID="lblMsg" runat="server" Font-Bold="True" Font-Size="Medium" 
        ForeColor="Red" Height="18px"></asp:Label>
    <br />
    <asp:GridView ID="GridView1" runat="server" AllowPaging="True" 
        BorderStyle="Groove" CellPadding="4" ForeColor="#333333" 
        OnPageIndexChanging="GridView1_PageIndexChanging" 
        OnRowDataBound="GridView1_RowDataBound" PageSize="30">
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
    </asp:GridView>
                        <br />
                        </dx:PanelContent>
</PanelCollection>
                </dx:ASPxRoundPanel>

                            </td>
                        </tr>
                        </table>     