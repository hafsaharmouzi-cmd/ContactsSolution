using ContactsBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ContactsManagement
{
    public partial class frmListContacts : Form
    {
        private static readonly string[] _SearchableColumns = { "FirstName", "LastName", "Email", "Phone" };

        private DataView _dvContacts;
        public frmListContacts()
        {
            InitializeComponent();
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

        private void _RefreshContactsList()
        {
            _dvContacts = new DataView(clsContact.GetAllContacts());
            dgvAllContacts.DataSource = _dvContacts;

            _ConfigureColumns();
            _ApplyFilter();
        }

        private void _SetHeader(string columnName, string headerText, float fillWeight)
        {
            if (!dgvAllContacts.Columns.Contains(columnName))
                return;

            dgvAllContacts.Columns[columnName].HeaderText = headerText;
            dgvAllContacts.Columns[columnName].FillWeight = fillWeight;
        }

        private void _ConfigureColumns()
        {
            _SetHeader("ContactID", "ID", 40);
            _SetHeader("FirstName", "First Name", 80);
            _SetHeader("LastName", "Last Name", 80);
            _SetHeader("Email", "Email", 130);
            _SetHeader("Phone", "Phone", 90);
            _SetHeader("Address", "Address", 130);
            _SetHeader("DateOfBirth", "Date of Birth", 90);
            _SetHeader("CountryID", "Country ID", 60);

            if (dgvAllContacts.Columns.Contains("DateOfBirth"))
                dgvAllContacts.Columns["DateOfBirth"].DefaultCellStyle.Format = "dd MMM yyyy";

            // The raw image path is not useful in a grid, so it is hidden.
            if (dgvAllContacts.Columns.Contains("ImagePath"))
                dgvAllContacts.Columns["ImagePath"].Visible = false;
        }

        private static string _EscapeLike(string value)
        {
            return value.Replace("[", "[[]")
                        .Replace("%", "[%]")
                        .Replace("*", "[*]")
                        .Replace("'", "''");
        }

        private void _ApplyFilter()
        {
            if (_dvContacts == null)
                return;

            string text = txtSearch.Text.Trim();
            string filter = "";

            if (text.Length > 0)
            {
                string escaped = _EscapeLike(text);
                List<string> parts = new List<string>();

                foreach (string column in _SearchableColumns)
                {
                    if (_dvContacts.Table.Columns.Contains(column))
                        parts.Add(column + " LIKE '%" + escaped + "%'");
                }

                filter = string.Join(" OR ", parts.ToArray());
            }

            try
            {
                _dvContacts.RowFilter = filter;
            }
            catch (EvaluateException)
            {
                _dvContacts.RowFilter = "";
            }

            lblCount.Text = _dvContacts.Count + (_dvContacts.Count == 1 ? " contact" : " contacts");
        }

        private int _GetSelectedContactID()
        {
            if (dgvAllContacts.CurrentRow == null)
                return -1;

            return (int)dgvAllContacts.CurrentRow.Cells[0].Value;
        }

        // ---------- Events ----------

        private void frmListContacts_Load(object sender, EventArgs e)
        {
            _RefreshContactsList();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            _ApplyFilter();
        }
    }
}
