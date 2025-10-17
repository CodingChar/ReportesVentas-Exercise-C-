using System;
using System.Drawing;
using System.Windows.Forms;

namespace reportes_de_ventas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InitializeEvents();
            SetupForm();
        }

        private void InitializeEvents()
        {
          
            btnSubmit.Click += BtnSubmit_Click;

          
            textBox2.KeyPress += NumericTextBox_KeyPress;
            textBox3.KeyPress += NumericTextBox_KeyPress;
            textBox4.KeyPress += NumericTextBox_KeyPress;
            textBox5.KeyPress += NumericTextBox_KeyPress;
            textBox6.KeyPress += NumericTextBox_KeyPress;

         
            textBox1.Enter += TextBox1_Enter;
        }

        private void SetupForm()
        {
           
            this.Text = "Sistema de Ventas - Fabricante de Ropa";

  
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                textBox1.BackColor = Color.LightPink;
                textBox1.Focus();
                return;
            }
            else
            {
                textBox1.BackColor = Color.White;
            }

           
            if (dataGridView1.Rows.Count >= 10)
            {
                return;
            }

         
            decimal monday = GetDecimalValue(textBox2.Text);
            decimal tuesday = GetDecimalValue(textBox3.Text);
            decimal wednesday = GetDecimalValue(textBox4.Text);
            decimal thursday = GetDecimalValue(textBox5.Text);
            decimal friday = GetDecimalValue(textBox6.Text);

       
            int rowIndex = dataGridView1.Rows.Add();
            DataGridViewRow row = dataGridView1.Rows[rowIndex];

            row.Cells["ColName"].Value = textBox1.Text;
            row.Cells["ColMon"].Value = monday.ToString("C2");
            row.Cells["ColTue"].Value = tuesday.ToString("C2");
            row.Cells["ColWed"].Value = wednesday.ToString("C2");
            row.Cells["ColThu"].Value = thursday.ToString("C2");
            row.Cells["ColFri"].Value = friday.ToString("C2");

 
            ClearInputFields();

          
            CalculateGrossTotal();

         
        }

        private void CalculateGrossTotal()
        {
            decimal totalWeek = 0;


            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["ColName"].Value != null)
                {
                    totalWeek += GetDecimalFromCurrency(row.Cells["ColMon"].Value.ToString());
                    totalWeek += GetDecimalFromCurrency(row.Cells["ColTue"].Value.ToString());
                    totalWeek += GetDecimalFromCurrency(row.Cells["ColWed"].Value.ToString());
                    totalWeek += GetDecimalFromCurrency(row.Cells["ColThu"].Value.ToString());
                    totalWeek += GetDecimalFromCurrency(row.Cells["ColFri"].Value.ToString());
                }
            }

         
            TxtGrossSales.Text = totalWeek.ToString("C2");
        }

        private void ClearInputFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox1.BackColor = Color.White;
        }

        private void TextBox1_Enter(object sender, EventArgs e)
        {
  
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
        }

        private void NumericTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
           
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

           
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private decimal GetDecimalValue(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return 0;

            if (decimal.TryParse(value, out decimal result))
                return result;

            return 0;
        }

        private decimal GetDecimalFromCurrency(string currencyValue)
        {
            if (string.IsNullOrWhiteSpace(currencyValue))
                return 0;

            
            string cleanValue = currencyValue.Replace("$", "").Replace(",", "").Trim();

            if (decimal.TryParse(cleanValue, out decimal result))
                return result;

            return 0;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void label7_Click(object sender, EventArgs e)
        {
        }
    }
}