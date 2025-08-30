using System;
using System.Windows.Forms;

namespace Ulangan_Harian_To_Do_List
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.Load += Form1_Load;
            btntambah.Click += btntambah_Click;
            btnclear.Click += btnclear_Click;
            btnhapus.Click += btnhapus_Click;
            btnnext.Click += btnnext_Click;
            cbtugas.ItemCheck += cbtugas_ItemCheck;
        }

        private void UpdateStatistik()
        {
            int total = cbtugas.Items.Count;
            int selesai = cbtugas.CheckedItems.Count;
            int belum = total - selesai;

            tbtotal.Text = total.ToString();
            tbselesai.Text = selesai.ToString();
            tbbelom.Text = belum.ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbkategori.Items.Clear();
            cbkategori.Items.AddRange(new string[] { "Sekolah", "Rumah", "Hobi", "Organisasi", "Lain-lain" });

            cbprioritas.Items.Clear();
            cbprioritas.Items.AddRange(new string[] { "Mendesak!", "Biasa", "Santai" });

            tbtotal.ReadOnly = true;
            tbselesai.ReadOnly = true;
            tbbelom.ReadOnly = true;

            UpdateStatistik(); 
        }

        private void btntambah_Click(object sender, EventArgs e)
        {

            if (!string.IsNullOrWhiteSpace(tbtugas.Text))
            {
                string tugasBaru = $"{tbtugas.Text} | {cbkategori.Text} | {cbprioritas.Text}";

                int idx = cbtugas.Items.Add(tugasBaru);
                cbtugas.SetItemChecked(idx, false);

                tbtugas.Clear();
                cbkategori.SelectedIndex = -1;
                cbprioritas.SelectedIndex = -1;

                UpdateStatistik();
            }
            else
            {
                MessageBox.Show("Isi nama tugas dulu!", "Warning",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            tbtugas.Clear();
            cbkategori.SelectedIndex = -1;
            cbprioritas.SelectedIndex = -1;
        }

        private void btnhapus_Click(object sender, EventArgs e)
        {
            if (cbtugas.SelectedIndex != -1)
            {
                cbtugas.Items.RemoveAt(cbtugas.SelectedIndex);
                UpdateStatistik();
            }
            else
            {
                MessageBox.Show("Pilih dulu tugas yang mau dihapus!", "Info",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void cbtugas_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            this.BeginInvoke((Action)UpdateStatistik);
        }

        private void btnnext_Click(object sender, EventArgs e)
        {
            int total = cbtugas.Items.Count;
            int selesai = cbtugas.CheckedItems.Count;
            int belum = total - selesai;

            List<string> selesaiList = new List<string>();
            foreach (var item in cbtugas.CheckedItems)
            {
                selesaiList.Add(item.ToString());
            }

            Form2 f2 = new Form2(this, total, selesai, belum, selesaiList);
            f2.Show();
            this.Hide();
        }


    }
}
