namespace SozlukVeCeviri.Models
{
    public class DilOgesi
    {
        public string DilKodu { get; }
        public string DilAdi { get; }
        public DilOgesi(string kod, string ad) { DilKodu = kod; DilAdi = ad; }
        public override string ToString() => $"{DilAdi} [{DilKodu.ToUpperInvariant()}]";
    }
}
