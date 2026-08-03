
namespace Bank_System
{
    partial class loan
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
            this.label6 = new System.Windows.Forms.Label();
            this.cu_add = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.dgv_loan = new System.Windows.Forms.DataGridView();
            this.button5 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.cu_date = new System.Windows.Forms.DateTimePicker();
            this.label20 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cu_ids = new System.Windows.Forms.TextBox();
            this.zo_name = new System.Windows.Forms.TextBox();
            this.cu_name = new System.Windows.Forms.TextBox();
            this.cu_amount = new System.Windows.Forms.TextBox();
            this.cu_phone = new System.Windows.Forms.TextBox();
            this.cu_inc = new System.Windows.Forms.TextBox();
            this.cu_ide = new System.Windows.Forms.TextBox();
            this.ac_no = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.cu_advance = new System.Windows.Forms.TextBox();
            this.cu_interest = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.cu_years = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.amount = new System.Windows.Forms.Label();
            this.monthly = new System.Windows.Forms.Label();
            this.yearly = new System.Windows.Forms.Label();
            this.precent = new System.Windows.Forms.Label();
            this.inter = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.loa = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_loan)).BeginInit();
            this.SuspendLayout();
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label6.Location = new System.Drawing.Point(27, 342);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(50, 14);
            this.label6.TabIndex = 182;
            this.label6.Text = "Income";
            // 
            // cu_add
            // 
            this.cu_add.Location = new System.Drawing.Point(143, 267);
            this.cu_add.Name = "cu_add";
            this.cu_add.ReadOnly = true;
            this.cu_add.Size = new System.Drawing.Size(100, 20);
            this.cu_add.TabIndex = 179;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label7.Location = new System.Drawing.Point(27, 200);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(95, 14);
            this.label7.TabIndex = 178;
            this.label7.Text = "Company Name";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Constantia", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label10.Location = new System.Drawing.Point(189, 12);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(180, 29);
            this.label10.TabIndex = 176;
            this.label10.Text = "Business loans";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label9.Location = new System.Drawing.Point(26, 305);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(71, 14);
            this.label9.TabIndex = 175;
            this.label9.Text = "Identity no";
            // 
            // dgv_loan
            // 
            this.dgv_loan.AllowUserToAddRows = false;
            this.dgv_loan.AllowUserToDeleteRows = false;
            this.dgv_loan.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dgv_loan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_loan.Location = new System.Drawing.Point(609, 12);
            this.dgv_loan.Name = "dgv_loan";
            this.dgv_loan.ReadOnly = true;
            this.dgv_loan.Size = new System.Drawing.Size(640, 495);
            this.dgv_loan.TabIndex = 173;
            this.dgv_loan.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_loan_CellContentClick);
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button5.Location = new System.Drawing.Point(223, 467);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(75, 29);
            this.button5.TabIndex = 172;
            this.button5.Text = "Clear";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button4.Location = new System.Drawing.Point(318, 467);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(75, 29);
            this.button4.TabIndex = 171;
            this.button4.Text = "Back";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button1.Location = new System.Drawing.Point(22, 467);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 29);
            this.button1.TabIndex = 168;
            this.button1.Text = "Add";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // cu_date
            // 
            this.cu_date.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cu_date.Location = new System.Drawing.Point(82, 372);
            this.cu_date.Name = "cu_date";
            this.cu_date.Size = new System.Drawing.Size(164, 22);
            this.cu_date.TabIndex = 166;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label20.Location = new System.Drawing.Point(27, 378);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(33, 14);
            this.label20.TabIndex = 167;
            this.label20.Text = "Date";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label5.Location = new System.Drawing.Point(25, 267);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(108, 14);
            this.label5.TabIndex = 165;
            this.label5.Text = "Customer Address";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label3.Location = new System.Drawing.Point(25, 240);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(102, 14);
            this.label3.TabIndex = 164;
            this.label3.Text = "Customer Phone";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(26, 132);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 14);
            this.label2.TabIndex = 161;
            this.label2.Text = "Customer ID";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(26, 170);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 14);
            this.label1.TabIndex = 159;
            this.label1.Text = "Customer name";
            // 
            // cu_ids
            // 
            this.cu_ids.Location = new System.Drawing.Point(142, 129);
            this.cu_ids.Name = "cu_ids";
            this.cu_ids.ReadOnly = true;
            this.cu_ids.Size = new System.Drawing.Size(100, 20);
            this.cu_ids.TabIndex = 160;
            // 
            // zo_name
            // 
            this.zo_name.Location = new System.Drawing.Point(142, 194);
            this.zo_name.Name = "zo_name";
            this.zo_name.Size = new System.Drawing.Size(100, 20);
            this.zo_name.TabIndex = 185;
            // 
            // cu_name
            // 
            this.cu_name.Location = new System.Drawing.Point(142, 164);
            this.cu_name.Name = "cu_name";
            this.cu_name.ReadOnly = true;
            this.cu_name.Size = new System.Drawing.Size(100, 20);
            this.cu_name.TabIndex = 186;
            // 
            // cu_amount
            // 
            this.cu_amount.Location = new System.Drawing.Point(430, 68);
            this.cu_amount.Name = "cu_amount";
            this.cu_amount.Size = new System.Drawing.Size(100, 20);
            this.cu_amount.TabIndex = 187;
            // 
            // cu_phone
            // 
            this.cu_phone.Location = new System.Drawing.Point(143, 237);
            this.cu_phone.Name = "cu_phone";
            this.cu_phone.ReadOnly = true;
            this.cu_phone.Size = new System.Drawing.Size(100, 20);
            this.cu_phone.TabIndex = 189;
            // 
            // cu_inc
            // 
            this.cu_inc.Location = new System.Drawing.Point(143, 336);
            this.cu_inc.Name = "cu_inc";
            this.cu_inc.ReadOnly = true;
            this.cu_inc.Size = new System.Drawing.Size(100, 20);
            this.cu_inc.TabIndex = 192;
            // 
            // cu_ide
            // 
            this.cu_ide.Location = new System.Drawing.Point(143, 302);
            this.cu_ide.Name = "cu_ide";
            this.cu_ide.ReadOnly = true;
            this.cu_ide.Size = new System.Drawing.Size(100, 20);
            this.cu_ide.TabIndex = 193;
            // 
            // ac_no
            // 
            this.ac_no.Location = new System.Drawing.Point(142, 98);
            this.ac_no.Name = "ac_no";
            this.ac_no.Size = new System.Drawing.Size(100, 20);
            this.ac_no.TabIndex = 195;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label4.Location = new System.Drawing.Point(25, 98);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(104, 14);
            this.label4.TabIndex = 194;
            this.label4.Text = "Account Number";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label8.Location = new System.Drawing.Point(315, 68);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(96, 14);
            this.label8.TabIndex = 196;
            this.label8.Text = "Amount of loan";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label11.Location = new System.Drawing.Point(315, 110);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(54, 14);
            this.label11.TabIndex = 197;
            this.label11.Text = "Advance";
            // 
            // cu_advance
            // 
            this.cu_advance.Location = new System.Drawing.Point(430, 108);
            this.cu_advance.Name = "cu_advance";
            this.cu_advance.Size = new System.Drawing.Size(100, 20);
            this.cu_advance.TabIndex = 198;
            // 
            // cu_interest
            // 
            this.cu_interest.AutoSize = true;
            this.cu_interest.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cu_interest.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.cu_interest.Location = new System.Drawing.Point(427, 156);
            this.cu_interest.Name = "cu_interest";
            this.cu_interest.Size = new System.Drawing.Size(31, 14);
            this.cu_interest.TabIndex = 199;
            this.cu_interest.Text = "10 %";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label13.Location = new System.Drawing.Point(315, 156);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(97, 14);
            this.label13.TabIndex = 200;
            this.label13.Text = "The Interest is : ";
            // 
            // cu_years
            // 
            this.cu_years.FormattingEnabled = true;
            this.cu_years.Items.AddRange(new object[] {
            "3 years",
            "5 years",
            "10 years"});
            this.cu_years.Location = new System.Drawing.Point(435, 187);
            this.cu_years.Name = "cu_years";
            this.cu_years.Size = new System.Drawing.Size(100, 21);
            this.cu_years.TabIndex = 201;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label12.Location = new System.Drawing.Point(318, 190);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(83, 14);
            this.label12.TabIndex = 202;
            this.label12.Text = "Years to repay";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label14.Location = new System.Drawing.Point(276, 265);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(261, 14);
            this.label14.TabIndex = 203;
            this.label14.Text = "The entire amount required with interest is : ";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label15.Location = new System.Drawing.Point(276, 300);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(197, 14);
            this.label15.TabIndex = 204;
            this.label15.Text = "The amount required monthly is :";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label16.Location = new System.Drawing.Point(276, 403);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(99, 14);
            this.label16.TabIndex = 205;
            this.label16.Text = "The interest is :  ";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label17.Location = new System.Drawing.Point(276, 365);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(174, 14);
            this.label17.TabIndex = 206;
            this.label17.Text = "The advance in percentage is :";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label18.Location = new System.Drawing.Point(276, 333);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(181, 14);
            this.label18.TabIndex = 207;
            this.label18.Text = "The amount required yearly is :";
            // 
            // amount
            // 
            this.amount.AutoSize = true;
            this.amount.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.amount.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.amount.Location = new System.Drawing.Point(543, 267);
            this.amount.Name = "amount";
            this.amount.Size = new System.Drawing.Size(54, 14);
            this.amount.TabIndex = 208;
            this.amount.Text = "Advance";
            // 
            // monthly
            // 
            this.monthly.AutoSize = true;
            this.monthly.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.monthly.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.monthly.Location = new System.Drawing.Point(499, 300);
            this.monthly.Name = "monthly";
            this.monthly.Size = new System.Drawing.Size(54, 14);
            this.monthly.TabIndex = 209;
            this.monthly.Text = "Advance";
            // 
            // yearly
            // 
            this.yearly.AutoSize = true;
            this.yearly.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.yearly.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.yearly.Location = new System.Drawing.Point(499, 333);
            this.yearly.Name = "yearly";
            this.yearly.Size = new System.Drawing.Size(54, 14);
            this.yearly.TabIndex = 210;
            this.yearly.Text = "Advance";
            // 
            // precent
            // 
            this.precent.AutoSize = true;
            this.precent.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.precent.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.precent.Location = new System.Drawing.Point(499, 365);
            this.precent.Name = "precent";
            this.precent.Size = new System.Drawing.Size(54, 14);
            this.precent.TabIndex = 211;
            this.precent.Text = "Advance";
            // 
            // inter
            // 
            this.inter.AutoSize = true;
            this.inter.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.inter.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.inter.Location = new System.Drawing.Point(430, 403);
            this.inter.Name = "inter";
            this.inter.Size = new System.Drawing.Size(54, 14);
            this.inter.TabIndex = 212;
            this.inter.Text = "Advance";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Constantia", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label19.Location = new System.Drawing.Point(27, 65);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(52, 14);
            this.label19.TabIndex = 214;
            this.label19.Text = "Loan ID";
            // 
            // loa
            // 
            this.loa.Location = new System.Drawing.Point(143, 62);
            this.loa.Name = "loa";
            this.loa.ReadOnly = true;
            this.loa.Size = new System.Drawing.Size(100, 20);
            this.loa.TabIndex = 213;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.button2.Location = new System.Drawing.Point(115, 467);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 29);
            this.button2.TabIndex = 215;
            this.button2.Text = "Delete";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // loan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1261, 533);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.loa);
            this.Controls.Add(this.inter);
            this.Controls.Add(this.precent);
            this.Controls.Add(this.yearly);
            this.Controls.Add(this.monthly);
            this.Controls.Add(this.amount);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.cu_years);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.cu_interest);
            this.Controls.Add(this.cu_advance);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.ac_no);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cu_ide);
            this.Controls.Add(this.cu_inc);
            this.Controls.Add(this.cu_phone);
            this.Controls.Add(this.cu_amount);
            this.Controls.Add(this.cu_name);
            this.Controls.Add(this.zo_name);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cu_add);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.dgv_loan);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.cu_date);
            this.Controls.Add(this.label20);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cu_ids);
            this.Name = "loan";
            this.Text = "loan";
            this.Load += new System.EventHandler(this.loan_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_loan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox cu_add;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DataGridView dgv_loan;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DateTimePicker cu_date;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox cu_ids;
        //private System.Windows.Forms.TextBox zo_name;
        private System.Windows.Forms.TextBox cu_name;
        private System.Windows.Forms.TextBox cu_amount;
        private System.Windows.Forms.TextBox cu_phone;
        private System.Windows.Forms.TextBox cu_inc;
        private System.Windows.Forms.TextBox cu_ide;
        private System.Windows.Forms.TextBox ac_no;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox cu_advance;
        private System.Windows.Forms.Label cu_interest;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cu_years;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label amount;
        private System.Windows.Forms.Label monthly;
        private System.Windows.Forms.Label yearly;
        private System.Windows.Forms.Label precent;
        private System.Windows.Forms.Label inter;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox loa;
        private System.Windows.Forms.TextBox zo_name;
        private System.Windows.Forms.Button button2;
    }
}