namespace Ulangan_Harian_To_Do_List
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
            header = new Label();
            label2 = new Label();
            gbtugas = new GroupBox();
            btnclear = new Button();
            btntambah = new Button();
            cbprioritas = new ComboBox();
            cbkategori = new ComboBox();
            tbtugas = new TextBox();
            label3 = new Label();
            label1 = new Label();
            nama = new Label();
            gblist = new GroupBox();
            cbtugas = new CheckedListBox();
            btnhapus = new Button();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            tbtotal = new TextBox();
            tbselesai = new TextBox();
            tbbelom = new TextBox();
            btnnext = new Button();
            gbtugas.SuspendLayout();
            gblist.SuspendLayout();
            SuspendLayout();
            // 
            // header
            // 
            header.AutoSize = true;
            header.Font = new Font("Qeinsha", 17.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            header.Location = new Point(429, 53);
            header.Name = "header";
            header.Size = new Size(408, 57);
            header.TabIndex = 0;
            header.Text = "TO DO LIST HARIAN";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(423, 85);
            label2.Name = "label2";
            label2.Size = new Size(0, 25);
            label2.TabIndex = 1;
            // 
            // gbtugas
            // 
            gbtugas.Controls.Add(btnclear);
            gbtugas.Controls.Add(btntambah);
            gbtugas.Controls.Add(cbprioritas);
            gbtugas.Controls.Add(cbkategori);
            gbtugas.Controls.Add(tbtugas);
            gbtugas.Controls.Add(label3);
            gbtugas.Controls.Add(label1);
            gbtugas.Controls.Add(nama);
            gbtugas.Font = new Font("Qeinsha", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            gbtugas.Location = new Point(30, 177);
            gbtugas.Name = "gbtugas";
            gbtugas.Size = new Size(521, 363);
            gbtugas.TabIndex = 2;
            gbtugas.TabStop = false;
            gbtugas.Text = "Tambah Tugas";
            // 
            // btnclear
            // 
            btnclear.Font = new Font("Poppins SemiBold", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnclear.Location = new Point(362, 280);
            btnclear.Name = "btnclear";
            btnclear.Size = new Size(109, 42);
            btnclear.TabIndex = 7;
            btnclear.Text = "Clear";
            btnclear.UseVisualStyleBackColor = true;
            // 
            // btntambah
            // 
            btntambah.Font = new Font("Poppins SemiBold", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btntambah.Location = new Point(210, 280);
            btntambah.Name = "btntambah";
            btntambah.Size = new Size(112, 42);
            btntambah.TabIndex = 6;
            btntambah.Text = "Tambah";
            btntambah.UseVisualStyleBackColor = true;
            // 
            // cbprioritas
            // 
            cbprioritas.Font = new Font("Poppins", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbprioritas.FormattingEnabled = true;
            cbprioritas.Items.AddRange(new object[] { "Mendesak", "Biasa", "Santai" });
            cbprioritas.Location = new Point(211, 192);
            cbprioritas.Name = "cbprioritas";
            cbprioritas.Size = new Size(260, 44);
            cbprioritas.TabIndex = 5;
            // 
            // cbkategori
            // 
            cbkategori.Font = new Font("Poppins", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbkategori.FormattingEnabled = true;
            cbkategori.Items.AddRange(new object[] { "Sekolah", "Rumah", "Hobi", "Organisasi", "Lain-lain" });
            cbkategori.Location = new Point(211, 131);
            cbkategori.Name = "cbkategori";
            cbkategori.Size = new Size(260, 44);
            cbkategori.TabIndex = 4;
            // 
            // tbtugas
            // 
            tbtugas.Font = new Font("Poppins", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbtugas.Location = new Point(211, 71);
            tbtugas.Multiline = true;
            tbtugas.Name = "tbtugas";
            tbtugas.PlaceholderText = "your activities";
            tbtugas.Size = new Size(260, 46);
            tbtugas.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Poppins", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(45, 200);
            label3.Name = "label3";
            label3.Size = new Size(103, 36);
            label3.TabIndex = 2;
            label3.Text = "Prioritas";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Poppins", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(45, 139);
            label1.Name = "label1";
            label1.Size = new Size(105, 36);
            label1.TabIndex = 1;
            label1.Text = "Kategori";
            // 
            // nama
            // 
            nama.AutoSize = true;
            nama.Font = new Font("Poppins", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            nama.Location = new Point(45, 81);
            nama.Name = "nama";
            nama.Size = new Size(147, 36);
            nama.TabIndex = 0;
            nama.Text = "Nama Tugas";
            // 
            // gblist
            // 
            gblist.Controls.Add(cbtugas);
            gblist.Controls.Add(btnhapus);
            gblist.Font = new Font("Qeinsha", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            gblist.Location = new Point(573, 177);
            gblist.Name = "gblist";
            gblist.Size = new Size(384, 363);
            gblist.TabIndex = 0;
            gblist.TabStop = false;
            gblist.Text = "Daftar Tugas";
            // 
            // cbtugas
            // 
            cbtugas.BackColor = SystemColors.Window;
            cbtugas.Font = new Font("Poppins SemiBold", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cbtugas.FormattingEnabled = true;
            cbtugas.Location = new Point(16, 59);
            cbtugas.Name = "cbtugas";
            cbtugas.Size = new Size(350, 228);
            cbtugas.TabIndex = 9;
            // 
            // btnhapus
            // 
            btnhapus.Font = new Font("Poppins SemiBold", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnhapus.Location = new Point(199, 304);
            btnhapus.Name = "btnhapus";
            btnhapus.Size = new Size(167, 42);
            btnhapus.TabIndex = 8;
            btnhapus.Text = "Hapus Tugas";
            btnhapus.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Poppins", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(987, 197);
            label4.Name = "label4";
            label4.Size = new Size(136, 36);
            label4.TabIndex = 8;
            label4.Text = "Total Tugas";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Poppins", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(987, 261);
            label5.Name = "label5";
            label5.Size = new Size(88, 36);
            label5.TabIndex = 9;
            label5.Text = "Selesai";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Poppins", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(987, 332);
            label6.Name = "label6";
            label6.Size = new Size(157, 36);
            label6.TabIndex = 10;
            label6.Text = "Belom Selesai";
            // 
            // tbtotal
            // 
            tbtotal.BackColor = Color.White;
            tbtotal.Font = new Font("Poppins", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbtotal.Location = new Point(1189, 194);
            tbtotal.Multiline = true;
            tbtotal.Name = "tbtotal";
            tbtotal.ReadOnly = true;
            tbtotal.Size = new Size(90, 46);
            tbtotal.TabIndex = 8;
            // 
            // tbselesai
            // 
            tbselesai.BackColor = Color.White;
            tbselesai.Font = new Font("Poppins", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbselesai.Location = new Point(1189, 258);
            tbselesai.Multiline = true;
            tbselesai.Name = "tbselesai";
            tbselesai.ReadOnly = true;
            tbselesai.Size = new Size(90, 46);
            tbselesai.TabIndex = 11;
            // 
            // tbbelom
            // 
            tbbelom.BackColor = Color.White;
            tbbelom.Font = new Font("Poppins", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbbelom.Location = new Point(1189, 329);
            tbbelom.Multiline = true;
            tbbelom.Name = "tbbelom";
            tbbelom.ReadOnly = true;
            tbbelom.Size = new Size(90, 46);
            tbbelom.TabIndex = 12;
            // 
            // btnnext
            // 
            btnnext.Font = new Font("Poppins SemiBold", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnnext.Location = new Point(1187, 572);
            btnnext.Name = "btnnext";
            btnnext.Size = new Size(106, 42);
            btnnext.TabIndex = 8;
            btnnext.Text = "Done >";
            btnnext.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1323, 639);
            Controls.Add(btnnext);
            Controls.Add(tbbelom);
            Controls.Add(tbselesai);
            Controls.Add(tbtotal);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(gblist);
            Controls.Add(label4);
            Controls.Add(gbtugas);
            Controls.Add(label2);
            Controls.Add(header);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "𝐓𝐨 𝐃𝐨 𝐋𝐢𝐬𝐭";
            gbtugas.ResumeLayout(false);
            gbtugas.PerformLayout();
            gblist.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label header;
        private Label label2;
        private GroupBox gbtugas;
        private Label nama;
        private TextBox tbtugas;
        private Label label3;
        private Label label1;
        private ComboBox cbprioritas;
        private ComboBox cbkategori;
        private Button btntambah;
        private Button btnclear;
        private TextBox tbtotal;
        private Label label5;
        private Label label6;
        private Panel panel1;
        private GroupBox gblist;
        private Button btnhapus;
        private Label label4;
        private CheckedListBox cbtugas;
        private TextBox tbselesai;
        private TextBox tbbelom;
        private Button btnnext;
    }
}
