using System.ComponentModel.DataAnnotations;

namespace FreelanceMarket.Models
{
    public class IlanModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Baslik { get; set; } = string.Empty;

        [Required]
        public string Aciklama { get; set; } = string.Empty;

        [Required]
        public string Kategori { get; set; } = string.Empty;

        public string ResimUrl { get; set; } = string.Empty;
    }

    public class IsIlanModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Baslik { get; set; } = string.Empty;

        [Required]
        public string Aciklama { get; set; } = string.Empty;

        [Required]
        public string Kategori { get; set; } = string.Empty;

        public string Konum { get; set; } = string.Empty;

        public decimal Fiyat { get; set; }

        public string MusteriAdi { get; set; } = string.Empty;

        public int MusteriId { get; set; } // Veritabanı için kullanıcı ID'si

        public int KullaniciId { get; set; } // İlanı veren kullanıcının ID'si

        public DateTime Tarih { get; set; } = DateTime.Now;

        public bool Aktif { get; set; } = true;
    }

    public class TeklifModel
    {
        [Key]
        public int Id { get; set; }

        public int IsIlanId { get; set; }

        public string FreelancerAdi { get; set; } = string.Empty;

        public int FreelancerId { get; set; } // Teklif veren kullanıcının ID'si

        public decimal TeklifFiyat { get; set; }

        public string Aciklama { get; set; } = string.Empty;

        public DateTime Tarih { get; set; } = DateTime.Now;

        public string Durum { get; set; } = "Beklemede"; // Beklemede, Kabul, Red

        // Navigation properties için
        public virtual IsIlanModel IsIlan { get; set; }
    }

    public class KullaniciTercihModel
    {
        [Key]
        public int Id { get; set; }

        public int KullaniciId { get; set; }

        public string TercihTipi { get; set; } = string.Empty; // "HizmetVer" veya "HizmetAl"

        public string SecilenKategori { get; set; } = string.Empty;

        public DateTime Tarih { get; set; } = DateTime.Now;
    }

    public class TeklifDurumModel
    {
        public int TeklifId { get; set; }
        public string Durum { get; set; } = string.Empty;
    }
} 