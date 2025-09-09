using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLBH
{
    public partial class frmHello : Form
    {
        public frmHello()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            lblHello.Text = "Hello, Chao mung ban den vơi C# ";
        }

        private void btnHide_Click(object sender, EventArgs e)
        {
            lblHello.Text = "Giao dien chao mung";
        }

        private void lblHello_Click(object sender, EventArgs e)
        {

        }
    }
}
