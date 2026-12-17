namespace ContactsProject_WinForm_PresentationLayer
{
    partial class FRMAddEdit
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
            this.components = new System.ComponentModel.Container();
            this.txtContactID = new System.Windows.Forms.TextBox();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.PBImage = new System.Windows.Forms.PictureBox();
            this.LLAddImage = new System.Windows.Forms.LinkLabel();
            this.LLRemoveImage = new System.Windows.Forms.LinkLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.BTNSave = new System.Windows.Forms.Button();
            this.cbCountry = new System.Windows.Forms.ComboBox();
            this.DTPDateOfBirth = new System.Windows.Forms.DateTimePicker();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.PBImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtContactID
            // 
            this.txtContactID.Font = new System.Drawing.Font("Tahoma", 18F);
            this.txtContactID.Location = new System.Drawing.Point(193, 27);
            this.txtContactID.Name = "txtContactID";
            this.txtContactID.ReadOnly = true;
            this.txtContactID.Size = new System.Drawing.Size(222, 36);
            this.txtContactID.TabIndex = 0;
            // 
            // txtFirstName
            // 
            this.txtFirstName.Font = new System.Drawing.Font("Tahoma", 18F);
            this.txtFirstName.Location = new System.Drawing.Point(193, 84);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(222, 36);
            this.txtFirstName.TabIndex = 1;
            // 
            // txtLastName
            // 
            this.txtLastName.Font = new System.Drawing.Font("Tahoma", 18F);
            this.txtLastName.Location = new System.Drawing.Point(193, 141);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(222, 36);
            this.txtLastName.TabIndex = 2;
            // 
            // txtPhone
            // 
            this.txtPhone.Font = new System.Drawing.Font("Tahoma", 18F);
            this.txtPhone.Location = new System.Drawing.Point(193, 198);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(222, 36);
            this.txtPhone.TabIndex = 3;
            this.txtPhone.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPhone_KeyPress);
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Tahoma", 18F);
            this.txtEmail.Location = new System.Drawing.Point(193, 255);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(222, 36);
            this.txtEmail.TabIndex = 4;
            // 
            // txtAddress
            // 
            this.txtAddress.Font = new System.Drawing.Font("Tahoma", 18F);
            this.txtAddress.Location = new System.Drawing.Point(193, 312);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(222, 36);
            this.txtAddress.TabIndex = 5;
            // 
            // PBImage
            // 
            this.PBImage.Location = new System.Drawing.Point(561, 27);
            this.PBImage.Name = "PBImage";
            this.PBImage.Size = new System.Drawing.Size(217, 193);
            this.PBImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PBImage.TabIndex = 8;
            this.PBImage.TabStop = false;
            this.PBImage.BackgroundImageChanged += new System.EventHandler(this.PBImage_BackgroundImageChanged);
            // 
            // LLAddImage
            // 
            this.LLAddImage.AutoSize = true;
            this.LLAddImage.Font = new System.Drawing.Font("Tahoma", 18F);
            this.LLAddImage.Location = new System.Drawing.Point(514, 238);
            this.LLAddImage.Name = "LLAddImage";
            this.LLAddImage.Size = new System.Drawing.Size(129, 29);
            this.LLAddImage.TabIndex = 9;
            this.LLAddImage.TabStop = true;
            this.LLAddImage.Text = "Add Image";
            this.LLAddImage.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LLAddImage_LinkClicked);
            // 
            // LLRemoveImage
            // 
            this.LLRemoveImage.AutoSize = true;
            this.LLRemoveImage.Font = new System.Drawing.Font("Tahoma", 18F);
            this.LLRemoveImage.Location = new System.Drawing.Point(649, 238);
            this.LLRemoveImage.Name = "LLRemoveImage";
            this.LLRemoveImage.Size = new System.Drawing.Size(175, 29);
            this.LLRemoveImage.TabIndex = 10;
            this.LLRemoveImage.TabStop = true;
            this.LLRemoveImage.Text = "Remove Image";
            this.LLRemoveImage.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LLRemoveImage_LinkClicked);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 18F);
            this.label1.Location = new System.Drawing.Point(28, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 29);
            this.label1.TabIndex = 11;
            this.label1.Text = "Contact ID";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 18F);
            this.label2.Location = new System.Drawing.Point(28, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(121, 29);
            this.label2.TabIndex = 12;
            this.label2.Text = "first name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 18F);
            this.label3.Location = new System.Drawing.Point(28, 148);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(132, 29);
            this.label3.TabIndex = 13;
            this.label3.Text = "Last name ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 18F);
            this.label4.Location = new System.Drawing.Point(28, 205);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 29);
            this.label4.TabIndex = 14;
            this.label4.Text = "Phone";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 18F);
            this.label5.Location = new System.Drawing.Point(28, 262);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(69, 29);
            this.label5.TabIndex = 15;
            this.label5.Text = "Email";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 18F);
            this.label6.Location = new System.Drawing.Point(28, 319);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(97, 29);
            this.label6.TabIndex = 16;
            this.label6.Text = "Address";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 18F);
            this.label7.Location = new System.Drawing.Point(28, 376);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(153, 29);
            this.label7.TabIndex = 17;
            this.label7.Text = "Date Of Birth";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Tahoma", 18F);
            this.label8.Location = new System.Drawing.Point(28, 433);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(95, 29);
            this.label8.TabIndex = 18;
            this.label8.Text = "Country";
            // 
            // BTNSave
            // 
            this.BTNSave.Font = new System.Drawing.Font("Tahoma", 18F);
            this.BTNSave.Location = new System.Drawing.Point(599, 417);
            this.BTNSave.Name = "BTNSave";
            this.BTNSave.Size = new System.Drawing.Size(124, 59);
            this.BTNSave.TabIndex = 19;
            this.BTNSave.Text = "Save";
            this.BTNSave.UseVisualStyleBackColor = true;
            this.BTNSave.Click += new System.EventHandler(this.BTNSave_Click);
            // 
            // cbCountry
            // 
            this.cbCountry.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCountry.Font = new System.Drawing.Font("Tahoma", 18F);
            this.cbCountry.FormattingEnabled = true;
            this.cbCountry.Location = new System.Drawing.Point(193, 425);
            this.cbCountry.Name = "cbCountry";
            this.cbCountry.Size = new System.Drawing.Size(222, 37);
            this.cbCountry.TabIndex = 20;
            // 
            // DTPDateOfBirth
            // 
            this.DTPDateOfBirth.CalendarFont = new System.Drawing.Font("Tahoma", 18F);
            this.DTPDateOfBirth.Font = new System.Drawing.Font("Tahoma", 18F);
            this.DTPDateOfBirth.Location = new System.Drawing.Point(193, 369);
            this.DTPDateOfBirth.Name = "DTPDateOfBirth";
            this.DTPDateOfBirth.Size = new System.Drawing.Size(222, 36);
            this.DTPDateOfBirth.TabIndex = 21;
            this.DTPDateOfBirth.Value = new System.DateTime(2026, 12, 15, 13, 29, 10, 0);
            // 
            // errorProvider1
            // 
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;
            // 
            // FRMAddEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(830, 518);
            this.Controls.Add(this.DTPDateOfBirth);
            this.Controls.Add(this.cbCountry);
            this.Controls.Add(this.BTNSave);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.LLRemoveImage);
            this.Controls.Add(this.LLAddImage);
            this.Controls.Add(this.PBImage);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.txtLastName);
            this.Controls.Add(this.txtFirstName);
            this.Controls.Add(this.txtContactID);
            this.Name = "FRMAddEdit";
            this.Text = "FRMAddEdit";
            this.Load += new System.EventHandler(this.FRMAddEdit_Load);
            ((System.ComponentModel.ISupportInitialize)(this.PBImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtContactID;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.PictureBox PBImage;
        private System.Windows.Forms.LinkLabel LLAddImage;
        private System.Windows.Forms.LinkLabel LLRemoveImage;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button BTNSave;
        private System.Windows.Forms.ComboBox cbCountry;
        private System.Windows.Forms.DateTimePicker DTPDateOfBirth;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}