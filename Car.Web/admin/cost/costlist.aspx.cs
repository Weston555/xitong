using System;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Car.Common;
using System.Data;
using System.Text;

namespace Car.Web.admin.cost
{
    public partial class costlist : Car.Web.UI.ManagePage
    {
        protected int channel_id;
        protected int totalCount;
        protected int page;
        protected int pageSize;

        protected int cartype_id;
        protected int service_id;
        protected string property = string.Empty;
        protected string keywords = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            this.channel_id = 1;
            this.cartype_id = DTRequest.GetQueryInt("cartype_id");
            this.service_id = DTRequest.GetQueryInt("service_id");
            this.keywords = DTRequest.GetQueryString("keywords");

            if (this.channel_id == 0)
            {
                JscriptMsg("频道参数不正确！", "back", "Error");
                return;
            }
            this.pageSize = GetPageSize(15); //每页数量
            if (!Page.IsPostBack)
            {
                ChkAdminLevel(channel_id, ActionEnum.View.ToString()); //检查权限
                TreeBind(this.channel_id); //绑定类别
                if (GetAdminInfo().role_id == 3)
                {
                    RptBind("id>0 and uid=" + GetAdminInfo().id + CombSqlTxt(this.channel_id, this.cartype_id, this.service_id, this.keywords), "id asc,addtime desc");
                }
                else
                {
                    RptBind("id>0 "+ CombSqlTxt(this.channel_id, this.cartype_id, this.service_id, this.keywords), "id asc,addtime desc");
                }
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

        #region 数据绑定=================================
        private void RptBind(string _strWhere, string _orderby)
        {
            this.page = DTRequest.GetQueryInt("page", 1);
            if (this.cartype_id > 0)
            {
                this.ddlCartypeId.SelectedValue = this.cartype_id.ToString();
            }
            if (this.service_id > 0)
            {
                this.ddlServiceId.SelectedValue = this.service_id.ToString();
            }
            this.txtKeywords.Text = this.keywords;
            BLL.costs bll = new BLL.costs();
            this.rptList.DataSource = bll.GetList(this.pageSize, this.page, _strWhere, _orderby, out this.totalCount);
            this.rptList.DataBind();

            //绑定页码
            txtPageNum.Text = this.pageSize.ToString();
            string pageUrl = Utils.CombUrlTxt("costlist.aspx", "channel_id={0}&category_id={1}&keywords={2}&property={3}&page={4}&service_id={5}",
                this.channel_id.ToString(), this.cartype_id.ToString(), this.keywords, this.property, "__id__",this.service_id.ToString());
            PageContent.InnerHtml = Utils.OutPageList(this.pageSize, this.page, this.totalCount, pageUrl, 8);
        }
        #endregion

        #region 组合SQL查询语句==========================
        protected string CombSqlTxt(int _channel_id, int _cartype_id,int _service_id, string _keywords)
        {
            StringBuilder strTemp = new StringBuilder();

            if (_cartype_id > 0)
            {
                strTemp.Append(" and cartypeid =" + _cartype_id + " ");
            }
            if (_service_id > 0)
            {
                strTemp.Append(" and serviceid =" + _service_id + " ");
            }
            _keywords = _keywords.Replace("'", "");
            if (!string.IsNullOrEmpty(_keywords))
            {
                strTemp.Append(" and ((name like '%" + _keywords + "%') or ( carnum like '%" + _keywords + "%'))");
            }

            return strTemp.ToString();
        }
        #endregion

        #region 返回资讯每页数量=========================
        private int GetPageSize(int _default_size)
        {
            int _pagesize;
            if (int.TryParse(Utils.GetCookie("article_page_size"), out _pagesize))
            {
                if (_pagesize > 0)
                {
                    return _pagesize;
                }
            }
            return _default_size;
        }
        #endregion

        //设置操作
        protected void rptList_ItemCommand(object source, RepeaterCommandEventArgs e)
        {

        }

        //关健字查询
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            Response.Redirect(Utils.CombUrlTxt("costlist.aspx", "channel_id={0}&cartype_id={1}&keywords={2}&property={3}&service_id={4}",
                this.channel_id.ToString(), this.cartype_id.ToString(), txtKeywords.Text, this.property,this.service_id.ToString()));
        }

        //筛选类别
        protected void ddlCategoryId_SelectedIndexChanged(object sender, EventArgs e)
        {
            Response.Redirect(Utils.CombUrlTxt("costlist.aspx", "channel_id={0}&cartype_id={1}&keywords={2}&service_id={3}",
                this.channel_id.ToString(), ddlCartypeId.SelectedValue, this.keywords,this.service_id.ToString()));
        }

        //设置分页数量
        protected void txtPageNum_TextChanged(object sender, EventArgs e)
        {
            int _pagesize;
            if (int.TryParse(txtPageNum.Text.Trim(), out _pagesize))
            {
                if (_pagesize > 0)
                {
                    Utils.WriteCookie("article_page_size", _pagesize.ToString(), 43200);
                }
            }
            Response.Redirect(Utils.CombUrlTxt("costlist.aspx", "channel_id={0}&cartype_id={1}&keywords={2}&service_id={3}",
            this.channel_id.ToString(), this.cartype_id.ToString(), this.keywords, this.service_id.ToString()));
        }


        //批量删除
        protected void btnDelete_Click(object sender, EventArgs e)
        {
            ChkAdminLevel(channel_id, ActionEnum.Delete.ToString()); //检查权限
            BLL.costs bll = new BLL.costs();
            for (int i = 0; i < rptList.Items.Count; i++)
            {
                int id = Convert.ToInt32(((HiddenField)rptList.Items[i].FindControl("hidId")).Value);
                CheckBox cb = (CheckBox)rptList.Items[i].FindControl("chkId");
                if (cb.Checked)
                {
                    bll.Delete(id);
                }
            }
            JscriptMsg("批量删除成功啦！", Utils.CombUrlTxt("costlist.aspx", "channel_id={0}&cartype_id={1}&keywords={2}&service_id={3}",
                this.channel_id.ToString(), this.cartype_id.ToString(), this.keywords, this.service_id.ToString()), "Success");
        }

        protected void ddlProperty_SelectedIndexChanged(object sender, EventArgs e)
        {
            Response.Redirect(Utils.CombUrlTxt("costlist.aspx", "channel_id={0}&cartype_id={1}&keywords={2}&service_id={3}",
              this.channel_id.ToString(), this.cartype_id.ToString(), this.keywords,ddlServiceId.SelectedValue));
        }

    }
}