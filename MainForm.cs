using System;
using System.Windows.Forms;
using System.Linq;
using AutoMechRepair.Models;
using System.IO;
using System.Collections.Generic;

namespace AutoMechRepair
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            RefreshAllTabs();
        }

        private void RefreshAllTabs()
        {
            RefreshVehicles();
            RefreshParts();
            RefreshUsers();
            RefreshInvoices();
        }

        private void RefreshVehicles()
        {
            dgvVehicles.DataSource = null;
            dgvVehicles.DataSource = DataStore.Vehicles.ToList();
        }

        private void RefreshParts()
        {
            dgvParts.DataSource = null;
            dgvParts.DataSource = DataStore.Parts.ToList();
        }

        private void RefreshUsers()
        {
            dgvUsers.DataSource = null;
            dgvUsers.DataSource = DataStore.Users.Select(u => new { u.Username }).ToList();
        }

        private void RefreshInvoices()
        {
            dgvInvoices.DataSource = null;
            dgvInvoices.DataSource = DataStore.Invoices.ToList();
        }

        // Vehicles Events
        private void btnAddVehicle_Click(object sender, EventArgs e)
        {
            var form = new VehicleForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                DataStore.Vehicles.Add(form.Vehicle);
                RefreshVehicles();
            }
        }
        private void btnDelVehicle_Click(object sender, EventArgs e)
        {
            if (dgvVehicles.CurrentRow != null)
            {
                var v = dgvVehicles.CurrentRow.DataBoundItem as Vehicle;
                DataStore.Vehicles.RemoveAll(x => x.PlateNumber == v.PlateNumber);
                RefreshVehicles();
            }
        }
        private void btnExportVehicles_Click(object sender, EventArgs e)
        {
            ExportToCsv(DataStore.Vehicles, "vehicles.csv");
        }

        // Parts Events
        private void btnAddPart_Click(object sender, EventArgs e)
        {
            var form = new PartForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                DataStore.Parts.Add(form.Part);
                RefreshParts();
            }
        }
        private void btnDelPart_Click(object sender, EventArgs e)
        {
            if (dgvParts.CurrentRow != null)
            {
                var p = dgvParts.CurrentRow.DataBoundItem as Part;
                DataStore.Parts.RemoveAll(x => x.PartNumber == p.PartNumber);
                RefreshParts();
            }
        }
        private void btnExportParts_Click(object sender, EventArgs e)
        {
            ExportToCsv(DataStore.Parts, "parts.csv");
        }

        // Users Events
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            var form = new UserForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                DataStore.AddUser(form.Username, form.Password);
                RefreshUsers();
            }
        }
        private void btnDelUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
                string username = dgvUsers.CurrentRow.Cells[0].Value.ToString();
                if (username == "admin")
                {
                    MessageBox.Show("Cannot delete the admin user.");
                    return;
                }
                DataStore.DeleteUser(username);
                RefreshUsers();
            }
        }

        // Invoices Events
        private void btnAddInvoice_Click(object sender, EventArgs e)
        {
            var form = new InvoiceForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                DataStore.Invoices.Add(form.Invoice);
                RefreshInvoices();
            }
        }
        private void btnExportInvoices_Click(object sender, EventArgs e)
        {
            ExportToCsv(DataStore.Invoices, "invoices.csv");
        }

        private void ExportToCsv<T>(List<T> data, string filename)
        {
            using (var sw = new StreamWriter(filename))
            {
                var props = typeof(T).GetProperties();
                sw.WriteLine(string.Join(",", props.Select(p => p.Name)));
                foreach (var item in data)
                    sw.WriteLine(string.Join(",", props.Select(p => p.GetValue(item))));
            }
            MessageBox.Show($"Exported to {filename}");
        }
    }
}