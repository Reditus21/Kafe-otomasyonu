namespace kafeOtomasyon
{
    partial class yetkiligiris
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(yetkiligiris));
            this.txtTCNO = new System.Windows.Forms.TextBox();
            this.txtİşcinumarası = new System.Windows.Forms.TextBox();
            this.txtYetkiliparola = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnYetkiligiris = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // txtTCNO
            // 
            this.txtTCNO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTCNO.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtTCNO.Location = new System.Drawing.Point(96, 180);
            this.txtTCNO.MaxLength = 11;
            this.txtTCNO.Name = "txtTCNO";
            this.txtTCNO.Size = new System.Drawing.Size(182, 29);
            this.txtTCNO.TabIndex = 0;
            // 
            // txtİşcinumarası
            // 
            this.txtİşcinumarası.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtİşcinumarası.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtİşcinumarası.Location = new System.Drawing.Point(96, 238);
            this.txtİşcinumarası.Name = "txtİşcinumarası";
            this.txtİşcinumarası.Size = new System.Drawing.Size(182, 29);
            this.txtİşcinumarası.TabIndex = 1;
            // 
            // txtYetkiliparola
            // 
            this.txtYetkiliparola.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtYetkiliparola.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.txtYetkiliparola.Location = new System.Drawing.Point(96, 299);
            this.txtYetkiliparola.MaxLength = 20;
            this.txtYetkiliparola.Name = "txtYetkiliparola";
            this.txtYetkiliparola.PasswordChar = '•';
            this.txtYetkiliparola.Size = new System.Drawing.Size(182, 29);
            this.txtYetkiliparola.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(92, 157);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(139, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "Tc Kimlik Numarası";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(92, 212);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 20);
            this.label2.TabIndex = 4;
            this.label2.Text = "İşçi Numarası";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(88, 276);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(129, 20);
            this.label3.TabIndex = 5;
            this.label3.Text = "Telefon Numarası";
            // 
            // btnYetkiligiris
            // 
            this.btnYetkiligiris.BackColor = System.Drawing.Color.SaddleBrown;
            this.btnYetkiligiris.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnYetkiligiris.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnYetkiligiris.Location = new System.Drawing.Point(108, 353);
            this.btnYetkiligiris.Name = "btnYetkiligiris";
            this.btnYetkiligiris.Size = new System.Drawing.Size(163, 39);
            this.btnYetkiligiris.TabIndex = 6;
            this.btnYetkiligiris.Text = "Yetkili giriş";
            this.btnYetkiligiris.UseVisualStyleBackColor = false;
            this.btnYetkiligiris.Click += new System.EventHandler(this.btnYetkiligiris_Click_1);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::kafeOtomasyon.Properties.Resources.beykozlogo__1__removebg_preview;
            this.pictureBox1.Location = new System.Drawing.Point(118, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(153, 142);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 7;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.White;
            this.pictureBox2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox2.Image = global::kafeOtomasyon.Properties.Resources.eye__1_1;
            this.pictureBox2.Location = new System.Drawing.Point(254, 301);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(22, 25);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 17;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(43, 302);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(50, 20);
            this.label4.TabIndex = 18;
            this.label4.Text = "(+90)";
            // 
            // yetkiligiris
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightGray;
            this.ClientSize = new System.Drawing.Size(386, 413);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btnYetkiligiris);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtYetkiliparola);
            this.Controls.Add(this.txtİşcinumarası);
            this.Controls.Add(this.txtTCNO);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "yetkiligiris";
            this.Text = "Yetkili Giriş";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtTCNO;
        private System.Windows.Forms.TextBox txtİşcinumarası;
        private System.Windows.Forms.TextBox txtYetkiliparola;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnYetkiligiris;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label4;
    }
}