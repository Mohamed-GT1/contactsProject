using Contacts_Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ContactsProject_WinForm_PresentationLayer
{
    public partial class FRMAddEdit : Form
    {

        private Contact _contact;
        
        public FRMAddEdit(int contactID=-1)
        {
            InitializeComponent();

            

            if(contactID == -1)
            {
                _contact = new Contact();
            }
            else
            {
               //edit mode , fill the fields here , come later 
            }
            

        }

        private void BTNSave_Click(object sender, EventArgs e)
        {
        
            _contact.FirstName = txtFirstName.Text;
            _contact.LastName = txtLastName.Text;
            _contact.Phone = txtPhone.Text;
            _contact.Email = txtEmail.Text;
            _contact.Address = txtAddress.Text;
            _contact.DateOfBirth = DTPDateOfBirth.Value;
            _contact.CountryID = Country.FindCountry(cbCountry.SelectedItem.ToString()).CountryID;
            _contact.ImagePath = PBImage.ImageLocation;

            if (_contact.AddContact())
            {
                MessageBox.Show("Contact added successFully");
            }
            else
            {
                MessageBox.Show("Contact not added");
            }

            txtContactID.Text = _contact.ContactID.ToString();

        }

        private void FRMAddEdit_Load(object sender, EventArgs e)
        {
            foreach(DataRow row in Country.GetCountriesList().Rows)
            {
                cbCountry.Items.Add(row["Countryname"]);
            }

            //cbCountry.DataSource = Country.GetCountriesList();
        }

        private void LLAddImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "images (*.jpg) | *.jpg";
            if(openFileDialog.ShowDialog() == DialogResult.OK)
            {
                PBImage.ImageLocation = openFileDialog.FileName;
            }
            
        }

        private void LLRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
            PBImage.ImageLocation = null;
        }
    }
}
