using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proje2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        /*

            double sayi1, sayi2, sonuc, hafiza;
            string islem;

            private void b1_Click(object sender, EventArgs e)
            {
                //tbEkran.Text = 1.ToString();
                //tbEkran.Text = tbEkran.Text + "1";
                //tbEkran.Text += "1";
                //tbEkran.Text += b1.Text;
                tbEkran.Text += (sender as Button).Text;
            }

            private void bArtiEksi_Click(object sender, EventArgs e)
            {
                sayi1 = Convert.ToDouble(tbEkran.Text);
                sayi1 *= -1;
                tbEkran.Text = sayi1.ToString();

                //tbEkran.Text = Convert.ToString(Convert.ToDouble(tbEkran.Text)*-1);
            }

            private void bTemizle_Click(object sender, EventArgs e)
            {
                tbEkran.Text = "";
            }

            private void bHafizaEkle_Click(object sender, EventArgs e)
            {
                hafiza += Convert.ToDouble(tbEkran.Text);
            }

            private void bHafizaCikar_Click(object sender, EventArgs e)
            {
                hafiza -= Convert.ToDouble(tbEkran.Text);
            }

            private void bHafiza_Click(object sender, EventArgs e)
            {
                tbEkran.Text = hafiza.ToString();
            }

            private void bTopla_Click(object sender, EventArgs e)
            {
                sayi1 = Convert.ToDouble(tbEkran.Text);
                tbEkran.Clear();
                islem = (sender as Button).Text;
            }

            private void bEnter_Click(object sender, EventArgs e)
            {
                sayi2 = Convert.ToDouble(tbEkran.Text);

                if (islem == "+") { sonuc = sayi1 + sayi2; }
                else if (islem == "-") { sonuc = sayi1 - sayi2; }
                else if (islem == "*") { sonuc = sayi1 * sayi2; }
                else if (islem == "/") { sonuc = sayi1 / sayi2; }

                tbEkran.Text = sonuc.ToString();
            }
        }*/

        //Kendin yap alanı 
        // işlem hafıza ekleme çıkarma hafızadan alma sayı1 sayı2 

        double sayi1, sayi2, hafiza, sonuc;
        string islem;

        private void b1_Click(object sender, EventArgs e)
        { //Buton 1 e basınca sayıyı yazdırması için 
            tbEkran.Text += (sender as Button).Text; //+= koymak önemli
        }

        private void bArtiEksi_Click(object sender, EventArgs e)
        {
            sayi1 = Convert.ToDouble(tbEkran.Text);
            sayi1 *= -1;
            tbEkran.Text = sayi1.ToString();
        }

        private void bTemizle_Click(object sender, EventArgs e)
        {
            tbEkran.Text = "";
        }

        private void bHafizaEkle_Click(object sender, EventArgs e)
        {
            hafiza += Convert.ToDouble(tbEkran.Text);
        }

        private void bHafizaCikar_Click(object sender, EventArgs e)
        {
            hafiza -= Convert.ToDouble(tbEkran.Text);
        }

        private void bHafiza_Click(object sender, EventArgs e)
        {
            //Hafızayı ekrana yazdır.
            tbEkran.Text = hafiza.ToString();
        }

        private void bTopla_Click(object sender, EventArgs e)
        {
            sayi1 = Convert.ToDouble(tbEkran.Text);
            tbEkran.Clear();
            islem = (sender as Button).Text;
        }

        private void bEnter_Click(object sender, EventArgs e)
        {
            sayi2 = Convert.ToDouble(tbEkran.Text);

            if (islem == "+") { sonuc = sayi1 + sayi2; }
            else if (islem == "-") { sonuc = sayi1 - sayi2; }
            else if (islem == "*") { sonuc = sayi1 * sayi2; }
            else if (islem == "/") { sonuc = sayi1 / sayi2; }

            tbEkran.Text = sonuc.ToString();
        }
    }
}



