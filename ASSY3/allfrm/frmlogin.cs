using Bunifu.UI.WinForms;
using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using System.IO;
using Newtonsoft.Json;

namespace ASSY3.allfrm
{
    public partial class frmlogin : Form
    {
        private string connectionString = "server=localhost;uid=root;database=assignment_nubb";
        private MySqlConnection con;
        private int progressValue = 0;
        private string loggedInUsername = "";

        private string settingsFilePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HotelManagement", "login_settings.json");

        public frmlogin()
        {
            InitializeComponent();
            bunifuProgressBar1.Visible = false;
            bunifuLoader1.Visible = false;
            timer1.Enabled = false;
            ShowPass();
            LoadSavedLogin();
        }

        private void pictureBox1_show_password_Click(object sender, EventArgs e)
        {
            ShowPass();
        }

        private void ShowPass()
        {
            if (guna2TextBox1_password.UseSystemPasswordChar == false)
            {
                guna2TextBox1_password.UseSystemPasswordChar = true;
                pictureBox1_show_password.Image = Properties.Resources.hide1;
            }
            else
            {
                guna2TextBox1_password.UseSystemPasswordChar = false;
                pictureBox1_show_password.Image = Properties.Resources.view;
            }
        }

        private void LoadSavedLogin()
        {
            try
            {
                if (File.Exists(settingsFilePath))
                {
                    string json = File.ReadAllText(settingsFilePath);
                    var settings = JsonConvert.DeserializeObject<LoginSettings>(json);

                    if (settings != null && settings.RememberMe && !string.IsNullOrEmpty(settings.SavedUsername))
                    {
                        guna2TextBox1_username.Text = settings.SavedUsername;

                        if (!string.IsNullOrEmpty(settings.SavedPassword))
                        {
                            guna2TextBox1_password.Text = settings.SavedPassword;
                        }

                        guna2CustomCheckBox_save.Checked = true;
                    }
                }
            }
            catch (Exception ex)
            {
                guna2Button_login.Text = "Login";
                Console.WriteLine("Error loading saved login: " + ex.Message);
            }
        }

        private void SaveLoginCredentials()
        {
            try
            {
                string directory = Path.GetDirectoryName(settingsFilePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var settings = new LoginSettings
                {
                    SavedUsername = guna2CustomCheckBox_save.Checked ? guna2TextBox1_username.Text.Trim() : "",
                    SavedPassword = guna2CustomCheckBox_save.Checked ? guna2TextBox1_password.Text.Trim() : "",
                    RememberMe = guna2CustomCheckBox_save.Checked
                };

                string json = JsonConvert.SerializeObject(settings, Formatting.Indented);
                File.WriteAllText(settingsFilePath, json);
            }
            catch (Exception ex)
            {
                guna2Button_login.Text = "Login";
                Console.WriteLine("Error saving login credentials: " + ex.Message);
            }
        }

        private void guna2CustomCheckBox_save_Click(object sender, EventArgs e)
        {
            if (!guna2CustomCheckBox_save.Checked)
            {
                try
                {
                    if (File.Exists(settingsFilePath))
                    {
                        File.Delete(settingsFilePath);
                    }
                }
                catch (Exception ex)
                {
                    guna2Button_login.Text = "Login";
                    Console.WriteLine("Error clearing saved credentials: " + ex.Message);
                }
            }
        }

        private void guna2Button_login_Click(object sender, EventArgs e)
        {
            guna2Button_login.Text = "";
            string username = guna2TextBox1_username.Text.Trim();
            string password = guna2TextBox1_password.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                guna2Button_login.Text = "Login";
                Message_Enter.Show();
                return;
            }

            bunifuProgressBar1.Visible = true;
            bunifuLoader1.Visible = true;
            bunifuProgressBar1.Value = 0;
            progressValue = 0;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (progressValue < 100)
            {
                progressValue += 2;
                bunifuProgressBar1.Value = progressValue;
            }
            else
            {
                timer1.Stop();
                CheckLogin();
            }
        }

        private void CheckLogin()
        {
            try
            {
                using (con = new MySqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT full_name, role FROM users WHERE full_name=@full_name AND pin_code=@pin_code AND status = 'active'";
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@full_name", guna2TextBox1_username.Text.Trim());
                        cmd.Parameters.AddWithValue("@pin_code", guna2TextBox1_password.Text.Trim());

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                loggedInUsername = reader["full_name"].ToString();
                                string userRole = reader["role"].ToString();
                                SaveLoginCredentials();
                                bunifuProgressBar1.Visible = false;
                                bunifuLoader1.Visible = false;
                                bunifuProgressBar1.Value = 0;
                                guna2Button_login.Text = "Login";
                                Message_Success.Show();
                                frmhotelmanagementsystem show = new frmhotelmanagementsystem(loggedInUsername, userRole);
                                show.Show();
                                this.Hide();
                            }
                            else
                            {
                                bunifuProgressBar1.Visible = false;
                                bunifuLoader1.Visible = false;
                                bunifuProgressBar1.Value = 0;
                                guna2Button_login.Text = "Login";
                                Message_User_Pass.Show();
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                bunifuProgressBar1.Visible = false;
                bunifuLoader1.Visible = false;
                bunifuProgressBar1.Value = 0;
                guna2Button_login.Text = "Login";
                Message_Connecting_MySql.Show();
            }
        }
    }

    public class LoginSettings
    {
        public string SavedUsername { get; set; } = "";
        public string SavedPassword { get; set; } = "";
        public bool RememberMe { get; set; } = false;
    }
}