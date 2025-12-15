<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="edit.aspx.cs" Inherits="Car.Web.admin.cost.edit"  ValidateRequest="false"%>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
<title>编辑消费信息</title>
<link href="../../scripts/ui/skins/Aqua/css/ligerui-all.css" rel="stylesheet" type="text/css" />
<link href="../images/style.css" rel="stylesheet" type="text/css" />
<script type="text/javascript" src="../../scripts/jquery/jquery-1.3.2.min.js"></script>
<script type="text/javascript" src="../../scripts/jquery/jquery.form.js"></script>
<script type="text/javascript" src="../../scripts/jquery/jquery.validate.min.js"></script> 
<script type="text/javascript" src="../../scripts/jquery/messages_cn.js"></script>
<script type="text/javascript" src="../../scripts/ui/js/ligerBuild.min.js"></script>
<script type="text/javascript" src="../js/function.js"></script>
<script type="text/javascript" charset="utf-8" src="../../editor/kindeditor-min.js"></script>
<script type="text/javascript" charset="utf-8" src="../../editor/lang/zh_CN.js"></script>

<script type="text/javascript" src="../../scripts/jquery/popup_layer.js"></script>

<script type="text/javascript">
    //加载编辑器
    $(function () {
        var editor = KindEditor.create('textarea[name="txtContent"]', {
            resizeType: 1,
            uploadJson: '../../tools/upload_ajax.ashx?action=EditorFile&IsWater=1',
            fileManagerJson: '../../tools/upload_ajax.ashx?action=ManagerFile',
            allowFileManager: true
        });

    });
    //表单验证
    $(function () {
        $("#form1").validate({
            invalidHandler: function (e, validator) {
                parent.jsprint("有 " + validator.numberOfInvalids() + " 项填写有误，请检查！", "", "Warning");
            },
            errorPlacement: function (lable, element) {
                //可见元素显示错误提示
                if (element.parents(".tab_con").css('display') != 'none') {
                    element.ligerTip({ content: lable.html(), appendIdTo: lable });
                }
            },
            success: function (lable) {
                lable.ligerHideTip();
            }
        });
    });
   
		$(document).ready(function() {
			//示例1，默认弹出层
		    new PopupLayer({ trigger: "#txtxs", popupBlk: "#blk1", closeBtn: "#close1" });

		});
		$(document).ready(function () {
		    //示例1，默认弹出层
		    new PopupLayer({ trigger: "#txtsg", popupBlk: "#blk2", closeBtn: "#close2" });

		});
      
</script>
    <script type="text/javascript">
                function setxs() {
                    var xs_v = "";
                    var xs_t = "";
                    var xs = $("input[name='xs']");
                    for (var i = 0; i < xs.length; i++) {
                        if (xs[i].checked) {
                            xs_v += xs[i].value + ",";
                            xs_t += xs[i].nextSibling.nodeValue + ",";
                        }
                    }
                    $("#txtxs").val(xs_t);
                    $("#txtxs_key").val(xs_v);
                }
                function setsg() {
                    var sg_v = "";
                    var sg_t = "";
                    var sg = $("input[name='sg']");
                    for (var i = 0; i < sg.length; i++) {
                        if (sg[i].checked) {
                            sg_v += sg[i].value + ",";
                            sg_t += sg[i].nextSibling.nodeValue + ",";
                        }
                    }
                    $("#txtsg").val(sg_t);
                    $("#txtsg_key").val(sg_v);
                }
            </script>
<style type="text/css">
.example{border:1px dashed #ccc;padding:40px;margin-top:10px;zoom:1;}
.example .description{color:#85B6E2;float:left;padding:10px 20px 0 80px;font-size:20px;}
.example .tigger{display:block;width:80px;padding:10px;text-align:center;background:#fff;border:1px solid #999;color:#333;cursor:pointer;float:left;}
.example select{margin-top:10px;}
a.closeBtn{position:absolute;top:10px;right:10px;display:block;width:60px;padding:4px 0;text-align:center;background:#fff;border:1px solid #85B6E2;color:#333;}
a.closeBtn:hover{color:#fff;border:1px solid #85B6E2;background:#85B6E2;}
.blk{width:400px;position:relative;}
.blk .head, .blk .head-right, .blk .foot, .blk .foot-right{background:#ffffff;overflow:hidden;height:4px;}
.blk .head{padding-left:4px;}
.blk .head-right{background-position:right top;}
.blk .foot{padding-left:4px;background-position:left bottom;_height:3px;}
.blk .foot-right{background-position:right bottom;}
.blk .main{border:2px solid #85B6E2;position:relative;background:#fff;}
.blk .main h2{font:bold 16px "Microsoft YaHei";padding:0px 5px 0px;color:#85B6E2;}
.blk .main ul{padding:5px;zoom:1;overflow:hidden;font-size:12px;}
.blk .main ul li{float:left;width:100px;text-align:center;line-height:20px;margin-bottom:5px;}
.blk .main ul li a{color:#333;display:block;}
.blk .main ul li a:hover{background:#85B6E2;color:#fff;font-weight:bold;font-size:14px;}
</style>
</head>
<body class="mainbody">
<form id="form1" runat="server">
<div class="navigation"><a href="javascript:history.go(-1);" class="back">后退</a>首页 &gt; 消费管理 &gt; 编辑信息</div>
<div id="contentTab">
    <ul class="tab_nav">
        <li class="selected"><a onclick="tabs('#contentTab',0);" href="javascript:;">基本信息</a></li>
    </ul>

    <div class="tab_con" style="display:block;">
        <table class="form_table">
            <col width="150px"><col>
            <tbody>
            <tr>
                <th>车辆类别：</th>
                <td>
                <asp:DropDownList id="ddlCartypeId" CssClass="select2 required" runat="server">
                </asp:DropDownList></td>
            </tr>
            
            <tr>
                <th>客户姓名：</th>
                <td><asp:TextBox ID="txtName" runat="server" CssClass="txtInput normal required" maxlength="100" /><label>*</label></td>
            </tr>
            <tr>
                <th>服务类别：</th>
                <td>
                    <asp:DropDownList ID="ddlServiceId" runat="server"  CssClass="select2 required">
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <th>消费金额：</th>
                <td><asp:TextBox ID="txtCost" runat="server" CssClass="txtInput normal required number" 
                        maxlength="100" ></asp:TextBox>
                </td>
            </tr>
                
                 <tr>
                <th>销售人员：</th>
                <td><asp:TextBox ID="txtxs" runat="server" CssClass="txtInput normal  " 
                        maxlength="100" ></asp:TextBox>
                          <input id="txtxs_key" name="txtxs_key" type="hidden" value="<%=xs_key %>" />
                        
                </td>
            </tr>
          
               <div id="blk1" class="blk" style="display:none;">
            <div class="head"><div class="head-right"></div></div>
            <div class="main">
                <h2>选择销售人员</h2>
                <a href="javascript:void(0)" onclick="setxs()" id="close1" class="closeBtn">确定</a>
                <ul>
                <%=xs_list %>
                </ul>
            </div>
            <div class="foot"><div class="foot-right"></div></div>
        </div>
    </div>
                 <tr>
                <th>施工人员：</th>
                <td><asp:TextBox ID="txtsg" runat="server" CssClass="txtInput normal  " 
                        maxlength="100" ></asp:TextBox>
                          <input id="txtsg_key" name="txtsg_key" type="hidden" value="<%=sg_key %>"  />
                </td>
            </tr>
               <div id="blk2" class="blk" style="display:none;">
            <div class="head"><div class="head-right"></div></div>
            <div class="main">
                <h2>选择施工人员：</h2>
                <a href="javascript:void(0)" onclick="setsg();" id="close2" class="closeBtn">确定</a>
                <ul>
                <%=sg_list %>
                </ul>
            </div>
            <div class="foot"><div class="foot-right"></div></div>
        </div>
    </div>
            <tr>
                <th valign="top">消费内容：</th>
                <td>
                    <textarea id="txtContent" cols="100" rows="8" style="width:99%;height:350px;visibility:hidden;" runat="server"></textarea>
                </td>
            </tr>
         
           
            </tbody>
        </table>
    </div>
     
    <div class="foot_btn_box">
    <asp:Button ID="btnSubmit" runat="server" Text="提交保存" CssClass="btnSubmit" onclick="btnSubmit_Click" />
    &nbsp;<input name="重置" type="reset" class="btnSubmit" value="重 置" />
    </div>
</div>
</form>
</body>
</html>

