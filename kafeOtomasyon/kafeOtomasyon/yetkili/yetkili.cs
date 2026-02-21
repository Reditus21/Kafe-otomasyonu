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
    public partial class yetkili : Form
    {

        public yetkili()
        {
            InitializeComponent();
        }

       
            string connStr = "Server=localhost;Database=kullanicilar;Uid=root;Pwd=123456;";
        // 551 074 25 38 /111/1
        private void yetkili_Load(object sender, EventArgs e)
        {

            MySqlConnection baglanti = new MySqlConnection(connStr);

            try
                {
                    
                    string query = "SELECT id as 'ID Numarası', ad_soyad as 'Adı Soyadı', telno as 'Telefon Numarası' FROM yetkililer";
                    MySqlDataAdapter da = new MySqlDataAdapter(query, baglanti); // data adapterı ben kamyon gibi ögrendim sorguyu yani queryi alıyor ve taşıyor genelde datagridde kulanıcamm
                    DataTable dt = new DataTable();
                    da.Fill(dt); // kamyondaki(data adapterdki) verileri data tabela yani dtye yerleştiriyor 
                    datagridİsciler.DataSource = dt;// datasource verileri göstermeye yarıyor ögrenmesi zor oldu
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veriler yüklenemedi: " + ex.Message);
                }
            try
            {
                string sorgu = "Select Sum(kullanicisiparistoplamfiyati) from sepet";
                MySqlCommand komut=new MySqlCommand(sorgu, baglanti);
                baglanti.Open();
                 komut.ExecuteScalar();
                lblCiro.Text = komut.ExecuteScalar().ToString();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

                stokyukle();
                sepetiyukle();
            }
        

     

        void sepetiyukle()
        {
            MySqlConnection baglanti = new MySqlConnection(connStr);
            
                try
                {
                    baglanti.Open();    
                    string query = "SELECT id as 'Ürün Numarası', ad_soyad as 'Sipariş Veren Adı Soyadı', telno as 'Telefon Numarası', siparisbilgileri as 'Sipariş Bilgileri', masa as 'Masa', odemeyontemi as 'Ödeme Yöntemi' ,durum as 'Durum', kullanicisiparistoplamfiyati as 'Toplam fiyat' FROM sepet ORDER BY id asc";
                    MySqlDataAdapter da = new MySqlDataAdapter(query, baglanti); //dataadapter kamyon görevi utunuluyor 
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    datagrdSiparis.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Sepet verileri yüklenirken hata: " + ex.Message);
                }
            
        }

        private void stokyukle()
        {
            MySqlConnection baglanti = new MySqlConnection(connStr);

            try
            {
                baglanti.Open();
                string query = "SELECT * FROM stok";
                MySqlDataAdapter da = new MySqlDataAdapter(query, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridStok.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Stok verileri yüklenirken hata: " + ex.Message);
            }


        }

        private void btnisciGuncelle_Click(object sender, EventArgs e)
        {

            int id = Convert.ToInt32(datagridİsciler.CurrentRow.Cells["ID Numarası"].Value);
            string adSoyad = txtAdSoyadguncelle.Text;
            string telno = txtTelnoGuncelle.Text;

            MySqlConnection baglanti = new MySqlConnection(connStr);
            
                try
                {
                    baglanti.Open();
                    string query = "UPDATE yetkililer SET ad_soyad = @adsoyad, telno = @telno WHERE id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, baglanti);
                    cmd.Parameters.AddWithValue("@adsoyad", adSoyad);
                    cmd.Parameters.AddWithValue("@telno", telno);
                    cmd.Parameters.AddWithValue("@id", id);

                    int sonuc = cmd.ExecuteNonQuery();
                    if (sonuc > 0)
                    {
                        MessageBox.Show("Çalışan bilgileri güncellendi.");
                        VerileriYukle();
                    }
                    else
                    {
                        MessageBox.Show("Güncelleme başarısız.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            
        }
        private void VerileriYukle()
        {
            MySqlConnection baglanti = new MySqlConnection(connStr);
            try
            {
                baglanti.Open();
                string query = "SELECT id as 'ID Numarası', ad_soyad as 'Adı Soyadı', telno as 'Telefon Numarası' FROM yetkililer";
                MySqlDataAdapter da = new MySqlDataAdapter(query, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);
                datagridİsciler.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenemedi: " + ex.Message);
            }
            finally
            {
                if (baglanti.State == ConnectionState.Open)
                    baglanti.Close();
            }
        }

        private void tab_siparisler_Click(object sender, EventArgs e)
        {
            MySqlConnection baglanti = new MySqlConnection(connStr);
            
                stokyukle();

        }

        private void btnOnay_Click_1(object sender, EventArgs e)
        {
            if (datagrdSiparis.CurrentRow == null)
            {
                MessageBox.Show("Lütfen bir sipariş seçin.");
                return;
            }

            int id = Convert.ToInt32(datagrdSiparis.CurrentRow.Cells["Ürün Numarası"].Value);
            MySqlConnection baglanti = new MySqlConnection(connStr);
            
                try
                {
                    baglanti.Open();
                    string query = "UPDATE sepet SET durum = 'Sipariş Hazırlandı' WHERE id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, baglanti);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    datagrdSiparis.CurrentRow.Cells["durum"].Value = "hazırlanıyor";
                    MessageBox.Show("Sipariş 'hazırlanıyor' durumuna geçti.");
                sepetiyukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }

            
        }

        private void dataGridStok_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
              DataGridViewRow satir = dataGridStok.Rows[e.RowIndex];// e dedigi şey şu yukardaki parametrenin içindeki eventargs yazısından sonra gelen yer
                  txtstokİd.Text = satir.Cells["id"].Value.ToString();
                txtstokUrun.Text = satir.Cells["urun_adi"].Value.ToString();
                txtstokAdet.Text = satir.Cells["stokadedi"].Value.ToString();
            }
        }

        private void btnStokguncelle_Click(object sender, EventArgs e)
        {


            MySqlConnection baglanti= new MySqlConnection(connStr); 
            {
                int id = Convert.ToInt32(txtstokİd.Text);
                string urunAdi = txtstokUrun.Text;
                int adet = Convert.ToInt32(txtstokAdet.Text);

                    try
                    {
                        baglanti.Open();
                        string query = "UPDATE stok SET urun_adi = @urunAdi, stokadedi = @stokadedi WHERE id = @id";
                          MySqlCommand cmd = new MySqlCommand(query, baglanti);
                        cmd.Parameters.AddWithValue("@urunAdi", urunAdi);
                          cmd.Parameters.AddWithValue("@stokadedi", adet);
                        cmd.Parameters.AddWithValue("@id", id);

                        int sonuc = cmd.ExecuteNonQuery();
                        if (sonuc > 0)
                        {
                            MessageBox.Show("Stok başarıyla güncellendi!");
                            stokyukle();
                        }
                        else
                        {
                            MessageBox.Show("Güncelleme yapılamadı.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Hata oluştu: " + ex.Message);
                    }
                }
        }

       
    }
}