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

            LoadCountriesIntoComboBox(cbCountry);
            

            if(contactID == -1)
            {
                _contact = new Contact();
                this.Text = "Add New Contact";
            }
            else
            {
                _contact = Contact.FindContact(contactID);
                this.Text = "Edit Contact";
                txtContactID.Text = _contact.ContactID.ToString();
                txtFirstName.Text = _contact.FirstName;
                txtLastName.Text = _contact.LastName;
                txtPhone.Text = _contact.Phone; 
                txtEmail.Text = _contact.Email;
                txtAddress.Text = _contact.Address;
                DTPDateOfBirth.Value = _contact.DateOfBirth ?? DateTime.Now;
                cbCountry.SelectedIndex = cbCountry.FindStringExact(Country.FindCountry(_contact.CountryID).CountryName);
                PBImage.ImageLocation = _contact.ImagePath;


                //_contact.DateOfBirth.GetValueOrDefault(DateTime.Now);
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


            if (_contact.ContactID != -1) //we are in edit mode
            {
                if (_contact.UpdateContact())
                {
                    MessageBox.Show("Contact updated successfully");
                   
                }
                else
                {
                    MessageBox.Show("Failed updating contact");
                   
                }

            }
            else
            {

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
        }
        private void LoadCountriesIntoComboBox(ComboBox comboBox)
        {
            foreach (DataRow row in Country.GetCountriesList().Rows)
            {
                comboBox.Items.Add(row["Countryname"]);
            }
        }

        private void FRMAddEdit_Load(object sender, EventArgs e)
        {

            RefreshLinkLabelRemoveVisibility();

        }

        private void LLAddImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "images (*.jpg) | *.jpg";
            if(openFileDialog.ShowDialog() == DialogResult.OK)
            {
                PBImage.ImageLocation = openFileDialog.FileName;
            }

            RefreshLinkLabelRemoveVisibility();

        }

        private void RefreshLinkLabelRemoveVisibility()
        {
            LLRemoveImage.Visible = PBImage.ImageLocation != null;
        }

        private void LLRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
            PBImage.ImageLocation = null;
            RefreshLinkLabelRemoveVisibility();
        }

        private void PBImage_BackgroundImageChanged(object sender, EventArgs e)
        {
            
          
        }
    }
}
