using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace u5156013_Practical_5_INF164
{
    public partial class frmUpdateDetails : Form
    {
        private Contracts contractToUpdate;
        public frmUpdateDetails()
        {
            InitializeComponent();
           
        }
        public frmUpdateDetails(Contracts contract) : this() // Calls the default constructor first
        {
            contractToUpdate = contract;
            PopulateForm();
        }
        private void PopulateForm()
        {
            // Fill form with contract data
            txtName.Text = contractToUpdate.ClientName;
            txtSurname.Text = contractToUpdate.ClientSurname;
            txtDeviceName.Text = contractToUpdate.DeviceName;
            dtpContactDate.Value = contractToUpdate.ContractDate;
            numMonthsRemaning.Text = contractToUpdate.MonthsRemaining.ToString();

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                // Update contract properties
                contractToUpdate.ClientName = txtName.Text;
                contractToUpdate.ClientSurname = txtSurname.Text;
                contractToUpdate.DeviceName = txtDeviceName.Text;
                contractToUpdate.ContractDate = dtpContactDate.Value;
                contractToUpdate.MonthsRemaining = int.Parse(numMonthsRemaning.Text);

                // Close form with OK result
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private bool ValidateInputs()
        {
            // Check if all required fields are filled
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtSurname.Text) ||
                string.IsNullOrWhiteSpace(txtDeviceName.Text) ||
                string.IsNullOrWhiteSpace(numMonthsRemaning.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return false;
            }

            // Validate months is a positive number
            if (!int.TryParse(numMonthsRemaning.Text, out int months) || months <= 0)
            {
                MessageBox.Show("Please enter a valid number of months.");
                return false;
            }

            return true;
        }

    }    
}
