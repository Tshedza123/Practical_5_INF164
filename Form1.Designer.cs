namespace u5156013_Practical_5_INF164
{
    partial class frmCellularExpress
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gxbCapture = new GroupBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnAdd = new Button();
            txtName = new TextBox();
            txtSurname = new TextBox();
            txtDeviceName = new TextBox();
            dtpContractDate = new DateTimePicker();
            numDuration = new NumericUpDown();
            gxbRecords = new GroupBox();
            btnUpdate = new Button();
            btnExtendContract = new Button();
            btnCancelContract = new Button();
            dgvContracts = new DataGridView();
            label6 = new Label();
            gxbCapture.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDuration).BeginInit();
            gxbRecords.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvContracts).BeginInit();
            SuspendLayout();
            // 
            // gxbCapture
            // 
            gxbCapture.Controls.Add(label5);
            gxbCapture.Controls.Add(label4);
            gxbCapture.Controls.Add(label3);
            gxbCapture.Controls.Add(label2);
            gxbCapture.Controls.Add(label1);
            gxbCapture.Controls.Add(btnAdd);
            gxbCapture.Controls.Add(txtName);
            gxbCapture.Controls.Add(txtSurname);
            gxbCapture.Controls.Add(txtDeviceName);
            gxbCapture.Controls.Add(dtpContractDate);
            gxbCapture.Controls.Add(numDuration);
            gxbCapture.Location = new Point(12, 85);
            gxbCapture.Name = "gxbCapture";
            gxbCapture.Size = new Size(386, 436);
            gxbCapture.TabIndex = 0;
            gxbCapture.TabStop = false;
            gxbCapture.Text = "Capture Contract Info ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(16, 326);
            label5.Name = "label5";
            label5.Size = new Size(130, 20);
            label5.TabIndex = 14;
            label5.Text = "Duration (Months)";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(16, 261);
            label4.Name = "label4";
            label4.Size = new Size(97, 20);
            label4.TabIndex = 13;
            label4.Text = "Capture Date";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 212);
            label3.Name = "label3";
            label3.Size = new Size(98, 20);
            label3.TabIndex = 12;
            label3.Text = "Device Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 150);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 11;
            label2.Text = "Surname";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 80);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 10;
            label1.Text = "Name";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(233, 391);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(237, 80);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 5;
            // 
            // txtSurname
            // 
            txtSurname.Location = new Point(237, 147);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(125, 27);
            txtSurname.TabIndex = 6;
            // 
            // txtDeviceName
            // 
            txtDeviceName.Location = new Point(237, 212);
            txtDeviceName.Name = "txtDeviceName";
            txtDeviceName.Size = new Size(125, 27);
            txtDeviceName.TabIndex = 7;
            // 
            // dtpContractDate
            // 
            dtpContractDate.Location = new Point(112, 261);
            dtpContractDate.Name = "dtpContractDate";
            dtpContractDate.Size = new Size(250, 27);
            dtpContractDate.TabIndex = 8;
            // 
            // numDuration
            // 
            numDuration.Location = new Point(212, 319);
            numDuration.Name = "numDuration";
            numDuration.Size = new Size(150, 27);
            numDuration.TabIndex = 9;
            // 
            // gxbRecords
            // 
            gxbRecords.Controls.Add(btnUpdate);
            gxbRecords.Controls.Add(btnExtendContract);
            gxbRecords.Controls.Add(btnCancelContract);
            gxbRecords.Controls.Add(dgvContracts);
            gxbRecords.Location = new Point(426, 85);
            gxbRecords.Name = "gxbRecords";
            gxbRecords.Size = new Size(730, 436);
            gxbRecords.TabIndex = 0;
            gxbRecords.TabStop = false;
            gxbRecords.Text = "All Contract Records";
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(24, 355);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 3;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnExtendContract
            // 
            btnExtendContract.Location = new Point(198, 355);
            btnExtendContract.Name = "btnExtendContract";
            btnExtendContract.Size = new Size(94, 29);
            btnExtendContract.TabIndex = 2;
            btnExtendContract.Text = "Extend Contract";
            btnExtendContract.UseVisualStyleBackColor = true;
            btnExtendContract.Click += btnExtendContract_Click;
            // 
            // btnCancelContract
            // 
            btnCancelContract.Location = new Point(372, 355);
            btnCancelContract.Name = "btnCancelContract";
            btnCancelContract.Size = new Size(94, 29);
            btnCancelContract.TabIndex = 1;
            btnCancelContract.Text = "Cancel Contract";
            btnCancelContract.UseVisualStyleBackColor = true;
            btnCancelContract.Click += btnCancelContract_Click;
            // 
            // dgvContracts
            // 
            dgvContracts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvContracts.Location = new Point(6, 47);
            dgvContracts.Name = "dgvContracts";
            dgvContracts.RowHeadersWidth = 51;
            dgvContracts.Size = new Size(709, 268);
            dgvContracts.TabIndex = 0;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(441, 35);
            label6.Name = "label6";
            label6.Size = new Size(219, 20);
            label6.TabIndex = 15;
            label6.Text = "Mobile Device Leasing Records:";
            // 
            // frmCellularExpress
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1168, 567);
            Controls.Add(label6);
            Controls.Add(gxbRecords);
            Controls.Add(gxbCapture);
            Name = "frmCellularExpress";
            Text = "CellularExpress";
            Load += frmCellularExpress_Load;
            gxbCapture.ResumeLayout(false);
            gxbCapture.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDuration).EndInit();
            gxbRecords.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvContracts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox gxbCapture;
        private GroupBox gxbRecords;
        private TextBox txtDeviceName;
        private TextBox txtSurname;
        private TextBox txtName;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnExtendContract;
        private Button btnCancelContract;
        private DataGridView dgvContracts;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private DateTimePicker dtpContractDate;
        private NumericUpDown numDuration;
        private Label label6;
    }
}
