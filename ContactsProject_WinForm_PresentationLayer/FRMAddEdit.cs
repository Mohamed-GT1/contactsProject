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

                DTPDateOfBirth.Value = DateTime.Now;
            }
            else
            {
                _contact = Contact.FindContact(contactID);

                if(_contact == null)
                {
                    MessageBox.Show("contact does not exist");
                    return;
                }

                this.Text = "Edit Contact";
                txtContactID.Text = _contact.ContactID.ToString();
                txtFirstName.Text = _contact.FirstName;
                txtLastName.Text = _contact.LastName;
                txtPhone.Text = _contact.Phone; 
                txtEmail.Text = _contact.Email;
                txtAddress.Text = _contact.Address;
                DTPDateOfBirth.Value = _contact.DateOfBirth ?? DateTime.Now;

                Country country = Country.FindCountry(_contact.CountryID);  //want to change this 
                if (country == null) { MessageBox.Show("error with country"); return; }
                cbCountry.SelectedIndex = cbCountry.FindStringExact(country.CountryName);

                PBImage.ImageLocation = _contact.ImagePath;


                //_contact.DateOfBirth.GetValueOrDefault(DateTime.Now);
            }
            

        }
        public bool ValidateInputs()
        {
            errorProvider1.Clear();
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            bool Valid = true;


            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                errorProvider1.SetError(txtFirstName, "required");
                Valid = false;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                errorProvider1.SetError(txtLastName, "required");
                Valid = false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                errorProvider1.SetError(txtEmail, "required");
                Valid = false;
            }
            else if (!txtEmail.Text.Contains("@"))
            {
                errorProvider1.SetError(txtEmail, "not a valid email");
                Valid = false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                errorProvider1.SetError(txtPhone, "required");
                Valid = false;
            }
            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                errorProvider1.SetError(txtAddress, "required");
                Valid = false;
            }

            if(DTPDateOfBirth.Value.Date > DateTime.Now.Date)
            {
                errorProvider1.SetError(DTPDateOfBirth, "invalid date");
                Valid = false;
            }

            if (cbCountry.SelectedItem == null)
            {
                errorProvider1.SetError(cbCountry, "must choose a country");
                Valid = false;
            }
            

            return Valid;
        }
        private void BTNSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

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
                    this.Close();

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
                    MessageBox.Show("Contact added successFully\nCustomer ID : "+_contact.ContactID);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Contact not added");
                }

                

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
            if (_contact == null)
                this.Close();

            RefreshLinkLabelRemoveVisibility();

        }

        private void LLAddImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            { 
            openFileDialog.Filter = "images (*.jpg) | *.jpg";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                PBImage.ImageLocation = openFileDialog.FileName;
            }

            RefreshLinkLabelRemoveVisibility();
            }
        }

        private void RefreshLinkLabelRemoveVisibility()
        {
            LLRemoveImage.Visible = !String.IsNullOrWhiteSpace(PBImage.ImageLocation);
        }

        private void LLRemoveImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            
            PBImage.ImageLocation = null;
            RefreshLinkLabelRemoveVisibility();
        }

       

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
                errorProvider1.SetError(txtPhone, "must be a number");
            }
            else
            {
                errorProvider1.SetError(txtPhone, "");
            }
        }
    }
}
