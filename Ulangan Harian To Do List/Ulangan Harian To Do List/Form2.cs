using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ulangan_Harian_To_Do_List
{
    public partial class Form2 : Form
    {
        private Form1 formUtama; 
        public Form2(Form1 f1, int total, int selesai, int belum, List<string> tugasSelesai)
        {
            InitializeComponent();

            formUtama = f1; 

            tbtotal.Text = total.ToString();
            tbselesai.Text = selesai.ToString();
            tbbelom.Text = belum.ToString();

            foreach (string t in tugasSelesai)
            {
                lbtugas.Items.Add(t);
            }
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            formUtama.Show(); 
            this.Close();     
        }
    }
}

