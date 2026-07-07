using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;

namespace garment_erp2.ADMIN
{
    public partial class sendingmessage : Form
    {
        public string _pono = string.Empty;
        public string _color = string.Empty;
        public Int32 _styleorderitemid = 0;
        public sendingmessage()
        {
            InitializeComponent();
        }

        private void sendingmessage_Load(object sender, EventArgs e)
        {
            LBLpono.Text = _pono;
            lblcolor.Text = _color;
            lblid.Text = _styleorderitemid.ToString();
            bind_merch();
            VIEWCOMMENTLIST();
        }

        private void VIEWCOMMENTLIST()
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = "";
            List<string> ls = new List<string>();
            richTextBox1.Text = "";
            var getcomment = (from x in context.pomessangerlists
                              join x2 in context.registrations
                              on x.regid equals x2.regid
                              where x.pono == LBLpono.Text && x.color == lblcolor.Text.Trim()
                              orderby x.msgid descending
                              select new
                              {
                                  x.message,
                                  x2.username
                              }).ToList();
            if (getcomment.Count() > 0)
            {
                for (int j = 0; j < getcomment.Count(); j++)
                {

                    _commentlist = "**************************************\n";
                    _commentlist += getcomment[j].message;
                    _commentlist += "\n*************************************";
                    ls.Add(_commentlist);
                }
            }
            for (int j1 = 0; j1 < ls.Count(); j1++)
            {
                richTextBox1.Text += ls[j1].ToString();
            }
        }

        private void bind_merch()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.checklist_pomislist("getuserdetails");
            if (dt.Rows.Count > 0)
            {
                dgvMessageTo.DataSource = dt;
                Common.gridcolor2(dgvMessageTo);
                dgvMessageTo.Columns[0].Visible = false;
            }
        }

        private void btnSend_Click(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }


        public Int32 GETUSERID(string _username)
        {
            Int32 _ID = 0;
            App_Code.erpdbDataContext context = new erpdbDataContext();
            var getid = (from x in context.registrations
                         where x.username.Trim().ToUpper() == _username.Trim().ToUpper()
                         select x).ToList();
            if (getid.Count() > 0)
            {
                _ID = Convert.ToInt32(getid[0].regid);
            }
            return _ID;
        }

        private void btnSend_Click_1(object sender, EventArgs e)
        {
            if (dgvMessageTo.SelectedRows.Count > 0)
            {
                for (int k = 0; k < dgvMessageTo.SelectedRows.Count; k++)
                {
                    int selectedIndex = dgvMessageTo.SelectedRows[k].Index;

                    Int32 _regid = Convert.ToInt32(dgvMessageTo.Rows[selectedIndex].Cells["regid"].Value.ToString());
                    string _messageto = (dgvMessageTo.Rows[selectedIndex].Cells["username"].Value.ToString());


                    string _commentlist = rtbMessage.Text.Trim().ToUpper();

                    string _header = "";
                    string _status = "";
                    string _placeby = "";
                    string _Mto = "";
                    _header = "DATE TIME :" + DateTime.Now + "\n";
                    string _itemname = "PONO : " + LBLpono.Text + "  COLOR : " + lblcolor.Text + "\n";
                    _placeby = "SENDER: " + Common.Username1;
                    _Mto = "RECEIVER: " + _messageto;

                    _commentlist = _itemname + "\n" + _header + "\n" + _placeby + "\n" + _Mto + "\n\n ->" + rtbMessage.Text.Trim().ToUpper() + "\n\n";

                    if (btnSend.Text.Trim().ToUpper() == "SEND")
                    {


                        App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

                        App_Code.pomessagechatlist a = new pomessagechatlist()
                        {
                            issender = "SENT",
                            isreceiver = "REPLY",
                            messageopen = "OPEN",
                            pono = _pono,
                            senderdatetime = DateTime.Now,
                            senderid = Common.UserID,
                            sendermessage = rtbMessage.Text.Trim().ToUpper(),
                            styleorderitemid = _styleorderitemid,
                            receiverid = GETUSERID(_messageto),

                        };
                        context.pomessagechatlists.InsertOnSubmit(a);
                        context.SubmitChanges();
                    }
                    else
                    {
                        App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

                        App_Code.pomessagechatlist a = new pomessagechatlist()
                        {
                            issender = "REPLY",
                            isreceiver = "SEND",
                            messageopen = "OPEN",
                            pono = _pono,
                            receiverdatetime = DateTime.Now,
                            receiverid = Common.UserID,
                            receivermessage = rtbMessage.Text.Trim().ToUpper(),
                            styleorderitemid = _styleorderitemid,

                        };
                        context.pomessagechatlists.InsertOnSubmit(a);
                        context.SubmitChanges();

                    }
                    //App_Code.pomessangerlist a = new garment_erp2.App_Code.pomessangerlist()
                    //{
                    //    message = _commentlist.ToUpper(),
                    //    color = lblcolor.Text.Trim(),
                    //    isactive = true,
                    //    createbywhome = Common.Username1,
                    //    messageopen = "OPEN",
                    //    pono = LBLpono.Text.Trim().ToUpper(),
                    //    regid = _regid,
                    //    styleorderitemid = Convert.ToInt32(lblid.Text),

                    //};
                    //context.pomessangerlists.InsertOnSubmit(a);
                    //context.SubmitChanges();
                }
                MessageBox.Show("DATA UPDATE SUCCESSFULLY...");
                VIEWCOMMENTLIST();
            }
        }

    }
}
