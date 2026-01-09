namespace u5156013_Practical_5_INF164
{
    partial class frmUpdateDetails
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gxbUpdate = new GroupBox();
            dtpContactDate = new DateTimePicker();
            numMonthsRemaning = new NumericUpDown();
            txtDeviceName = new TextBox();
            txtSurname = new TextBox();
            txtName = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnUpdate = new Button();
            gxbUpdate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMonthsRemaning).BeginInit();
            SuspendLayout();
            // 
            // gxbUpdate
            // 
            gxbUpdate.Controls.Add(btnUpdate);
            gxbUpdate.Controls.Add(dtpContactDate);
            gxbUpdate.Controls.Add(numMonthsRemaning);
            gxbUpdate.Controls.Add(txtDeviceName);
            gxbUpdate.Controls.Add(txtSurname);
            gxbUpdate.Controls.Add(txtName);
            gxbUpdate.Controls.Add(label5);
            gxbUpdate.Controls.Add(label4);
            gxbUpdate.Controls.Add(label3);
            gxbUpdate.Controls.Add(label2);
            gxbUpdate.Controls.Add(label1);
            gxbUpdate.Location = new Point(44, 38);
            gxbUpdate.Name = "gxbUpdate";
            gxbUpdate.Size = new Size(352, 369);
            gxbUpdate.TabIndex = 0;
            gxbUpdate.TabStop = false;
            gxbUpdate.Text = "Update Capture Client Info";
            // 
            // dtpContactDate
            // 
            dtpContactDate.Location = new Point(126, 210);
            dtpContactDate.Name = "dtpContactDate";
            dtpContactDate.Size = new Size(210, 27);
            dtpContactDate.TabIndex = 7;
            // 
            // numMonthsRemaning
            // 
            numMonthsRemaning.Location = new Point(186, 275);
            numMonthsRemaning.Name = "numMonthsRemaning";
            numMonthsRemaning.Size = new Size(150, 27);
            numMonthsRemaning.TabIndex = 1;
            // 
            // txtDeviceName
            // 
            txtDeviceName.Location = new Point(211, 136);
            txtDeviceName.Name = "txtDeviceName";
            txtDeviceName.Size = new Size(125, 27);
            txtDeviceName.TabIndex = 6;
            // 
            // txtSurname
            // 
            txtSurname.Location = new Point(211, 71);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(125, 27);
            txtSurname.TabIndex = 5;
            // 
            // txtName
            // 
            txtName.Location = new Point(211, 23);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(11, 275);
            label5.Name = "label5";
            label5.Size = new Size(129, 20);
            label5.TabIndex = 4;
            label5.Text = "Months remaining";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(11, 210);
            label4.Name = "label4";
            label4.Size = new Size(97, 20);
            label4.TabIndex = 3;
            label4.Text = "Capture Date";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(11, 139);
            label3.Name = "label3";
            label3.Size = new Size(98, 20);
            label3.TabIndex = 2;
            label3.Text = "Device Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(11, 78);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 1;
            label2.Text = "Surname";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(11, 23);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 0;
            label1.Text = "Name";
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(138, 308);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // frmUpdateDetails
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(gxbUpdate);
            Name = "frmUpdateDetails";
            Text = "frmUpdateDetails";
            gxbUpdate.ResumeLayout(false);
            gxbUpdate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMonthsRemaning).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gxbUpdate;
        private TextBox txtDeviceName;
        private TextBox txtSurname;
        private TextBox txtName;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private NumericUpDown numMonthsRemaning;
        private DateTimePicker dtpContactDate;
        private Button btnUpdate;
    }
}