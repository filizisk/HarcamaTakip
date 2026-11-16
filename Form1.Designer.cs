namespace HarcamaTakip
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtTutar = new Label();
            textBox1 = new TextBox();
            lblKategori = new Label();
            label3 = new Label();
            cmbKategori = new ComboBox();
            dtpTarih = new DateTimePicker();
            btnEkle = new Button();
            dgvHarcamalar = new DataGridView();
            lblToplam = new Label();
            btnSil = new Button();
            lblButce = new Label();
            txtButce = new TextBox();
            btnButceAyarla = new Button();
            lblKalan = new Label();
            btnCsvAktar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvHarcamalar).BeginInit();
            SuspendLayout();
            // 
            // txtTutar
            // 
            txtTutar.AutoSize = true;
            txtTutar.Location = new Point(12, 88);
            txtTutar.Name = "txtTutar";
            txtTutar.Size = new Size(43, 20);
            txtTutar.TabIndex = 0;
            txtTutar.Text = "Tutar";
            txtTutar.Click += label1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(102, 81);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 1;
            // 
            // lblKategori
            // 
            lblKategori.AutoSize = true;
            lblKategori.Location = new Point(12, 141);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(66, 20);
            lblKategori.TabIndex = 2;
            lblKategori.Text = "Kategori";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 35);
            label3.Name = "label3";
            label3.Size = new Size(40, 20);
            label3.TabIndex = 3;
            label3.Text = "Tarih";
            label3.Click += label3_Click;
            // 
            // cmbKategori
            // 
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Items.AddRange(new object[] { "Yemek", "", "Ulaşım", "", "Alışveriş", "", "Fatura", "", "Diğer" });
            cmbKategori.Location = new Point(102, 133);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(151, 28);
            cmbKategori.TabIndex = 4;
            cmbKategori.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // dtpTarih
            // 
            dtpTarih.Location = new Point(102, 28);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(250, 27);
            dtpTarih.TabIndex = 5;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(12, 182);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(94, 29);
            btnEkle.TabIndex = 6;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // dgvHarcamalar
            // 
            dgvHarcamalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHarcamalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHarcamalar.Location = new Point(470, 253);
            dgvHarcamalar.Name = "dgvHarcamalar";
            dgvHarcamalar.ReadOnly = true;
            dgvHarcamalar.RowHeadersWidth = 51;
            dgvHarcamalar.Size = new Size(300, 188);
            dgvHarcamalar.TabIndex = 7;
            // 
            // lblToplam
            // 
            lblToplam.AutoSize = true;
            lblToplam.Location = new Point(134, 191);
            lblToplam.Name = "lblToplam";
            lblToplam.Size = new Size(93, 20);
            lblToplam.TabIndex = 8;
            lblToplam.Text = "Toplam: 0,00";
            lblToplam.Click += lblToplam_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(12, 232);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(195, 29);
            btnSil.TabIndex = 9;
            btnSil.Text = "Seçili Harcamayı Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // lblButce
            // 
            lblButce.AutoSize = true;
            lblButce.Location = new Point(551, 28);
            lblButce.Name = "lblButce";
            lblButce.Size = new Size(82, 20);
            lblButce.TabIndex = 10;
            lblButce.Text = "Aylık Bütçe";
            // 
            // txtButce
            // 
            txtButce.Location = new Point(531, 56);
            txtButce.Name = "txtButce";
            txtButce.Size = new Size(125, 27);
            txtButce.TabIndex = 11;
            // 
            // btnButceAyarla
            // 
            btnButceAyarla.Location = new Point(487, 89);
            btnButceAyarla.Name = "btnButceAyarla";
            btnButceAyarla.Size = new Size(207, 29);
            btnButceAyarla.TabIndex = 12;
            btnButceAyarla.Text = "Bütçeyi Ayarla";
            btnButceAyarla.UseVisualStyleBackColor = true;
            btnButceAyarla.Click += btnButceAyarla_Click;
            // 
            // lblKalan
            // 
            lblKalan.AutoSize = true;
            lblKalan.Location = new Point(551, 136);
            lblKalan.Name = "lblKalan";
            lblKalan.Size = new Size(80, 20);
            lblKalan.TabIndex = 13;
            lblKalan.Text = "Kalan: 0,00";
            // 
            // btnCsvAktar
            // 
            btnCsvAktar.Location = new Point(531, 218);
            btnCsvAktar.Name = "btnCsvAktar";
            btnCsvAktar.Size = new Size(136, 29);
            btnCsvAktar.TabIndex = 14;
            btnCsvAktar.Text = "CSV'ye Aktar";
            btnCsvAktar.UseVisualStyleBackColor = true;
            btnCsvAktar.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 453);
            Controls.Add(btnCsvAktar);
            Controls.Add(lblKalan);
            Controls.Add(btnButceAyarla);
            Controls.Add(txtButce);
            Controls.Add(lblButce);
            Controls.Add(btnSil);
            Controls.Add(lblToplam);
            Controls.Add(dgvHarcamalar);
            Controls.Add(btnEkle);
            Controls.Add(dtpTarih);
            Controls.Add(cmbKategori);
            Controls.Add(label3);
            Controls.Add(lblKategori);
            Controls.Add(textBox1);
            Controls.Add(txtTutar);
            Name = "Form1";
            Text = "Harcama Takipçisi";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHarcamalar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label txtTutar;
        private TextBox textBox1;
        private Label lblKategori;
        private Label label3;
        private ComboBox cmbKategori;
        private DateTimePicker dtpTarih;
        private Button btnEkle;
        private DataGridView dgvHarcamalar;
        private Label lblToplam;
        private Button btnSil;
        private Label lblButce;
        private TextBox txtButce;
        private Button btnButceAyarla;
        private Label lblKalan;
        private Button btnCsvAktar;
    }
}
