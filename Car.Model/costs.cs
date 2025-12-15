using System;
namespace Car.Model
{
	/// <summary>
	/// dt_cost:实体类(属性说明自动提取数据库字段的描述信息)
	/// </summary>
	[Serializable]
	public partial class costs
	{
		public costs()
		{}
		#region Model
		private int _id;
		private int? _uid;
		private int? _custormid;
		private int? _serviceid;
		private decimal? _cost;
		private string _remark;
		private DateTime? _addtime;
        private string _sglist;

        public string Sglist
        {
            get { return _sglist; }
            set { _sglist = value; }
        }
        private string _xslist;

        public string Xslist
        {
            get { return _xslist; }
            set { _xslist = value; }
        }

        private string _sglist_n;

        public string Sglist_n
        {
            get { return _sglist_n; }
            set { _sglist_n = value; }
        }
        private string _xslist_n;

        public string Xslist_n
        {
            get { return _xslist_n; }
            set { _xslist_n = value; }
        }

		/// <summary>
		/// 
		/// </summary>
		public int id
		{
			set{ _id=value;}
			get{return _id;}
		}
		/// <summary>
		/// 
		/// </summary>
		public int? uid
		{
			set{ _uid=value;}
			get{return _uid;}
		}
		/// <summary>
		/// 
		/// </summary>
		public int? custormid
		{
			set{ _custormid=value;}
			get{return _custormid;}
		}
		/// <summary>
		/// 
		/// </summary>
		public int? serviceid
		{
			set{ _serviceid=value;}
			get{return _serviceid;}
		}
		/// <summary>
		/// 
		/// </summary>
		public decimal? cost
		{
			set{ _cost=value;}
			get{return _cost;}
		}
		/// <summary>
		/// 
		/// </summary>
		public string remark
		{
			set{ _remark=value;}
			get{return _remark;}
		}
		/// <summary>
		/// 
		/// </summary>
		public DateTime? addtime
		{
			set{ _addtime=value;}
			get{return _addtime;}
		}
		#endregion Model

	}
}

