using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        kart[] kartlar;
        kart kart1, kart2;
        int denemeSayisi;
        int acikKartSayisi=0;
        int rasgeleSayi;
        int resimNo, bulunan=0;
        Random rasgele = new Random();
        List<int> listem=new List<int>();
        private void Form1_Load(object sender, EventArgs e)
        {

            for(int i = 0; i < 6; i++)
            {
                listem.Add(i);
                listem.Add(i);
                
            }


            kartlar = new kart[12];
            for (int satirNo = 0; satirNo < 3; satirNo++)
            {
                for (int sutunNo = 0; sutunNo < 4; sutunNo++)
                {
                    rasgeleSayi = rasgele.Next(listem.Count-1);
                    resimNo = listem[rasgeleSayi];
                    //MessageBox.Show(rasgeleSayi.ToString()+" "+ resimNo.ToString());
                    int kartNo = satirNo * 4 + sutunNo;
                    kartlar[kartNo] = new kart(resimNo);
                    kartlar[kartNo].Parent = this;
                    kartlar[kartNo].SizeMode = PictureBoxSizeMode.StretchImage;
                    kartlar[kartNo].Size = new Size(100, 100);
                    kartlar[kartNo].Location = new Point(satirNo*110 +100, sutunNo*110+ 100);
                    kartlar[kartNo].Click += kartTiklandi;
                    //MessageBox.Show(resimNo.ToString());
                    listem.RemoveAt(rasgeleSayi);
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            kart1.cevir();
            kart2.cevir();
            kart1.Enabled = true;
            kart2.Enabled = true;
            timer1.Enabled = false;
        }

        public void kartTiklandi(object sender, EventArgs e)
        {
            if (acikKartSayisi < 2)
            {
                (sender as kart).cevir();
                (sender as kart).Enabled = false;
                denemeSayisi++;
                if (acikKartSayisi==0)
                {
                    kart1 = (sender as kart);
                }
                else
                {
                    kart2 = (sender as kart);
                }
                acikKartSayisi++;
            }

            if(acikKartSayisi==2)
            {
                kontrol();
            }
        }
        public void kontrol()
        {
            if (kart1.Arkayuz == kart2.Arkayuz)
            {
                bulunan++;
                if (bulunan == 6)
                {
                    MessageBox.Show("Tebrikler. " + denemeSayisi + " adımda Buldunuz!");
                }
            }
            else
            {
                timer1.Enabled = true;
                
            }
            acikKartSayisi = 0;
        }
    }
}
