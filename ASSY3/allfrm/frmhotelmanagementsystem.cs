using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Drawing.Imaging;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ASSY3.allfrm
{
    public partial class frmhotelmanagementsystem : Form
    {
        private string connectionString = "server=localhost;uid=root;database=assignment_nubb";
        private string currentUserRole = "";
        private string currentUsername = "";
        public frmhotelmanagementsystem(string username, string role)
        {
            InitializeComponent();
            currentUsername = username;
            currentUserRole = role;
            InitializeUserInterface();
        }

        private void InitializeUserInterface()
        {
            LoadUserInfo();
            ComboBox_Dashboard();
            ComboBox_Room();
            ComboBox_Guest();
            ComboBox_Booking();
        }
        private void ComboBox_Dashboard()
        {
            guna2ComboBox_Daily_Monthly_Yearly.Items.Clear();
            guna2ComboBox_Daily_Monthly_Yearly.Items.AddRange(new string[] { "Daily", "Monthly", "Yearly" });
            guna2ComboBox_Daily_Monthly_Yearly.SelectedIndex = 0;
        }
        private void ComboBox_Room()
        {
            guna2ComboBox_floor.Items.Clear();
            guna2ComboBox_floor.Items.AddRange(new string[] { "-- Select Floor --", "1", "2", "3", "4", "5" });
            guna2ComboBox_floor.SelectedIndex = 0;
            guna2ComboBox_room_type.Items.Clear();
            guna2ComboBox_room_type.Items.AddRange(new string[] { "-- Select Room Type --", "VIP", "Normal" });
            guna2ComboBox_room_type.SelectedIndex = 0;
            guna2ComboBox_bed_type.Items.Clear();
            guna2ComboBox_bed_type.Items.AddRange(new string[] { "-- Select Bed Type --", "Single", "Double", "Triple" });
            guna2ComboBox_bed_type.SelectedIndex = 0;
            guna2ComboBox_status_room.Items.Clear();
            guna2ComboBox_status_room.Items.AddRange(new string[] { "-- Select Status --", "Empty", "Booked", "Stayed" });
            guna2ComboBox_status_room.SelectedIndex = 0;
        }
        private void ComboBox_Guest()
        {
            guna2ComboBox_gender.Items.Clear();
            guna2ComboBox_gender.Items.AddRange(new string[] { "-- Select Gender --", "Male", "Female" });
            guna2ComboBox_gender.SelectedIndex = 0;
            guna2ComboBox_status_guest.Items.Clear();
            guna2ComboBox_status_guest.Items.AddRange(new string[] { "-- Select Status --", "Active", "Inactive" });
            guna2ComboBox_status_guest.SelectedIndex = 0;
        }
        private void ComboBox_Booking()
        {
            guna2ComboBox_guest.Items.Clear();
            guna2ComboBox_guest.Items.AddRange(new string[] { "-- Select Guest --", "Guest", "Guest1", "Guest2" });
            guna2ComboBox_guest.SelectedIndex = 0;
            guna2ComboBox_room.Items.Clear();
            guna2ComboBox_room.Items.AddRange(new string[] { "-- Select Room --", "Room", "Room1", "Room2" });
            guna2ComboBox_room.SelectedIndex = 0;
        }
        private void sataPictureBox_profile_image_Click(object sender, EventArgs e)
        {
            if (currentUserRole == "Admin" || currentUsername == label_show_username.Text)
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                openFileDialog.Title = "Select Profile Image";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string filePath = openFileDialog.FileName;
                        byte[] imageData = File.ReadAllBytes(filePath);

                        UpdateUserProfileImage(imageData);

                        sataPictureBox_profile_image.Image = Image.FromFile(filePath);

                        Message_information.Show("Profile image updated successfully!");
                    }
                    catch (Exception ex)
                    {
                        Message_information.Show("Error updating profile image: " + ex.Message);
                    }
                }
            }
            else
            {
                Message_Access.Show();
            }
        }
        private void UpdateUserProfileImage(byte[] imageData)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "UPDATE users SET image_data = @imageData WHERE full_name = @username";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@imageData", imageData);
                        command.Parameters.AddWithValue("@username", currentUsername);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            Message_information.Show("Failed to update profile image.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error updating profile image in database: " + ex.Message);
            }
        }
        private void SetDefaultProfileImage()
        {
            try
            {
                sataPictureBox_profile_image.Image = Properties.Resources.account;
            }
            catch (Exception ex)
            {
                Message_information.Show("Error setting default image: " + ex.Message);
            }
        }
        private void LoadUserInfo()
        {
            try
            {
                if (!string.IsNullOrEmpty(currentUsername) && !string.IsNullOrEmpty(currentUserRole))
                {
                    label_show_role.Text = currentUserRole;
                    label_show_username.Text = currentUsername;
                    LoadUserProfileImage(currentUsername);
                    return;
                }

                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT full_name, role, image_data FROM users WHERE status = 'active' LIMIT 1";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                currentUserRole = reader["role"].ToString();
                                currentUsername = reader["full_name"].ToString();
                                label_show_role.Text = currentUserRole;
                                label_show_username.Text = currentUsername;

                                if (!reader.IsDBNull(reader.GetOrdinal("image_data")))
                                {
                                    byte[] imageData = (byte[])reader["image_data"];
                                    LoadProfileImageFromBytes(imageData);
                                }
                                else
                                {
                                    SetDefaultProfileImage();
                                }
                            }
                            else
                            {
                                label_show_role.Text = "Unknown";
                                label_show_username.Text = "Unknown User";
                                SetDefaultProfileImage();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error loading user information: " + ex.Message);
                label_show_role.Text = "Error";
                label_show_username.Text = "Error";
                SetDefaultProfileImage();
            }
        }
        private void LoadUserProfileImage(string username)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT image_data FROM users WHERE full_name = @username AND status = 'active'";

                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);

                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                if (!reader.IsDBNull(reader.GetOrdinal("image_data")))
                                {
                                    byte[] imageData = (byte[])reader["image_data"];
                                    LoadProfileImageFromBytes(imageData);
                                }
                                else
                                {
                                    SetDefaultProfileImage();
                                }
                            }
                            else
                            {
                                SetDefaultProfileImage();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error loading profile image: " + ex.Message);
                SetDefaultProfileImage();
            }
        }

        private void LoadProfileImageFromBytes(byte[] imageData)
        {
            try
            {
                using (MemoryStream ms = new MemoryStream(imageData))
                {
                    Image profileImage = Image.FromStream(ms);
                    sataPictureBox_profile_image.Image = profileImage;
                }
            }
            catch (Exception ex)
            {
                Message_information.Show("Error loading image: " + ex.Message);
                SetDefaultProfileImage();
            }
        }

        private void button_Logout_Click(object sender, EventArgs e)
        {
            Logout();
        }

        private void Logout()
        {
            DialogResult result = Message_Logout.Show();

            if (result == DialogResult.Yes)
            {
                frmlogin loginForm = new frmlogin();
                loginForm.Show();
                this.Hide();
            }
        }

        private void guna2Button3_add_user_Click(object sender, EventArgs e)
        {
            if (currentUserRole != "Admin")
            {
                Message_Access.Show();
                return;
            }

            frminsertuser frminsertuser = new frminsertuser();
            frminsertuser.ShowDialog();
        }

        private void bunifuUserControl_Phath_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://github.com/Phang-Viphath");
        }

        private void bunifuUserControl_Phors_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://web.facebook.com/f0ahm3wij0");
        }

        private void bunifuUserControl_Long_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://web.facebook.com/lay.venlong.2025");
        }

        private void bunifuUserControl_Dy_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://web.facebook.com/NEANGbunthandy");
        }
        private void guna2DataGridView_load_data_room_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void guna2DataGridView_load_data_guest_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void guna2DataGridView_load_data_booking_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}