using System;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace Car.Web.admin.cost
{
    public partial class servicereport :Car.Web.UI.ManagePage
    {
        public string report = string.Empty;
        public string rq_s = "";
        public string rq_e = "";
        public string keywords = "";
        public string worker = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TreeBind(0);
                rq_s = DateTime.Now.ToString("yyyy-MM")+"-01";
                rq_e =DateTime.Parse( DateTime.Now.AddMonths(1).ToString("yyyy-MM")+"-01").AddDays(-1).ToString("yyyy-MM-dd");
                BindData(rq_s,rq_e,"",0,0,"");
            }
            
        }
        #region 绑定类别=================================
        private void TreeBind(int _channel_id)
        {
            BLL.cartype bll = new BLL.cartype();
            DataTable dt = bll.GetAllList().Tables[0];

            this.ddlCartypeId.Items.Clear();
            this.ddlCartypeId.Items.Add(new ListItem("所有类别", ""));
            foreach (DataRow dr in dt.Rows)
            {
                string Id = dr["id"].ToString();
                string Title = dr["name"].ToString().Trim();
                this.ddlCartypeId.Items.Add(new ListItem(Title, Id));

            }

            BLL.service bllS = new BLL.service();
            DataTable dtS = bllS.GetAllList().Tables[0];

            this.ddlServiceId.Items.Clear();
            this.ddlServiceId.Items.Add(new ListItem("所有服务", ""));
            foreach (DataRow dr in dtS.Rows)
            {
                string Id = dr["id"].ToString();
                string Title = dr["name"].ToString().Trim();
                this.ddlServiceId.Items.Add(new ListItem(Title, Id));

            }
        }
        #endregion
        private void BindData(string _datetime_s, string _datetime_e, string _keywords, int _serviceId, int _cartypeid,string worker)
        {

            rq_s = _datetime_s;
            rq_e = _datetime_e;
            string strWhere = " 1=1 ";

            if (_datetime_s != "")
            {
                strWhere += "and addtime>='" + _datetime_s + "' ";
            }
            if (_datetime_e != "")
            {
                strWhere += "and addtime<'" +DateTime.Parse( _datetime_e).AddDays(1).ToString("yyyy-MM-dd") + "'";
            }
            if (keywords.Trim() != "")
            {
                strWhere += " and custormid in ( select id from dt_customer where name like '%" + _keywords + "%' or carnum like  '%" + _keywords + "%')";
            }
            if (_cartypeid != 0)
            {
                strWhere += "and custormid in ( select id from dt_customer where cartypeid=" + _cartypeid+") ";
            }
            if (worker.Trim() != "")
            {
                strWhere += " and (xslist_n like '%" + worker + "%' or sglist_n like '%" + worker + "%')";
            }
            decimal zjje = 0;
            decimal xjje=0;

          
            report += " <tr>";
            report += " <th width=\"100\"  align=\"left\">服务项目</th>\n";
            report += " <th width=\"100\" align=\"left\">客户名称</th>\n";
            report += " <th width=\"100\" align=\"left\">车牌号</th>\n";
            report += " <th width=\"100\" align=\"left\">车辆类别</th>\n";
            report += " <th width=\"150\" align=\"left\">销售人员</th>\n";
            report += " <th width=\"150\" align=\"left\">施工人员</th>\n";
            report += " <th width=\"100\" align=\"left\">消费时间</th>\n";
            report += " <th width=\"100\" align=\"left\">消费金额</th>\n";

            report += "</tr>\n";
            if (_serviceId == 0)
            {
                DataTable dtService = new BLL.service().GetAllList().Tables[0];
                foreach (DataRow dr in dtService.Rows)
                {

                    int serviceId = (int)dr["id"];
                    report += getHtml(strWhere, serviceId, out xjje);
                    zjje += xjje;
                }
            }
            else
            {
                report += getHtml(strWhere, _serviceId, out xjje);
                zjje = xjje;
            }
            report += "<tr>\n";
            report += "<td></td>\n";
            report += "<td></td>\n";
            report += "<td></td>\n";
            report += "<td></td>\n";
            report += "<td></td>\n";
            report += "<td></td>\n";
            report += "<td align=\"right\">总计：</td>\n";
            report += "<td align=\"left\"><span style=\"color:red;\"><b>" + zjje + "</b></span></td>\n";

            report += "<tr>\n";
        }
        private string getHtml(string cond, int _serviceId,out decimal je)
        {
            string result = string.Empty;
            string serviceName = new BLL.service().GetModel(_serviceId).name;
            DataTable dtCost = new BLL.costs().GetList_V(cond + " and serviceid=" + _serviceId).Tables[0];
            decimal xjcostje = 0;
            decimal costje = 0;

            if (dtCost.Rows.Count > 0)
            {
                int i = 0;

                foreach (DataRow drcost in dtCost.Rows)
                {
                    report += "<tr>\n";
                    if (i == 0)
                    {
                        result += "<td rowspan=\"" + dtCost.Rows.Count + "\">" + serviceName + "</td>\n";
                    }
                    string name ="未知";
                    string carnum="";
                    int cartypeid =0;
                    string cartype_name = "";
                    Model.customer model = new BLL.customer().GetModel((int)drcost["custormid"]);
                    if (model != null)
                    {
                        name = model.name;
                        carnum = model.carnum;
                        cartypeid = (int)model.cartypeid;
                    }
                    if (cartypeid != 0)
                    {
                        Model.cartype ct = new BLL.cartype().GetModel(cartypeid);
                        cartype_name = ct.name;
                    }
                    costje = decimal.Parse(drcost["cost"].ToString());
                    xjcostje += costje;
                    result += "<td>" + name + "</td>\n";
                    result += "<td>" + carnum + "</td>\n";
                    result += "<td>" + cartype_name + "</td>\n";
                    result += "<td>" + drcost["xslist_n"].ToString() + "</td>\n";
                    result += "<td>" + drcost["sglist_n"].ToString() + "</td>\n";
                    result += "<td>" + DateTime.Parse(drcost["addtime"].ToString()).ToString("yyyy-MM-dd") + "</td>\n";
                    result += "<td>" + costje + "</td>\n";
                    result += "</tr>\n";
                    i++;

                }
            }

            else
            {
                result += "<tr>\n";
                result += "<td >" + serviceName + "</td>\n";
                result += "<td colspan=\"7\"><i style=\"color:#ff0000\">无消费记录</i></td>\n";
                result += "</tr>\n";
            }
            result += "</tr>\n";
            result += "<td></td>\n";
            result += "<td></td>\n";
            result += "<td></td>\n";
            result += "<td></td>\n";
            report += "<td></td>\n";
            report += "<td></td>\n";
            result += "<td align=\"right\">小计：</td>\n";
            result += "<td  align=\"left\"><span style=\"color:blue;\"><b>" + xjcostje + "</b></span></td>\n";

            result += "<tr>\n";
            je=  xjcostje;
            return result;
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            rq_s =Request["rq_s"].ToString();
            rq_e = Request["rq_e"].ToString();
            keywords = txtKeywords.Text.Trim();
            int serviceId = 0;
            int cartypeId = 0;
            if (ddlServiceId.SelectedValue != "")
            {
                serviceId = int.Parse(ddlServiceId.SelectedValue);
            }
            if (ddlCartypeId.SelectedValue != "")
            {
                cartypeId = int.Parse(ddlCartypeId.SelectedValue);
            }
            worker = txtworker.Text.Trim();
            BindData(rq_s, rq_e, keywords,serviceId,cartypeId,worker);
        }
    }
}