namespace ContactsProject_WinForm_PresentationLayer
{
    partial class Form1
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
            this.DGVViewContacts = new System.Windows.Forms.DataGridView();
            this.BTNAddContact = new System.Windows.Forms.Button();
            this.CMSDataGridView = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.DGVViewContacts)).BeginInit();
            this.CMSDataGridView.SuspendLayout();
            this.SuspendLayout();
            // 
            // DGVViewContacts
            // 
            this.DGVViewContacts.AllowUserToAddRows = false;
            this.DGVViewContacts.AllowUserToDeleteRows = false;
            this.DGVViewContacts.AllowUserToOrderColumns = true;
            this.DGVViewContacts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DGVViewContacts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.DGVViewContacts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVViewContacts.ContextMenuStrip = this.CMSDataGridView;
            this.DGVViewContacts.Location = new System.Drawing.Point(12, 22);
            this.DGVViewContacts.MultiSelect = false;
            this.DGVViewContacts.Name = "DGVViewContacts";
            this.DGVViewContacts.ReadOnly = true;
            this.DGVViewContacts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DGVViewContacts.Size = new System.Drawing.Size(955, 463);
            this.DGVViewContacts.TabIndex = 0;
            // 
            // BTNAddContact
            // 
            this.BTNAddContact.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.BTNAddContact.Location = new System.Drawing.Point(1029, 421);
            this.BTNAddContact.Name = "BTNAddContact";
            this.BTNAddContact.Size = new System.Drawing.Size(149, 64);
            this.BTNAddContact.TabIndex = 1;
            this.BTNAddContact.Text = "Add Contact";
            this.BTNAddContact.UseVisualStyleBackColor = true;
            this.BTNAddContact.Click += new System.EventHandler(this.BTNAddContact_Click);
            // 
            // CMSDataGridView
            // 
            this.CMSDataGridView.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editToolStripMenuItem,
            this.deleteToolStripMenuItem});
            this.CMSDataGridView.Name = "CMSDataGridView";
            this.CMSDataGridView.Size = new System.Drawing.Size(108, 48);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.editToolStripMenuItem.Text = "Edit";
            this.editToolStripMenuItem.Click += new System.EventHandler(this.editToolStripMenuItem_Click);
            // 
            // deleteToolStripMenuItem
            // 
            this.deleteToolStripMenuItem.Name = "deleteToolStripMenuItem";
            this.deleteToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.deleteToolStripMenuItem.Text = "Delete";
            this.deleteToolStripMenuItem.Click += new System.EventHandler(this.deleteToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1204, 498);
            this.Controls.Add(this.BTNAddContact);
            this.Controls.Add(this.DGVViewContacts);
            this.Name = "Form1";
            this.Text = "Contacts";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGVViewContacts)).EndInit();
            this.CMSDataGridView.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView DGVViewContacts;
        private System.Windows.Forms.Button BTNAddContact;
        private System.Windows.Forms.ContextMenuStrip CMSDataGridView;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteToolStripMenuItem;
    }
}

