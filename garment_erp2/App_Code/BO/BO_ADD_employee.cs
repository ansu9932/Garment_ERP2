using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

    public class BO_ADD_employee
    {
        public BO_ADD_employee()
        {

        }

        string _empname = string.Empty;

        public string Empname
        {
            get { return _empname; }
            set { _empname = value; }
        }
        Int32 _empid = 0;

        public Int32 Empid
        {
            get { return _empid; }
            set { _empid = value; }
        }
    }


