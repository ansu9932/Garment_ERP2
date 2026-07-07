using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace garment_erp2.App_Code.BO
{
    public class BO_ADD_PAYMENTPROCESS
    {
        public BO_ADD_PAYMENTPROCESS()
        {
           

        }


        DateTime _Datetime = DateTime.Now;

        public DateTime Datetime
        {
            get { return _Datetime; }
            set { _Datetime = value; }
        }
        decimal _BankCharges = decimal.Zero;

        public decimal BankCharges
        {
            get { return _BankCharges; }
            set { _BankCharges = value; }
        }
        decimal _DebiteNoteCharges = decimal.Zero;

        public decimal DebiteNoteCharges
        {
            get { return _DebiteNoteCharges; }
            set { _DebiteNoteCharges = value; }
        }
        decimal _OtherCharges = decimal.Zero;

        public decimal OtherCharges
        {
            get { return _OtherCharges; }
            set { _OtherCharges = value; }
        }
        decimal _MDAPcsCharges = decimal.Zero;

        public decimal MDAPcsCharges
        {
            get { return _MDAPcsCharges; }
            set { _MDAPcsCharges = value; }
        }
        decimal _MDACRTNCharges = decimal.Zero;

        public decimal MDACRTNCharges
        {
            get { return _MDACRTNCharges; }
            set { _MDACRTNCharges = value; }
        }
        Int32 _regid = 0;

        public Int32 Regid
        {
            get { return _regid; }
            set { _regid = value; }
        }
        DateTime _lastupdateddatetime = DateTime.Now;

        public DateTime Lastupdateddatetime
        {
            get { return _lastupdateddatetime; }
            set { _lastupdateddatetime = value; }
        }
        decimal _TotalAmount = decimal.Zero;

        public decimal TotalAmount
        {
            get { return _TotalAmount; }
            set { _TotalAmount = value; }
        }
        string _BuyerReferenceNo = string.Empty;

        public string BuyerReferenceNo
        {
            get { return _BuyerReferenceNo; }
            set { _BuyerReferenceNo = value; }
        }
        string _SupplierNumber = string.Empty;

        public string SupplierNumber
        {
            get { return _SupplierNumber; }
            set { _SupplierNumber = value; }
        }

        Int32 _tminvoiceno = 0;

        public Int32 Tminvoiceno
        {
            get { return _tminvoiceno; }
            set { _tminvoiceno = value; }
        }
        string _status = string.Empty;

        public string Status
        {
            get { return _status; }
            set { _status = value; }
        }
        string _PaymentMethod = string.Empty;

        public string PaymentMethod
        {
            get { return _PaymentMethod; }
            set { _PaymentMethod = value; }
        }
        Int32 _RemmiteID = 0;

        public Int32 RemmiteID
        {
            get { return _RemmiteID; }
            set { _RemmiteID = value; }
        }

        public int PaymentID
        {
            get
            {
                return _PaymentID;
            }

            set
            {
                _PaymentID = value;
            }
        }

        public string Paymentmode
        {
            get
            {
                return _paymentmode;
            }

            set
            {
                _paymentmode = value;
            }
        }

        public string Buyercode
        {
            get
            {
                return _buyercode;
            }

            set
            {
                _buyercode = value;
            }
        }

        public string Rowmaterialtype
        {
            get
            {
                return _rowmaterialtype;
            }

            set
            {
                _rowmaterialtype = value;
            }
        }

        public int Lpono
        {
            get
            {
                return _lpono;
            }

            set
            {
                _lpono = value;
            }
        }

        public decimal RequestedToPayAmt
        {
            get
            {
                return _RequestedToPayAmt;
            }

            set
            {
                _RequestedToPayAmt = value;
            }
        }

        public int Lpoitemid
        {
            get
            {
                return _lpoitemid;
            }

            set
            {
                _lpoitemid = value;
            }
        }

        public int Currentyid
        {
            get
            {
                return _currentyid;
            }

            set
            {
                _currentyid = value;
            }
        }

        public int Trimssubcategoryid
        {
            get
            {
                return _trimssubcategoryid;
            }

            set
            {
                _trimssubcategoryid = value;
            }
        }

        public string Requestbyusername
        {
            get
            {
                return _requestbyusername;
            }

            set
            {
                _requestbyusername = value;
            }
        }

        public decimal TotalDueAmt
        {
            get
            {
                return _TotalDueAmt;
            }

            set
            {
                _TotalDueAmt = value;
            }
        }

        public decimal TotalAmt
        {
            get
            {
                return _TotalAmt;
            }

            set
            {
                _TotalAmt = value;
            }
        }

        public decimal Percentage
        {
            get
            {
                return _Percentage;
            }

            set
            {
                _Percentage = value;
            }
        }

        public string Tallyno
        {
            get
            {
                return _tallyno;
            }

            set
            {
                _tallyno = value;
            }
        }

        public string Chequeno
        {
            get
            {
                return _chequeno;
            }

            set
            {
                _chequeno = value;
            }
        }

        public DateTime Chequedate
        {
            get
            {
                return _chequedate;
            }

            set
            {
                _chequedate = value;
            }
        }

        public decimal Totalpaidamt
        {
            get
            {
                return _totalpaidamt;
            }

            set
            {
                _totalpaidamt = value;
            }
        }

        public decimal Actualpaidamt
        {
            get
            {
                return _actualpaidamt;
            }

            set
            {
                _actualpaidamt = value;
            }
        }

        public string Remark
        {
            get
            {
                return _remark;
            }

            set
            {
                _remark = value;
            }
        }

        public string Currencyname
        {
            get
            {
                return _currencyname;
            }

            set
            {
                _currencyname = value;
            }
        }

        public decimal Conversion
        {
            get
            {
                return _conversion;
            }

            set
            {
                _conversion = value;
            }
        }

        public string Amtinword
        {
            get
            {
                return _amtinword;
            }

            set
            {
                _amtinword = value;
            }
        }

        public int Bankid
        {
            get
            {
                return _bankid;
            }

            set
            {
                _bankid = value;
            }
        }

        public int PaymentId
        {
            get
            {
                return _paymentId;
            }

            set
            {
                _paymentId = value;
            }
        }

        public int FCYID
        {
            get
            {
                return _FCYID;
            }

            set
            {
                _FCYID = value;
            }
        }

        public int ITEMID
        {
            get
            {
                return _ITEMID;
            }

            set
            {
                _ITEMID = value;
            }
        }

        public int STYLEORDERITEMID
        {
            get
            {
                return _STYLEORDERITEMID;
            }

            set
            {
                _STYLEORDERITEMID = value;
            }
        }

        Int32 _PaymentID = 0;
        string _paymentmode = string.Empty;
        string _buyercode = string.Empty;
        string _rowmaterialtype = string.Empty;
        Int32 _lpono = 0;
        decimal _RequestedToPayAmt = decimal.Zero;
        Int32 _lpoitemid = 0;
        Int32 _currentyid = 0;
        Int32 _trimssubcategoryid = 0;
        string _requestbyusername = string.Empty;
        decimal _TotalDueAmt = decimal.Zero;
        decimal _TotalAmt = decimal.Zero;
        decimal _Percentage = decimal.Zero;

        string _tallyno = string.Empty;
        string _chequeno = string.Empty;
        DateTime _chequedate = DateTime.Now;
        decimal _totalpaidamt = decimal.Zero;
        decimal _actualpaidamt = decimal.Zero;
        string _remark = string.Empty;
        string _currencyname = string.Empty;
        decimal _conversion = decimal.Zero;
        string _amtinword = string.Empty;
        Int32 _bankid = 0;
        Int32 _paymentId = 0;

        Int32 _FCYID = 0;
        Int32 _ITEMID = 0;
        Int32 _STYLEORDERITEMID = 0;


    }
}
