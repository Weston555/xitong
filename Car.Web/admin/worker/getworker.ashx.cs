using System;
using System.Collections.Generic;
using System.Web;
using System.Data;

namespace Car.Web.admin.worker
{
    /// <summary>
    /// getworker 的摘要说明
    /// </summary>
    public class getworker : IHttpHandler
    {

        public void ProcessRequest(HttpContext context)
        {
            context.Response.StatusCode = 200;
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.Charset = "utf-8";
            context.Response.Clear();
            string result = "";

            if (context.Request.QueryString["q"] != null && context.Request.QueryString["q"].ToString() != "")
            {
                    DataTable dt = new BLL.worker().GetList(20, " name like '%" + context.Request.QueryString["q"].ToString() + "%' and catid="+context.Request.QueryString["catid"].ToString()+" ", " id asc ").Tables[0];
                    foreach (DataRow dr in dt.Rows)
                    {
                        result += "{name:\"" + dr["name"].ToString() + "\",id:\"" + dr["id"].ToString() + "\"},";
                    }
            }
            else
            {
                DataTable dt = new BLL.worker().GetList(20, " catid=" + context.Request.QueryString["catid"].ToString() + "", " id asc ").Tables[0];
                foreach (DataRow dr in dt.Rows)
                {
                    result += "{name:" + dr["name"].ToString() + ",id:" + dr["id"].ToString() + "},";
                }
            }

            if (result == "")
                result = "[{name:\"未知\",id:\"0\"}]";
            else
            {
                result = "[" + result.Substring(0, result.Length - 1) + "]";
            }
            context.Response.Write(result);
            context.Response.End();
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}