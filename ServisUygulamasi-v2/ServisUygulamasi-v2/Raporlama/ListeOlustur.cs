using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iTextSharp.text.pdf;
using iTextSharp.text;
using ServisUygulamasi.Modeller;

namespace ServisUygulamasi.Raporlama
{

    public class ListeOlustur
    {
        public static void OgrenciListesiPdf(List<OgrenciBilgileri> ogrenciler, string dosyaYolu)
        {
           
            Document doc = new Document(PageSize.A4.Rotate(), 20f, 20f, 25f, 20f);
            PdfWriter.GetInstance(doc, new FileStream(dosyaYolu, FileMode.Create));
            doc.Open();

            
            string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
            BaseFont bfTurkish = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

            iTextSharp.text.Font baslikFont = new iTextSharp.text.Font(bfTurkish, 16, iTextSharp.text.Font.BOLD, new BaseColor(44, 62, 80));
            iTextSharp.text.Font altBaslikFont = new iTextSharp.text.Font(bfTurkish, 10, iTextSharp.text.Font.NORMAL, new BaseColor(127, 140, 141));
            iTextSharp.text.Font headerFont = new iTextSharp.text.Font(bfTurkish, 9, iTextSharp.text.Font.BOLD, BaseColor.WHITE);
            iTextSharp.text.Font cellFont = new iTextSharp.text.Font(bfTurkish, 8, iTextSharp.text.Font.NORMAL, new BaseColor(52, 73, 94));
            iTextSharp.text.Font vurguFont = new iTextSharp.text.Font(bfTurkish, 8, iTextSharp.text.Font.BOLD, new BaseColor(231, 76, 60));

           
            Paragraph baslik = new Paragraph("ÖĞRENCİ SERVİS LİSTESİ", baslikFont);
            baslik.Alignment = Element.ALIGN_CENTER;
            baslik.SpacingAfter = 5f;
            doc.Add(baslik);

           
            Paragraph altBaslik = new Paragraph($"Oluşturulma: {DateTime.Now:dd.MM.yyyy HH:mm} | Toplam: {ogrenciler.Count} Öğrenci", altBaslikFont);
            altBaslik.Alignment = Element.ALIGN_CENTER;
            altBaslik.SpacingAfter = 15f;
            doc.Add(altBaslik);

            PdfPTable table = new PdfPTable(9);
            table.WidthPercentage = 100;
            table.SpacingBefore = 10f;
            table.SpacingAfter = 20f;

            
            float[] widths = { 4f, 14f, 7f, 16f, 14f, 11f, 9f, 10f, 15f };
            table.SetWidths(widths);

            string[] basliklar = { "NO", "ÖĞRENCİ", "SINIF", "OKUL", "VELİ", "TELEFON", "ÜCRET", "KAYIT TARİHİ", "ADRES" };

            BaseColor headerColor = new BaseColor(52, 152, 219);

            foreach (var baslikMetin in basliklar)
            {
                PdfPCell cell = new PdfPCell(new Phrase(baslikMetin, headerFont));
                cell.BackgroundColor = headerColor;
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.Padding = 7;
                cell.BorderWidth = 0.5f;
                cell.BorderColor = BaseColor.WHITE;
                cell.MinimumHeight = 25f;
                table.AddCell(cell);
            }

            for (int i = 0; i < ogrenciler.Count; i++)
            {
                var ogrenci = ogrenciler[i];

                BaseColor rowColor = (i % 2 == 0) ? new BaseColor(248, 249, 250) : new BaseColor(241, 243, 245);
                BaseColor borderColor = new BaseColor(226, 230, 234);

                table.AddCell(CreateCell((i + 1).ToString(), cellFont, rowColor, borderColor, Element.ALIGN_CENTER));

                string ogrenciAdSoyad = $"{ogrenci.Ad} {ogrenci.Soyad}";
                table.AddCell(CreateCell(ogrenciAdSoyad, vurguFont, rowColor, borderColor, Element.ALIGN_LEFT));

                table.AddCell(CreateCell(ogrenci.Sinif ?? "-", cellFont, rowColor, borderColor, Element.ALIGN_CENTER));

                string okul = KisaltMetin(ogrenci.Okul, 25);
                table.AddCell(CreateCell(okul, cellFont, rowColor, borderColor, Element.ALIGN_LEFT));

                string veliAd = KisaltMetin(ogrenci.VeliAd, 20);
                table.AddCell(CreateCell(veliAd, cellFont, rowColor, borderColor, Element.ALIGN_LEFT));

                string telefon = FormatTelefon(ogrenci.VeliTel);
                table.AddCell(CreateCell(telefon, cellFont, rowColor, borderColor, Element.ALIGN_CENTER));

                string ucret = ogrenci.Fiyat > 0 ? ogrenci.Fiyat.ToString("C0") : "-";
                table.AddCell(CreateCell(ucret, vurguFont, rowColor, borderColor, Element.ALIGN_RIGHT));

                string kayitTarihi = ogrenci.KayitTarihi.ToString("dd.MM.yyyy");
                table.AddCell(CreateCell(kayitTarihi, cellFont, rowColor, borderColor, Element.ALIGN_CENTER));

                string adres = KisaltMetin(ogrenci.Adres, 30);
                table.AddCell(CreateCell(adres, cellFont, rowColor, borderColor, Element.ALIGN_LEFT));
            }

            doc.Add(table);


            if (ogrenciler.Any())
            {
                doc.Add(new Paragraph(" "));

                var ozetFont = new iTextSharp.text.Font(bfTurkish, 9, iTextSharp.text.Font.NORMAL, new BaseColor(88, 88, 88));
                decimal toplamGelir = ogrenciler.Sum(o => o.Fiyat);

                Paragraph ozet = new Paragraph($"ÖZET: {ogrenciler.Count} öğrenci | Toplam aylık gelir: {toplamGelir:C0}", ozetFont);
                ozet.Alignment = Element.ALIGN_RIGHT;
                doc.Add(ozet);
            }

            doc.Close();
        }

        private static PdfPCell CreateCell(string text, iTextSharp.text.Font font, BaseColor bgColor, BaseColor borderColor, int alignment)
        {
            PdfPCell cell = new PdfPCell(new Phrase(text, font));
            cell.BackgroundColor = bgColor;
            cell.Padding = 5;
            cell.BorderWidth = 0.5f;
            cell.BorderColor = borderColor;
            cell.HorizontalAlignment = alignment;
            cell.VerticalAlignment = Element.ALIGN_MIDDLE;
            return cell;
        }


        private static string KisaltMetin(string metin, int maxUzunluk)
        {
            if (string.IsNullOrEmpty(metin)) return "-";
            return metin.Length <= maxUzunluk ? metin : metin.Substring(0, maxUzunluk - 3) + "...";
        }


        private static string FormatTelefon(string telefon)
        {
            if (string.IsNullOrEmpty(telefon)) return "-";

            string temiz = new string(telefon.Where(char.IsDigit).ToArray());
            if (temiz.Length == 10)
            {
                return $"{temiz.Substring(0, 3)} {temiz.Substring(3, 3)} {temiz.Substring(6, 2)} {temiz.Substring(8, 2)}";
            }
            if (temiz.Length == 11)
            {
                return $"{temiz.Substring(0, 4)} {temiz.Substring(4, 3)} {temiz.Substring(7, 2)} {temiz.Substring(9, 2)}";
            }
            return telefon;
        }
    }
}



