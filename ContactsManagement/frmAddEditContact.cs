using ContactBusinessLayer;
using ContactsBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ContactsManagement
{
    public partial class frmAddEditContact : Form
    {
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode;

        int _ContactID;
        clsContact _Contact;

        private Bitmap _DefaultAvatar;

        public frmAddEditContact(int ContactID)
        {
            InitializeComponent();

            _ContactID = ContactID;

            if (_ContactID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;
        }

        // ---------- Helpers ----------

        private DialogResult _ShowMessage(string text, string caption,
            Guna.UI2.WinForms.MessageDialogButtons buttons, Guna.UI2.WinForms.MessageDialogIcon icon)
        {
            msgDialog.Buttons = buttons;
            msgDialog.Icon = icon;
            msgDialog.Caption = caption;
            msgDialog.Text = text;
            return msgDialog.Show();
        }

        // Draws a neutral "person" placeholder shown when the contact has no photo.
        private static Bitmap _BuildDefaultAvatar(int size)
        {
            Bitmap bmp = new Bitmap(size, size);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(233, 237, 247));

                using (Brush brush = new SolidBrush(Color.FromArgb(178, 188, 214)))
                {
                    g.FillEllipse(brush, size * 0.32f, size * 0.18f, size * 0.36f, size * 0.36f);   // head
                    g.FillEllipse(brush, size * 0.14f, size * 0.60f, size * 0.72f, size * 0.70f);   // shoulders
                }
            }

            return bmp;
        }

        private void _SetDefaultAvatar()
        {
            pictureBox1.ImageLocation = null;

            if (_DefaultAvatar == null)
                _DefaultAvatar = _BuildDefaultAvatar(300);

            pictureBox1.Image = _DefaultAvatar;
        }

        // ---------- Data ----------

        private void _FillCountriesInComoboBox()
        {
            DataTable dtCountries = clsCountry.GetAllCountry();

            foreach (DataRow row in dtCountries.Rows)
            {

                cbCountry.Items.Add(row["CountryName"]);

            }

        }
        private void _LoadData()
        {

            _FillCountriesInComoboBox();
            cbCountry.SelectedIndex = 0;
            _SetDefaultAvatar();

            if (_Mode == enMode.AddNew)
            {
                lblMode.Text = "Add New Contact";
                _Contact = new clsContact();
                return;
            }

            _Contact = clsContact.Find(_ContactID);

            if (_Contact == null)
            {
                _ShowMessage("This form will be closed because No Contact with ID = " + _ContactID,
                    "Contact Not Found",
                    Guna.UI2.WinForms.MessageDialogButtons.OK,
                    Guna.UI2.WinForms.MessageDialogIcon.Warning);
                this.Close();

                return;
            }

            lblMode.Text = "Edit Contact ID = " + _ContactID;
            lblContactID.Text = _ContactID.ToString();
            txtFirstName.Text = _Contact.FirstName;
            txtLastName.Text = _Contact.LastName;
            txtEmail.Text = _Contact.Email;
            txtPhone.Text = _Contact.Phone;
            txtAddress.Text = _Contact.Address;
            dtpDateOfBirth.Value = _Contact.DateOfBirth;

            if (_Contact.ImagePath != "")
            {
                pictureBox1.Load(_Contact.ImagePath);
            }

            btnRemoveImage.Visible = (_Contact.ImagePath != "");

            //this will select the country in the combobox.
            cbCountry.SelectedIndex = cbCountry.FindString(clsCountry.Find(_Contact.CountryID).Name);

        }

        // ---------- Events ----------

        private void frmContact_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int CountryID = clsCountry.FindByName(cbCountry.Text).ID;
           

            _Contact.FirstName = txtFirstName.Text;
            _Contact.LastName = txtLastName.Text;
            _Contact.Email = txtEmail.Text;
            _Contact.Phone = txtPhone.Text;
            _Contact.Address = txtAddress.Text;
            _Contact.DateOfBirth = dtpDateOfBirth.Value;
            _Contact.CountryID = CountryID;

            if (pictureBox1.ImageLocation != null)
                _Contact.ImagePath = pictureBox1.ImageLocation;
            else
                _Contact.ImagePath = "";

            if (_Contact.Save())
                _ShowMessage("Data Saved Successfully.", "Saved",
                    Guna.UI2.WinForms.MessageDialogButtons.OK,
                    Guna.UI2.WinForms.MessageDialogIcon.Information);
            else
                _ShowMessage("Error: Data Is not Saved Successfully.", "Error",
                    Guna.UI2.WinForms.MessageDialogButtons.OK,
                    Guna.UI2.WinForms.MessageDialogIcon.Error);

            _Mode = enMode.Update;
            lblMode.Text = "Edit Contact ID = " + _Contact.ID;
            lblContactID.Text = _Contact.ID.ToString();


        }
        



        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void btnSetImage_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Process the selected file
                string selectedFilePath = openFileDialog1.FileName;
                //MessageBox.Show("Selected Image is:" + selectedFilePath);

                pictureBox1.Load(selectedFilePath);
                btnRemoveImage.Visible = true;
                // ...
            }
        }

        private void btnRemoveImage_Click(object sender, EventArgs e)
        {

            _SetDefaultAvatar();
            btnRemoveImage.Visible = false;


        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);

            if (_DefaultAvatar != null)
            {
                pictureBox1.Image = null;
                _DefaultAvatar.Dispose();
                _DefaultAvatar = null;
            }
        }

        
    }
}
