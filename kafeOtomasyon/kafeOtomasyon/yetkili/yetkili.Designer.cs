namespace kafeOtomasyon
{
    partial class yetkili
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(yetkili));
            this.tabSiparisler = new System.Windows.Forms.TabControl();
            this.tab_isciler = new System.Windows.Forms.TabPage();
            this.datagridİsciler = new System.Windows.Forms.DataGridView();
            this.panelisciler = new System.Windows.Forms.Panel();
            this.btnisciGuncelle = new System.Windows.Forms.Button();
            this.txtid = new System.Windows.Forms.TextBox();
            this.txtTelnoGuncelle = new System.Windows.Forms.TextBox();
            this.txtAdSoyadguncelle = new System.Windows.Forms.TextBox();
            this.lbl3 = new System.Windows.Forms.Label();
            this.lbl2 = new System.Windows.Forms.Label();
            this.lbl1 = new System.Windows.Forms.Label();
            this.tab_siparisler = new System.Windows.Forms.TabPage();
            this.lblCiro = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtSiparisID = new System.Windows.Forms.TextBox();
            this.btnOnay = new System.Windows.Forms.Button();
            this.datagrdSiparis = new System.Windows.Forms.DataGridView();
            this.stokpage = new System.Windows.Forms.TabPage();
            this.btnStokguncelle = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtstokAdet = new System.Windows.Forms.TextBox();
            this.txtstokUrun = new System.Windows.Forms.TextBox();
            this.txtstokİd = new System.Windows.Forms.TextBox();
            this.dataGridStok = new System.Windows.Forms.DataGridView();
            this.mySqlDataAdapter1 = new MySql.Data.MySqlClient.MySqlDataAdapter();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.tabSiparisler.SuspendLayout();
            this.tab_isciler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.datagridİsciler)).BeginInit();
            this.panelisciler.SuspendLayout();
            this.tab_siparisler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.datagrdSiparis)).BeginInit();
            this.stokpage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridStok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // tabSiparisler
            // 
            this.tabSiparisler.Controls.Add(this.tab_isciler);
            this.tabSiparisler.Controls.Add(this.tab_siparisler);
            this.tabSiparisler.Controls.Add(this.stokpage);
            this.tabSiparisler.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tabSiparisler.Location = new System.Drawing.Point(1, 12);
            this.tabSiparisler.Name = "tabSiparisler";
            this.tabSiparisler.SelectedIndex = 0;
            this.tabSiparisler.Size = new System.Drawing.Size(1063, 436);
            this.tabSiparisler.TabIndex = 0;
            // 
            // tab_isciler
            // 
            this.tab_isciler.BackColor = System.Drawing.Color.White;
            this.tab_isciler.Controls.Add(this.datagridİsciler);
            this.tab_isciler.Controls.Add(this.panelisciler);
            this.tab_isciler.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tab_isciler.ForeColor = System.Drawing.SystemColors.ControlText;
            this.tab_isciler.Location = new System.Drawing.Point(4, 25);
            this.tab_isciler.Name = "tab_isciler";
            this.tab_isciler.Padding = new System.Windows.Forms.Padding(3);
            this.tab_isciler.Size = new System.Drawing.Size(1055, 407);
            this.tab_isciler.TabIndex = 0;
            this.tab_isciler.Text = "Yetkililer";
            // 
            // datagridİsciler
            // 
            this.datagridİsciler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.datagridİsciler.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.datagridİsciler.BackgroundColor = System.Drawing.Color.White;
            this.datagridİsciler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.SaddleBrown;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.datagridİsciler.DefaultCellStyle = dataGridViewCellStyle1;
            this.datagridİsciler.GridColor = System.Drawing.Color.DimGray;
            this.datagridİsciler.Location = new System.Drawing.Point(22, 14);
            this.datagridİsciler.Name = "datagridİsciler";
            this.datagridİsciler.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.datagridİsciler.Size = new System.Drawing.Size(794, 390);
            this.datagridİsciler.TabIndex = 7;
            // 
            // panelisciler
            // 
            this.panelisciler.BackColor = System.Drawing.Color.White;
            this.panelisciler.Controls.Add(this.pictureBox1);
            this.panelisciler.Controls.Add(this.btnisciGuncelle);
            this.panelisciler.Controls.Add(this.txtid);
            this.panelisciler.Controls.Add(this.txtTelnoGuncelle);
            this.panelisciler.Controls.Add(this.txtAdSoyadguncelle);
            this.panelisciler.Controls.Add(this.lbl3);
            this.panelisciler.Controls.Add(this.lbl2);
            this.panelisciler.Controls.Add(this.lbl1);
            this.panelisciler.Location = new System.Drawing.Point(821, 14);
            this.panelisciler.Name = "panelisciler";
            this.panelisciler.Size = new System.Drawing.Size(218, 390);
            this.panelisciler.TabIndex = 1;
            // 
            // btnisciGuncelle
            // 
            this.btnisciGuncelle.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnisciGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnisciGuncelle.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnisciGuncelle.Location = new System.Drawing.Point(33, 293);
            this.btnisciGuncelle.Name = "btnisciGuncelle";
            this.btnisciGuncelle.Size = new System.Drawing.Size(157, 37);
            this.btnisciGuncelle.TabIndex = 2;
            this.btnisciGuncelle.Text = "Güncelle";
            this.btnisciGuncelle.UseVisualStyleBackColor = false;
            this.btnisciGuncelle.Click += new System.EventHandler(this.btnisciGuncelle_Click);
            // 
            // txtid
            // 
            this.txtid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtid.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtid.Location = new System.Drawing.Point(3, 240);
            this.txtid.Name = "txtid";
            this.txtid.Size = new System.Drawing.Size(212, 29);
            this.txtid.TabIndex = 5;
            // 
            // txtTelnoGuncelle
            // 
            this.txtTelnoGuncelle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTelnoGuncelle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtTelnoGuncelle.Location = new System.Drawing.Point(3, 173);
            this.txtTelnoGuncelle.Name = "txtTelnoGuncelle";
            this.txtTelnoGuncelle.Size = new System.Drawing.Size(212, 29);
            this.txtTelnoGuncelle.TabIndex = 4;
            // 
            // txtAdSoyadguncelle
            // 
            this.txtAdSoyadguncelle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAdSoyadguncelle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtAdSoyadguncelle.Location = new System.Drawing.Point(3, 108);
            this.txtAdSoyadguncelle.Name = "txtAdSoyadguncelle";
            this.txtAdSoyadguncelle.Size = new System.Drawing.Size(212, 29);
            this.txtAdSoyadguncelle.TabIndex = 3;
            // 
            // lbl3
            // 
            this.lbl3.AutoSize = true;
            this.lbl3.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl3.Location = new System.Drawing.Point(3, 217);
            this.lbl3.Name = "lbl3";
            this.lbl3.Size = new System.Drawing.Size(49, 20);
            this.lbl3.TabIndex = 2;
            this.lbl3.Text = "İşci ID";
            // 
            // lbl2
            // 
            this.lbl2.AutoSize = true;
            this.lbl2.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl2.Location = new System.Drawing.Point(3, 150);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(129, 20);
            this.lbl2.TabIndex = 1;
            this.lbl2.Text = "Telefon Numarası";
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl1.Location = new System.Drawing.Point(3, 85);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(74, 20);
            this.lbl1.TabIndex = 0;
            this.lbl1.Text = "Ad Soyad";
            // 
            // tab_siparisler
            // 
            this.tab_siparisler.BackColor = System.Drawing.Color.White;
            this.tab_siparisler.Controls.Add(this.lblCiro);
            this.tab_siparisler.Controls.Add(this.label5);
            this.tab_siparisler.Controls.Add(this.label2);
            this.tab_siparisler.Controls.Add(this.txtSiparisID);
            this.tab_siparisler.Controls.Add(this.btnOnay);
            this.tab_siparisler.Controls.Add(this.datagrdSiparis);
            this.tab_siparisler.Controls.Add(this.pictureBox2);
            this.tab_siparisler.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.tab_siparisler.Location = new System.Drawing.Point(4, 25);
            this.tab_siparisler.Name = "tab_siparisler";
            this.tab_siparisler.Padding = new System.Windows.Forms.Padding(3);
            this.tab_siparisler.Size = new System.Drawing.Size(1055, 407);
            this.tab_siparisler.TabIndex = 1;
            this.tab_siparisler.Text = "Siparişler";
            // 
            // lblCiro
            // 
            this.lblCiro.AutoSize = true;
            this.lblCiro.ForeColor = System.Drawing.Color.SaddleBrown;
            this.lblCiro.Location = new System.Drawing.Point(936, 309);
            this.lblCiro.Name = "lblCiro";
            this.lblCiro.Size = new System.Drawing.Size(0, 17);
            this.lblCiro.TabIndex = 10;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(853, 309);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(83, 17);
            this.label5.TabIndex = 9;
            this.label5.Text = "Toplam Ciro:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(826, 189);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 21);
            this.label2.TabIndex = 4;
            this.label2.Text = "Sipariş ID";
            // 
            // txtSiparisID
            // 
            this.txtSiparisID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSiparisID.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtSiparisID.Location = new System.Drawing.Point(830, 213);
            this.txtSiparisID.Name = "txtSiparisID";
            this.txtSiparisID.Size = new System.Drawing.Size(212, 29);
            this.txtSiparisID.TabIndex = 3;
            // 
            // btnOnay
            // 
            this.btnOnay.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnOnay.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnOnay.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOnay.Location = new System.Drawing.Point(856, 257);
            this.btnOnay.Name = "btnOnay";
            this.btnOnay.Size = new System.Drawing.Size(157, 37);
            this.btnOnay.TabIndex = 2;
            this.btnOnay.Text = "Onayla";
            this.btnOnay.UseVisualStyleBackColor = false;
            this.btnOnay.Click += new System.EventHandler(this.btnOnay_Click_1);
            // 
            // datagrdSiparis
            // 
            this.datagrdSiparis.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.datagrdSiparis.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.datagrdSiparis.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(79)))), ((int)(((byte)(43)))), ((int)(((byte)(29)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.datagrdSiparis.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.datagrdSiparis.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.SaddleBrown;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.datagrdSiparis.DefaultCellStyle = dataGridViewCellStyle3;
            this.datagrdSiparis.GridColor = System.Drawing.Color.DimGray;
            this.datagrdSiparis.Location = new System.Drawing.Point(22, 14);
            this.datagrdSiparis.Name = "datagrdSiparis";
            this.datagrdSiparis.Size = new System.Drawing.Size(794, 390);
            this.datagrdSiparis.TabIndex = 1;
       //     this.datagrdSiparis.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.datagrdSiparis_CellContentClick);
            // 
            // stokpage
            // 
            this.stokpage.Controls.Add(this.pictureBox3);
            this.stokpage.Controls.Add(this.btnStokguncelle);
            this.stokpage.Controls.Add(this.label4);
            this.stokpage.Controls.Add(this.label3);
            this.stokpage.Controls.Add(this.label1);
            this.stokpage.Controls.Add(this.txtstokAdet);
            this.stokpage.Controls.Add(this.txtstokUrun);
            this.stokpage.Controls.Add(this.txtstokİd);
            this.stokpage.Controls.Add(this.dataGridStok);
            this.stokpage.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.stokpage.Location = new System.Drawing.Point(4, 25);
            this.stokpage.Name = "stokpage";
            this.stokpage.Padding = new System.Windows.Forms.Padding(3);
            this.stokpage.Size = new System.Drawing.Size(1055, 407);
            this.stokpage.TabIndex = 2;
            this.stokpage.Text = "Stok";
            this.stokpage.UseVisualStyleBackColor = true;
            // 
            // btnStokguncelle
            // 
            this.btnStokguncelle.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnStokguncelle.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnStokguncelle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnStokguncelle.Location = new System.Drawing.Point(861, 312);
            this.btnStokguncelle.Name = "btnStokguncelle";
            this.btnStokguncelle.Size = new System.Drawing.Size(157, 37);
            this.btnStokguncelle.TabIndex = 10;
            this.btnStokguncelle.Text = "Güncelle";
            this.btnStokguncelle.UseVisualStyleBackColor = false;
            this.btnStokguncelle.Click += new System.EventHandler(this.btnStokguncelle_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(826, 242);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 21);
            this.label4.TabIndex = 9;
            this.label4.Text = "Stok Sayısı";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(826, 186);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 21);
            this.label3.TabIndex = 8;
            this.label3.Text = "Ürün Adı";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(822, 130);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 21);
            this.label1.TabIndex = 7;
            this.label1.Text = "Ürün ID";
            // 
            // txtstokAdet
            // 
            this.txtstokAdet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtstokAdet.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtstokAdet.Location = new System.Drawing.Point(826, 266);
            this.txtstokAdet.Name = "txtstokAdet";
            this.txtstokAdet.Size = new System.Drawing.Size(212, 29);
            this.txtstokAdet.TabIndex = 6;
            // 
            // txtstokUrun
            // 
            this.txtstokUrun.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtstokUrun.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtstokUrun.Location = new System.Drawing.Point(826, 210);
            this.txtstokUrun.Name = "txtstokUrun";
            this.txtstokUrun.Size = new System.Drawing.Size(212, 29);
            this.txtstokUrun.TabIndex = 5;
            // 
            // txtstokİd
            // 
            this.txtstokİd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtstokİd.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtstokİd.Location = new System.Drawing.Point(826, 154);
            this.txtstokİd.Name = "txtstokİd";
            this.txtstokİd.Size = new System.Drawing.Size(212, 29);
            this.txtstokİd.TabIndex = 4;
            // 
            // dataGridStok
            // 
            this.dataGridStok.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridStok.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridStok.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.SaddleBrown;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridStok.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dataGridStok.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.SaddleBrown;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridStok.DefaultCellStyle = dataGridViewCellStyle5;
            this.dataGridStok.GridColor = System.Drawing.Color.DimGray;
            this.dataGridStok.Location = new System.Drawing.Point(22, 14);
            this.dataGridStok.Name = "dataGridStok";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.SaddleBrown;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridStok.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dataGridStok.Size = new System.Drawing.Size(794, 390);
            this.dataGridStok.TabIndex = 0;
            this.dataGridStok.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridStok_CellContentClick);
            // 
            // mySqlDataAdapter1
            // 
            this.mySqlDataAdapter1.DeleteCommand = null;
            this.mySqlDataAdapter1.InsertCommand = null;
            this.mySqlDataAdapter1.SelectCommand = null;
            this.mySqlDataAdapter1.UpdateCommand = null;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::kafeOtomasyon.Properties.Resources.teamwork__1_;
            this.pictureBox1.Location = new System.Drawing.Point(63, 19);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(90, 53);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::kafeOtomasyon.Properties.Resources.shopping_cart;
            this.pictureBox2.Location = new System.Drawing.Point(883, 92);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(90, 53);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 8;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::kafeOtomasyon.Properties.Resources.ready_stock;
            this.pictureBox3.Location = new System.Drawing.Point(885, 40);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(90, 53);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 11;
            this.pictureBox3.TabStop = false;
            // 
            // yetkili
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1066, 470);
            this.Controls.Add(this.tabSiparisler);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "yetkili";
            this.Text = "Yetkili Sayfası";
            this.Load += new System.EventHandler(this.yetkili_Load);
            this.tabSiparisler.ResumeLayout(false);
            this.tab_isciler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.datagridİsciler)).EndInit();
            this.panelisciler.ResumeLayout(false);
            this.panelisciler.PerformLayout();
            this.tab_siparisler.ResumeLayout(false);
            this.tab_siparisler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.datagrdSiparis)).EndInit();
            this.stokpage.ResumeLayout(false);
            this.stokpage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridStok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabSiparisler;
        private System.Windows.Forms.TabPage tab_isciler;
        private System.Windows.Forms.TabPage tab_siparisler;
        private System.Windows.Forms.Panel panelisciler;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Button btnisciGuncelle;
        private System.Windows.Forms.TextBox txtid;
        private System.Windows.Forms.TextBox txtTelnoGuncelle;
        private System.Windows.Forms.TextBox txtAdSoyadguncelle;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DataGridView datagrdSiparis;
        private System.Windows.Forms.DataGridView datagridİsciler;
        private MySql.Data.MySqlClient.MySqlDataAdapter mySqlDataAdapter1;
        private System.Windows.Forms.Button btnOnay;
        private System.Windows.Forms.TextBox txtSiparisID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.TabPage stokpage;
        private System.Windows.Forms.TextBox txtstokİd;
        private System.Windows.Forms.DataGridView dataGridStok;
        private System.Windows.Forms.TextBox txtstokAdet;
        private System.Windows.Forms.TextBox txtstokUrun;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnStokguncelle;
        private System.Windows.Forms.Label lblCiro;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.PictureBox pictureBox3;
    }
}