using System.Data;

namespace KLINIKK
{
    public partial class Form1 : Form
    {
        int hargaSayap = 7000;
        int hargaDada = 10000;
        int hargaPahaAtas = 10000;
        int hargaPahaBawah = 8000;
        int PaketBolaz = 25000;
        int PaketMidaz = 20000;
        int PaketCLBK = 22000;
        int PaketGeprek = 27000;

        List<string> semuaPesanan = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void checkBox9_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Enabled = false;
            dateTimePicker1.Value = DateTime.Now;
        }

        private void cbSayap_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cbDada_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cbPahaAtas_CheckedChanged(object sender, EventArgs e)
        {


        }

        private void cbPahaBawah_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cbPaketMidaz_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cbPaketCLBK_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cbPaketGeprek_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnHitung_Click(object sender, EventArgs e)
        {
            int total = 0;
            if (cbSayap.Checked)
            {
                int jml = 0;
                int.TryParse(txtJmlSayap.Text, out jml);
                total += hargaSayap * jml;
            }

            if (cbDada.Checked)
            {
                int jml = 0;
                int.TryParse(txtJmlDada.Text, out jml);
                total += hargaDada * jml;
            }

            if (cbPahaAtas.Checked)
            {
                int jml = 0;
                int.TryParse(txtJmlPahaAtas.Text, out jml);
                total += hargaPahaAtas * jml;
            }

            if (cbPahaBawah.Checked)
            {
                int jml = 0;
                int.TryParse(txtJmlPahaBawah.Text, out jml);
                total += hargaPahaBawah * jml;
            }

            if (cbPaketBolaz.Checked)
            {
                int jml = 0;
                int.TryParse(txtJmlBolaz.Text, out jml);
                total += PaketBolaz * jml;
            }

            if (cbPaketMidaz.Checked)
            {
                int jml = 0;
                int.TryParse(txtJmlMidaz.Text, out jml);
                total += PaketMidaz * jml;
            }

            if (cbPaketCLBK.Checked)
            {
                int jml = 0;
                int.TryParse(txtJmlCLBK.Text, out jml);
                total += PaketCLBK * jml;
            }

            if (cbPaketGeprek.Checked)
            {
                int jml = 0;
                int.TryParse(txtJmlGeprek.Text, out jml);
                total += PaketGeprek * jml;
            }

            int diskon = 0;
            if (total >= 100000)
            {
                diskon = (int)(total * 0.10);
            }

            txtSubtotal.Text = total.ToString();
            int totalBayar = total - diskon;

            txtTotalBayar.Text = totalBayar.ToString();
            txtTotalBayar.ReadOnly = true;
            txtUangBayar.Focus();

            txtDiskon.Text = $"{diskon}";

        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            string nama = txtNama.Text;
            string jmlSayap = txtJmlSayap.Text;
            string jmlDada = txtJmlDada.Text;
            string jmlPahaAtas = txtJmlPahaAtas.Text;
            string jmlPahaBawah = txtJmlPahaBawah.Text;
            string jmlPaketBolaz = txtJmlBolaz.Text;
            string jmlPaketMidaz = txtJmlMidaz.Text;
            string jmlPaketCLBK = txtJmlCLBK.Text;
            string jmlPaketGeprek = txtJmlGeprek.Text;
            string pesanan = "";
            int total = 0;

            // Tambahkan harga per menu
            if (cbSayap.Checked)
            {
                pesanan += "Sayap (Rp7000 x " + jmlSayap + "), ";
                total += int.Parse(txtJmlSayap.Text) * 7000;
            }
            if (cbDada.Checked)
            {
                pesanan += "Dada (Rp10000 x " + jmlDada + "), ";
                total += int.Parse(txtJmlDada.Text) * 10000;
            }
            if (cbPahaAtas.Checked)
            {
                pesanan += "Paha Atas (Rp10000 x " + jmlPahaAtas + "), ";
                total += int.Parse(txtJmlPahaAtas.Text) * 10000;
            }
            if (cbPahaBawah.Checked)
            {
                pesanan += "Paha Bawah (Rp8000 x " + jmlPahaBawah + "), ";
                total += int.Parse(txtJmlPahaBawah.Text) * 8000;
            }
            if (cbPaketBolaz.Checked)
            {
                pesanan += "Paket Bolaz (Rp25000 x " + jmlPaketBolaz + "), ";
                total += int.Parse(txtJmlBolaz.Text) * 25000;
            }
            if (cbPaketMidaz.Checked)
            {
                pesanan += "Paket Midaz (Rp20000 x " + jmlPaketMidaz + "), ";
                total += int.Parse(txtJmlMidaz.Text) * 20000;
            }
            if (cbPaketCLBK.Checked)
            {
                pesanan += "Paket CLBK (Rp22000 x " + jmlPaketCLBK + "), ";
                total += int.Parse(txtJmlCLBK.Text) * 22000;
            }
            if (cbPaketGeprek.Checked)
            {
                pesanan += "Paket Geprek (Rp27000 x " + jmlPaketGeprek + "), ";
                total += int.Parse(txtJmlGeprek.Text) * 27000;
            }

            // Hapus koma terakhir
            if (pesanan.EndsWith(", "))
                pesanan = pesanan.Substring(0, pesanan.Length - 2);

            // Hitung diskon otomatis
            int diskon = 0;
            if (total >= 100000)
            {
                diskon = (int)(total * 0.10);
            }
            int totalBayar = total - diskon;


            string metode = rbCash.Checked ? "Tunai" :
                rbQris.Checked ? "QRIS" :
                rbTransfer.Checked ? "Transfer" : "-";

            string dataPesanan = $"Nama: {txtNama.Text} | Pesanan: {pesanan} | Total Bayar: Rp {totalBayar:N0} | Pembayaran: {metode}";
            ListPesanan.Items.Add(dataPesanan);
            semuaPesanan.Add(dataPesanan);

            Bersih();
        }
        private void btnBatal_Click(object sender, EventArgs e)
        {
            cbSayap.Checked = false;
            cbDada.Checked = false;
            cbPahaAtas.Checked = false;
            cbPahaBawah.Checked = false;
            cbPaketBolaz.Checked = false;
            cbPaketMidaz.Checked = false;
            cbPaketCLBK.Checked = false;
            cbPaketGeprek.Checked = false;
            rbQris.Checked = false;
            rbCash.Checked = false;
            rbTransfer.Checked = false;
            ListPesanan.Items.Clear();
            txtSubtotal.Clear();
            txtCari.Clear();
            txtTotalBayar.Clear();
            txtUangBayar.Clear();
            txtUangKembali.Clear();
            txtDiskon.Clear();
            txtJmlBolaz.Clear();
            txtJmlGeprek.Clear();
            txtJmlMidaz.Clear();
            txtJmlCLBK.Clear();
            txtJmlPahaAtas.Clear();
            txtJmlPahaBawah.Clear();
            txtJmlSayap.Clear();
            txtJmlDada.Clear();
            txtNama.Clear();
            dateTimePicker1.Value = DateTime.Now;
            picBarcode.Image = null;
            picBarcode.Visible = false;
        }

        private void Bersih()
        {
            cbSayap.Checked = false;
            cbDada.Checked = false;
            cbPahaAtas.Checked = false;
            cbPahaBawah.Checked = false;
            cbPaketBolaz.Checked = false;
            cbPaketMidaz.Checked = false;
            cbPaketCLBK.Checked = false;
            cbPaketGeprek.Checked = false;
            rbQris.Checked = false;
            rbCash.Checked = false;
            rbTransfer.Checked = false;
            txtSubtotal.Clear();
            txtCari.Clear();
            txtTotalBayar.Clear();
            txtUangBayar.Clear();
            txtUangKembali.Clear();
            txtDiskon.Clear();
            txtJmlBolaz.Clear();
            txtJmlGeprek.Clear();
            txtJmlMidaz.Clear();
            txtJmlCLBK.Clear();
            txtJmlPahaAtas.Clear();
            txtJmlPahaBawah.Clear();
            txtJmlSayap.Clear();
            txtJmlDada.Clear();
            txtNama.Clear();
            dateTimePicker1.Value = DateTime.Now;
            picBarcode.Image = null;
            picBarcode.Visible = false;
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Yakin Keluar?", "Konfirmasi",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question);
            if (result == DialogResult.OK)
            {
                this.Close();
            }
        }

        private void txtUangBayar_TextChanged(object sender, EventArgs e)
        {
            if (txtUangBayar.Text == "" || txtTotalBayar.Text == "")
            {
                txtUangKembali.Text = "";
                return;
            }

            try
            {
                int UangBayar = int.Parse(txtUangBayar.Text);
                int TotalBayar = int.Parse(txtTotalBayar.Text);

                int kembali = UangBayar - TotalBayar;

                txtUangKembali.Text = kembali.ToString();
                txtUangKembali.ReadOnly = true;
            }
            catch
            {
                txtUangKembali.Text = "Input Tidak Valid!";
            }
        }

        private void btnTampil_Click(object sender, EventArgs e)
        {
            string nama = txtNama.Text;
            string tanggal = dateTimePicker1.Value.ToString("dddd, dd MMMM yyyy");
            string jmlSayap = txtJmlSayap.Text;
            string jmlDada = txtJmlDada.Text;
            string jmlPahaAtas = txtJmlPahaAtas.Text;
            string jmlPahaBawah = txtJmlPahaBawah.Text;
            string jmlPaketBolaz = txtJmlBolaz.Text;
            string jmlPaketMidaz = txtJmlMidaz.Text;
            string jmlPaketCLBK = txtJmlCLBK.Text;
            string jmlPaketGeprek = txtJmlGeprek.Text;

            string pesanan = "";
            if (cbSayap.Checked) pesanan += "Sayap - Rp7.000 x " + jmlSayap + "\n";
            if (cbDada.Checked) pesanan += "Dada - Rp10.000 x " + jmlDada + "\n";
            if (cbPahaAtas.Checked) pesanan += "Paha Atas - Rp10.000 x " + jmlPahaAtas + "\n";
            if (cbPahaBawah.Checked) pesanan += "Paha Bawah - Rp8.000 x " + jmlPahaBawah + "\n";
            if (cbPaketBolaz.Checked) pesanan += "Paket Bolaz - Rp25.000 x " + jmlPaketBolaz + "\n";
            if (cbPaketMidaz.Checked) pesanan += "Paket Midaz - Rp20.000 x " + jmlPaketMidaz + "\n";
            if (cbPaketCLBK.Checked) pesanan += "Paket CLBK - Rp22.000 x " + jmlPaketCLBK + "\n";
            if (cbPaketGeprek.Checked) pesanan += "Paket Geprek - Rp27.000 x " + jmlPaketGeprek + "\n";

            if (pesanan == "")
            {
                MessageBox.Show("Pilih menu terlebih dahulu!");
                return;
            }

            string diskon = txtDiskon.Text;
            string totalBayar = txtTotalBayar.Text;
            string uangBayar = txtUangBayar.Text;
            string uangKembali = txtUangKembali.Text;

            string metode = rbCash.Checked ? "Cash" :
                            rbQris.Checked ? "QRIS" :
                            rbTransfer.Checked ? "Transfer" : " ";

            // Buat tampilan struk
            string struk = "=============================\n";
            struk += "      STRUK PEMBELIAN      \n";
            struk += "=============================\n";
            struk += $"Nama Pembeli : {nama}\n";
            struk += $"Tanggal      : {tanggal}\n";
            struk += "-----------------------------\n";
            struk += "Pesanan:\n";
            struk += pesanan;
            struk += "-----------------------------\n";
            struk += $"Diskon       : Rp {diskon}\n";
            struk += $"Total Bayar  : Rp {totalBayar}\n";
            struk += $"Uang Bayar   : Rp {uangBayar}\n";
            struk += $"Uang Kembali : Rp {uangKembali}\n";
            struk += $"Metode Pembayaran : {metode}\n";
            struk += "=============================\n";
            struk += "  Terima Kasih Telah Belanja!\n";
            struk += "=============================\n";

            MessageBox.Show(struk, "Struk Pembayaran");


        }

        private void btnCari_Click(object sender, EventArgs e)
        {
            string keyword = txtCari.Text.ToLower();
            List<string> hasilCari = new List<string>();

            foreach (var item in semuaPesanan)
            {
                if (item.ToLower().Contains("Nama: " + keyword) ||
                    item.ToLower().Contains("Pesanan: " + keyword) ||
                    item.ToLower().Contains(keyword))
                {
                    hasilCari.Add(item);
                }
            }

            ListPesanan.Items.Clear();
            foreach (string hasil in hasilCari)
            {
                ListPesanan.Items.Add(hasil);
            }

            if (hasilCari.Count == 0)
            {
                MessageBox.Show("Tidak ditemukan hasil untuk \"" + txtCari.Text + "\"");
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (ListPesanan.SelectedIndex == -1)
            {
                MessageBox.Show("Pilih data pesanan yang ingin diedit dulu!", "Peringatan",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string nama = txtNama.Text;
            string pesanan = "";
            int total = 0;

            // Hitung ulang pesanan
            if (cbSayap.Checked)
            {
                pesanan += $"Sayap (Rp7000 x{txtJmlSayap.Text}), ";
                total += 7000 * int.Parse(txtJmlSayap.Text);
            }
            if (cbDada.Checked)
            {
                pesanan += $"Dada (Rp10000 x{txtJmlDada.Text}), ";
                total += 10000 * int.Parse(txtJmlDada.Text);
            }
            if (cbPahaAtas.Checked)
            {
                pesanan += $"Paha Atas (Rp10000 x{txtJmlPahaAtas.Text}), ";
                total += 10000 * int.Parse(txtJmlPahaAtas.Text);
            }
            if (cbPahaBawah.Checked)
            {
                pesanan += $"Paha Bawah (Rp8000 x{txtJmlPahaBawah.Text}), ";
                total += 8000 * int.Parse(txtJmlPahaBawah.Text);
            }
            if (cbPaketBolaz.Checked)
            {
                pesanan += $"Paket Bolaz (Rp25000 x{txtJmlBolaz.Text}), ";
                total += 25000 * int.Parse(txtJmlBolaz.Text);
            }
            if (cbPaketMidaz.Checked)
            {
                pesanan += $"Paket Midaz (Rp20000 x{txtJmlMidaz.Text}), ";
                total += 20000 * int.Parse(txtJmlMidaz.Text);
            }
            if (cbPaketCLBK.Checked)
            {
                pesanan += $"Paket CLBK (Rp22000 x{txtJmlCLBK.Text}), ";
                total += 22000 * int.Parse(txtJmlCLBK.Text);
            }
            if (cbPaketGeprek.Checked)
            {
                pesanan += $"Paket Geprek (Rp27000 x{txtJmlGeprek.Text}), ";
                total += 27000 * int.Parse(txtJmlGeprek.Text);
            }

            // Hapus koma terakhir
            if (pesanan.EndsWith(", "))
                pesanan = pesanan.Substring(0, pesanan.Length - 2);

            // Hitung diskon
            int diskon = (total >= 100000) ? (int)(total * 0.10) : 0;
            int totalBayar = total - diskon;

            // Update item ListBox
            string metode = rbCash.Checked ? "Cash" :
                            rbQris.Checked ? "QRIS" :
                            rbTransfer.Checked ? "Transfer" : " ";

            string dataBaru =
                $"Nama: {nama} | Pesanan: {pesanan} | Total Bayar: Rp {totalBayar} | Pembayaran: {metode}";

            ListPesanan.Items[ListPesanan.SelectedIndex] = dataBaru;

            int totalSemua = 0;

            foreach (var x in ListPesanan.Items)
            {
                string t = x.ToString();

                // cari "Total Bayar: Rp"
                int idx = t.IndexOf("Total Bayar: Rp");
                if (idx != -1)
                {
                    string angka = t.Substring(idx + 15).Trim();
                    angka = angka.Replace(".", "").Replace(",", "");
                    if (int.TryParse(angka, out int n))
                        totalSemua += n;
                }
            }

            txtSubtotal.Text = totalSemua.ToString();
            int diskonSemua = (totalSemua >= 100000) ? (int)(totalSemua * 0.1) : 0;
            txtDiskon.Text = diskonSemua.ToString();
            txtTotalBayar.Text = (totalSemua - diskonSemua).ToString();

            MessageBox.Show("Pesanan berhasil diedit!", "Edit", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Bersih();
        }

        private void ListPesanan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ListPesanan.SelectedIndex != -1)
            {
                string item = ListPesanan.SelectedItem.ToString();
                string[] bagian = item.Split('|');

                if (bagian.Length >= 3)
                {
                    // 🧍 Nama
                    txtNama.Text = bagian[0].Replace("Nama:", "").Trim();

                    // 🍗 Pesanan
                    string pesanan = bagian[1].Replace("Pesanan:", "").Trim();

                    // 💰 Total Bayar
                    string totalText = bagian[2].Replace("Total Bayar:", "").Replace("Rp", "").Trim();
                    txtTotalBayar.Text = totalText;

                    string metode = bagian[3].Replace("Pembayaran:", "").Trim();

                    rbCash.Checked = metode.Equals("Tunai", StringComparison.OrdinalIgnoreCase);
                    rbQris.Checked = metode.Equals("QRIS", StringComparison.OrdinalIgnoreCase);
                    rbTransfer.Checked = metode.Equals("Transfer", StringComparison.OrdinalIgnoreCase);

                    // Reset semua centang & jumlah dulu
                    cbSayap.Checked = cbDada.Checked = cbPahaAtas.Checked = cbPahaBawah.Checked =
                    cbPaketBolaz.Checked = cbPaketMidaz.Checked = cbPaketCLBK.Checked = cbPaketGeprek.Checked = false;

                    txtJmlSayap.Text = txtJmlDada.Text = txtJmlPahaAtas.Text = txtJmlPahaBawah.Text =
                    txtJmlBolaz.Text = txtJmlMidaz.Text = txtJmlCLBK.Text = txtJmlGeprek.Text = "";

                    // ✅ Cek dan isi kembali setiap menu berdasarkan teks
                    if (pesanan.Contains("Sayap"))
                    {
                        cbSayap.Checked = true;
                        txtJmlSayap.Text = AmbilJumlah(pesanan, "Sayap");
                    }
                    if (pesanan.Contains("Dada"))
                    {
                        cbDada.Checked = true;
                        txtJmlDada.Text = AmbilJumlah(pesanan, "Dada");
                    }
                    if (pesanan.Contains("Paha Atas"))
                    {
                        cbPahaAtas.Checked = true;
                        txtJmlPahaAtas.Text = AmbilJumlah(pesanan, "Paha Atas");
                    }
                    if (pesanan.Contains("Paha Bawah"))
                    {
                        cbPahaBawah.Checked = true;
                        txtJmlPahaBawah.Text = AmbilJumlah(pesanan, "Paha Bawah");
                    }
                    if (pesanan.Contains("Paket Bolaz"))
                    {
                        cbPaketBolaz.Checked = true;
                        txtJmlBolaz.Text = AmbilJumlah(pesanan, "Paket Bolaz");
                    }
                    if (pesanan.Contains("Paket Midaz"))
                    {
                        cbPaketMidaz.Checked = true;
                        txtJmlMidaz.Text = AmbilJumlah(pesanan, "Paket Midaz");
                    }
                    if (pesanan.Contains("Paket CLBK"))
                    {
                        cbPaketCLBK.Checked = true;
                        txtJmlCLBK.Text = AmbilJumlah(pesanan, "Paket CLBK");
                    }
                    if (pesanan.Contains("Paket Geprek"))
                    {
                        cbPaketGeprek.Checked = true;
                        txtJmlGeprek.Text = AmbilJumlah(pesanan, "Paket Geprek");
                    }
                }
            }
        }
        // Fungsi bantu untuk ambil angka jumlah dari teks (misalnya “Sayap (Rp7000 x2)”)
        private string AmbilJumlah(string teks, string menu)
        {
            int idx = teks.IndexOf(menu);
            if (idx != -1)
            {
                int start = teks.IndexOf('x', idx);
                int end = teks.IndexOf(')', start);
                if (start != -1 && end != -1)
                {
                    string angka = teks.Substring(start + 1, end - start - 1).Trim();
                    return angka;
                }
            }
            return "0";

        }

        private void btnBatalCari_Click(object sender, EventArgs e)
        {
            txtCari.Clear();
            ListPesanan.Items.Clear();

            foreach (string item in semuaPesanan)
            {
                ListPesanan.Items.Add(item);
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            // Pastikan ada item yang dipilih
            if (ListPesanan.SelectedIndex != -1)
            {
                // Konfirmasi sebelum hapus
                DialogResult konfirmasi = MessageBox.Show(
                    "Apakah Anda yakin ingin menghapus pesanan ini?",
                    "Konfirmasi Hapus",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (konfirmasi == DialogResult.Yes)
                {
                    // Hapus dari ListBox
                    int index = ListPesanan.SelectedIndex;
                    string dataDihapus = ListPesanan.SelectedItem.ToString();

                    ListPesanan.Items.RemoveAt(index);

                    // Jika kamu juga menyimpan semua pesanan di List<string> semuaPesanan, hapus juga di sana
                    semuaPesanan.Remove(dataDihapus);

                    MessageBox.Show("Pesanan berhasil dihapus!", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Pilih dulu pesanan yang ingin dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            Bersih();
        }

        private void rbCash_CheckedChanged(object sender, EventArgs e)
        {
            picBarcode.Visible = false;
        }

        private void rbTransfer_CheckedChanged(object sender, EventArgs e)
        {
            picBarcode.Visible = true;
            picBarcode.Image = Properties.Resources.transfer;
            txtUangBayar.ReadOnly = true;
        }

        private void rbQris_CheckedChanged(object sender, EventArgs e)
        {
            picBarcode.Visible = true;
            picBarcode.Image = Properties.Resources.qris;
            txtUangBayar.ReadOnly= true;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void txtJmlSayap_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // blok input alau bukan angka
            }
        }

        private void txtJmlDada_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // blok input alau bukan angka
            }
        }

        private void txtJmlPahaAtas_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtJmlPahaAtas_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // blok input alau bukan angka
            }
        }

        private void txtJmlPahaBawah_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // blok input alau bukan angka
            }
        }

        private void txtJmlBolaz_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // blok input alau bukan angka
            }
        }

        private void txtJmlMidaz_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // blok input alau bukan angka
            }
        }

        private void txtJmlCLBK_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // blok input alau bukan angka
            }
        }

        private void txtJmlGeprek_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // blok input alau bukan angka
            }
        }
    }
}
