using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Renci.SshNet;

namespace SshBackupApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }


        private void refreshDisksButton_Click(object sender, EventArgs e)
        {
            string serverAddress = serverAddressTextBox.Text;
            string username = usernameTextBox.Text;
            string password = passwordTextBox.Text;

            if (string.IsNullOrWhiteSpace(serverAddress) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Vyplòte prosím všechny pøihlašovací údaje.", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var client = new SshClient(serverAddress, username, password))
                {
                    client.Connect();

                    // Naètení seznamu diskù s velikostmi
                    var listDisksCommand = client.CreateCommand("lsblk -o NAME,SIZE,TYPE | grep disk");
                    string diskList = listDisksCommand.Execute();

                    diskComboBox.Items.Clear(); // Vyprázdnìní pøedchozího seznamu

                    foreach (var line in diskList.Split('\n'))
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            string[] parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                            if (parts.Length >= 2) // Kontrola, že existuje název a velikost
                            {
                                string diskName = parts[0];   // Název disku (napø. "sda")
                                string diskSize = parts[1];   // Velikost disku (napø. "500G")
                                diskComboBox.Items.Add($"{diskName} - {diskSize}"); // Pøidání názvu disku a velikosti
                            }
                        }
                    }
                    progressLabel.Text = "Disky byly naèteny.";


                    if (diskComboBox.Items.Count > 0)
                    {
                        diskComboBox.SelectedIndex = 0; // Nastavení prvního disku jako vybraného
                    }

                    client.Disconnect();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Došlo k chybì pøi naèítání diskù: {ex.Message}", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void backupButton_Click(object sender, EventArgs e)
        {
            string serverAddress = serverAddressTextBox.Text;
            string username = usernameTextBox.Text;
            string password = passwordTextBox.Text;
            string destinationPath = destinationTextBox.Text;

            if (diskComboBox.SelectedItem == null)
            {
                MessageBox.Show("Vyberte prosím disk pro zálohování.", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Extrahování pouze názvu disku, bez velikosti
            string selectedDisk = diskComboBox.SelectedItem.ToString().Split(' ')[0];

            if (string.IsNullOrWhiteSpace(serverAddress) || string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(destinationPath))
            {
                MessageBox.Show("Vyplòte všechna pole!", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            backupButton.Enabled = false;
            progressLabel.Text = "Probíhá záloha...";

            if (this.Controls.ContainsKey("progressBar1"))
            {
                var progressBar = this.Controls["progressBar1"] as ProgressBar;
                if (progressBar != null)
                {
                    progressBar.Style = ProgressBarStyle.Marquee;
                    progressBar.MarqueeAnimationSpeed = 30;
                }
            }

            try
            {
                await Task.Run(() =>
                {
                    using (var client = new SshClient(serverAddress, username, password))
                    {
                        client.Connect();
                        string backupCommand = $"sudo dd if=/dev/{selectedDisk} bs=64M status=none | gzip -c";

                        using (var cmd = client.CreateCommand(backupCommand))
                        {
                            // Nastavení delšího timeoutu pro pøípad velkých diskù (napø. 24 hodin)
                            cmd.CommandTimeout = TimeSpan.FromHours(24);
                            var asyncResult = cmd.BeginExecute();

                            using (var fileStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write))
                            using (var sshStream = cmd.OutputStream) // Získání binárního výstupního proudu
                            {
                                if (sshStream == null)
                                {
                                    throw new Exception("Nepodaøilo se získat výstupní proud (OutputStream) z SSH pøíkazu. Pøíkaz mohl selhat.");
                                }

                                // Buffer pro ètení dat (napø. 80 KB)
                                byte[] buffer = new byte[81920];
                                int bytesRead;
                                long totalBytesWritten = 0;
                                DateTime lastUpdateTime = DateTime.Now;
                                long lastBytesReported = 0;

                                // Èteme data z SSH proudu, dokud nìjaká jsou
                                while ((bytesRead = sshStream.Read(buffer, 0, buffer.Length)) > 0)
                                {
                                    // Zápis pøeètených binárních dat pøímo do souboru
                                    fileStream.Write(buffer, 0, bytesRead);
                                    totalBytesWritten += bytesRead;

                                    // Logika pro hlášení o prùbìhu (každou 1 vteøinu)
                                    TimeSpan elapsedTime = DateTime.Now - lastUpdateTime;
                                    if (elapsedTime.TotalSeconds >= 1)
                                    {
                                        long bytesSinceLastReport = totalBytesWritten - lastBytesReported;
                                        // Výpoèet rychlosti v MB/s
                                        double speedInBytesPerSecond = (bytesSinceLastReport > 0 && elapsedTime.TotalSeconds > 0) ? (bytesSinceLastReport / elapsedTime.TotalSeconds) : 0;
                                        double speedInMBps = speedInBytesPerSecond / (1024.0 * 1024.0);
                                        long totalMBWritten = totalBytesWritten / (1024 * 1024);

                                        // Aktualizace UI v hlavním vláknì
                                        Invoke((Action)(() =>
                                        {
                                            progressLabel.Text = $"Zapsáno: {totalMBWritten} MB ({speedInMBps:F2} MB/s)";
                                        }));

                                        lastUpdateTime = DateTime.Now;
                                        lastBytesReported = totalBytesWritten;
                                    }
                                }
                            } // Konec using fileStream a sshStream

                            cmd.EndExecute(asyncResult);

                            // Kontrola, zda pøíkaz na serveru probìhl v poøádku
                            if (cmd.ExitStatus != 0)
                            {
                                string errorMessage = cmd.Error;
                                // Vyvoláme výjimku, kterou zachytí vnìjší catch blok
                                throw new Exception($"Pøíkaz na serveru selhal (ExitCode: {cmd.ExitStatus}). Chyba: {errorMessage}");
                            }
                        }
                        client.Disconnect();
                    }
                });

                // Toto se spustí jen pokud Task.Run probìhl bez výjimky
                progressLabel.Text = "Záloha dokonèena!";
                MessageBox.Show("Záloha byla úspìšnì uložena.", "Hotovo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                // Zachytí výjimky z Task.Run (vèetnì té, kterou jsme vyvolali ruènì)
                progressLabel.Text = "Záloha selhala!";
                MessageBox.Show($"Došlo k chybì: {ex.Message}", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                backupButton.Enabled = true;

                // --- OPRAVA 1: Resetování progressBar1 ---
                if (this.Controls.ContainsKey("progressBar1"))
                {
                    var progressBar = this.Controls["progressBar1"] as ProgressBar;
                    if (progressBar != null)
                    {
                        progressBar.Style = ProgressBarStyle.Blocks;
                        progressBar.MarqueeAnimationSpeed = 0;
                        progressBar.Value = 0; // Reset na 0
                    }
                }
                // --- Konec OPRAVY 1 ---
            }
        }

        private void selectSavePathButton_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Komprimovaný obraz disku (*.kod)|*.kod|All Files (*.*)|*.*"; // Nastavení filtru pro typy souborù
                saveFileDialog.Title = "Uložit zálohu jako";
                saveFileDialog.FileName = "backup.kod"; // Výchozí název souboru

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    destinationTextBox.Text = saveFileDialog.FileName; // Nastavení vybrané cesty do destinationTextBox
                }
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Otevøení odkazu ve výchozím prohlížeèi
            try
            {
                Process.Start(new ProcessStartInfo("https://www.oris-core.cz") { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Nepodaøilo se otevøít odkaz: {ex.Message}");
            }
        }
    }
}

