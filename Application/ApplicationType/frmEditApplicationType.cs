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
    public partial class frmEditApplicationType : Form
    {
        private int _ApplicationID;
        private clsApplicationType _ApplicationType;
        public frmEditApplicationType(int applicationID)
        {
            InitializeComponent();
            _ApplicationID = applicationID;
        }

        private void frmEditApplicationType_Load(object sender, EventArgs e)
        {
            lblID.Text = _ApplicationID.ToString();

            _ApplicationType = clsApplicationType.Find(_ApplicationID);

            if(_ApplicationType != null )
            {
                txtTitle.Text = _ApplicationType.Title;
                txtFees.Text = _ApplicationType.Fees.ToString();
            }

        }

        private void txtTitle_Validating(object sender, CancelEventArgs e)
        {
           if(string.IsNullOrEmpty(txtTitle.Text.Trim()))
           {
                e.Cancel = true;
                errorProvider1.SetError(txtTitle, "Title cannot be empty!");

           }
           else
           {
                errorProvider1.SetError(txtTitle, null);
           }
        }

        private void txtFees_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtFees.Text.Trim()))
            {
                e.Cancel= true;
                errorProvider1.SetError(txtFees, "Fees cannot be empty!");
            }else
            {
                errorProvider1.SetError(txtFees, null);
            }
            if(!clsValidatoin.IsNumber(txtFees.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFees, "Invalid Number");
            }
            else
            {
                errorProvider1.SetError(txtFees, null);
            }

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid!, put the mouse over the red icon(s) to see the Error", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _ApplicationType.Title = txtTitle.Text;
            _ApplicationType.Fees = Convert.ToSingle(txtFees.Text.Trim());

            if( _ApplicationType.Save())
            
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
