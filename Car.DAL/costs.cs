using System;
using System.Data;
using System.Text;
using System.Data.SqlClient;
using Car.DBUtility;
using Car.Common;
namespace Car.DAL
{
	/// <summary>
	/// 数据访问类:dt_cost
	/// </summary>
	public partial class costs
	{
		public costs()
		{}
		#region  Method

		/// <summary>
		/// 得到最大ID
		/// </summary>
		public int GetMaxId()
		{
		return DbHelperSQL.GetMaxID("id", "dt_cost"); 
		}

		/// <summary>
		/// 是否存在该记录
		/// </summary>
		public bool Exists(int id)
		{
			StringBuilder strSql=new StringBuilder();
			strSql.Append("select count(1) from dt_cost");
			strSql.Append(" where id=@id");
			SqlParameter[] parameters = {
					new SqlParameter("@id", SqlDbType.Int,4)
			};
			parameters[0].Value = id;

			return DbHelperSQL.Exists(strSql.ToString(),parameters);
		}


		/// <summary>
		/// 增加一条数据
		/// </summary>
		public int Add(Model.costs model)
		{
			StringBuilder strSql=new StringBuilder();
			strSql.Append("insert into dt_cost(");
            strSql.Append("uid,custormid,serviceid,cost,remark,addtime,xslist,sglist,xslist_n,sglist_n)");
			strSql.Append(" values (");
            strSql.Append("@uid,@custormid,@serviceid,@cost,@remark,@addtime,@xslist,@sglist,@xslist_n,@sglist_n)");
			strSql.Append(";select @@IDENTITY");
			SqlParameter[] parameters = {
					new SqlParameter("@uid", SqlDbType.Int,4),
					new SqlParameter("@custormid", SqlDbType.Int,4),
					new SqlParameter("@serviceid", SqlDbType.Int,4),
					new SqlParameter("@cost", SqlDbType.Decimal,9),
					new SqlParameter("@remark", SqlDbType.NVarChar),
					new SqlParameter("@addtime", SqlDbType.DateTime),
                    new SqlParameter("@xslist",SqlDbType.NVarChar,500),
                    new SqlParameter("@sglist",SqlDbType.NVarChar,500),
                    new SqlParameter("@xslist_n",SqlDbType.NVarChar,500),
                    new SqlParameter("@sglist_n",SqlDbType.NVarChar,500)};
			parameters[0].Value = model.uid;
			parameters[1].Value = model.custormid;
			parameters[2].Value = model.serviceid;
            parameters[3].Value = model.cost;
			parameters[4].Value = model.remark;
			parameters[5].Value = model.addtime;
            parameters[6].Value = model.Xslist;
            parameters[7].Value = model.Sglist;
            parameters[8].Value = model.Xslist_n;
            parameters[9].Value = model.Sglist_n;

			object obj = DbHelperSQL.GetSingle(strSql.ToString(),parameters);
			if (obj == null)
			{
				return 0;
			}
			else
			{
				return Convert.ToInt32(obj);
			}
		}
		/// <summary>
		/// 更新一条数据
		/// </summary>
		public bool Update(Model.costs model)
		{
			StringBuilder strSql=new StringBuilder();
			strSql.Append("update dt_cost set ");
			strSql.Append("uid=@uid,");
			strSql.Append("custormid=@custormid,");
			strSql.Append("serviceid=@serviceid,");
			strSql.Append("cost=@cost,");
			strSql.Append("remark=@remark,");
			strSql.Append("addtime=@addtime,");
            strSql.Append("xslist=@xslist,");
            strSql.Append("sglist=@sglist,");
            strSql.Append("xslist_n=@xslist_n,");
            strSql.Append("sglist_n=@sglist_n");
			strSql.Append(" where id=@id");
			SqlParameter[] parameters = {
					new SqlParameter("@uid", SqlDbType.Int,4),
					new SqlParameter("@custormid", SqlDbType.Int,4),
					new SqlParameter("@serviceid", SqlDbType.Int,4),
					new SqlParameter("@cost", SqlDbType.Decimal,9),
					new SqlParameter("@remark", SqlDbType.NVarChar),
					new SqlParameter("@addtime", SqlDbType.DateTime),
					new SqlParameter("@id", SqlDbType.Int,4),
                                        new SqlParameter("@xslist",SqlDbType.NVarChar,500),
                                        new SqlParameter("@sglist",SqlDbType.NVarChar,500),
                                           new SqlParameter("@xslist_n",SqlDbType.NVarChar,500),
                                        new SqlParameter("@sglist_n",SqlDbType.NVarChar,500)};
			parameters[0].Value = model.uid;
			parameters[1].Value = model.custormid;
			parameters[2].Value = model.serviceid;
			parameters[3].Value = model.cost;
			parameters[4].Value = model.remark;
			parameters[5].Value = model.addtime;
			parameters[6].Value = model.id;
            parameters[7].Value = model.Xslist;
            parameters[8].Value = model.Sglist;
            parameters[9].Value = model.Xslist_n;
            parameters[10].Value = model.Sglist_n;

			int rows=DbHelperSQL.ExecuteSql(strSql.ToString(),parameters);
			if (rows > 0)
			{
				return true;
			}
			else
			{
				return false;
			}
		}

		/// <summary>
		/// 删除一条数据
		/// </summary>
		public bool Delete(int id)
		{
			
			StringBuilder strSql=new StringBuilder();
			strSql.Append("delete from dt_cost ");
			strSql.Append(" where id=@id");
			SqlParameter[] parameters = {
					new SqlParameter("@id", SqlDbType.Int,4)
			};
			parameters[0].Value = id;

			int rows=DbHelperSQL.ExecuteSql(strSql.ToString(),parameters);
			if (rows > 0)
			{
				return true;
			}
			else
			{
				return false;
			}
		}
		/// <summary>
		/// 批量删除数据
		/// </summary>
		public bool DeleteList(string idlist )
		{
			StringBuilder strSql=new StringBuilder();
			strSql.Append("delete from dt_cost ");
			strSql.Append(" where id in ("+idlist + ")  ");
			int rows=DbHelperSQL.ExecuteSql(strSql.ToString());
			if (rows > 0)
			{
				return true;
			}
			else
			{
				return false;
			}
		}


		/// <summary>
		/// 得到一个对象实体
		/// </summary>
		public Model.costs GetModel(int id)
		{
			
			StringBuilder strSql=new StringBuilder();
            strSql.Append("select  top 1 id,uid,custormid,serviceid,cost,remark,addtime ,xslist,sglist,xslist_n,sglist_n from dt_cost ");
			strSql.Append(" where id=@id");
			SqlParameter[] parameters = {
					new SqlParameter("@id", SqlDbType.Int,4)
			};
			parameters[0].Value = id;

			Model.costs model=new Model.costs();
			DataSet ds=DbHelperSQL.Query(strSql.ToString(),parameters);
			if(ds.Tables[0].Rows.Count>0)
			{
				if(ds.Tables[0].Rows[0]["id"]!=null && ds.Tables[0].Rows[0]["id"].ToString()!="")
				{
					model.id=int.Parse(ds.Tables[0].Rows[0]["id"].ToString());
				}
				if(ds.Tables[0].Rows[0]["uid"]!=null && ds.Tables[0].Rows[0]["uid"].ToString()!="")
				{
					model.uid=int.Parse(ds.Tables[0].Rows[0]["uid"].ToString());
				}
				if(ds.Tables[0].Rows[0]["custormid"]!=null && ds.Tables[0].Rows[0]["custormid"].ToString()!="")
				{
					model.custormid=int.Parse(ds.Tables[0].Rows[0]["custormid"].ToString());
				}
				if(ds.Tables[0].Rows[0]["serviceid"]!=null && ds.Tables[0].Rows[0]["serviceid"].ToString()!="")
				{
					model.serviceid=int.Parse(ds.Tables[0].Rows[0]["serviceid"].ToString());
				}
				if(ds.Tables[0].Rows[0]["cost"]!=null && ds.Tables[0].Rows[0]["cost"].ToString()!="")
				{
					model.cost=decimal.Parse(ds.Tables[0].Rows[0]["cost"].ToString());
				}
				if(ds.Tables[0].Rows[0]["remark"]!=null && ds.Tables[0].Rows[0]["remark"].ToString()!="")
				{
					model.remark=ds.Tables[0].Rows[0]["remark"].ToString();
				}
				if(ds.Tables[0].Rows[0]["addtime"]!=null && ds.Tables[0].Rows[0]["addtime"].ToString()!="")
				{
					model.addtime=DateTime.Parse(ds.Tables[0].Rows[0]["addtime"].ToString());
				}
                if (ds.Tables[0].Rows[0]["xslist"] != null && ds.Tables[0].Rows[0]["xslist"].ToString() != "")
                {
                    model.Xslist = ds.Tables[0].Rows[0]["xslist"].ToString();
                }
                if (ds.Tables[0].Rows[0]["sglist"] != null && ds.Tables[0].Rows[0]["sglist"].ToString() != "")
                {
                    model.Sglist =ds.Tables[0].Rows[0]["sglist"].ToString();
                }
                if (ds.Tables[0].Rows[0]["xslist_n"] != null && ds.Tables[0].Rows[0]["xslist_n"].ToString() != "")
                {
                    model.Xslist_n = ds.Tables[0].Rows[0]["xslist_n"].ToString();
                }
                if (ds.Tables[0].Rows[0]["sglist_n"] != null && ds.Tables[0].Rows[0]["sglist_n"].ToString() != "")
                {
                    model.Sglist_n = ds.Tables[0].Rows[0]["sglist_n"].ToString();
                }
				return model;
			}
			else
			{
				return null;
			}
		}

		/// <summary>
		/// 获得数据列表
		/// </summary>
		public DataSet GetList(string strWhere)
		{
			StringBuilder strSql=new StringBuilder();
            strSql.Append("select id,uid,custormid,serviceid,cost,remark,addtime,xslist,sglist,xslist_n,sglist_n ");
			strSql.Append(" FROM dt_cost ");
			if(strWhere.Trim()!="")
			{
				strSql.Append(" where "+strWhere);
			}
			return DbHelperSQL.Query(strSql.ToString());
		}
        /// <summary>
        /// 获得数据列表
        /// </summary>
        public DataSet GetList_V(string strWhere)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select id,uid,custormid,serviceid,cost,remark,addtime,xslist,sglist,xslist_n,sglist_n ");
            strSql.Append(" FROM view_cost ");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" where " + strWhere);
            }
            return DbHelperSQL.Query(strSql.ToString());
        }

		/// <summary>
		/// 获得前几行数据
		/// </summary>
		public DataSet GetList(int Top,string strWhere,string filedOrder)
		{
			StringBuilder strSql=new StringBuilder();
			strSql.Append("select ");
			if(Top>0)
			{
				strSql.Append(" top "+Top.ToString());
			}
            strSql.Append(" id,uid,custormid,serviceid,cost,remark,addtime,xslist,sglist,xslist_n,sglist_n ");
			strSql.Append(" FROM dt_cost ");
			if(strWhere.Trim()!="")
			{
				strSql.Append(" where "+strWhere);
			}
			strSql.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(strSql.ToString());
		}

		/// <summary>
		/// 获取记录总数
		/// </summary>
		public int GetRecordCount(string strWhere)
		{
			StringBuilder strSql=new StringBuilder();
			strSql.Append("select count(1) FROM dt_cost ");
			if(strWhere.Trim()!="")
			{
				strSql.Append(" where "+strWhere);
			}
			object obj = DbHelperSQL.GetSingle(strSql.ToString());
			if (obj == null)
			{
				return 0;
			}
			else
			{
				return Convert.ToInt32(obj);
			}
		}
		/// <summary>
		/// 分页获取数据列表
		/// </summary>
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder strSql=new StringBuilder();
			strSql.Append("SELECT * FROM ( ");
			strSql.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				strSql.Append("order by T." + orderby );
			}
			else
			{
				strSql.Append("order by T.id desc");
			}
			strSql.Append(")AS Row, T.*  from dt_cost T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				strSql.Append(" WHERE " + strWhere);
			}
			strSql.Append(" ) TT");
			strSql.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(strSql.ToString());
		}

		/*
		/// <summary>
		/// 分页获取数据列表
		/// </summary>
		public DataSet GetList(int PageSize,int PageIndex,string strWhere)
		{
			SqlParameter[] parameters = {
					new SqlParameter("@tblName", SqlDbType.VarChar, 255),
					new SqlParameter("@fldName", SqlDbType.VarChar, 255),
					new SqlParameter("@PageSize", SqlDbType.Int),
					new SqlParameter("@PageIndex", SqlDbType.Int),
					new SqlParameter("@IsReCount", SqlDbType.Bit),
					new SqlParameter("@OrderType", SqlDbType.Bit),
					new SqlParameter("@strWhere", SqlDbType.VarChar,1000),
					};
			parameters[0].Value = "dt_cost";
			parameters[1].Value = "id";
			parameters[2].Value = PageSize;
			parameters[3].Value = PageIndex;
			parameters[4].Value = 0;
			parameters[5].Value = 0;
			parameters[6].Value = strWhere;	
			return DbHelperSQL.RunProcedure("UP_GetRecordByPage",parameters,"ds");
		}*/

        // 获得查询分页数据
        /// </summary>
        public DataSet GetList(int pageSize, int pageIndex, string strWhere, string filedOrder, out int recordCount)
        {
            StringBuilder strSql = new StringBuilder();
            strSql.Append("select * FROM view_cost");
            if (strWhere.Trim() != "")
            {
                strSql.Append(" where " + strWhere);
            }
            recordCount = Convert.ToInt32(DbHelperSQL.GetSingle(PagingHelper.CreateCountingSql(strSql.ToString())));
            return DbHelperSQL.Query(PagingHelper.CreatePagingSql(recordCount, pageSize, pageIndex, strSql.ToString(), filedOrder));
        }

		#endregion  Method
	}
}

