<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="~/Admin/UIService/Menu/AdminMenu.ascx.cs" Inherits="EBWebTemplate.Admin.Menu.AdminMenu" %>
<%@ Register Assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxMenu" TagPrefix="dxm" %>
<%@ Register Assembly="DevExpress.Web.v11.1, Version=11.1.7.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" Namespace="DevExpress.Web.ASPxRoundPanel" TagPrefix="dxrp" %>


<div>
    
<dxm:ASPxMenu EnableViewState="False" EnableClientSideAPI="True" ID="ASPxAdminMenu" 
        AutoSeparators="RootOnly" runat="server" ShowPopOutImages="True" 
        CssFilePath="~/App_Themes/DevEx/{0}/styles.css" CssPostfix="DevEx" 
        SpriteCssFilePath="~/App_Themes/DevEx/{0}/sprite.css">
<%-- BeginRegion Items --%>
    <Items >
        <dxm:MenuItem Text="Home" Name="home" NavigateUrl="../Home/Home.aspx">
            
        </dxm:MenuItem>
        <dxm:MenuItem Text="Item Template" Name="item">			                                
            <SubMenuStyle Paddings-Padding="8px" Font-Size="10px" Font-Names="Verdana" 
                Wrap="False" ForeColor="#000000" >
<Paddings Padding="8px"></Paddings>
            </SubMenuStyle>
            <Items>
                <dxm:MenuItem Text="ASP.NET" Name="aspdotnet">
<%-- EndRegion --%>
<%-- BeginRegion MenuItemTemplate --%>
                    <Template>
                        						                    
                    </Template>
<%-- EndRegion --%>
<%-- BeginRegion Items --%>
                </dxm:MenuItem>
                <dxm:MenuItem Text="Announcements" Name="announcements">
                    <Template>
                        				                    
                    </Template>
                </dxm:MenuItem>
                <dxm:MenuItem Text="Building Controls" Name="building">
                    <Template>
                        		                    
                    </Template>
                </dxm:MenuItem>
                <dxm:MenuItem Text="Graphic Designer" Name="graphic">
                    <Template>
                        			                    
                    </Template>
                </dxm:MenuItem>
                <dxm:MenuItem Text="Web Controls" Name="webcontrols">
                    <Template>
                        			                    
                    </Template>
                </dxm:MenuItem>
                <dxm:MenuItem Text="Web Services" Name="webservices">
                    <Template>
                        				                    
                    </Template>
                </dxm:MenuItem>
                <dxm:MenuItem Text="Email" Name="email" BeginGroup="true">
                    <Template>
                                
                    </Template>
                </dxm:MenuItem>
            </Items>
        </dxm:MenuItem>
    </Items>
<%-- EndRegion --%>
    <LoadingPanelImage Url="~/App_Themes/DevEx/Web/Loading.gif">
    </LoadingPanelImage>
    <ItemSubMenuOffset FirstItemX="2" LastItemX="2" X="2" />
    <ItemStyle DropDownButtonSpacing="10px" PopOutImageSpacing="10px" />
    <LoadingPanelStyle ImageSpacing="5px">
    </LoadingPanelStyle>
    <SubMenuStyle GutterImageSpacing="9px" GutterWidth="3px" />
</dxm:ASPxMenu>


</div>