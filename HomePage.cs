using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LoginPageForms
{
    public partial class HomePage : Form
    {
        private Form currentChildForm;      
        private Panel leftBorderBtn;
        public HomePage()
        {
            InitializeComponent();
        }
        private void OpenChildForm(Form childForm)
        {
            if (currentChildForm != null)
            {
                currentChildForm.Close();
            }
            currentChildForm = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlDesk.Controls.Add(childForm);
            pnlDesk.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            lblTitleChildFrom.Text = childForm.Text;
        }
        private void Reset()
        {  
            lblTitleChildFrom.Text = "Anasayfa";       

        }
        private void btnAccount_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Forms.Account());

        }

        private void pctBx_Click(object sender, EventArgs e)
        {
            if (currentChildForm != null)
            {
                currentChildForm.Close();
            }
            Reset();
        }

        private void btnOprt1_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Forms.Operation1());
        }

        private void btnOprt2_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Forms.Operation2());
        }

        private void btnOprt3_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Forms.Operation3());
        }

     
       

        private void HomePage_Load(object sender, EventArgs e)
        {
            timerclock.Start();
        }

        private void timerclock_Tick(object sender, EventArgs e)
        {

            string saat = DateTime.Now.ToString("HH:mm:ss");
            string tarih = DateTime.Now.ToString("dddd, dd MMMM yyyy");

            lblclock.Text = $"{tarih}  {saat}";

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Login  login = new Login();
            login.Show();
            this.Close();

        }
    }
}
