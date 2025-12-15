using System;
using System.Collections.Generic;
using System.Text;

namespace Car.Model
{
    public class worker
    {
        private int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
        private string _name;

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
        private int _catid;

        public int Catid
        {
            get { return _catid; }
            set { _catid = value; }
        }
        private int _flag;

        public int Flag
        {
            get { return _flag; }
            set { _flag = value; }
        }


    }
}
