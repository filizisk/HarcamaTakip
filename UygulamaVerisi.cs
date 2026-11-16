namespace HarcamaTakip
{
    public class HarcamaKaydi
    {
        public decimal Tutar { get; set; }
        public string Kategori { get; set; } = "";
        public DateTime Tarih { get; set; }
    }

    public class UygulamaVerisi
    {
        public decimal AylikButce { get; set; }
        public List<HarcamaKaydi> Harcamalar { get; set; } = new();
    }
}