using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Contacts_Business_Layer;



namespace ContactsProject_WinForm_PresentationLayer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private static void LoadContactsIntoDataGridView(DataGridView dgv)
        {
            dgv.DataSource = Contact.GetContactsList();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadContactsIntoDataGridView(DGVViewContacts);
        }

        private void BTNAddContact_Click(object sender, EventArgs e)
        {
            FRMAddEdit frm = new FRMAddEdit();
            frm.ShowDialog();

            LoadContactsIntoDataGridView(DGVViewContacts);
           
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(DGVViewContacts.RowCount == 0 || DGVViewContacts.SelectedRows.Count == 0)
            {
                MessageBox.Show("error");
                return;
            }

            int selectedID = (int)(DGVViewContacts.SelectedRows[0].Cells[0].Value);
            FRMAddEdit frm = new FRMAddEdit(selectedID);
            frm.ShowDialog();
            LoadContactsIntoDataGridView(DGVViewContacts);


        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (DGVViewContacts.RowCount == 0 || DGVViewContacts.SelectedRows.Count == 0)
            {
                MessageBox.Show("error");
                return;
            }

            int IDToDelete = (int)DGVViewContacts.SelectedRows[0].Cells[0].Value;
            if(MessageBox.Show("are you sure you want to delete contact of ID " +  IDToDelete +" ?","Confirm Deletion",MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                if (Contact.DeleteContact(IDToDelete))
                    MessageBox.Show("successfully deleted");
                else
                    MessageBox.Show("Error , couldnt delete");
            }
            else
            {
                MessageBox.Show("Deletion Cancelled");
            }

            LoadContactsIntoDataGridView(DGVViewContacts);
        }
    }
}
