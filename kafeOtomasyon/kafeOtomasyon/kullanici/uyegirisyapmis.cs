using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace kafeOtomasyon
{

    public partial class Üyegirisyapmis : Form
    {
        sepet sepetForm;
        sayilar sayilar = new sayilar();

        public int toplamFiyat1 = 0;
        public Üyegirisyapmis()
        {
            InitializeComponent();
        }

        private void Üyegirisyapmis_Load(object sender, EventArgs e)
        {
            pnlkahve.Visible = false;
            pnlSogukkhve.Visible = true;
            pnlsıcakicecek.Visible = false;
            
            label55.Text = sayilar.sayi1.ToString(); 
        }

        private void button31_Click(object sender, EventArgs e) 
        {
            sayilar.sayi1--;
            if (sayilar.sayi1 < 1)
                sayilar.sayi1 = 1;

            label55.Text = sayilar.sayi1.ToString();
        }

        private void button32_Click(object sender, EventArgs e) 
        {


            sayilar.sayi1++;
            label55.Text = sayilar.sayi1.ToString();
        }

        private void btn_Americano_Click(object sender, EventArgs e)
        {
            
            SepeteEkle("Americano", sayilar.sayi1, 75); 
        }

        public void SepeteEkle(string urunAdi, int adet, int fiyat)
        {

            sepetForm = sepetForm ?? new sepet();


            if (adet <= 0)
            {
                MessageBox.Show("Lütfen geçerli bir adet girin.");
                return;
            }


            int toplam = adet * fiyat;


            string urunSatiri = $"{adet} x {urunAdi} - {fiyat}₺ = {toplam}₺";


            toplamFiyat1 += toplam;



            sepetForm.lstSepet.Items.Add(urunSatiri);
            sepetForm.lblToplamfiyat.Text = toplamFiyat1.ToString();    
         

            MessageBox.Show($"{urunAdi} sepete eklendi!");
        }



        private void button21_Click(object sender, EventArgs e)
        {
         
            SepeteEkle("Filtre Kahve", sayilar.sayi2, 65);
        }

        private void button30_Click(object sender, EventArgs e)
        {
            sepetForm = sepetForm ?? new sepet();
            sepetForm.lblToplamfiyat.Text = toplamFiyat1.ToString(); 
            sepetForm.Show();
            this.Hide();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            sayilar.sayi2++;
            label56.Text = sayilar.sayi2.ToString();

        }

        private void button20_Click(object sender, EventArgs e)
        {
            sayilar.sayi2--;
            if (sayilar.sayi2 < 1)
                sayilar.sayi2 = 1;
            label56.Text = sayilar.sayi2.ToString();
        }

        private void button24_Click(object sender, EventArgs e)
        {
           
            SepeteEkle("Machiato ", sayilar.sayi3, 70);
        }

        private void button22_Click(object sender, EventArgs e)
        {
            sayilar.sayi3++;
            label57.Text = sayilar.sayi3.ToString();
        }

        private void button23_Click(object sender, EventArgs e)
        {
            sayilar.sayi3--;
            if (sayilar.sayi3 < 1)
                sayilar.sayi3 = 1;
            label57.Text = sayilar.sayi3.ToString();
        }

        private void button34_Click(object sender, EventArgs e)
        {
           
            SepeteEkle("Cortado ", sayilar.sayi4, 65);
            
        }

        private void button33_Click(object sender, EventArgs e)
        {
            sayilar.sayi4--;
            if (sayilar.sayi4 < 1)
                sayilar.sayi4 = 1;
            label59.Text = sayilar.sayi4.ToString();

        }

        private void button26_Click(object sender, EventArgs e)
        {
            sayilar.sayi4++;
            label59.Text = sayilar.sayi4.ToString();
        }

        private void button37_Click(object sender, EventArgs e)
        {
          
            SepeteEkle("Espresso ", sayilar.sayi5, 65);
        }

        private void button35_Click(object sender, EventArgs e)
        {
            sayilar.sayi5++;
            label61.Text = sayilar.sayi5.ToString();
        }

        private void button36_Click(object sender, EventArgs e)
        {
            sayilar.sayi5--;
            if (sayilar.sayi5 < 1)
                sayilar.sayi5 = 1;
            label61.Text = sayilar.sayi5.ToString();
        }

        private void button40_Click(object sender, EventArgs e)
        {
           
            SepeteEkle("Mocha ", sayilar.sayi6, 90);
        }

        private void button39_Click(object sender, EventArgs e)
        {
            sayilar.sayi6--;
            if (sayilar.sayi6 < 1)
                sayilar.sayi6 = 1;
            label62.Text = sayilar.sayi6.ToString();
        }

        private void button38_Click(object sender, EventArgs e)
        {
            sayilar.sayi6++;
            label62.Text = sayilar.sayi6.ToString();
        }

        private void button43_Click(object sender, EventArgs e)
        {
            SepeteEkle("Latte ", sayilar.sayi7, 120);
        }

        private void button42_Click(object sender, EventArgs e)
        {
            sayilar.sayi7--;
            if (sayilar.sayi7 < 1)
                sayilar.sayi7 = 1;
            label63.Text = sayilar.sayi7.ToString();
        }

        private void button46_Click(object sender, EventArgs e)
        {
        
            SepeteEkle("Flat White", sayilar.sayi8, 85);
        }

        private void button45_Click(object sender, EventArgs e)
        {
            sayilar.sayi8--;
            if (sayilar.sayi8 < 1)
                sayilar.sayi8 = 1;
            label64.Text = sayilar.sayi8.ToString();
        }

        private void button44_Click(object sender, EventArgs e)
        {
            sayilar.sayi8++;
            label64.Text = sayilar.sayi8.ToString();
        }

        private void button41_Click(object sender, EventArgs e)
        {
            sayilar.sayi9++;
            label63.Text = sayilar.sayi9.ToString();
        }



        private void button2_Click(object sender, EventArgs e)
        {
            pnlSogukkhve.BringToFront();
            pnlSogukkhve.Visible = true;
            pnlkahve.Visible = false;
            pnlsıcakicecek.Visible = false;
            pnlTatlı.Visible = false;
            pnlFırın.Visible = false;
        }

        private void button29_Click(object sender, EventArgs e)
        {
            pnlkahve.Visible = true;
            pnlSogukkhve.Visible = false;
            pnlsıcakicecek.Visible = false;
            pnlTatlı.Visible = false;
            pnlFırın.Visible = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {

            pnlsıcakicecek.Visible = true;
            pnlSogukkhve.Visible = false;
            pnlkahve.Visible = false;
            pnlTatlı.Visible = false;
            pnlFırın.Visible = false;
        }

        private void btn_Frozenler_Click(object sender, EventArgs e)
        {
           
            SepeteEkle("Frozenler", sayilar.sayi10, 105);
        }

        private void frozenlereksi_Click(object sender, EventArgs e)
        {
            sayilar.sayi10--;
            if (sayilar.sayi10 < 1)
                sayilar.sayi10 = 1;
            label2.Text = sayilar.sayi10.ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            sayilar.sayi10++;
            label2.Text = sayilar.sayi10.ToString();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            sayilar.sayi11--;
            if (sayilar.sayi11 < 1)
                sayilar.sayi11 = 1;
            label3.Text = sayilar.sayi11.ToString();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            sayilar.sayi11++;
            label3.Text = sayilar.sayi11.ToString();
        }

        private void btn_FreshLime_Click(object sender, EventArgs e)
        {
           
            SepeteEkle("Fresh Lime", sayilar.sayi11, 65);
        }

        private void btn_Affogato_Click(object sender, EventArgs e)
        {
           
            SepeteEkle("Bubble Lime", sayilar.sayi12, 85);
        }
        

        private void btn_Frappe_Click(object sender, EventArgs e)
        {
            SepeteEkle("Frappe", sayilar.sayi13, 125);
        }

        private void button48_Click(object sender, EventArgs e)
        {
            sayilar.sayi13--;
            if (sayilar.sayi13 < 1)
                sayilar.sayi13 = 1;
            label19.Text = sayilar.sayi13.ToString();
        }

        private void button47_Click(object sender, EventArgs e)
        {
            sayilar.sayi13++;
            label19.Text = sayilar.sayi13.ToString();
        }

        private void btn_Freshberry_Click(object sender, EventArgs e)
        {
      
            SepeteEkle("Freshberry", sayilar.sayi14, 95);
        }

        private void button21_Click_1(object sender, EventArgs e)
        {
            sayilar.sayi14--;
            if (sayilar.sayi14 < 1)
                sayilar.sayi14 = 1;
            label14.Text = sayilar.sayi14.ToString();

        }

        private void button12_Click(object sender, EventArgs e)
        {
            sayilar.sayi14++;
            label14.Text = sayilar.sayi14.ToString();

        }

        private void btn_MilkShake_Click(object sender, EventArgs e)
        {
            SepeteEkle("Milk Shake", sayilar.sayi15, 110);
        }

        private void button54_Click(object sender, EventArgs e)
        {
            sayilar.sayi15--;
            if (sayilar.sayi15 < 1)
                sayilar.sayi15 = 1;
            label73.Text = sayilar.sayi15.ToString();
        }

        private void button53_Click(object sender, EventArgs e)
        {
            sayilar.sayi15++;
            label73.Text = sayilar.sayi15.ToString();
        }

        private void btn_İceLatte_Click(object sender, EventArgs e)
        {
           
            SepeteEkle("Dalgona", sayilar.sayi16, 110);
          
        }

        private void button52_Click(object sender, EventArgs e)
        {
            sayilar.sayi16--;
            if (sayilar.sayi16 < 1)
                sayilar.sayi16 = 1;
            label70.Text = sayilar.sayi16.ToString();
        }

        private void button51_Click(object sender, EventArgs e)
        {
            sayilar.sayi16++;
            label70.Text = sayilar.sayi16.ToString();
        }

        private void btn_Smoothie_Click(object sender, EventArgs e)
        {
           
            SepeteEkle("Smoothie", sayilar.sayi17, 105);
        }

        private void button50_Click(object sender, EventArgs e)
        {
            sayilar.sayi17--;
            if (sayilar.sayi17 < 1)
                sayilar.sayi17 = 1;
            label67.Text = sayilar.sayi17.ToString();
        }

        private void button49_Click(object sender, EventArgs e)
        {
            sayilar.sayi17++;
            label67.Text = sayilar.sayi17.ToString();
        }

        private void Trkahve_eksi_Click(object sender, EventArgs e)
        {
            sayilar.sayi19--;
            if (sayilar.sayi19 < 1)
                sayilar.sayi19 = 1;
            label4.Text = sayilar.sayi19.ToString();
        }

        private void Trkahve_artı_Click(object sender, EventArgs e)
        {
            sayilar.sayi19++;
            label4.Text = sayilar.sayi19.ToString();
        }

        private void btn_TürkKahve_Click(object sender, EventArgs e)
        {
           
            SepeteEkle("Türk Kahvesi", sayilar.sayi19, 50);
        }

        private void sıcaksüt_eksi_Click(object sender, EventArgs e)
        {
            sayilar.sayi20--;
            if (sayilar.sayi20 < 1)
                sayilar.sayi20 = 1;
            label5.Text = sayilar.sayi20.ToString();

        }

        private void button16_Click(object sender, EventArgs e)
        {
            sayilar.sayi20++;
            label5.Text = sayilar.sayi20.ToString();
        }

        private void btn_Sıcaksüt_Click(object sender, EventArgs e)
        {
            
            SepeteEkle("Sıcak Süt", sayilar.sayi20, 25);
        }

        private void bitkicay_eksi_Click(object sender, EventArgs e)
        {
            sayilar.sayi21--;
            if (sayilar.sayi21 < 1)
                sayilar.sayi21 = 1;
            label1.Text = sayilar.sayi21.ToString();
        }

        private void bitkicayı_artı_Click(object sender, EventArgs e)
        {
            sayilar.sayi21++;
            label1.Text = sayilar.sayi21.ToString();
        }

        private void btn_Bitkicayı_Click(object sender, EventArgs e)
        {
          
            SepeteEkle("Bitki Çayı", sayilar.sayi21, 65);
        }

        private void sıcaçikolata_eksi_Click(object sender, EventArgs e)
        {
            sayilar.sayi22--;
            if (sayilar.sayi22 < 1)
                sayilar.sayi22 = 1;
            label26.Text = sayilar.sayi22.ToString();
        }

        private void sıcakççikolata_artı_Click(object sender, EventArgs e)
        {
            sayilar.sayi22++;
            label26.Text = sayilar.sayi22.ToString();
        }

        private void btn_SıcakÇikolata_Click(object sender, EventArgs e)
        {
            SepeteEkle("Sıcak Çikolata", sayilar.sayi22, 90);
        }

        private void chaitealatte_eksi_Click(object sender, EventArgs e)
        {
            sayilar.sayi23--;
            if (sayilar.sayi23 < 1)
                sayilar.sayi23 = 1;
            label13.Text = sayilar.sayi23.ToString();
        }

        private void chaitealatte_artı_Click(object sender, EventArgs e)
        {
            sayilar.sayi23++;
            label13.Text = sayilar.sayi23.ToString();
        }

        private void btn_ChaiTeaLatte_Click(object sender, EventArgs e)
        {
            
            SepeteEkle("Chai Tea Latte", sayilar.sayi23, 90);
        }

        private void cay_eksi_Click(object sender, EventArgs e)
        {
            sayilar.sayi24--;
            if (sayilar.sayi24 < 1)
                sayilar.sayi24 = 1;
            label10.Text = sayilar.sayi24.ToString();
        }

        private void cay_artı_Click(object sender, EventArgs e)
        {
            sayilar.sayi24++;
            label10.Text = sayilar.sayi24.ToString();
        }

        private void Btn_çay_Click(object sender, EventArgs e)
        {
          
            SepeteEkle("Çay", sayilar.sayi24, 25);

        }

        private void btntatlı_Click(object sender, EventArgs e)
        {
            pnlTatlı.Visible = true;
            pnlSogukkhve.Visible = false;
            pnlkahve.Visible = false;
            pnlsıcakicecek.Visible = false;
            pnlFırın.Visible = false;

        }

        private void btn_Lotuscup_Click(object sender, EventArgs e)
        {
            SepeteEkle("Lotus Cup", sayilar.sayi25, 130);
        }

        private void pictureBox34_Click(object sender, EventArgs e)
        {
            panel11.BringToFront();
            if (panel11.Visible == false)
            {
                panel11.Visible = true;
            }
            else
            {
                panel11.Visible = false;
            }   
        }

        private void Lotuseksi_Click(object sender, EventArgs e)
        {
            sayilar.sayi25--;
            if (sayilar.sayi25 < 1)
                sayilar.sayi25 = 1;
            Lotuslbl.Text = sayilar.sayi25.ToString();
        }

     

        private void Lotus_artı_Click(object sender, EventArgs e)
        {
          sayilar.sayi25++;
           Lotuslbl.Text = sayilar.sayi25.ToString();
        }

   

        private void btn_tiramisu_Click(object sender, EventArgs e)
        {
            SepeteEkle("Tiramisu", sayilar.sayi26, 130);
        }

        private void Tiramisu_Eksi_Click(object sender, EventArgs e)
        {
            sayilar.sayi26--;
            if (sayilar.sayi26 < 1)
                sayilar.sayi26 = 1;
            Tiramisu_Eksi.Text = sayilar.sayi26.ToString();
        }

        private void Tiramisu_artı_Click(object sender, EventArgs e)
        {
            sayilar.sayi26++;
            lbltiramusu.Text = sayilar.sayi26.ToString();
        }

        private void btn_Sansebastian_Click(object sender, EventArgs e)
        {
            SepeteEkle("San Sebastian", sayilar.sayi27, 130);
        }

        private void Sansebastian_Eksi_Click(object sender, EventArgs e)
        {
            sayilar.sayi27--;
            if (sayilar.sayi27 < 1)
                sayilar.sayi27 = 1;
            Sansebastian_Eksi.Text = sayilar.sayi27.ToString();
        }

        private void Sansebastian_artı_Click(object sender, EventArgs e)
        {
           sayilar.sayi27++;
            lblsansabestian.Text = sayilar.sayi27.ToString();
        }

        private void btn_çikokurabiye_Click(object sender, EventArgs e)
        {
            SepeteEkle("Çikolata Kurabiye", sayilar.sayi28, 95);
        }

        private void çikokurabiye_Eksi_Click(object sender, EventArgs e)
        {
            sayilar.sayi28--;
            if (sayilar.sayi28 < 1)
                sayilar.sayi28 = 1;
            Çikokurlbl.Text = sayilar.sayi28.ToString();
        }

        private void çikokurabiye_artı_Click(object sender, EventArgs e)
        {
            sayilar.sayi28++;
            Çikokurlbl.Text = sayilar.sayi28.ToString();
        }

        private void btn_Lattetekchees_Click(object sender, EventArgs e)
        {
            SepeteEkle("Latte Tek Cheesecake", sayilar.sayi29, 130);
        }

        private void Lattelicheese_Eksi_Click(object sender, EventArgs e)
        {
            sayilar.sayi29--;
            if (sayilar.sayi29 < 1)
                sayilar.sayi29 = 1;
           lbllimoncheese.Text = sayilar.sayi29.ToString();
        }

        private void lattetek_artı_Click(object sender, EventArgs e)
        {
            sayilar.sayi29++;
            lblLatetek.Text = sayilar.sayi29.ToString();
        }

        private void btn_limoncheese_Click(object sender, EventArgs e)
        {
            SepeteEkle("Limon Cheesecake", sayilar.sayi30, 130);
        }

        private void limoncheese_Eksi_Click(object sender, EventArgs e)
        {
            sayilar.sayi30--;
            if (sayilar.sayi30 < 1)
                sayilar.sayi30 = 1;
            lbllimoncheese.Text = sayilar.sayi30.ToString();
        }

        private void limoncheese_artı_Click(object sender, EventArgs e)
        {
            sayilar.sayi30++;
            limoncheese_artı.Text = sayilar.sayi30.ToString();
        }

        private void btn_frambuazcheese_Click(object sender, EventArgs e)
        {
            SepeteEkle("Frambuaz Cheesecake", sayilar.sayi31, 130);
        }

        private void frambuazcheese_Eksi_Click(object sender, EventArgs e)
        {
           sayilar.sayi31--;
            if (sayilar.sayi31 < 1)
                sayilar.sayi31 = 1;
            lblFrambuazcheese.Text = sayilar.sayi31.ToString();
        }

        private void frambuazcheese_artı_Click(object sender, EventArgs e)
        {
            sayilar.sayi31++;
            lblFrambuazcheese.Text = sayilar.sayi31.ToString();
        }

        private void btn_buyukekler_Click(object sender, EventArgs e)
        {
            SepeteEkle("Büyük Ekler", sayilar.sayi32, 130);
        }

        private void ekler_Eksi_Click(object sender, EventArgs e)
        {
            sayilar.sayi32--;
            if (sayilar.sayi32 < 1)
                sayilar.sayi32 = 1;
            lblekler.Text = sayilar.sayi32.ToString();
        }

        private void ekler_artı_Click(object sender, EventArgs e)
        {
            sayilar.sayi32++;
            lblekler.Text = sayilar.sayi32.ToString();
        }

        private void btnFırın_Click(object sender, EventArgs e)
        {
            pnlTatlı.Visible = false;
            pnlSogukkhve.Visible = false;
            pnlkahve.Visible = false;
            pnlsıcakicecek.Visible = false;
            pnlFırın.Visible = true;
        }

        private void btn_Acma_Click(object sender, EventArgs e)
        {
            SepeteEkle("Açma", sayilar.sayi33, 30);
        }

        private void Acmaseksi_Click(object sender, EventArgs e)
        {
            sayilar.sayi33--;
            if (sayilar.sayi33 < 1)
                sayilar.sayi33 = 1;
            Acmalbl.Text = sayilar.sayi33.ToString();
        }

        private void Acma_artı_Click(object sender, EventArgs e)
        {
            sayilar.sayi33++;
            Acmalbl.Text = sayilar.sayi33.ToString();
        }

        private void btn_ÇikolatalıAcma_Click(object sender, EventArgs e)
        {
            SepeteEkle("Çikolatalı Açma", sayilar.sayi34, 35);
        }

        private void Çikolatalıacma_Eksi_Click(object sender, EventArgs e)
        {
            sayilar.sayi34--;
            if (sayilar.sayi34 < 1)
                sayilar.sayi34 = 1;
            lblcikolatalıAcma.Text = sayilar.sayi34.ToString();
        }

        private void CikolatalıAcma_artı_Click(object sender, EventArgs e)
        {
            sayilar.sayi34++;
            lblcikolatalıAcma.Text = sayilar.sayi34.ToString();
        }

        private void btn_ZeytinliAcma_Click(object sender, EventArgs e)
        {
            SepeteEkle("Zeytinli Açma", sayilar.sayi35, 35);
        }

        private void ZeytinAcma_Eksi_Click(object sender, EventArgs e)
        {
            sayilar.sayi35--;
            if (sayilar.sayi35 < 1)
                sayilar.sayi35 = 1;
            lblZeytinAcma.Text = sayilar.sayi35.ToString();
        }

        private void ZeytinAcma_artı_Click(object sender, EventArgs e)
        {
            sayilar.sayi35++;
            lblZeytinAcma.Text = sayilar.sayi35.ToString();
        }

        private void btn_SimitSand_Click(object sender, EventArgs e)
        {
            SepeteEkle("Simit Sandviç", sayilar.sayi36, 95);
        }

        private void SimitSand_Eksi_Click(object sender, EventArgs e)
        {
            sayilar.sayi36--;
            if (sayilar.sayi36 < 1)
                sayilar.sayi36 = 1;
            SimitSandlbl.Text = sayilar.sayi36.ToString();
        }

        private void SimitSand_artı_Click(object sender, EventArgs e)
        {
            sayilar.sayi36++;
            SimitSandlbl.Text = sayilar.sayi36.ToString();
        }

        private void btnSogukicecek_MouseEnter(object sender, EventArgs e)
        {
            btnSogukicecek.BackColor=Color.SaddleBrown;
        }

        private void btnSogukicecek_MouseLeave(object sender, EventArgs e)
        {
            btnSogukicecek.BackColor = Color.LightGray;
        }

        private void btnKahveler_MouseEnter(object sender, EventArgs e)
        {
            btnKahveler.BackColor = Color.SaddleBrown;
        }

        private void btnKahveler_MouseLeave(object sender, EventArgs e)
        {
            btnKahveler.BackColor = Color.LightGray;
        }

        private void btnSıcakicecek_MouseEnter(object sender, EventArgs e)
        {
            btnSıcakicecek.BackColor = Color.SaddleBrown;
        }

        private void btnSıcakicecek_MouseLeave(object sender, EventArgs e)
        {
            btnSıcakicecek.BackColor = Color.LightGray;
        }

        private void btntatlı_MouseEnter(object sender, EventArgs e)
        {
            btntatlı.BackColor = Color.SaddleBrown;
        }

        private void btntatlı_MouseLeave(object sender, EventArgs e)
        {
            btntatlı.BackColor = Color.LightGray;
        }

        private void btnFırın_MouseEnter(object sender, EventArgs e)
        {
            btnFırın.BackColor = Color.SaddleBrown;
        }

        private void btnFırın_MouseLeave(object sender, EventArgs e)
        {
            btnFırın.BackColor = Color.LightGray;
        }

        private void Affogato_artı_Click(object sender, EventArgs e)
        {
            sayilar.sayi12++;
          lblBubblelime.Text = sayilar.sayi12.ToString();
        }

        private void Affogato_Eksi_Click(object sender, EventArgs e)
        {
            sayilar.sayi12--;
            if (sayilar.sayi12 < 1)
                sayilar.sayi12 = 1;
            lblBubblelime.Text = sayilar.sayi12.ToString();
        }

        private void pictureBox39_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox39_MouseEnter(object sender, EventArgs e)
        {
            pictureBox39.Image = Properties.Resources.newstar;
        }

        private void pictureBox39_MouseLeave(object sender, EventArgs e)
        {
            pictureBox39.Image = Properties.Resources.star;
        }

        private void pictureBox40_MouseEnter(object sender, EventArgs e)
        {
            pictureBox40.Image = Properties.Resources.newstar;
        }

        private void pictureBox40_MouseLeave(object sender, EventArgs e)
        {
            pictureBox40.Image = Properties.Resources.star;
        }

        private void pictureBox41_MouseEnter(object sender, EventArgs e)
        {
            pictureBox41.Image = Properties.Resources.newstar;
        }

        private void pictureBox41_MouseLeave(object sender, EventArgs e)
        {
            pictureBox41.Image = Properties.Resources.star;
        }

        private void pictureBox42_MouseEnter(object sender, EventArgs e)
        {
            pictureBox42.Image = Properties.Resources.newstar;
        }

        private void pictureBox42_MouseLeave(object sender, EventArgs e)
        {
            pictureBox42.Image = Properties.Resources.star;
        }

        private void pictureBox43_MouseEnter(object sender, EventArgs e)
        {
            pictureBox43.Image = Properties.Resources.newstar;
        }

        private void pictureBox43_MouseLeave(object sender, EventArgs e)
        {
            pictureBox43.Image = Properties.Resources.star;
        }

        private void button30_MouseEnter(object sender, EventArgs e)
        {
            button30.BackColor = Color.SaddleBrown;
        }

        private void button30_MouseLeave(object sender, EventArgs e)
        {
            button30.BackColor = Color.LightGray;
        }

        private void button2_MouseEnter(object sender, EventArgs e)
        {
            button2.BackColor = Color.SaddleBrown;
        }

        private void button2_MouseLeave(object sender, EventArgs e)
        {
            button2.BackColor = Color.LightGray;
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            destek frm = new destek();
            frm.Show();
        }
    }



    public class sayilar
    {

        public int sayi1 = 0;
        public int sayi2 = 0;
        public int sayi3 = 0;
        public int sayi4 = 0;
        public int sayi5 = 0;
        public int sayi6 = 0;
        public int sayi7 = 0;
        public int sayi8 = 0;
        public int sayi9 = 0;
        public int sayi10 = 0;
        public int sayi11 = 0;
        public int sayi12 = 0;
        public int sayi13 = 0;
        public int sayi14 = 0;
        public int sayi15 = 0;
        public int sayi16 = 0;
        public int sayi17 = 0;
        public int sayi18 = 0;
        public int sayi19 = 0;
        public int sayi20 = 0;
        public int sayi21 = 0;
        public int sayi22 = 0;
        public int sayi23 = 0;
        public int sayi24 = 0;
        public int sayi25 = 0;
        public int sayi26 = 0;
        public int sayi27 = 0;
        public int sayi28 = 0;
        public int sayi29 = 0;
        public int sayi30 = 0;
        public int sayi31 = 0;
        public int sayi32 = 0;
        public int sayi33 = 0;
        public int sayi34 = 0;
        public int sayi35 = 0;
        public int sayi36 = 0;
        public int sayi37 = 0;
        public int sayi38 = 0;
        public int sayi39 = 0;
        public int sayi40 = 0;
        public int sayi41 = 0;
        public int sayi42 = 0;
        public int sayi43 = 0;
        public int sayi44 = 0;



    }
}

        



   

        