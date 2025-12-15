<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="center.aspx.cs" Inherits="Car.Web.admin.center" %>
<%@ Import namespace="Car.Common" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
<title>管理首页</title>
<link href="images/style.css" rel="stylesheet" type="text/css" />
</head>
<body class="mainbody">
<form id="form1" runat="server">
<div class="navigation nav_icon">你好，<i><%=admin_info.user_name %>(<%=new Car.BLL.manager_role().GetTitle(admin_info.role_id) %>)</i>，欢迎进入后台管理中心</div>
<div class="line10"></div>
<div class="nlist1">
	<ul>
    	<li>本次登录IP：<asp:Literal ID="litIP" runat="server" Text="-" /></li>
        <li>上次登录IP：<asp:Literal ID="litBackIP" runat="server" Text="-" /></li>
        <li>上次登录时间：<asp:Literal ID="litBackTime" runat="server" Text="-" /></li>
    </ul>
</div>

<div class="line10"></div>
<div class="nlist2 clearfix">
    <h2>站点信息</h2>
    <ul>
    	<li>站点名称：<%=siteConfig.webname %></li>
        <li>公司名称：<%=siteConfig.webcompany %></li>
        <li>网站域名：<%=siteConfig.weburl %></li>
        <li>安装目录：<%=siteConfig.webpath %></li>
        <li>网站管理目录：<%=siteConfig.webmanagepath %></li>
        <li>附件上传目录：<%=siteConfig.attachpath %></li>
        <li>服务器名称：<%=Server.MachineName%> </li>
        <li>服务器IP：<%=Request.ServerVariables["LOCAL_ADDR"] %></li>
        <li>NET框架版本：<%=Environment.Version.ToString()%></li>
        <li>操作系统：<%=Environment.OSVersion.ToString()%></li>
        <li>IIS环境：<%=Request.ServerVariables["SERVER_SOFTWARE"]%></li>
        <li>服务器端口：<%=Request.ServerVariables["SERVER_PORT"]%></li>
        <li>目录物理路径：<%=Request.ServerVariables["APPL_PHYSICAL_PATH"]%></li>
        <li>系统版本：V<%=DTKeys.ASSEMBLY_VERSION %></li>
        <li>升级通知：<asp:Literal ID="LitUpgrade" runat="server"/>
        </li>
    </ul>
    <div class="line10"></div>
</div>

<div class="clear" style="height:20px;"></div>


</form>
</body>
</html>