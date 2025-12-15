using System;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace Car.Web.admin.cost
{
    public partial class print : Car.Web.UI.ManagePage
    {
        public string report = string.Empty;
        public string rq_s = "";
        public string rq_e = "";
        public string keywords = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                TreeBind(0);
                rq_s = DateTime.Now.ToString("yyyy-MM") + "-01";
                rq_e = DateTime.Parse(DateTime.Now.AddMonths(1).ToString("yyyy-MM") + "-01").AddDays(-1).ToString("yyyy-MM-dd");
                BindData(rq_s, rq_e, "", 0, 0);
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
        private void BindData(string _datetime_s, string _datetime_e, string _keywords, int _serviceId, int _cartypeid)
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
                strWhere += "and addtime<'" + DateTime.Parse(_datetime_e).AddDays(1).ToString("yyyy-MM-dd") + "'";
            }
            if (keywords.Trim() != "")
            {
                strWhere += " and custormid in ( select id from dt_customer where name like '%" + _keywords + "%' or carnum like  '%" + _keywords + "%')";
            }
            if (_cartypeid != 0)
            {
                strWhere += "and custormid in ( select id from dt_customer where cartypeid=" + _cartypeid + ") ";
            }
            decimal zjje = 0;
            decimal xjje = 0;

            report += " <tr>";
            report += " <td colspan=\"3\"  align=\"center\" height=\"30px\" style=\"font-size:20px;\">营收统计表</td>\n";
          
            report += "</tr>\n";
            report += " <tr>";
            report += " <th width=\"200\"  align=\"center\">统计时段</th>\n";
            report += " <th width=\"100\"  align=\"center\">服务项目</th>\n";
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
            report += "<td align=\"right\"></td>\n";
            report += "<td align=\"right\">总计：</td>\n";
            report += "<td align=\"left\"><span style=\"color:red;\"><b>" + zjje + "</b></span></td>\n";

            report += "</tr>\n";
        }
        public static int xh = 0;
        private string getHtml(string cond, int _serviceId, out decimal je)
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
                    string name = "未知";
                    string carnum = "";
                    int cartypeid = 0;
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
                   
                    i++;

                }
            }
           
            result += "<tr>\n";
            result += "<td align=\"center\"> " + rq_s + "-" + rq_e + "</td>\n";
            result += "<td align=\"center\"> " + serviceName + "</td>\n";
            result += "<td  align=\"left\"><span style=\"color:blue;\"><b>" + xjcostje + "</b></span></td>\n";

            result += "</tr>\n";
            je = xjcostje;
            return result;
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            rq_s = Request["rq_s"].ToString();
            rq_e = Request["rq_e"].ToString();
            keywords = "";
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
            BindData(rq_s, rq_e, keywords, serviceId, cartypeId);
        }
    }
}