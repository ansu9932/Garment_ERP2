using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PACKING_DEPT
{
    public partial class PKINGGOODS : Form
    {
        public PKINGGOODS()
        {
            InitializeComponent();
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.SUMMARYREPORT_waist("packingqty", txtpo_marker.Text);
            if (dt.Rows.Count > 0) { gvpkqty.DataSource = dt; } else { gvpkqty.DataSource = null; }
        }
        public void gettableformatesize_SENDINGMAIL_finalcuttingreport(string pono_1, string color_1)
        {
            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();

            DataTable dt = new DataTable();
            dt = new DataTable();
            
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getwaist = (from x in context.partywisecuttingdetails
                            where x.pono == (pono_1)  && x.color == color_1
                            && x.size != "0"
                            select new
                            {
                                x.waist,
                            }).Distinct().ToList();
            if (getwaist.Count() > 0)
            {
                dc1 = new DataColumn("SIZE", typeof(string));

                dt.Columns.Add(dc1);

                for (int m = 0; m < getwaist.Count(); m++)
                {
                    dc2 = new DataColumn(getwaist[m].waist.ToString().Trim(), typeof(string));

                    dt.Columns.Add(dc2);
                }
                dc31 = new DataColumn("TOTAL", typeof(string));

                dt.Columns.Add(dc31);

                gvfinalcuttingreport.DataSource = dt;
            }

            //END OF WAIST DISPLAYED


            var inseamwiseqty = (from x in context.partywisecuttingdetails
                                 where x.pono == (pono_1)  && x.color == color_1
                                 orderby x.inseam descending
                                 select new
                                 {
                                     x.inseam,

                                 }).Distinct().ToList();

            if (inseamwiseqty.Count() > 0)
            {

                for (int k = 0; k < inseamwiseqty.Count(); k++)
                {
                    Int32 _sum = 0;

                    var getwaist_INSEAM = (from x in context.partywisecuttingdetails
                                           where x.pono == (pono_1) && x.inseam == inseamwiseqty[k].inseam && x.color == color_1
                                           select new
                                           {
                                               x.waist,
                                           }).Distinct().ToList();
                    if (getwaist_INSEAM.Count() > 0)
                    {
                        DataRow dr = dt.NewRow();
                        for (int g = 0; g < getwaist_INSEAM.Count(); g++)
                        {

                            var inseamwiseqty1 = (from x in context.partywisecuttingdetails
                                                  where x.pono == (pono_1) && x.inseam == inseamwiseqty[k].inseam &&  x.waist == getwaist_INSEAM[g].waist && x.color == color_1
                                                  orderby x.inseam descending

                                                  select new
                                                  {
                                                      x.inseam,
                                                      x.totalfinalqty,

                                                  }).Distinct().ToList();



                            dr[0] = inseamwiseqty[k].inseam;

                            if (inseamwiseqty1.Count() > 0)
                            {
                                int m1 = 1;
                                for (m1 = 1; m1 <= inseamwiseqty1.Count(); m1++)
                                {
                                    int mx = 0;
                                    mx = gvfinalcuttingreport.Columns[getwaist_INSEAM[g].waist.ToString().Trim()].Index;
                                    //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                                    dr[mx] = inseamwiseqty1[m1 - 1].totalfinalqty;
                                    //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                    //dr[mx + 1] = _totalinseamwiseqty;
                                    _sum = _sum + Convert.ToInt32(inseamwiseqty1[m1 - 1].totalfinalqty);
                                }
                                //dr[m1 + 1] = _sum;

                            }

                        }
                        //dr[k + 1] = "TOTAL";
                        dr["TOTAL"] = _sum;
                        dt.Rows.Add(dr);


                    }

                }
            }

            gvfinalcuttingreport.DataSource = dt;
           
            //for (int ks = 0; ks < gvfinalcuttingreport.Columns.Count - 1; ks++)
            //{
            //    gvfinalcuttingreport.Columns[ks].Width = 50;
            //}

            Common.gridcolor1(gvfinalcuttingreport);

        }

        private void gvpkqty_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string _colorname = string.Empty;
            string _pono = string.Empty;

            foreach (DataGridViewRow dr1 in gvpkqty.Rows)
            {
                if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                {

                    _colorname = dr1.Cells["color"].Value.ToString();
                    _pono = dr1.Cells["pono"].Value.ToString();
                    gettableformatesize_SENDINGMAIL_finalcuttingreport(_pono, _colorname);
                }
            }
        }

        private void gvpkqty_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvpkqty.IsCurrentCellDirty)
            {
                gvpkqty.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }
    }
}
