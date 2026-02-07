using System;
using System.Linq;
using System.Windows.Forms;

using HPJewels.Data;
using HPJewels.Models;

namespace HPJewels
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            LoadBills();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadBills();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using var db = new AppDbContext();

                // Save Customer
                var customer = new Customer
                {
                    Name = txtName.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    Balance = 0
                };

                db.Customers.Add(customer);
                db.SaveChanges();

                // Read Values
                decimal weight = decimal.Parse(txtWeight.Text);
                decimal purity = decimal.Parse(txtPurity.Text);
                decimal amount = decimal.Parse(txtAmount.Text);

                decimal pureWeight = weight * purity / 100;

                // Save Bill
                var bill = new Bill
                {
                    CustomerId = customer.Id,
                    BillDate = DateTime.Now,
                    Weight = weight,
                    Purity = purity,
                    PureWeight = pureWeight,
                    Amount = amount
                };

                db.Bills.Add(bill);
                db.SaveChanges();

                MessageBox.Show("Bill Saved Successfully");

                LoadBills();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        // =====================
        // LOAD GRID
        // =====================
        private void LoadBills()
        {
            using var db = new AppDbContext();

            dgvBills.DataSource =
                db.Bills
                  .OrderByDescending(x => x.Id)
                  .ToList();
        }

        // =====================
        // VIEW BUTTON
        // =====================
        private void btnView_Click(object sender, EventArgs e)
        {
            LoadBills();
        }

        // =====================
        // CLEAR
        // =====================
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtPhone.Clear();
            txtWeight.Clear();
            txtPurity.Clear();
            txtAmount.Clear();

            txtName.Focus();
        }
    }
}
