using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proje3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int dev, aa, ba, bb, cb, cc, dc, dd, vize, final, but;

        private void label31_TextChanged(object sender, EventArgs e)
        {
            if (gecmeNotu >= aa) { label33.Text = "AA"; }
            else if (gecmeNotu >= ba) { label33.Text = "BA"; }
            else if (gecmeNotu >= bb) { label33.Text = "BB"; }
            else if (gecmeNotu >= cb) { label33.Text = "CB"; }
            else if (gecmeNotu >= cc) { label33.Text = "CC"; }
            else if (gecmeNotu >= dc) { label33.Text = "DC"; }
            else if (gecmeNotu >= dd) { label33.Text = "DD"; }
            else if (gecmeNotu < dd) { label33.Text = "FF"; }
        }

        private void textBox14_TextChanged(object sender, EventArgs e)
        {
            dev = Convert.ToInt16(textBox14.Text);
            if (dev > 5)
            {
                label33.Text = "F";
            }

        }

        private void textBox13_TextChanged(object sender, EventArgs e)
        {
            but = Convert.ToInt16(textBox13.Text);
            butGetirisi = but / 2;
            label27.Text = butGetirisi.ToString();

            gecmeNotu = vizeGetirisi + butGetirisi;
            label31.Text = gecmeNotu.ToString();
        }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {
            if (textBox12.Text != "")
            {
                final = Convert.ToInt16(textBox12.Text);
                finalGetirisi = final / 2;
                label22.Text = finalGetirisi.ToString();

                gecmeNotu = vizeGetirisi + finalGetirisi;
                label31.Text = gecmeNotu.ToString();
            }
        }

        double gecmeNotu, vizeGetirisi, finalHedef, finalGetirisi, butGetirisi;

        private void textBox11_TextChanged(object sender, EventArgs e)
        {
            if (textBox11.Text != "") {
                vize = Convert.ToInt16(textBox11.Text);
                vizeGetirisi = vize / 2;
                label21.Text = vizeGetirisi.ToString();
                finalHedef = (cc - vizeGetirisi) * 2;
                label25.Text = finalHedef.ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int degisim = Convert.ToInt32(textBox10.Text);
            
            aa -= degisim; textBox1.Text = aa.ToString();
            ba -= degisim; textBox2.Text = ba.ToString();
            bb -= degisim; textBox3.Text = bb.ToString();
            cb -= degisim; textBox4.Text = cb.ToString();
            cc -= degisim; textBox8.Text = cc.ToString();
            dc -= degisim; textBox7.Text = dc.ToString();
            dd -= degisim; textBox6.Text = dd.ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            aa = Convert.ToInt32(label3.Text);
            ba = Convert.ToInt32(label5.Text);
            bb = Convert.ToInt32(label8.Text);
            cb = Convert.ToInt32(label9.Text);
            cc = Convert.ToInt32(label13.Text);
            dc = Convert.ToInt32(label11.Text);
            dd = Convert.ToInt32(label12.Text);
        }
    }
}
