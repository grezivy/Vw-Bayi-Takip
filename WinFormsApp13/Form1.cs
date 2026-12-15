using MaterialSkin;
using MaterialSkin.Controls;
using Microsoft.EntityFrameworkCore;

namespace WinFormsApp13
{
    public partial class Form1 : MaterialForm
    {
        int seciliAracID = 0;

        public Form1()
        {
            InitializeComponent();
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(Primary.BlueGrey800, Primary.BlueGrey900, Primary.BlueGrey500, Accent.LightBlue200, TextShade.WHITE);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ModelleriYukle();
        }

        // 1. Benzersiz VW Modellerini Ýlk ListBox'a Yükle
        private void ModelleriYukle()
        {
            using (var db = new MyDBContext())
            {
                var modeller = db.AracStoklar
                                 .Select(x => x.ModelAdi)
                                 .Distinct()
                                 .OrderBy(m => m)
                                 .ToList();

                lstModeller.DataSource = modeller;
            }
        }

        // 2. Model Seçilince Donaným ve Stok Bilgisini Ýkinci ListBox'a Getir
        private void lstModeller_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstModeller.SelectedItem == null) return;

            string secilenModel = lstModeller.SelectedItem.ToString();

            using (var db = new MyDBContext())
            {
                var donanimlar = db.AracStoklar
                                   .Where(x => x.ModelAdi == secilenModel)
                                   .Select(x => new
                                   {
                                       x.AracID,
                                       Gorunum = x.Donanim + " (Stok: " + x.StokAdedi + ")",
                                       x.StokAdedi
                                   })
                                   .ToList();

                lstDonanimlar.DisplayMember = "Gorunum";
                lstDonanimlar.ValueMember = "AracID";
                lstDonanimlar.DataSource = donanimlar;
            }
        }

        // 3. Donaným Seçilince Stok Durumunu Yaz ve Bekleyen Müþterileri Listele
        private void lstDonanimlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstDonanimlar.SelectedValue == null || !(lstDonanimlar.SelectedValue is int)) return;

            seciliAracID = (int)lstDonanimlar.SelectedValue;

            using (var db = new MyDBContext())
            {
                var arac = db.AracStoklar.Find(seciliAracID);
                if (arac != null)
                {
                    lblStokDurumu.Text = arac.StokAdedi > 0
                        ? $"Bayide {arac.StokAdedi} Adet Hazýr Stok Var"
                        : "Stok Yok - Sýra Yazýlýyor";
                }
            }

            MusterileriGetir(seciliAracID);
        }

        // 4. Seçili Aracýn Sýra Bekleyen Müþterilerini DataGridView'e Doldur
        private void MusterileriGetir(int aracId)
        {
            using (var db = new MyDBContext())
            {
                var musteriListesi = db.Musteriler
                                       .Where(m => m.AracID == aracId)
                                       .OrderBy(m => m.KayitTarihi)
                                       .Select(m => new
                                       {
                                           SiraNo = m.MusteriID,
                                           MusteriAdi = m.AdSoyad,
                                           Telefon = m.Telefon,
                                           KayitTarihi = m.KayitTarihi
                                       })
                                       .ToList();

                dgvMusteriler.DataSource = musteriListesi;
            }
        }

        // 5. Yeni Müþteri Ekleme Butonu
        private void btnMusteriEkle_Click_1(object sender, EventArgs e)
        {
            if (seciliAracID == 0 || string.IsNullOrWhiteSpace(txtAdSoyad.Text))
            {
                MessageBox.Show("Lütfen önce bir araç donanýmý seçin ve müþteri adýný girin.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var db = new MyDBContext())
            {
                var yeniMusteri = new Musteri
                {
                    AracID = seciliAracID,
                    AdSoyad = txtAdSoyad.Text.Trim(),
                    Telefon = txtTelefon.Text.Trim(),
                    KayitTarihi = DateTime.Now
                };

                db.Musteriler.Add(yeniMusteri);
                db.SaveChanges();
            }

            txtAdSoyad.Clear();
            txtTelefon.Clear();
            MusterileriGetir(seciliAracID);
            MessageBox.Show("Müþteri sýraya eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // 6. Seçili Müþteriyi Sýradan Çýkarma Butonu
        private void btnMusteriSil_Click_1(object sender, EventArgs e)
        {
            if (dgvMusteriler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen listeden çýkarýlacak müþteriyi seçin.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int musteriID = Convert.ToInt32(dgvMusteriler.CurrentRow.Cells["SiraNo"].Value);

            DialogResult onay = MessageBox.Show("Seçili müþteriyi sýradan çýkarmak istediðinize emin misiniz?", "Silme Onayý", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay == DialogResult.Yes)
            {
                using (var db = new MyDBContext())
                {
                    var silinecekMusteri = db.Musteriler.Find(musteriID);
                    if (silinecekMusteri != null)
                    {
                        db.Musteriler.Remove(silinecekMusteri);
                        db.SaveChanges();
                    }
                }

                MusterileriGetir(seciliAracID);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}