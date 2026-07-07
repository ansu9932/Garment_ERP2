using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;
using System.Collections;

namespace garment_erp2.sample
{
    public partial class developmentchat : Form
    {
        public Int32 _ENQN = 0;
        public string _MERCHNAME = string.Empty;
        public developmentchat()
        {
            InitializeComponent();
        }
        Hashtable emotions;

        private void developmentchat_Load(object sender, EventArgs e)
        {
            this.Text = "ENQUIRY NO : " + _ENQN.ToString() + "      USERNAME :" + _MERCHNAME;
            refresh();
            this.MinimizeBox = false;
            this.MaximizeBox = false;
            CreateEmotions();

        }
        void CreateEmotions()
        {
            emotions = new Hashtable(6);

            emotions.Add(":-)", garment_erp2.Properties.Resources.regular_smile1);
            emotions.Add(":)", garment_erp2.Properties.Resources.regular_smile1);
            emotions.Add(":-(", garment_erp2.Properties.Resources.sad_smile1);
            emotions.Add(":(", garment_erp2.Properties.Resources.sad_smile1);
            emotions.Add(":-P", garment_erp2.Properties.Resources.tongue_smile1);
            emotions.Add(":P", garment_erp2.Properties.Resources.tongue_smile1);
             //garment_erp2\garment_erp2\Resource\
            
            
        }

        //public static void AppendText(this RichTextBox box, string text, Color color, bool AddNewLine)
        //{
        //    if (AddNewLine)
        //    {
        //        text += Environment.NewLine;
        //    }

        //    box.SelectionStart = box.TextLength;
        //    box.SelectionLength = 0;

        //    box.SelectionColor = color;
        //    box.AppendText(text);
        //    box.SelectionColor = box.ForeColor;
        //}
        public void refresh()
        {
            richTextBox1.Text = "";
            //timer1.Enabled = true;
            App_Code.erpdbDataContext context = new erpdbDataContext();
            var getall = (from x in context.chatdevelopmentprocesses
                          where x.enquiryid == Convert.ToInt32(_ENQN)
                          select new
                          {
                              Username = x.username,
                              Dt = x.datetime,
                              Devp = x.developmentprocess
                          }).ToList();
            for (int i = 0; i < getall.Count; i++)
            {
                richTextBox1.AppendText(getall[i].Dt.ToString());
                richTextBox1.SelectionAlignment = HorizontalAlignment.Left;
                richTextBox1.AppendText(" | ");
                //richTextBox1.AppendText(System.Environment.NewLine);
                //richTextBox1.SelectionBackColor = Color.Pink;
                //richTextBox1.BorderStyle= BorderStyle.FixedSingle;

                richTextBox1.AppendText(getall[i].Username);
                richTextBox1.SelectionAlignment = HorizontalAlignment.Left;
                richTextBox1.AppendText(System.Environment.NewLine);
                richTextBox1.SelectionBackColor = Color.Pink;


                richTextBox1.Font = new Font("Times New Roman", 9);
                richTextBox1.AppendText("[" + getall[i].Devp + "]");
                richTextBox1.SelectionAlignment = HorizontalAlignment.Left;
                richTextBox1.AppendText(System.Environment.NewLine);
                richTextBox1.SelectionBackColor = Color.LightSteelBlue;

                richTextBox1.SelectionStart = richTextBox1.TextLength;
                richTextBox1.SelectionLength = 0;
                richTextBox1.SelectionColor = Color.GreenYellow;
                richTextBox1.SelectionColor = richTextBox1.ForeColor;
                richTextBox1.AppendText(System.Environment.NewLine);
                richTextBox1.AppendText(System.Environment.NewLine);

                richTextBox1.BackColor = Color.LightCyan;

                //    box.SelectionStart = box.TextLength;
                //    box.SelectionLength = 0;

                //    box.SelectionColor = color;
                //    box.AppendText(text);
                //    box.SelectionColor = box.ForeColor;


                //AppendText(RichTextBox, richTextBox1.Text, "green", false);

            }
            //for (int i = 0; i < getall.Count(); i++)
            //{
            //    dataGridView1.ColumnCount = 3;
            //    dataGridView1.Columns[0].Name = "Datetime";
            //    dataGridView1.Columns[1].Name = "UserName";
            //    dataGridView1.Columns[2].Name = "DevelopmentProcess";

            //    string[] row = new string[] { getall[i].datetime, getall[i].username, getall[i].developmentprocess };
            //    GVCHATAPPLICATION.Rows.Add(row);

            //}
            //GVCHATAPPLICATION.CellBorderStyle = DataGridViewCellBorderStyle.None;
            //this.GVCHATAPPLICATION.Columns["USERNAME"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            //this.GVCHATAPPLICATION.Columns["developmentprocess"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft;


        }
        private void btnsend_cuttinsendtocustomer_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            string _dept = string.Empty;
            if (Common.department == "FABRIC" || Common.department == "FABRIC DEPT")
            { _dept = "MARCHANT"; }
            if (Common.department == "MARCHANT")
            { _dept = "FABRIC"; }
            if (Common.department == "ADMIN DEPT")
            {
                _dept = "FABRIC";
            }

            string _MESSAGESTATUS = "OPEN";
            App_Code.chatdevelopmentprocess d = new chatdevelopmentprocess()
            {
                datetime = DateTime.Now,
                developmentprocess = txtdevelopprocess_customer.Text.Trim().ToUpper(),
                isactive = true,
                enquiryid = Convert.ToInt32(_ENQN),
                username = Common.Username1,
                messagestatus = _MESSAGESTATUS,
                department = _dept,
            };
            context.chatdevelopmentprocesses.InsertOnSubmit(d);
            context.SubmitChanges();
            refresh();
            txtdevelopprocess_customer.Text = "";
        }

        private void richTextBox1_Enter(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            var getupdate = (from x in context.chatdevelopmentprocesses
                             where x.enquiryid == _ENQN
                             select x).ToList();
            if (getupdate.Count() > 0)
            {
                foreach (App_Code.chatdevelopmentprocess ds in getupdate)
                {
                    ds.messagestatus = "CLOSED";
                    context.SubmitChanges();
                }
            }

        }
       

        private void txtdevelopprocess_customer_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
