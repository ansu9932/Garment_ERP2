using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.sample
{
    public partial class STYLEDETAILS : Form
    {
        BO_Add_Stylesdetails objstyles = new BO_Add_Stylesdetails();
        BAL_Add_styles balstyles = new BAL_Add_styles();
        DataTable dt = new DataTable();
        public STYLEDETAILS()
        {
            InitializeComponent();
        }

        private void TXTETNO_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BO_Add_Stylesdetails objstyles = new BO_Add_Stylesdetails();
                BAL_Add_styles balstyles = new BAL_Add_styles();

                if (TXTETNO.Text != "")
                {
                    int x = Convert.ToInt32(TXTETNO.Text.Trim());
                    objstyles.Etno = x;

                    dt = new DataTable();
                    dt = balstyles.selectallbyetno("selectallbyetno1", objstyles);


                    //dt = balaudit.selectallbysampleiddetailsiseditedfalse("selectallbysampleiddetailsiseditedfalse", objaudit);
                    if (dt.Rows.Count > 0)
                    {

                        dataGridView1.DataSource = dt; Common.gridcolor(dataGridView1);
                    }
                }
            }
        }

        private void STYLEDETAILS_Load(object sender, EventArgs e)
        {
            Bind_Grid();
        }
        public void Bind_Grid()
        {
            DataTable dt = new DataTable();
            dt = balstyles.selectallbyetno111("1selectallbyetno");
            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
                Common.gridcolor1(dataGridView1);
                
            }
        }

        private void TXTETNO_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
