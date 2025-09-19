using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.ServiceModel;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZastitaInformacijaWin
{
    public partial class Form1 : Form
    {
      

        ServiceReference2.Service1Client client;

        public Form1()
        {
            InitializeComponent();

            // WCF klijent
            client = new ServiceReference2.Service1Client();

            // Generic browse dugmad za FSW 
            btnFsBrowseIn.Tag = tbWatchIn;
            btnFsBrowseOut.Tag = tbWatchOut;
            btnFsBrowseIn.Click += BrowseFolder_Click;
            btnFsBrowseOut.Click += BrowseFolder_Click;
        }


      

        private void BrowseFolder_Click(object sender, EventArgs e)
        {
            var target = (sender as Control)?.Tag as TextBox;
            if (target == null) return;
            using (var fbd = new FolderBrowserDialog())
                if (fbd.ShowDialog() == DialogResult.OK)
                    target.Text = fbd.SelectedPath;
        }

        
        private void ChooseInputFromFile(TextBox keypath, TextBox inputpath, TextBox outputpath,
                                         Button encodeFbtn, Button decodeFbtn, string filter)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog { Filter = filter };
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                inputpath.Text = openFileDialog.FileName;
                if (!string.IsNullOrEmpty(keypath.Text) && !string.IsNullOrEmpty(outputpath.Text))
                {
                    encodeFbtn.Enabled = true;
                    decodeFbtn.Enabled = true;
                }
            }
        }

       
        private void ChooseOutputFromFile(TextBox outputpath, Button encodeFbtn, Button decodeFbtn,
                                          FolderBrowserDialog folderBrowserDialog)
        {
            var result = folderBrowserDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                outputpath.Text = folderBrowserDialog.SelectedPath;
                if (Directory.Exists(outputpath.Text))
                {
                    encodeFbtn.Enabled = true;
                    decodeFbtn.Enabled = true;
                }
            }
        }

      
        private void ChooseKeyFromFile(TextBox keypath, TextBox inputpath, TextBox outputpath,
                                       Button encodeFbtn, Button decodeFbtn)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Tekstualni fajlovi (*.txt)|*.txt|Binarni fajlovi (*.bin)|*.bin"
            };
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                keypath.Text = openFileDialog.FileName;
                if (!string.IsNullOrEmpty(keypath.Text) && !string.IsNullOrEmpty(outputpath.Text))
                {
                    encodeFbtn.Enabled = true;
                    decodeFbtn.Enabled = true;
                }
            }
        }

      
        private string GetInputFromFile(TextBox inputPath)
        {
            string input = "";
            if (inputPath.Text.EndsWith(".txt"))
                input = File.ReadAllText(inputPath.Text);
            else if (inputPath.Text.EndsWith(".bin"))
                input = Encoding.Default.GetString(File.ReadAllBytes(inputPath.Text));
            return input;
        }

      
        private string GetKeyFromFile(TextBox keyPath)
        {
            string key = "";
            if (keyPath.Text.EndsWith(".txt"))
                key = File.ReadAllText(keyPath.Text);
            else if (keyPath.Text.EndsWith(".bin"))
                key = Encoding.UTF8.GetString(File.ReadAllBytes(keyPath.Text));
            return key;
        }

      
        private void WriteOutputToFile(string ciphertxt, string path, string filen,
                                       RadioButton txtRadio, RadioButton binRadio)
        {
            string fullPath = Path.Combine(path, filen + (txtRadio.Checked ? ".txt" : ".bin"));
            if (!Directory.Exists(path))
            {
                MessageBox.Show("Folder izlaznog fajla ne postoji!", "Greška",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtRadio.Checked)
                File.WriteAllText(fullPath, ciphertxt);
            else if (binRadio.Checked)
                File.WriteAllBytes(fullPath, Encoding.Default.GetBytes(ciphertxt));
            else
                MessageBox.Show("Niste odabrali ekstenziju izlaza!", "Pokušajte ponovo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }


     //ss ui

        #region Simple substitution

        private async void btnEncryptSS_Click(object sender, EventArgs e)
        {
            string plainText = tbSSInput.Text;
            string key = tbSSKey.Text;
            if (key.Length != 26)
            {
                MessageBox.Show("Kljuc mora imati tacno 26 karaktera!", "Greska",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string chiperText = await client.EncryptSimpleSubstitutionAsync(plainText, key);
            tbSSoutput.Text = chiperText;
        }

        private async void btnSSdecrypt_Click(object sender, EventArgs e)
        {
            string plainText = tbSSInput.Text;
            string key = tbSSKey.Text;
            if (key.Length != 26)
            {
                MessageBox.Show("Kljuc mora imati tacno 26 karaktera!", "Greska",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string chiperText = await client.DecryptSimpleSubstitutionAsync(plainText, key);
            tbSSoutput.Text = chiperText;
        }

        // Fajl/Key/Output browse i file-obrada
        private void btnSSUcitajUlazniFajl_Click(object sender, EventArgs e)
        {
            string filter = "Tekstualni fajlovi (*.txt)|*.txt|Binarni fajlovi (*.bin)|*.bin";
            ChooseInputFromFile(tbSSKljucFajl, tbSSUlazniFajl, tbSSFolderIzlaznog,
                                btnSSEncryptFile, btnSSDecryptFile, filter);
        }

        private void btnSSKljucFajl_Click(object sender, EventArgs e)
            => ChooseKeyFromFile(tbSSKljucFajl, tbSSUlazniFajl, tbSSFolderIzlaznog,
                                 btnSSEncryptFile, btnSSDecryptFile);

        private void btnSSFolderIzlaznog_Click(object sender, EventArgs e)
            => ChooseOutputFromFile(tbSSFolderIzlaznog, btnSSEncryptFile, btnSSDecryptFile, fbSSizlaznifajl);

        private async void btnSSEncryptFile_Click(object sender, EventArgs e)
        {
            string inputFile = GetInputFromFile(tbSSUlazniFajl);
            string kljuc = GetKeyFromFile(tbSSKljucFajl);
            string outputName = tbSSNazivIzlaznog.Text;

            if (string.IsNullOrEmpty(outputName))
            {
                MessageBox.Show("Unesite ime izlaznog fajla!", "Upozorenje!",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (kljuc.Length != 26)
            {
                MessageBox.Show("Kljuc mora biti tacno 26 karaktera", "Greska!",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string ciphertext = await client.EncryptSimpleSubstitutionAsync(inputFile, kljuc);
            WriteOutputToFile(ciphertext, tbSSFolderIzlaznog.Text, outputName, rbtnSSTXT, rbtnSSBIN);
        }

        private async void btnSSDecryptFile_Click(object sender, EventArgs e)
        {
            string inputFile = GetInputFromFile(tbSSUlazniFajl);
            string kljuc = GetKeyFromFile(tbSSKljucFajl);
            string outputName = tbSSNazivIzlaznog.Text;

            if (string.IsNullOrEmpty(outputName))
            {
                MessageBox.Show("Unesite ime izlaznog fajla!", "Upozorenje!",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (kljuc.Length != 26)
            {
                MessageBox.Show("Kljuc mora biti tacno 26 karaktera", "Greska!",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string ciphertext = await client.DecryptSimpleSubstitutionAsync(inputFile, kljuc);
            WriteOutputToFile(ciphertext, tbSSFolderIzlaznog.Text, outputName, rbtnSSTXT, rbtnSSBIN);
        }

        #endregion


       

        #region A52

       //helpers

        //za kljuc da prepravim
        private byte[] HexToBytesA52(string hex)
        {
            hex = (hex ?? "").Trim().Replace(" ", "");
            if (hex.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) hex = hex.Substring(2);
            if (hex.Length != 16) throw new ArgumentException("A5/2: ključ mora imati tačno 16 heks cifara (8 bajtova).");
            var bytes = new byte[8];
            for (int i = 0; i < 8; i++) bytes[i] = byte.Parse(hex.Substring(2 * i, 2), NumberStyles.HexNumber);
            return bytes;
        }

        private int ParseFrame22A52(string text)
        {
            text = (text ?? "").Trim();
            int value = text.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
                      ? int.Parse(text.Substring(2), NumberStyles.HexNumber)
                      : int.Parse(text, CultureInfo.InvariantCulture);
            if (value < 0 || value >= (1 << 22))
                throw new ArgumentOutOfRangeException(nameof(text), "A5/2: frame mora biti u opsegu 0 .. 2^22-1.");
            return value;
        }

        private async void btnA52Encrypt_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtA52KeyHex.Text)) { MessageBox.Show("Unesi ključ (16 heks cifara)."); return; }
                if (string.IsNullOrWhiteSpace(txtA52Frame.Text)) { MessageBox.Show("Unesi frame (0 .. 2^22-1)."); return; }

                byte[] pt = Encoding.UTF8.GetBytes(txtA52Plain.Text ?? "");
                byte[] key8 = HexToBytesA52(txtA52KeyHex.Text);
                int frame22 = ParseFrame22A52(txtA52Frame.Text);

                byte[] ct = await client.EncryptA52Async(pt, key8, frame22);
                if (ct == null || ct.Length == 0) { MessageBox.Show("Servis vratio prazan rezultat."); return; }
                //konvertujem tekst posto je ovo za input ne za foldere
                txtA52CipherBase64.Text = Convert.ToBase64String(ct);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nije uspelo enkriptovanje:\n" + ex.Message +
                    (ex.InnerException != null ? ("\nInner: " + ex.InnerException.Message) : ""));
            }
        }

        private async void btnA52Decrypt_Click(object sender, EventArgs e)
        {
            try
            {
                byte[] ct = Convert.FromBase64String(txtA52CipherBase64.Text);
                byte[] key8 = HexToBytesA52(txtA52KeyHex.Text);
                int frame22 = ParseFrame22A52(txtA52Frame.Text);

                var pt = await client.DecryptA52Async(ct, key8, frame22);
                if (pt == null) return;

                txtA52CipherBase64.Text = Encoding.UTF8.GetString(pt);
            }
            catch
            {
                MessageBox.Show("Nije uspelo dekriptovanje", "Pokusajte ponovo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ---- Helpers (fajlovi) ----

        private byte[] HexToBytes16(string hex)
        {
            hex = (hex ?? "").Trim().Replace(" ", "");
            if (hex.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) hex = hex.Substring(2);
            if (hex.Length != 16) throw new ArgumentException("Key u .txt mora imati 16 heks cifara (8 bajtova).");
            var b = new byte[8];
            for (int i = 0; i < 8; i++) b[i] = byte.Parse(hex.Substring(2 * i, 2), NumberStyles.HexNumber);
            return b;
        }

        private byte[] ReadKey8FromPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                throw new FileNotFoundException("Key fajl ne postoji.", path);

            var ext = Path.GetExtension(path).ToLowerInvariant();
            if (ext == ".bin")
            {
                var kb = File.ReadAllBytes(path);
                if (kb.Length != 8) throw new ArgumentException("Key .bin mora imati tačno 8 bajtova.");
                return kb;
            }
            var txt = File.ReadAllText(path).Trim(); // .txt
            return HexToBytes16(txt);
        }

        private int ParseFrame22(string text)
        {
            text = (text ?? "").Trim();
            int v = text.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
                ? int.Parse(text.Substring(2), NumberStyles.HexNumber)
                : int.Parse(text, CultureInfo.InvariantCulture);
            if (v < 0 || v >= (1 << 22)) throw new ArgumentOutOfRangeException(nameof(text), "Frame mora biti u opsegu 0..2^22-1.");
            return v;
        }

        private int ReadFrameFromPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                throw new FileNotFoundException("Frame fajl ne postoji.", path);

            var ext = Path.GetExtension(path).ToLowerInvariant();
            if (ext == ".txt")
            {
                var s = File.ReadAllText(path).Trim();
                return ParseFrame22(s);
            }
            var fb = File.ReadAllBytes(path); // .bin
            if (fb.Length == 0 || fb.Length > 4)
                throw new ArgumentException("Frame .bin fajl očekuje 1–4 bajta (LE).");
            int val = 0;
            for (int i = 0; i < fb.Length; i++) val |= (fb[i] << (8 * i));
            val &= ((1 << 22) - 1);
            return val;
        }

        private byte[] ReadAllBytesRequired(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                throw new FileNotFoundException("Ulazni fajl ne postoji.", path);
            return File.ReadAllBytes(path);
        }

        private void WriteOutputA52(byte[] data, string folder, string name, RadioButton txtRadio, RadioButton binRadio)
        {
            if (!Directory.Exists(folder)) { MessageBox.Show("Izlazni folder ne postoji!"); return; }

            string fullPath;
            if (binRadio.Checked)
            {
                fullPath = Path.Combine(folder, name + ".bin");
                File.WriteAllBytes(fullPath, data);
            }
            else if (txtRadio.Checked)
            {
                fullPath = Path.Combine(folder, name + ".txt");
                File.WriteAllText(fullPath, Convert.ToBase64String(data));
            }
            else
            {
                MessageBox.Show("Izaberi format (.txt ili .bin)");
                return;
            }

            MessageBox.Show("Sačuvano: " + fullPath);
        }

        private void WriteDecryptedOutputA52(byte[] plaintext, string folder, string name,
                                             RadioButton txtRadio, RadioButton binRadio)
        {
            if (!Directory.Exists(folder)) { MessageBox.Show("Izlazni folder ne postoji!"); return; }

            string fullPath;
            if (binRadio.Checked)
            {
                fullPath = Path.Combine(folder, name + ".bin");       // raw bytes
                File.WriteAllBytes(fullPath, plaintext);
            }
            else if (txtRadio.Checked)
            {
                fullPath = Path.Combine(folder, name + ".txt");       // UTF-8 tekst
                File.WriteAllText(fullPath, Encoding.UTF8.GetString(plaintext));
            }
            else
            {
                MessageBox.Show("Izaberi format (.txt ili .bin)");
                return;
            }

            MessageBox.Show("Sačuvano: " + fullPath);
        }

        private uint ParseNonce(string text)
        {
            text = (text ?? "").Trim();
            if (string.IsNullOrEmpty(text)) return 0u; // default
            if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                return uint.Parse(text.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            return uint.Parse(text, CultureInfo.InvariantCulture);
        }

        

        private void btnA52UcitajUlazniFajl_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog
            {
                Filter = "Tekstualni fajlovi (*.txt)|*.txt|Binarni fajlovi (*.bin)|*.bin|Svi fajlovi (*.*)|*.*",
                RestoreDirectory = true,
                CheckFileExists = true
            })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                    tbA52UlazniFajl.Text = ofd.FileName;
            }
        }

        private void btnA52KljucFajl_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog
            {
                Filter = "Tekstualni fajlovi (*.txt)|*.txt|Binarni fajlovi (*.bin)|*.bin",
                RestoreDirectory = true
            })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                    tbA52KljucFajl.Text = ofd.FileName;
            }
        }

        private void btnA52FrameFajl_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog
            {
                Filter = "Tekstualni fajlovi (*.txt)|*.txt|Binarni fajlovi (*.bin)|*.bin",
                RestoreDirectory = true
            })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                    tbA52FrameFajl.Text = ofd.FileName;
            }
        }

        private void btnA52FolderIzlaznog_Click(object sender, EventArgs e)
            => ChooseOutputFromFile(tbA52FolderIzlaznog, btnA52EncryptFile, btnA52DecryptFile, fbA52IzlazniFolder);

        // ---- Enkripcija/Dekripcija fajlova (A52) ----

        private async void btnA52EncryptFile_Click(object sender, EventArgs e)
        {
            try
            {
                var inputPath = tbA52UlazniFajl.Text;
                var keyPath = tbA52KljucFajl.Text;
                var framePath = tbA52FrameFajl.Text;
                var outFolder = tbA52FolderIzlaznog.Text;
                var outName = tbA52NazivIzlaznog.Text;

                byte[] pt = ReadAllBytesRequired(inputPath);
                byte[] key8 = ReadKey8FromPath(keyPath);
                int frame22 = ReadFrameFromPath(framePath);

                uint nonce = 0;
                if (chkA52CTR.Checked) nonce = ParseNonce(txtA52NonceHex.Text);

                byte[] ct = chkA52CTR.Checked
                    ? await client.EncryptA52_CTRAsync(pt, key8, frame22, nonce)
                    : await client.EncryptA52Async(pt, key8, frame22);

                if (ct == null) { MessageBox.Show("Servis vratio prazan rezultat."); return; }

                WriteOutputA52(ct, outFolder, outName, rbtnA52TXT, rbtnA52BIN);

                if (cbA52UseMD5 != null && cbA52UseMD5.Checked)
                {
                    string md5Hex = await client.ComputeMD5HexAsync(pt, false);
                    if (tbA52Md5Preview != null)
                    {
                        tbA52Md5Preview.ReadOnly = true;
                        tbA52Md5Preview.Text = md5Hex;
                    }
                    string outPathForMd5 = Path.Combine(outFolder, outName + (rbtnA52TXT.Checked ? ".txt" : ".bin"));
                    File.WriteAllText(outPathForMd5 + ".md5", md5Hex);
                }
            }
            catch (FaultException fe) { MessageBox.Show("Greška servisa: " + fe.Message); }
            catch (Exception ex) { MessageBox.Show("Greška pri enkripciji: " + ex.Message); }
        }

        private async void btnA52DecryptFile_Click(object sender, EventArgs e)
        {
            try
            {
                var inputPath = tbA52UlazniFajl.Text;
                var keyPath = tbA52KljucFajl.Text;
                var framePath = tbA52FrameFajl.Text;
                var outFolder = tbA52FolderIzlaznog.Text;
                var outName = tbA52NazivIzlaznog.Text;

                byte[] inputData = inputPath.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)
                    ? Convert.FromBase64String(File.ReadAllText(inputPath).Trim())
                    : ReadAllBytesRequired(inputPath);

                byte[] key8 = ReadKey8FromPath(keyPath);
                int frame22 = ReadFrameFromPath(framePath);

                uint nonce = 0;
                if (chkA52CTR.Checked) nonce = ParseNonce(txtA52NonceHex.Text);

                byte[] pt = chkA52CTR.Checked
                    ? await client.DecryptA52_CTRAsync(inputData, key8, frame22, nonce)
                    : await client.DecryptA52Async(inputData, key8, frame22);

                if (pt == null) { MessageBox.Show("Servis vratio prazan rezultat."); return; }

                WriteDecryptedOutputA52(pt, outFolder, outName, rbtnA52TXT, rbtnA52BIN);

                if (cbA52UseMD5 != null && cbA52UseMD5.Checked)
                {
                    string actualMd5 = await client.ComputeMD5HexAsync(pt, false);
                    if (tbA52Md5Preview != null)
                    {
                        tbA52Md5Preview.ReadOnly = true;
                        tbA52Md5Preview.Text = actualMd5;
                    }

                    string outPathForMd5 = Path.Combine(outFolder, outName + (rbtnA52TXT.Checked ? ".txt" : ".bin"));
                    string md5Path = outPathForMd5 + ".md5";
                    if (File.Exists(md5Path))
                    {
                        string expected = (File.ReadAllText(md5Path) ?? "").Trim();
                        if (string.Equals(expected, actualMd5, StringComparison.OrdinalIgnoreCase))
                            MessageBox.Show("MD5 OK – integritet potvrđen.");
                        else
                            MessageBox.Show("MD5 NE ODGOVARA – fajl je izmenjen ili oštećen.");
                    }
                    else
                    {
                        File.WriteAllText(md5Path, actualMd5);
                    }
                }
            }
            catch (FaultException fe) { MessageBox.Show("Greška servisa: " + fe.Message); }
            catch (Exception ex) { MessageBox.Show("Greška pri dekripciji: " + ex.Message); }
        }

        private void A52_Click(object sender, EventArgs e) { }
        private void label24_Click(object sender, EventArgs e) { }

        #endregion


      
        #region MD5

        private async void btnMd5HashText_Click(object sender, EventArgs e)
        {
            try
            {
                var upper = cbMd5Upper.Checked;
                string hex = await client.ComputeMD5OfStringAsync(tbMd5Input.Text ?? string.Empty, upper);
                tbMd5TextHash.Text = hex;
            }
            catch (Exception ex) { MessageBox.Show("Greška (MD5 tekst): " + ex.Message); }
        }

        private void btnMd5Browse_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog { Title = "Izaberi fajl koji će se heširati", Filter = "Svi fajlovi|*.*" };
            if (ofd.ShowDialog() == DialogResult.OK) tbMd5FileInput.Text = ofd.FileName;
        }

        private void btnMd5BrowseFolder_Click(object sender, EventArgs e)
        {
            using var fbd = new FolderBrowserDialog { Description = "Izaberi folder za izlazni MD5 fajl" };
            if (fbd.ShowDialog() == DialogResult.OK) tbMd5FileOutput.Text = fbd.SelectedPath;
        }

        private async void btnMd5HashFile_Click(object sender, EventArgs e)
        {
            try
            {
                string inPath = tbMd5FileInput.Text.Trim();
                if (!File.Exists(inPath)) { MessageBox.Show("Nisi izabrao ulazni fajl ili putanja nije dobra!"); return; }

                string outFolder = tbMd5FileOutput.Text.Trim();
                if (string.IsNullOrWhiteSpace(outFolder) || !Directory.Exists(outFolder))
                { MessageBox.Show("Izaberi ispravan izlazni folder!"); return; }

                string outName = tbMd5FileOutputName.Text.Trim();
                if (string.IsNullOrWhiteSpace(outName)) { MessageBox.Show("Unesi naziv izlaznog fajla!"); return; }

                byte[] data = File.ReadAllBytes(inPath);

                if (rbtnmd5txt.Checked)
                {
                    string hex = await client.ComputeMD5HexAsync(data, false);
                    WriteOutputToFile(hex, outFolder, outName, rbtnmd5txt, rbtnBIN);
                }
                else if (rbtnBIN.Checked)
                {
                    byte[] digest = await client.ComputeMD5Async(data);
                    File.WriteAllBytes(Path.Combine(outFolder, outName + ".bin"), digest);
                }
                else
                {
                    MessageBox.Show("Izaberi format (.txt ili .bin)!");
                    return;
                }

                MessageBox.Show("MD5 fajl uspešno sačuvan.", "Uspeh");
            }
            catch (Exception ex) { MessageBox.Show("Greška: " + ex.Message); }
        }

        private void txtA52NonceHex_TextChanged(object sender, EventArgs e) { }

        private void btnA52Md5Copy_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(tbA52Md5Preview.Text))
                Clipboard.SetText(tbA52Md5Preview.Text);
        }

        private void btnA52Md5Compare_Click(object sender, EventArgs e)
        {
            string actual = (tbA52Md5Preview.Text ?? "").Trim();
            string expected = (tbA52Md5Expected.Text ?? "").Trim();
            MessageBox.Show(string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase)
                ? "MD5 OK – poklapa se." : "MD5 NE ODGOVARA.");
        }

        #endregion



        #region fsw

        private FileSystemWatcher _fsw;
        //izmenjeni fajlovi
        private readonly ConcurrentDictionary<string, DateTime> _pending = new ConcurrentDictionary<string, DateTime>();
        private System.Threading.Timer _debounceTimer; //timer za pending 

        private void btnWatchStart_Click(object sender, EventArgs e)
        {
            var inDir = (tbWatchIn.Text ?? "").Trim();
            var outDir = (tbWatchOut.Text ?? "").Trim();
            if (!Directory.Exists(inDir) || !Directory.Exists(outDir))
            { MessageBox.Show("Proveri ulazni/izlazni folder."); return; }

            _fsw = new FileSystemWatcher(inDir)
            {
                Filter = "*.*", //pratim sve fajlove
                IncludeSubdirectories = cbWatchSubdirs.Checked,
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.Size | NotifyFilters.LastWrite
            };
            _fsw.Created += OnFsEvent;
            _fsw.Changed += OnFsEvent;
            _fsw.Renamed += OnFsRenamed;
            _fsw.EnableRaisingEvents = true;

            _debounceTimer = new System.Threading.Timer(ProcessPending, null, 500, 500);
            btnWatchStart.Enabled = false; btnWatchStop.Enabled = true;
            LogFs("Watcher pokrenut.");
        }

        private void btnWatchStop_Click(object sender, EventArgs e)
        {
            if (_fsw != null)
            {
                _fsw.EnableRaisingEvents = false;
                _fsw.Created -= OnFsEvent;
                _fsw.Changed -= OnFsEvent;
                _fsw.Renamed -= OnFsRenamed;
                _fsw.Dispose();
                _fsw = null;
            }
            _debounceTimer?.Dispose();
            _debounceTimer = null;
            _pending.Clear();
            btnWatchStart.Enabled = true; btnWatchStop.Enabled = false;
            LogFs("Watcher zaustavljen.");
        }

        private void OnFsEvent(object s, FileSystemEventArgs e)
        {
            try
            {
                var name = Path.GetFileName(e.FullPath);
                if (string.IsNullOrEmpty(name)) return;
                //privremeni fajlovi
                if (name.StartsWith("~") || name.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase)) return;

                // ignorisi sve u izlaznom folderu (da ne udje u petlju)
                var outDir = (tbWatchOut.Text ?? "").Trim();
                if (!string.IsNullOrEmpty(outDir))
                {
                    var fullOut = Path.GetFullPath(outDir) + Path.DirectorySeparatorChar;
                    var fullPath = Path.GetFullPath(e.FullPath);
                    if (fullPath.StartsWith(fullOut, StringComparison.OrdinalIgnoreCase)) return;
                }

                if (!PassesExtFilter(name)) return;

                LogFs($"[{e.ChangeType}] {name}");
                _pending[e.FullPath] = DateTime.UtcNow; // zabelezi vreme poslednje izmene
            }
            catch (Exception ex) { LogFs("OnFsEvent error: " + ex.Message); }
        }

        private void OnFsRenamed(object s, RenamedEventArgs e)
        {
            LogFs($"[RENAMED] {Path.GetFileName(e.OldFullPath)} → {Path.GetFileName(e.FullPath)}");
            OnFsEvent(s, new FileSystemEventArgs(WatcherChangeTypes.Changed,
                    Path.GetDirectoryName(e.FullPath), Path.GetFileName(e.FullPath)));
        }

        private bool PassesExtFilter(string fileName)
        {
            if (rbFsFilterAll != null && rbFsFilterAll.Checked) return true;
            var ext = Path.GetExtension(fileName).ToLowerInvariant();
            if (rbFsFilterTXT.Checked) return ext == ".txt";
            if (rbFsFilterBIN.Checked) return ext == ".bin";
            return true;
        }

        private async void ProcessPending(object _)
        {
            try
            {
                var now = DateTime.UtcNow;
                foreach (var kv in _pending.ToArray())
                {
                    if ((now - kv.Value).TotalMilliseconds < 600) continue; 
                    if (_pending.TryRemove(kv.Key, out DateTime _))
                        await ProcessOneWatchedFileAsync(kv.Key);
                }
            }
            catch (Exception ex) { LogFs("ProcessPending error: " + ex.Message); }
        }
        //sigurna fja za upis 
        private void WriteAllTextAtomic(string path, string content, Encoding enc)
        {
            var tmp = path + ".tmp";
            File.WriteAllText(tmp, content, enc);
            if (File.Exists(path)) File.Delete(path);
            File.Move(tmp, path);
        }

        private void WriteAllBytesAtomic(string path, byte[] data)
        {
            var tmp = path + ".tmp";
            File.WriteAllBytes(tmp, data);
            if (File.Exists(path)) File.Delete(path);
            File.Move(tmp, path);
        }

        private async Task<byte[]> SafeReadAllBytesAsync(string path, int retries = 6, int delayMs = 300)
        {
            //pokusavamo da procitamo do 6 puta
            for (int i = 0; i < retries; i++)
            {
                try { return File.ReadAllBytes(path); }
                catch { await Task.Delay(delayMs); }
            }
            LogFs("Ne mogu da pročitam (zaključan?): " + path);
            return null;
        }

        private void LogFs(string msg)
        {
            if (lbFsLog == null) return;
            this.BeginInvoke((Action)(() => lbFsLog.Items.Add($"{DateTime.Now:HH:mm:ss}  {msg}")));
        }

        private async Task ProcessOneWatchedFileAsync(string inputPath)
        {
            LogFs($"[PROCESS] {Path.GetFileName(inputPath)}");
            var bytes = await SafeReadAllBytesAsync(inputPath);
            if (bytes == null) return;

            var outDir = (tbWatchOut.Text ?? "").Trim();
            var baseName = Path.GetFileNameWithoutExtension(inputPath);

            try
            {
                // UI kontrola sa UI threada
                TabPage selected = null;
                this.Invoke((Action)(() => selected = tabFswAlgo.SelectedTab));

                if (selected == tpFsA52)
                    await FsProcessA52Async(inputPath, bytes, outDir, baseName);
                else if (selected == tpFsSS)
                    await FsProcessSSAsync(inputPath, outDir, baseName);
                else if (selected == tpFsMD5)
                    await FsProcessMD5Async(inputPath, bytes, outDir, baseName);
            }
            catch (Exception ex) { LogFs("Greška obrada: " + ex.Message); }
        }

        private async Task FsProcessA52Async(string inputPath, byte[] data, string outDir, string baseName)
        {
            byte[] key8 = ReadKey8FromPath(tbA52KljucFile.Text);
            int frame22 = ReadFrameFromPath(tbA52FrameFile.Text);
            uint nonce = chkA52ctrmode.Checked ? ParseNonce(txtA52Nonce.Text) : 0;

            bool doEncrypt = rbtnFsA52Encrypt.Checked;
            bool outTxt = rbtna52t.Checked;
            string outPath = Path.Combine(outDir, baseName + (outTxt ? ".txt" : ".bin"));

            byte[] result = doEncrypt
                ? (chkA52ctrmode.Checked
                    ? await client.EncryptA52_CTRAsync(data, key8, frame22, nonce)
                    : await client.EncryptA52Async(data, key8, frame22))
                : (chkA52ctrmode.Checked
                    ? await client.DecryptA52_CTRAsync(data, key8, frame22, nonce)
                    : await client.DecryptA52Async(data, key8, frame22));

            if (outTxt)
                WriteAllTextAtomic(outPath, doEncrypt ? Convert.ToBase64String(result) : Encoding.UTF8.GetString(result), Encoding.UTF8);
            else
                WriteAllBytesAtomic(outPath, result);

            LogFs($"{(doEncrypt ? "Enc" : "Dec")} A5/2 → {Path.GetFileName(outPath)}");

            if (chkmd5mode.Checked)
            {
                string md5Hex = await client.ComputeMD5HexAsync(doEncrypt ? data : result, false);
                WriteAllTextAtomic(outPath + ".md5", md5Hex, Encoding.UTF8);
                this.BeginInvoke((Action)(() => tbFsMd5Preview.Text = md5Hex));
            }
        }

        private async Task FsProcessSSAsync(string inputPath, string outDir, string baseName)
        {
            string inputText = inputPath.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)
                ? File.ReadAllText(inputPath)
                : Encoding.Default.GetString(File.ReadAllBytes(inputPath));

            string key = (tbFS_SSKey.Text ?? "").Trim();
            if (key.Length != 26) throw new ArgumentException("SS: ključ mora imati tačno 26 slova.");

            bool doEncrypt = rbtnFS_SSEnc.Checked;
            bool outTxt = rbtnFS_SSTXT.Checked;
            string outPath = Path.Combine(outDir, baseName + (outTxt ? ".txt" : ".bin"));

            string output = doEncrypt
                ? await client.EncryptSimpleSubstitutionAsync(inputText, key)
                : await client.DecryptSimpleSubstitutionAsync(inputText, key);

            if (outTxt) WriteAllTextAtomic(outPath, output, Encoding.UTF8);
            else WriteAllBytesAtomic(outPath, Encoding.Default.GetBytes(output));

            LogFs($"{(doEncrypt ? "Enc" : "Dec")} SS → {Path.GetFileName(outPath)}");
        }

        private async Task FsProcessMD5Async(string inputPath, byte[] data, string outDir, string baseName)
        {
            bool outTxt = rbtnFS_MD5TXT.Checked;
            string outPath = Path.Combine(outDir, baseName + (outTxt ? ".txt" : ".bin"));

            if (outTxt)
            {
                string hex = await client.ComputeMD5HexAsync(data, false);
                this.BeginInvoke((Action)(() => tbFsMd5Preview.Text = hex));
                WriteAllTextAtomic(outPath, hex, Encoding.UTF8);
                if (cbFS_SaveDotMd5.Checked) WriteAllTextAtomic(outPath + ".md5", hex, Encoding.UTF8);
            }
            else
            {
                byte[] digest = await client.ComputeMD5Async(data);
                WriteAllBytesAtomic(outPath, digest);

                if (cbFS_SaveDotMd5.Checked)
                {
                    string hex = await client.ComputeMD5HexAsync(data, false);
                    WriteAllTextAtomic(outPath + ".md5", hex, Encoding.UTF8);
                    this.BeginInvoke((Action)(() => tbFsMd5Preview.Text = hex));
                }
            }

            LogFs($"MD5 → {Path.GetFileName(outPath)}");
        }

        private void btnA52KljucFile_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog
            {
                Filter = "Tekstualni fajlovi (*.txt)|*.txt|Binarni fajlovi (*.bin)|*.bin",
                RestoreDirectory = true
            })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                    tbA52KljucFile.Text = ofd.FileName;
            }
        }

        private void btnA52FrameFile_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog
            {
                Filter = "Tekstualni fajlovi (*.txt)|*.txt|Binarni fajlovi (*.bin)|*.bin",
                RestoreDirectory = true
            })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                    tbA52FrameFile.Text = ofd.FileName;
            }
        }

        private void tbA52FrameFile_TextChanged(object sender, EventArgs e) { }

        #endregion


      

        #region TCP

        private TcpListener _tcpListener; //server uloga da slusa konekcije
        private CancellationTokenSource _tcpCts; // za gasenje async petlji

        private void LogTcp(string msg)
        {
            if (lbTcpLog == null) return;
            this.BeginInvoke((Action)(() => lbTcpLog.Items.Add($"{DateTime.Now:HH:mm:ss}  {msg}")));
        }

        
        //browse za fajlove i foldere
        private void btnTcpBrowseSendFile_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog { Filter = "Svi fajlovi (*.*)|*.*" };
            if (ofd.ShowDialog() == DialogResult.OK) tbTcpSendFile.Text = ofd.FileName;
        }

        private void btnTcpBrowseSaveDir_Click(object sender, EventArgs e)
        {
            using var fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK) tbTcpSaveDir.Text = fbd.SelectedPath;
        }

        private void btnTcpA52KeyBrowse_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog { Filter = "Tekstualni (*.txt)|*.txt|Binarni (*.bin)|*.bin" };
            if (ofd.ShowDialog() == DialogResult.OK) tbTcpA52Key.Text = ofd.FileName;
        }

        private void btnTcpA52FrameBrowse_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog { Filter = "Tekstualni (*.txt)|*.txt|Binarni (*.bin)|*.bin" };
            if (ofd.ShowDialog() == DialogResult.OK) tbTcpA52Frame.Text = ofd.FileName;
        }

        private void btnTcpRcvA52KeyBrowse_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog { Filter = "Tekstualni (*.txt)|*.txt|Binarni (*.bin)|*.bin" };
            if (ofd.ShowDialog() == DialogResult.OK) tbTcpRcvA52Key.Text = ofd.FileName;
        }

        private void btnTcpRcvA52FrameBrowse_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog { Filter = "Tekstualni (*.txt)|*.txt|Binarni (*.bin)|*.bin" };
            if (ofd.ShowDialog() == DialogResult.OK) tbTcpRcvA52Frame.Text = ofd.FileName;
        }

        // send

        private async void btnTcpSend_Click(object sender, EventArgs e)
        {
            try
            {
                string host = (tbTcpHost.Text ?? "").Trim();
                int port = int.Parse(tbTcpPort.Text);

                string inputPath = (tbTcpSendFile.Text ?? "").Trim();
                if (!File.Exists(inputPath)) { MessageBox.Show("Izaberi fajl za slanje."); return; }

                byte[] plain = File.ReadAllBytes(inputPath);
                byte[] md5 = await client.ComputeMD5Async(plain); // 16 bajtova

                // Enkripcija po izboru taba
                byte[] payload;
                if (tabTcpSendAlgo.SelectedTab == tpTcpSendA52)
                {
                    byte[] key8 = ReadKey8FromPath(tbTcpA52Key.Text);
                    int frame22 = ReadFrameFromPath(tbTcpA52Frame.Text);
                    if (chkTcpA52CTR.Checked)
                    {
                        uint nonce = ParseNonce(tbTcpA52Nonce.Text);
                        payload = await client.EncryptA52_CTRAsync(plain, key8, frame22, nonce);
                    }
                    else
                    {
                        payload = await client.EncryptA52Async(plain, key8, frame22);
                    }
                }
                else // tpTcpSendSS
                {
                    string key = NormalizeAndValidateSSKey(tbTcpSSKey.Text);
                    string ct = await client.EncryptSimpleSubstitutionAsync(Encoding.UTF8.GetString(plain), key);
                    // if (key.Length != 26) { MessageBox.Show("SS ključ mora imati tačno 26 karaktera."); return; }
                    payload = Encoding.UTF8.GetBytes(ct);
                }
                //da prikazem hash
                if (tbTcpSendMd5 != null)
                    this.BeginInvoke((Action)(() => tbTcpSendMd5.Text = BitConverter.ToString(md5).Replace("-", "").ToLowerInvariant()));

                await SendFileAsync(host, port, Path.GetFileName(inputPath), payload, md5);
                LogTcp($"Poslato: {Path.GetFileName(inputPath)} ({payload.Length} B)");
            }
            catch (Exception ex)
            {
                LogTcp("SEND greška: " + ex.Message);
                MessageBox.Show(ex.Message, "TCP Send");
            }
        }
        //ovo mi je klijent
        private async Task SendFileAsync(string host, int port, string fileName, byte[] payload, byte[] md5)
        {
            using var tcp = new TcpClient(); //za svaki send pravim novog klijenta
            await tcp.ConnectAsync(host, port);
            using var net = tcp.GetStream();
            using var bw = new BinaryWriter(net, Encoding.UTF8, leaveOpen: true);

            // Protokol: name(string), size(Int64), hashLen(Int32), hash(bytes), payload(bytes)
            bw.Write(fileName);
            bw.Write((long)payload.Length);
            bw.Write((int)md5.Length);
            bw.Write(md5);
            bw.Write(payload);
            bw.Flush();
        }

        //  RECEIVE 

        private void btnTcpStartServer_Click(object sender, EventArgs e)
        {
            try
            {
                int port = int.Parse(tbTcpRcvPort.Text);
                //folder za cuvanje
                if (!Directory.Exists(tbTcpSaveDir.Text)) { MessageBox.Show("Izaberi 'Save to' folder."); return; }

                _tcpCts = new CancellationTokenSource();
                _tcpListener = new TcpListener(IPAddress.Any, port);
                _tcpListener.Start();
                _ = AcceptLoopAsync(_tcpCts.Token); // da ceka klijente

                btnTcpStartServer.Enabled = false;
                btnTcpStopServer.Enabled = true;
                LogTcp($"Server sluša na :{port}");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "TCP Start"); }
        }

        private void btnTcpStopServer_Click(object sender, EventArgs e)
        {
            try
            {
                _tcpCts?.Cancel();
                _tcpListener?.Stop();
                btnTcpStartServer.Enabled = true;
                btnTcpStopServer.Enabled = false;
                LogTcp("Server zaustavljen.");
            }
            catch { }
        }

        //server accept da mi se svaki klijent odradi posebno
        private async Task AcceptLoopAsync(CancellationToken ct)
        {
            try
            {
                while (!ct.IsCancellationRequested)
                {
                    var cli = await _tcpListener.AcceptTcpClientAsync();
                    _ = HandleClientAsync(cli, ct); //za svakog klijenta pozivam 
                }
            }
            catch (ObjectDisposedException) { } // stop
            catch (Exception ex) { LogTcp("Accept greška: " + ex.Message); }
        }

        //obrada klijenta
        private async Task HandleClientAsync(TcpClient cli, CancellationToken ct)
        {
            using (cli)
            using (var net = cli.GetStream())
            using (var br = new BinaryReader(net, Encoding.UTF8, leaveOpen: true))
            {
                try
                {
                    // header
                    string fileName = br.ReadString();
                    long size = br.ReadInt64();
                    int hashLen = br.ReadInt32();
                    byte[] sentHash = br.ReadBytes(hashLen);

                    // payload bytes (tacno N)
                    byte[] payload = await ReadExactAsync(net, (int)size, ct);

                    // dekripcija po izboru taba
                    byte[] plain;
                    if (tabTcpRcvAlgo.SelectedTab == tpTcpRcvA52)
                    {
                        byte[] key8 = ReadKey8FromPath(tbTcpRcvA52Key.Text);
                        int frame22 = ReadFrameFromPath(tbTcpRcvA52Frame.Text);
                        if (chkTcpRcvA52CTR.Checked)
                        {
                            uint nonce = ParseNonce(tbTcpRcvNonce.Text);
                            plain = await client.DecryptA52_CTRAsync(payload, key8, frame22, nonce);
                        }
                        else
                        {
                            plain = await client.DecryptA52Async(payload, key8, frame22);
                        }
                    }
                    else // tpTcpRcvSS
                    {
                        string key = NormalizeAndValidateSSKey(tbTcpRcvSSKey.Text);
                        string txt = await client.DecryptSimpleSubstitutionAsync(Encoding.UTF8.GetString(payload), key);
                        // if (key.Length != 26) throw new ArgumentException("SS ključ mora imati tačno 26 karaktera.");
                        plain = Encoding.UTF8.GetBytes(txt);
                    }

                    // MD5 verifikacija (hash se salje za original)
                    byte[] calc = await client.ComputeMD5Async(plain);
                    bool ok = calc.SequenceEqual(sentHash);
                    this.BeginInvoke((Action)(() => tbTcpRcvMd5.Text = BitConverter.ToString(calc).Replace("-", "").ToLowerInvariant()));

                    // Upis rezultata (dekriptovan fajl)
                    string outPath = Path.Combine(tbTcpSaveDir.Text, fileName);
                    Directory.CreateDirectory(Path.GetDirectoryName(outPath));
                    File.WriteAllBytes(outPath, plain);

                    LogTcp($"Primljeno: {fileName} ({size} B)  MD5 {(ok ? "OK" : "NE ODGOVARA")}");

                    if (!ok) MessageBox.Show("MD5 NE ODGOVARA – fajl je oštećen ili parametri nisu isti.", "TCP Receive");
                }
                catch (Exception ex) { LogTcp("Receive greška: " + ex.Message); }
            }
        }

        private static async Task<byte[]> ReadExactAsync(Stream s, int count, CancellationToken ct)
        {
            byte[] buf = new byte[count];
            int off = 0;
            while (off < count)
            {
                int n = await s.ReadAsync(buf, off, count - off, ct);
                if (n == 0) throw new IOException("Veza zatvorena pre isteka podataka.");
                off += n;
            }
            return buf;
        }

        //handleri
        private void btnTcpA52KeyFile_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog { Filter = "Tekstualni (*.txt)|*.txt|Binarni (*.bin)|*.bin" };
            if (ofd.ShowDialog() == DialogResult.OK) tbTcpA52Key.Text = ofd.FileName;
        }
        private void btnTcpA52FrameFile_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog { Filter = "Tekstualni (*.txt)|*.txt|Binarni (*.bin)|*.bin" })
                if (ofd.ShowDialog() == DialogResult.OK) tbTcpA52Frame.Text = ofd.FileName;
        }
        private void btnTcpRcvA52Key_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog { Filter = "Tekstualni (*.txt)|*.txt|Binarni (*.bin)|*.bin" })
                if (ofd.ShowDialog() == DialogResult.OK) tbTcpRcvA52Key.Text = ofd.FileName;
        }
        private void btnTcpRcvA52Frame_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog { Filter = "Tekstualni (*.txt)|*.txt|Binarni (*.bin)|*.bin" })
                if (ofd.ShowDialog() == DialogResult.OK) tbTcpRcvA52Frame.Text = ofd.FileName;
        }

        private void btnTcpCancel_Click(object sender, EventArgs e)
        {
            _tcpCts?.Cancel();
            LogTcp("Slanje/primanje prekinuto korisnički.");
        }

        private void btnTcpVerifyMd5_Click(object sender, EventArgs e)
        {
            string expected = (tbTcpRcvMd5.Text ?? "").Trim();
            string actual = (tbTcpSendMd5.Text ?? "").Trim();

            MessageBox.Show(string.Equals(expected, actual, StringComparison.OrdinalIgnoreCase)
                ? "MD5 OK – fajl je ispravan." : "MD5 NE ODGOVARA!", "TCP MD5");
        }

        private void btnTcpSSKeyFile_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog { Filter = "Tekstualni (*.txt)|*.txt|Binarni (*.bin)|*.bin" })
                if (ofd.ShowDialog() == DialogResult.OK) tbTcpSSKey.Text = ofd.FileName;
        }

        private void btnTcpRcvSSKey_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog { Filter = "Tekstualni (*.txt)|*.txt|Binarni (*.bin)|*.bin" })
                if (ofd.ShowDialog() == DialogResult.OK) tbTcpRcvSSKey.Text = ofd.FileName;
        }

        #endregion


      
        private static string NormalizeAndValidateSSKey(string keyOrPath)
        {
            
            if (!string.IsNullOrWhiteSpace(keyOrPath) && File.Exists(keyOrPath))
            {
                var ext = Path.GetExtension(keyOrPath).ToLowerInvariant();
                if (ext == ".txt") keyOrPath = File.ReadAllText(keyOrPath);
                else if (ext == ".bin") keyOrPath = Encoding.UTF8.GetString(File.ReadAllBytes(keyOrPath));
            }

            var raw = (keyOrPath ?? "").Trim();

            var letters = raw.Where(ch => char.IsLetter(ch)).Select(char.ToLowerInvariant).ToArray();
            if (letters.Length != 26) throw new ArgumentException("SS ključ mora imati tačno 26 slova (A‑Z).");

            
            if (letters.Distinct().Count() != 26) throw new ArgumentException("SS ključ mora sadržati 26 različitih slova.");

            return new string(letters);
        }
    }
}
