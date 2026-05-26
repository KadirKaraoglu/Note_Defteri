using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Not_defteri
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            Directory.CreateDirectory("Notlar");
            cmbKonuSec.Items.AddRange(new string[] {"General Topics","Mat","Biyology", "Ekonomy"});
            cmbFiltre.Items.AddRange(new string[] { "General Topics", "Mat", "Biyology", "Ekonomy" });
            notlarilistele();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string chosentopic = cmbFiltre.Text;
            if (string.IsNullOrEmpty(chosentopic)){
                MessageBox.Show("Please choose a topic", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            lbNotlar.Items.Clear();
            string[] dosyalar = Directory.GetFiles("Notlar", $"{chosentopic}_*.txt");
            foreach (string s in dosyalar)
            {
                lbNotlar.Items.Add(Path.GetFileNameWithoutExtension(s));

            }
        }

       

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            cmbFiltre.SelectedIndex = -1;
            notlarilistele();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string baslik = txtBaslik.Text.Trim();
            string konu = cmbKonuSec.Text;
            string icerik = rtbIcerik.Text;

            if (string.IsNullOrEmpty(baslik) || string.IsNullOrEmpty(konu) || string.IsNullOrEmpty(icerik)){
                MessageBox.Show("Please fill all field!","Attention", MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }
            string filename = $"Notlar\\{konu}_{baslik}.txt";
            File.WriteAllText(filename, icerik);
            MessageBox.Show("Saved", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            notlarilistele();
        }

        private void notlarilistele()
        {
            lbNotlar.Items.Clear();
            string[] dosyalar = Directory.GetFiles("Notlar", "*.txt");
            foreach (string s in dosyalar)
            {
                lbNotlar.Items.Add(Path.GetFileNameWithoutExtension(s));

            }

        }

        private void lbNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lbNotlar.SelectedItem != null)
            {
                string chosentopic= lbNotlar.SelectedItem.ToString();
                string filepath = $"Notlar\\{chosentopic}.txt";
                if (File.Exists(filepath))
                {
                    string icerik = File.ReadAllText(filepath);
                    rtbIcerik.Text = icerik;
                    string[] parcalar = chosentopic.Split('_');
                    if (parcalar.Length > 1)
                    {
                        cmbKonuSec.Text = parcalar[0];
                        txtBaslik.Text = parcalar[1];
                    }
                }
            }
        }
    }
}
