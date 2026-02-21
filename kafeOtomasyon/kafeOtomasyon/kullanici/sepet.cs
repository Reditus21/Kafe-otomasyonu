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
    public partial class sepet : Form
    {
        string conString = "Server=localhost;Database=kullanicilar;Uid=root;Pwd=123456;";
        MySqlConnection baglanti;
        int toplamFiyat;

        public sepet()
        {
            InitializeComponent();
            baglanti = new MySqlConnection(conString);

        }

        string masa = "";
        kartbilgi kart = new kartbilgi();

        private void btnSiparişver_Click(object sender, EventArgs e)
        {
            if (cmbOdeme.Text == "")
            {
                MessageBox.Show("Lütfen ödeme yöntemi seçin!");
                btnSiparişver.Enabled = false;
                return;
            }
            else
            {
                try
                {
                       if (baglanti.State == ConnectionState.Closed)//eger baglantı kapalı ise açmayaaa yarıyor
                     {
                        baglanti.Open();

                        foreach (var item in lstSepet.Items)
                        {
                            string kayit = "INSERT INTO sepet (ad_soyad, telno, siparisbilgileri, masa, kullanicisiparistoplamfiyati,odemeyontemi) VALUES (@adsoyad, @telno, @siparisbilgileri, @masa, @kullanicisiparistoplamfiyati,@odemeyontemi)";
                            MySqlCommand komut = new MySqlCommand(kayit, baglanti);

                            komut.Parameters.AddWithValue("@adsoyad", adsoyadSepet.Text);
                            komut.Parameters.AddWithValue("@telno", telnoSepet.Text);
                            komut.Parameters.AddWithValue("@masa", masa);
                            komut.Parameters.AddWithValue("@siparisbilgileri", item.ToString());
                            komut.Parameters.AddWithValue("@kullanicisiparistoplamfiyati", lblToplamfiyat.Text);
                            komut.Parameters.AddWithValue("@odemeyontemi", cmbOdeme.Text);

                            komut.ExecuteNonQuery();
                        }

                        baglanti.Close();

                        stokdus();

                        MessageBox.Show("Tüm siparişler başarıyla kaydedildi.");
                        this.Close();
                    }
                }
                catch (Exception hata)
                {
                    MessageBox.Show("Hata: " + hata.Message);
                }
            }


        }

        private void stokdus()
        {
            string connStr = "server=localhost;user=root;database=kullanicilar;password=123456;";
            MySqlConnection baglanti = new MySqlConnection(connStr);

            baglanti.Open();

            foreach (string satir in lstSepet.Items)
            {
                string[] parca = satir.Split('x');
                if (parca.Length < 2) 
                    continue;

                int adet = int.Parse(parca[0].Trim());
                string urunAdi = parca[1].Split('-')[0].Trim();

                string stokSorgu = "SELECT stokadedi FROM stok WHERE urun_adi = @urunAdi";
                MySqlCommand stokCmd = new MySqlCommand(stokSorgu, baglanti);
                stokCmd.Parameters.AddWithValue("@urunAdi", urunAdi);
                object sonuc = stokCmd.ExecuteScalar();

                if (sonuc == null) 
                    continue;

                int stok = Convert.ToInt32(sonuc);
                if (stok < adet)
                    continue;

                string guncelle = "UPDATE stok SET stokadedi = stokadedi - @adet WHERE urun_adi = @urunAdi";
                MySqlCommand guncelleCmd = new MySqlCommand(guncelle, baglanti);
                guncelleCmd.Parameters.AddWithValue("@adet", adet);
                guncelleCmd.Parameters.AddWithValue("@urunAdi", urunAdi);
                guncelleCmd.ExecuteNonQuery();
            }

            MessageBox.Show("Satın alma başarılı!");
            lstSepet.Items.Clear();
            lblToplamfiyat.Text = "0";
            toplamFiyat = 0;
        }









        private void btn_masa1_Click(object sender, EventArgs e)
        {
            masa = masasec("Masa1");
        }

        private string masasec(string masaadi)
        {
            pnlmasalar.Visible = false;
            lstSepet.Visible = true;
            adsoyadSepet.Visible = true;
            telnoSepet.Visible = true;
            btnSiparişver.Visible = true;
            btnSil.Visible = true;
            lbladsyoad.Visible = true;
            lbltelno.Visible = true;
            lblToplamfiyat.Visible = true;
            lblToplamtxt.Visible = true;
            MessageBox.Show(masaadi + "   " + " rezerve edildi. En yakın sürede siparişiniz hazırlanacak.", "Bilgilendirme", MessageBoxButtons.OK, MessageBoxIcon.Information
 );

            return masaadi;
        }

        private void sepet_Load(object sender, EventArgs e)
        {
            ;
            lstSepet.Visible = false;
            adsoyadSepet.Visible = false;
            telnoSepet.Visible = false;
            btnSiparişver.Visible = false;
            btnSil.Visible = false;
            lbladsyoad.Visible = false;
            lbltelno.Visible = false;
            lblToplamfiyat.Visible = false;
            lblToplamtxt.Visible = false;
        }
        private void cmbOdeme_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbOdeme.SelectedItem != null && cmbOdeme.SelectedItem.ToString() == "Kredi Kartı")
            {
                kart.ShowDialog();

            }
        }

        private void btn_masa2_Click(object sender, EventArgs e)
        {
            masa = masasec("Masa2");
        }

        private void btn_masa3_Click(object sender, EventArgs e)
        {
            masa = masasec("Masa3");
        }

        private void btn_masa4_Click(object sender, EventArgs e)
        {
            masa = masasec("Masa4");
        }

        private void btn_masa5_Click(object sender, EventArgs e)
        {
            masa = masasec("Masa5");
        }

        private void btn_masa6_Click(object sender, EventArgs e)
        {
            masa = masasec("Masa6");
        }

        private void btn_masa7_Click(object sender, EventArgs e)
        {
            masa = masasec("Masa7");
        }

        private void btn_masa8_Click(object sender, EventArgs e)
        {
            masa = masasec("Masa8");
        }

        private void btn_masa9_Click(object sender, EventArgs e)
        {
            masa = masasec("Masa9");
        }

        private void btn_masa10_Click(object sender, EventArgs e)
        {
            masa = masasec("Masa10");
        }

        private void cmbOdeme_SelectedIndexChanged_1(object sender, EventArgs e)
        {


            if (cmbOdeme.SelectedItem != null && cmbOdeme.SelectedItem.ToString() == "Kredi Kartı")
            {
                kart.ShowDialog();

            }

        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            var secilenler = lstSepet.SelectedItems.Cast<object>().ToList();
            foreach (var item in secilenler)
            {
                lstSepet.Items.Remove(item);
            }
        }
    }
}


    

   











