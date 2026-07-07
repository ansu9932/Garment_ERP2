using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Data.SqlClient;
using System.Data.OleDb;
using System.Configuration;

namespace garment_erp2.sample
{
    public partial class uploadingfarahordersheet : Form
    {
        public uploadingfarahordersheet()
        {
            InitializeComponent();
        }
        string curFileName;
        string curFileFormat;

        DataTable dt = new DataTable();
        int fieldcount;
        DataSet ds = new DataSet();
        SqlConnection cn2 = new SqlConnection(ConfigurationSettings.AppSettings["Conn"]);

        private void btnUpload_Click(object sender, EventArgs e)
        {

        }

        private void btnBrowseSource_Click(object sender, EventArgs e)
        {
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            //OpenFileDialog opendig = new OpenFileDialog();
            //opendig.Filter = "PDF Files (*.pdf) |*.pdf|JPG files (*.jpg)|*.jpg|JPEG files (*.jpeg)|*.jpeg|BMP Files (*.bmp)|*.bmp|PNG Files (*.png)|*.png|TIF Files (*.tif)|*.tif";
            //opendig.Title = "Select file to Upload";
            //if (opendig.ShowDialog() == DialogResult.OK)
            //{
            //    curFileName = opendig.FileName;
            //    txtBrowse.Text = curFileName;
            //}
            //switch (opendig.FilterIndex)
            //{
            //    case 1:
            //        curFileFormat = ".pdf";
            //        break;
            //    case 2:
            //        curFileFormat = ".jpg";
            //        break;
            //    case 3:
            //        curFileFormat = ".jpeg";
            //        break;
            //    case 4:
            //        curFileFormat = ".bmp";
            //        break;
            //    case 5:
            //        curFileFormat = ".png";
            //        break;
            //    case 6:
            //        curFileFormat = ".tif";
            //        break;
            //    default:
            //        MessageBox.Show("unknown file format");
            //        break;
            //}
            try
            {
                openFileDialog1.Filter = "Excel Files (*.xls) |*.xls";
                if (DialogResult.OK == openFileDialog1.ShowDialog())
                {
                    txtBrowse.Text = openFileDialog1.FileName;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Couldn't access data due to this error :- " + ex.Message);
            }
 
        }

        private void btnShowData_Click(object sender, EventArgs e)
        {
            //if (txtBrowse.Text != "")
            //{
            //    try
            //    {
            //        FileStream file = new FileStream(txtBrowse.Text, FileMode.Open, FileAccess.Read);
            //        byte[] rawdata = new byte[file.Length];
            //        file.Read(rawdata, 0, System.Convert.ToInt32(file.Length));
            //        file.Close();
            //        //string sql = "SELECT * FROM customerattachment";

            //        //SqlCommand cmd = new SqlCommand("INSERT INTO customerattachment (filecode, attachmentfile, attachmenttype, attachmenttime) VALUES ('" + 1222+ "',@File,'" + curFileFormat + "',getdate())", cn);
            ////        //cmd.Parameters.Add("@File", SqlDbType.Image, rawdata.Length).Value = rawdata;
            ////        //cmd.ExecuteNonQuery();
            ////        //closeConnection();
            ////        //sendUpdatedCustomerMsgs();
            ////        MessageBox.Show("Customer FAX Uploaded Successfully", "Customer FAX Upload Success !", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ////        txtBrowse.Text = string.Empty;
                    
                    

            ////    }
            ////    catch (Exception ex)
            ////    {
            ////        MessageBox.Show("Couldn't access data due to this error :- " + ex.Message);
            ////    }
            ////    finally
            ////    {
            ////        //closeConnection();
            ////    }
            ////}
            ////else
            ////{
            ////    MessageBox.Show("Please select an file to Upload.", "First select an file !", MessageBoxButtons.OK, MessageBoxIcon.Error);
            ////    //txtBrowse.PerformClick();
            ////}
            //try
            //{
            //    ds.Reset();
            //    //MyConnection = New System.Data.OleDb.OleDbConnection("provider=Microsoft.Jet.OLEDB.4.0;Data Source='c:\vb.net-informations.xls';Extended Properties=Excel 8.0;")

            //    //OleDbConnection cn = new OleDbConnection("provider=Microsoft.Jet.OLEDB.4.0;Data Source="+ + ";Extended Properties=Excel 8.0;");
            //    //OleDbDataAdapter da = new OleDbDataAdapter("select * from [sheet1$]", cn);

            //    da.Fill(ds);
            //    dataGridView2.DataSource = ds.Tables[0];
            //    listBox1.Items.Clear();
            //    listBox2.Items.Clear();
            //    for (int i = 0; i < ds.Tables[0].Columns.Count; i++)
            //    {
            //        listBox1.Items.Add(ds.Tables[0].Columns[i].ColumnName);
            //    }
            //    SqlDataAdapter da2 = new SqlDataAdapter("select * from customermaster", cn2);
            //    DataSet ds2 = new DataSet();
            //    da2.Fill(ds2);
            //    for (int i = 0; i < ds2.Tables[0].Columns.Count - 4; i++)
            //    {
            //        listBox2.Items.Add(ds2.Tables[0].Columns[i].ColumnName);
            //    }
            //    listBox1.Items.Add("Unspecified");
            //    listBox2.Items.Add("Unspecified");
            //    fieldcount = listBox1.Items.Count > listBox2.Items.Count ? listBox1.Items.Count : listBox2.Items.Count;

            //    lblField.Text = ds.Tables[0].Columns.Count.ToString();
            //    label3.Text = (ds2.Tables[0].Columns.Count - 4).ToString();
            //    lblRecord.Text = "No. of Records: " + ds.Tables[0].Rows.Count;
            //    btnShowData.Enabled = false;
            //    btnRemove.Enabled = true;
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Couldn't access data due to this error :- " + ex.Message);
            //}
        }
        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                if (DialogResult.OK == MessageBox.Show("Do you want to remove " + dataGridView1.SelectedRows[0].Cells[0].Value, "Do you want to Remove ?", MessageBoxButtons.OKCancel, MessageBoxIcon.Question))
                {
                    try
                    {
                        DataRow dr = dt.Rows[dataGridView1.SelectedRows[0].Index];
                        if (dr[0].ToString() != "Unspecified")
                            listBox1.Items.Insert(0, dr[0].ToString());
                        if (dr[1].ToString() != "Unspecified")
                            listBox2.Items.Insert(0, dr[1].ToString());
                        dt.Rows.Remove(dr);
                        dataGridView1.DataSource = dt;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Couldn't access data due to this error :- " + ex.Message);
                    }
                }
            }
        }

        private void btnUpload_Click_1(object sender, EventArgs e)
        {
            if (listBox1.Items.Count != 1 && listBox2.Items.Count != 1)
            {
                MessageBox.Show("Please Match all the fields");
            }
            else
            {
                int duplicatecount = 0;
                DataTable duplicaterecord = new DataTable();
                duplicaterecord.Columns.Add("Duplicate");
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    try
                    {
                        string qry1 = "insert into customermaster (";
                        string qry2 = "values (";
                        string qry3 = "";
                        for (int j = 0; j < dt.Rows.Count; j++)
                        {
                            if (dt.Rows[j][1].ToString() != "Unspecified")
                            {
                                qry1 += dt.Rows[j][1].ToString().Replace("'", "''") + ",";
                                if (dt.Rows[j][0].ToString() != "Unspecified")
                                    qry2 += "'" + ds.Tables[0].Rows[i][dt.Rows[j][0].ToString()].ToString().Replace("'", "''") + "',";
                                else
                                    qry2 += "null,";
                            }
                            else
                            {
                                qry3 += dt.Rows[j][0].ToString().Replace("'", "''") + ":" + ds.Tables[0].Rows[i][dt.Rows[j][0].ToString()].ToString().Replace("'", "''") + "~";
                            }
                        }
                        qry1 += "extra_field1) ";
                        SqlCommand cmd = new SqlCommand(qry1 + " " + qry2 + "'" + qry3 + "')", cn2);
                        cn2.Open();
                        cmd.ExecuteNonQuery();
                        qry1 = "";
                        qry2 = "";
                        qry3 = "";

                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 2627)
                        {
                            DataRow dr = duplicaterecord.NewRow();
                            dr[0] = dataGridView2.Rows[i].Cells[0].Value.ToString();
                            duplicaterecord.Rows.Add(dr);
                            duplicatecount++;
                        }
                        else
                        {
                            MessageBox.Show(ex.Message);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                    finally
                    {
                        cn2.Close();
                    }
                }
                MessageBox.Show("Data Uploaded Successfully");
                MessageBox.Show((dataGridView2.Rows.Count - duplicatecount) + " Records Inserted");
                if (duplicatecount > 0)
                {
                    MessageBox.Show(duplicatecount + " Duplicate Records exists which were not added");
                    dataGridView2.DataSource = duplicaterecord;
                }
            }
        }

        private void uploadingfarahordersheet_Load(object sender, EventArgs e)
        {

        }
    }
}
