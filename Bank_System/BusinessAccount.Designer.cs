
namespace Bank_System
{
    partial class BusinessAccount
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
            this.label10 = new System.Windows.Forms.Label();
            this.cus_idintity = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.dgv_bus_acc = new System.Windows.Forms.DataGridView();
            this.button5 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.cust_date = new System.Windows.Forms.DateTimePicker();
            this.label20 = new System.Windows.Forms.Label();
            this.cust_address = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cus_phone = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cus_name = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cust_ID = new System.Windows.Forms.TextBox();
            this.company_name = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.acc_no = new System.Windows.Forms.TextBox();
            this.income = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.balance = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_bus_acc)).BeginInit();
            this.SuspendLayout();
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Constantia", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label10.Location = new System.Drawing.Point(112, 30);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(214, 29);
            this.label10.TabIndex = 147;
            this.label10.Text = "Business Acoount";
            // 
            // cus_idintity
            // 
            this.cus_idintity.Location = new System.Drawing.Point(150, 292);
            this.cus_idintity.Name = "cus_idintity";
            this.cus_idintity.Size = new System.Drawing.Size(100, 20);
            this.cus_idintity.TabIndex = 145;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label9.Location = new System.Drawing.Point(37, 295);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(71, 14);
            this.label9.TabIndex = 146;
            this.label9.Text = "Identity no";
            // 
            // dgv_bus_acc
            // 
            this.dgv_bus_acc.AllowUserToAddRows = false;
            this.dgv_bus_acc.AllowUserToDeleteRows = false;
            this.dgv_bus_acc.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dgv_bus_acc.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_bus_acc.Location = new System.Drawing.Point(557, 12);
            this.dgv_bus_acc.Name = "dgv_bus_acc";
            this.dgv_bus_acc.ReadOnly = true;
            this.dgv_bus_acc.Size = new System.Drawing.Size(430, 517);
            this.dgv_bus_acc.TabIndex = 144;
            this.dgv_bus_acc.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_bus_acc_CellContentClick);
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button5.Location = new System.Drawing.Point(298, 449);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(75, 29);
            this.button5.TabIndex = 141;
            this.button5.Text = "Clear";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button4.Location = new System.Drawing.Point(394, 449);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(75, 29);
            this.button4.TabIndex = 140;
            this.button4.Text = "Back";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button3.Location = new System.Drawing.Point(208, 449);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 29);
            this.button3.TabIndex = 139;
            this.button3.Text = "Delete";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button2.Location = new System.Drawing.Point(115, 449);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 29);
            this.button2.TabIndex = 138;
            this.button2.Text = "Update";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button1.Location = new System.Drawing.Point(25, 449);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 29);
            this.button1.TabIndex = 137;
            this.button1.Text = "Add";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // cust_date
            // 
            this.cust_date.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cust_date.Location = new System.Drawing.Point(149, 395);
            this.cust_date.Name = "cust_date";
            this.cust_date.Size = new System.Drawing.Size(200, 22);
            this.cust_date.TabIndex = 131;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label20.Location = new System.Drawing.Point(38, 395);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(33, 14);
            this.label20.TabIndex = 132;
            this.label20.Text = "Date";
            // 
            // cust_address
            // 
            this.cust_address.Location = new System.Drawing.Point(150, 257);
            this.cust_address.Name = "cust_address";
            this.cust_address.Size = new System.Drawing.Size(100, 20);
            this.cust_address.TabIndex = 126;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label5.Location = new System.Drawing.Point(36, 257);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(108, 14);
            this.label5.TabIndex = 128;
            this.label5.Text = "Customer Address";
            // 
            // cus_phone
            // 
            this.cus_phone.Location = new System.Drawing.Point(150, 225);
            this.cus_phone.Name = "cus_phone";
            this.cus_phone.Size = new System.Drawing.Size(100, 20);
            this.cus_phone.TabIndex = 125;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label3.Location = new System.Drawing.Point(36, 230);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(102, 14);
            this.label3.TabIndex = 127;
            this.label3.Text = "Customer Phone";
            // 
            // cus_name
            // 
            this.cus_name.Location = new System.Drawing.Point(152, 120);
            this.cus_name.Name = "cus_name";
            this.cus_name.Size = new System.Drawing.Size(100, 20);
            this.cus_name.TabIndex = 121;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(38, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 14);
            this.label2.TabIndex = 124;
            this.label2.Text = "Customer ID";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(38, 122);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 14);
            this.label1.TabIndex = 122;
            this.label1.Text = "Customer name";
            // 
            // cust_ID
            // 
            this.cust_ID.Location = new System.Drawing.Point(152, 88);
            this.cust_ID.Name = "cust_ID";
            this.cust_ID.ReadOnly = true;
            this.cust_ID.Size = new System.Drawing.Size(100, 20);
            this.cust_ID.TabIndex = 123;
            // 
            // company_name
            // 
            this.company_name.Location = new System.Drawing.Point(151, 147);
            this.company_name.Name = "company_name";
            this.company_name.Size = new System.Drawing.Size(100, 20);
            this.company_name.TabIndex = 150;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label7.Location = new System.Drawing.Point(37, 149);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(95, 14);
            this.label7.TabIndex = 151;
            this.label7.Text = "Company Name";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label4.Location = new System.Drawing.Point(36, 186);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(104, 14);
            this.label4.TabIndex = 153;
            this.label4.Text = "Account Number";
            // 
            // acc_no
            // 
            this.acc_no.Location = new System.Drawing.Point(150, 184);
            this.acc_no.Name = "acc_no";
            this.acc_no.ReadOnly = true;
            this.acc_no.Size = new System.Drawing.Size(100, 20);
            this.acc_no.TabIndex = 152;
            // 
            // income
            // 
            this.income.Location = new System.Drawing.Point(149, 355);
            this.income.Name = "income";
            this.income.Size = new System.Drawing.Size(100, 20);
            this.income.TabIndex = 154;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label6.Location = new System.Drawing.Point(36, 358);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(50, 14);
            this.label6.TabIndex = 155;
            this.label6.Text = "Income";
            // 
            // balance
            // 
            this.balance.Location = new System.Drawing.Point(149, 323);
            this.balance.Name = "balance";
            this.balance.Size = new System.Drawing.Size(100, 20);
            this.balance.TabIndex = 156;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label8.Location = new System.Drawing.Point(36, 326);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(51, 14);
            this.label8.TabIndex = 157;
            this.label8.Text = "Balance";
            // 
            // BusinessAccount
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(999, 541);
            this.Controls.Add(this.balance);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.income);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.acc_no);
            this.Controls.Add(this.company_name);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.cus_idintity);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.dgv_bus_acc);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cust_date);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.cust_address);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cus_phone);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cus_name);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cust_ID);
            this.Name = "BusinessAccount";
            this.Text = "BusinessAccount";
            this.Load += new System.EventHandler(this.BusinessAccount_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_bus_acc)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox cus_idintity;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DataGridView dgv_bus_acc;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DateTimePicker cust_date;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox cust_address;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox cus_phone;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox cus_name;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox cust_ID;
        private System.Windows.Forms.TextBox company_name;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox acc_no;
        private System.Windows.Forms.TextBox income;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox balance;
        private System.Windows.Forms.Label label8;
    }
}