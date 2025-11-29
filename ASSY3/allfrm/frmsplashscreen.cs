using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ASSY3.allfrm
{
    public partial class frmsplashscreen : Form
    {
        public frmsplashscreen()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            bunifuProgressBar1.Value += 1;

            if (bunifuProgressBar1.Value >= bunifuProgressBar1.Maximum)
            {
                timer1.Stop();
                frmlogin Login = new frmlogin();
                Login.Show();
                this.Hide();
            }
        }
    }
}
