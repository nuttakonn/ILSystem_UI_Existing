<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="reportDaliyApplicationNew.aspx.cs" Inherits="ILSystem.ManageData.WorkProcess.Report.Report_DailyApplicationNew.REPORT.reportDaliyApplicationNew" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body> 
    <form id="form1" runat="server" style="align-content:center;">
        
        <div style="align-content:center; background-color:#BAC9DD;">
           <CR:CrystalReportViewer ID="crpDaliyApplicationNew" runat="server" Width="100%" AutoDataBind="true" ShowAllPageIds="True" GroupTreeStyle-ShowLines="False" HasToggleGroupTreeButton="false" HasCrystalLogo="False" Height="50px" ToolPanelView="None"/>    
        </div>
    </form>
</body>
</html>
