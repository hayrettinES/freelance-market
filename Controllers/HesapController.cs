// Gerekli kütüphaneleri içe aktar
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FreelanceMarket.Models;
using FreelanceMarket.Data;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;
using System.Linq;
using Microsoft.AspNetCore.Http;

// Proje ad alanını tanımla
namespace FreelanceMarket.Controllers
{
    // İlk ekran işlemlerini yöneten controller sınıfı
    public class HesapController : Controller
    {
        // Veritabanı bağlamını tutan alan
        private readonly AppDbContext _context;

        // private static Dictionary<string, string> _kullaniciBilgileri = new Dictionary<string, string>();

        // Constructor: Veritabanı bağlamını enjekte et
        public HesapController(AppDbContext context)
        {
            _context = context;
        }

        // Giriş sayfasını görüntülemek için action
        public IActionResult Giris()
        {
            // Giriş görünümünü döndür
            return View("~/Views/Hesap/Giris.cshtml");
        }

        // Giriş işlemini gerçekleştirmek için action (POST)
        [HttpPost]
        public async Task<IActionResult> GirisPost([FromBody] Kullanici model)
        {
            // E-posta ve şifre alanlarının dolu olup olmadığını kontrol et
            if (string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Sifre))
            {
                return Json(new { success = false, message = "E-posta ve şifre alanları zorunludur." });
            }

            // Veritabanında kullanıcıyı e-posta ve şifre ile ara
            var kullanici = await _context.Kullanicilar.FirstOrDefaultAsync(x => x.Email == model.Email && x.Sifre == model.Sifre);
            if (kullanici != null)
            {
                // HizmetTipi null ise varsayılan olarak HizmetAl ata
                if (string.IsNullOrEmpty(kullanici.HizmetTipi))
                {
                    kullanici.HizmetTipi = "HizmetAl";
                    await _context.SaveChangesAsync();
                }

                // Kullanıcı bilgilerini session'a kaydet
                HttpContext.Session.SetString("UserId", kullanici.Id.ToString());
                HttpContext.Session.SetString("UserEmail", kullanici.Email);
                HttpContext.Session.SetString("UserName", kullanici.Ad + " " + kullanici.Soyad);
                HttpContext.Session.SetString("UserServiceType", kullanici.HizmetTipi ?? "HizmetAl");

                // Kullanıcının hizmet tipine göre yönlendirme URL'sini belirle
                string redirectUrl;
                if (kullanici.HizmetTipi == "HizmetVer")
                {
                    redirectUrl = "/Panel/HizmetVeren";
                }
                else
                {
                    redirectUrl = "/Panel/HizmetAlan";
                }

                // Hata ayıklama için konsola log yaz
                Console.WriteLine($"Kullanıcı giriş yaptı: {kullanici.Email}, HizmetTipi: {kullanici.HizmetTipi}, Yönlendirilecek: {redirectUrl}");

                // Başarılı yanıt döndür
                return Json(new {
                    success = true,
                    redirectUrl = redirectUrl
                });
            }

            // Kullanıcı bulunamazsa hata mesajı döndür
            return Json(new {
                success = false,
                message = "E-posta veya şifre hatalı."
            });
        }

        // Kayıt sayfasını görüntülemek için action
        public IActionResult Kayit()
        {
            // Kayıt görünümünü döndür
            return View("~/Views/Hesap/Kayit.cshtml");
        }

        // Kayıt işlemini gerçekleştirmek için action (POST)
        [HttpPost]
        public async Task<IActionResult> Kayit([FromBody] Kullanici model)
        {
            try
            {
                // Gerekli alanların dolu olup olmadığını kontrol et
                if (string.IsNullOrEmpty(model.Ad) || string.IsNullOrEmpty(model.Soyad) ||
                    string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Sifre) ||
                    string.IsNullOrEmpty(model.SifreTekrar))
                {
                    return Json(new { success = false, message = "Tüm alanları doldurunuz." });
                }

                // Şifrelerin eşleşip eşleşmediğini kontrol et
                if (model.Sifre != model.SifreTekrar)
                {
                    return Json(new { success = false, message = "Şifreler eşleşmiyor." });
                }

                // E-posta adresinin veritabanında zaten kullanılıp kullanılmadığını kontrol et
                var mevcutKullanici = await _context.Kullanicilar.AnyAsync(x => x.Email == model.Email);
                if (mevcutKullanici)
                {
                    return Json(new { success = false, message = "Bu e-posta adresi zaten kullanılıyor." });
                }

                // Kullanıcıyı veritabanına kaydet
                _context.Kullanicilar.Add(model);
                await _context.SaveChangesAsync();

                // Başarılı kayıt sonrası giriş sayfasına yönlendirme bilgisi döndür
                return Json(new {
                    success = true,
                    message = "Kayıt başarılı. Giriş yapabilirsiniz.",
                    redirectUrl = "/Hesap/Giris"
                });
            }
            catch (Exception ex)
            {
                // Hata durumunda hata mesajı döndür
                return Json(new { success = false, message = "Hata: " + ex.Message });
            }
        }

        // Ana ekranı görüntülemek için action
        public IActionResult AnaSayfa(string kategori = null, string arama = null)
        {
            // Örnek ilanlar listesi oluştur
            var ilanlar = new List<IlanModel>();
            ilanlar.AddRange(new[] {
                new IlanModel { Baslik = "İç Cephe Boyama", Aciklama = "Salon, oda ve mutfak için özenli boyama işlemleri.", Kategori = "Boyacılık", ResimUrl = "/images/İcCepheBoyama.jpg" },
                new IlanModel { Baslik = "Ofis Renk Yenileme", Aciklama = "Çalışma alanınıza uygun renk çözümleri ve boyama.", Kategori = "Boyacılık", ResimUrl = "/images/ofisRenkYenileme.jpg" },
                new IlanModel { Baslik = "Profesyonel Badana", Aciklama = "Alanında uzman ekiplerle hızlı ve temiz badana işleri.", Kategori = "Boyacılık", ResimUrl = "/images/profesyonelBadana.jpg" },
                new IlanModel { Baslik = "Yenileme Boyası", Aciklama = "Eskiyen duvarları ilk günkü gibi canlandırıyoruz.", Kategori = "Boyacılık", ResimUrl = "/images/yenilemeBoyası.jpg" },
                new IlanModel { Baslik = "Cephe Boyama Hizmeti", Aciklama = "Binanızın dış cephesine özel dayanıklı boyalar.", Kategori = "Boyacılık", ResimUrl = "/images/cepheboyamahizmeti.jpg" },

                new IlanModel { Baslik = "Kurumsal Web Tasarımı", Aciklama = "Şirketiniz için modern ve SEO uyumlu web sitesi.", Kategori = "Yazılım", ResimUrl = "/images/kurumsalWebTasarımı.jpg" },
                new IlanModel { Baslik = "Mobil Çözüm Geliştirme", Aciklama = "Android ve iOS platformlarına özel uygulamalar.", Kategori = "Yazılım", ResimUrl = "/images/mobilÇözümGeliştirme.jpg" },
                new IlanModel { Baslik = "Online Mağaza Kurulumu", Aciklama = "E-ticaret sistemleri ve ödeme entegrasyonu.", Kategori = "Yazılım", ResimUrl = "/images/onlineMağazaKurulumu.jpg" },
                new IlanModel { Baslik = "3D Oyun Tasarımı", Aciklama = "Unity ile mobil ve masaüstü oyun projeleri.", Kategori = "Yazılım", ResimUrl = "/images/3DOyunTasarımı.jpg" },
                new IlanModel { Baslik = "Veri Bilimi Çözümleri", Aciklama = "Büyük veri analizi, görselleştirme ve raporlama.", Kategori = "Yazılım", ResimUrl = "/images/veriBilimiÇözümleri.jpg" },

                new IlanModel { Baslik = "Ev Hijyen Paketi", Aciklama = "Detaylı temizlik, cam ve yer silme hizmeti.", Kategori = "Temizlik", ResimUrl = "/images/evHijyenPaketi.jpg" },
                new IlanModel { Baslik = "Ofis Günlük Temizliği", Aciklama = "Kurumsal firmalar için periyodik temizlik hizmeti.", Kategori = "Temizlik", ResimUrl = "/images/ofisGünlükTemizliği.jpg" },
                new IlanModel { Baslik = "İnşaat Artığı Temizliği", Aciklama = "Tadilat sonrası detaylı temizlik işlemleri.", Kategori = "Temizlik", ResimUrl = "/images/inşaatArtığıTemizliği.jpg" },
                new IlanModel { Baslik = "Yerinde Halı Temizliği", Aciklama = "Ev veya iş yerinizde halı yıkama hizmeti.", Kategori = "Temizlik", ResimUrl = "/images/yerindeHalıTemizliği.jpg" },
                new IlanModel { Baslik = "Cam Parlatma Hizmeti", Aciklama = "İç-dış cam temizliği ve detaylı bakım.", Kategori = "Temizlik", ResimUrl = "/images/camParlatmaHizmeti.jpg" },

                new IlanModel { Baslik = "Ev Taşıma Hizmeti", Aciklama = "Ambalajlı, sigortalı ve hızlı taşıma.", Kategori = "Nakliyat", ResimUrl = "/images/evTaşımaHizmeti.jpg" },
                new IlanModel { Baslik = "Kurumsal Taşımacılık", Aciklama = "Ofis mobilyaları ve teknolojik ekipman taşıma.", Kategori = "Nakliyat", ResimUrl = "/images/kurumsalTaşımacılık.jpg" },
                new IlanModel { Baslik = "Az Eşya Nakliyesi", Aciklama = "Uygun fiyatlı küçük çaplı taşımacılık.", Kategori = "Nakliyat", ResimUrl = "/images/azEşyaNakliyesi.jpg" },
                new IlanModel { Baslik = "Çiçek Bakım Hizmeti", Aciklama = "Özel ilgi isteyen çiçeklere istediğini vermek", Kategori = "Bahçe Bakımı", ResimUrl = "/images/th (10).jpg" },
                new IlanModel { Baslik = "Eşya Depolama", Aciklama = "Kısa ve uzun vadeli eşya saklama alanları.", Kategori = "Nakliyat", ResimUrl = "/images/eşyaDepolama.jpg" },
            });

            // Kategoriye göre filtreleme yap
            if (!string.IsNullOrEmpty(kategori))
            {
                ilanlar = ilanlar.Where(x => x.Kategori == kategori).ToList();
            }

            // Arama kelimesine göre filtreleme yap
            if (!string.IsNullOrEmpty(arama))
            {
                ilanlar = ilanlar.Where(x => 
                    x.Baslik.Contains(arama, StringComparison.OrdinalIgnoreCase) || 
                    x.Aciklama.Contains(arama, StringComparison.OrdinalIgnoreCase) ||
                    x.Kategori.Contains(arama, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            // İlanları rastgele sırala
            var rnd = new Random();
            ilanlar = ilanlar.OrderBy(x => rnd.Next()).ToList();

            // Ana ekran görünümüne ilanları aktar
            return View("~/Views/Hesap/AnaSayfa.cshtml", ilanlar);
        }

        // Çıkış işlemini gerçekleştirmek için action
        public IActionResult Logout()
        {
            // Session'ı temizle
            HttpContext.Session.Clear();
            // Giriş sayfasına yönlendir
            return RedirectToAction("Giris");
        }
    }
}