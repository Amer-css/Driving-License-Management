using DVLDBuisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using License_Management_Project;

namespace License_Management_Project
{
    public partial class ctrlDriverLicenses : UserControl
    {
        private clsDriver _Driver;
        private int _DriverID;

        DataTable _dtLocalDriverLicensesHistory;
        DataTable _dtInternationalDriverLicensesHistory;


        private void _LoadLocalLicenseInfo()
        {
            _dtLocalDriverLicensesHistory = clsDriver.GetLicenses(_DriverID);

            dataGridView1.DataSource = _dtLocalDriverLicensesHistory;
            lblRecords.Text = dataGridView1.Rows.Count.ToString();

            if(dataGridView1.Rows.Count >0)
            {
                dataGridView1.Columns[0].HeaderText = "Lic.ID";
                dataGridView1.Columns[0].Width = 100;

                dataGridView1.Columns[1].HeaderText = "App.ID";
                dataGridView1.Columns[1].Width = 100;

                dataGridView1.Columns[2].HeaderText = "Class Name";
                dataGridView1.Columns[2].Width = 280;

                dataGridView1.Columns[3].HeaderText = "Issue Date";
                dataGridView1.Columns[3].Width = 170;

                dataGridView1.Columns[4].HeaderText = "Expiration Data";
                dataGridView1.Columns[4].Width = 170;

                dataGridView1.Columns[5].HeaderText = "Is Active";
                dataGridView1.Columns[5].Width = 100;


            }


        }

        public void LoadInfo(int DriverID)
        {
            _DriverID = DriverID;

            _Driver = clsDriver.FindByDriverID(_DriverID);

            if(_Driver == null)
            {
                MessageBox.Show("There is no driver with id = " + _DriverID + MessageBoxButtons.OK);
                return;
            }

            _LoadLocalLicenseInfo();
            _LoadInternationalLicenseInfo();


        }
        private void _LoadInternationalLicenseInfo()
        {

        }

        public void Clear()
        {
           _dtInternationalDriverLicensesHistory.Clear();
           _dtLocalDriverLicensesHistory.Clear();
        }
        public void LoadInfoByPersonID(int PersonID)
        {
            _Driver = clsDriver.FindByPersonID(PersonID);

            if(_Driver == null)
            {
                MessageBox.Show("There is no Driver linked with person id =" + PersonID + MessageBoxButtons.OK);
                return;
            }

            _DriverID = _Driver.DriverID;

            _LoadLocalLicenseInfo();
            _LoadInternationalLicenseInfo();

        }

        public ctrlDriverLicenses()
        {
            InitializeComponent();
        }

        private void showLocenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
          
        }

        private void showLocenseInfoToolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void cmsLocalLicenseHistory_Opening(object sender, CancelEventArgs e)
        {

        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dataGridView1.CurrentRow.Cells[0].Value;
            frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
            frm.ShowDialog();
        }
    }

}
