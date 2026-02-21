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

namespace kafeOtomasyon
{
    public partial class kartbilgi : Form
    {
        public kartbilgi()
        {
            InitializeComponent();
        }
        string connStr = "Server=localhost;Database=kullanicilar;Uid=root;Pwd=123456;";
        private void btnKartkayıt_Click(object sender, EventArgs e)
        {
          
            MySqlConnection baglanti = new MySqlConnection(connStr);
            try
            {
                baglanti.Open();
                string query = "INSERT INTO kart_bilgileri (kart_no, son_kullanma,ad_soyad, cvv) VALUES (@kart_no,@skt,@adsoyad,@cvv)";
                MySqlCommand cmd = new MySqlCommand(query, baglanti);
                cmd.Parameters.AddWithValue("@kart_no", txtKartNo.Text);
                cmd.Parameters.AddWithValue("@skt", txtSKT.Text);
                cmd.Parameters.AddWithValue("@adsoyad", txtAdSoyad.Text);
                cmd.Parameters.AddWithValue("@cvv", txtCVV.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Kart bilgileri kaydedildi.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}
