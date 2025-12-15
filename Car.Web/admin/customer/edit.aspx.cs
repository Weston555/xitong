using System;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Car.Common;
using System.Data;

namespace Car.Web.admin.customer
{
    public partial class edit : Car.Web.UI.ManagePage
    {
        private string action = ActionEnum.Add.ToString(); //操作类型
        private int channel_id;
        private int id = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            string _action = DTRequest.GetQueryString("action");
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
                if (!new BLL.customer().Exists(this.id))
                {
                    JscriptMsg("信息不存在或已被删除！", "back", "Error");
                    return;
                }
            }
            if (!Page.IsPostBack)
            {
                TreeBind(this.channel_id); //绑定类别
                if (action == ActionEnum.Edit.ToString()) //修改
                {
                    ShowInfo(this.id);
                }

            }
        }

        #region 赋值操作=================================
        private void ShowInfo(int _id)
        {
            BLL.customer bll = new BLL.customer();
            Model.customer model = bll.GetModel(_id);

            ddlCartypeId.SelectedValue = model.cartypeid.ToString();
            //ddlCartypeId.Enabled = false;
            txtName.Text = model.name;
            txtPhone.Text = model.phone;
            txtCarnum.Text = model.carnum;
            //txtCarnum.Enabled = false;
            txtCompany.Text = model.company;
            txtAddress.Text = model.address;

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
        }
        #endregion

        #region 增加操作=================================
        private bool DoAdd()
        {
            bool result = true;
            Model.customer model = new Model.customer();
            BLL.customer bll = new BLL.customer();

            model.cartypeid = int.Parse(this.ddlCartypeId.SelectedValue);
            model.name = txtName.Text.Trim();
            model.phone = txtPhone.Text.Trim();
            model.carnum = txtCarnum.Text.Trim();
            model.company = txtCompany.Text.Trim();
            model.address = txtAddress.Text.Trim();
            model.addtime = DateTime.Now;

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
            BLL.customer bll = new BLL.customer();
            Model.customer model = bll.GetModel(_id);

            model.cartypeid = int.Parse(this.ddlCartypeId.SelectedValue);
            model.name = txtName.Text.Trim();
            model.phone = txtPhone.Text.Trim();
            model.carnum = txtCarnum.Text.Trim();
            model.company = txtCompany.Text.Trim();
            model.address = txtAddress.Text.Trim();
            model.id = _id;

            if (!bll.Update(model))
            {
                result = false;
            }
            return result;
        }
        #endregion

        private void ExistCarNo(string carno, out int carid)
        {
            DataSet ds = new BLL.customer().GetList(" carnum='" + carno + "'");
            if (ds.Tables[0].Rows.Count > 0)
            {
                carid = int.Parse(ds.Tables[0].Rows[0]["id"].ToString());
            }
            else
            {
                carid = 0;
            }
        }

        //保存
        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            if (action == ActionEnum.Edit.ToString()) //修改
            {
                int carid = 0;
                ExistCarNo(txtCarnum.Text.Trim(), out carid);
                if (carid !=0&&carid!= this.id)
                {
                    JscriptMsg("车牌号已存在，请修改！", "", "Error");
                    txtCarnum.Focus();
                    return;
                }
                else
                {
                    ChkAdminLevel(channel_id, ActionEnum.Edit.ToString()); //检查权限
                    if (!DoEdit(this.id))
                    {
                        JscriptMsg("保存过程中发生错误啦！", "", "Error");
                        return;
                    }
                    JscriptMsg("修改客户信息成功啦！", "list.aspx?channel_id=" + this.channel_id, "Success");
                }

            }
            else //添加
            {
                int carid = 0;
                //检查车牌号是否存在
                ExistCarNo(txtCarnum.Text.Trim(), out carid);
                if (carid != 0)
                {
                    JscriptMsg("车牌号已存在，请修改！", "", "Error");
                    txtCarnum.Focus();
                    return;
                }
                else
                {
                    ChkAdminLevel(channel_id, ActionEnum.Add.ToString()); //检查权限


                    if (!DoAdd())
                    {
                        JscriptMsg("保存过程中发生错误啦！", "", "Error");
                        return;
                    }
                    JscriptMsg("添加客户信息成功啦！", "list.aspx?channel_id=" + this.channel_id, "Success");
                }
            }
        }

    }
}