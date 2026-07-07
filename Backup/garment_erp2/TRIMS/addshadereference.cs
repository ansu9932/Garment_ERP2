using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.TRIMS
{
    public partial class addshadereference : Form
    {
        public string mode = "";
        public string _shdname = "";
        public addshadereference()
        {

            InitializeComponent();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            App_Code.addshadereferencedetail a = new garment_erp2.App_Code.addshadereferencedetail()
            {
                shadename = txtshaderef.Text.ToString().ToUpper(),

            };
            context.addshadereferencedetails.InsertOnSubmit(a);
            context.SubmitChanges();
            MessageBox.Show("DATA ENTERED SUCCESSFULLY");
            txtshaderef.Text = ""; txtshaderef.Focus();
            bind_shaderef();

        }

        private void addshadereference_Load(object sender, EventArgs e)
        {
            bind_shaderef();
        }

        private void bind_shaderef()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getshd = (from x in context.addshadereferencedetails
                          orderby x.shadid descending
                          select new
                          {
                              x.shadename

                          }).ToList();
            gvshaderef.DataSource = getshd;
        }
    }
}
