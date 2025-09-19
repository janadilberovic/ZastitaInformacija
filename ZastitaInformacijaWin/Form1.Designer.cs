
namespace ZastitaInformacijaWin
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            SimpleSubstitution = new TabPage();
            Fajlovi = new GroupBox();
            groupBox3 = new GroupBox();
            btnSSDecryptFile = new Button();
            btnSSEncryptFile = new Button();
            radioBTN = new GroupBox();
            rbtnSSBIN = new RadioButton();
            rbtnSSTXT = new RadioButton();
            tbSSNazivIzlaznog = new TextBox();
            label6 = new Label();
            btnSSFolderIzlaznog = new Button();
            btnSSKljucFajl = new Button();
            btnSSUcitajUlazniFajl = new Button();
            tbSSFolderIzlaznog = new TextBox();
            label5 = new Label();
            tbSSKljucFajl = new TextBox();
            label4 = new Label();
            tbSSUlazniFajl = new TextBox();
            label3 = new Label();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            btnSSdecrypt = new Button();
            btnEncryptSS = new Button();
            tbSSKey = new TextBox();
            Kljuc = new Label();
            tbSSoutput = new TextBox();
            tbSSInput = new TextBox();
            label2 = new Label();
            label1 = new Label();
            A52 = new TabPage();
            groupBox6 = new GroupBox();
            groupBox14 = new GroupBox();
            btnA52Md5Copy = new Button();
            btnA52Md5Compare = new Button();
            tbA52Md5Expected = new TextBox();
            label21 = new Label();
            label19 = new Label();
            tbA52Md5Preview = new TextBox();
            cbA52UseMD5 = new CheckBox();
            groupBox11 = new GroupBox();
            txtA52NonceHex = new TextBox();
            label16 = new Label();
            chkA52CTR = new CheckBox();
            btnA52FrameFajl = new Button();
            tbA52FrameFajl = new TextBox();
            label15 = new Label();
            groupBox7 = new GroupBox();
            btnA52DecryptFile = new Button();
            btnA52EncryptFile = new Button();
            groupBox8 = new GroupBox();
            rbtnA52BIN = new RadioButton();
            rbtnA52TXT = new RadioButton();
            tbA52NazivIzlaznog = new TextBox();
            label10 = new Label();
            btnA52FolderIzlaznog = new Button();
            btnA52KljucFajl = new Button();
            btnA52UcitajUlazniFajl = new Button();
            tbA52FolderIzlaznog = new TextBox();
            label11 = new Label();
            tbA52KljucFajl = new TextBox();
            label12 = new Label();
            tbA52UlazniFajl = new TextBox();
            label13 = new Label();
            groupBox4 = new GroupBox();
            txtA52Frame = new TextBox();
            label14 = new Label();
            groupBox5 = new GroupBox();
            btnA52Decrypt = new Button();
            btnA52Encrypt = new Button();
            txtA52KeyHex = new TextBox();
            label7 = new Label();
            txtA52CipherBase64 = new TextBox();
            txtA52Plain = new TextBox();
            label8 = new Label();
            label9 = new Label();
            MD5 = new TabPage();
            groupBox9 = new GroupBox();
            groupBox10 = new GroupBox();
            btnMd5HashFile = new Button();
            rbtnTXT = new GroupBox();
            rbtnBIN = new RadioButton();
            rbtnmd5txt = new RadioButton();
            tbMd5FileOutputName = new TextBox();
            label17 = new Label();
            btnMd5BrowseFolder = new Button();
            btnMd5Browse = new Button();
            tbMd5FileOutput = new TextBox();
            label18 = new Label();
            tbMd5FileInput = new TextBox();
            label20 = new Label();
            groupBox12 = new GroupBox();
            groupBox13 = new GroupBox();
            cbMd5Upper = new CheckBox();
            btnMd5HashText = new Button();
            tbMd5TextHash = new TextBox();
            tbMd5Input = new TextBox();
            label22 = new Label();
            label23 = new Label();
            FSW = new TabPage();
            lbFsLog = new ListBox();
            tabFswAlgo = new TabControl();
            tpFsA52 = new TabPage();
            groupBox18 = new GroupBox();
            rbtnFsA52Decrypt = new RadioButton();
            rbtnFsA52Encrypt = new RadioButton();
            label31 = new Label();
            btnA52FrameFile = new Button();
            chkmd5mode = new CheckBox();
            groupBox17 = new GroupBox();
            rbtna52b = new RadioButton();
            rbtna52t = new RadioButton();
            label30 = new Label();
            txtA52Nonce = new TextBox();
            label29 = new Label();
            label28 = new Label();
            btnA52KljucFile = new Button();
            tbA52FrameFile = new TextBox();
            tbA52KljucFile = new TextBox();
            label27 = new Label();
            chkA52ctrmode = new CheckBox();
            tpFsSS = new TabPage();
            label35 = new Label();
            groupBox19 = new GroupBox();
            rbtnFS_SSDec = new RadioButton();
            rbtnFS_SSEnc = new RadioButton();
            label33 = new Label();
            groupBox20 = new GroupBox();
            rbtnFS_SSBIN = new RadioButton();
            rbtnFS_SSTXT = new RadioButton();
            label34 = new Label();
            tbFS_SSKey = new TextBox();
            label32 = new Label();
            tpFsMD5 = new TabPage();
            btnFsMd5Copy = new Button();
            tbFsMd5Preview = new TextBox();
            label37 = new Label();
            groupBox21 = new GroupBox();
            rbtnFS_MD5BIN = new RadioButton();
            label36 = new Label();
            rbtnFS_MD5TXT = new RadioButton();
            cbFS_SaveDotMd5 = new CheckBox();
            groupBox15 = new GroupBox();
            cbWatchSubdirs = new CheckBox();
            btnWatchStop = new Button();
            btnWatchStart = new Button();
            btnFsBrowseOut = new Button();
            btnFsBrowseIn = new Button();
            groupBox16 = new GroupBox();
            rbFsFilterAll = new RadioButton();
            rbFsFilterBIN = new RadioButton();
            rbFsFilterTXT = new RadioButton();
            tbWatchOut = new TextBox();
            tbWatchIn = new TextBox();
            label26 = new Label();
            label25 = new Label();
            label24 = new Label();
            TCP = new TabPage();
            groupBox23 = new GroupBox();
            lbTcpLog = new ListBox();
            label56 = new Label();
            btnTcpVerifyMd5 = new Button();
            btnTcpStopServer = new Button();
            btnTcpStartServer = new Button();
            btnTcpBrowseSaveDir = new Button();
            tbTcpRcvMd5 = new TextBox();
            label48 = new Label();
            tabTcpRcvAlgo = new TabControl();
            tpTcpRcvA52 = new TabPage();
            btnTcpRcvA52Frame = new Button();
            label49 = new Label();
            tbTcpRcvA52Key = new TextBox();
            tbTcpRcvNonce = new TextBox();
            label50 = new Label();
            tbTcpRcvA52Frame = new TextBox();
            label51 = new Label();
            btnTcpRcvA52Key = new Button();
            chkTcpRcvA52CTR = new CheckBox();
            tpTcpRcvSS = new TabPage();
            btnTcpRcvSSKey = new Button();
            label52 = new Label();
            tbTcpRcvSSKey = new TextBox();
            label53 = new Label();
            tbTcpSaveDir = new TextBox();
            tbTcpRcvPort = new TextBox();
            label54 = new Label();
            label55 = new Label();
            Send = new GroupBox();
            btnTcpBrowseSendFile = new Button();
            btnTcpCancel = new Button();
            btnTcpSend = new Button();
            tbTcpSendMd5 = new TextBox();
            label47 = new Label();
            tabTcpSendAlgo = new TabControl();
            tpTcpSendA52 = new TabPage();
            btnTcpA52FrameFile = new Button();
            label44 = new Label();
            tbTcpA52Key = new TextBox();
            tbTcpA52Nonce = new TextBox();
            label43 = new Label();
            tbTcpA52Frame = new TextBox();
            label41 = new Label();
            btnTcpA52KeyFile = new Button();
            chkTcpA52CTR = new CheckBox();
            tpTcpSendSS = new TabPage();
            btnTcpSSKeyFile = new Button();
            label45 = new Label();
            tbTcpSSKey = new TextBox();
            label46 = new Label();
            tbTcpSendFile = new TextBox();
            tbTcpPort = new TextBox();
            tbTcpHost = new TextBox();
            label42 = new Label();
            label40 = new Label();
            label39 = new Label();
            label38 = new Label();
            fbSSizlaznifajl = new FolderBrowserDialog();
            fbA52IzlazniFolder = new FolderBrowserDialog();
            ofdMd5 = new OpenFileDialog();
            tabControl1.SuspendLayout();
            SimpleSubstitution.SuspendLayout();
            Fajlovi.SuspendLayout();
            groupBox3.SuspendLayout();
            radioBTN.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            A52.SuspendLayout();
            groupBox6.SuspendLayout();
            groupBox14.SuspendLayout();
            groupBox11.SuspendLayout();
            groupBox7.SuspendLayout();
            groupBox8.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            MD5.SuspendLayout();
            groupBox9.SuspendLayout();
            groupBox10.SuspendLayout();
            rbtnTXT.SuspendLayout();
            groupBox12.SuspendLayout();
            groupBox13.SuspendLayout();
            FSW.SuspendLayout();
            tabFswAlgo.SuspendLayout();
            tpFsA52.SuspendLayout();
            groupBox18.SuspendLayout();
            groupBox17.SuspendLayout();
            tpFsSS.SuspendLayout();
            groupBox19.SuspendLayout();
            groupBox20.SuspendLayout();
            tpFsMD5.SuspendLayout();
            groupBox21.SuspendLayout();
            groupBox15.SuspendLayout();
            groupBox16.SuspendLayout();
            TCP.SuspendLayout();
            groupBox23.SuspendLayout();
            tabTcpRcvAlgo.SuspendLayout();
            tpTcpRcvA52.SuspendLayout();
            tpTcpRcvSS.SuspendLayout();
            Send.SuspendLayout();
            tabTcpSendAlgo.SuspendLayout();
            tpTcpSendA52.SuspendLayout();
            tpTcpSendSS.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(SimpleSubstitution);
            tabControl1.Controls.Add(A52);
            tabControl1.Controls.Add(MD5);
            tabControl1.Controls.Add(FSW);
            tabControl1.Controls.Add(TCP);
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1102, 649);
            tabControl1.TabIndex = 0;
            // 
            // SimpleSubstitution
            // 
            SimpleSubstitution.Controls.Add(Fajlovi);
            SimpleSubstitution.Controls.Add(groupBox1);
            SimpleSubstitution.Location = new Point(4, 29);
            SimpleSubstitution.Name = "SimpleSubstitution";
            SimpleSubstitution.Padding = new Padding(3);
            SimpleSubstitution.Size = new Size(1094, 616);
            SimpleSubstitution.TabIndex = 0;
            SimpleSubstitution.Text = "Simple substitution";
            SimpleSubstitution.UseVisualStyleBackColor = true;
            // 
            // Fajlovi
            // 
            Fajlovi.Controls.Add(groupBox3);
            Fajlovi.Controls.Add(radioBTN);
            Fajlovi.Controls.Add(tbSSNazivIzlaznog);
            Fajlovi.Controls.Add(label6);
            Fajlovi.Controls.Add(btnSSFolderIzlaznog);
            Fajlovi.Controls.Add(btnSSKljucFajl);
            Fajlovi.Controls.Add(btnSSUcitajUlazniFajl);
            Fajlovi.Controls.Add(tbSSFolderIzlaznog);
            Fajlovi.Controls.Add(label5);
            Fajlovi.Controls.Add(tbSSKljucFajl);
            Fajlovi.Controls.Add(label4);
            Fajlovi.Controls.Add(tbSSUlazniFajl);
            Fajlovi.Controls.Add(label3);
            Fajlovi.Location = new Point(16, 309);
            Fajlovi.Name = "Fajlovi";
            Fajlovi.Size = new Size(953, 315);
            Fajlovi.TabIndex = 1;
            Fajlovi.TabStop = false;
            Fajlovi.Text = "Fajlovi";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnSSDecryptFile);
            groupBox3.Controls.Add(btnSSEncryptFile);
            groupBox3.Location = new Point(608, 140);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(273, 141);
            groupBox3.TabIndex = 9;
            groupBox3.TabStop = false;
            // 
            // btnSSDecryptFile
            // 
            btnSSDecryptFile.Location = new Point(29, 94);
            btnSSDecryptFile.Name = "btnSSDecryptFile";
            btnSSDecryptFile.Size = new Size(205, 29);
            btnSSDecryptFile.TabIndex = 7;
            btnSSDecryptFile.Text = "Dekriptuj ulazni fajl";
            btnSSDecryptFile.UseVisualStyleBackColor = true;
            btnSSDecryptFile.Click += btnSSDecryptFile_Click;
            // 
            // btnSSEncryptFile
            // 
            btnSSEncryptFile.Location = new Point(29, 41);
            btnSSEncryptFile.Name = "btnSSEncryptFile";
            btnSSEncryptFile.Size = new Size(205, 29);
            btnSSEncryptFile.TabIndex = 6;
            btnSSEncryptFile.Text = "Enkriptuj ulazni fajl";
            btnSSEncryptFile.UseVisualStyleBackColor = true;
            btnSSEncryptFile.Click += btnSSEncryptFile_Click;
            // 
            // radioBTN
            // 
            radioBTN.Controls.Add(rbtnSSBIN);
            radioBTN.Controls.Add(rbtnSSTXT);
            radioBTN.Location = new Point(609, 97);
            radioBTN.Name = "radioBTN";
            radioBTN.Size = new Size(255, 41);
            radioBTN.TabIndex = 18;
            radioBTN.TabStop = false;
            radioBTN.Text = "Format fajla";
            // 
            // rbtnSSBIN
            // 
            rbtnSSBIN.AutoSize = true;
            rbtnSSBIN.Location = new Point(184, 11);
            rbtnSSBIN.Name = "rbtnSSBIN";
            rbtnSSBIN.Size = new Size(54, 24);
            rbtnSSBIN.TabIndex = 1;
            rbtnSSBIN.TabStop = true;
            rbtnSSBIN.Text = ".bin";
            rbtnSSBIN.UseVisualStyleBackColor = true;
            // 
            // rbtnSSTXT
            // 
            rbtnSSTXT.AutoSize = true;
            rbtnSSTXT.Location = new Point(103, 11);
            rbtnSSTXT.Name = "rbtnSSTXT";
            rbtnSSTXT.Size = new Size(50, 24);
            rbtnSSTXT.TabIndex = 0;
            rbtnSSTXT.TabStop = true;
            rbtnSSTXT.Text = ".txt";
            rbtnSSTXT.UseVisualStyleBackColor = true;
            // 
            // tbSSNazivIzlaznog
            // 
            tbSSNazivIzlaznog.Location = new Point(609, 64);
            tbSSNazivIzlaznog.MaxLength = 26;
            tbSSNazivIzlaznog.Name = "tbSSNazivIzlaznog";
            tbSSNazivIzlaznog.Size = new Size(255, 27);
            tbSSNazivIzlaznog.TabIndex = 16;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(609, 32);
            label6.Name = "label6";
            label6.Size = new Size(139, 20);
            label6.TabIndex = 17;
            label6.Text = "Naziv izlaznog fajla";
            // 
            // btnSSFolderIzlaznog
            // 
            btnSSFolderIzlaznog.Location = new Point(408, 234);
            btnSSFolderIzlaznog.Name = "btnSSFolderIzlaznog";
            btnSSFolderIzlaznog.Size = new Size(141, 29);
            btnSSFolderIzlaznog.TabIndex = 15;
            btnSSFolderIzlaznog.Text = "Ucitaj folder ";
            btnSSFolderIzlaznog.UseVisualStyleBackColor = true;
            btnSSFolderIzlaznog.Click += btnSSFolderIzlaznog_Click;
            // 
            // btnSSKljucFajl
            // 
            btnSSKljucFajl.Location = new Point(408, 150);
            btnSSKljucFajl.Name = "btnSSKljucFajl";
            btnSSKljucFajl.Size = new Size(141, 29);
            btnSSKljucFajl.TabIndex = 14;
            btnSSKljucFajl.Text = "Ucitaj kljuc iz fajla";
            btnSSKljucFajl.UseVisualStyleBackColor = true;
            btnSSKljucFajl.Click += btnSSKljucFajl_Click;
            // 
            // btnSSUcitajUlazniFajl
            // 
            btnSSUcitajUlazniFajl.Location = new Point(408, 66);
            btnSSUcitajUlazniFajl.Name = "btnSSUcitajUlazniFajl";
            btnSSUcitajUlazniFajl.Size = new Size(141, 29);
            btnSSUcitajUlazniFajl.TabIndex = 13;
            btnSSUcitajUlazniFajl.Text = "Ucitaj ulazni fajl";
            btnSSUcitajUlazniFajl.UseVisualStyleBackColor = true;
            btnSSUcitajUlazniFajl.Click += btnSSUcitajUlazniFajl_Click;
            // 
            // tbSSFolderIzlaznog
            // 
            tbSSFolderIzlaznog.Location = new Point(13, 236);
            tbSSFolderIzlaznog.MaxLength = 26;
            tbSSFolderIzlaznog.Name = "tbSSFolderIzlaznog";
            tbSSFolderIzlaznog.Size = new Size(389, 27);
            tbSSFolderIzlaznog.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 202);
            label5.Name = "label5";
            label5.Size = new Size(144, 20);
            label5.TabIndex = 12;
            label5.Text = "Folder izlaznog fajla";
            // 
            // tbSSKljucFajl
            // 
            tbSSKljucFajl.Location = new Point(13, 152);
            tbSSKljucFajl.MaxLength = 26;
            tbSSKljucFajl.Name = "tbSSKljucFajl";
            tbSSKljucFajl.Size = new Size(389, 27);
            tbSSKljucFajl.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 118);
            label4.Name = "label4";
            label4.Size = new Size(89, 20);
            label4.TabIndex = 10;
            label4.Text = "Kljuc iz fajla";
            // 
            // tbSSUlazniFajl
            // 
            tbSSUlazniFajl.Location = new Point(13, 66);
            tbSSUlazniFajl.MaxLength = 26;
            tbSSUlazniFajl.Name = "tbSSUlazniFajl";
            tbSSUlazniFajl.Size = new Size(389, 27);
            tbSSUlazniFajl.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 32);
            label3.Name = "label3";
            label3.Size = new Size(75, 20);
            label3.TabIndex = 8;
            label3.Text = "Ulazni fajl";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(tbSSKey);
            groupBox1.Controls.Add(Kljuc);
            groupBox1.Controls.Add(tbSSoutput);
            groupBox1.Controls.Add(tbSSInput);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(16, 18);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(953, 244);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Text";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnSSdecrypt);
            groupBox2.Controls.Add(btnEncryptSS);
            groupBox2.Location = new Point(647, 101);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(273, 141);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            // 
            // btnSSdecrypt
            // 
            btnSSdecrypt.Location = new Point(29, 94);
            btnSSdecrypt.Name = "btnSSdecrypt";
            btnSSdecrypt.Size = new Size(205, 29);
            btnSSdecrypt.TabIndex = 7;
            btnSSdecrypt.Text = "Dekriptuj ulaz";
            btnSSdecrypt.UseVisualStyleBackColor = true;
            btnSSdecrypt.Click += btnSSdecrypt_Click;
            // 
            // btnEncryptSS
            // 
            btnEncryptSS.Location = new Point(29, 41);
            btnEncryptSS.Name = "btnEncryptSS";
            btnEncryptSS.Size = new Size(205, 29);
            btnEncryptSS.TabIndex = 6;
            btnEncryptSS.Text = "Enkriptuj ulaz";
            btnEncryptSS.UseVisualStyleBackColor = true;
            btnEncryptSS.Click += btnEncryptSS_Click;
            // 
            // tbSSKey
            // 
            tbSSKey.Location = new Point(676, 60);
            tbSSKey.MaxLength = 26;
            tbSSKey.Name = "tbSSKey";
            tbSSKey.Size = new Size(205, 27);
            tbSSKey.TabIndex = 5;
            // 
            // Kljuc
            // 
            Kljuc.AutoSize = true;
            Kljuc.Location = new Point(676, 28);
            Kljuc.Name = "Kljuc";
            Kljuc.Size = new Size(188, 20);
            Kljuc.TabIndex = 4;
            Kljuc.Text = "Kljuc (mora biti duzine 26!)";
            // 
            // tbSSoutput
            // 
            tbSSoutput.Location = new Point(347, 60);
            tbSSoutput.Multiline = true;
            tbSSoutput.Name = "tbSSoutput";
            tbSSoutput.Size = new Size(284, 164);
            tbSSoutput.TabIndex = 3;
            // 
            // tbSSInput
            // 
            tbSSInput.Location = new Point(13, 60);
            tbSSInput.Multiline = true;
            tbSSInput.Name = "tbSSInput";
            tbSSInput.Size = new Size(284, 164);
            tbSSInput.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(347, 28);
            label2.Name = "label2";
            label2.Size = new Size(86, 20);
            label2.TabIndex = 1;
            label2.Text = "Izlazni tekst";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 28);
            label1.Name = "label1";
            label1.Size = new Size(85, 20);
            label1.TabIndex = 0;
            label1.Text = "Ulazni tekst";
            // 
            // A52
            // 
            A52.Controls.Add(groupBox6);
            A52.Controls.Add(groupBox4);
            A52.Controls.Add(label9);
            A52.Location = new Point(4, 29);
            A52.Name = "A52";
            A52.Padding = new Padding(3);
            A52.Size = new Size(1094, 616);
            A52.TabIndex = 1;
            A52.Text = "A5/2";
            A52.UseVisualStyleBackColor = true;
            A52.Click += A52_Click;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(groupBox14);
            groupBox6.Controls.Add(groupBox11);
            groupBox6.Controls.Add(btnA52FrameFajl);
            groupBox6.Controls.Add(tbA52FrameFajl);
            groupBox6.Controls.Add(label15);
            groupBox6.Controls.Add(groupBox7);
            groupBox6.Controls.Add(groupBox8);
            groupBox6.Controls.Add(tbA52NazivIzlaznog);
            groupBox6.Controls.Add(label10);
            groupBox6.Controls.Add(btnA52FolderIzlaznog);
            groupBox6.Controls.Add(btnA52KljucFajl);
            groupBox6.Controls.Add(btnA52UcitajUlazniFajl);
            groupBox6.Controls.Add(tbA52FolderIzlaznog);
            groupBox6.Controls.Add(label11);
            groupBox6.Controls.Add(tbA52KljucFajl);
            groupBox6.Controls.Add(label12);
            groupBox6.Controls.Add(tbA52UlazniFajl);
            groupBox6.Controls.Add(label13);
            groupBox6.Location = new Point(8, 6);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(1096, 645);
            groupBox6.TabIndex = 2;
            groupBox6.TabStop = false;
            groupBox6.Text = "Fajlovi";
            // 
            // groupBox14
            // 
            groupBox14.Controls.Add(btnA52Md5Copy);
            groupBox14.Controls.Add(btnA52Md5Compare);
            groupBox14.Controls.Add(tbA52Md5Expected);
            groupBox14.Controls.Add(label21);
            groupBox14.Controls.Add(label19);
            groupBox14.Controls.Add(tbA52Md5Preview);
            groupBox14.Controls.Add(cbA52UseMD5);
            groupBox14.Location = new Point(668, 202);
            groupBox14.Name = "groupBox14";
            groupBox14.Size = new Size(372, 338);
            groupBox14.TabIndex = 26;
            groupBox14.TabStop = false;
            groupBox14.Text = "Hes Algoritam";
            // 
            // btnA52Md5Copy
            // 
            btnA52Md5Copy.Location = new Point(115, 169);
            btnA52Md5Copy.Name = "btnA52Md5Copy";
            btnA52Md5Copy.Size = new Size(141, 29);
            btnA52Md5Copy.TabIndex = 31;
            btnA52Md5Copy.Text = "Kopiraj";
            btnA52Md5Copy.UseVisualStyleBackColor = true;
            btnA52Md5Copy.Click += btnA52Md5Copy_Click;
            // 
            // btnA52Md5Compare
            // 
            btnA52Md5Compare.Location = new Point(115, 303);
            btnA52Md5Compare.Name = "btnA52Md5Compare";
            btnA52Md5Compare.Size = new Size(141, 29);
            btnA52Md5Compare.TabIndex = 27;
            btnA52Md5Compare.Text = "Uporedi";
            btnA52Md5Compare.UseVisualStyleBackColor = true;
            btnA52Md5Compare.Click += btnA52Md5Compare_Click;
            // 
            // tbA52Md5Expected
            // 
            tbA52Md5Expected.Location = new Point(16, 231);
            tbA52Md5Expected.Multiline = true;
            tbA52Md5Expected.Name = "tbA52Md5Expected";
            tbA52Md5Expected.Size = new Size(310, 66);
            tbA52Md5Expected.TabIndex = 30;
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(16, 207);
            label21.Name = "label21";
            label21.Size = new Size(116, 20);
            label21.TabIndex = 29;
            label21.Text = " Očekivani MD5:";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(16, 74);
            label19.Name = "label19";
            label19.Size = new Size(95, 20);
            label19.TabIndex = 24;
            label19.Text = "MD5 rezultat";
            // 
            // tbA52Md5Preview
            // 
            tbA52Md5Preview.Location = new Point(16, 97);
            tbA52Md5Preview.Multiline = true;
            tbA52Md5Preview.Name = "tbA52Md5Preview";
            tbA52Md5Preview.ReadOnly = true;
            tbA52Md5Preview.Size = new Size(310, 66);
            tbA52Md5Preview.TabIndex = 28;
            // 
            // cbA52UseMD5
            // 
            cbA52UseMD5.AutoSize = true;
            cbA52UseMD5.Location = new Point(16, 38);
            cbA52UseMD5.Name = "cbA52UseMD5";
            cbA52UseMD5.Size = new Size(135, 24);
            cbA52UseMD5.TabIndex = 24;
            cbA52UseMD5.Text = "Koristi MD5 hes";
            cbA52UseMD5.UseVisualStyleBackColor = true;
            // 
            // groupBox11
            // 
            groupBox11.Controls.Add(txtA52NonceHex);
            groupBox11.Controls.Add(label16);
            groupBox11.Controls.Add(chkA52CTR);
            groupBox11.Location = new Point(668, 34);
            groupBox11.Name = "groupBox11";
            groupBox11.Size = new Size(372, 145);
            groupBox11.TabIndex = 25;
            groupBox11.TabStop = false;
            groupBox11.Text = "MOD ZA A5/2";
            // 
            // txtA52NonceHex
            // 
            txtA52NonceHex.Location = new Point(16, 99);
            txtA52NonceHex.MaxLength = 26;
            txtA52NonceHex.Name = "txtA52NonceHex";
            txtA52NonceHex.Size = new Size(255, 27);
            txtA52NonceHex.TabIndex = 23;
            txtA52NonceHex.TextChanged += txtA52NonceHex_TextChanged;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(16, 76);
            label16.Name = "label16";
            label16.Size = new Size(56, 20);
            label16.TabIndex = 22;
            label16.Text = "Nonce ";
            // 
            // chkA52CTR
            // 
            chkA52CTR.AutoSize = true;
            chkA52CTR.Location = new Point(16, 49);
            chkA52CTR.Name = "chkA52CTR";
            chkA52CTR.Size = new Size(150, 24);
            chkA52CTR.TabIndex = 3;
            chkA52CTR.Text = "Koristi CTR MODE";
            chkA52CTR.UseVisualStyleBackColor = true;
            // 
            // btnA52FrameFajl
            // 
            btnA52FrameFajl.Location = new Point(408, 320);
            btnA52FrameFajl.Name = "btnA52FrameFajl";
            btnA52FrameFajl.Size = new Size(141, 29);
            btnA52FrameFajl.TabIndex = 21;
            btnA52FrameFajl.Text = "Ucitaj frame broj iz fajla ";
            btnA52FrameFajl.UseVisualStyleBackColor = true;
            btnA52FrameFajl.Click += btnA52FrameFajl_Click;
            // 
            // tbA52FrameFajl
            // 
            tbA52FrameFajl.Location = new Point(13, 322);
            tbA52FrameFajl.MaxLength = 26;
            tbA52FrameFajl.Name = "tbA52FrameFajl";
            tbA52FrameFajl.Size = new Size(389, 27);
            tbA52FrameFajl.TabIndex = 19;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(6, 288);
            label15.Name = "label15";
            label15.Size = new Size(158, 20);
            label15.TabIndex = 20;
            label15.Text = "Frame broj iz fajla 22b";
            label15.Click += label15_Click;
            // 
            // groupBox7
            // 
            groupBox7.Controls.Add(btnA52DecryptFile);
            groupBox7.Controls.Add(btnA52EncryptFile);
            groupBox7.Location = new Point(6, 446);
            groupBox7.Name = "groupBox7";
            groupBox7.Size = new Size(610, 160);
            groupBox7.TabIndex = 9;
            groupBox7.TabStop = false;
            // 
            // btnA52DecryptFile
            // 
            btnA52DecryptFile.Location = new Point(99, 97);
            btnA52DecryptFile.Name = "btnA52DecryptFile";
            btnA52DecryptFile.Size = new Size(431, 41);
            btnA52DecryptFile.TabIndex = 7;
            btnA52DecryptFile.Text = "Dekriptuj ulazni fajl";
            btnA52DecryptFile.UseVisualStyleBackColor = true;
            btnA52DecryptFile.Click += btnA52DecryptFile_Click;
            // 
            // btnA52EncryptFile
            // 
            btnA52EncryptFile.Location = new Point(99, 35);
            btnA52EncryptFile.Name = "btnA52EncryptFile";
            btnA52EncryptFile.Size = new Size(431, 39);
            btnA52EncryptFile.TabIndex = 6;
            btnA52EncryptFile.Text = "Enkriptuj ulazni fajl";
            btnA52EncryptFile.UseVisualStyleBackColor = true;
            btnA52EncryptFile.Click += btnA52EncryptFile_Click;
            // 
            // groupBox8
            // 
            groupBox8.Controls.Add(rbtnA52BIN);
            groupBox8.Controls.Add(rbtnA52TXT);
            groupBox8.Location = new Point(294, 376);
            groupBox8.Name = "groupBox8";
            groupBox8.Size = new Size(255, 41);
            groupBox8.TabIndex = 18;
            groupBox8.TabStop = false;
            groupBox8.Text = "Format fajla";
            // 
            // rbtnA52BIN
            // 
            rbtnA52BIN.AutoSize = true;
            rbtnA52BIN.Location = new Point(184, 11);
            rbtnA52BIN.Name = "rbtnA52BIN";
            rbtnA52BIN.Size = new Size(54, 24);
            rbtnA52BIN.TabIndex = 1;
            rbtnA52BIN.TabStop = true;
            rbtnA52BIN.Text = ".bin";
            rbtnA52BIN.UseVisualStyleBackColor = true;
            // 
            // rbtnA52TXT
            // 
            rbtnA52TXT.AutoSize = true;
            rbtnA52TXT.Location = new Point(103, 11);
            rbtnA52TXT.Name = "rbtnA52TXT";
            rbtnA52TXT.Size = new Size(50, 24);
            rbtnA52TXT.TabIndex = 0;
            rbtnA52TXT.TabStop = true;
            rbtnA52TXT.Text = ".txt";
            rbtnA52TXT.UseVisualStyleBackColor = true;
            // 
            // tbA52NazivIzlaznog
            // 
            tbA52NazivIzlaznog.Location = new Point(13, 390);
            tbA52NazivIzlaznog.MaxLength = 26;
            tbA52NazivIzlaznog.Name = "tbA52NazivIzlaznog";
            tbA52NazivIzlaznog.Size = new Size(255, 27);
            tbA52NazivIzlaznog.TabIndex = 16;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(13, 367);
            label10.Name = "label10";
            label10.Size = new Size(139, 20);
            label10.TabIndex = 17;
            label10.Text = "Naziv izlaznog fajla";
            // 
            // btnA52FolderIzlaznog
            // 
            btnA52FolderIzlaznog.Location = new Point(408, 234);
            btnA52FolderIzlaznog.Name = "btnA52FolderIzlaznog";
            btnA52FolderIzlaznog.Size = new Size(141, 29);
            btnA52FolderIzlaznog.TabIndex = 15;
            btnA52FolderIzlaznog.Text = "Ucitaj folder ";
            btnA52FolderIzlaznog.UseVisualStyleBackColor = true;
            btnA52FolderIzlaznog.Click += btnA52FolderIzlaznog_Click;
            // 
            // btnA52KljucFajl
            // 
            btnA52KljucFajl.Location = new Point(408, 150);
            btnA52KljucFajl.Name = "btnA52KljucFajl";
            btnA52KljucFajl.Size = new Size(141, 29);
            btnA52KljucFajl.TabIndex = 14;
            btnA52KljucFajl.Text = "Ucitaj kljuc iz fajla";
            btnA52KljucFajl.UseVisualStyleBackColor = true;
            btnA52KljucFajl.Click += btnA52KljucFajl_Click;
            // 
            // btnA52UcitajUlazniFajl
            // 
            btnA52UcitajUlazniFajl.Location = new Point(408, 66);
            btnA52UcitajUlazniFajl.Name = "btnA52UcitajUlazniFajl";
            btnA52UcitajUlazniFajl.Size = new Size(141, 29);
            btnA52UcitajUlazniFajl.TabIndex = 13;
            btnA52UcitajUlazniFajl.Text = "Ucitaj ulazni fajl";
            btnA52UcitajUlazniFajl.UseVisualStyleBackColor = true;
            btnA52UcitajUlazniFajl.Click += btnA52UcitajUlazniFajl_Click;
            // 
            // tbA52FolderIzlaznog
            // 
            tbA52FolderIzlaznog.Location = new Point(13, 236);
            tbA52FolderIzlaznog.MaxLength = 26;
            tbA52FolderIzlaznog.Name = "tbA52FolderIzlaznog";
            tbA52FolderIzlaznog.Size = new Size(389, 27);
            tbA52FolderIzlaznog.TabIndex = 11;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(6, 202);
            label11.Name = "label11";
            label11.Size = new Size(144, 20);
            label11.TabIndex = 12;
            label11.Text = "Folder izlaznog fajla";
            // 
            // tbA52KljucFajl
            // 
            tbA52KljucFajl.Location = new Point(13, 152);
            tbA52KljucFajl.MaxLength = 26;
            tbA52KljucFajl.Name = "tbA52KljucFajl";
            tbA52KljucFajl.Size = new Size(389, 27);
            tbA52KljucFajl.TabIndex = 9;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(6, 118);
            label12.Name = "label12";
            label12.Size = new Size(296, 20);
            label12.TabIndex = 10;
            label12.Text = "Kljuc iz fajla (mora biti duzine 16hex cifara)";
            // 
            // tbA52UlazniFajl
            // 
            tbA52UlazniFajl.Location = new Point(13, 66);
            tbA52UlazniFajl.MaxLength = 26;
            tbA52UlazniFajl.Name = "tbA52UlazniFajl";
            tbA52UlazniFajl.Size = new Size(389, 27);
            tbA52UlazniFajl.TabIndex = 8;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(6, 32);
            label13.Name = "label13";
            label13.Size = new Size(75, 20);
            label13.TabIndex = 8;
            label13.Text = "Ulazni fajl";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(txtA52Frame);
            groupBox4.Controls.Add(label14);
            groupBox4.Controls.Add(groupBox5);
            groupBox4.Controls.Add(txtA52KeyHex);
            groupBox4.Controls.Add(label7);
            groupBox4.Controls.Add(txtA52CipherBase64);
            groupBox4.Controls.Add(txtA52Plain);
            groupBox4.Controls.Add(label8);
            groupBox4.Location = new Point(14, 657);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(1074, 253);
            groupBox4.TabIndex = 1;
            groupBox4.TabStop = false;
            groupBox4.Text = "Text";
            // 
            // txtA52Frame
            // 
            txtA52Frame.Location = new Point(705, 100);
            txtA52Frame.MaxLength = 26;
            txtA52Frame.Name = "txtA52Frame";
            txtA52Frame.Size = new Size(205, 27);
            txtA52Frame.TabIndex = 10;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(663, 77);
            label14.Name = "label14";
            label14.Size = new Size(110, 20);
            label14.TabIndex = 9;
            label14.Text = "22b Frame broj";
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(btnA52Decrypt);
            groupBox5.Controls.Add(btnA52Encrypt);
            groupBox5.Location = new Point(676, 114);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(271, 129);
            groupBox5.TabIndex = 8;
            groupBox5.TabStop = false;
            // 
            // btnA52Decrypt
            // 
            btnA52Decrypt.Location = new Point(29, 94);
            btnA52Decrypt.Name = "btnA52Decrypt";
            btnA52Decrypt.Size = new Size(205, 29);
            btnA52Decrypt.TabIndex = 7;
            btnA52Decrypt.Text = "Dekriptuj ulaz";
            btnA52Decrypt.UseVisualStyleBackColor = true;
            btnA52Decrypt.Click += btnA52Decrypt_Click;
            // 
            // btnA52Encrypt
            // 
            btnA52Encrypt.Location = new Point(29, 41);
            btnA52Encrypt.Name = "btnA52Encrypt";
            btnA52Encrypt.Size = new Size(205, 29);
            btnA52Encrypt.TabIndex = 6;
            btnA52Encrypt.Text = "Enkriptuj ulaz";
            btnA52Encrypt.UseVisualStyleBackColor = true;
            btnA52Encrypt.Click += btnA52Encrypt_Click;
            // 
            // txtA52KeyHex
            // 
            txtA52KeyHex.Location = new Point(698, 51);
            txtA52KeyHex.MaxLength = 26;
            txtA52KeyHex.Name = "txtA52KeyHex";
            txtA52KeyHex.Size = new Size(205, 27);
            txtA52KeyHex.TabIndex = 5;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(676, 28);
            label7.Name = "label7";
            label7.Size = new Size(252, 20);
            label7.TabIndex = 4;
            label7.Text = "Kljuc (mora biti duzine 16hex cifara!)";
            // 
            // txtA52CipherBase64
            // 
            txtA52CipherBase64.Location = new Point(347, 60);
            txtA52CipherBase64.Multiline = true;
            txtA52CipherBase64.Name = "txtA52CipherBase64";
            txtA52CipherBase64.Size = new Size(284, 164);
            txtA52CipherBase64.TabIndex = 3;
            // 
            // txtA52Plain
            // 
            txtA52Plain.Location = new Point(13, 60);
            txtA52Plain.Multiline = true;
            txtA52Plain.Name = "txtA52Plain";
            txtA52Plain.Size = new Size(284, 164);
            txtA52Plain.TabIndex = 2;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(347, 28);
            label8.Name = "label8";
            label8.Size = new Size(86, 20);
            label8.TabIndex = 1;
            label8.Text = "Izlazni tekst";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(104, 708);
            label9.Name = "label9";
            label9.Size = new Size(85, 20);
            label9.TabIndex = 0;
            label9.Text = "Ulazni tekst";
            // 
            // MD5
            // 
            MD5.Controls.Add(groupBox9);
            MD5.Controls.Add(groupBox12);
            MD5.Location = new Point(4, 29);
            MD5.Name = "MD5";
            MD5.Size = new Size(1094, 616);
            MD5.TabIndex = 2;
            MD5.Text = "MD5";
            MD5.UseVisualStyleBackColor = true;
            // 
            // groupBox9
            // 
            groupBox9.Controls.Add(groupBox10);
            groupBox9.Controls.Add(rbtnTXT);
            groupBox9.Controls.Add(tbMd5FileOutputName);
            groupBox9.Controls.Add(label17);
            groupBox9.Controls.Add(btnMd5BrowseFolder);
            groupBox9.Controls.Add(btnMd5Browse);
            groupBox9.Controls.Add(tbMd5FileOutput);
            groupBox9.Controls.Add(label18);
            groupBox9.Controls.Add(tbMd5FileInput);
            groupBox9.Controls.Add(label20);
            groupBox9.Location = new Point(8, 304);
            groupBox9.Name = "groupBox9";
            groupBox9.Size = new Size(953, 315);
            groupBox9.TabIndex = 3;
            groupBox9.TabStop = false;
            groupBox9.Text = "Fajlovi";
            // 
            // groupBox10
            // 
            groupBox10.Controls.Add(btnMd5HashFile);
            groupBox10.Location = new Point(608, 140);
            groupBox10.Name = "groupBox10";
            groupBox10.Size = new Size(273, 102);
            groupBox10.TabIndex = 9;
            groupBox10.TabStop = false;
            // 
            // btnMd5HashFile
            // 
            btnMd5HashFile.Location = new Point(29, 41);
            btnMd5HashFile.Name = "btnMd5HashFile";
            btnMd5HashFile.Size = new Size(205, 29);
            btnMd5HashFile.TabIndex = 6;
            btnMd5HashFile.Text = "Hesiraj";
            btnMd5HashFile.UseVisualStyleBackColor = true;
            btnMd5HashFile.Click += btnMd5HashFile_Click;
            // 
            // rbtnTXT
            // 
            rbtnTXT.Controls.Add(rbtnBIN);
            rbtnTXT.Controls.Add(rbtnmd5txt);
            rbtnTXT.Location = new Point(609, 97);
            rbtnTXT.Name = "rbtnTXT";
            rbtnTXT.Size = new Size(255, 41);
            rbtnTXT.TabIndex = 18;
            rbtnTXT.TabStop = false;
            rbtnTXT.Text = "Format fajla";
            // 
            // rbtnBIN
            // 
            rbtnBIN.AutoSize = true;
            rbtnBIN.Location = new Point(184, 11);
            rbtnBIN.Name = "rbtnBIN";
            rbtnBIN.Size = new Size(54, 24);
            rbtnBIN.TabIndex = 1;
            rbtnBIN.TabStop = true;
            rbtnBIN.Text = ".bin";
            rbtnBIN.UseVisualStyleBackColor = true;
            // 
            // rbtnmd5txt
            // 
            rbtnmd5txt.AutoSize = true;
            rbtnmd5txt.Location = new Point(103, 11);
            rbtnmd5txt.Name = "rbtnmd5txt";
            rbtnmd5txt.Size = new Size(50, 24);
            rbtnmd5txt.TabIndex = 0;
            rbtnmd5txt.TabStop = true;
            rbtnmd5txt.Text = ".txt";
            rbtnmd5txt.UseVisualStyleBackColor = true;
            // 
            // tbMd5FileOutputName
            // 
            tbMd5FileOutputName.Location = new Point(609, 64);
            tbMd5FileOutputName.MaxLength = 26;
            tbMd5FileOutputName.Name = "tbMd5FileOutputName";
            tbMd5FileOutputName.Size = new Size(255, 27);
            tbMd5FileOutputName.TabIndex = 16;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(609, 32);
            label17.Name = "label17";
            label17.Size = new Size(139, 20);
            label17.TabIndex = 17;
            label17.Text = "Naziv izlaznog fajla";
            // 
            // btnMd5BrowseFolder
            // 
            btnMd5BrowseFolder.Location = new Point(408, 150);
            btnMd5BrowseFolder.Name = "btnMd5BrowseFolder";
            btnMd5BrowseFolder.Size = new Size(141, 29);
            btnMd5BrowseFolder.TabIndex = 15;
            btnMd5BrowseFolder.Text = "Ucitaj folder ";
            btnMd5BrowseFolder.UseVisualStyleBackColor = true;
            btnMd5BrowseFolder.Click += btnMd5BrowseFolder_Click;
            // 
            // btnMd5Browse
            // 
            btnMd5Browse.Location = new Point(408, 66);
            btnMd5Browse.Name = "btnMd5Browse";
            btnMd5Browse.Size = new Size(141, 29);
            btnMd5Browse.TabIndex = 13;
            btnMd5Browse.Text = "Ucitaj ulazni fajl";
            btnMd5Browse.UseVisualStyleBackColor = true;
            btnMd5Browse.Click += btnMd5Browse_Click;
            // 
            // tbMd5FileOutput
            // 
            tbMd5FileOutput.Location = new Point(13, 152);
            tbMd5FileOutput.MaxLength = 26;
            tbMd5FileOutput.Name = "tbMd5FileOutput";
            tbMd5FileOutput.Size = new Size(389, 27);
            tbMd5FileOutput.TabIndex = 11;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(6, 118);
            label18.Name = "label18";
            label18.Size = new Size(144, 20);
            label18.TabIndex = 12;
            label18.Text = "Folder izlaznog fajla";
            // 
            // tbMd5FileInput
            // 
            tbMd5FileInput.Location = new Point(13, 66);
            tbMd5FileInput.MaxLength = 26;
            tbMd5FileInput.Name = "tbMd5FileInput";
            tbMd5FileInput.Size = new Size(389, 27);
            tbMd5FileInput.TabIndex = 8;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(6, 32);
            label20.Name = "label20";
            label20.Size = new Size(75, 20);
            label20.TabIndex = 8;
            label20.Text = "Ulazni fajl";
            // 
            // groupBox12
            // 
            groupBox12.Controls.Add(groupBox13);
            groupBox12.Controls.Add(tbMd5TextHash);
            groupBox12.Controls.Add(tbMd5Input);
            groupBox12.Controls.Add(label22);
            groupBox12.Controls.Add(label23);
            groupBox12.Location = new Point(8, 13);
            groupBox12.Name = "groupBox12";
            groupBox12.Size = new Size(953, 244);
            groupBox12.TabIndex = 2;
            groupBox12.TabStop = false;
            groupBox12.Text = "Text";
            // 
            // groupBox13
            // 
            groupBox13.Controls.Add(cbMd5Upper);
            groupBox13.Controls.Add(btnMd5HashText);
            groupBox13.Location = new Point(648, 60);
            groupBox13.Name = "groupBox13";
            groupBox13.Size = new Size(273, 141);
            groupBox13.TabIndex = 8;
            groupBox13.TabStop = false;
            // 
            // cbMd5Upper
            // 
            cbMd5Upper.AutoSize = true;
            cbMd5Upper.Location = new Point(64, 26);
            cbMd5Upper.Name = "cbMd5Upper";
            cbMd5Upper.Size = new Size(139, 24);
            cbMd5Upper.TabIndex = 19;
            cbMd5Upper.Text = "HEX velika slova";
            cbMd5Upper.UseVisualStyleBackColor = true;
            // 
            // btnMd5HashText
            // 
            btnMd5HashText.Location = new Point(28, 62);
            btnMd5HashText.Name = "btnMd5HashText";
            btnMd5HashText.Size = new Size(205, 29);
            btnMd5HashText.TabIndex = 6;
            btnMd5HashText.Text = "Hesiraj";
            btnMd5HashText.UseVisualStyleBackColor = true;
            btnMd5HashText.Click += btnMd5HashText_Click;
            // 
            // tbMd5TextHash
            // 
            tbMd5TextHash.Location = new Point(347, 60);
            tbMd5TextHash.Multiline = true;
            tbMd5TextHash.Name = "tbMd5TextHash";
            tbMd5TextHash.Size = new Size(284, 164);
            tbMd5TextHash.TabIndex = 3;
            // 
            // tbMd5Input
            // 
            tbMd5Input.Location = new Point(13, 60);
            tbMd5Input.Multiline = true;
            tbMd5Input.Name = "tbMd5Input";
            tbMd5Input.Size = new Size(284, 164);
            tbMd5Input.TabIndex = 2;
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new Point(347, 28);
            label22.Name = "label22";
            label22.Size = new Size(86, 20);
            label22.TabIndex = 1;
            label22.Text = "Izlazni tekst";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new Point(13, 28);
            label23.Name = "label23";
            label23.Size = new Size(85, 20);
            label23.TabIndex = 0;
            label23.Text = "Ulazni tekst";
            // 
            // FSW
            // 
            FSW.Controls.Add(lbFsLog);
            FSW.Controls.Add(tabFswAlgo);
            FSW.Controls.Add(groupBox15);
            FSW.Location = new Point(4, 29);
            FSW.Name = "FSW";
            FSW.Size = new Size(1094, 616);
            FSW.TabIndex = 3;
            FSW.Text = "FSW";
            FSW.UseVisualStyleBackColor = true;
            // 
            // lbFsLog
            // 
            lbFsLog.FormattingEnabled = true;
            lbFsLog.Location = new Point(27, 445);
            lbFsLog.Name = "lbFsLog";
            lbFsLog.Size = new Size(1035, 104);
            lbFsLog.TabIndex = 2;
            // 
            // tabFswAlgo
            // 
            tabFswAlgo.Controls.Add(tpFsA52);
            tabFswAlgo.Controls.Add(tpFsSS);
            tabFswAlgo.Controls.Add(tpFsMD5);
            tabFswAlgo.Location = new Point(23, 193);
            tabFswAlgo.Name = "tabFswAlgo";
            tabFswAlgo.SelectedIndex = 0;
            tabFswAlgo.Size = new Size(1043, 222);
            tabFswAlgo.TabIndex = 1;
            // 
            // tpFsA52
            // 
            tpFsA52.Controls.Add(groupBox18);
            tpFsA52.Controls.Add(label31);
            tpFsA52.Controls.Add(btnA52FrameFile);
            tpFsA52.Controls.Add(chkmd5mode);
            tpFsA52.Controls.Add(groupBox17);
            tpFsA52.Controls.Add(label30);
            tpFsA52.Controls.Add(txtA52Nonce);
            tpFsA52.Controls.Add(label29);
            tpFsA52.Controls.Add(label28);
            tpFsA52.Controls.Add(btnA52KljucFile);
            tpFsA52.Controls.Add(tbA52FrameFile);
            tpFsA52.Controls.Add(tbA52KljucFile);
            tpFsA52.Controls.Add(label27);
            tpFsA52.Controls.Add(chkA52ctrmode);
            tpFsA52.Location = new Point(4, 29);
            tpFsA52.Name = "tpFsA52";
            tpFsA52.Padding = new Padding(3);
            tpFsA52.Size = new Size(1035, 189);
            tpFsA52.TabIndex = 0;
            tpFsA52.Text = "A5/2";
            tpFsA52.UseVisualStyleBackColor = true;
            // 
            // groupBox18
            // 
            groupBox18.Controls.Add(rbtnFsA52Decrypt);
            groupBox18.Controls.Add(rbtnFsA52Encrypt);
            groupBox18.Location = new Point(734, 117);
            groupBox18.Name = "groupBox18";
            groupBox18.Size = new Size(273, 39);
            groupBox18.TabIndex = 9;
            groupBox18.TabStop = false;
            // 
            // rbtnFsA52Decrypt
            // 
            rbtnFsA52Decrypt.AutoSize = true;
            rbtnFsA52Decrypt.Location = new Point(147, 15);
            rbtnFsA52Decrypt.Name = "rbtnFsA52Decrypt";
            rbtnFsA52Decrypt.Size = new Size(82, 24);
            rbtnFsA52Decrypt.TabIndex = 1;
            rbtnFsA52Decrypt.TabStop = true;
            rbtnFsA52Decrypt.Text = "Decrypt";
            rbtnFsA52Decrypt.UseVisualStyleBackColor = true;
            // 
            // rbtnFsA52Encrypt
            // 
            rbtnFsA52Encrypt.AutoSize = true;
            rbtnFsA52Encrypt.Location = new Point(44, 15);
            rbtnFsA52Encrypt.Name = "rbtnFsA52Encrypt";
            rbtnFsA52Encrypt.Size = new Size(79, 24);
            rbtnFsA52Encrypt.TabIndex = 0;
            rbtnFsA52Encrypt.TabStop = true;
            rbtnFsA52Encrypt.Text = "Encrypt";
            rbtnFsA52Encrypt.UseVisualStyleBackColor = true;
            // 
            // label31
            // 
            label31.AutoSize = true;
            label31.Location = new Point(686, 100);
            label31.Name = "label31";
            label31.Size = new Size(98, 20);
            label31.TabIndex = 8;
            label31.Text = "Smer obrade:";
            // 
            // btnA52FrameFile
            // 
            btnA52FrameFile.Location = new Point(302, 96);
            btnA52FrameFile.Name = "btnA52FrameFile";
            btnA52FrameFile.Size = new Size(94, 29);
            btnA52FrameFile.TabIndex = 15;
            btnA52FrameFile.Text = "Ucitaj";
            btnA52FrameFile.UseVisualStyleBackColor = true;
            btnA52FrameFile.Click += btnA52FrameFile_Click;
            // 
            // chkmd5mode
            // 
            chkmd5mode.AutoSize = true;
            chkmd5mode.Location = new Point(444, 122);
            chkmd5mode.Name = "chkmd5mode";
            chkmd5mode.Size = new Size(97, 24);
            chkmd5mode.TabIndex = 14;
            chkmd5mode.Text = "MD5 hash";
            chkmd5mode.UseVisualStyleBackColor = true;
            // 
            // groupBox17
            // 
            groupBox17.Controls.Add(rbtna52b);
            groupBox17.Controls.Add(rbtna52t);
            groupBox17.Location = new Point(734, 35);
            groupBox17.Name = "groupBox17";
            groupBox17.Size = new Size(273, 39);
            groupBox17.TabIndex = 7;
            groupBox17.TabStop = false;
            // 
            // rbtna52b
            // 
            rbtna52b.AutoSize = true;
            rbtna52b.Location = new Point(147, 15);
            rbtna52b.Name = "rbtna52b";
            rbtna52b.Size = new Size(60, 24);
            rbtna52b.TabIndex = 1;
            rbtna52b.TabStop = true;
            rbtna52b.Text = "*.bin";
            rbtna52b.UseVisualStyleBackColor = true;
            // 
            // rbtna52t
            // 
            rbtna52t.AutoSize = true;
            rbtna52t.Location = new Point(44, 15);
            rbtna52t.Name = "rbtna52t";
            rbtna52t.Size = new Size(56, 24);
            rbtna52t.TabIndex = 0;
            rbtna52t.TabStop = true;
            rbtna52t.Text = "*.txt";
            rbtna52t.UseVisualStyleBackColor = true;
            // 
            // label30
            // 
            label30.AutoSize = true;
            label30.Location = new Point(686, 16);
            label30.Name = "label30";
            label30.Size = new Size(42, 20);
            label30.TabIndex = 6;
            label30.Text = "Izlaz:";
            // 
            // txtA52Nonce
            // 
            txtA52Nonce.Location = new Point(441, 80);
            txtA52Nonce.Name = "txtA52Nonce";
            txtA52Nonce.Size = new Size(173, 27);
            txtA52Nonce.TabIndex = 13;
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.Location = new Point(441, 54);
            label29.Name = "label29";
            label29.Size = new Size(52, 20);
            label29.TabIndex = 12;
            label29.Text = "Nonce";
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.Location = new Point(42, 96);
            label28.Name = "label28";
            label28.Size = new Size(50, 20);
            label28.TabIndex = 11;
            label28.Text = "Frame";
            // 
            // btnA52KljucFile
            // 
            btnA52KljucFile.Location = new Point(302, 51);
            btnA52KljucFile.Name = "btnA52KljucFile";
            btnA52KljucFile.Size = new Size(94, 29);
            btnA52KljucFile.TabIndex = 10;
            btnA52KljucFile.Text = "Ucitaj";
            btnA52KljucFile.UseVisualStyleBackColor = true;
            btnA52KljucFile.Click += btnA52KljucFile_Click;
            // 
            // tbA52FrameFile
            // 
            tbA52FrameFile.Location = new Point(114, 93);
            tbA52FrameFile.Name = "tbA52FrameFile";
            tbA52FrameFile.Size = new Size(173, 27);
            tbA52FrameFile.TabIndex = 3;
            tbA52FrameFile.TextChanged += tbA52FrameFile_TextChanged;
            // 
            // tbA52KljucFile
            // 
            tbA52KljucFile.Location = new Point(114, 51);
            tbA52KljucFile.Name = "tbA52KljucFile";
            tbA52KljucFile.Size = new Size(173, 27);
            tbA52KljucFile.TabIndex = 2;
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Location = new Point(42, 51);
            label27.Name = "label27";
            label27.Size = new Size(58, 20);
            label27.TabIndex = 1;
            label27.Text = "Key fajl";
            // 
            // chkA52ctrmode
            // 
            chkA52ctrmode.AutoSize = true;
            chkA52ctrmode.Location = new Point(441, 27);
            chkA52ctrmode.Name = "chkA52ctrmode";
            chkA52ctrmode.Size = new Size(100, 24);
            chkA52ctrmode.TabIndex = 0;
            chkA52ctrmode.Text = "CTR mode";
            chkA52ctrmode.UseVisualStyleBackColor = true;
            // 
            // tpFsSS
            // 
            tpFsSS.Controls.Add(label35);
            tpFsSS.Controls.Add(groupBox19);
            tpFsSS.Controls.Add(label33);
            tpFsSS.Controls.Add(groupBox20);
            tpFsSS.Controls.Add(label34);
            tpFsSS.Controls.Add(tbFS_SSKey);
            tpFsSS.Controls.Add(label32);
            tpFsSS.Location = new Point(4, 29);
            tpFsSS.Name = "tpFsSS";
            tpFsSS.Padding = new Padding(3);
            tpFsSS.Size = new Size(1035, 189);
            tpFsSS.TabIndex = 1;
            tpFsSS.Text = "Simple substitution";
            tpFsSS.UseVisualStyleBackColor = true;
            // 
            // label35
            // 
            label35.AutoSize = true;
            label35.Location = new Point(114, 63);
            label35.Name = "label35";
            label35.Size = new Size(155, 20);
            label35.TabIndex = 18;
            label35.Text = "Mora biti 26 karaktera";
            // 
            // groupBox19
            // 
            groupBox19.Controls.Add(rbtnFS_SSDec);
            groupBox19.Controls.Add(rbtnFS_SSEnc);
            groupBox19.Location = new Point(593, 115);
            groupBox19.Name = "groupBox19";
            groupBox19.Size = new Size(273, 39);
            groupBox19.TabIndex = 17;
            groupBox19.TabStop = false;
            // 
            // rbtnFS_SSDec
            // 
            rbtnFS_SSDec.AutoSize = true;
            rbtnFS_SSDec.Location = new Point(147, 15);
            rbtnFS_SSDec.Name = "rbtnFS_SSDec";
            rbtnFS_SSDec.Size = new Size(82, 24);
            rbtnFS_SSDec.TabIndex = 1;
            rbtnFS_SSDec.TabStop = true;
            rbtnFS_SSDec.Text = "Decrypt";
            rbtnFS_SSDec.UseVisualStyleBackColor = true;
            // 
            // rbtnFS_SSEnc
            // 
            rbtnFS_SSEnc.AutoSize = true;
            rbtnFS_SSEnc.Location = new Point(44, 15);
            rbtnFS_SSEnc.Name = "rbtnFS_SSEnc";
            rbtnFS_SSEnc.Size = new Size(79, 24);
            rbtnFS_SSEnc.TabIndex = 0;
            rbtnFS_SSEnc.TabStop = true;
            rbtnFS_SSEnc.Text = "Encrypt";
            rbtnFS_SSEnc.UseVisualStyleBackColor = true;
            // 
            // label33
            // 
            label33.AutoSize = true;
            label33.Location = new Point(545, 98);
            label33.Name = "label33";
            label33.Size = new Size(98, 20);
            label33.TabIndex = 16;
            label33.Text = "Smer obrade:";
            // 
            // groupBox20
            // 
            groupBox20.Controls.Add(rbtnFS_SSBIN);
            groupBox20.Controls.Add(rbtnFS_SSTXT);
            groupBox20.Location = new Point(593, 33);
            groupBox20.Name = "groupBox20";
            groupBox20.Size = new Size(273, 39);
            groupBox20.TabIndex = 15;
            groupBox20.TabStop = false;
            // 
            // rbtnFS_SSBIN
            // 
            rbtnFS_SSBIN.AutoSize = true;
            rbtnFS_SSBIN.Location = new Point(147, 15);
            rbtnFS_SSBIN.Name = "rbtnFS_SSBIN";
            rbtnFS_SSBIN.Size = new Size(60, 24);
            rbtnFS_SSBIN.TabIndex = 1;
            rbtnFS_SSBIN.TabStop = true;
            rbtnFS_SSBIN.Text = "*.bin";
            rbtnFS_SSBIN.UseVisualStyleBackColor = true;
            // 
            // rbtnFS_SSTXT
            // 
            rbtnFS_SSTXT.AutoSize = true;
            rbtnFS_SSTXT.Location = new Point(44, 15);
            rbtnFS_SSTXT.Name = "rbtnFS_SSTXT";
            rbtnFS_SSTXT.Size = new Size(56, 24);
            rbtnFS_SSTXT.TabIndex = 0;
            rbtnFS_SSTXT.TabStop = true;
            rbtnFS_SSTXT.Text = "*.txt";
            rbtnFS_SSTXT.UseVisualStyleBackColor = true;
            // 
            // label34
            // 
            label34.AutoSize = true;
            label34.Location = new Point(545, 14);
            label34.Name = "label34";
            label34.Size = new Size(42, 20);
            label34.TabIndex = 14;
            label34.Text = "Izlaz:";
            // 
            // tbFS_SSKey
            // 
            tbFS_SSKey.Location = new Point(108, 33);
            tbFS_SSKey.Name = "tbFS_SSKey";
            tbFS_SSKey.Size = new Size(173, 27);
            tbFS_SSKey.TabIndex = 12;
            // 
            // label32
            // 
            label32.AutoSize = true;
            label32.Location = new Point(44, 36);
            label32.Name = "label32";
            label32.Size = new Size(41, 20);
            label32.TabIndex = 11;
            label32.Text = "Kljuc";
            // 
            // tpFsMD5
            // 
            tpFsMD5.Controls.Add(btnFsMd5Copy);
            tpFsMD5.Controls.Add(tbFsMd5Preview);
            tpFsMD5.Controls.Add(label37);
            tpFsMD5.Controls.Add(groupBox21);
            tpFsMD5.Controls.Add(cbFS_SaveDotMd5);
            tpFsMD5.Location = new Point(4, 29);
            tpFsMD5.Name = "tpFsMD5";
            tpFsMD5.Size = new Size(1035, 189);
            tpFsMD5.TabIndex = 2;
            tpFsMD5.Text = "MD5";
            tpFsMD5.UseVisualStyleBackColor = true;
            // 
            // btnFsMd5Copy
            // 
            btnFsMd5Copy.Location = new Point(540, 51);
            btnFsMd5Copy.Name = "btnFsMd5Copy";
            btnFsMd5Copy.Size = new Size(94, 29);
            btnFsMd5Copy.TabIndex = 10;
            btnFsMd5Copy.Text = "Copy";
            btnFsMd5Copy.UseVisualStyleBackColor = true;
            // 
            // tbFsMd5Preview
            // 
            tbFsMd5Preview.Location = new Point(285, 51);
            tbFsMd5Preview.Multiline = true;
            tbFsMd5Preview.Name = "tbFsMd5Preview";
            tbFsMd5Preview.ReadOnly = true;
            tbFsMd5Preview.Size = new Size(233, 111);
            tbFsMd5Preview.TabIndex = 11;
            // 
            // label37
            // 
            label37.AutoSize = true;
            label37.Location = new Point(285, 28);
            label37.Name = "label37";
            label37.Size = new Size(97, 20);
            label37.TabIndex = 7;
            label37.Text = "MD5 preview";
            // 
            // groupBox21
            // 
            groupBox21.Controls.Add(rbtnFS_MD5BIN);
            groupBox21.Controls.Add(label36);
            groupBox21.Controls.Add(rbtnFS_MD5TXT);
            groupBox21.Location = new Point(26, 74);
            groupBox21.Name = "groupBox21";
            groupBox21.Size = new Size(135, 85);
            groupBox21.TabIndex = 7;
            groupBox21.TabStop = false;
            // 
            // rbtnFS_MD5BIN
            // 
            rbtnFS_MD5BIN.AutoSize = true;
            rbtnFS_MD5BIN.Location = new Point(26, 55);
            rbtnFS_MD5BIN.Name = "rbtnFS_MD5BIN";
            rbtnFS_MD5BIN.Size = new Size(60, 24);
            rbtnFS_MD5BIN.TabIndex = 1;
            rbtnFS_MD5BIN.TabStop = true;
            rbtnFS_MD5BIN.Text = "*.bin";
            rbtnFS_MD5BIN.UseVisualStyleBackColor = true;
            // 
            // label36
            // 
            label36.AutoSize = true;
            label36.Location = new Point(0, 0);
            label36.Name = "label36";
            label36.Size = new Size(49, 20);
            label36.TabIndex = 6;
            label36.Text = "Filteri:";
            // 
            // rbtnFS_MD5TXT
            // 
            rbtnFS_MD5TXT.AutoSize = true;
            rbtnFS_MD5TXT.Location = new Point(26, 25);
            rbtnFS_MD5TXT.Name = "rbtnFS_MD5TXT";
            rbtnFS_MD5TXT.Size = new Size(56, 24);
            rbtnFS_MD5TXT.TabIndex = 0;
            rbtnFS_MD5TXT.TabStop = true;
            rbtnFS_MD5TXT.Text = "*.txt";
            rbtnFS_MD5TXT.UseVisualStyleBackColor = true;
            // 
            // cbFS_SaveDotMd5
            // 
            cbFS_SaveDotMd5.AutoSize = true;
            cbFS_SaveDotMd5.Location = new Point(26, 24);
            cbFS_SaveDotMd5.Name = "cbFS_SaveDotMd5";
            cbFS_SaveDotMd5.Size = new Size(135, 24);
            cbFS_SaveDotMd5.TabIndex = 0;
            cbFS_SaveDotMd5.Text = "Snimi i md5 fajl";
            cbFS_SaveDotMd5.UseVisualStyleBackColor = true;
            // 
            // groupBox15
            // 
            groupBox15.Controls.Add(cbWatchSubdirs);
            groupBox15.Controls.Add(btnWatchStop);
            groupBox15.Controls.Add(btnWatchStart);
            groupBox15.Controls.Add(btnFsBrowseOut);
            groupBox15.Controls.Add(btnFsBrowseIn);
            groupBox15.Controls.Add(groupBox16);
            groupBox15.Controls.Add(tbWatchOut);
            groupBox15.Controls.Add(tbWatchIn);
            groupBox15.Controls.Add(label26);
            groupBox15.Controls.Add(label25);
            groupBox15.Controls.Add(label24);
            groupBox15.Location = new Point(23, 14);
            groupBox15.Name = "groupBox15";
            groupBox15.Size = new Size(1043, 162);
            groupBox15.TabIndex = 0;
            groupBox15.TabStop = false;
            // 
            // cbWatchSubdirs
            // 
            cbWatchSubdirs.AutoSize = true;
            cbWatchSubdirs.Location = new Point(422, 109);
            cbWatchSubdirs.Name = "cbWatchSubdirs";
            cbWatchSubdirs.Size = new Size(100, 24);
            cbWatchSubdirs.TabIndex = 12;
            cbWatchSubdirs.Text = "Podfolderi";
            cbWatchSubdirs.UseVisualStyleBackColor = true;
            // 
            // btnWatchStop
            // 
            btnWatchStop.Location = new Point(889, 50);
            btnWatchStop.Name = "btnWatchStop";
            btnWatchStop.Size = new Size(119, 48);
            btnWatchStop.TabIndex = 9;
            btnWatchStop.Text = "Stop";
            btnWatchStop.UseVisualStyleBackColor = true;
            btnWatchStop.Click += btnWatchStop_Click;
            // 
            // btnWatchStart
            // 
            btnWatchStart.Location = new Point(738, 52);
            btnWatchStart.Name = "btnWatchStart";
            btnWatchStart.Size = new Size(119, 45);
            btnWatchStart.TabIndex = 8;
            btnWatchStart.Text = "Start";
            btnWatchStart.UseVisualStyleBackColor = true;
            btnWatchStart.Click += btnWatchStart_Click;
            // 
            // btnFsBrowseOut
            // 
            btnFsBrowseOut.Location = new Point(418, 60);
            btnFsBrowseOut.Name = "btnFsBrowseOut";
            btnFsBrowseOut.Size = new Size(94, 29);
            btnFsBrowseOut.TabIndex = 7;
            btnFsBrowseOut.Text = "Ucitaj";
            btnFsBrowseOut.UseVisualStyleBackColor = true;
            // 
            // btnFsBrowseIn
            // 
            btnFsBrowseIn.Location = new Point(418, 28);
            btnFsBrowseIn.Name = "btnFsBrowseIn";
            btnFsBrowseIn.Size = new Size(94, 29);
            btnFsBrowseIn.TabIndex = 6;
            btnFsBrowseIn.Text = "Ucitaj";
            btnFsBrowseIn.UseVisualStyleBackColor = true;
            // 
            // groupBox16
            // 
            groupBox16.Controls.Add(rbFsFilterAll);
            groupBox16.Controls.Add(rbFsFilterBIN);
            groupBox16.Controls.Add(rbFsFilterTXT);
            groupBox16.Location = new Point(112, 95);
            groupBox16.Name = "groupBox16";
            groupBox16.Size = new Size(273, 39);
            groupBox16.TabIndex = 5;
            groupBox16.TabStop = false;
            // 
            // rbFsFilterAll
            // 
            rbFsFilterAll.AutoSize = true;
            rbFsFilterAll.Location = new Point(22, 15);
            rbFsFilterAll.Name = "rbFsFilterAll";
            rbFsFilterAll.Size = new Size(46, 24);
            rbFsFilterAll.TabIndex = 2;
            rbFsFilterAll.TabStop = true;
            rbFsFilterAll.Text = "all";
            rbFsFilterAll.UseVisualStyleBackColor = true;
            // 
            // rbFsFilterBIN
            // 
            rbFsFilterBIN.AutoSize = true;
            rbFsFilterBIN.Location = new Point(207, 13);
            rbFsFilterBIN.Name = "rbFsFilterBIN";
            rbFsFilterBIN.Size = new Size(60, 24);
            rbFsFilterBIN.TabIndex = 1;
            rbFsFilterBIN.TabStop = true;
            rbFsFilterBIN.Text = "*.bin";
            rbFsFilterBIN.UseVisualStyleBackColor = true;
            // 
            // rbFsFilterTXT
            // 
            rbFsFilterTXT.AutoSize = true;
            rbFsFilterTXT.Location = new Point(112, 13);
            rbFsFilterTXT.Name = "rbFsFilterTXT";
            rbFsFilterTXT.Size = new Size(56, 24);
            rbFsFilterTXT.TabIndex = 0;
            rbFsFilterTXT.TabStop = true;
            rbFsFilterTXT.Text = "*.txt";
            rbFsFilterTXT.UseVisualStyleBackColor = true;
            // 
            // tbWatchOut
            // 
            tbWatchOut.Location = new Point(118, 62);
            tbWatchOut.Name = "tbWatchOut";
            tbWatchOut.ReadOnly = true;
            tbWatchOut.Size = new Size(267, 27);
            tbWatchOut.TabIndex = 4;
            // 
            // tbWatchIn
            // 
            tbWatchIn.Location = new Point(118, 29);
            tbWatchIn.Name = "tbWatchIn";
            tbWatchIn.ReadOnly = true;
            tbWatchIn.Size = new Size(267, 27);
            tbWatchIn.TabIndex = 3;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Location = new Point(15, 110);
            label26.Name = "label26";
            label26.Size = new Size(49, 20);
            label26.TabIndex = 2;
            label26.Text = "Filteri:";
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Location = new Point(15, 69);
            label25.Name = "label25";
            label25.Size = new Size(98, 20);
            label25.TabIndex = 1;
            label25.Text = "Izlazni folder:";
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Location = new Point(15, 32);
            label24.Name = "label24";
            label24.Size = new Size(97, 20);
            label24.TabIndex = 0;
            label24.Text = "Ulazni folder:";
            label24.Click += label24_Click;
            // 
            // TCP
            // 
            TCP.Controls.Add(groupBox23);
            TCP.Controls.Add(Send);
            TCP.Location = new Point(4, 29);
            TCP.Name = "TCP";
            TCP.Size = new Size(1094, 616);
            TCP.TabIndex = 4;
            TCP.Text = "TCP";
            TCP.UseVisualStyleBackColor = true;
            // 
            // groupBox23
            // 
            groupBox23.Controls.Add(lbTcpLog);
            groupBox23.Controls.Add(label56);
            groupBox23.Controls.Add(btnTcpVerifyMd5);
            groupBox23.Controls.Add(btnTcpStopServer);
            groupBox23.Controls.Add(btnTcpStartServer);
            groupBox23.Controls.Add(btnTcpBrowseSaveDir);
            groupBox23.Controls.Add(tbTcpRcvMd5);
            groupBox23.Controls.Add(label48);
            groupBox23.Controls.Add(tabTcpRcvAlgo);
            groupBox23.Controls.Add(tbTcpSaveDir);
            groupBox23.Controls.Add(tbTcpRcvPort);
            groupBox23.Controls.Add(label54);
            groupBox23.Controls.Add(label55);
            groupBox23.Location = new Point(535, 3);
            groupBox23.Name = "groupBox23";
            groupBox23.Size = new Size(547, 594);
            groupBox23.TabIndex = 1;
            groupBox23.TabStop = false;
            groupBox23.Text = "Recieve";
            // 
            // lbTcpLog
            // 
            lbTcpLog.FormattingEnabled = true;
            lbTcpLog.Location = new Point(98, 498);
            lbTcpLog.Name = "lbTcpLog";
            lbTcpLog.Size = new Size(347, 64);
            lbTcpLog.TabIndex = 39;
            // 
            // label56
            // 
            label56.AutoSize = true;
            label56.Location = new Point(55, 498);
            label56.Name = "label56";
            label56.Size = new Size(37, 20);
            label56.TabIndex = 38;
            label56.Text = "Log:";
            // 
            // btnTcpVerifyMd5
            // 
            btnTcpVerifyMd5.Location = new Point(223, 426);
            btnTcpVerifyMd5.Name = "btnTcpVerifyMd5";
            btnTcpVerifyMd5.Size = new Size(172, 29);
            btnTcpVerifyMd5.TabIndex = 37;
            btnTcpVerifyMd5.Text = "Proveri";
            btnTcpVerifyMd5.UseVisualStyleBackColor = true;
            btnTcpVerifyMd5.Click += btnTcpVerifyMd5_Click;
            // 
            // btnTcpStopServer
            // 
            btnTcpStopServer.Location = new Point(296, 21);
            btnTcpStopServer.Name = "btnTcpStopServer";
            btnTcpStopServer.Size = new Size(119, 29);
            btnTcpStopServer.TabIndex = 36;
            btnTcpStopServer.Text = "Stop";
            btnTcpStopServer.UseVisualStyleBackColor = true;
            btnTcpStopServer.Click += btnTcpStopServer_Click;
            // 
            // btnTcpStartServer
            // 
            btnTcpStartServer.Location = new Point(143, 21);
            btnTcpStartServer.Name = "btnTcpStartServer";
            btnTcpStartServer.Size = new Size(119, 29);
            btnTcpStartServer.TabIndex = 35;
            btnTcpStartServer.Text = "Start";
            btnTcpStartServer.UseVisualStyleBackColor = true;
            btnTcpStartServer.Click += btnTcpStartServer_Click;
            // 
            // btnTcpBrowseSaveDir
            // 
            btnTcpBrowseSaveDir.Location = new Point(363, 114);
            btnTcpBrowseSaveDir.Name = "btnTcpBrowseSaveDir";
            btnTcpBrowseSaveDir.Size = new Size(119, 29);
            btnTcpBrowseSaveDir.TabIndex = 31;
            btnTcpBrowseSaveDir.Text = "Ucitaj";
            btnTcpBrowseSaveDir.UseVisualStyleBackColor = true;
            btnTcpBrowseSaveDir.Click += btnTcpBrowseSaveDir_Click;
            // 
            // tbTcpRcvMd5
            // 
            tbTcpRcvMd5.Location = new Point(143, 392);
            tbTcpRcvMd5.Name = "tbTcpRcvMd5";
            tbTcpRcvMd5.ReadOnly = true;
            tbTcpRcvMd5.Size = new Size(355, 27);
            tbTcpRcvMd5.TabIndex = 33;
            // 
            // label48
            // 
            label48.AutoSize = true;
            label48.Location = new Point(37, 395);
            label48.Name = "label48";
            label48.Size = new Size(110, 20);
            label48.TabIndex = 30;
            label48.Text = "MD5 ocekivani:";
            // 
            // tabTcpRcvAlgo
            // 
            tabTcpRcvAlgo.Controls.Add(tpTcpRcvA52);
            tabTcpRcvAlgo.Controls.Add(tpTcpRcvSS);
            tabTcpRcvAlgo.Location = new Point(32, 167);
            tabTcpRcvAlgo.Name = "tabTcpRcvAlgo";
            tabTcpRcvAlgo.SelectedIndex = 0;
            tabTcpRcvAlgo.Size = new Size(483, 202);
            tabTcpRcvAlgo.TabIndex = 29;
            // 
            // tpTcpRcvA52
            // 
            tpTcpRcvA52.Controls.Add(btnTcpRcvA52Frame);
            tpTcpRcvA52.Controls.Add(label49);
            tpTcpRcvA52.Controls.Add(tbTcpRcvA52Key);
            tpTcpRcvA52.Controls.Add(tbTcpRcvNonce);
            tpTcpRcvA52.Controls.Add(label50);
            tpTcpRcvA52.Controls.Add(tbTcpRcvA52Frame);
            tpTcpRcvA52.Controls.Add(label51);
            tpTcpRcvA52.Controls.Add(btnTcpRcvA52Key);
            tpTcpRcvA52.Controls.Add(chkTcpRcvA52CTR);
            tpTcpRcvA52.Location = new Point(4, 29);
            tpTcpRcvA52.Name = "tpTcpRcvA52";
            tpTcpRcvA52.Padding = new Padding(3);
            tpTcpRcvA52.Size = new Size(475, 169);
            tpTcpRcvA52.TabIndex = 0;
            tpTcpRcvA52.Text = "A5/2";
            tpTcpRcvA52.UseVisualStyleBackColor = true;
            // 
            // btnTcpRcvA52Frame
            // 
            btnTcpRcvA52Frame.Location = new Point(249, 60);
            btnTcpRcvA52Frame.Name = "btnTcpRcvA52Frame";
            btnTcpRcvA52Frame.Size = new Size(63, 29);
            btnTcpRcvA52Frame.TabIndex = 25;
            btnTcpRcvA52Frame.Text = "Ucitaj";
            btnTcpRcvA52Frame.UseVisualStyleBackColor = true;
            btnTcpRcvA52Frame.Click += btnTcpRcvA52Frame_Click;
            // 
            // label49
            // 
            label49.AutoSize = true;
            label49.Location = new Point(6, 67);
            label49.Name = "label49";
            label49.Size = new Size(75, 20);
            label49.TabIndex = 20;
            label49.Text = "Frame fajl";
            // 
            // tbTcpRcvA52Key
            // 
            tbTcpRcvA52Key.Location = new Point(70, 15);
            tbTcpRcvA52Key.Name = "tbTcpRcvA52Key";
            tbTcpRcvA52Key.Size = new Size(173, 27);
            tbTcpRcvA52Key.TabIndex = 18;
            // 
            // tbTcpRcvNonce
            // 
            tbTcpRcvNonce.Location = new Point(123, 135);
            tbTcpRcvNonce.Name = "tbTcpRcvNonce";
            tbTcpRcvNonce.Size = new Size(173, 27);
            tbTcpRcvNonce.TabIndex = 23;
            // 
            // label50
            // 
            label50.AutoSize = true;
            label50.Location = new Point(9, 21);
            label50.Name = "label50";
            label50.Size = new Size(58, 20);
            label50.TabIndex = 17;
            label50.Text = "Key fajl";
            // 
            // tbTcpRcvA52Frame
            // 
            tbTcpRcvA52Frame.Location = new Point(70, 61);
            tbTcpRcvA52Frame.Name = "tbTcpRcvA52Frame";
            tbTcpRcvA52Frame.Size = new Size(173, 27);
            tbTcpRcvA52Frame.TabIndex = 19;
            // 
            // label51
            // 
            label51.AutoSize = true;
            label51.Location = new Point(126, 112);
            label51.Name = "label51";
            label51.Size = new Size(52, 20);
            label51.TabIndex = 22;
            label51.Text = "Nonce";
            // 
            // btnTcpRcvA52Key
            // 
            btnTcpRcvA52Key.Location = new Point(249, 13);
            btnTcpRcvA52Key.Name = "btnTcpRcvA52Key";
            btnTcpRcvA52Key.Size = new Size(63, 29);
            btnTcpRcvA52Key.TabIndex = 20;
            btnTcpRcvA52Key.Text = "Ucitaj";
            btnTcpRcvA52Key.UseVisualStyleBackColor = true;
            btnTcpRcvA52Key.Click += btnTcpRcvA52Key_Click;
            // 
            // chkTcpRcvA52CTR
            // 
            chkTcpRcvA52CTR.AutoSize = true;
            chkTcpRcvA52CTR.Location = new Point(20, 108);
            chkTcpRcvA52CTR.Name = "chkTcpRcvA52CTR";
            chkTcpRcvA52CTR.Size = new Size(100, 24);
            chkTcpRcvA52CTR.TabIndex = 16;
            chkTcpRcvA52CTR.Text = "CTR mode";
            chkTcpRcvA52CTR.UseVisualStyleBackColor = true;
            // 
            // tpTcpRcvSS
            // 
            tpTcpRcvSS.Controls.Add(btnTcpRcvSSKey);
            tpTcpRcvSS.Controls.Add(label52);
            tpTcpRcvSS.Controls.Add(tbTcpRcvSSKey);
            tpTcpRcvSS.Controls.Add(label53);
            tpTcpRcvSS.Location = new Point(4, 29);
            tpTcpRcvSS.Name = "tpTcpRcvSS";
            tpTcpRcvSS.Padding = new Padding(3);
            tpTcpRcvSS.Size = new Size(475, 169);
            tpTcpRcvSS.TabIndex = 1;
            tpTcpRcvSS.Text = "Simple substitution";
            tpTcpRcvSS.UseVisualStyleBackColor = true;
            // 
            // btnTcpRcvSSKey
            // 
            btnTcpRcvSSKey.Location = new Point(269, 18);
            btnTcpRcvSSKey.Name = "btnTcpRcvSSKey";
            btnTcpRcvSSKey.Size = new Size(63, 29);
            btnTcpRcvSSKey.TabIndex = 22;
            btnTcpRcvSSKey.Text = "Ucitaj";
            btnTcpRcvSSKey.UseVisualStyleBackColor = true;
            btnTcpRcvSSKey.Click += btnTcpRcvSSKey_Click;
            // 
            // label52
            // 
            label52.AutoSize = true;
            label52.Location = new Point(89, 51);
            label52.Name = "label52";
            label52.Size = new Size(155, 20);
            label52.TabIndex = 21;
            label52.Text = "Mora biti 26 karaktera";
            // 
            // tbTcpRcvSSKey
            // 
            tbTcpRcvSSKey.Location = new Point(80, 18);
            tbTcpRcvSSKey.Name = "tbTcpRcvSSKey";
            tbTcpRcvSSKey.Size = new Size(173, 27);
            tbTcpRcvSSKey.TabIndex = 20;
            // 
            // label53
            // 
            label53.AutoSize = true;
            label53.Location = new Point(19, 24);
            label53.Name = "label53";
            label53.Size = new Size(41, 20);
            label53.TabIndex = 19;
            label53.Text = "Kljuc";
            // 
            // tbTcpSaveDir
            // 
            tbTcpSaveDir.Location = new Point(81, 115);
            tbTcpSaveDir.Name = "tbTcpSaveDir";
            tbTcpSaveDir.Size = new Size(267, 27);
            tbTcpSaveDir.TabIndex = 28;
            // 
            // tbTcpRcvPort
            // 
            tbTcpRcvPort.Location = new Point(81, 76);
            tbTcpRcvPort.Name = "tbTcpRcvPort";
            tbTcpRcvPort.Size = new Size(267, 27);
            tbTcpRcvPort.TabIndex = 27;
            // 
            // label54
            // 
            label54.AutoSize = true;
            label54.Location = new Point(17, 118);
            label54.Name = "label54";
            label54.Size = new Size(58, 20);
            label54.TabIndex = 26;
            label54.Text = "Save to";
            // 
            // label55
            // 
            label55.AutoSize = true;
            label55.Location = new Point(32, 76);
            label55.Name = "label55";
            label55.Size = new Size(38, 20);
            label55.TabIndex = 25;
            label55.Text = "Port:";
            // 
            // Send
            // 
            Send.Controls.Add(btnTcpBrowseSendFile);
            Send.Controls.Add(btnTcpCancel);
            Send.Controls.Add(btnTcpSend);
            Send.Controls.Add(tbTcpSendMd5);
            Send.Controls.Add(label47);
            Send.Controls.Add(tabTcpSendAlgo);
            Send.Controls.Add(tbTcpSendFile);
            Send.Controls.Add(tbTcpPort);
            Send.Controls.Add(tbTcpHost);
            Send.Controls.Add(label42);
            Send.Controls.Add(label40);
            Send.Controls.Add(label39);
            Send.Controls.Add(label38);
            Send.Location = new Point(8, 3);
            Send.Name = "Send";
            Send.Size = new Size(521, 594);
            Send.TabIndex = 0;
            Send.TabStop = false;
            Send.Text = "Send";
            // 
            // btnTcpBrowseSendFile
            // 
            btnTcpBrowseSendFile.Location = new Point(343, 100);
            btnTcpBrowseSendFile.Name = "btnTcpBrowseSendFile";
            btnTcpBrowseSendFile.Size = new Size(119, 29);
            btnTcpBrowseSendFile.TabIndex = 23;
            btnTcpBrowseSendFile.Text = "Ucitaj";
            btnTcpBrowseSendFile.UseVisualStyleBackColor = true;
            btnTcpBrowseSendFile.Click += btnTcpBrowseSendFile_Click;
            // 
            // btnTcpCancel
            // 
            btnTcpCancel.Location = new Point(285, 476);
            btnTcpCancel.Name = "btnTcpCancel";
            btnTcpCancel.Size = new Size(172, 29);
            btnTcpCancel.TabIndex = 23;
            btnTcpCancel.Text = "Cancel";
            btnTcpCancel.UseVisualStyleBackColor = true;
            btnTcpCancel.Click += btnTcpCancel_Click;
            // 
            // btnTcpSend
            // 
            btnTcpSend.Location = new Point(32, 476);
            btnTcpSend.Name = "btnTcpSend";
            btnTcpSend.Size = new Size(172, 29);
            btnTcpSend.TabIndex = 24;
            btnTcpSend.Text = "Send";
            btnTcpSend.UseVisualStyleBackColor = true;
            btnTcpSend.Click += btnTcpSend_Click;
            // 
            // tbTcpSendMd5
            // 
            tbTcpSendMd5.Location = new Point(123, 392);
            tbTcpSendMd5.Name = "tbTcpSendMd5";
            tbTcpSendMd5.ReadOnly = true;
            tbTcpSendMd5.Size = new Size(355, 27);
            tbTcpSendMd5.TabIndex = 23;
            // 
            // label47
            // 
            label47.AutoSize = true;
            label47.Location = new Point(16, 392);
            label47.Name = "label47";
            label47.Size = new Size(100, 20);
            label47.TabIndex = 22;
            label47.Text = "MD5 preview:";
            // 
            // tabTcpSendAlgo
            // 
            tabTcpSendAlgo.Controls.Add(tpTcpSendA52);
            tabTcpSendAlgo.Controls.Add(tpTcpSendSS);
            tabTcpSendAlgo.Location = new Point(16, 167);
            tabTcpSendAlgo.Name = "tabTcpSendAlgo";
            tabTcpSendAlgo.SelectedIndex = 0;
            tabTcpSendAlgo.Size = new Size(483, 202);
            tabTcpSendAlgo.TabIndex = 6;
            // 
            // tpTcpSendA52
            // 
            tpTcpSendA52.Controls.Add(btnTcpA52FrameFile);
            tpTcpSendA52.Controls.Add(label44);
            tpTcpSendA52.Controls.Add(tbTcpA52Key);
            tpTcpSendA52.Controls.Add(tbTcpA52Nonce);
            tpTcpSendA52.Controls.Add(label43);
            tpTcpSendA52.Controls.Add(tbTcpA52Frame);
            tpTcpSendA52.Controls.Add(label41);
            tpTcpSendA52.Controls.Add(btnTcpA52KeyFile);
            tpTcpSendA52.Controls.Add(chkTcpA52CTR);
            tpTcpSendA52.Location = new Point(4, 29);
            tpTcpSendA52.Name = "tpTcpSendA52";
            tpTcpSendA52.Padding = new Padding(3);
            tpTcpSendA52.Size = new Size(475, 169);
            tpTcpSendA52.TabIndex = 0;
            tpTcpSendA52.Text = "A5/2";
            tpTcpSendA52.UseVisualStyleBackColor = true;
            // 
            // btnTcpA52FrameFile
            // 
            btnTcpA52FrameFile.Location = new Point(249, 60);
            btnTcpA52FrameFile.Name = "btnTcpA52FrameFile";
            btnTcpA52FrameFile.Size = new Size(63, 29);
            btnTcpA52FrameFile.TabIndex = 25;
            btnTcpA52FrameFile.Text = "Ucitaj";
            btnTcpA52FrameFile.UseVisualStyleBackColor = true;
            btnTcpA52FrameFile.Click += btnTcpA52FrameFile_Click;
            // 
            // label44
            // 
            label44.AutoSize = true;
            label44.Location = new Point(3, 64);
            label44.Name = "label44";
            label44.Size = new Size(75, 20);
            label44.TabIndex = 20;
            label44.Text = "Frame fajl";
            // 
            // tbTcpA52Key
            // 
            tbTcpA52Key.Location = new Point(70, 15);
            tbTcpA52Key.Name = "tbTcpA52Key";
            tbTcpA52Key.Size = new Size(173, 27);
            tbTcpA52Key.TabIndex = 18;
            // 
            // tbTcpA52Nonce
            // 
            tbTcpA52Nonce.Location = new Point(123, 135);
            tbTcpA52Nonce.Name = "tbTcpA52Nonce";
            tbTcpA52Nonce.Size = new Size(173, 27);
            tbTcpA52Nonce.TabIndex = 23;
            // 
            // label43
            // 
            label43.AutoSize = true;
            label43.Location = new Point(6, 18);
            label43.Name = "label43";
            label43.Size = new Size(58, 20);
            label43.TabIndex = 17;
            label43.Text = "Key fajl";
            // 
            // tbTcpA52Frame
            // 
            tbTcpA52Frame.Location = new Point(70, 61);
            tbTcpA52Frame.Name = "tbTcpA52Frame";
            tbTcpA52Frame.Size = new Size(173, 27);
            tbTcpA52Frame.TabIndex = 19;
            // 
            // label41
            // 
            label41.AutoSize = true;
            label41.Location = new Point(123, 109);
            label41.Name = "label41";
            label41.Size = new Size(52, 20);
            label41.TabIndex = 22;
            label41.Text = "Nonce";
            // 
            // btnTcpA52KeyFile
            // 
            btnTcpA52KeyFile.Location = new Point(249, 13);
            btnTcpA52KeyFile.Name = "btnTcpA52KeyFile";
            btnTcpA52KeyFile.Size = new Size(63, 29);
            btnTcpA52KeyFile.TabIndex = 20;
            btnTcpA52KeyFile.Text = "Ucitaj";
            btnTcpA52KeyFile.UseVisualStyleBackColor = true;
            btnTcpA52KeyFile.Click += btnTcpA52KeyFile_Click;
            // 
            // chkTcpA52CTR
            // 
            chkTcpA52CTR.AutoSize = true;
            chkTcpA52CTR.Location = new Point(17, 105);
            chkTcpA52CTR.Name = "chkTcpA52CTR";
            chkTcpA52CTR.Size = new Size(100, 24);
            chkTcpA52CTR.TabIndex = 16;
            chkTcpA52CTR.Text = "CTR mode";
            chkTcpA52CTR.UseVisualStyleBackColor = true;
            // 
            // tpTcpSendSS
            // 
            tpTcpSendSS.Controls.Add(btnTcpSSKeyFile);
            tpTcpSendSS.Controls.Add(label45);
            tpTcpSendSS.Controls.Add(tbTcpSSKey);
            tpTcpSendSS.Controls.Add(label46);
            tpTcpSendSS.Location = new Point(4, 29);
            tpTcpSendSS.Name = "tpTcpSendSS";
            tpTcpSendSS.Padding = new Padding(3);
            tpTcpSendSS.Size = new Size(475, 169);
            tpTcpSendSS.TabIndex = 1;
            tpTcpSendSS.Text = "Simple substitution";
            tpTcpSendSS.UseVisualStyleBackColor = true;
            // 
            // btnTcpSSKeyFile
            // 
            btnTcpSSKeyFile.Location = new Point(269, 18);
            btnTcpSSKeyFile.Name = "btnTcpSSKeyFile";
            btnTcpSSKeyFile.Size = new Size(63, 29);
            btnTcpSSKeyFile.TabIndex = 22;
            btnTcpSSKeyFile.Text = "Ucitaj";
            btnTcpSSKeyFile.UseVisualStyleBackColor = true;
            btnTcpSSKeyFile.Click += btnTcpSSKeyFile_Click;
            // 
            // label45
            // 
            label45.AutoSize = true;
            label45.Location = new Point(86, 48);
            label45.Name = "label45";
            label45.Size = new Size(155, 20);
            label45.TabIndex = 21;
            label45.Text = "Mora biti 26 karaktera";
            // 
            // tbTcpSSKey
            // 
            tbTcpSSKey.Location = new Point(80, 18);
            tbTcpSSKey.Name = "tbTcpSSKey";
            tbTcpSSKey.Size = new Size(173, 27);
            tbTcpSSKey.TabIndex = 20;
            // 
            // label46
            // 
            label46.AutoSize = true;
            label46.Location = new Point(16, 21);
            label46.Name = "label46";
            label46.Size = new Size(41, 20);
            label46.TabIndex = 19;
            label46.Text = "Kljuc";
            // 
            // tbTcpSendFile
            // 
            tbTcpSendFile.Location = new Point(61, 101);
            tbTcpSendFile.Name = "tbTcpSendFile";
            tbTcpSendFile.Size = new Size(267, 27);
            tbTcpSendFile.TabIndex = 5;
            // 
            // tbTcpPort
            // 
            tbTcpPort.Location = new Point(61, 62);
            tbTcpPort.Name = "tbTcpPort";
            tbTcpPort.Size = new Size(267, 27);
            tbTcpPort.TabIndex = 4;
            // 
            // tbTcpHost
            // 
            tbTcpHost.Location = new Point(61, 23);
            tbTcpHost.Name = "tbTcpHost";
            tbTcpHost.Size = new Size(267, 27);
            tbTcpHost.TabIndex = 3;
            // 
            // label42
            // 
            label42.AutoSize = true;
            label42.Location = new Point(-47, 426);
            label42.Name = "label42";
            label42.Size = new Size(50, 20);
            label42.TabIndex = 21;
            label42.Text = "Frame";
            // 
            // label40
            // 
            label40.AutoSize = true;
            label40.Location = new Point(12, 104);
            label40.Name = "label40";
            label40.Size = new Size(32, 20);
            label40.TabIndex = 2;
            label40.Text = "File";
            // 
            // label39
            // 
            label39.AutoSize = true;
            label39.Location = new Point(12, 62);
            label39.Name = "label39";
            label39.Size = new Size(38, 20);
            label39.TabIndex = 1;
            label39.Text = "Port:";
            // 
            // label38
            // 
            label38.AutoSize = true;
            label38.Location = new Point(12, 23);
            label38.Name = "label38";
            label38.Size = new Size(43, 20);
            label38.TabIndex = 0;
            label38.Text = "Host:";
            // 
            // ofdMd5
            // 
            ofdMd5.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1114, 980);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Zastita informacija";
            tabControl1.ResumeLayout(false);
            SimpleSubstitution.ResumeLayout(false);
            Fajlovi.ResumeLayout(false);
            Fajlovi.PerformLayout();
            groupBox3.ResumeLayout(false);
            radioBTN.ResumeLayout(false);
            radioBTN.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            A52.ResumeLayout(false);
            A52.PerformLayout();
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            groupBox14.ResumeLayout(false);
            groupBox14.PerformLayout();
            groupBox11.ResumeLayout(false);
            groupBox11.PerformLayout();
            groupBox7.ResumeLayout(false);
            groupBox8.ResumeLayout(false);
            groupBox8.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            MD5.ResumeLayout(false);
            groupBox9.ResumeLayout(false);
            groupBox9.PerformLayout();
            groupBox10.ResumeLayout(false);
            rbtnTXT.ResumeLayout(false);
            rbtnTXT.PerformLayout();
            groupBox12.ResumeLayout(false);
            groupBox12.PerformLayout();
            groupBox13.ResumeLayout(false);
            groupBox13.PerformLayout();
            FSW.ResumeLayout(false);
            tabFswAlgo.ResumeLayout(false);
            tpFsA52.ResumeLayout(false);
            tpFsA52.PerformLayout();
            groupBox18.ResumeLayout(false);
            groupBox18.PerformLayout();
            groupBox17.ResumeLayout(false);
            groupBox17.PerformLayout();
            tpFsSS.ResumeLayout(false);
            tpFsSS.PerformLayout();
            groupBox19.ResumeLayout(false);
            groupBox19.PerformLayout();
            groupBox20.ResumeLayout(false);
            groupBox20.PerformLayout();
            tpFsMD5.ResumeLayout(false);
            tpFsMD5.PerformLayout();
            groupBox21.ResumeLayout(false);
            groupBox21.PerformLayout();
            groupBox15.ResumeLayout(false);
            groupBox15.PerformLayout();
            groupBox16.ResumeLayout(false);
            groupBox16.PerformLayout();
            TCP.ResumeLayout(false);
            groupBox23.ResumeLayout(false);
            groupBox23.PerformLayout();
            tabTcpRcvAlgo.ResumeLayout(false);
            tpTcpRcvA52.ResumeLayout(false);
            tpTcpRcvA52.PerformLayout();
            tpTcpRcvSS.ResumeLayout(false);
            tpTcpRcvSS.PerformLayout();
            Send.ResumeLayout(false);
            Send.PerformLayout();
            tabTcpSendAlgo.ResumeLayout(false);
            tpTcpSendA52.ResumeLayout(false);
            tpTcpSendA52.PerformLayout();
            tpTcpSendSS.ResumeLayout(false);
            tpTcpSendSS.PerformLayout();
            ResumeLayout(false);
        }

        private void label15_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

      
      
        #endregion

        private TabControl tabControl1;
        private TabPage SimpleSubstitution;
        private TabPage A52;
        private TabPage MD5;
        private GroupBox Fajlovi;
        private GroupBox groupBox1;
        private Label label1;
        private TextBox tbSSoutput;
        private TextBox tbSSInput;
        private Label label2;
        private TextBox tbSSKey;
        private Label Kljuc;
        private Button btnSSdecrypt;
        private Button btnEncryptSS;
        private Label label3;
        private TextBox tbSSKljucFajl;
        private Label label4;
        private TextBox tbSSUlazniFajl;
        private TextBox tbSSFolderIzlaznog;
        private Label label5;
        private TextBox tbSSNazivIzlaznog;
        private Label label6;
        private Button btnSSFolderIzlaznog;
        private Button btnSSKljucFajl;
        private Button btnSSUcitajUlazniFajl;
        private GroupBox radioBTN;
        private RadioButton rbtnSSBIN;
        private RadioButton rbtnSSTXT;
        private GroupBox groupBox3;
        private Button btnSSDecryptFile;
        private Button btnSSEncryptFile;
        private GroupBox groupBox2;
        private FolderBrowserDialog fbSSizlaznifajl;
        private GroupBox groupBox6;
        private GroupBox groupBox7;
        private Button btnA52DecryptFile;
        private Button btnA52EncryptFile;
        private GroupBox groupBox8;
        private RadioButton rbtnA52BIN;
        private RadioButton rbtnA52TXT;
        private TextBox tbA52NazivIzlaznog;
        private Label label10;
        private Button btnA52FolderIzlaznog;
        private Button btnA52KljucFajl;
        private Button btnA52UcitajUlazniFajl;
        private TextBox tbA52FolderIzlaznog;
        private Label label11;
        private TextBox tbA52KljucFajl;
        private Label label12;
        private TextBox tbA52UlazniFajl;
        private Label label13;
        private GroupBox groupBox4;
        private GroupBox groupBox5;
        private Button btnA52Decrypt;
        private Button btnA52Encrypt;
        private TextBox txtA52KeyHex;
        private Label label7;
        private TextBox txtA52CipherBase64;
        private TextBox txtA52Plain;
        private Label label8;
        private Label label9;
        private TextBox txtA52Frame;
        private Label label14;
        private Button btnA52FrameFajl;
        private TextBox tbA52FrameFajl;
        private Label label15;
        private FolderBrowserDialog fbA52IzlazniFolder;
        private CheckBox chkA52CTR;
        private TextBox txtA52NonceHex;
        private Label label16;
        private GroupBox groupBox9;
        private GroupBox groupBox10;
        private Button btnA52Md5Compare;
        private Button btnMd5HashFile;
        private GroupBox rbtnTXT;
        private RadioButton rbtnBIN;
        private RadioButton rbtnmd5txt;
        private TextBox tbMd5FileOutputName;
        private Label label17;
        private Button btnMd5BrowseFolder;
        private Button btnWatchStop;
        private Button btnMd5Browse;
        private TextBox tbMd5FileOutput;
        private Label label18;
        private TextBox tbA52KljucFile;
        private Label label19;
        private TextBox tbMd5FileInput;
        private Label label20;
        private GroupBox groupBox12;
        private GroupBox groupBox13;
        private Button btnMd5HashText;
        private TextBox tbMd5TextHash;
        private Button btnTcpStartServer;
        private TextBox tbTcpRcvSSKey;
        private TextBox tbMd5Input;
        private Label label22;
        private Label label23;
        private CheckBox cbMd5Upper;
        private OpenFileDialog ofdMd5;
        private GroupBox groupBox14;
        private CheckBox cbA52UseMD5;
        private GroupBox groupBox11;
        private TextBox tbA52Md5Expected;
        private Label label21;
        private TextBox tbA52Md5Preview;
        private Button btnA52Md5Copy;
        private TabPage FSW;
        private GroupBox groupBox15;
        private Label label24;
        private GroupBox groupBox16;
        private RadioButton rbFsFilterBIN;
        private RadioButton rbFsFilterTXT;
        private TextBox tbWatchOut;
        private TextBox tbWatchIn;
        private Label label26;
        private Label label25;
        private TabControl tabFswAlgo;
        private TabPage tpFsA52;
        private TextBox tbA52FrameFile;
        private Label label27;
        private CheckBox chkA52ctrmode;
        private TabPage tpFsSS;
        private TabPage tpFsMD5;
        private Button btnWatchStart;
        private Button btnFsBrowseOut;
        private Button btnFsBrowseIn;
        private CheckBox chkmd5mode;
        private GroupBox groupBox17;
        private RadioButton rbtna52b;
        private RadioButton rbtna52t;
        private Label label30;
        private TextBox txtA52Nonce;
        private Label label29;
        private Label label28;
        private Button btnA52KljucFile;
        private Button btnA52FrameFile;
        private GroupBox groupBox18;
        private RadioButton rbtnFsA52Decrypt;
        private RadioButton rbtnFsA52Encrypt;
        private Label label31;
        private Label label35;
        private GroupBox groupBox19;
        private RadioButton rbtnFS_SSDec;
        private RadioButton rbtnFS_SSEnc;
        private Label label33;
        private GroupBox groupBox20;
        private RadioButton rbtnFS_SSBIN;
        private RadioButton rbtnFS_SSTXT;
        private Label label34;
        private TextBox tbFS_SSKey;
        private Label label32;
        private Button btnFsMd5Copy;
        private TextBox tbFsMd5Preview;
        private Label label37;
        private GroupBox groupBox21;
        private RadioButton rbtnFS_MD5BIN;
        private Label label36;
        private RadioButton rbtnFS_MD5TXT;
        private CheckBox cbFS_SaveDotMd5;
        private CheckBox cbWatchSubdirs;
        private ListBox lbFsLog;
        private RadioButton rbFsFilterAll;
        private TabPage TCP;
        private GroupBox groupBox23;
        private GroupBox Send;
        private TabControl tabTcpSendAlgo;
        private TabPage tpTcpSendA52;
        private TabPage tpTcpSendSS;
        private TextBox tbTcpSendFile;
        private TextBox tbTcpPort;
        private TextBox tbTcpHost;
        private Label label40;
        private Label label39;
        private Label label38;
        private Button btnTcpA52FrameFile;
        private Label label44;
        private TextBox tbTcpA52Key;
        private TextBox tbTcpA52Nonce;
        private Label label43;
        private TextBox tbTcpA52Frame;
        private Label label41;
        private Button btnTcpA52KeyFile;
        private CheckBox chkTcpA52CTR;
        private Label label42;
        private Button btnTcpSSKeyFile;
        private Label label45;
        private TextBox tbTcpSSKey;
        private Label label46;
        private Button btnTcpBrowseSaveDir;
        private TextBox tbTcpRcvMd5;
        private Label label48;
        private TabControl tabTcpRcvAlgo;
        private TabPage tpTcpRcvA52;
        private Button btnTcpRcvA52Frame;
        private Label label49;
        private TextBox tbTcpRcvA52Key;
        private TextBox tbTcpRcvNonce;
        private Label label50;
        private TextBox tbTcpRcvA52Frame;
        private Label label51;
        private Button btnTcpRcvA52Key;
        private CheckBox chkTcpRcvA52CTR;
        private TabPage tpTcpRcvSS;
        private Button btnTcpRcvSSKey;
        private Label label52;
        private Label label53;
        private TextBox tbTcpSaveDir;
        private TextBox tbTcpRcvPort;
        private Label label54;
        private Label label55;
        private Button btnTcpBrowseSendFile;
        private Button btnTcpCancel;
        private Button btnTcpSend;
        private TextBox tbTcpSendMd5;
        private Label label47;
        private Button btnTcpStopServer;
        private ListBox lbTcpLog;
        private Label label56;
        private Button btnTcpVerifyMd5;
    }
}
