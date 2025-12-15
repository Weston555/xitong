using System;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Car.Common;
using System.Data;

namespace Car.Web.admin.cost
{
    public partial class edit : Car.Web.UI.ManagePage
    {
        private string action = ActionEnum.Add.ToString(); //操作类型
        private int channel_id;
        private int id = 0;
        private int customerId = 0;
        private int cartypeId = 0;
        public string xs_key = "0";
        public string sg_key = "0";
        public string xs_list = "";
        public string sg_list = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            string _action = DTRequest.GetQueryString("action");
            this.customerId = DTRequest.GetQueryInt("cid");
            this.cartypeId = DTRequest.GetQueryInt("cartypeid");
            this.channel_id = 1;
            if (this.channel_id == 0)
            {
                JscriptMsg("频道参数不正确！", "back", "Error");
                return;
            }
            if (!string.IsNullOrEmpty(_action) && _action == ActionEnum.Edit.ToString())
            {
                this.action = ActionEnum.Edit.ToString();//修改类型
                this.id = DTRequest.GetQueryInt("id");
                if (this.id == 0)
                {
                    JscriptMsg("传输参数不正确！", "back", "Error");
                    return;
                }
                if (!new BLL.costs().Exists(this.id))
                {
                    JscriptMsg("信息不存在或已被删除！", "back", "Error");
                    return;
                }
            }
            if (!Page.IsPostBack)
            {
                TreeBind(this.channel_id); //绑定类别
                getWorker();
                if (action == ActionEnum.Edit.ToString()) //修改
                {
                    ShowInfo(this.id);
                }
                else if(action==ActionEnum.Add.ToString())//新增
                {
                    InitInfo();
                }

            }
        }
        public void getWorker()
        {
            DataSet ds_xs = new BLL.worker().GetList("catid=1");
            DataSet ds_sg = new BLL.worker().GetList("catid=2");
            foreach (DataRow dr in ds_xs.Tables[0].Rows)
            {
                xs_list += "<li><input name=\"xs\" value="+dr["id"].ToString()+" type=\"checkbox\">"+dr["name"].ToString()+"</li>";
            }
            foreach (DataRow dr in ds_sg.Tables[0].Rows)
            {
                sg_list += "<li><input name=\"sg\" value=" + dr["id"].ToString() + " type=\"checkbox\">" + dr["name"].ToString() + "</li>";
            }
        }
        private void InitInfo()
        {
            this.ddlCartypeId.SelectedValue = this.cartypeId.ToString();
            this.ddlCartypeId.Enabled = false;
            txtName.Text = DTRequest.GetQueryString("cname");
            this.txtName.Enabled = false;
        }
        #region 赋值操作=================================
        private void ShowInfo(int _id)
        {
            BLL.costs bll = new BLL.costs();
            Model.costs model = bll.GetModel(_id);

            int customerId = (int)model.custormid;
            Model.customer cs = new BLL.customer().GetModel(customerId);
            ddlCartypeId.SelectedValue = cs.cartypeid.ToString();
            this.ddlCartypeId.Enabled = false;
            txtName.Text = cs.name;
            this.txtName.Enabled = false;
            txtCost.Text = model.cost.ToString();
            txtContent.Value = model.remark;
            ddlServiceId.SelectedValue = model.serviceid.ToString();
            txtsg.Text = model.Sglist_n;
            txtxs.Text = model.Xslist_n;
            xs_key = model.Xslist;
            sg_key = model.Sglist;
        }
        #endregion

        #region 绑定类别=================================
        private void TreeBind(int _channel_id)
        {
            BLL.cartype bll = new BLL.cartype();
            DataTable dt = bll.GetAllList().Tables[0];

            this.ddlCartypeId.Items.Clear();
            this.ddlCartypeId.Items.Add(new ListItem("请选择类别...", ""));
            foreach (DataRow dr in dt.Rows)
            {
                string Id = dr["id"].ToString();
                string Title = dr["name"].ToString().Trim();
                this.ddlCartypeId.Items.Add(new ListItem(Title, Id));
            }

            BLL.service bllS = new BLL.service();
            DataTable dtS = bllS.GetAllList().Tables[0];

            this.ddlServiceId.Items.Clear();
            this.ddlServiceId.Items.Add(new ListItem("请选择项目...", ""));
            foreach (DataRow dr in dtS.Rows)
            {
                string Id = dr["id"].ToString();
                string Title = dr["name"].ToString().Trim();
                this.ddlServiceId.Items.Add(new ListItem(Title, Id));
            }
        }
        #endregion

        #region 增加操作=================================
        private bool DoAdd()
        {
            bool result = true;
            Model.costs model = new Model.costs();
            BLL.costs bll = new BLL.costs();

            model.custormid = this.customerId;
            model.serviceid = int.Parse(ddlServiceId.SelectedValue);
            model.remark = txtContent.Value;
            model.cost = decimal.Parse(txtCost.Text.Trim());
            model.uid = GetAdminInfo().id;
            model.addtime = DateTime.Now;
            model.Xslist = Request["txtxs_key"].ToString();
            model.Xslist_n = txtxs.Text.Trim();
            model.Sglist = Request["txtsg_key"].ToString();
            model.Sglist_n = txtsg.Text.Trim();
            if (bll.Add(model) < 1)
            {
                result = false;
            }
            return result;
        }
        #endregion

        #region 修改操作=================================
        private bool DoEdit(int _id)
        {
            bool result = true;
            BLL.costs bll = new BLL.costs();
            Model.costs model = bll.GetModel(_id);

            model.cost = decimal.Parse(txtCost.Text.Trim());
            model.remark = txtContent.Value;
            model.serviceid = int.Parse(ddlServiceId.SelectedValue);
            model.Xslist = Request["txtxs_key"].ToString();
            model.Xslist_n = txtxs.Text.Trim();
            model.Sglist = Request["txtsg_key"].ToString();
            model.Sglist_n = txtsg.Text.Trim();
            if (!bll.Update(model))
            {
                result = false;
            }
            return result;
        }
        #endregion

        //保存
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            //JscriptMsg("sg:" + Request["txtsg_key"].ToString() + ",xs:" + Request["txtxs_key"].ToString(), "", "Error");
            if (action == ActionEnum.Edit.ToString()) //修改
            {
                ChkAdminLevel(channel_id, ActionEnum.Edit.ToString()); //检查权限
                if (!DoEdit(this.id))
                {
                    JscriptMsg("保存过程中发生错误啦！", "", "Error");
                    return;
                }
                JscriptMsg("修改消费记录成功啦！", "costlist.aspx?channel_id=" + this.channel_id, "Success");
            }
            else //添加
            {
                ChkAdminLevel(channel_id, ActionEnum.Add.ToString()); //检查权限
                if (!DoAdd())
                {
                    JscriptMsg("保存过程中发生错误啦！", "", "Error");
                    return;
                }
                JscriptMsg("添加消费记录成功啦！", "costlist.aspx?channel_id=" + this.channel_id, "Success");
            }
        }

    }
}