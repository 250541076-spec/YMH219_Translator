using System.ComponentModel;
using System.Text;
using SozlukVeCeviri.Models;
using SozlukVeCeviri.Services;

namespace SozlukVeCeviri
{
    public partial class Form1 : Form
    {
        private readonly SozlukApiServisi _apiServisi = new();
        private readonly BindingList<CeviriSatiri> _gecmisKayitlar = new();

        public Form1() => InitializeComponent();

        private void Form1_Load(object? sender, EventArgs e)
        {
            var diller = _apiServisi.DilleriListele();
            cmbKaynak.DataSource = new List<DilOgesi>(diller);
            cmbHedef.DataSource = new List<DilOgesi>(diller);
            cmbKaynak.SelectedIndex = 0;
            cmbHedef.SelectedIndex = 1;

            cmbHazirKalip.Items.AddRange(new object[]
            {
                "-- Hazır bir örnek cümle seçiniz --",
                "Merhaba, yazılım mühendisliği bölümünde nesne tabanlı programlama dersi alıyorum.",
                "Bu uygulama asenkron HTTP istekleri kullanarak metinleri farklı dillere çevirir.",
                "Havaalanına giden en hızlı otobüs nereden kalkıyor?"
            });
            cmbHazirKalip.SelectedIndex = 0;

            gridGecmis.DataSource = _gecmisKayitlar;
            if (gridGecmis.Columns["Zaman"] != null) gridGecmis.Columns["Zaman"]!.FillWeight = 14;
            if (gridGecmis.Columns["Yon"] != null) { gridGecmis.Columns["Yon"]!.HeaderText = "Dil Yönü"; gridGecmis.Columns["Yon"]!.FillWeight = 16; }
            if (gridGecmis.Columns["OrijinalMetin"] != null) { gridGecmis.Columns["OrijinalMetin"]!.HeaderText = "Kaynak Metin"; gridGecmis.Columns["OrijinalMetin"]!.FillWeight = 35; }
            if (gridGecmis.Columns["CevrilmisMetin"] != null) { gridGecmis.Columns["CevrilmisMetin"]!.HeaderText = "Çeviri"; gridGecmis.Columns["CevrilmisMetin"]!.FillWeight = 35; }
        }

        private async void btnCeviriYap_Click(object? sender, EventArgs e)
        {
            if (cmbKaynak.SelectedItem is not DilOgesi kaynak || cmbHedef.SelectedItem is not DilOgesi hedef) return;

            try
            {
                btnCeviriYap.Enabled = false;
                btnCeviriYap.Text = "Çevriliyor...";
                Cursor = Cursors.WaitCursor;
                lblDurumBilgi.ForeColor = Color.FromArgb(30, 41, 59);
                lblDurumBilgi.Text = $"Çeviri servisine bağlanılıyor ({kaynak.DilKodu.ToUpperInvariant()} → {hedef.DilKodu.ToUpperInvariant()})...";

                string ceviri = await _apiServisi.MetinCevirAsync(txtGirdi.Text, kaynak.DilKodu, hedef.DilKodu);
                txtCikti.Text = ceviri;

                _gecmisKayitlar.Insert(0, new CeviriSatiri
                {
                    Zaman = DateTime.Now.ToString("HH:mm:ss"),
                    Yon = $"{kaynak.DilKodu.ToUpperInvariant()} → {hedef.DilKodu.ToUpperInvariant()}",
                    OrijinalMetin = txtGirdi.Text.Trim(),
                    CevrilmisMetin = ceviri
                });

                lblDurumBilgi.ForeColor = Color.FromArgb(15, 118, 110);
                lblDurumBilgi.Text = $"Çeviri tamamlandı ({kaynak.DilAdi} → {hedef.DilAdi}).";
            }
            catch (ArgumentException ex)
            {
                lblDurumBilgi.ForeColor = Color.FromArgb(185, 28, 28);
                lblDurumBilgi.Text = $"Uyarı: {ex.Message}";
                MessageBox.Show(ex.Message, "Girdi Kontrolü", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                lblDurumBilgi.ForeColor = Color.FromArgb(185, 28, 28);
                lblDurumBilgi.Text = $"Hata: {ex.Message}";
                MessageBox.Show(ex.Message, "Bağlantı / Servis Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCeviriYap.Enabled = true;
                btnCeviriYap.Text = "Metni Çevir";
                Cursor = Cursors.Default;
            }
        }

        private void btnYonDegistir_Click(object? sender, EventArgs e)
        {
            (cmbKaynak.SelectedIndex, cmbHedef.SelectedIndex) = (cmbHedef.SelectedIndex, cmbKaynak.SelectedIndex);
            if (!string.IsNullOrWhiteSpace(txtCikti.Text))
                (txtGirdi.Text, txtCikti.Text) = (txtCikti.Text, txtGirdi.Text);
        }

        private void cmbHazirKalip_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbHazirKalip.SelectedIndex > 0 && cmbHazirKalip.SelectedItem is string secilen)
            {
                txtGirdi.Text = secilen;
                txtCikti.Clear();
            }
        }

        private void txtGirdi_TextChanged(object? sender, EventArgs e)
        {
            int bayt = Encoding.UTF8.GetByteCount(txtGirdi.Text);
            lblBaytBilgi.Text = $"{bayt} / 500 bayt";
            lblBaytBilgi.ForeColor = bayt > 500 ? Color.Red : Color.Gray;
        }

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            txtGirdi.Clear();
            txtCikti.Clear();
            cmbHazirKalip.SelectedIndex = 0;
        }

        private void btnPanoyaAl_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtCikti.Text))
            {
                Clipboard.SetText(txtCikti.Text);
                lblDurumBilgi.Text = "Çeviri metni panoya kopyalandı.";
            }
        }

        private void btnDisaAktar_Click(object? sender, EventArgs e)
        {
            if (_gecmisKayitlar.Count == 0) { MessageBox.Show("Dışa aktarılacak kayıt bulunmuyor.", "Bilgi"); return; }
            using SaveFileDialog sfd = new() { Filter = "Metin Dosyası (*.txt)|*.txt", FileName = $"SozlukGecmisi_{DateTime.Now:yyyyMMdd_HHmm}.txt" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var satirlar = _gecmisKayitlar.Select(k => $"[{k.Zaman}] ({k.Yon}) {k.OrijinalMetin} -> {k.CevrilmisMetin}");
                File.WriteAllLines(sfd.FileName, satirlar, Encoding.UTF8);
                lblDurumBilgi.Text = $"Dosya kaydedildi: {Path.GetFileName(sfd.FileName)}";
            }
        }
    }
}
