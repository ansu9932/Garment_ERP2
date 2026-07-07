using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;


namespace garment_erp2.sample
{
    public partial class samplehistryupdated : Form
    {
        public int[] OrderIdList;
        string _sampleid = "";

        public samplehistryupdated()
        {
            InitializeComponent();
        }

        private void samplehistryupdated_Load(object sender, EventArgs e)
        {
            LBLHANDOVER.Text = _sampleid.Trim();
            
            //for (int k = 0; k < OrderIdList.Count(); k++)
            //{
            //    _sampleid = _sampleid + "," + OrderIdList[k].ToString();

            //}
            //MessageBox.Show("SELECTED SAMPLE ID  LIST : " + _sampleid);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.checklist_pomislist11("checkdevelopmentchartmessgereadornotbyuser", Convert.ToInt32(LBLHANDOVER.Text));
            if (dt.Rows.Count > 0)
            {


                for (int k = 0; k < OrderIdList.Count(); k++)
                {
                    //_sampleid = _sampleid + OrderIdList[k].ToString();


                    erpdbDataContext context = new erpdbDataContext();

                    var get = (from x in context.sampleplanrequests
                               where x.sampleid == Convert.ToInt32(OrderIdList[k].ToString())
                               select new
                               {
                                   x.status,
                                   x.sampleid,
                               }).ToList();

                    string _commentlist = rctcomment.Text.Trim().ToUpper();

                    string _header = "";
                    string _status = "";
                    string _placeby = "";
                    string _SAMPLEID = "";

                    _header = "DATE TIME :" + DateTime.Now + "\n";
                    _status = "STATUS : " + get[0].status.ToUpper() + "- > HANDOVER";
                    _placeby = "USERNAME : " + Common.Username1;
                    _SAMPLEID = "SAMPLE ID : " + get[0].sampleid;
                    _commentlist = _header + "\n" + _SAMPLEID + "\n" + _status + "\n" + _placeby + "\n" + rctcomment.Text.Trim().ToUpper() + "\n\n";

                    samplehistryreporthandoverdirectly s = new samplehistryreporthandoverdirectly()
                    {
                        comment = _commentlist.ToUpper(),
                        datetime = DateTime.Now,
                        username = Common.Username1
                    };
                    context.samplehistryreporthandoverdirectlies.InsertOnSubmit(s);
                    context.SubmitChanges();

                    if (s.shid > 0)
                    {
                        var get1 = (from x in context.sampleplanrequests
                                    where x.sampleid == Convert.ToInt32(OrderIdList[k].ToString())
                                    select x).ToList();

                        if (get1.Count() > 0)
                        {
                            foreach (sampleplanrequest sm in get1)
                            {
                                sm.status = "HANDOVER";
                                sm.handoverdate = DateTime.Now.ToString("dd/MMMM/yyyy");
                                context.SubmitChanges();
                            }

                        }
                    }
                }
                MessageBox.Show("update successfully");
                this.Close();
            }
            else
            {
                MessageBox.Show("Already Handover...!");
            }
        }
    }
}
