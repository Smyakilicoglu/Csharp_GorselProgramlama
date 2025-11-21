using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proje4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public static string oyuncu1, oyuncu2;
        private void button1_Click(object sender, EventArgs e)
        {         
            oyuncu1 = textBox1.Text;
            oyuncu2 = textBox2.Text;
            if ((oyuncu1 != "") && (oyuncu2!=""))
            {

                Form2 oyun = new Form2();
                oyun.Show();
                this.Hide();
            }
        }


    //Buraya yaz
    }
}
