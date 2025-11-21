namespace KLINIKK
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
            lblNama = new Label();
            lblTgl = new Label();
            lblMenu = new Label();
            lblJumlah = new Label();
            lblDiskon = new Label();
            txtNama = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            cbSayap = new CheckBox();
            cbDada = new CheckBox();
            cbPahaAtas = new CheckBox();
            cbPahaBawah = new CheckBox();
            cbPaketBolaz = new CheckBox();
            cbPaketMidaz = new CheckBox();
            cbPaketCLBK = new CheckBox();
            cbPaketGeprek = new CheckBox();
            btnTambah = new Button();
            btnHitung = new Button();
            btnTampil = new Button();
            btnBatal = new Button();
            btnKeluar = new Button();
            gbDataPesanan = new GroupBox();
            ListPesanan = new ListBox();
            lblTotalBayar = new Label();
            lblMetode = new Label();
            lblUangBayar = new Label();
            lblUangKembali = new Label();
            txtDiskon = new TextBox();
            txtTotalBayar = new TextBox();
            rbCash = new RadioButton();
            rbTransfer = new RadioButton();
            txtUangBayar = new TextBox();
            txtUangKembali = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtJmlSayap = new TextBox();
            txtJmlDada = new TextBox();
            txtJmlPahaAtas = new TextBox();
            txtJmlPahaBawah = new TextBox();
            txtJmlBolaz = new TextBox();
            txtJmlMidaz = new TextBox();
            txtJmlCLBK = new TextBox();
            txtJmlGeprek = new TextBox();
            btnEdit = new Button();
            txtCari = new TextBox();
            btnCari = new Button();
            label9 = new Label();
            txtSubtotal = new TextBox();
            btnBatalCari = new Button();
            label10 = new Label();
            btnHapus = new Button();
            rbQris = new RadioButton();
            picBarcode = new PictureBox();
            gbDataPesanan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBarcode).BeginInit();
            SuspendLayout();
            // 
            // lblNama
            // 
            lblNama.AutoSize = true;
            lblNama.Location = new Point(37, 106);
            lblNama.Name = "lblNama";
            lblNama.Size = new Size(106, 20);
            lblNama.TabIndex = 0;
            lblNama.Text = "Nama Pembeli";
            // 
            // lblTgl
            // 
            lblTgl.AutoSize = true;
            lblTgl.Location = new Point(37, 156);
            lblTgl.Name = "lblTgl";
            lblTgl.Size = new Size(134, 20);
            lblTgl.TabIndex = 1;
            lblTgl.Text = "Tanggal Pembelian";
            lblTgl.Click += label2_Click;
            // 
            // lblMenu
            // 
            lblMenu.AutoSize = true;
            lblMenu.Location = new Point(130, 210);
            lblMenu.Name = "lblMenu";
            lblMenu.Size = new Size(46, 20);
            lblMenu.TabIndex = 2;
            lblMenu.Text = "Menu";
            // 
            // lblJumlah
            // 
            lblJumlah.AutoSize = true;
            lblJumlah.Location = new Point(342, 210);
            lblJumlah.Name = "lblJumlah";
            lblJumlah.Size = new Size(55, 20);
            lblJumlah.TabIndex = 3;
            lblJumlah.Text = "Jumlah";
            // 
            // lblDiskon
            // 
            lblDiskon.AutoSize = true;
            lblDiskon.Location = new Point(508, 440);
            lblDiskon.Name = "lblDiskon";
            lblDiskon.Size = new Size(54, 20);
            lblDiskon.TabIndex = 5;
            lblDiskon.Text = "Diskon";
            // 
            // txtNama
            // 
            txtNama.Location = new Point(201, 102);
            txtNama.Margin = new Padding(3, 2, 3, 2);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(222, 27);
            txtNama.TabIndex = 6;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(201, 150);
            dateTimePicker1.Margin = new Padding(3, 2, 3, 2);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(222, 27);
            dateTimePicker1.TabIndex = 7;
            dateTimePicker1.Value = new DateTime(2025, 11, 18, 0, 0, 0, 0);
            // 
            // cbSayap
            // 
            cbSayap.AutoSize = true;
            cbSayap.Location = new Point(42, 246);
            cbSayap.Margin = new Padding(3, 2, 3, 2);
            cbSayap.Name = "cbSayap";
            cbSayap.Size = new Size(71, 24);
            cbSayap.TabIndex = 8;
            cbSayap.Text = "Sayap";
            cbSayap.UseVisualStyleBackColor = true;
            cbSayap.CheckedChanged += cbSayap_CheckedChanged;
            // 
            // cbDada
            // 
            cbDada.AutoSize = true;
            cbDada.Location = new Point(42, 278);
            cbDada.Margin = new Padding(3, 2, 3, 2);
            cbDada.Name = "cbDada";
            cbDada.Size = new Size(67, 24);
            cbDada.TabIndex = 9;
            cbDada.Text = "Dada";
            cbDada.UseVisualStyleBackColor = true;
            cbDada.CheckedChanged += cbDada_CheckedChanged;
            // 
            // cbPahaAtas
            // 
            cbPahaAtas.AutoSize = true;
            cbPahaAtas.Location = new Point(42, 314);
            cbPahaAtas.Margin = new Padding(3, 2, 3, 2);
            cbPahaAtas.Name = "cbPahaAtas";
            cbPahaAtas.Size = new Size(95, 24);
            cbPahaAtas.TabIndex = 10;
            cbPahaAtas.Text = "Paha Atas";
            cbPahaAtas.UseVisualStyleBackColor = true;
            cbPahaAtas.CheckedChanged += cbPahaAtas_CheckedChanged;
            // 
            // cbPahaBawah
            // 
            cbPahaBawah.AutoSize = true;
            cbPahaBawah.Location = new Point(42, 350);
            cbPahaBawah.Margin = new Padding(3, 2, 3, 2);
            cbPahaBawah.Name = "cbPahaBawah";
            cbPahaBawah.Size = new Size(110, 24);
            cbPahaBawah.TabIndex = 11;
            cbPahaBawah.Text = "Paha Bawah";
            cbPahaBawah.UseVisualStyleBackColor = true;
            cbPahaBawah.CheckedChanged += cbPahaBawah_CheckedChanged;
            // 
            // cbPaketBolaz
            // 
            cbPaketBolaz.AutoSize = true;
            cbPaketBolaz.Location = new Point(42, 386);
            cbPaketBolaz.Margin = new Padding(3, 2, 3, 2);
            cbPaketBolaz.Name = "cbPaketBolaz";
            cbPaketBolaz.Size = new Size(107, 24);
            cbPaketBolaz.TabIndex = 16;
            cbPaketBolaz.Text = "Paket Bolaz";
            cbPaketBolaz.UseVisualStyleBackColor = true;
            cbPaketBolaz.CheckedChanged += checkBox9_CheckedChanged;
            // 
            // cbPaketMidaz
            // 
            cbPaketMidaz.AutoSize = true;
            cbPaketMidaz.Location = new Point(42, 422);
            cbPaketMidaz.Margin = new Padding(3, 2, 3, 2);
            cbPaketMidaz.Name = "cbPaketMidaz";
            cbPaketMidaz.Size = new Size(111, 24);
            cbPaketMidaz.TabIndex = 17;
            cbPaketMidaz.Text = "Paket Midaz";
            cbPaketMidaz.UseVisualStyleBackColor = true;
            cbPaketMidaz.CheckedChanged += cbPaketMidaz_CheckedChanged;
            // 
            // cbPaketCLBK
            // 
            cbPaketCLBK.AutoSize = true;
            cbPaketCLBK.Location = new Point(42, 456);
            cbPaketCLBK.Margin = new Padding(3, 2, 3, 2);
            cbPaketCLBK.Name = "cbPaketCLBK";
            cbPaketCLBK.Size = new Size(104, 24);
            cbPaketCLBK.TabIndex = 18;
            cbPaketCLBK.Text = "Paket CLBK";
            cbPaketCLBK.UseVisualStyleBackColor = true;
            cbPaketCLBK.CheckedChanged += cbPaketCLBK_CheckedChanged;
            // 
            // cbPaketGeprek
            // 
            cbPaketGeprek.AutoSize = true;
            cbPaketGeprek.Location = new Point(42, 494);
            cbPaketGeprek.Margin = new Padding(3, 2, 3, 2);
            cbPaketGeprek.Name = "cbPaketGeprek";
            cbPaketGeprek.Size = new Size(117, 24);
            cbPaketGeprek.TabIndex = 19;
            cbPaketGeprek.Text = "Paket Geprek";
            cbPaketGeprek.UseVisualStyleBackColor = true;
            cbPaketGeprek.CheckedChanged += cbPaketGeprek_CheckedChanged;
            // 
            // btnTambah
            // 
            btnTambah.BackColor = SystemColors.GradientInactiveCaption;
            btnTambah.Location = new Point(604, 669);
            btnTambah.Margin = new Padding(3, 2, 3, 2);
            btnTambah.Name = "btnTambah";
            btnTambah.Size = new Size(77, 44);
            btnTambah.TabIndex = 22;
            btnTambah.Text = "Tambah";
            btnTambah.UseVisualStyleBackColor = false;
            btnTambah.Click += btnTambah_Click;
            // 
            // btnHitung
            // 
            btnHitung.BackColor = SystemColors.GradientInactiveCaption;
            btnHitung.Location = new Point(45, 542);
            btnHitung.Margin = new Padding(3, 2, 3, 2);
            btnHitung.Name = "btnHitung";
            btnHitung.Size = new Size(114, 44);
            btnHitung.TabIndex = 23;
            btnHitung.Text = "Hitung";
            btnHitung.UseVisualStyleBackColor = false;
            btnHitung.Click += btnHitung_Click;
            // 
            // btnTampil
            // 
            btnTampil.BackColor = SystemColors.GradientInactiveCaption;
            btnTampil.Location = new Point(512, 669);
            btnTampil.Margin = new Padding(3, 2, 3, 2);
            btnTampil.Name = "btnTampil";
            btnTampil.Size = new Size(75, 44);
            btnTampil.TabIndex = 24;
            btnTampil.Text = "Tampil";
            btnTampil.UseVisualStyleBackColor = false;
            btnTampil.Click += btnTampil_Click;
            // 
            // btnBatal
            // 
            btnBatal.BackColor = SystemColors.GradientInactiveCaption;
            btnBatal.Location = new Point(248, 542);
            btnBatal.Margin = new Padding(3, 2, 3, 2);
            btnBatal.Name = "btnBatal";
            btnBatal.Size = new Size(75, 44);
            btnBatal.TabIndex = 25;
            btnBatal.Text = "Batal";
            btnBatal.UseVisualStyleBackColor = false;
            btnBatal.Click += btnBatal_Click;
            // 
            // btnKeluar
            // 
            btnKeluar.BackColor = SystemColors.GradientInactiveCaption;
            btnKeluar.Location = new Point(343, 542);
            btnKeluar.Margin = new Padding(3, 2, 3, 2);
            btnKeluar.Name = "btnKeluar";
            btnKeluar.Size = new Size(75, 44);
            btnKeluar.TabIndex = 26;
            btnKeluar.Text = "Keluar";
            btnKeluar.UseVisualStyleBackColor = false;
            btnKeluar.Click += btnKeluar_Click;
            // 
            // gbDataPesanan
            // 
            gbDataPesanan.Controls.Add(ListPesanan);
            gbDataPesanan.Location = new Point(512, 156);
            gbDataPesanan.Margin = new Padding(3, 2, 3, 2);
            gbDataPesanan.Name = "gbDataPesanan";
            gbDataPesanan.Padding = new Padding(3, 2, 3, 2);
            gbDataPesanan.Size = new Size(613, 216);
            gbDataPesanan.TabIndex = 27;
            gbDataPesanan.TabStop = false;
            gbDataPesanan.Text = "Data Pesanan";
            // 
            // ListPesanan
            // 
            ListPesanan.FormattingEnabled = true;
            ListPesanan.HorizontalScrollbar = true;
            ListPesanan.Location = new Point(21, 34);
            ListPesanan.Margin = new Padding(3, 2, 3, 2);
            ListPesanan.Name = "ListPesanan";
            ListPesanan.Size = new Size(571, 164);
            ListPesanan.TabIndex = 0;
            ListPesanan.SelectedIndexChanged += ListPesanan_SelectedIndexChanged;
            // 
            // lblTotalBayar
            // 
            lblTotalBayar.AutoSize = true;
            lblTotalBayar.Location = new Point(508, 484);
            lblTotalBayar.Name = "lblTotalBayar";
            lblTotalBayar.Size = new Size(83, 20);
            lblTotalBayar.TabIndex = 28;
            lblTotalBayar.Text = "Total Bayar";
            // 
            // lblMetode
            // 
            lblMetode.AutoSize = true;
            lblMetode.Location = new Point(506, 531);
            lblMetode.Name = "lblMetode";
            lblMetode.Size = new Size(146, 20);
            lblMetode.TabIndex = 29;
            lblMetode.Text = "Metode Pembayaran";
            // 
            // lblUangBayar
            // 
            lblUangBayar.AutoSize = true;
            lblUangBayar.Location = new Point(509, 576);
            lblUangBayar.Name = "lblUangBayar";
            lblUangBayar.Size = new Size(85, 20);
            lblUangBayar.TabIndex = 30;
            lblUangBayar.Text = "Uang Bayar";
            // 
            // lblUangKembali
            // 
            lblUangKembali.AutoSize = true;
            lblUangKembali.Location = new Point(509, 624);
            lblUangKembali.Name = "lblUangKembali";
            lblUangKembali.Size = new Size(103, 20);
            lblUangKembali.TabIndex = 32;
            lblUangKembali.Text = "Uang Kembali";
            // 
            // txtDiskon
            // 
            txtDiskon.Location = new Point(672, 440);
            txtDiskon.Margin = new Padding(3, 2, 3, 2);
            txtDiskon.Name = "txtDiskon";
            txtDiskon.Size = new Size(110, 27);
            txtDiskon.TabIndex = 33;
            // 
            // txtTotalBayar
            // 
            txtTotalBayar.Location = new Point(672, 482);
            txtTotalBayar.Margin = new Padding(3, 2, 3, 2);
            txtTotalBayar.Name = "txtTotalBayar";
            txtTotalBayar.Size = new Size(110, 27);
            txtTotalBayar.TabIndex = 34;
            // 
            // rbCash
            // 
            rbCash.AutoSize = true;
            rbCash.Location = new Point(672, 531);
            rbCash.Margin = new Padding(3, 2, 3, 2);
            rbCash.Name = "rbCash";
            rbCash.Size = new Size(61, 24);
            rbCash.TabIndex = 35;
            rbCash.TabStop = true;
            rbCash.Text = "Cash";
            rbCash.UseVisualStyleBackColor = true;
            rbCash.CheckedChanged += rbCash_CheckedChanged;
            // 
            // rbTransfer
            // 
            rbTransfer.AutoSize = true;
            rbTransfer.Location = new Point(738, 531);
            rbTransfer.Margin = new Padding(3, 2, 3, 2);
            rbTransfer.Name = "rbTransfer";
            rbTransfer.Size = new Size(82, 24);
            rbTransfer.TabIndex = 36;
            rbTransfer.TabStop = true;
            rbTransfer.Text = "Transfer";
            rbTransfer.UseVisualStyleBackColor = true;
            rbTransfer.CheckedChanged += rbTransfer_CheckedChanged;
            // 
            // txtUangBayar
            // 
            txtUangBayar.Location = new Point(672, 572);
            txtUangBayar.Margin = new Padding(3, 2, 3, 2);
            txtUangBayar.Name = "txtUangBayar";
            txtUangBayar.Size = new Size(110, 27);
            txtUangBayar.TabIndex = 37;
            txtUangBayar.TextChanged += txtUangBayar_TextChanged;
            // 
            // txtUangKembali
            // 
            txtUangKembali.Location = new Point(672, 620);
            txtUangKembali.Margin = new Padding(3, 2, 3, 2);
            txtUangKembali.Name = "txtUangKembali";
            txtUangKembali.Size = new Size(110, 27);
            txtUangKembali.TabIndex = 38;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(174, 247);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(66, 20);
            label1.TabIndex = 39;
            label1.Text = "Rp. 7000";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(174, 279);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(74, 20);
            label2.TabIndex = 40;
            label2.Text = "Rp. 10000";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(174, 315);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(74, 20);
            label3.TabIndex = 41;
            label3.Text = "Rp. 10000";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(174, 352);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(66, 20);
            label4.TabIndex = 42;
            label4.Text = "Rp. 8000";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(174, 390);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(74, 20);
            label5.TabIndex = 43;
            label5.Text = "Rp. 25000";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(174, 422);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(74, 20);
            label6.TabIndex = 44;
            label6.Text = "Rp. 20000";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(174, 456);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(74, 20);
            label7.TabIndex = 45;
            label7.Text = "Rp. 22000";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(174, 494);
            label8.Margin = new Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.Size = new Size(74, 20);
            label8.TabIndex = 46;
            label8.Text = "Rp. 27000";
            label8.Click += label8_Click;
            // 
            // txtJmlSayap
            // 
            txtJmlSayap.Location = new Point(311, 246);
            txtJmlSayap.Margin = new Padding(2);
            txtJmlSayap.Name = "txtJmlSayap";
            txtJmlSayap.Size = new Size(110, 27);
            txtJmlSayap.TabIndex = 47;
            txtJmlSayap.KeyPress += txtJmlSayap_KeyPress;
            // 
            // txtJmlDada
            // 
            txtJmlDada.Location = new Point(311, 282);
            txtJmlDada.Margin = new Padding(2);
            txtJmlDada.Name = "txtJmlDada";
            txtJmlDada.Size = new Size(110, 27);
            txtJmlDada.TabIndex = 48;
            txtJmlDada.KeyPress += txtJmlDada_KeyPress;
            // 
            // txtJmlPahaAtas
            // 
            txtJmlPahaAtas.Location = new Point(311, 316);
            txtJmlPahaAtas.Margin = new Padding(2);
            txtJmlPahaAtas.Name = "txtJmlPahaAtas";
            txtJmlPahaAtas.Size = new Size(110, 27);
            txtJmlPahaAtas.TabIndex = 49;
            txtJmlPahaAtas.TextChanged += txtJmlPahaAtas_TextChanged;
            txtJmlPahaAtas.KeyPress += txtJmlPahaAtas_KeyPress;
            // 
            // txtJmlPahaBawah
            // 
            txtJmlPahaBawah.Location = new Point(311, 350);
            txtJmlPahaBawah.Margin = new Padding(2);
            txtJmlPahaBawah.Name = "txtJmlPahaBawah";
            txtJmlPahaBawah.Size = new Size(110, 27);
            txtJmlPahaBawah.TabIndex = 50;
            txtJmlPahaBawah.KeyPress += txtJmlPahaBawah_KeyPress;
            // 
            // txtJmlBolaz
            // 
            txtJmlBolaz.Location = new Point(311, 386);
            txtJmlBolaz.Margin = new Padding(2);
            txtJmlBolaz.Name = "txtJmlBolaz";
            txtJmlBolaz.Size = new Size(110, 27);
            txtJmlBolaz.TabIndex = 51;
            txtJmlBolaz.KeyPress += txtJmlBolaz_KeyPress;
            // 
            // txtJmlMidaz
            // 
            txtJmlMidaz.Location = new Point(311, 422);
            txtJmlMidaz.Margin = new Padding(2);
            txtJmlMidaz.Name = "txtJmlMidaz";
            txtJmlMidaz.Size = new Size(110, 27);
            txtJmlMidaz.TabIndex = 52;
            txtJmlMidaz.KeyPress += txtJmlMidaz_KeyPress;
            // 
            // txtJmlCLBK
            // 
            txtJmlCLBK.Location = new Point(311, 456);
            txtJmlCLBK.Margin = new Padding(2);
            txtJmlCLBK.Name = "txtJmlCLBK";
            txtJmlCLBK.Size = new Size(110, 27);
            txtJmlCLBK.TabIndex = 53;
            txtJmlCLBK.KeyPress += txtJmlCLBK_KeyPress;
            // 
            // txtJmlGeprek
            // 
            txtJmlGeprek.Location = new Point(311, 494);
            txtJmlGeprek.Margin = new Padding(2);
            txtJmlGeprek.Name = "txtJmlGeprek";
            txtJmlGeprek.Size = new Size(110, 27);
            txtJmlGeprek.TabIndex = 54;
            txtJmlGeprek.KeyPress += txtJmlGeprek_KeyPress;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = SystemColors.GradientInactiveCaption;
            btnEdit.Location = new Point(707, 669);
            btnEdit.Margin = new Padding(3, 2, 3, 2);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(74, 44);
            btnEdit.TabIndex = 55;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // txtCari
            // 
            txtCari.Location = new Point(510, 102);
            txtCari.Margin = new Padding(3, 2, 3, 2);
            txtCari.Name = "txtCari";
            txtCari.Size = new Size(273, 27);
            txtCari.TabIndex = 56;
            // 
            // btnCari
            // 
            btnCari.BackColor = SystemColors.GradientInactiveCaption;
            btnCari.ForeColor = SystemColors.ControlText;
            btnCari.Location = new Point(799, 102);
            btnCari.Margin = new Padding(3, 2, 3, 2);
            btnCari.Name = "btnCari";
            btnCari.Size = new Size(58, 30);
            btnCari.TabIndex = 57;
            btnCari.Text = "Cari";
            btnCari.UseVisualStyleBackColor = false;
            btnCari.Click += btnCari_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(509, 396);
            label9.Name = "label9";
            label9.Size = new Size(65, 20);
            label9.TabIndex = 58;
            label9.Text = "Subtotal";
            // 
            // txtSubtotal
            // 
            txtSubtotal.Location = new Point(672, 396);
            txtSubtotal.Margin = new Padding(3, 4, 3, 4);
            txtSubtotal.Name = "txtSubtotal";
            txtSubtotal.Size = new Size(109, 27);
            txtSubtotal.TabIndex = 59;
            // 
            // btnBatalCari
            // 
            btnBatalCari.BackColor = SystemColors.GradientInactiveCaption;
            btnBatalCari.Location = new Point(864, 102);
            btnBatalCari.Margin = new Padding(2);
            btnBatalCari.Name = "btnBatalCari";
            btnBatalCari.Size = new Size(82, 30);
            btnBatalCari.TabIndex = 60;
            btnBatalCari.Text = "Batal Cari";
            btnBatalCari.UseVisualStyleBackColor = false;
            btnBatalCari.Click += btnBatalCari_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Times New Roman", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.ActiveCaption;
            label10.Location = new Point(311, 28);
            label10.Name = "label10";
            label10.Size = new Size(352, 42);
            label10.TabIndex = 61;
            label10.Text = "DAPOER SI MANIS";
            // 
            // btnHapus
            // 
            btnHapus.BackColor = SystemColors.GradientInactiveCaption;
            btnHapus.Location = new Point(799, 669);
            btnHapus.Margin = new Padding(3, 2, 3, 2);
            btnHapus.Name = "btnHapus";
            btnHapus.Size = new Size(80, 44);
            btnHapus.TabIndex = 62;
            btnHapus.Text = "Hapus";
            btnHapus.UseVisualStyleBackColor = false;
            btnHapus.Click += btnHapus_Click;
            // 
            // rbQris
            // 
            rbQris.AutoSize = true;
            rbQris.Location = new Point(823, 531);
            rbQris.Margin = new Padding(3, 4, 3, 4);
            rbQris.Name = "rbQris";
            rbQris.Size = new Size(56, 24);
            rbQris.TabIndex = 63;
            rbQris.TabStop = true;
            rbQris.Text = "Qris";
            rbQris.UseVisualStyleBackColor = true;
            rbQris.CheckedChanged += rbQris_CheckedChanged;
            // 
            // picBarcode
            // 
            picBarcode.Location = new Point(900, 396);
            picBarcode.Margin = new Padding(3, 4, 3, 4);
            picBarcode.Name = "picBarcode";
            picBarcode.Size = new Size(225, 248);
            picBarcode.SizeMode = PictureBoxSizeMode.Zoom;
            picBarcode.TabIndex = 64;
            picBarcode.TabStop = false;
            picBarcode.Visible = false;
            picBarcode.Click += pictureBox1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Linen;
            ClientSize = new Size(1256, 754);
            Controls.Add(picBarcode);
            Controls.Add(rbQris);
            Controls.Add(btnHapus);
            Controls.Add(label10);
            Controls.Add(btnBatalCari);
            Controls.Add(btnEdit);
            Controls.Add(txtSubtotal);
            Controls.Add(label9);
            Controls.Add(btnCari);
            Controls.Add(txtCari);
            Controls.Add(txtJmlGeprek);
            Controls.Add(txtJmlCLBK);
            Controls.Add(txtJmlMidaz);
            Controls.Add(txtJmlBolaz);
            Controls.Add(txtJmlPahaBawah);
            Controls.Add(txtJmlPahaAtas);
            Controls.Add(txtJmlDada);
            Controls.Add(txtJmlSayap);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtUangKembali);
            Controls.Add(txtUangBayar);
            Controls.Add(rbTransfer);
            Controls.Add(rbCash);
            Controls.Add(txtTotalBayar);
            Controls.Add(txtDiskon);
            Controls.Add(lblUangKembali);
            Controls.Add(lblUangBayar);
            Controls.Add(lblMetode);
            Controls.Add(lblTotalBayar);
            Controls.Add(gbDataPesanan);
            Controls.Add(btnKeluar);
            Controls.Add(btnBatal);
            Controls.Add(btnTampil);
            Controls.Add(btnHitung);
            Controls.Add(btnTambah);
            Controls.Add(cbPaketGeprek);
            Controls.Add(cbPaketCLBK);
            Controls.Add(cbPaketMidaz);
            Controls.Add(cbPaketBolaz);
            Controls.Add(cbPahaBawah);
            Controls.Add(cbPahaAtas);
            Controls.Add(cbDada);
            Controls.Add(cbSayap);
            Controls.Add(dateTimePicker1);
            Controls.Add(txtNama);
            Controls.Add(lblDiskon);
            Controls.Add(lblJumlah);
            Controls.Add(lblMenu);
            Controls.Add(lblTgl);
            Controls.Add(lblNama);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "+";
            Load += Form1_Load;
            gbDataPesanan.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picBarcode).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNama;
        private Label lblTgl;
        private Label lblMenu;
        private Label lblJumlah;
        private Label lblDiskon;
        private TextBox txtNama;
        private DateTimePicker dateTimePicker1;
        private CheckBox cbSayap;
        private CheckBox cbDada;
        private CheckBox cbPahaAtas;
        private CheckBox cbPahaBawah;
        private CheckBox cbPaketBolaz;
        private CheckBox cbPaketMidaz;
        private CheckBox cbPaketCLBK;
        private CheckBox cbPaketGeprek;
        private Button btnTambah;
        private Button btnHitung;
        private Button btnTampil;
        private Button btnBatal;
        private Button btnKeluar;
        private GroupBox gbDataPesanan;
        private ListBox ListPesanan;
        private Label lblTotalBayar;
        private Label lblMetode;
        private Label lblUangBayar;
        private Label lblUangKembali;
        private TextBox txtDiskon;
        private TextBox txtTotalBayar;
        private RadioButton rbCash;
        private RadioButton rbTransfer;
        private TextBox txtUangBayar;
        private TextBox txtUangKembali;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtJmlSayap;
        private TextBox txtJmlDada;
        private TextBox txtJmlPahaAtas;
        private TextBox txtJmlPahaBawah;
        private TextBox txtJmlBolaz;
        private TextBox txtJmlMidaz;
        private TextBox txtJmlCLBK;
        private TextBox txtJmlGeprek;
        private Button btnEdit;
        private TextBox txtCari;
        private Button btnCari;
        private Label label9;
        private TextBox txtSubtotal;
        private Button btnBatalCari;
        private Label label10;
        private Button btnHapus;
        private RadioButton rbQris;
        private PictureBox picBarcode;
    }
}
