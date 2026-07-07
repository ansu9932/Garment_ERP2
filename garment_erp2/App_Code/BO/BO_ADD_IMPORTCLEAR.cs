using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace garment_erp2.App_Code.BO
{
   public  class BO_ADD_IMPORTCLEAR
    {
        public BO_ADD_IMPORTCLEAR()
        {

        }

        
        Int32 _jobid = 0;
        DateTime _EntryDate = DateTime.Now;
        DateTime _billofentrydate = DateTime.Now;
        Int32 _billofentrycategoryid = 0;
        decimal _Charges = decimal.Zero;
        decimal _CreaditAmt = decimal.Zero;
        decimal _BalanceAmt = decimal.Zero;
        Int32 _regid = 0;
        Int32 _AgentID = 0;
        string _ContainerType = string.Empty;
        string _ContainerVolumn = string.Empty;
        string _ContainerNo = string.Empty;
        string _Noofpackages = string.Empty;
        DateTime _ETA = DateTime.Now;
        bool _IsGoodsArrived = false;
        string _TransportReceivedbywhome = string.Empty;
        string _TransportReceivedDestination = string.Empty;
        DateTime _GoodsClearDate = DateTime.Now;
        DateTime _DoReceivedDate = DateTime.Now;
        DateTime _invoiceqtyentrydate = DateTime.Now;
        string _invoiceno = string.Empty;
        decimal _invoiceqty = decimal.Zero;
        Int32 _lpoitemid = 0;
        string _Blno = string.Empty;
        string _FabricUsername = string.Empty;
        string _Status = string.Empty;
        DateTime _ETDDATE = DateTime.Now;
        string _RowMaterialCategoryname = string.Empty;
        string _Shipmode = string.Empty;
        DateTime _entrydatetime = DateTime.Now;
        decimal _DepositeAmt = decimal.Zero;
        bool _IssubmissionRefund = false;
        DateTime _Submissiondate = DateTime.Now;
        string _ClaimNumber = string.Empty;
        decimal _RefundAmt = decimal.Zero;
        Int32 _TRIMSSUBCATEGORYID = 0;
        Int32 _LPONO = 0;
        string _Tallyno = string.Empty;
        string _Chequeno = string.Empty;
        int _shppingport = 0;


        public int Jobid
        {
            get
            {
                return _jobid;
            }

            set
            {
                _jobid = value;
            }
        }

        public DateTime EntryDate
        {
            get
            {
                return _EntryDate;
            }

            set
            {
                _EntryDate = value;
            }
        }

        public DateTime Billofentrydate
        {
            get
            {
                return _billofentrydate;
            }

            set
            {
                _billofentrydate = value;
            }
        }

        public int Billofentrycategoryid
        {
            get
            {
                return _billofentrycategoryid;
            }

            set
            {
                _billofentrycategoryid = value;
            }
        }

        public decimal Charges
        {
            get
            {
                return _Charges;
            }

            set
            {
                _Charges = value;
            }
        }

        public decimal CreaditAmt
        {
            get
            {
                return _CreaditAmt;
            }

            set
            {
                _CreaditAmt = value;
            }
        }

        public decimal BalanceAmt
        {
            get
            {
                return _BalanceAmt;
            }

            set
            {
                _BalanceAmt = value;
            }
        }

        public int Regid
        {
            get
            {
                return _regid;
            }

            set
            {
                _regid = value;
            }
        }

        public int AgentID
        {
            get
            {
                return _AgentID;
            }

            set
            {
                _AgentID = value;
            }
        }

        public string ContainerType
        {
            get
            {
                return _ContainerType;
            }

            set
            {
                _ContainerType = value;
            }
        }

        public string ContainerVolumn
        {
            get
            {
                return _ContainerVolumn;
            }

            set
            {
                _ContainerVolumn = value;
            }
        }

        public string ContainerNo
        {
            get
            {
                return _ContainerNo;
            }

            set
            {
                _ContainerNo = value;
            }
        }

        public string Noofpackages
        {
            get
            {
                return _Noofpackages;
            }

            set
            {
                _Noofpackages = value;
            }
        }

        public DateTime ETA
        {
            get
            {
                return _ETA;
            }

            set
            {
                _ETA = value;
            }
        }

        public bool IsGoodsArrived
        {
            get
            {
                return _IsGoodsArrived;
            }

            set
            {
                _IsGoodsArrived = value;
            }
        }

        public string TransportReceivedbywhome
        {
            get
            {
                return _TransportReceivedbywhome;
            }

            set
            {
                _TransportReceivedbywhome = value;
            }
        }

        public string TransportReceivedDestination
        {
            get
            {
                return _TransportReceivedDestination;
            }

            set
            {
                _TransportReceivedDestination = value;
            }
        }

        public DateTime GoodsClearDate
        {
            get
            {
                return _GoodsClearDate;
            }

            set
            {
                _GoodsClearDate = value;
            }
        }

        public DateTime DoReceivedDate
        {
            get
            {
                return _DoReceivedDate;
            }

            set
            {
                _DoReceivedDate = value;
            }
        }

        public DateTime Invoiceqtyentrydate
        {
            get
            {
                return _invoiceqtyentrydate;
            }

            set
            {
                _invoiceqtyentrydate = value;
            }
        }

        public string Invoiceno
        {
            get
            {
                return _invoiceno;
            }

            set
            {
                _invoiceno = value;
            }
        }

        public decimal Invoiceqty
        {
            get
            {
                return _invoiceqty;
            }

            set
            {
                _invoiceqty = value;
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

        public string Blno
        {
            get
            {
                return _Blno;
            }

            set
            {
                _Blno = value;
            }
        }

        public string FabricUsername
        {
            get
            {
                return _FabricUsername;
            }

            set
            {
                _FabricUsername = value;
            }
        }

        public string Status
        {
            get
            {
                return _Status;
            }

            set
            {
                _Status = value;
            }
        }

        public DateTime ETDDATE
        {
            get
            {
                return _ETDDATE;
            }

            set
            {
                _ETDDATE = value;
            }
        }

        public string RowMaterialCategoryname
        {
            get
            {
                return _RowMaterialCategoryname;
            }

            set
            {
                _RowMaterialCategoryname = value;
            }
        }

        public string Shipmode
        {
            get
            {
                return _Shipmode;
            }

            set
            {
                _Shipmode = value;
            }
        }

        public DateTime Entrydatetime
        {
            get
            {
                return _entrydatetime;
            }

            set
            {
                _entrydatetime = value;
            }
        }

        public decimal DepositeAmt
        {
            get
            {
                return _DepositeAmt;
            }

            set
            {
                _DepositeAmt = value;
            }
        }

        public bool IssubmissionRefund
        {
            get
            {
                return _IssubmissionRefund;
            }

            set
            {
                _IssubmissionRefund = value;
            }
        }

        public DateTime Submissiondate
        {
            get
            {
                return _Submissiondate;
            }

            set
            {
                _Submissiondate = value;
            }
        }

        public string ClaimNumber
        {
            get
            {
                return _ClaimNumber;
            }

            set
            {
                _ClaimNumber = value;
            }
        }

        public decimal RefundAmt
        {
            get
            {
                return _RefundAmt;
            }

            set
            {
                _RefundAmt = value;
            }
        }

        public int TRIMSSUBCATEGORYID
        {
            get
            {
                return _TRIMSSUBCATEGORYID;
            }

            set
            {
                _TRIMSSUBCATEGORYID = value;
            }
        }

        public int LPONO
        {
            get
            {
                return _LPONO;
            }

            set
            {
                _LPONO = value;
            }
        }

        public string Tallyno
        {
            get
            {
                return _Tallyno;
            }

            set
            {
                _Tallyno = value;
            }
        }

        public string Chequeno
        {
            get
            {
                return _Chequeno;
            }

            set
            {
                _Chequeno = value;
            }
        }

        public int Shppingport
        {
            get
            {
                return _shppingport;
            }

            set
            {
                _shppingport = value;
            }
        }
    }
}
