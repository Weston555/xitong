<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="servicereport.aspx.cs" Inherits="Car.Web.admin.cost.servicereport" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
<title>维修业务信息统计</title>
<link type="text/css" rel="stylesheet" href="../../scripts/ui/skins/Aqua/css/ligerui-all.css" />
<link type="text/css" rel="stylesheet" href="../images/style.css" />
<link type="text/css" rel="stylesheet" href="../../css/pagination.css" />
<script type="text/javascript" src="../../scripts/jquery/jquery-1.3.2.min.js"></script>
<script type="text/javascript" src="../../scripts/ui/js/ligerBuild.min.js"></script>
<script type="text/javascript" src="../js/function.js"></script>

<link rel="stylesheet" type="text/css" href="../JqueryUI/themes/default/easyui.css"/>
<link rel="stylesheet" type="text/css" href="../JqueryUI/themes/icon.css"/>
<script type="text/javascript" src="../JqueryUI/jquery-1.8.0.min.js"></script>
<script type="text/javascript" src="../JqueryUI/jquery.easyui.min.js"></script>
<script type="text/javascript" src="../JqueryUI/easyui-lang-zh_CN.js"></script>
<script type="text/javascript">
    function setKey() {

        if ($("#txtKeywords").val() != "") {
            $("#txtKeywords").val("");
        }
    }
    function setKey_w() {

        if ($("#txtworker").val() != "") {
            $("#txtworker").val("");
        }
    }
    function initkey() {
        if ($("#txtKeywords").val() == "") {
            $("#txtKeywords").val("输入客户姓名或车牌号");
        }
        if ($("#txtworker").val() == "") {
            $("#txtworker").val("输入销售或施工人员姓名");
        }
    }
    function clearkey() {
        if ($("#txtKeywords").val() == "输入客户姓名或车牌号") {
            $("#txtKeywords").val("");
        }
    }
    function preview() {
        bdhtml = window.document.body.innerHTML;
        sprnstr = "<!--startprint-->";
        eprnstr = "<!--endprint-->";
        prnhtml = bdhtml.substr(bdhtml.indexOf(sprnstr) + 17);
        prnhtml = prnhtml.substring(0, prnhtml.indexOf(eprnstr));
        window.document.body.innerHTML = prnhtml;
        window.print();
        window.close();
    }
</script>
 <style type="text/css">
      @media Print { .Noprn { DISPLAY: none }}
</style>
</head>
<body class="mainbody" onload="initkey()">
<form id="form1" runat="server">
    <div class="navigation">首页 &gt; 维修业务信息统计 &gt; 统计列表</div>
    <div class="tools_box">
	    <div class="tools_bar">
            <div class="search_box">
            <asp:DropDownList ID="ddlCartypeId" runat="server" CssClass="select2" ></asp:DropDownList>&nbsp;
	    <asp:DropDownList ID="ddlServiceId" runat="server" CssClass="select2">
        </asp:DropDownList>&nbsp;
            日期：<input name="rq_s" type="text" id="rq_s" size="10" maxlength="10"  class="easyui-datebox" required="required" value="<%=rq_s %>" readonly="readonly" />&nbsp;至&nbsp;
            <input name="rq_e" type="text" id="rq_e" size="10" maxlength="10"  class="easyui-datebox" required="required" value="<%=rq_e %>" readonly="readonly" />
         
			    &nbsp;<asp:TextBox ID="txtKeywords" runat="server" CssClass="txtInput" onclick="setKey()" ></asp:TextBox>
                 &nbsp;<asp:TextBox ID="txtworker" runat="server" CssClass="txtInput" onclick="setKey_w()" ></asp:TextBox>
               &nbsp;  <asp:Button ID="btnSearch" runat="server" Text="统 计" CssClass="btnSearch" onclick="btnSearch_Click" OnClientClick="clearkey()" />
		    </div>
           
        </div>
        <div class="select_box">
        
         <a>提示：输入客户姓名或者车牌号、选择日期、选择客户车辆类型、选择服务项目后，点击统计，进行数据统计、汇总。</a>
        </div>
    </div>

    <!--列表展示.开始-->
     <!--startprint-->
    <table width="100%" border="0" cellspacing="0" cellpadding="0" class="msgtable">
        <%=report %>
   
      </table>
         <!--endprint-->
    <!--列表展示.结束-->
    <div>

    </div>
   
    <div class="line15"></div>
    <div class="page_box">
      <div id="PageContent" runat="server" class="flickr right"></div>
      <div class="left">
        <input type="button" name="print" value="预览并打印" width="50px" onclick="preview()"/>
      </div>
    </div>
    <div class="line10"></div>
</form>
</body>
</html>
