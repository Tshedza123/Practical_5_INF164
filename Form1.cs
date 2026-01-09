using System.ComponentModel;
using static System.ComponentModel.Design.ObjectSelectorEditor;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace u5156013_Practical_5_INF164
{
    public partial class frmCellularExpress : Form
    {
        // Binding list to store contracts
        private BindingList<Contracts> contractsList = new BindingList<Contracts>();
        public frmCellularExpress()
        {
            InitializeComponent();
            SetupDataGridView();
        }
        // Add a property to accept the contract to update
        
        private void SetupDataGridView()
        {
            // Bind the DataGridView to our contracts list
            dgvContracts.DataSource = contractsList;

            // Set column headers
            dgvContracts.Columns["ClientName"].HeaderText = "Client Name";
            dgvContracts.Columns["ClientSurname"].HeaderText = "Client Surname";
            dgvContracts.Columns["DeviceName"].HeaderText = "Device Name";
            dgvContracts.Columns["ContractDate"].HeaderText = "Contract Date";
            dgvContracts.Columns["MonthsRemaining"].HeaderText = "Months Remaining";

            // Format the date column
            dgvContracts.Columns["ContractDate"].DefaultCellStyle.Format = "d";
        }

        private void frmCellularExpress_Load(object sender, EventArgs e)
        {
            // Add some sample data
            contractsList.Add(new Contracts("Chazz", "Princeton", "Samsung",
                                           new DateTime(2020, 10, 1), 12));
            contractsList.Add(new Contracts("Joe", "King", "Nokia",
                                           new DateTime(2021, 9, 26), 10));

            // Set default date to today
            dtpContractDate.Value = DateTime.Today;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                // Create new contract
                Contracts newContract = new Contracts(
                    txtName.Text,
                    txtSurname.Text,
                    txtDeviceName.Text,
                    dtpContractDate.Value,
                    (int)numDuration.Value // Explicitly cast decimal to int
                );

                // Add to list
                contractsList.Add(newContract);

                // Clear inputs
                ClearInputs();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Check if any row is selected (more robust checking)
            if (dgvContracts.CurrentRow != null && dgvContracts.CurrentRow.Index >= 0)
            {
                // Get the selected contract
                Contracts selectedContract = (Contracts)dgvContracts.CurrentRow.DataBoundItem;

                // Open update form with the selected contract
                frmUpdateDetails updateForm = new frmUpdateDetails(selectedContract);
                if (updateForm.ShowDialog() == DialogResult.OK)
                {
                    // Refresh the DataGridView to show updated values
                    dgvContracts.Refresh();

                    // Alternatively, you can reset the data source for a complete refresh
                    // dgvContracts.DataSource = null;
                    // dgvContracts.DataSource = contractsList;
                }
            }
            else
            {
                MessageBox.Show("Please select a contract to update.", "Selection Required",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
       

        private void btnExtendContract_Click(object sender, EventArgs e)
        {
            if (dgvContracts.SelectedRows.Count > 0)
            {
                // Get the selected contract
                Contracts selectedContract = (Contracts)dgvContracts.SelectedRows[0].DataBoundItem;

                // Extend the contract by 3 months
                selectedContract.ExtendContract();

                // Refresh the DataGridView
                dgvContracts.Refresh();

                MessageBox.Show("Contract extended by 3 months successfully.");
            }
            else
            {
                MessageBox.Show("Please select a contract to extend.");
            }
        }

        private void btnCancelContract_Click(object sender, EventArgs e)
        {
            if (dgvContracts.SelectedRows.Count > 0)
            {
                // Confirm deletion
                DialogResult result = MessageBox.Show("Are you sure you want to cancel this contract?",
                                                     "Confirm Cancel",
                                                     MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    // Remove the selected contract
                    Contracts selectedContract = (Contracts)dgvContracts.SelectedRows[0].DataBoundItem;
                    contractsList.Remove(selectedContract);

                    MessageBox.Show("Contract cancelled successfully.");
                }
            }
            else
            {
                MessageBox.Show("Please select a contract to cancel.");
            }
        }

        private bool ValidateInputs()
        {
            // Check if all required fields are filled
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtSurname.Text) ||
                string.IsNullOrWhiteSpace(txtDeviceName.Text) ||
                string.IsNullOrWhiteSpace(numDuration.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return false;
            }

            if (!int.TryParse(numDuration.Text, out int months) || months <= 0)
            {
                MessageBox.Show("Please enter a valid number of months.");
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            txtName.Text = "";
            txtSurname.Text = "";
            txtDeviceName.Text = "";
            numDuration.Text = "";
            dtpContractDate.Value = DateTime.Today;
        }
    }
}