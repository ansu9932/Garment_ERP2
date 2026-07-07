using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT
{

    public partial class hrdemo : Form
    {
        List<string> pdfFiles = new List<string>();
        public hrdemo()
        {
            InitializeComponent();
        }

        private void btnbrowser_applicant_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.CheckFileExists = true;
            openFileDialog.AddExtension = true;
            openFileDialog.Multiselect = true;
            openFileDialog.Filter = "PDF files (*.pdf)|*.pdf";

            if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                foreach (string fileName in openFileDialog.FileNames)
                {
                    pdfFiles.Add(fileName);
                    txtpath_applicant.Text = fileName.ToUpper();
                   
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            byte[] fileData = File.ReadAllBytes(txtpath_applicant.Text.Trim());

            string filename1 = Path.GetFileName(txtpath_applicant.Text.Trim());               // getting the file name of uploaded file
            string ext = Path.GetExtension(filename1);                      // getting the file extension of uploaded file

            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            HR_BO_ADD_EMPLOYEE obj = new HR_BO_ADD_EMPLOYEE();
            obj.Empid = 939;
            obj.EmployeeImage = fileData;
            obj.Regid = Common.UserID;
            obj.Datetime = DateTime.Now;
            obj.IsActive = true;
            obj.Fcyid = Common.factoryid;
            obj.Filename = filename1;
            obj.Extention = ext;
            obj.VacationID = 30;
            obj.TempEmpID = 0;
            try
            {
                bal.Insert_Docuemntonvacation("Insert_Docuemntonvacation", obj);
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void hrdemo_Load(object sender, EventArgs e)
        {

        }
    }
}
