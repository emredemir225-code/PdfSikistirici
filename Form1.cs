using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using PdfSharp.Pdf;
using PdfSharp.Pdf.Advanced;
using PdfSharp.Pdf.IO;
using SkiaSharp;

namespace PdfSikistirici
{
    public partial class Form1 : Form
    {
        private List<string> islemListesi = new List<string>();

        public Form1()
        {
            InitializeComponent();

            cmbSeviye.Items.Add("Düşük Sıkıştırma (Yüksek Kalite)");
            cmbSeviye.Items.Add("Önerilen Sıkıştırma (Dengeli)");
            cmbSeviye.Items.Add("Aşırı Sıkıştırma (En Küçük Boyut)");
            cmbSeviye.SelectedIndex = 1;
        }

        private void btnDosyaSec_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "PDF Dosyaları|*.pdf";
                ofd.Title = "Sıkıştırılacak PDF Dosyalarını Seçin";
                ofd.Multiselect = true;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    ListeyiGuncelle(ofd.FileNames);
                }
            }
        }

        private void btnKlasorSec_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "PDF dosyalarının bulunduğu klasörü seçin";

                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    string[] dosyalar = Directory.GetFiles(fbd.SelectedPath, "*.pdf");
                    ListeyiGuncelle(dosyalar);
                }
            }
        }

        private void Form1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
            else
                e.Effect = DragDropEffects.None;
        }

        private void Form1_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data == null) return;

            string[] suruklenenYollar = (string[])e.Data.GetData(DataFormats.FileDrop);
            List<string> bulunanPdfler = new List<string>();

            foreach (string yol in suruklenenYollar)
            {
                if (Directory.Exists(yol))
                    bulunanPdfler.AddRange(Directory.GetFiles(yol, "*.pdf"));
                else if (File.Exists(yol) && Path.GetExtension(yol).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
                    bulunanPdfler.Add(yol);
            }

            ListeyiGuncelle(bulunanPdfler.ToArray());
        }

        private void ListeyiGuncelle(string[] yeniDosyalar)
        {
            islemListesi = yeniDosyalar.Distinct().ToList();
            lstLog.Items.Clear();

            if (islemListesi.Count == 0)
            {
                txtBilgi.Text = "Uygun PDF dosyası bulunamadı.";
                return;
            }

            txtBilgi.Text = islemListesi.Count == 1
                ? Path.GetFileName(islemListesi[0])
                : $"{islemListesi.Count} adet PDF seçildi";

            foreach (string dosya in islemListesi)
            {
                long boyutKb = new FileInfo(dosya).Length / 1024;
                lstLog.Items.Add($"[HAZIR] {Path.GetFileName(dosya)} ({boyutKb} KB)");
            }
        }

        private async void btnSikistir_Click(object sender, EventArgs e)
        {
            if (islemListesi.Count == 0)
            {
                MessageBox.Show("Lütfen önce PDF dosyası/klasörü seçin veya pencereye sürükleyin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int jpegKalitesi = 60;
            int maxPiksel = 1500;

            switch (cmbSeviye.SelectedIndex)
            {
                case 0: jpegKalitesi = 85; maxPiksel = 2400; break;
                case 1: jpegKalitesi = 60; maxPiksel = 1500; break;
                case 2: jpegKalitesi = 35; maxPiksel = 1000; break;
            }

            btnSikistir.Enabled = false;
            btnDosyaSec.Enabled = false;
            btnKlasorSec.Enabled = false;
            pbIlerleme.Minimum = 0;
            pbIlerleme.Maximum = islemListesi.Count;
            pbIlerleme.Value = 0;
            lstLog.Items.Clear();

            long toplamEskiBoyut = 0;
            long toplamYeniBoyut = 0;

            await Task.Run(() =>
            {
                for (int i = 0; i < islemListesi.Count; i++)
                {
                    string mevcutDosya = islemListesi[i];
                    string dosyaAdi = Path.GetFileName(mevcutDosya);
                    string kaynakKlasor = Path.GetDirectoryName(mevcutDosya);

                    string hedefKlasor = Path.Combine(kaynakKlasor, "Sikistirilmis_PDFler");
                    Directory.CreateDirectory(hedefKlasor);
                    string hedefDosya = Path.Combine(hedefKlasor, dosyaAdi);

                    try
                    {
                        PdfSikistir(mevcutDosya, hedefDosya, jpegKalitesi, maxPiksel);

                        long eskiKb = new FileInfo(mevcutDosya).Length / 1024;
                        long yeniKb = new FileInfo(hedefDosya).Length / 1024;
                        toplamEskiBoyut += eskiKb;
                        toplamYeniBoyut += yeniKb;

                        double kazanc = eskiKb > 0 ? 100.0 - ((double)yeniKb / eskiKb * 100.0) : 0;

                        this.Invoke((MethodInvoker)delegate
                        {
                            pbIlerleme.Value = i + 1;
                            lstLog.Items.Add($"[BAŞARILI] {dosyaAdi} | {eskiKb} KB -> {yeniKb} KB (%{kazanc:F1})");
                            lstLog.TopIndex = lstLog.Items.Count - 1;
                        });
                    }
                    catch (Exception ex)
                    {
                        this.Invoke((MethodInvoker)delegate
                        {
                            pbIlerleme.Value = i + 1;
                            lstLog.Items.Add($"[HATA] {dosyaAdi} -> {ex.Message}");
                        });
                    }
                }
            });

            double toplamKazanc = toplamEskiBoyut > 0 ? 100.0 - ((double)toplamYeniBoyut / toplamEskiBoyut * 100.0) : 0;
            lstLog.Items.Add("--------------------------------------------------");
            lstLog.Items.Add($"BİTTİ! Toplam: {toplamEskiBoyut / 1024.0:F2} MB -> {toplamYeniBoyut / 1024.0:F2} MB (%{toplamKazanc:F1} kazanç)");

            btnSikistir.Enabled = true;
            btnDosyaSec.Enabled = true;
            btnKlasorSec.Enabled = true;
            MessageBox.Show("Sıkıştırma tamamlandı!\nDosyalar kaynak dizindeki 'Sikistirilmis_PDFler' klasörüne kaydedildi.", "Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void PdfSikistir(string kaynakYol, string hedefYol, int kalite, int maxBoyut)
        {
            using (PdfDocument belge = PdfReader.Open(kaynakYol, PdfDocumentOpenMode.Modify))
            {
                belge.Options.FlateEncodeMode = PdfFlateEncodeMode.BestCompression;
                belge.Options.UseFlateDecoderForJpegImages = PdfUseFlateDecoderForJpegImages.Never;
                belge.Options.CompressContentStreams = true;

                foreach (PdfPage sayfa in belge.Pages)
                {
                    PdfDictionary kaynaklar = sayfa.Elements.GetDictionary("/Resources");
                    if (kaynaklar == null) continue;

                    PdfDictionary xObjects = kaynaklar.Elements.GetDictionary("/XObject");
                    if (xObjects == null) continue;

                    foreach (var oge in xObjects.Elements.Values)
                    {
                        if (oge is PdfReference referans && referans.Value is PdfDictionary xObject)
                        {
                            if (xObject.Elements.GetString("/Subtype") == "/Image")
                                GorseliOptimizeEt(xObject, kalite, maxBoyut);
                        }
                    }
                }

                belge.Save(hedefYol);
            }
        }

        private void GorseliOptimizeEt(PdfDictionary gorselNesnesi, int kalite, int maxBoyut)
        {
            try
            {
                string filtre = gorselNesnesi.Elements.GetName("/Filter");
                if (filtre != "/DCTDecode") return;

                byte[] hamVeri = gorselNesnesi.Stream.Value;
                if (hamVeri == null || hamVeri.Length == 0) return;

                using (SKBitmap orijinalBitmap = SKBitmap.Decode(hamVeri))
                {
                    if (orijinalBitmap == null) return;

                    int yeniGenislik = orijinalBitmap.Width;
                    int yeniYukseklik = orijinalBitmap.Height;

                    if (yeniGenislik > maxBoyut || yeniYukseklik > maxBoyut)
                    {
                        double oran = Math.Min((double)maxBoyut / yeniGenislik, (double)maxBoyut / yeniYukseklik);
                        yeniGenislik = (int)(yeniGenislik * oran);
                        yeniYukseklik = (int)(yeniYukseklik * oran);
                    }

                    SKImageInfo yeniBilgi = new SKImageInfo(yeniGenislik, yeniYukseklik);
                    using (SKBitmap kucultulmusBitmap = orijinalBitmap.Resize(yeniBilgi, SKFilterQuality.Medium))
                    using (SKImage resim = SKImage.FromBitmap(kucultulmusBitmap))
                    using (SKData sikistirilmisVeri = resim.Encode(SKEncodedImageFormat.Jpeg, kalite))
                    {
                        byte[] yeniBytes = sikistirilmisVeri.ToArray();

                        if (yeniBytes.Length < hamVeri.Length)
                        {
                            gorselNesnesi.Stream.Value = yeniBytes;
                            gorselNesnesi.Elements.SetInteger("/Width", yeniGenislik);
                            gorselNesnesi.Elements.SetInteger("/Height", yeniYukseklik);
                            gorselNesnesi.Elements.SetName("/ColorSpace", "/DeviceRGB");
                            gorselNesnesi.Elements.SetInteger("/BitsPerComponent", 8);
                        }
                    }
                }
            }
                catch
                {
                    // Hatalı veya şifreli görselleri atla
                }
            }
        }
    }
