<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Inquiry.ascx.cs" Inherits="ILSystem.ManageData.WorkProcess.Report.Report_Speedtime.Inquiry" %>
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
                        Report Speed Time
                    </HeaderTemplate>
                    <PanelCollection>
<dx:PanelContent runat="server" SupportsDisabledAttribute="True">
    <table style="border: thin dotted #CCCCCC; width: 1000px">
        <tr>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:97px;">
                <asp:Label ID="Label7" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Appl Date :"></asp:Label>
            </td>
            <td style="width: 150px; height: 18px;">
                <asp:Panel ID="Panel1" runat="server" Width="300px">
                    <asp:TextBox ID="E_datefrom" runat="server" Width="92px"></asp:TextBox>
                    <cc1:CalendarExtender ID="CalendarExtender1" runat="server" Enabled="True" 
                        Format="dd/MM/yyyy" PopupButtonID="ImageButton1" TargetControlID="E_datefrom">
                    </cc1:CalendarExtender>
                    <asp:ImageButton ID="ImageButton1" runat="server" ImageAlign="Bottom" 
                        ImageUrl="~/ManageData/Images/CalendarBtn.gif" />
                    &nbsp;-
                    <asp:TextBox ID="E_dateto" runat="server" Width="92px"></asp:TextBox>
                    <cc1:CalendarExtender ID="E_dateto_CalendarExtender" runat="server" 
                        Enabled="True" Format="dd/MM/yyyy" PopupButtonID="ImageButton2" 
                        TargetControlID="E_dateto">
                    </cc1:CalendarExtender>
                    <asp:ImageButton ID="ImageButton2" runat="server" ImageAlign="Bottom" 
                        ImageUrl="~/ManageData/Images/CalendarBtn.gif" />
                </asp:Panel>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:107px; ">
                <asp:Label ID="Label15" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Branch :"></asp:Label>
            </td>
            <td align="left" 
                style="font-family: Tahoma; font-size: small; height: 18px;width:150px;">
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
                    Text="Result Date :"></asp:Label>
            </td>
            <td style="width: 163px; height: 18px; width:9px;">
                <asp:Panel ID="Panel2" runat="server" Width="300px">
                    <asp:TextBox ID="E_resultdatefrom" runat="server" Width="92px"></asp:TextBox>
                    <cc1:CalendarExtender ID="CalendarExtender3" runat="server" Enabled="True" 
                        Format="dd/MM/yyyy" PopupButtonID="ImageButton3" TargetControlID="E_resultdatefrom">
                    </cc1:CalendarExtender>
                    <asp:ImageButton ID="ImageButton3" runat="server" ImageAlign="Bottom" 
                        ImageUrl="~/ManageData/Images/CalendarBtn.gif" />
                    &nbsp;-
                    <asp:TextBox ID="E_resultdateto" runat="server" Width="92px"></asp:TextBox>
                    <cc1:CalendarExtender ID="CalendarExtender4" runat="server" 
                        Enabled="True" Format="dd/MM/yyyy" PopupButtonID="ImageButton4" 
                        TargetControlID="E_resultdateto">
                    </cc1:CalendarExtender>
                    <asp:ImageButton ID="ImageButton4" runat="server" ImageAlign="Bottom" 
                        ImageUrl="~/ManageData/Images/CalendarBtn.gif" />
                </asp:Panel>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px; width: 107px;">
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
                    Text="App No :"></asp:Label>
            </td>
            <td style="width: 163px; height: 18px; width:9px;">
                <dx:ASPxTextBox ID="E_appno" runat="server" Width="170px">
                </dx:ASPxTextBox>
            </td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px; width: 107px;">
                <asp:Label ID="Label17" runat="server" 
                    style="font-family: Tahoma; font-size: small; font-weight: 700;" 
                    Text="Excel Export :"></asp:Label>
            </td>
            <td align="left" 
                style="font-family: Tahoma; font-size: small; height: 18px; width: 250px;">
                <asp:CheckBox ID="C_excel" runat="server" Text="Export to Excel" />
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
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:107px; ">
                &nbsp;</td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px;width:250px;">
                &nbsp;</td>
            <td style="text-align: left; font-family: Tahoma; font-size: small; height: 18px; width:200px;">
                &nbsp;</td>
        </tr>
        <tr>
            <td class="dxtcRightAlignCell_Aqua" 
                style="font-family: Tahoma; font-size: small; height: 18px;width:97px;">
                &nbsp;</td>
            <td align="left" 
                style="height: 18px; text-align: left;" colspan="4">
                
                <div style="display:none;">
                <asp:Button ID="B_confirm" runat="server" Height="24px" 
                    OnClick="B_confirm_Click" 
                        Text="Confirm" 
                    Width="74px" />
                    </div>

                <asp:Button ID="B_confirm_show" runat="server" Height="24px" 
                    OnClick="B_confirm_Click" 
                    OnClientClick="javascript:return CheckRemarkLength(this);" 
                    Text="Preview" Width="135px" BackColor="#87CEFA" BorderColor="#87CEFA" 
                         ForeColor="#0040FF" BorderStyle="Outset" />

                <script type="text/javascript">
                    function CheckRemarkLength(me) {
                        me.disabled = true;
                        btn = document.getElementById('<%= B_confirm.ClientID%>');
                        btn.click();
                        return false;
                    }
                </script>
                    &nbsp; &nbsp;

                     <asp:Button ID="B_preview" runat="server" Height="24px" OnClick="B_preview_Click" 
                    Text="Generate Report" Width="115px" BackColor="#87CEFA" BorderColor="#87CEFA" 
                         ForeColor="#0040FF" BorderStyle="Outset" />
                     &nbsp; &nbsp;
                    <asp:Button ID="B_reset" runat="server" Height="24px" OnClick="B_reset_Click" Text="Reset" 
                    Width="105px" BackColor="#87CEFA" BorderColor="#87CEFA" 
                         ForeColor="#0040FF" BorderStyle="Outset"/>

            </td>
            <%--<td class="dxtcRightAlignCell_Aqua" 
                style="font-family: Tahoma; font-size: small; height: 18px;width:107px; ">
               
            </td>
            <td class="dxtcRightAlignCell_Aqua" 
                style="font-family: Tahoma; font-size: small; height: 18px;width:250px;">
                
            </td>
            <td class="dxtcRightAlignCell_Aqua" 
                style="font-family: Tahoma; font-size: small; height: 18px; width:200px;">
                &nbsp;</td>--%>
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
        <PagerStyle BackColor="#2461BF" ForeColor="White" HorizontalAlign="Left" />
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