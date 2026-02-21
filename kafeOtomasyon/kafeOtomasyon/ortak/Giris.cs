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
    public partial class Giris : Form
    {
        MySqlConnection baglanti;
        MySqlDataReader dataoku;
        MySqlCommand sqlkomut;
        public Giris()
        {
            InitializeComponent();
        }

       

        private void button1_Click(object sender, EventArgs e)
        {
            string connStr = "Server=localhost;Database=kullanicilar;Uid=root;Pwd=123456;";

            try
            {


                MySqlConnection baglanti = new MySqlConnection(connStr);

                baglanti.Open();

               
                    string query = "SELECT * FROM kayitlar WHERE telno=@telno AND sifre = @sifre";
                    sqlkomut = new MySqlCommand(query, baglanti);
                    sqlkomut.Parameters.AddWithValue("@telno", txt_telefoNo.Text);
                    sqlkomut.Parameters.AddWithValue("@sifre", txt_sifre.Text);

                   
                   MySqlDataReader dataoku = sqlkomut.ExecuteReader();

                    if (dataoku.HasRows) 
                    {
                        MessageBox.Show("Giriş Başarılı", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Information);

                      
                        Üyegirisyapmis uyg = new Üyegirisyapmis();
                        uyg.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Giriş Başarısız. Telefon numarası veya şifre yanlış.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    dataoku.Close(); 
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı hatası: " + ex.Message);
            }

        }

   
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (txt_sifre.PasswordChar == '•')
            {
                txt_sifre.PasswordChar = '\0'; // Normale dönduruyr
            }
            else
            {
                txt_sifre.PasswordChar = '•';
            }
        }
    }
}
