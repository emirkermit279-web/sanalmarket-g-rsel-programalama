    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Linq;
    using System.Windows.Forms;

    namespace sanalmarket
    {
        public partial class Form2 : Form
        {
            private decimal toplamTutar = 0;
            private List<Urun> tumUrunler = new List<Urun>();

            // Yeni Kontroller
            private TextBox txtSearch;
            private TextBox txtCoupon;
            private Button btnClearCart;
            private Panel pnlCategories;

            // İndirim Köşesi Değişkenleri
            private Timer tmrDiscount;
            private int currentDiscountIndex = 0;
            private List<Urun> discountProducts = new List<Urun>();
            private PictureBox pbDiscount;
            private Label lblOldPrice;
            private Label lblNewPrice;
            private Button btnDiscountAdd;

            public Form2()
            {
                InitializeComponent();
            }

            private void Form2_Load(object sender, EventArgs e)
            {
                // Sepet DataGridView Ayarları
                dgvCart.RowHeadersVisible = false;
                dgvCart.AllowUserToAddRows = false;
                dgvCart.AllowUserToDeleteRows = false;
                dgvCart.ReadOnly = true;
                dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvCart.DefaultCellStyle.SelectionBackColor = Color.FromArgb(249, 115, 22); // Orange
                dgvCart.DefaultCellStyle.SelectionForeColor = Color.White;
                dgvCart.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

                try
                {
                    string bgPath = System.IO.Path.Combine(Application.StartupPath, @"..\..\bg_premium.png");
                    if (System.IO.File.Exists(bgPath))
                    {
                        flowLayoutPanelProducts.BackgroundImage = Image.FromFile(bgPath);
                        flowLayoutPanelProducts.BackgroundImageLayout = ImageLayout.Stretch;
                    }
                }
                catch { }

                // İleri Seviye Özellikleri UI'a Ekle
                GelistirmeleriEkle();

                // Ürün Veritabanını Doldur
                VeriTabaniniOlustur();
                
                // Sol Alta İndirimli Ürünler Köşesi Ekle
                IndirimliUrunleriGoster();
                
                // Ürünleri Ekrana Çiz
                UrunleriListele(tumUrunler);
            }

            private void GelistirmeleriEkle()
            {
                // 1. Arama Çubuğu (Search Bar) - Header paneline
                Label lblSearch = new Label();
                lblSearch.Text = "Ürün Ara:";
                lblSearch.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                lblSearch.ForeColor = Color.FromArgb(30, 41, 59); // Slate
                lblSearch.Location = new Point(410, 27);
                lblSearch.AutoSize = true;
                panelHeader.Controls.Add(lblSearch);

                txtSearch = new TextBox();
                txtSearch.Location = new Point(510, 25);
                txtSearch.Size = new Size(125, 30);
                txtSearch.Font = new Font("Segoe UI", 12);
                txtSearch.TextChanged += TxtSearch_TextChanged;
                panelHeader.Controls.Add(txtSearch);

                // 2. Sepeti Boşalt Butonu - panelCart içine, başlık hizasına
                btnClearCart = new Button();
                btnClearCart.Text = "🗑 Temizle";
                btnClearCart.FlatStyle = FlatStyle.Flat;
                btnClearCart.BackColor = Color.FromArgb(239, 68, 68); // Red
                btnClearCart.ForeColor = Color.White;
                btnClearCart.FlatAppearance.BorderSize = 0;
                btnClearCart.Size = new Size(100, 35);
                btnClearCart.Location = new Point(220, 10);
                btnClearCart.Click += BtnClearCart_Click;
                panelCart.Controls.Add(btnClearCart);
                btnClearCart.BringToFront();

                Button btnDeleteSelected = new Button();
                btnDeleteSelected.Text = "Seçileni Sil";
                btnDeleteSelected.FlatStyle = FlatStyle.Flat;
                btnDeleteSelected.BackColor = Color.FromArgb(245, 158, 11); // Amber
                btnDeleteSelected.ForeColor = Color.White;
                btnDeleteSelected.FlatAppearance.BorderSize = 0;
                btnDeleteSelected.Size = new Size(85, 35);
                btnDeleteSelected.Location = new Point(130, 10);
                btnDeleteSelected.Click += BtnDeleteSelected_Click;
                panelCart.Controls.Add(btnDeleteSelected);
                btnDeleteSelected.BringToFront();

                // 3. Kupon Kodu - panelTotal içine yerleştir
                panelTotal.Height = 130;
                
                lblTotalTitle.Dock = DockStyle.None;
                lblTotalPrice.Dock = DockStyle.None;
                lblTotalTitle.Location = new Point(0, 60);
                lblTotalTitle.Size = new Size(100, 60);
                lblTotalPrice.Location = new Point(120, 60);
                lblTotalPrice.Size = new Size(200, 60);

                Label lblCoupon = new Label();
                lblCoupon.Text = "Kupon:";
                lblCoupon.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                lblCoupon.Location = new Point(5, 15);
                lblCoupon.AutoSize = true;
                panelTotal.Controls.Add(lblCoupon);

                txtCoupon = new TextBox();
                txtCoupon.Location = new Point(65, 12);
                txtCoupon.Size = new Size(120, 25);
                panelTotal.Controls.Add(txtCoupon);

                Button btnApplyCoupon = new Button();
                btnApplyCoupon.Text = "Uygula";
                btnApplyCoupon.BackColor = Color.FromArgb(30, 41, 59); // Slate
                btnApplyCoupon.ForeColor = Color.White;
                btnApplyCoupon.FlatStyle = FlatStyle.Flat;
                btnApplyCoupon.Location = new Point(195, 10);
                btnApplyCoupon.Size = new Size(80, 28);
                btnApplyCoupon.Click += BtnApplyCoupon_Click;
                panelTotal.Controls.Add(btnApplyCoupon);

                // 4. Canlı Destek Butonu (Sidebar Menü)
                Button btnSidebarChat = new Button();
                btnSidebarChat.Text = "💬 Canlı Destek";
                btnSidebarChat.Dock = DockStyle.Top;
                btnSidebarChat.Height = 50;
                btnSidebarChat.FlatStyle = FlatStyle.Flat;
                btnSidebarChat.FlatAppearance.BorderSize = 0;
                btnSidebarChat.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                btnSidebarChat.ForeColor = Color.FromArgb(16, 185, 129); // Yeşil Vurgu
                btnSidebarChat.BackColor = Color.White;
                btnSidebarChat.Padding = new Padding(20, 0, 0, 0);
                btnSidebarChat.TextAlign = ContentAlignment.MiddleLeft;
                btnSidebarChat.Cursor = Cursors.Hand;
                btnSidebarChat.Click += (s, ev) => {
                    ChatbotForm cf = new ChatbotForm();
                    cf.Show();
                };
                
                // Hover Effects
                btnSidebarChat.MouseEnter += (s, e) => {
                    btnSidebarChat.BackColor = Color.FromArgb(248, 250, 252);
                };
                btnSidebarChat.MouseLeave += (s, e) => {
                    btnSidebarChat.BackColor = Color.White;
                };

                panelSidebar.Controls.Add(btnSidebarChat);
                btnSidebarChat.BringToFront(); // Logonun/Menünün altına gelmesi için
                
                // 3. Kategori Butonları - Sidebar'a
                pnlCategories = new Panel();
                pnlCategories.Dock = DockStyle.Top;
                pnlCategories.Height = 250;
                pnlCategories.BackColor = Color.Transparent;
                panelSidebar.Controls.Add(pnlCategories);
                pnlCategories.BringToFront();

                KategoriButonuEkle("Tüm Ürünler", 0);
                KategoriButonuEkle("Meyve & Sebze", 1);
                KategoriButonuEkle("Süt Ürünleri", 2);
                KategoriButonuEkle("Atıştırmalık", 3);
                KategoriButonuEkle("İçecekler", 4);
                KategoriButonuEkle("Temizlik", 5);
            }

            private void KategoriButonuEkle(string ad, int sira)
            {
                Button btnCat = new Button();
                btnCat.Text = "   " + ad;
                btnCat.Dock = DockStyle.Top;
                btnCat.Height = 45;
                btnCat.FlatStyle = FlatStyle.Flat;
                btnCat.FlatAppearance.BorderSize = 0;
                btnCat.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                btnCat.ForeColor = Color.FromArgb(75, 85, 99); // Dark Gray
                btnCat.TextAlign = ContentAlignment.MiddleLeft;
                btnCat.Tag = ad;
                btnCat.Click += BtnCat_Click;

                // Hover effects
                btnCat.MouseEnter += (s, e) => {
                    btnCat.BackColor = Color.FromArgb(255, 237, 213); // Light Orange
                    btnCat.ForeColor = Color.FromArgb(234, 88, 12); // Dark Orange
                };
                btnCat.MouseLeave += (s, e) => {
                    btnCat.BackColor = Color.Transparent;
                    btnCat.ForeColor = Color.FromArgb(75, 85, 99);
                };

                pnlCategories.Controls.Add(btnCat);
                btnCat.BringToFront(); // Son eklenen en üste gelsin
            }

            private void BtnCat_Click(object sender, EventArgs e)
            {
                Button btn = sender as Button;
                string cat = btn.Tag.ToString();
                
                if (cat == "Tüm Ürünler")
                    UrunleriListele(tumUrunler);
                else
                    UrunleriListele(tumUrunler.Where(u => u.Kategori == cat).ToList());
            }

            private void TxtSearch_TextChanged(object sender, EventArgs e)
            {
                string aranan = txtSearch.Text.ToLower();
                var sonuclar = tumUrunler.Where(u => u.Isim.ToLower().Contains(aranan)).ToList();
                UrunleriListele(sonuclar);
            }

            private void BtnDeleteSelected_Click(object sender, EventArgs e)
            {
                if (dgvCart.SelectedRows.Count > 0)
                {
                    foreach (DataGridViewRow row in dgvCart.SelectedRows)
                    {
                        string isim = row.Cells["colName"].Value.ToString();
                        Urun urun = tumUrunler.FirstOrDefault(u => u.Isim == isim);
                        if (urun != null)
                        {
                            int adet = Convert.ToInt32(row.Cells["colQty"].Value);
                            toplamTutar -= (urun.Fiyat * adet);
                        }
                        dgvCart.Rows.Remove(row);
                    }
                    if (toplamTutar < 0) toplamTutar = 0;
                    GuncelleToplamLabel();
                }
                else
                {
                    MessageBox.Show("Lütfen silmek istediğiniz ürünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            private void BtnClearCart_Click(object sender, EventArgs e)
            {
                dgvCart.Rows.Clear();
                toplamTutar = 0;
                GuncelleToplamLabel();
            }

            private bool kuponKullanildi = false;
            private void BtnApplyCoupon_Click(object sender, EventArgs e)
            {
                if (txtCoupon.Text.ToUpper() == "SEPET10")
                {
                    if (!kuponKullanildi && toplamTutar > 0)
                    {
                        decimal indirim = toplamTutar * 0.10m;
                        toplamTutar -= indirim;
                        MessageBox.Show($"%10 İndirim uygulandı! ({indirim:C2} kazanç)", "Kupon Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        kuponKullanildi = true;
                        GuncelleToplamLabel();
                    }
                    else if (kuponKullanildi)
                    {
                        MessageBox.Show("Bu kuponu zaten kullandınız!", "Uyarı");
                    }
                }
                else
                {
                    MessageBox.Show("Geçersiz kupon kodu!", "Hata");
                }
            }

            private void VeriTabaniniOlustur()
            {
                // Meyve & Sebze
                tumUrunler.Add(new Urun { Isim = "Taze Elma", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\elma.png"), Fiyat = 15.50m, Kategori = "Meyve & Sebze" });
                tumUrunler.Add(new Urun { Isim = "Muz", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\muz.jpg"), Fiyat = 45.00m, Kategori = "Meyve & Sebze" });
                tumUrunler.Add(new Urun { Isim = "Domates", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\domates.jpg"), Fiyat = 25.00m, Kategori = "Meyve & Sebze" });
                tumUrunler.Add(new Urun { Isim = "Salatalık", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\salatalik.jpg"), Fiyat = 20.00m, Kategori = "Meyve & Sebze" });
                tumUrunler.Add(new Urun { Isim = "Havuç", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\havuc.jpg"), Fiyat = 18.00m, Kategori = "Meyve & Sebze" });
                tumUrunler.Add(new Urun { Isim = "Karpuz", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\karpuz.jpg"), Fiyat = 60.00m, Kategori = "Meyve & Sebze" });
                tumUrunler.Add(new Urun { Isim = "Çilek", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\cilek.png"), Fiyat = 50.00m, Kategori = "Meyve & Sebze" });
                tumUrunler.Add(new Urun { Isim = "Portakal", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\portakal.jpg"), Fiyat = 35.00m, Kategori = "Meyve & Sebze" });
                tumUrunler.Add(new Urun { Isim = "Üzüm", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\uzum.jpg"), Fiyat = 40.00m, Kategori = "Meyve & Sebze" });
                
                // Süt Ürünleri
                tumUrunler.Add(new Urun { Isim = "Süt (1L)", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\sut_1l.jpg"), Fiyat = 28.50m, Kategori = "Süt Ürünleri" });
                tumUrunler.Add(new Urun { Isim = "Peynir", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\peynir.jpg"), Fiyat = 120.00m, Kategori = "Süt Ürünleri" });
                tumUrunler.Add(new Urun { Isim = "Yumurta", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\yumurta.jpg"), Fiyat = 45.00m, Kategori = "Süt Ürünleri" });
                tumUrunler.Add(new Urun { Isim = "Yoğurt", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\yogurt.png"), Fiyat = 40.00m, Kategori = "Süt Ürünleri" });
                tumUrunler.Add(new Urun { Isim = "Tereyağı", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\tereyagi.jpg"), Fiyat = 95.00m, Kategori = "Süt Ürünleri" });
                tumUrunler.Add(new Urun { Isim = "Kaşar Peyniri", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\kasar.png"), Fiyat = 150.00m, Kategori = "Süt Ürünleri" });
                tumUrunler.Add(new Urun { Isim = "Ayran", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\ayran.jpg"), Fiyat = 15.00m, Kategori = "Süt Ürünleri" });

                // Atıştırmalık & Fırın
                tumUrunler.Add(new Urun { Isim = "Çikolata", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\cikolata.jpg"), Fiyat = 35.00m, Kategori = "Atıştırmalık" });
                tumUrunler.Add(new Urun { Isim = "Ekmek", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\ekmek.jpg"), Fiyat = 10.00m, Kategori = "Atıştırmalık" });
                tumUrunler.Add(new Urun { Isim = "Bisküvi", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\biskuvi.jpg"), Fiyat = 15.00m, Kategori = "Atıştırmalık" });
                tumUrunler.Add(new Urun { Isim = "Cips", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\cips.jpg"), Fiyat = 30.00m, Kategori = "Atıştırmalık" });
                tumUrunler.Add(new Urun { Isim = "Kraker", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\kraker.png"), Fiyat = 18.00m, Kategori = "Atıştırmalık" });
                tumUrunler.Add(new Urun { Isim = "Kek", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\kek.jpg"), Fiyat = 25.00m, Kategori = "Atıştırmalık" });
                
                // İçecekler
                tumUrunler.Add(new Urun { Isim = "Kahve", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\kahve.jpg"), Fiyat = 150.00m, Kategori = "İçecekler" });
                tumUrunler.Add(new Urun { Isim = "Çay", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\cay.jpg"), Fiyat = 85.00m, Kategori = "İçecekler" });
                tumUrunler.Add(new Urun { Isim = "Su (5L)", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\su.png"), Fiyat = 20.00m, Kategori = "İçecekler" });
                tumUrunler.Add(new Urun { Isim = "Meyve Suyu", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\meyvesuyu.png"), Fiyat = 35.00m, Kategori = "İçecekler" });
                tumUrunler.Add(new Urun { Isim = "Kola", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\kola.jpg"), Fiyat = 45.00m, Kategori = "İçecekler" });
                tumUrunler.Add(new Urun { Isim = "Limonata", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\limonata.jpg"), Fiyat = 30.00m, Kategori = "İçecekler" });

                // Temizlik
                tumUrunler.Add(new Urun { Isim = "Şampuan", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\sampuan.jpg"), Fiyat = 75.00m, Kategori = "Temizlik" });
                tumUrunler.Add(new Urun { Isim = "Sabun", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\sabun.jpg"), Fiyat = 25.00m, Kategori = "Temizlik" });
                tumUrunler.Add(new Urun { Isim = "Deterjan", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\deterjan.png"), Fiyat = 140.00m, Kategori = "Temizlik" });
                tumUrunler.Add(new Urun { Isim = "Diş Macunu", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\dismacunu.png"), Fiyat = 60.00m, Kategori = "Temizlik" });
                tumUrunler.Add(new Urun { Isim = "Tuvalet Kağıdı", ResimUrl = System.IO.Path.Combine(Application.StartupPath, @"..\..\images\tuvalet_kagidi.jpg"), Fiyat = 120.00m, Kategori = "Temizlik" });
            }

            private void IndirimliUrunleriGoster()
        {
            // %20 indirimli olacak ürünleri seç
            discountProducts.Add(tumUrunler.FirstOrDefault(u => u.Isim == "Deterjan"));
            discountProducts.Add(tumUrunler.FirstOrDefault(u => u.Isim == "Kahve"));
            discountProducts.Add(tumUrunler.FirstOrDefault(u => u.Isim == "Kaşar Peyniri"));
            discountProducts.Add(tumUrunler.FirstOrDefault(u => u.Isim == "Çikolata"));
            
            discountProducts.RemoveAll(u => u == null);
            if(discountProducts.Count == 0 && tumUrunler.Count > 0)
                discountProducts.Add(tumUrunler[0]);

            Panel pnlDiscount = new Panel();
            pnlDiscount.Dock = DockStyle.Bottom;
            pnlDiscount.Height = 220;
            pnlDiscount.BackColor = Color.FromArgb(254, 242, 242); // Açık kırmızı/pembe
            panelSidebar.Controls.Add(pnlDiscount);

            Label lblDiscountTitle = new Label();
            lblDiscountTitle.Text = "🔥 GÜNÜN FIRSATI %20";
            lblDiscountTitle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblDiscountTitle.ForeColor = Color.FromArgb(220, 38, 38); // Kırmızı
            lblDiscountTitle.Dock = DockStyle.Top;
            lblDiscountTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblDiscountTitle.Height = 40;
            pnlDiscount.Controls.Add(lblDiscountTitle);

            pbDiscount = new PictureBox();
            pbDiscount.SizeMode = PictureBoxSizeMode.Zoom;
            pbDiscount.Location = new Point(40, 40);
            pbDiscount.Size = new Size(120, 80);
            pnlDiscount.Controls.Add(pbDiscount);

            lblOldPrice = new Label();
            lblOldPrice.Font = new Font("Segoe UI", 10, FontStyle.Strikeout);
            lblOldPrice.ForeColor = Color.Gray;
            lblOldPrice.AutoSize = true;
            lblOldPrice.Location = new Point(35, 130);
            pnlDiscount.Controls.Add(lblOldPrice);

            lblNewPrice = new Label();
            lblNewPrice.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblNewPrice.ForeColor = Color.FromArgb(220, 38, 38);
            lblNewPrice.AutoSize = true;
            lblNewPrice.Location = new Point(105, 128);
            pnlDiscount.Controls.Add(lblNewPrice);

            btnDiscountAdd = new Button();
            btnDiscountAdd.Text = "Fırsatı Yakala";
            btnDiscountAdd.BackColor = Color.FromArgb(239, 68, 68); // Kırmızı
            btnDiscountAdd.ForeColor = Color.White;
            btnDiscountAdd.FlatStyle = FlatStyle.Flat;
            btnDiscountAdd.FlatAppearance.BorderSize = 0;
            btnDiscountAdd.Size = new Size(140, 35);
            btnDiscountAdd.Location = new Point(30, 165);
            btnDiscountAdd.Cursor = Cursors.Hand;
            btnDiscountAdd.Click += BtnAdd_Click;
            
            btnDiscountAdd.MouseEnter += (s, e) => btnDiscountAdd.BackColor = Color.FromArgb(185, 28, 28); // Koyu kırmızı
            btnDiscountAdd.MouseLeave += (s, e) => btnDiscountAdd.BackColor = Color.FromArgb(239, 68, 68);
            
            pnlDiscount.Controls.Add(btnDiscountAdd);

            UpdateDiscountUI();

            tmrDiscount = new Timer();
            tmrDiscount.Interval = 3000; // 3 saniyede bir ürün değişir
            tmrDiscount.Tick += TmrDiscount_Tick;
            tmrDiscount.Start();
        }

        private void TmrDiscount_Tick(object sender, EventArgs e)
        {
            currentDiscountIndex++;
            if (currentDiscountIndex >= discountProducts.Count)
                currentDiscountIndex = 0;
            UpdateDiscountUI();
        }

        private void UpdateDiscountUI()
        {
            if (discountProducts.Count == 0) return;
            Urun indirimliUrun = discountProducts[currentDiscountIndex];
            pbDiscount.ImageLocation = indirimliUrun.ResimUrl;
            lblOldPrice.Text = indirimliUrun.Fiyat.ToString("C2");
            
            decimal indirimliFiyat = indirimliUrun.Fiyat * 0.8m;
            lblNewPrice.Text = indirimliFiyat.ToString("C2");
            
            // Sepete eklerken ismi farklı olsun ki karışmasın
            Urun kampanyaliUrun = new Urun { 
                Isim = "🎯 " + indirimliUrun.Isim, 
                Fiyat = indirimliFiyat, 
                Kategori = indirimliUrun.Kategori, 
                ResimUrl = indirimliUrun.ResimUrl 
            };
            btnDiscountAdd.Tag = kampanyaliUrun;
        }

        private void UrunleriListele(List<Urun> urunler)
            {
                flowLayoutPanelProducts.Controls.Clear();
                foreach (var urun in urunler)
                {
                    UrunKartiEkle(urun);
                }
            }

            private void UrunKartiEkle(Urun urun)
            {
                Panel card = new Panel();
                card.Size = new Size(180, 230);
                card.BackColor = Color.FromArgb(220, 255, 255, 255); // Daha şeffaf (Glassmorphism)
                card.Margin = new Padding(15);
                
                PictureBox pbResim = new PictureBox();
                pbResim.Size = new Size(160, 100);
                pbResim.Location = new Point(10, 15);
                pbResim.SizeMode = PictureBoxSizeMode.Zoom;
                pbResim.ImageLocation = urun.ResimUrl;
                pbResim.BackColor = Color.Transparent;
                card.Controls.Add(pbResim);

                Label lblName = new Label();
                lblName.Text = urun.Isim;
                lblName.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                lblName.ForeColor = Color.FromArgb(30, 41, 59); // Slate
                lblName.AutoSize = false;
                lblName.Size = new Size(180, 25);
                lblName.TextAlign = ContentAlignment.MiddleCenter;
                lblName.Location = new Point(0, 125);
                lblName.BackColor = Color.Transparent;
                card.Controls.Add(lblName);

                Label lblPrice = new Label();
                lblPrice.Text = urun.Fiyat.ToString("C2");
                lblPrice.Font = new Font("Segoe UI", 11, FontStyle.Regular);
                lblPrice.ForeColor = Color.DimGray;
                lblPrice.AutoSize = false;
                lblPrice.Size = new Size(180, 25);
                lblPrice.TextAlign = ContentAlignment.MiddleCenter;
                lblPrice.Location = new Point(0, 150);
                lblPrice.BackColor = Color.Transparent;
                card.Controls.Add(lblPrice);

                Button btnAdd = new Button();
                btnAdd.Text = "Sepete Ekle";
                btnAdd.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                btnAdd.BackColor = Color.FromArgb(249, 115, 22); // Fresh Orange
                btnAdd.ForeColor = Color.White;
                btnAdd.FlatStyle = FlatStyle.Flat;
                btnAdd.FlatAppearance.BorderSize = 0;
                btnAdd.Size = new Size(120, 35);
                btnAdd.Location = new Point(30, 185);
                btnAdd.Cursor = Cursors.Hand;
                btnAdd.Tag = urun;
                btnAdd.Click += BtnAdd_Click;

                btnAdd.MouseEnter += (s, e) => btnAdd.BackColor = Color.FromArgb(234, 88, 12); // Darker Orange Hover
                btnAdd.MouseLeave += (s, e) => btnAdd.BackColor = Color.FromArgb(249, 115, 22);

                card.Controls.Add(btnAdd);
                flowLayoutPanelProducts.Controls.Add(card);
            }

            private void BtnAdd_Click(object sender, EventArgs e)
            {
                Button btn = sender as Button;
                if (btn != null && btn.Tag is Urun urun)
                {
                    SepeteUrunEkle(urun);
                }
            }

            private void SepeteUrunEkle(Urun urun)
            {
                bool urunVarMi = false;
                foreach (DataGridViewRow row in dgvCart.Rows)
                {
                    if (row.Cells["colName"].Value.ToString() == urun.Isim)
                    {
                        int adet = Convert.ToInt32(row.Cells["colQty"].Value);
                        adet++;
                        row.Cells["colQty"].Value = adet;
                        
                        decimal yeniFiyat = adet * urun.Fiyat;
                        row.Cells["colPrice"].Value = yeniFiyat.ToString("C2");
                        
                        urunVarMi = true;
                        break;
                    }
                }

                if (!urunVarMi)
                {
                    dgvCart.Rows.Add(urun.Isim, 1, urun.Fiyat.ToString("C2"));
                }

                toplamTutar += urun.Fiyat;
                GuncelleToplamLabel();
            }

            private void dgvCart_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dgvCart.Rows[e.RowIndex];
                    string isim = row.Cells["colName"].Value.ToString();
                    int adet = Convert.ToInt32(row.Cells["colQty"].Value);
                    
                    Urun urun = tumUrunler.FirstOrDefault(u => u.Isim == isim);
                    if (urun == null) return;
                    
                    decimal birimFiyat = urun.Fiyat;

                    if (adet > 1)
                    {
                        adet--;
                        row.Cells["colQty"].Value = adet;
                        row.Cells["colPrice"].Value = (adet * birimFiyat).ToString("C2");
                    }
                    else
                    {
                        dgvCart.Rows.RemoveAt(e.RowIndex);
                    }

                    toplamTutar -= birimFiyat;
                    if (toplamTutar < 0) toplamTutar = 0;
                    GuncelleToplamLabel();
                }
            }

            private void btnCheckout_Click(object sender, EventArgs e)
            {
                if (dgvCart.Rows.Count > 0)
                {
                    Random rnd = new Random();
                    string onayKodu = rnd.Next(1000, 10000).ToString();
                    
                    MessageBox.Show($"Siparişiniz başarıyla alındı!\nÖdenecek Toplam Tutar: {toplamTutar:C2}\n\nTeslimat Onay Kodunuz: {onayKodu}\n\nKurye takip ekranına yönlendiriliyorsunuz.", "Sipariş Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    dgvCart.Rows.Clear();
                    toplamTutar = 0;
                    kuponKullanildi = false;
                    GuncelleToplamLabel();
                    
                    KuryeForm kuryeForm = new KuryeForm(onayKodu);
                    kuryeForm.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Sepetiniz boş! Lütfen önce ürün ekleyin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            private void GuncelleToplamLabel()
            {
                lblTotalPrice.Text = $"{toplamTutar:C2}";
            }

            private class Urun
            {
                public string Isim { get; set; }
                public string ResimUrl { get; set; }
                public decimal Fiyat { get; set; }
                public string Kategori { get; set; }
            }
        }

        public class KuryeForm : Form
        {
            private string onayKodu;
            private int saniye = 0;
            private Timer timerKurye;
            private Label lblDurum;
            private ProgressBar pbDurum;
            private Label lblMesafe;

            public KuryeForm(string kod)
            {
                this.onayKodu = kod;
                TasarimOlustur();
                BaslatSimulasyon();
            }

            private void TasarimOlustur()
            {
                this.Size = new Size(450, 550);
                this.StartPosition = FormStartPosition.CenterScreen;
                this.FormBorderStyle = FormBorderStyle.FixedDialog;
                this.MaximizeBox = false;
                this.BackColor = Color.FromArgb(248, 250, 252);
                this.Text = "Canlı Sipariş Takibi";

                // Header
                Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.FromArgb(249, 115, 22) };
                Label lblHeaderTitle = new Label { Text = "Siparişiniz Yolda!", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(120, 25) };
                pnlHeader.Controls.Add(lblHeaderTitle);
                this.Controls.Add(pnlHeader);

                // Kurye Bilgileri
                Panel pnlKurye = new Panel { Size = new Size(390, 120), Location = new Point(20, 100), BackColor = Color.White };
                pnlKurye.BorderStyle = BorderStyle.FixedSingle;

                Label lblKuryeIsim = new Label { Text = "Kurye: Burak Yılmaz", Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(30, 41, 59), AutoSize = true, Location = new Point(80, 20) };
                Label lblPlaka = new Label { Text = "Plaka: 34 MTP 88", Font = new Font("Segoe UI", 11), ForeColor = Color.Gray, AutoSize = true, Location = new Point(80, 50) };
                Label lblIletisim = new Label { Text = "Tel: 0555 123 4567", Font = new Font("Segoe UI", 11), ForeColor = Color.Gray, AutoSize = true, Location = new Point(80, 75) };
                Label lblIcon = new Label { Text = "🛵", Font = new Font("Segoe UI", 36), AutoSize = true, Location = new Point(10, 20) };

                pnlKurye.Controls.Add(lblIcon);
                pnlKurye.Controls.Add(lblKuryeIsim);
                pnlKurye.Controls.Add(lblPlaka);
                pnlKurye.Controls.Add(lblIletisim);
                this.Controls.Add(pnlKurye);

                // Onay Kodu
                Panel pnlKod = new Panel { Size = new Size(390, 100), Location = new Point(20, 240), BackColor = Color.FromArgb(255, 237, 213) };
                Label lblKodTitle = new Label { Text = "Teslimat Onay Kodunuz", Font = new Font("Segoe UI", 12), ForeColor = Color.FromArgb(234, 88, 12), AutoSize = true, Location = new Point(110, 15) };
                Label lblKod = new Label { Text = onayKodu, Font = new Font("Segoe UI", 28, FontStyle.Bold), ForeColor = Color.FromArgb(234, 88, 12), AutoSize = true, Location = new Point(140, 40) };
                pnlKod.Controls.Add(lblKodTitle);
                pnlKod.Controls.Add(lblKod);
                this.Controls.Add(pnlKod);

                // Takip Çubuğu
                lblDurum = new Label { Text = "Siparişiniz hazırlanıyor...", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Color.FromArgb(30, 41, 59), AutoSize = true, Location = new Point(20, 370) };
                this.Controls.Add(lblDurum);

                pbDurum = new ProgressBar { Size = new Size(390, 25), Location = new Point(20, 400), Style = ProgressBarStyle.Continuous, Value = 10 };
                this.Controls.Add(pbDurum);

                lblMesafe = new Label { Text = "Tahmini varış: 15 dakika", Font = new Font("Segoe UI", 11), ForeColor = Color.Gray, AutoSize = true, Location = new Point(20, 435) };
                this.Controls.Add(lblMesafe);
            }

            private void BaslatSimulasyon()
            {
                timerKurye = new Timer();
                timerKurye.Interval = 1000;
                timerKurye.Tick += TimerKurye_Tick;
                timerKurye.Start();
            }

            private void TimerKurye_Tick(object sender, EventArgs e)
            {
                saniye++;
                if (saniye < 3)
                {
                    pbDurum.Value = 25;
                    lblDurum.Text = "Siparişiniz yola çıkmak üzere...";
                }
                else if (saniye < 12)
                {
                    pbDurum.Value = 50 + ((saniye - 3) * 5);
                    lblDurum.Text = "Kurye yolda! Size doğru geliyor 🛵";
                    lblMesafe.Text = $"Tahmini varış: {15 - saniye} dakika";
                }
                else
                {
                    pbDurum.Value = 100;
                    lblDurum.Text = "Kurye kapınızda! Lütfen onay kodunu verin.";
                    lblMesafe.Text = "Tahmini varış: Ulaştı";
                    timerKurye.Stop();

                    MessageBox.Show($"Kurye kapıya geldi!\nTeslimatı tamamlamak için kuryeye '{onayKodu}' kodunu veriniz.", "Teslimat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        public class ChatbotForm : Form
        {
            private RichTextBox txtChat;
            private TextBox txtInput;
            private Button btnSend;

            public ChatbotForm()
            {
                this.Size = new Size(380, 500);
                this.Text = "Sanal Market Canlı Destek";
                this.StartPosition = FormStartPosition.CenterScreen;
                this.FormBorderStyle = FormBorderStyle.FixedDialog;
                this.MaximizeBox = false;
                this.BackColor = Color.FromArgb(248, 250, 252);

                Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Color.FromArgb(16, 185, 129) };
                Label lblTitle = new Label { Text = "🤖 Akıllı Asistan", ForeColor = Color.White, Font = new Font("Segoe UI", 14, FontStyle.Bold), AutoSize = true, Location = new Point(20, 20) };
                pnlHeader.Controls.Add(lblTitle);
                this.Controls.Add(pnlHeader);

                txtChat = new RichTextBox();
                txtChat.Location = new Point(15, 85);
                txtChat.Size = new Size(335, 300);
                txtChat.ReadOnly = true;
                txtChat.BackColor = Color.White;
                txtChat.BorderStyle = BorderStyle.None;
                txtChat.Font = new Font("Segoe UI", 10);
                this.Controls.Add(txtChat);

                txtInput = new TextBox();
                txtInput.Location = new Point(15, 405);
                txtInput.Size = new Size(250, 30);
                txtInput.Font = new Font("Segoe UI", 12);
                txtInput.KeyDown += TxtInput_KeyDown;
                this.Controls.Add(txtInput);

                btnSend = new Button();
                btnSend.Text = "Gönder";
                btnSend.Location = new Point(275, 404);
                btnSend.Size = new Size(75, 30);
                btnSend.BackColor = Color.FromArgb(16, 185, 129);
                btnSend.ForeColor = Color.White;
                btnSend.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                btnSend.FlatStyle = FlatStyle.Flat;
                btnSend.FlatAppearance.BorderSize = 0;
                btnSend.Click += BtnSend_Click;
                this.Controls.Add(btnSend);

                AddMessage("Asistan", "Merhaba! Ben Sanal Market asistanıyım. Size nasıl yardımcı olabilirim? (Örn: indirim, kargo, iade, şikayet)");
            }

            private void TxtInput_KeyDown(object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    BtnSend_Click(sender, e);
                }
            }

            private void BtnSend_Click(object sender, EventArgs e)
            {
                string message = txtInput.Text.Trim();
                if (string.IsNullOrEmpty(message)) return;

                AddMessage("Siz", message);
                txtInput.Clear();

                Timer t = new Timer { Interval = 700 };
                t.Tick += (s, ev) => 
                {
                    t.Stop();
                    Respond(message);
                };
                t.Start();
            }

            private void AddMessage(string sender, string message)
            {
                txtChat.SelectionFont = new Font("Segoe UI", 10, FontStyle.Bold);
                txtChat.SelectionColor = sender == "Siz" ? Color.FromArgb(37, 99, 235) : Color.FromArgb(16, 185, 129);
                txtChat.AppendText(sender + ": ");

                txtChat.SelectionFont = new Font("Segoe UI", 10, FontStyle.Regular);
                txtChat.SelectionColor = Color.FromArgb(30, 41, 59);
                txtChat.AppendText(message + "\n\n");
                txtChat.ScrollToCaret();
            }

            private void Respond(string input)
            {
                input = input.ToLower();
                string response = "Üzgünüm, sorunuzu tam olarak anlayamadım. Lütfen 'indirim', 'kargo', 'teslimat' veya 'iade' kelimelerini kullanarak sorunuzu özetleyin.";

                if (input.Contains("indirim") || input.Contains("kampanya") || input.Contains("kupon") || input.Contains("fırsat"))
                    response = "Şu anda harika bir kampanyamız var! Sepet sayfasındaki kupon alanına 'SEPET10' yazarak tüm alışverişinizde anında %10 indirim kazanabilirsiniz. Ayrıca sol alt köşedeki günün fırsatlarına göz atmayı unutmayın.";
                else if (input.Contains("kargo") || input.Contains("teslimat") || input.Contains("kurye") || input.Contains("zaman"))
                    response = "Siparişleriniz onaylandıktan sonra, kuryelerimiz aracılığıyla en geç 15 dakika içinde sıcak ve taze bir şekilde kapınıza kadar teslim edilir.";
                else if (input.Contains("iade") || input.Contains("bozuk") || input.Contains("kötü") || input.Contains("şikayet"))
                    response = "Satın aldığınız ürünlerden memnun kalmazsanız 14 gün içinde koşulsuz şartsız iade edebilirsiniz. Paranızı anında iade ediyoruz, çünkü bizim için önemli olan sizin mutluluğunuz!";
                else if (input.Contains("merhaba") || input.Contains("selam") || input.Contains("naber") || input.Contains("hey"))
                    response = "Merhaba! Sanal Market akıllı asistanına hoş geldiniz. Sepetinizle, ürünlerimizle veya teslimatla ilgili merak ettiğiniz her şeyi bana sorabilirsiniz.";
                else if (input.Contains("elma") || input.Contains("çilek") || input.Contains("meyve"))
                    response = "Meyve sebze reyonumuzdaki tüm ürünler günlük olarak tarladan taptaze gelir! Sol menüden 'Meyve & Sebze' kategorisine tıklayarak en taze ürünleri sepetinize ekleyebilirsiniz.";

                AddMessage("Asistan", response);
            }
        }
    }
