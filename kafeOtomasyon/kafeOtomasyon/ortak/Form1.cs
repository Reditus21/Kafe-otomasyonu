using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kafeOtomasyon
{
    public partial class girisform : Form
    {
        public girisform()
        {
            InitializeComponent();
        }
       
        
        

        private void btnKayit_Click(object sender, EventArgs e)
        {
            kayitform kayitfrm = new kayitform();
            kayitfrm.ShowDialog();
            
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            
            Giris girisfrm = new Giris();
            girisfrm.Show();
            this.Hide();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sadece Yetkili Ve Personeller Giriş Yapabilir!!","UYARI!",MessageBoxButtons.OKCancel,MessageBoxIcon.Warning);
            yetkiligiris yetkiligiris = new yetkiligiris();
            yetkiligiris.Show();
            this.Hide();
        }
    }
}
