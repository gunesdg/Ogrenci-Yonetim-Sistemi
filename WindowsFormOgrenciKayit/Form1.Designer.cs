namespace WindowsFormOgrenciKayit
{
    partial class Form1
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.grid_liste = new System.Windows.Forms.DataGridView();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnOgrenciEkle = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Ad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Soyad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Numara = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DogumTarihi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Btn_KayitGuncelle = new System.Windows.Forms.DataGridViewButtonColumn();
            this.btn_Sil = new System.Windows.Forms.DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)(this.grid_liste)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Firebrick;
            this.label1.Location = new System.Drawing.Point(29, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(214, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "Öğrenci Listesi";
            // 
            // grid_liste
            // 
            this.grid_liste.AllowUserToAddRows = false;
            this.grid_liste.AllowUserToDeleteRows = false;
            this.grid_liste.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grid_liste.BackgroundColor = System.Drawing.Color.Gainsboro;
            this.grid_liste.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid_liste.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ID,
            this.Ad,
            this.Soyad,
            this.Numara,
            this.DogumTarihi,
            this.Btn_KayitGuncelle,
            this.btn_Sil});
            this.grid_liste.GridColor = System.Drawing.Color.WhiteSmoke;
            this.grid_liste.Location = new System.Drawing.Point(12, 75);
            this.grid_liste.Name = "grid_liste";
            this.grid_liste.ReadOnly = true;
            this.grid_liste.Size = new System.Drawing.Size(713, 321);
            this.grid_liste.TabIndex = 1;
            this.grid_liste.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid_Liste_CellClick);
            this.grid_liste.Click += new System.EventHandler(this.btnOgrenciEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.MediumPurple;
            this.btnGuncelle.Font = new System.Drawing.Font("Cambria", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnGuncelle.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnGuncelle.Location = new System.Drawing.Point(314, 16);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(120, 53);
            this.btnGuncelle.TabIndex = 2;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnOgrenciEkle
            // 
            this.btnOgrenciEkle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOgrenciEkle.BackColor = System.Drawing.Color.Thistle;
            this.btnOgrenciEkle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnOgrenciEkle.Image = global::WindowsFormOgrenciKayit.Properties.Resources.add_user_8924229__1_;
            this.btnOgrenciEkle.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOgrenciEkle.Location = new System.Drawing.Point(622, 18);
            this.btnOgrenciEkle.Name = "btnOgrenciEkle";
            this.btnOgrenciEkle.Size = new System.Drawing.Size(103, 47);
            this.btnOgrenciEkle.TabIndex = 3;
            this.btnOgrenciEkle.Text = "Öğreci Ekle";
            this.btnOgrenciEkle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnOgrenciEkle.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnOgrenciEkle.UseVisualStyleBackColor = false;
            this.btnOgrenciEkle.Click += new System.EventHandler(this.btnOgrenciEkle_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(249, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 13);
            this.label2.TabIndex = 4;
            // 
            // ID
            // 
            this.ID.HeaderText = "ID";
            this.ID.Name = "ID";
            this.ID.ReadOnly = true;
            // 
            // Ad
            // 
            this.Ad.HeaderText = "Ad";
            this.Ad.Name = "Ad";
            this.Ad.ReadOnly = true;
            // 
            // Soyad
            // 
            this.Soyad.HeaderText = "Soyad";
            this.Soyad.Name = "Soyad";
            this.Soyad.ReadOnly = true;
            // 
            // Numara
            // 
            this.Numara.HeaderText = "Numara";
            this.Numara.Name = "Numara";
            this.Numara.ReadOnly = true;
            // 
            // DogumTarihi
            // 
            this.DogumTarihi.HeaderText = "Doğum Tarihi";
            this.DogumTarihi.Name = "DogumTarihi";
            this.DogumTarihi.ReadOnly = true;
            // 
            // Btn_KayitGuncelle
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.PaleVioletRed;
            dataGridViewCellStyle3.NullValue = "Güncelle";
            this.Btn_KayitGuncelle.DefaultCellStyle = dataGridViewCellStyle3;
            this.Btn_KayitGuncelle.HeaderText = "Güncelle";
            this.Btn_KayitGuncelle.Name = "Btn_KayitGuncelle";
            this.Btn_KayitGuncelle.ReadOnly = true;
            this.Btn_KayitGuncelle.UseColumnTextForButtonValue = true;
            // 
            // btn_Sil
            // 
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btn_Sil.DefaultCellStyle = dataGridViewCellStyle4;
            this.btn_Sil.HeaderText = "Sil";
            this.btn_Sil.Name = "btn_Sil";
            this.btn_Sil.ReadOnly = true;
            this.btn_Sil.Text = "Sil";
            this.btn_Sil.UseColumnTextForButtonValue = true;
            // 
            // Form1
            // 
            this.AccessibleName = "grid_List";
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Pink;
            this.ClientSize = new System.Drawing.Size(737, 399);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnOgrenciEkle);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.grid_liste);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Öğrenci Listesi";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)(this.grid_liste)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView grid_liste;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnOgrenciEkle;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridViewTextBoxColumn ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Ad;
        private System.Windows.Forms.DataGridViewTextBoxColumn Soyad;
        private System.Windows.Forms.DataGridViewTextBoxColumn Numara;
        private System.Windows.Forms.DataGridViewTextBoxColumn DogumTarihi;
        private System.Windows.Forms.DataGridViewButtonColumn Btn_KayitGuncelle;
        private System.Windows.Forms.DataGridViewButtonColumn btn_Sil;
    }
}

