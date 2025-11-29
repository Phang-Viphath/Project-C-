namespace ASSY3.allfrm
{
    partial class frmlogin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmlogin));
            this.bunifuElipse1 = new Bunifu.Framework.UI.BunifuElipse(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.Message_Enter = new Guna.UI2.WinForms.Guna2MessageDialog();
            this.Message_Connecting_MySql = new Guna.UI2.WinForms.Guna2MessageDialog();
            this.Message_User_Pass = new Guna.UI2.WinForms.Guna2MessageDialog();
            this.Message_Success = new Guna.UI2.WinForms.Guna2MessageDialog();
            this.bunifuGradientPanel1 = new Bunifu.UI.WinForms.BunifuGradientPanel();
            this.bunifuLoader1 = new Bunifu.UI.WinForms.BunifuLoader();
            this.guna2CustomCheckBox_save = new Guna.UI2.WinForms.Guna2CustomCheckBox();
            this.pictureBox1_show_password = new System.Windows.Forms.PictureBox();
            this.guna2Button_login = new Guna.UI2.WinForms.Guna2Button();
            this.guna2TextBox1_password = new Guna.UI2.WinForms.Guna2TextBox();
            this.guna2TextBox1_username = new Guna.UI2.WinForms.Guna2TextBox();
            this.bunifuProgressBar1 = new Bunifu.UI.WinForms.BunifuProgressBar();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.bunifuPictureBox1 = new Bunifu.UI.WinForms.BunifuPictureBox();
            this.bunifuGradientPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1_show_password)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuPictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // bunifuElipse1
            // 
            this.bunifuElipse1.ElipseRadius = 15;
            this.bunifuElipse1.TargetControl = this;
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 20;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Message_Enter
            // 
            this.Message_Enter.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
            this.Message_Enter.Caption = "From Login";
            this.Message_Enter.Icon = Guna.UI2.WinForms.MessageDialogIcon.Warning;
            this.Message_Enter.Parent = this;
            this.Message_Enter.Style = Guna.UI2.WinForms.MessageDialogStyle.Dark;
            this.Message_Enter.Text = "Please enter username and password...";
            // 
            // Message_Connecting_MySql
            // 
            this.Message_Connecting_MySql.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
            this.Message_Connecting_MySql.Caption = "From Login";
            this.Message_Connecting_MySql.Icon = Guna.UI2.WinForms.MessageDialogIcon.Error;
            this.Message_Connecting_MySql.Parent = this;
            this.Message_Connecting_MySql.Style = Guna.UI2.WinForms.MessageDialogStyle.Dark;
            this.Message_Connecting_MySql.Text = "Error connecting to database...";
            // 
            // Message_User_Pass
            // 
            this.Message_User_Pass.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
            this.Message_User_Pass.Caption = "From Login";
            this.Message_User_Pass.Icon = Guna.UI2.WinForms.MessageDialogIcon.Error;
            this.Message_User_Pass.Parent = this;
            this.Message_User_Pass.Style = Guna.UI2.WinForms.MessageDialogStyle.Dark;
            this.Message_User_Pass.Text = "Invalid username or password...";
            // 
            // Message_Success
            // 
            this.Message_Success.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
            this.Message_Success.Caption = "From Login";
            this.Message_Success.Icon = Guna.UI2.WinForms.MessageDialogIcon.Information;
            this.Message_Success.Parent = this;
            this.Message_Success.Style = Guna.UI2.WinForms.MessageDialogStyle.Dark;
            this.Message_Success.Text = "Login successful…";
            // 
            // bunifuGradientPanel1
            // 
            this.bunifuGradientPanel1.BackColor = System.Drawing.Color.Transparent;
            this.bunifuGradientPanel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bunifuGradientPanel1.BackgroundImage")));
            this.bunifuGradientPanel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.bunifuGradientPanel1.BorderRadius = 1;
            this.bunifuGradientPanel1.Controls.Add(this.bunifuLoader1);
            this.bunifuGradientPanel1.Controls.Add(this.guna2CustomCheckBox_save);
            this.bunifuGradientPanel1.Controls.Add(this.pictureBox1_show_password);
            this.bunifuGradientPanel1.Controls.Add(this.guna2Button_login);
            this.bunifuGradientPanel1.Controls.Add(this.guna2TextBox1_password);
            this.bunifuGradientPanel1.Controls.Add(this.guna2TextBox1_username);
            this.bunifuGradientPanel1.Controls.Add(this.bunifuProgressBar1);
            this.bunifuGradientPanel1.Controls.Add(this.label2);
            this.bunifuGradientPanel1.Controls.Add(this.label1);
            this.bunifuGradientPanel1.Controls.Add(this.bunifuPictureBox1);
            this.bunifuGradientPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bunifuGradientPanel1.GradientBottomLeft = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(78)))), ((int)(((byte)(214)))));
            this.bunifuGradientPanel1.GradientBottomRight = System.Drawing.Color.FromArgb(((int)(((byte)(131)))), ((int)(((byte)(77)))), ((int)(((byte)(155)))));
            this.bunifuGradientPanel1.GradientTopLeft = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(104)))), ((int)(((byte)(220)))));
            this.bunifuGradientPanel1.GradientTopRight = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(78)))), ((int)(((byte)(214)))));
            this.bunifuGradientPanel1.Location = new System.Drawing.Point(0, 0);
            this.bunifuGradientPanel1.Name = "bunifuGradientPanel1";
            this.bunifuGradientPanel1.Quality = 10;
            this.bunifuGradientPanel1.Size = new System.Drawing.Size(410, 520);
            this.bunifuGradientPanel1.TabIndex = 0;
            // 
            // bunifuLoader1
            // 
            this.bunifuLoader1.AllowStylePresets = true;
            this.bunifuLoader1.BackColor = System.Drawing.Color.Transparent;
            this.bunifuLoader1.CapStyle = Bunifu.UI.WinForms.BunifuLoader.CapStyles.Round;
            this.bunifuLoader1.Color = System.Drawing.Color.Lime;
            this.bunifuLoader1.Colors = new Bunifu.UI.WinForms.Bloom[0];
            this.bunifuLoader1.Customization = "";
            this.bunifuLoader1.DashWidth = 0.5F;
            this.bunifuLoader1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bunifuLoader1.Image = null;
            this.bunifuLoader1.Location = new System.Drawing.Point(188, 408);
            this.bunifuLoader1.Name = "bunifuLoader1";
            this.bunifuLoader1.NoRounding = false;
            this.bunifuLoader1.Preset = Bunifu.UI.WinForms.BunifuLoader.StylePresets.Solid;
            this.bunifuLoader1.RingStyle = Bunifu.UI.WinForms.BunifuLoader.RingStyles.Solid;
            this.bunifuLoader1.ShowText = false;
            this.bunifuLoader1.Size = new System.Drawing.Size(35, 35);
            this.bunifuLoader1.Speed = 10;
            this.bunifuLoader1.TabIndex = 9;
            this.bunifuLoader1.Text = "bunifuLoader1";
            this.bunifuLoader1.TextPadding = new System.Windows.Forms.Padding(0);
            this.bunifuLoader1.Thickness = 6;
            this.bunifuLoader1.Transparent = true;
            // 
            // guna2CustomCheckBox_save
            // 
            this.guna2CustomCheckBox_save.Animated = true;
            this.guna2CustomCheckBox_save.BackColor = System.Drawing.Color.Transparent;
            this.guna2CustomCheckBox_save.CheckedState.BorderColor = System.Drawing.Color.White;
            this.guna2CustomCheckBox_save.CheckedState.BorderRadius = 3;
            this.guna2CustomCheckBox_save.CheckedState.BorderThickness = 1;
            this.guna2CustomCheckBox_save.CheckedState.FillColor = System.Drawing.Color.Transparent;
            this.guna2CustomCheckBox_save.Cursor = System.Windows.Forms.Cursors.Hand;
            this.guna2CustomCheckBox_save.ForeColor = System.Drawing.Color.Transparent;
            this.guna2CustomCheckBox_save.Location = new System.Drawing.Point(68, 356);
            this.guna2CustomCheckBox_save.Name = "guna2CustomCheckBox_save";
            this.guna2CustomCheckBox_save.ShadowDecoration.BorderRadius = 3;
            this.guna2CustomCheckBox_save.ShadowDecoration.Color = System.Drawing.Color.White;
            this.guna2CustomCheckBox_save.Size = new System.Drawing.Size(20, 20);
            this.guna2CustomCheckBox_save.TabIndex = 12;
            this.guna2CustomCheckBox_save.Text = "Remember Me";
            this.guna2CustomCheckBox_save.UncheckedState.BorderColor = System.Drawing.Color.White;
            this.guna2CustomCheckBox_save.UncheckedState.BorderRadius = 3;
            this.guna2CustomCheckBox_save.UncheckedState.BorderThickness = 1;
            this.guna2CustomCheckBox_save.UncheckedState.FillColor = System.Drawing.Color.Transparent;
            this.guna2CustomCheckBox_save.UseTransparentBackground = true;
            this.guna2CustomCheckBox_save.Click += new System.EventHandler(this.guna2CustomCheckBox_save_Click);
            // 
            // pictureBox1_show_password
            // 
            this.pictureBox1_show_password.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(87)))), ((int)(((byte)(205)))));
            this.pictureBox1_show_password.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox1_show_password.Image = global::ASSY3.Properties.Resources.hide1;
            this.pictureBox1_show_password.Location = new System.Drawing.Point(311, 309);
            this.pictureBox1_show_password.Name = "pictureBox1_show_password";
            this.pictureBox1_show_password.Size = new System.Drawing.Size(25, 25);
            this.pictureBox1_show_password.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1_show_password.TabIndex = 11;
            this.pictureBox1_show_password.TabStop = false;
            this.pictureBox1_show_password.Click += new System.EventHandler(this.pictureBox1_show_password_Click);
            // 
            // guna2Button_login
            // 
            this.guna2Button_login.Animated = true;
            this.guna2Button_login.AutoRoundedCorners = true;
            this.guna2Button_login.BackColor = System.Drawing.Color.Transparent;
            this.guna2Button_login.BorderColor = System.Drawing.Color.White;
            this.guna2Button_login.BorderRadius = 24;
            this.guna2Button_login.BorderThickness = 1;
            this.guna2Button_login.Cursor = System.Windows.Forms.Cursors.Hand;
            this.guna2Button_login.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button_login.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button_login.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button_login.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button_login.FillColor = System.Drawing.Color.Transparent;
            this.guna2Button_login.Font = new System.Drawing.Font("AKbalthom Kbach", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button_login.ForeColor = System.Drawing.Color.White;
            this.guna2Button_login.ImageSize = new System.Drawing.Size(15, 15);
            this.guna2Button_login.Location = new System.Drawing.Point(151, 400);
            this.guna2Button_login.Name = "guna2Button_login";
            this.guna2Button_login.Size = new System.Drawing.Size(114, 50);
            this.guna2Button_login.TabIndex = 10;
            this.guna2Button_login.Text = "Login";
            this.guna2Button_login.UseTransparentBackground = true;
            this.guna2Button_login.Click += new System.EventHandler(this.guna2Button_login_Click);
            // 
            // guna2TextBox1_password
            // 
            this.guna2TextBox1_password.BackColor = System.Drawing.Color.Transparent;
            this.guna2TextBox1_password.BorderRadius = 8;
            this.guna2TextBox1_password.Cursor = System.Windows.Forms.Cursors.Hand;
            this.guna2TextBox1_password.DefaultText = "";
            this.guna2TextBox1_password.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.guna2TextBox1_password.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.guna2TextBox1_password.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.guna2TextBox1_password.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.guna2TextBox1_password.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(87)))), ((int)(((byte)(205)))));
            this.guna2TextBox1_password.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.guna2TextBox1_password.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.guna2TextBox1_password.ForeColor = System.Drawing.Color.White;
            this.guna2TextBox1_password.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.guna2TextBox1_password.IconLeft = global::ASSY3.Properties.Resources.password;
            this.guna2TextBox1_password.IconLeftOffset = new System.Drawing.Point(5, 0);
            this.guna2TextBox1_password.IconLeftSize = new System.Drawing.Size(21, 21);
            this.guna2TextBox1_password.Location = new System.Drawing.Point(65, 299);
            this.guna2TextBox1_password.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.guna2TextBox1_password.Name = "guna2TextBox1_password";
            this.guna2TextBox1_password.PasswordChar = '\0';
            this.guna2TextBox1_password.PlaceholderText = "Password";
            this.guna2TextBox1_password.SelectedText = "";
            this.guna2TextBox1_password.Size = new System.Drawing.Size(280, 43);
            this.guna2TextBox1_password.TabIndex = 7;
            // 
            // guna2TextBox1_username
            // 
            this.guna2TextBox1_username.BackColor = System.Drawing.Color.Transparent;
            this.guna2TextBox1_username.BorderRadius = 8;
            this.guna2TextBox1_username.Cursor = System.Windows.Forms.Cursors.Hand;
            this.guna2TextBox1_username.DefaultText = "";
            this.guna2TextBox1_username.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.guna2TextBox1_username.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.guna2TextBox1_username.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.guna2TextBox1_username.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.guna2TextBox1_username.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(87)))), ((int)(((byte)(205)))));
            this.guna2TextBox1_username.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.guna2TextBox1_username.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.guna2TextBox1_username.ForeColor = System.Drawing.Color.White;
            this.guna2TextBox1_username.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.guna2TextBox1_username.IconLeft = global::ASSY3.Properties.Resources.usernsme;
            this.guna2TextBox1_username.IconLeftOffset = new System.Drawing.Point(5, 0);
            this.guna2TextBox1_username.IconLeftSize = new System.Drawing.Size(21, 21);
            this.guna2TextBox1_username.Location = new System.Drawing.Point(65, 211);
            this.guna2TextBox1_username.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.guna2TextBox1_username.Name = "guna2TextBox1_username";
            this.guna2TextBox1_username.PasswordChar = '\0';
            this.guna2TextBox1_username.PlaceholderText = "Username";
            this.guna2TextBox1_username.SelectedText = "";
            this.guna2TextBox1_username.Size = new System.Drawing.Size(280, 43);
            this.guna2TextBox1_username.TabIndex = 6;
            // 
            // bunifuProgressBar1
            // 
            this.bunifuProgressBar1.AllowAnimations = false;
            this.bunifuProgressBar1.Animation = 0;
            this.bunifuProgressBar1.AnimationSpeed = 220;
            this.bunifuProgressBar1.AnimationStep = 10;
            this.bunifuProgressBar1.BackColor = System.Drawing.Color.Transparent;
            this.bunifuProgressBar1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("bunifuProgressBar1.BackgroundImage")));
            this.bunifuProgressBar1.BorderColor = System.Drawing.Color.Transparent;
            this.bunifuProgressBar1.BorderRadius = 9;
            this.bunifuProgressBar1.BorderThickness = 1;
            this.bunifuProgressBar1.Location = new System.Drawing.Point(0, -4);
            this.bunifuProgressBar1.Maximum = 100;
            this.bunifuProgressBar1.MaximumValue = 100;
            this.bunifuProgressBar1.Minimum = 0;
            this.bunifuProgressBar1.MinimumValue = 0;
            this.bunifuProgressBar1.Name = "bunifuProgressBar1";
            this.bunifuProgressBar1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.bunifuProgressBar1.ProgressBackColor = System.Drawing.Color.Transparent;
            this.bunifuProgressBar1.ProgressColorLeft = System.Drawing.Color.DodgerBlue;
            this.bunifuProgressBar1.ProgressColorRight = System.Drawing.Color.DodgerBlue;
            this.bunifuProgressBar1.Size = new System.Drawing.Size(410, 15);
            this.bunifuProgressBar1.TabIndex = 5;
            this.bunifuProgressBar1.Value = 1;
            this.bunifuProgressBar1.ValueByTransition = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("AKbalthom Seoul", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.Control;
            this.label2.Location = new System.Drawing.Point(93, 355);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 24);
            this.label2.TabIndex = 1;
            this.label2.Text = "Remember Me";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Algerian", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(160, 148);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 31);
            this.label1.TabIndex = 1;
            this.label1.Text = "Login";
            // 
            // bunifuPictureBox1
            // 
            this.bunifuPictureBox1.AllowFocused = false;
            this.bunifuPictureBox1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.bunifuPictureBox1.AutoSizeHeight = true;
            this.bunifuPictureBox1.BorderRadius = 60;
            this.bunifuPictureBox1.Image = global::ASSY3.Properties.Resources.User_login;
            this.bunifuPictureBox1.IsCircle = false;
            this.bunifuPictureBox1.Location = new System.Drawing.Point(145, 23);
            this.bunifuPictureBox1.Name = "bunifuPictureBox1";
            this.bunifuPictureBox1.Size = new System.Drawing.Size(120, 120);
            this.bunifuPictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.bunifuPictureBox1.TabIndex = 0;
            this.bunifuPictureBox1.TabStop = false;
            this.bunifuPictureBox1.Type = Bunifu.UI.WinForms.BunifuPictureBox.Types.Circle;
            // 
            // frmlogin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(410, 520);
            this.Controls.Add(this.bunifuGradientPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmlogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmlogin";
            this.bunifuGradientPanel1.ResumeLayout(false);
            this.bunifuGradientPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1_show_password)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bunifuPictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Bunifu.UI.WinForms.BunifuGradientPanel bunifuGradientPanel1;
        private Bunifu.Framework.UI.BunifuElipse bunifuElipse1;
        private Bunifu.UI.WinForms.BunifuPictureBox bunifuPictureBox1;
        private System.Windows.Forms.Label label1;
        private Bunifu.UI.WinForms.BunifuProgressBar bunifuProgressBar1;
        private System.Windows.Forms.Timer timer1;
        private Guna.UI2.WinForms.Guna2MessageDialog Message_Enter;
        private Guna.UI2.WinForms.Guna2MessageDialog Message_Connecting_MySql;
        private Guna.UI2.WinForms.Guna2MessageDialog Message_User_Pass;
        private Guna.UI2.WinForms.Guna2MessageDialog Message_Success;
        private Guna.UI2.WinForms.Guna2TextBox guna2TextBox1_username;
        private Guna.UI2.WinForms.Guna2TextBox guna2TextBox1_password;
        private Bunifu.UI.WinForms.BunifuLoader bunifuLoader1;
        private Guna.UI2.WinForms.Guna2Button guna2Button_login;
        private System.Windows.Forms.PictureBox pictureBox1_show_password;
        private Guna.UI2.WinForms.Guna2CustomCheckBox guna2CustomCheckBox_save;
        private System.Windows.Forms.Label label2;
    }
}