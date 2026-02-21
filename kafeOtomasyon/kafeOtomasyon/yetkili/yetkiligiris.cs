using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
namespace kafeOtomasyon
{
    public partial class yetkiligiris : Form
    {


        MySqlConnection baglanti;
        MySqlDataReader dataoku;
        MySqlCommand sqlkomut;
        public yetkiligiris()
        {
            InitializeComponent();

        }

       

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (txtYetkiliparola.PasswordChar == '•')
            {
                txtYetkiliparola.PasswordChar = '\0';
            }
            else
            {
                txtYetkiliparola.PasswordChar = '•';
            }
        }

        private void btnYetkiligiris_Click_1(object sender, EventArgs e)
        {
            string connStr = "Server=localhost;Database=kullanicilar;Uid=root;Pwd=123456;";

            try
            {

                MySqlConnection baglanti = new MySqlConnection(connStr);

                baglanti.Open();

             
                string query = "SELECT * FROM yetkililer WHERE id = @id AND tcno = @tcno AND telno = @telno";
                sqlkomut = new MySqlCommand(query, baglanti);

              
                sqlkomut.Parameters.AddWithValue("@id", txtİşcinumarası.Text);
                sqlkomut.Parameters.AddWithValue("@tcno", txtTCNO.Text);
                sqlkomut.Parameters.AddWithValue("@telno", txtYetkiliparola.Text);

              
                dataoku = sqlkomut.ExecuteReader();

                if (dataoku.HasRows) // has rows data varmı bak bakalım giibisinden bişiymiş kontrol ediyor bilgileri aynı verileri eşleyip bakıyor işte varmı böyle biri zor oldu anlaması ilkbaşta
                {
                    MessageBox.Show("Giriş Başarılı", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    yetkili yetkiliyim = new yetkili();
                    yetkiliyim.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Giriş Başarısız. Bilgiler Yanlış, Lütfen Doğru Giriniz.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
             
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı hatası: " + ex.Message);
            }
        }
    }
}
