using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sanalmarket
{
    public partial class Form1 : Form
    {
        public static Dictionary<string, string> registeredUsers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "emirhan", "1234" }
        };

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                // Arkaplan resmini yükle (Proje klasöründeki bg2.png dosyası)
                string bgPath = System.IO.Path.Combine(Application.StartupPath, @"..\..\bg2.png");
                if (System.IO.File.Exists(bgPath))
                {
                    this.BackgroundImage = Image.FromFile(bgPath);
                    this.BackgroundImageLayout = ImageLayout.Stretch;
                }

                // Okunabilirliği artırmak için ortaya şık bir beyaz panel ekliyoruz
                Panel pnl = new Panel();
                pnl.Size = new Size(360, 320);
                pnl.BackColor = Color.White;
                pnl.Location = new Point((this.ClientSize.Width - pnl.Width) / 2, (this.ClientSize.Height - pnl.Height) / 2);

                // Tüm kontrolleri bu panele taşıyalım
                pnl.Controls.Add(lblTitle);
                pnl.Controls.Add(lblUsername);
                pnl.Controls.Add(txtUsername);
                pnl.Controls.Add(lblPassword);
                pnl.Controls.Add(txtPassword);
                pnl.Controls.Add(btnLogin);
                pnl.Controls.Add(btnExit);

                LinkLabel lblKayitOl = new LinkLabel();
                lblKayitOl.Text = "Hesabınız yok mu? Hemen Kayıt Olun";
                lblKayitOl.AutoSize = true;
                lblKayitOl.Font = new Font("Segoe UI", 9, FontStyle.Regular);
                lblKayitOl.Location = new Point(75, 275);
                lblKayitOl.LinkColor = Color.FromArgb(249, 115, 22);
                lblKayitOl.ActiveLinkColor = Color.FromArgb(30, 41, 59);
                lblKayitOl.LinkClicked += (s, ev) => {
                    KayitForm kf = new KayitForm();
                    kf.ShowDialog();
                };
                pnl.Controls.Add(lblKayitOl);

                this.Controls.Add(pnl);

                // Kontrollerin panel içindeki yeni konumları ve renkleri
                lblTitle.BackColor = Color.White;
                lblTitle.ForeColor = Color.FromArgb(249, 115, 22); // Modern Orange
                lblTitle.Location = new Point((pnl.Width - lblTitle.Width) / 2, 20);

                lblUsername.BackColor = Color.White;
                lblUsername.ForeColor = Color.FromArgb(30, 41, 59); // Modern Slate
                lblUsername.Location = new Point(40, 100);

                txtUsername.Location = new Point(145, 97);
                txtUsername.Size = new Size(170, 29);

                lblPassword.BackColor = Color.White;
                lblPassword.ForeColor = Color.FromArgb(30, 41, 59);
                lblPassword.Location = new Point(40, 150);

                txtPassword.Location = new Point(145, 147);
                txtPassword.Size = new Size(170, 29);

                btnLogin.FlatStyle = FlatStyle.Flat;
                btnLogin.FlatAppearance.BorderSize = 0;
                btnLogin.BackColor = Color.FromArgb(249, 115, 22); // Orange
                btnLogin.ForeColor = Color.White;
                btnLogin.Location = new Point(50, 210);
                btnLogin.Size = new Size(120, 40);

                btnExit.FlatStyle = FlatStyle.Flat;
                btnExit.FlatAppearance.BorderSize = 0;
                btnExit.BackColor = Color.FromArgb(30, 41, 59);
                btnExit.ForeColor = Color.White;
                btnExit.Location = new Point(190, 210);
                btnExit.Size = new Size(120, 40);
            }
            catch { }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            // Kayıtlı kullanıcı kontrolü
            if (registeredUsers.ContainsKey(username) && registeredUsers[username] == password)
            {
                MessageBox.Show($"Hoşgeldiniz, {username}!\nGiriş Başarılı, ana sayfaya yönlendiriliyorsunuz...", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Form2 anaSayfa = new Form2();
                anaSayfa.Show();
                this.Hide(); // Form1'i (giriş ekranını) gizle
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        public class KayitForm : Form
        {
            private TextBox txtNewUser;
            private TextBox txtNewPass;
            private TextBox txtNewPassConfirm;

            public KayitForm()
            {
                this.Size = new Size(350, 420);
                this.StartPosition = FormStartPosition.CenterScreen;
                this.FormBorderStyle = FormBorderStyle.FixedDialog;
                this.MaximizeBox = false;
                this.BackColor = Color.White;
                this.Text = "Yeni Kayıt";

                Label lblBaslik = new Label { Text = "Sanal Market Kayıt", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.FromArgb(249, 115, 22), AutoSize = true, Location = new Point(65, 25) };

                Label lblKullanici = new Label { Text = "Kullanıcı Adı:", Location = new Point(40, 90), AutoSize = true, Font = new Font("Segoe UI", 10), ForeColor = Color.FromArgb(30, 41, 59) };
                txtNewUser = new TextBox { Location = new Point(40, 115), Size = new Size(250, 29), Font = new Font("Segoe UI", 10) };

                Label lblSifre = new Label { Text = "Şifre:", Location = new Point(40, 165), AutoSize = true, Font = new Font("Segoe UI", 10), ForeColor = Color.FromArgb(30, 41, 59) };
                txtNewPass = new TextBox { Location = new Point(40, 190), Size = new Size(250, 29), Font = new Font("Segoe UI", 10), PasswordChar = '*' };

                Label lblSifreTekrar = new Label { Text = "Şifre Tekrar:", Location = new Point(40, 240), AutoSize = true, Font = new Font("Segoe UI", 10), ForeColor = Color.FromArgb(30, 41, 59) };
                txtNewPassConfirm = new TextBox { Location = new Point(40, 265), Size = new Size(250, 29), Font = new Font("Segoe UI", 10), PasswordChar = '*' };

                Button btnKayit = new Button();
                btnKayit.Text = "Kayıt Ol";
                btnKayit.BackColor = Color.FromArgb(249, 115, 22);
                btnKayit.ForeColor = Color.White;
                btnKayit.Font = new Font("Segoe UI", 11, FontStyle.Bold);
                btnKayit.FlatStyle = FlatStyle.Flat;
                btnKayit.FlatAppearance.BorderSize = 0;
                btnKayit.Size = new Size(250, 40);
                btnKayit.Location = new Point(40, 320);
                btnKayit.Click += BtnKayit_Click;

                this.Controls.Add(lblBaslik);
                this.Controls.Add(lblKullanici);
                this.Controls.Add(txtNewUser);
                this.Controls.Add(lblSifre);
                this.Controls.Add(txtNewPass);
                this.Controls.Add(lblSifreTekrar);
                this.Controls.Add(txtNewPassConfirm);
                this.Controls.Add(btnKayit);
            }

            private void BtnKayit_Click(object sender, EventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtNewUser.Text) || string.IsNullOrWhiteSpace(txtNewPass.Text))
                {
                    MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (txtNewPass.Text != txtNewPassConfirm.Text)
                {
                    MessageBox.Show("Şifreler uyuşmuyor!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (Form1.registeredUsers.ContainsKey(txtNewUser.Text))
                {
                    MessageBox.Show("Bu kullanıcı adı zaten alınmış!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kullanıcıyı sisteme kaydet
                Form1.registeredUsers.Add(txtNewUser.Text, txtNewPass.Text);

                MessageBox.Show("Kayıt başarılı!\nŞimdi yeni oluşturduğunuz hesapla giriş yapabilirsiniz.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }
    }
}
