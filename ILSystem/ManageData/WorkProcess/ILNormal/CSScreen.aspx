<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CSScreen.aspx.cs" Inherits="CSScreen_FullAddr_AddrHis" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">
    <title></title>
<script type="text/javascript">
    function autoResize(id) {
        var newheight;
        var newwidth;
        if (document.getElementById(id)) {

            //newheight = document.getElementById(id).contentWindow.document.body.scrollHeight;
            //newwidth = document.getElementById(id).contentWindow.document.body.scrollWidth;
            newwidth = (screen.width - 50);
            newheight = (screen.height * 0.88);
        }
        document.getElementById(id).style.height = (newheight) + "px";
        document.getElementById(id).style.width = (newwidth) + "px";
    }
</script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <iframe id="CSScreen" runat="server" style="width: 100%; height: 700px;"></iframe>
            </ContentTemplate>
        </asp:UpdatePanel>
    </div>
    </form>
</body>
</html>