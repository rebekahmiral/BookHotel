using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace BookHotel
{
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();
            RoundPanel(SignUpPanel, 30);
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    private void RoundPanel(Panel panel, int radius)
        {
        GraphicsPath path = new GraphicsPath();

        path.AddArc(0, 0, radius, radius, 180, 90);
        path.AddArc(panel.Width - radius, 0, radius, radius, 270, 90);
        path.AddArc(panel.Width - radius, panel.Height - radius, radius, radius, 0, 90);
        path.AddArc(0, panel.Height - radius, radius, radius, 90, 90);

        path.CloseFigure();
        panel.Region = new Region(path);
        }

        private void SignUp_Load(object sender, EventArgs e)
        {
            SignupButton.FlatStyle = FlatStyle.Flat;
            SignupButton.FlatAppearance.BorderSize = 0;

            SignupButton.BackColor = Color.FromArgb(220, 38, 38);
            SignupButton.ForeColor = Color.White;
        }

        private void LoginLabel_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }

        private void SignupButton_Click(object sender, EventArgs e)
        {
            Homepage hp = new Homepage();
            hp.Show();
            this.Close();
        }
    }
}
