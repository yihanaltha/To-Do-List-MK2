namespace Ulangan_Harian_To_Do_List
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            header = new Label();
            gbrekap = new GroupBox();
            lbtugas = new ListBox();
            tbbelom = new TextBox();
            tbselesai = new TextBox();
            label4 = new Label();
            tbtotal = new TextBox();
            label5 = new Label();
            label6 = new Label();
            btnback = new Button();
            tugs = new Label();
            gbrekap.SuspendLayout();
            SuspendLayout();
            // 
            // header
            // 
            header.AutoSize = true;
            header.Font = new Font("Qeinsha", 17.9999981F, FontStyle.Bold, GraphicsUnit.Point, 0);
            header.Location = new Point(539, 53);
            header.Name = "header";
            header.Size = new Size(290, 57);
            header.TabIndex = 1;
            header.Text = "REKAP AKHIR";
            // 
            // gbrekap
            // 
            gbrekap.Controls.Add(tugs);
            gbrekap.Controls.Add(lbtugas);
            gbrekap.Controls.Add(tbbelom);
            gbrekap.Controls.Add(tbselesai);
            gbrekap.Controls.Add(label4);
            gbrekap.Controls.Add(tbtotal);
            gbrekap.Controls.Add(label5);
            gbrekap.Controls.Add(label6);
            gbrekap.Font = new Font("Qeinsha", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            gbrekap.Location = new Point(253, 159);
            gbrekap.Name = "gbrekap";
            gbrekap.Size = new Size(835, 391);
            gbrekap.TabIndex = 2;
            gbrekap.TabStop = false;
            gbrekap.Text = "Rekap Tugas";
            // 
            // lbtugas
            // 
            lbtugas.Font = new Font("Poppins SemiBold", 10F, FontStyle.Bold);
            lbtugas.FormattingEnabled = true;
            lbtugas.ItemHeight = 36;
            lbtugas.Location = new Point(417, 93);
            lbtugas.Name = "lbtugas";
            lbtugas.Size = new Size(375, 256);
            lbtugas.TabIndex = 19;
            // 
            // tbbelom
            // 
            tbbelom.BackColor = Color.White;
            tbbelom.Font = new Font("Poppins", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbbelom.Location = new Point(246, 225);
            tbbelom.Multiline = true;
            tbbelom.Name = "tbbelom";
            tbbelom.ReadOnly = true;
            tbbelom.Size = new Size(90, 46);
            tbbelom.TabIndex = 18;
            // 
            // tbselesai
            // 
            tbselesai.BackColor = Color.White;
            tbselesai.Font = new Font("Poppins", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbselesai.Location = new Point(246, 154);
            tbselesai.Multiline = true;
            tbselesai.Name = "tbselesai";
            tbselesai.ReadOnly = true;
            tbselesai.Size = new Size(90, 46);
            tbselesai.TabIndex = 17;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Poppins", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(44, 93);
            label4.Name = "label4";
            label4.Size = new Size(136, 36);
            label4.TabIndex = 14;
            label4.Text = "Total Tugas";
            // 
            // tbtotal
            // 
            tbtotal.BackColor = Color.White;
            tbtotal.Font = new Font("Poppins", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbtotal.Location = new Point(246, 90);
            tbtotal.Multiline = true;
            tbtotal.Name = "tbtotal";
            tbtotal.ReadOnly = true;
            tbtotal.Size = new Size(90, 46);
            tbtotal.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Poppins", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(44, 157);
            label5.Name = "label5";
            label5.Size = new Size(88, 36);
            label5.TabIndex = 15;
            label5.Text = "Selesai";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Poppins", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(44, 228);
            label6.Name = "label6";
            label6.Size = new Size(157, 36);
            label6.TabIndex = 16;
            label6.Text = "Belom Selesai";
            // 
            // btnback
            // 
            btnback.Font = new Font("Poppins SemiBold", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnback.Location = new Point(1187, 572);
            btnback.Name = "btnback";
            btnback.Size = new Size(106, 42);
            btnback.TabIndex = 9;
            btnback.Text = "< Back";
            btnback.UseVisualStyleBackColor = true;
            // 
            // tugs
            // 
            tugs.AutoSize = true;
            tugs.Font = new Font("Qeinsha", 12F, FontStyle.Bold);
            tugs.Location = new Point(474, 42);
            tugs.Name = "tugs";
            tugs.Size = new Size(268, 38);
            tugs.TabIndex = 20;
            tugs.Text = "Tugas Terselesaikan";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1323, 639);
            Controls.Add(btnback);
            Controls.Add(gbrekap);
            Controls.Add(header);
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "𝐓𝐨 𝐃𝐨 𝐋𝐢𝐬𝐭 𝐑𝐞𝐜𝐚𝐩";
            gbrekap.ResumeLayout(false);
            gbrekap.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label header;
        private GroupBox gbrekap;
        private ListBox lbtugas;
        private TextBox tbbelom;
        private TextBox tbselesai;
        private Label label4;
        private TextBox tbtotal;
        private Label label5;
        private Label label6;
        private Button btnback;
        private Label tugs;
    }
}