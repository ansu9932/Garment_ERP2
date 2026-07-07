using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;

namespace garment_erp2
{
    public class BO_MASTERCHART
    {
        public BO_MASTERCHART()
        {
            //
            // TODO: Add constructor logic here
            //
        }
        string _remark = string.Empty;

        public string Remark
        {
            get { return _remark; }
            set { _remark = value; }
        }

        DateTime _datetime = DateTime.Now;

        public DateTime Datetime
        {
            get { return _datetime; }
            set { _datetime = value; }
        }
        string _color = string.Empty;

        public string Color
        {
            get { return _color; }
            set { _color = value; }
        }

        string _buyerstylename = string.Empty;

        public string Buyerstylename
        {
            get { return _buyerstylename; }
            set { _buyerstylename = value; }
        }
        string _productname = string.Empty;

        public string Productname
        {
            get { return _productname; }
            set { _productname = value; }
        }
        string _accountno = string.Empty;

        public string Accountno
        {
            get { return _accountno; }
            set { _accountno = value; }
        }
        string _emtdate = string.Empty;

        public string Emtdate
        {
            get { return _emtdate; }
            set { _emtdate = value; }
        }
        string _paymentdate = string.Empty;

        public string Paymentdate
        {
            get { return _paymentdate; }
            set { _paymentdate = value; }
        }
        string _tallyno = string.Empty;

        public string Tallyno
        {
            get { return _tallyno; }
            set { _tallyno = value; }
        }
        string _paymentremark = string.Empty;

        public string Paymentremark
        {
            get { return _paymentremark; }
            set { _paymentremark = value; }
        }
        string _chequeno = string.Empty;

        public string Chequeno
        {
            get { return _chequeno; }
            set { _chequeno = value; }
        }
        Int32 _bankid = 0;

        public Int32 Bankid
        {
            get { return _bankid; }
            set { _bankid = value; }
        }
        string _emtinvoiceno = string.Empty;

        public string Emtinvoiceno
        {
            get { return _emtinvoiceno; }
            set { _emtinvoiceno = value; }
        }
        string _paymenttype = string.Empty;

        public string Paymenttype
        {
            get { return _paymenttype; }
            set { _paymenttype = value; }
        }
        string _BANDACCOUTNO = string.Empty;

        public string BANDACCOUTNO
        {
            get { return _BANDACCOUTNO; }
            set { _BANDACCOUTNO = value; }
        }
        Int32 _REGID = 0;

        public Int32 REGID
        {
            get { return _REGID; }
            set { _REGID = value; }
        }

        string _paidby = string.Empty;

        public string Paidby
        {
            get { return _paidby; }
            set { _paidby = value; }
        }

        Int32 _partycuttingid = 0;

        public Int32 Partycuttingid
        {
            get { return _partycuttingid; }
            set { _partycuttingid = value; }
        }
        Int32 _qty = 0;

        public Int32 Qty
        {
            get { return _qty; }
            set { _qty = value; }
        }
        decimal _gw = decimal.Zero;

        public decimal Gw
        {
            get { return _gw; }
            set { _gw = value; }
        }

       
        Int32 _poid = 0;

        public Int32 Poid
        {
            get { return _poid; }
            set { _poid = value; }
        }
        Int32 _from = 0;

        public Int32 From
        {
            get { return _from; }
            set { _from = value; }
        }
        Int32 _to = 0;

        public Int32 To
        {
            get { return _to; }
            set { _to = value; }
        }
        Int32 _pkkid = 0;

        public Int32 Pkkid
        {
            get { return _pkkid; }
            set { _pkkid = value; }
        }

        string _brandname = string.Empty;

        public string Brandname
        {
            get { return _brandname; }
            set { _brandname = value; }
        }
        Int32 _brandid = 0;

        public Int32 Brandid
        {
            get { return _brandid; }
            set { _brandid = value; }
        }
        Int32 _allocationregid = 0;

        public Int32 Allocationregid
        {
            get { return _allocationregid; }
            set { _allocationregid = value; }
        }
        string _buyername = string.Empty;

        public string Buyername
        {
            get { return _buyername; }
            set { _buyername = value; }
        }
        string _address = string.Empty;

        public string Address
        {
            get { return _address; }
            set { _address = value; }
        }
        string _countryname = string.Empty;

        public string Countryname
        {
            get { return _countryname; }
            set { _countryname = value; }
        }
        string _mobileno = string.Empty;

        public string Mobileno
        {
            get { return _mobileno; }
            set { _mobileno = value; }
        }
        string _emailid = string.Empty;

        public string Emailid
        {
            get { return _emailid; }
            set { _emailid = value; }
        }
        string _waist = string.Empty;

        public string Waist
        {
            get { return _waist; }
            set { _waist = value; }
        }
        string _inseam = string.Empty;

        public string Inseam
        {
            get { return _inseam; }
            set { _inseam = value; }
        }
        string _portofloading = string.Empty;

        public string Portofloading
        {
            get { return _portofloading; }
            set { _portofloading = value; }
        }
        string _CONTAINERSIZE = string.Empty;

        public string CONTAINERSIZE
        {
            get { return _CONTAINERSIZE; }
            set { _CONTAINERSIZE = value; }
        }
        string _CONTAINERNO = string.Empty;

        public string CONTAINERNO
        {
            get { return _CONTAINERNO; }
            set { _CONTAINERNO = value; }
        }
        string _CONTAINERTYPE = string.Empty;

        public string CONTAINERTYPE
        {
            get { return _CONTAINERTYPE; }
            set { _CONTAINERTYPE = value; }
        }
        string _PAYMENTTERMS = string.Empty;

        public string PAYMENTTERMS
        {
            get { return _PAYMENTTERMS; }
            set { _PAYMENTTERMS = value; }
        }
        string _tasktype = string.Empty;

        public string Tasktype
        {
            get { return _tasktype; }
            set { _tasktype = value; }
        }
        decimal _unitprice = decimal.Zero;

        public decimal Unitprice
        {
            get { return _unitprice; }
            set { _unitprice = value; }
        }
        string _status = string.Empty;

        public string Status
        {
            get { return _status; }
            set { _status = value; }
        }
        string _pricevaliditytime = string.Empty;

        public string Pricevaliditytime
        {
            get { return _pricevaliditytime; }
            set { _pricevaliditytime = value; }
        }
        Int32 _serviceproviderid = 0;

        public Int32 Serviceproviderid
        {
            get { return _serviceproviderid; }
            set { _serviceproviderid = value; }
        }
        string _serviceprovidername = string.Empty;

        public string Serviceprovidername
        {
            get { return _serviceprovidername; }
            set { _serviceprovidername = value; }
        }
       
        
        string _website = string.Empty;

        public string Website
        {
            get { return _website; }
            set { _website = value; }
        }
        string _contactperson = string.Empty;

        public string Contactperson
        {
            get { return _contactperson; }
            set { _contactperson = value; }
        }
        bool _ISACTIVE = true;

        public bool ISACTIVE
        {
            get { return _ISACTIVE; }
            set { _ISACTIVE = value; }
        }
        Int32 _emtid = 0;

        public Int32 Emtid
        {
            get { return _emtid; }
            set { _emtid = value; }
        }
        Int32 _emtitemist = 0;

        public Int32 Emtitemist
        {
            get { return _emtitemist; }
            set { _emtitemist = value; }
        }
        Int32 _balqty = 0;

        public Int32 Balqty
        {
            get { return _balqty; }
            set { _balqty = value; }
        }
        string _weekstatus = string.Empty;

        public string Weekstatus
        {
            get { return _weekstatus; }
            set { _weekstatus = value; }
        }
        string _day = string.Empty;

        public string Day
        {
            get { return _day; }
            set { _day = value; }
        }
        string _month = string.Empty;

        public string Month
        {
            get { return _month; }
            set { _month = value; }
        }
        string _year = string.Empty;

        public string Year
        {
            get { return _year; }
            set { _year = value; }
        }
        string _stylename = string.Empty;

        public string Stylename
        {
            get { return _stylename; }
            set { _stylename = value; }
        }

        Int32 _taskin = 0;

        public Int32 Taskin
        {
            get { return _taskin; }
            set { _taskin = value; }
        }
        Int32 _taskout = 0;

        public Int32 Taskout
        {
            get { return _taskout; }
            set { _taskout = value; }
        }
        Int32 _storegevalue = 0;

        public Int32 Storegevalue
        {
            get { return _storegevalue; }
            set { _storegevalue = value; }
        }
        Int32 _RATIOQTY = 0;

        public Int32 RATIOQTY
        {
            get { return _RATIOQTY; }
            set { _RATIOQTY = value; }
        }
        Int32 _NOOFPACKQTY = 0;

        public Int32 NOOFPACKQTY
        {
            get { return _NOOFPACKQTY; }
            set { _NOOFPACKQTY = value; }
        }
        Int32 _PERPACKQTY = 0;

        public Int32 PERPACKQTY
        {
            get { return _PERPACKQTY; }
            set { _PERPACKQTY = value; }
        }
        string _dayname = string.Empty;

        public string Dayname
        {
            get { return _dayname; }
            set { _dayname = value; }
        }
        string _monthname = string.Empty;

        public string Monthname
        {
            get { return _monthname; }
            set { _monthname = value; }
        }
        decimal _discount = decimal.Zero;

        public decimal Discount
        {
            get { return _discount; }
            set { _discount = value; }
        }
        decimal _ttlamt = decimal.Zero;

        public decimal Ttlamt
        {
            get { return _ttlamt; }
            set { _ttlamt = value; }
        }
        decimal _ttfnlamt = decimal.Zero;

        public decimal Ttfnlamt
        {
            get { return _ttfnlamt; }
            set { _ttfnlamt = value; }
        }
        Int32 _issuedqty = 0;

        public Int32 Issuedqty
        {
            get { return _issuedqty; }
            set { _issuedqty = value; }
        }

        string _amtinword = string.Empty;

        public string Amtinword
        {
            get { return _amtinword; }
            set { _amtinword = value; }
        }
        Int32 _mdanumber = 0;

        public Int32 Mdanumber
        {
            get { return _mdanumber; }
            set { _mdanumber = value; }
        }
        Int32 _tmsinv = 0;

        public Int32 Tmsinv
        {
            get { return _tmsinv; }
            set { _tmsinv = value; }
        }
        decimal _discountvalue = decimal.Zero;

        public decimal Discountvalue
        {
            get { return _discountvalue; }
            set { _discountvalue = value; }
        }

        public string Ttlcrtn
        {
            get
            {
                return _ttlcrtn;
            }

            set
            {
                _ttlcrtn = value;
            }
        }

        public string Ttlgw
        {
            get
            {
                return _ttlgw;
            }

            set
            {
                _ttlgw = value;
            }
        }

        public string Ttlnw
        {
            get
            {
                return _ttlnw;
            }

            set
            {
                _ttlnw = value;
            }
        }

        public string Invoicecode
        {
            get
            {
                return _invoicecode;
            }

            set
            {
                _invoicecode = value;
            }
        }

        public int ChildInvoiceno
        {
            get
            {
                return _ChildInvoiceno;
            }

            set
            {
                _ChildInvoiceno = value;
            }
        }

        string _ttlcrtn = string.Empty;
        string _ttlgw = string.Empty;
        string _ttlnw = string.Empty;

        string _invoicecode = string.Empty;
        Int32 _ChildInvoiceno = 0;


    }
}
