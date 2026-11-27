// Gerekli kütüphaneleri içe aktar
using Microsoft.AspNetCore.Mvc;
using FreelanceMarket.Models;
using FreelanceMarket.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;

// Proje ad alanını tanımla
namespace FreelanceMarket.Controllers
{
    // Hizmet alan / hizmet veren panellerini yöneten controller sınıfı
    public class PanelController : Controller
    {
        // Veritabanı bağlamını tutan alan
        private readonly AppDbContext _context;

        // Constructor: Veritabanı bağlamını enjekte et
        public PanelController(AppDbContext context)
        {
            _context = context;
        }

        // İş ilanlarını ve teklifleri listelemek için action
        public async Task<IActionResult> HizmetAlan(string? kategori = null)
        {
            // Session'dan kullanıcı ID'sini al
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                // Kullanıcı giriş yapmamışsa giriş sayfasına yönlendir
                return RedirectToAction("Giris", "Hesap");
            }

            // Veritabanından aktif iş ilanlarını çek (kullanıcının kendi ilanları hariç)
            var isIlanlari = await _context.IsIlanlari
                .Where(x => x.Aktif && x.KullaniciId != int.Parse(userId))
                .OrderByDescending(x => x.Tarih)
                .ToListAsync();

            // Kategoriye göre filtreleme yap
            if (!string.IsNullOrEmpty(kategori))
            {
                isIlanlari = isIlanlari.Where(x => x.Kategori == kategori).ToList();
            }

            // İş ilanlarını ve seçili kategoriyi ViewBag'e aktar
            ViewBag.IsIlanlari = isIlanlari;
            ViewBag.SeciliKategori = kategori;

            // Örnek teklifler (statik olarak tanımlanmış)
            var teklifler = new List<TeklifModel>
            {
                new TeklifModel { Id = 1, IsIlanId = 1, FreelancerAdi = "Mehmet Boyacı", TeklifFiyat = 3200, Aciklama = "10 yıllık deneyimim var, kaliteli iş çıkarırım.", Tarih = DateTime.Now.AddDays(-1), Durum = "Beklemede" },
                new TeklifModel { Id = 2, IsIlanId = 2, FreelancerAdi = "Ali Developer", TeklifFiyat = 14000, Aciklama = "React ve Node.js uzmanıyım, projeyi 2 haftada bitiririm.", Tarih = DateTime.Now.AddDays(-2), Durum = "Kabul" },
                new TeklifModel { Id = 3, IsIlanId = 3, FreelancerAdi = "Ayşe Aşçı", TeklifFiyat = 2300, Aciklama = "Profesyonel aşçıyım, lezzetli yemekler yaparım.", Tarih = DateTime.Now.AddDays(-3), Durum = "Beklemede" }
            };

            // Teklifleri tarihe göre sıralayıp ViewBag'e aktar
            ViewBag.Teklifler = teklifler.OrderByDescending(x => x.Tarih).ToList();

            // Kullanıcı bilgilerini veritabanından al
            var kullanici = await _context.Kullanicilar.FindAsync(int.Parse(userId));
                
            if (kullanici != null)
            {
                // Kullanıcı bilgilerini ViewBag'e aktar
                ViewBag.KullaniciBilgileri = new
                {
                    Id = kullanici.Id,
                    Ad = kullanici.Ad,
                    Soyad = kullanici.Soyad,
                    Email = kullanici.Email,
                    KullaniciAdi = kullanici.Email.Split('@')[0] // E-posta adresinden kullanıcı adı oluştur
                };

                // Kullanıcının verdiği teklifleri al ve ViewBag'e aktar
                var verdigimTeklifler = await _context.Teklifler
                    .Include(x => x.IsIlan)
                    .Where(x => x.FreelancerId == int.Parse(userId))
                    .OrderByDescending(x => x.Tarih)
                    .ToListAsync();

                ViewBag.VerdigimTeklifler = verdigimTeklifler;
            }
            else
            {
                // Kullanıcı bulunamazsa varsayılan bilgileri ViewBag'e aktar
                ViewBag.KullaniciBilgileri = new
                {
                    Id = 0,
                    Ad = "Kullanıcı",
                    Soyad = "Adı",
                    Email = "kullanici@email.com",
                    KullaniciAdi = "kullanici"
                };
                ViewBag.VerdigimTeklifler = new List<TeklifModel>();
            }

            // Bakiye bilgisini ViewBag'e aktar
            ViewBag.Bakiye = 1250.50m;

            // İlgili görünümü döndür
            return View("~/Views/Panel/HizmetAlan.cshtml");
        }

        // İş veren sayfasını görüntülemek için action
        public async Task<IActionResult> HizmetVeren()
        {
            // Session'dan kullanıcı ID'sini al
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
            {
                // Kullanıcı giriş yapmamışsa giriş sayfasına yönlendir
                return RedirectToAction("Giris", "Hesap");
            }

            // Kullanıcının iş ilanlarını veritabanından çek
            var ilanlarim = await _context.IsIlanlari
                .Where(x => x.KullaniciId == int.Parse(userId))
                .OrderByDescending(x => x.Tarih)
                .ToListAsync();

            // İş ilanlarını ViewBag'e aktar
            ViewBag.Ilanlarim = ilanlarim;

            // Kullanıcının aldığı teklifleri veritabanından çek
            var aldigimTeklifler = await _context.Teklifler
                .Include(x => x.IsIlan)
                .Where(x => x.IsIlan.KullaniciId == int.Parse(userId))
                .OrderByDescending(x => x.Tarih)
                .ToListAsync();

            // Alınan teklifleri ViewBag'e aktar
            ViewBag.AldigimTeklifler = aldigimTeklifler;

            // Kullanıcı bilgilerini veritabanından al
            var kullanici = await _context.Kullanicilar.FindAsync(int.Parse(userId));
                
            if (kullanici != null)
            {
                // Kullanıcı bilgilerini ViewBag'e aktar
                ViewBag.KullaniciBilgileri = new
                {
                    Id = kullanici.Id,
                    Ad = kullanici.Ad,
                    Soyad = kullanici.Soyad,
                    Email = kullanici.Email,
                    KullaniciAdi = kullanici.Email.Split('@')[0] // E-posta adresinden kullanıcı adı oluştur
                };
            }
            else
            {
                // Kullanıcı bulunamazsa varsayılan bilgileri ViewBag'e aktar
                ViewBag.KullaniciBilgileri = new
                {
                    Id = 0,
                    Ad = "Kullanıcı",
                    Soyad = "Adı",
                    Email = "kullanici@email.com",
                    KullaniciAdi = "kullanici"
                };
            }

            // Bakiye bilgisini ViewBag'e aktar
            ViewBag.Bakiye = 1250.50m;

            // İlgili görünümü döndür
            return View("~/Views/Panel/HizmetVeren.cshtml");
        }

        // Yeni iş ilanı oluşturmak için action
        [HttpPost]
        public async Task<IActionResult> IlanVer([FromBody] IsIlanModel model)
        {
            try
            {
                // Session'dan kullanıcı ID'sini al
                var userId = HttpContext.Session.GetString("UserId");
                if (string.IsNullOrEmpty(userId))
                {
                    return Json(new { success = false, message = "Oturum süreniz dolmuş. Lütfen tekrar giriş yapın." });
                }

                // Girdi doğrulaması yap
                if (string.IsNullOrEmpty(model.Baslik) || string.IsNullOrEmpty(model.Aciklama) ||
                    string.IsNullOrEmpty(model.Kategori) || string.IsNullOrEmpty(model.Konum) ||
                    model.Fiyat <= 0)
                {
                    return Json(new { success = false, message = "Tüm alanları doldurunuz." });
                }

                // İlan bilgilerini ayarla ve veritabanına kaydet
                model.KullaniciId = int.Parse(userId);
                model.Tarih = DateTime.Now;
                model.Aktif = true;

                _context.IsIlanlari.Add(model);
                await _context.SaveChangesAsync();

                // Başarılı yanıt döndür
                return Json(new { success = true, message = "İlan başarıyla yayınlandı!" });
            }
            catch (Exception ex)
            {
                // Hata durumunda hata mesajı döndür
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

        // Yeni teklif vermek için action
        [HttpPost]
        public async Task<IActionResult> TeklifVer([FromBody] TeklifModel model)
        {
            try
            {
                // Session'dan kullanıcı ID'sini al
                var userId = HttpContext.Session.GetString("UserId");
                if (string.IsNullOrEmpty(userId))
                {
                    return Json(new { success = false, message = "Oturum süreniz dolmuş. Lütfen tekrar giriş yapın." });
                }

                // Teklif fiyatı doğrulaması
                if (model.TeklifFiyat <= 0)
                {
                    return Json(new { success = false, message = "Geçerli bir fiyat giriniz." });
                }

                // Kullanıcı bilgilerini al
                var kullanici = await _context.Kullanicilar.FindAsync(int.Parse(userId));
                if (kullanici == null)
                {
                    return Json(new { success = false, message = "Kullanıcı bulunamadı." });
                }

                // Aynı ilana daha önce teklif verilmiş mi kontrol et
                var mevcutTeklif = await _context.Teklifler
                    .FirstOrDefaultAsync(x => x.FreelancerId == int.Parse(userId) && x.IsIlanId == model.IsIlanId);
                
                if (mevcutTeklif != null)
                {
                    return Json(new { success = false, message = "Bu ilana zaten teklif verdiniz." });
                }

                // Teklif bilgilerini ayarla ve veritabanına kaydet
                model.FreelancerId = int.Parse(userId);
                model.FreelancerAdi = kullanici.Ad + " " + kullanici.Soyad;
                model.Tarih = DateTime.Now;
                model.Durum = "Beklemede";

                _context.Teklifler.Add(model);
                await _context.SaveChangesAsync();

                // Başarılı yanıt döndür
                return Json(new { success = true, message = "Teklif başarıyla gönderildi!" });
            }
            catch (Exception ex)
            {
                // Hata durumunda hata mesajı döndür
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

        // Teklif durumunu güncellemek için action (HttpPost attribute'u iki kez tanımlanmış)
        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> TeklifDurumGuncelle([FromBody] TeklifDurumModel model)
        {
            try
            {
                // Teklifi veritabanından bul
                var teklif = await _context.Teklifler.FindAsync(model.TeklifId);
                if (teklif == null)
                {
                    return Json(new { success = false, message = "Teklif bulunamadı." });
                }

                // Teklif durumunu güncelle
                teklif.Durum = model.Durum;
                await _context.SaveChangesAsync();

                // Eğer teklif kabul edildiyse, diğer beklemedeki teklifleri reddet
                if (model.Durum == "Kabul")
                {
                    await _context.Teklifler
                        .Where(x => x.IsIlanId == teklif.IsIlanId && x.Id != teklif.Id && x.Durum == "Beklemede")
                        .ExecuteUpdateAsync(setters => setters.SetProperty(t => t.Durum, "Red"));
                }

                // Başarılı yanıt döndür
                return Json(new { success = true, message = "Teklif durumu güncellendi!" });
            }
            catch (Exception ex)
            {
                // Hata durumunda hata mesajı döndür
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

        // Teklifi güncellemek için action
        [HttpPost]
        public async Task<IActionResult> TeklifGuncelle([FromBody] TeklifModel model)
        {
            try
            {
                // Girdi doğrulaması
                if (model == null)
                {
                    return Json(new { success = false, message = "Geçersiz veri gönderildi." });
                }

                // Session'dan kullanıcı ID'sini al ve doğrula
                var userId = HttpContext.Session.GetString("UserId");
                if (string.IsNullOrEmpty(userId) || !int.TryParse(userId, out int parsedUserId))
                {
                    return Json(new { success = false, message = "Oturum süreniz dolmuş veya geçersiz kullanıcı ID'si. Lütfen tekrar giriş yapın." });
                }

                // Teklifi veritabanından bul
                var teklif = await _context.Teklifler.FindAsync(model.Id);
                if (teklif == null)
                {
                    return Json(new { success = false, message = "Teklif bulunamadı." });
                }

                // Teklifin sahibi kontrolü
                if (teklif.FreelancerId != parsedUserId)
                {
                    return Json(new { success = false, message = "Sadece kendi teklifinizi güncelleyebilirsiniz." });
                }

                // Teklif durum kontrolü
                if (teklif.Durum != "Beklemede")
                {
                    return Json(new { success = false, message = "Sadece beklemede olan teklif güncellenebilir." });
                }

                // Teklif fiyatı doğrulaması
                if (model.TeklifFiyat <= 0)
                {
                    return Json(new { success = false, message = "Geçerli bir fiyat girin." });
                }

                // Açıklama doğrulaması
                if (string.IsNullOrEmpty(model.Aciklama))
                {
                    return Json(new { success = false, message = "Açıklama alanı boş olamaz." });
                }

                // Teklif bilgilerini güncelle ve kaydet
                teklif.TeklifFiyat = model.TeklifFiyat;
                teklif.Aciklama = model.Aciklama;
                teklif.Tarih = DateTime.Now;
                await _context.SaveChangesAsync();

                // Başarılı yanıt döndür
                return Json(new
                {
                    success = true,
                    message = "Teklif başarıyla güncellendi!",
                    teklif = new
                    {
                        teklif.Id,
                        teklif.TeklifFiyat,
                        teklif.Aciklama,
                        teklif.Tarih,
                        teklif.Durum,
                        teklif.FreelancerId,
                        teklif.IsIlanId
                    }
                });
            }
            catch (Exception ex)
            {
                // Hata durumunda hata mesajı döndür
                return Json(new { success = false, message = $"Hata: {ex.Message}" });
            }
        }

        // Teklifi silmek için action
        [HttpPost]
        public async Task<IActionResult> TeklifSil([FromBody] int teklifId)
        {
            try
            {
                // Session'dan kullanıcı ID'sini al
                var userId = HttpContext.Session.GetString("UserId");
                if (string.IsNullOrEmpty(userId))
                    return Json(new { success = false, message = "Oturum süreniz dolmuş. Lütfen tekrar giriş yapın." });

                // Teklifi veritabanından bul
                var teklif = await _context.Teklifler.FindAsync(teklifId);
                if (teklif == null)
                    return Json(new { success = false, message = "Teklif bulunamadı." });

                // Teklifin sahibi kontrolü
                if (teklif.FreelancerId != int.Parse(userId))
                    return Json(new { success = false, message = "Sadece kendi teklifinizi silebilirsiniz." });

                // Teklif durum kontrolü
                if (teklif.Durum != "Beklemede")
                    return Json(new { success = false, message = "Sadece beklemede olan teklif silinebilir." });

                // Teklifi veritabanından sil
                _context.Teklifler.Remove(teklif);
                await _context.SaveChangesAsync();

                // Başarılı yanıt döndür
                return Json(new { success = true, message = "Teklif silindi!" });
            }
            catch (Exception ex)
            {
                // Hata durumunda hata mesajı döndür
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

        // Kullanıcı profilini güncellemek için action
        [HttpPost]
        public async Task<IActionResult> ProfilGuncelle([FromBody] Kullanici model)
        {
            try
            {
                // Kullanıcıyı veritabanından bul
                var kullanici = await _context.Kullanicilar.FindAsync(model.Id);
                if (kullanici != null)
                {
                    // Kullanıcı bilgilerini güncelle
                    kullanici.Ad = model.Ad;
                    kullanici.Soyad = model.Soyad;
                    kullanici.Email = model.Email;
                    
                    // Şifre güncelleme kontrolü
                    if (!string.IsNullOrEmpty(model.Sifre))
                    {
                        kullanici.Sifre = model.Sifre;
                    }

                    // Değişiklikleri kaydet
                    await _context.SaveChangesAsync();

                    // Başarılı yanıt döndür
                    return Json(new { success = true, message = "Profil güncellendi!" });
                }

                // Kullanıcı bulunamazsa hata döndür
                return Json(new { success = false, message = "Kullanıcı bulunamadı." });
            }
            catch (Exception ex)
            {
                // Hata durumunda hata mesajı döndür
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

        // İş ilanını silmek için action
        [HttpPost]
        public async Task<IActionResult> IlanSil([FromBody] int ilanId)
        {
            try
            {
                // Session'dan kullanıcı ID'sini al
                var userId = HttpContext.Session.GetString("UserId");
                if (string.IsNullOrEmpty(userId))
                    return Json(new { success = false, message = "Oturum süreniz dolmuş. Lütfen tekrar giriş yapın." });

                // İlanı veritabanından bul
                var ilan = await _context.IsIlanlari.FindAsync(ilanId);
                if (ilan == null)
                    return Json(new { success = false, message = "İlan bulunamadı." });

                // İlanın sahibi kontrolü
                if (ilan.KullaniciId != int.Parse(userId))
                    return Json(new { success = false, message = "Sadece kendi ilanınızı silebilirsiniz." });

                // İlanı veritabanından sil
                _context.IsIlanlari.Remove(ilan);
                await _context.SaveChangesAsync();

                // Başarılı yanıt döndür
                return Json(new { success = true, message = "İlan silindi!" });
            }
            catch (Exception ex)
            {
                // Hata durumunda hata mesajı döndür
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

        // İş ilanını güncellemek için action
        [HttpPost]
        public async Task<IActionResult> IlanGuncelle([FromBody] IsIlanModel model)
        {
            try
            {
                // Session'dan kullanıcı ID'sini al
                var userId = HttpContext.Session.GetString("UserId");
                if (string.IsNullOrEmpty(userId))
                    return Json(new { success = false, message = "Oturum süreniz dolmuş. Lütfen tekrar giriş yapın." });

                // İlanı veritabanından bul
                var ilan = await _context.IsIlanlari.FindAsync(model.Id);
                if (ilan == null)
                    return Json(new { success = false, message = "İlan bulunamadı." });

                // İlanın sahibi kontrolü
                if (ilan.KullaniciId != int.Parse(userId))
                    return Json(new { success = false, message = "Sadece kendi ilanınızı güncelleyebilirsiniz." });

                // İlan bilgilerini güncelle
                ilan.Baslik = model.Baslik;
                ilan.Aciklama = model.Aciklama;
                ilan.Kategori = model.Kategori;
                ilan.Konum = model.Konum;
                ilan.Fiyat = model.Fiyat;
                ilan.Aktif = model.Aktif;
                ilan.Tarih = DateTime.Now;

                // Değişiklikleri kaydet
                await _context.SaveChangesAsync();

                // Başarılı yanıt döndür
                return Json(new {
                    success = true,
                    message = "İlan güncellendi!",
                    ilan = new {
                        ilan.Id,
                        ilan.Baslik,
                        ilan.Aciklama,
                        ilan.Kategori,
                        ilan.Konum,
                        ilan.Fiyat,
                        ilan.Aktif,
                        Tarih = ilan.Tarih.ToString("yyyy-MM-dd")
                    }
                });
            }
            catch (Exception ex)
            {
                // Hata durumunda hata mesajı döndür
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }
    }
}