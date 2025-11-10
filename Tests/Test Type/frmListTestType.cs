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
    public partial class frmListTestType : Form
    {
         private DataTable _dtAllTestType;
        public frmListTestType()
        {
            InitializeComponent();
        }

        private void frmListTestType_Load(object sender, EventArgs e)
        {
            _dtAllTestType = clsTestType.GetAllTestType();
            dataGridView1.DataSource = _dtAllTestType;
            lblCount.Text = dataGridView1.Rows.Count.ToString();
            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns[0].HeaderText = "ID";
                dataGridView1.Columns[0].Width = 50;

                dataGridView1.Columns[1].HeaderText = "Title";
                dataGridView1.Columns[1].Width = 130;

                dataGridView1.Columns[2].HeaderText = "Description";
                dataGridView1.Columns[2].Width = 430;

                dataGridView1.Columns[3].HeaderText = "Fees";
                dataGridView1.Columns[3].Width = 100;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            frmEditTestType frm = new frmEditTestType((clsTestType.enTestType)dataGridView1.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            frmListTestType_Load(null, null);
        }
    }
}
