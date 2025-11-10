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

namespace License_Management_Project
{
    public partial class frmListApplicationTypes : Form
    {
      private  DataTable _dt;
        public frmListApplicationTypes()
        {
            InitializeComponent();
        }

        private void frmListApplicationTypes_Load(object sender, EventArgs e)
        {
            _dt = clsApplicationType.GetAllApplicationType();
            dgvApplicationType.DataSource = _dt;
            lblCount.Text = dgvApplicationType.Rows.Count.ToString();

            if(dgvApplicationType.Rows.Count >0)
            {
                dgvApplicationType.Columns[0].HeaderText = "ID";
                dgvApplicationType.Columns[0].Width = 70;

                dgvApplicationType.Columns[1].HeaderText = "Title";
                dgvApplicationType.Columns[1].Width = 250;

                dgvApplicationType.Columns[2].HeaderText = "Fees";
                dgvApplicationType.Columns[2].Width = 90;

            }


        }

        private void dgvApplicationType_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditApplicationType frm = new frmEditApplicationType((int)dgvApplicationType.CurrentRow.Cells[0].Value);
             frm.ShowDialog();
            frmListApplicationTypes_Load(null, null);
        }


    }
}
