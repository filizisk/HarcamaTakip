namespace HarcamaTakip
{
    public partial class Form1 : Form
    {
        private decimal aylikButce = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(textBox1.Text, out decimal tutar) || tutar <= 0)
            {
                MessageBox.Show("Geçerli ve sıfırdan büyük bir tutar gir.");
                return;
            }

            if (cmbKategori.SelectedItem == null)
            {
                MessageBox.Show("Bir kategori seç.");
                return;
            }

            if (dgvHarcamalar.Columns.Count == 0)
            {
                dgvHarcamalar.Columns.Add("Tutar", "Tutar");
                dgvHarcamalar.Columns.Add("Kategori", "Kategori");
                dgvHarcamalar.Columns.Add("Tarih", "Tarih");
            }

            dgvHarcamalar.Rows.Add(
                tutar.ToString("N2"),
                cmbKategori.SelectedItem.ToString(),
                dtpTarih.Value.ToShortDateString()
            );
            ToplamiGuncelle();

            textBox1.Clear();
            VerileriKaydet();
        }
        private void ToplamiGuncelle()
        {
            decimal toplam = 0;
            decimal buAykiToplam = 0;

            foreach (DataGridViewRow satir in dgvHarcamalar.Rows)
            {
                if (satir.IsNewRow)
                    continue;

                string? tutarMetni = satir.Cells[0].Value?.ToString();

                if (!decimal.TryParse(tutarMetni, out decimal satirTutari))
                    continue;

                toplam += satirTutari;

                string? tarihMetni = satir.Cells[2].Value?.ToString();

                if (DateTime.TryParse(tarihMetni, out DateTime tarih) &&
                    tarih.Year == DateTime.Today.Year &&
                    tarih.Month == DateTime.Today.Month)
                {
                    buAykiToplam += satirTutari;
                }
            }

            lblToplam.Text = $"Toplam: {toplam:N2}";

            if (aylikButce > 0)
                lblKalan.Text = $"Kalan: {aylikButce - buAykiToplam:N2}";
            else
                lblKalan.Text = "Kalan: -";
        }

        private string DosyaYolu =>
    System.IO.Path.Combine(
        System.Environment.GetFolderPath(
            System.Environment.SpecialFolder.LocalApplicationData),
        "HarcamaTakip",
        "harcamalar.json");

        private void VerileriKaydet()
        {
            try
            {
                var veri = new UygulamaVerisi
                {
                    AylikButce = aylikButce
                };

                foreach (DataGridViewRow satir in dgvHarcamalar.Rows)
                {
                    if (satir.IsNewRow)
                        continue;

                    string? tutarMetni = satir.Cells[0].Value?.ToString();
                    string? kategori = satir.Cells[1].Value?.ToString();
                    string? tarihMetni = satir.Cells[2].Value?.ToString();

                    if (!decimal.TryParse(tutarMetni, out decimal tutar) ||
                        !DateTime.TryParse(tarihMetni, out DateTime tarih))
                        continue;

                    veri.Harcamalar.Add(new HarcamaKaydi
                    {
                        Tutar = tutar,
                        Kategori = kategori ?? "",
                        Tarih = tarih
                    });
                }

                string? klasor = System.IO.Path.GetDirectoryName(DosyaYolu);

                if (klasor != null)
                    System.IO.Directory.CreateDirectory(klasor);

                string json = System.Text.Json.JsonSerializer.Serialize(
                    veri,
                    new System.Text.Json.JsonSerializerOptions { WriteIndented = true });

                System.IO.File.WriteAllText(DosyaYolu, json);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Veriler kaydedilemedi: " + hata.Message);
            }
        }

        private void lblToplam_Click(object sender, EventArgs e)
        {

        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            var seciliSatir = dgvHarcamalar.CurrentRow;

            if (seciliSatir == null || seciliSatir.IsNewRow)
            {
                MessageBox.Show("Önce silmek için tablodan bir harcama seç.");
                return;
            }

            dgvHarcamalar.Rows.Remove(seciliSatir);
            ToplamiGuncelle();
            VerileriKaydet();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnButceAyarla_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtButce.Text, out decimal girilenButce) || girilenButce <= 0)
            {
                MessageBox.Show("Sıfırdan büyük, geçerli bir bütçe gir.");
                return;
            }

            aylikButce = girilenButce;
            ToplamiGuncelle();
            VerileriKaydet();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string CsvAlan(string? deger) =>
    "\"" + (deger ?? "").Replace("\"", "\"\"") + "\"";

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV dosyası (*.csv)|*.csv";
                dialog.FileName = "Harcamalar.csv";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                var satirlar = new System.Collections.Generic.List<string>
    {
        "Tutar;Kategori;Tarih"
    };

                foreach (DataGridViewRow satir in dgvHarcamalar.Rows)
                {
                    if (satir.IsNewRow)
                        continue;

                    string tutar = satir.Cells[0].Value?.ToString() ?? "";
                    string kategori = satir.Cells[1].Value?.ToString() ?? "";
                    string tarih = satir.Cells[2].Value?.ToString() ?? "";

                    satirlar.Add(
                        $"{CsvAlan(tutar)};{CsvAlan(kategori)};{CsvAlan(tarih)}"
                    );
                }

                System.IO.File.WriteAllLines(
                    dialog.FileName,
                    satirlar,
                    new System.Text.UTF8Encoding(true)
                );

                MessageBox.Show("Harcamalar CSV dosyasına aktarıldı.");
            }
        }
        private void VerileriYukle()
        {
            try
            {
                if (!System.IO.File.Exists(DosyaYolu))
                    return;

                string json = System.IO.File.ReadAllText(DosyaYolu);

                var veri =
                    System.Text.Json.JsonSerializer.Deserialize<UygulamaVerisi>(json);

                if (veri == null)
                    return;

                aylikButce = veri.AylikButce;
                txtButce.Text = aylikButce > 0
                    ? aylikButce.ToString("N2")
                    : "";

                if (dgvHarcamalar.Columns.Count == 0)
                {
                    dgvHarcamalar.Columns.Add("Tutar", "Tutar");
                    dgvHarcamalar.Columns.Add("Kategori", "Kategori");
                    dgvHarcamalar.Columns.Add("Tarih", "Tarih");
                }

                foreach (HarcamaKaydi kayit in veri.Harcamalar)
                {
                    dgvHarcamalar.Rows.Add(
                        kayit.Tutar.ToString("N2"),
                        kayit.Kategori,
                        kayit.Tarih.ToShortDateString()
                    );
                }

                ToplamiGuncelle();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Veriler yüklenemedi: " + hata.Message);
            }
        }
    }
}
