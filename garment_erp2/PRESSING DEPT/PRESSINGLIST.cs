using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PRESSING_DEPT
{
    public partial class PRESSINGLIST : Form
    {
        public PRESSINGLIST()
        {
            InitializeComponent();
        }

        private void PRESSINGLIST_Load(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = null;
            GVTAGGIN.Columns.Clear();

             dt = balacc.checklist_pomislist1111("pressinglist");
            if (dt.Rows.Count > 0)
            {
                GVTAGGIN.DataSource = dt;
                Common.gridcolor2(GVTAGGIN);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                GVTAGGIN.Columns.Add(btn);
                btn.HeaderText = "SZ SHEET";
                btn.Text = "VIEW";
                btn.Name = "btnbalpcslist";
                btn.UseColumnTextForButtonValue = true;
                GVTAGGIN.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            }
        }
    }
}
