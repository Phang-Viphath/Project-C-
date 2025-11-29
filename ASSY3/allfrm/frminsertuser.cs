using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ASSY3.allfrm
{
    public partial class frminsertuser : Form
    {
        private string connectionString = "server=localhost;uid=root;database=assignment_nubb";
        private int loaderCounter = 0;
        private const int LOADER_DURATION = 10;

        public frminsertuser()
        {
            InitializeComponent();
            LoadComboBoxData();
            InitializeLoader();
        }

        private void InitializeLoader()
        {
            timer1.Interval = 300;
            timer1.Enabled = false;
            bunifuLoader1.Visible = false;
        }

        private void LoadComboBoxData()
        {
            try
            {
                guna2ComboBox_role.Items.Clear();
                guna2ComboBox_role.Items.AddRange(new string[] { "Admin", "Manager", "Cashier" });
                guna2ComboBox_role.SelectedIndex = 0;

                guna2ComboBox_status.Items.Clear();
                guna2ComboBox_status.Items.AddRange(new string[] { "Active", "Inactive" });
                guna2ComboBox_status.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Message_load_combo_box.Show($"{ex.Message}");
            }
        }

        private void guna2TextBox_pin_code_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(guna2TextBox_pin_code.Text) && !int.TryParse(guna2TextBox_pin_code.Text, out _))
            {
                Message_Err_PIN_code1.Show();
                guna2TextBox_pin_code.Text = "";
            }
        }

        private void guna2Button_save_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            guna2Button_save.Enabled = false;
            bunifuLoader1.Visible = true;

            loaderCounter = 0;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            loaderCounter++;

            if (loaderCounter >= LOADER_DURATION)
            {
                timer1.Stop();
                bunifuLoader1.Visible = false;
                ExecuteSaveOperation();
            }
        }

        private void ExecuteSaveOperation()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();

                    string query = @"INSERT INTO users (full_name, role, email, pin_code, status, created_at) 
                           VALUES (@full_name, @role, @email, @pin_code, @status, @created_at)";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@full_name", guna2TextBox_full_name.Text.Trim());
                        command.Parameters.AddWithValue("@role", guna2ComboBox_role.SelectedItem.ToString());
                        command.Parameters.AddWithValue("@email", guna2TextBox_email.Text.Trim());
                        command.Parameters.AddWithValue("@pin_code", guna2TextBox_pin_code.Text.Trim());
                        command.Parameters.AddWithValue("@status", guna2ComboBox_status.SelectedItem.ToString());
                        command.Parameters.AddWithValue("@created_at", DateTime.Now);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            Message_success.Show();
                            this.Close();
                        }
                        else
                        {
                            Message_Err_Add.Show();
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Message_Err_database.Show($"{ex.Message}");
            }
            catch (Exception ex)
            {
                Message_Err_1.Show($"{ex.Message}");
            }
            finally
            {
                guna2Button_save.Enabled = true;
            }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(guna2TextBox_full_name.Text))
            {
                Message_name.Show();
                guna2TextBox_full_name.Focus();
                return false;
            }

            if (guna2ComboBox_role.SelectedItem == null)
            {
                Message_role.Show();
                guna2ComboBox_role.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(guna2TextBox_email.Text))
            {
                Message_email.Show();
                guna2TextBox_email.Focus();
                return false;
            }

            if (!IsValidEmail(guna2TextBox_email.Text))
            {
                Message_email_format.Show();
                guna2TextBox_email.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(guna2TextBox_pin_code.Text))
            {
                Message_Err_PIN_code2.Show();
                guna2TextBox_pin_code.Focus();
                return false;
            }

            if (guna2TextBox_pin_code.Text.Length != 4)
            {
                Message_Err_PIN_code.Show();
                guna2TextBox_pin_code.Focus();
                return false;
            }

            if (guna2ComboBox_status.SelectedItem == null)
            {
                Message_status.Show();
                guna2ComboBox_status.Focus();
                return false;
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}