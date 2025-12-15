using System;
using System.Collections.Generic;

using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Car.Common;

namespace Car.Web.admin.worker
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
                if (!new BLL.worker().Exists(this.id))
                {
                    JscriptMsg("信息不存在或已被删除！", "back", "Error");
                    return;
                }
            }
            if (!Page.IsPostBack)
            {

                if (action == ActionEnum.Edit.ToString()) //修改
                {
                    ShowInfo(this.id);
                }

            }
        }

        #region 赋值操作=================================
        private void ShowInfo(int _id)
        {
            BLL.worker bll = new BLL.worker();
            Model.worker model = bll.GetModel(_id);
            txtTitle.Text = model.Name;
            ddlCatid.SelectedValue = model.Catid.ToString();
            ddlflag.SelectedValue = model.Flag.ToString();
        }
        #endregion


        #region 增加操作=================================
        private bool DoAdd()
        {
            bool result = true;
            Model.worker model = new Model.worker();
            BLL.worker bll = new BLL.worker();

            model.Name = txtTitle.Text.Trim();
            model.Flag= int.Parse(ddlflag.SelectedValue);
            model.Catid = int.Parse(ddlCatid.SelectedValue);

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
            BLL.worker bll = new BLL.worker();
            Model.worker model = bll.GetModel(_id);


            model.Name = txtTitle.Text.Trim();
            model.Flag = int.Parse(ddlflag.SelectedValue);
            model.Catid = int.Parse(ddlCatid.SelectedValue);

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
            if (action == ActionEnum.Edit.ToString()) //修改
            {
                ChkAdminLevel(channel_id, ActionEnum.Edit.ToString()); //检查权限
                if (!DoEdit(this.id))
                {
                    JscriptMsg("保存过程中发生错误啦！", "", "Error");
                    return;
                }
                JscriptMsg("修改工作人员资料成功啦！", "list.aspx", "Success");
            }
            else //添加
            {
                ChkAdminLevel(channel_id, ActionEnum.Add.ToString()); //检查权限
                if (!DoAdd())
                {
                    JscriptMsg("保存过程中发生错误啦！", "", "Error");
                    return;
                }
                JscriptMsg("添加工作人员资料成功啦！", "list.aspx", "Success");
            }
        }

    }
}