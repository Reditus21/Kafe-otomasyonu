using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kafeOtomasyon
{
    public partial class yuklenme : Form
    {
        public yuklenme()
        {
            InitializeComponent();
        }

        private void yuklenme_Load(object sender, EventArgs e)
        {
          timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (progressBar1.Value < 100)
            {
                progressBar1.Value += 10;
            }
            else
            {
                timer1.Enabled = false;
                girisform frm = new girisform();
                frm.Show();
                this.Hide();
            }
        }
    }
}
