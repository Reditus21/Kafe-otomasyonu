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
    public partial class kayitform : Form
    {
        string conString = "Server=localhost;Database=kullanicilar;Uid=root;Pwd=123456;";

        MySqlConnection baglanti;

        public kayitform()
        {
            InitializeComponent();
            baglanti = new MySqlConnection(conString);
        }

        private void btn_kayit_Click(object sender, EventArgs e)
        {
            try
            {
                if (baglanti.State == ConnectionState.Closed)
                {
                    baglanti.Open();

                    string kayitqurysi = "INSERT INTO kayitlar (ad_soyad, telno, sifre, email) VALUES (@adsoyad, @telno, @sifre, @gmail)";

                    MySqlCommand komut = new MySqlCommand(kayitqurysi, baglanti);
                    komut.Parameters.AddWithValue("@adsoyad", txt_adsoyad.Text);
                    komut.Parameters.AddWithValue("@telno", txt_telno.Text);
                    komut.Parameters.AddWithValue("@sifre", txt_sifre.Text);
                    komut.Parameters.AddWithValue("@gmail", txt_email.Text);

                    int sonuc = komut.ExecuteNonQuery();
                    baglanti.Close();

                    MessageBox.Show("Kayıt Başarılı");
                    this.Close();
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Hata: " + hata.Message);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (txt_sifre.PasswordChar == '•')
            {
                txt_sifre.PasswordChar = '\0';
            }
            else
            {
                txt_sifre.PasswordChar = '•';
            }
        }
      
    }
}


