using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Runtime.InteropServices;

namespace SimpleAntivirus
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            txtPath.Text = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        }

        private void btnScan_Click(object sender, EventArgs e)
        {
            lstResults.Items.Clear();
            string yol = txtPath.Text.Trim();

            if (string.IsNullOrEmpty(yol) || !Directory.Exists(yol))
            {
                MessageBox.Show("Lütfen geçerli bir klasör yolu girin!", "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lstResults.Items.Add("🔍 Tarama başlatılıyor: " + yol);
            lstResults.Items.Add("────────────────────────────────────────");

            bool tehditBulundu = false;

            // 1. Tüm virüs süreçlerini agresifçe kapat (ana + 15 kopya pencere)
            lstResults.Items.Add("🔪 Virüs süreçleri sonlandırılıyor...");
            int toplamOldurulen = 0;
            for (int attempt = 1; attempt <= 4; attempt++)
            {
                int oldurulen = KillVirusProcesses();
                toplamOldurulen += oldurulen;
                if (oldurulen > 0)
                {
                    lstResults.Items.Add($"   ✓ Deneme {attempt}: {oldurulen} pencere kapatıldı");
                    System.Threading.Thread.Sleep(1000);
                }
            }

            if (toplamOldurulen > 0)
            {
                lstResults.Items.Add($"   ✅ Toplam {toplamOldurulen} virüs penceresi zorla kapatıldı");
                tehditBulundu = true;
            }
            else
            {
                lstResults.Items.Add("   ℹ Aktif virüs penceresi bulunamadı");
            }

            System.Threading.Thread.Sleep(1000);

            // 2. Virüs dosyalarını sil (DataTransfer.exe)
            try
            {
                string[] dosyalar = Directory.GetFiles(yol, "*.exe", SearchOption.AllDirectories);

                foreach (string dosya in dosyalar)
                {
                    string dosyaAdi = Path.GetFileName(dosya);

                    // Virüsün kullandığı isimler
                    if (dosyaAdi.Contains("HarmlessVirus") || dosyaAdi.Contains("DataTransfer"))
                    {
                        lstResults.Items.Add("🦠 VİRÜS DOSYASI BULUNDU: " + dosyaAdi);

                        try
                        {
                            File.Delete(dosya);
                            lstResults.Items.Add("   ✓ Anında silindi!");
                        }
                        catch
                        {
                            bool pending = MoveFileEx(dosya, null, MoveFileFlags.DelayUntilReboot);
                            if (pending)
                                lstResults.Items.Add("   🔜 Kullanımda → Yeniden başlatmada silinecek");
                            else
                                lstResults.Items.Add("   ✗ Silinemedi");
                        }
                        tehditBulundu = true;
                    }
                }
            }
            catch (Exception ex)
            {
                lstResults.Items.Add("Dosya tarama hatası: " + ex.Message);
            }

            // 3. Registry temizliği (DataTransfer anahtarı)
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (key != null)
                    {
                        string[] virüsAnahtarları = {
                            "DataTransfer",
                            "HarmlessVirus",
                            "HarmlessVirusTest"
                        };

                        foreach (string anahtar in virüsAnahtarları)
                        {
                            if (key.GetValue(anahtar) != null)
                            {
                                key.DeleteValue(anahtar);
                                lstResults.Items.Add($"✓ Başlangıçtan kaldırıldı: {anahtar}");
                                tehditBulundu = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lstResults.Items.Add("Registry hatası: " + ex.Message);
            }

            lstResults.Items.Add("────────────────────────────────────────");
            if (tehditBulundu)
            {
                lstResults.Items.Add("🎉 TEBRİKLER! Virüs simülasyonu tamamen temizlendi!");
                lstResults.Items.Add("   ➜ Hâlâ açık pencere varsa bilgisayarı yeniden başlatın.");
            }
            else
            {
                lstResults.Items.Add("😊 Sistem temiz. Hiçbir tehdit bulunamadı.");
            }
        }

        // Süreç öldürme (tüm virüs pencerelerini yakalar)
        private int KillVirusProcesses()
        {
            int count = 0;
            Process[] processes = Process.GetProcesses();

            foreach (Process p in processes)
            {
                try
                {
                    string processName = p.ProcessName;
                    string fileName = "";

                    try
                    {
                        if (p.MainModule != null)
                            fileName = p.MainModule.FileName;
                    }
                    catch { }

                    if (processName.Contains("HarmlessVirus") ||
                        processName.Contains("DataTransfer") ||
                        (!string.IsNullOrEmpty(fileName) &&
                         (fileName.Contains("HarmlessVirus") || fileName.Contains("DataTransfer"))))
                    {
                        p.Kill();
                        p.WaitForExit(3000);
                        count++;
                    }
                }
                catch { }
            }

            return count;
        }

        // Yeniden başlatmada silme
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool MoveFileEx(string lpExistingFileName, string lpNewFileName, MoveFileFlags dwFlags);

        [Flags]
        private enum MoveFileFlags
        {
            DelayUntilReboot = 0x00000004
        }
    }
}