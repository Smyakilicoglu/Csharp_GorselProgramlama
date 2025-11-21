using System.Runtime.InteropServices;

namespace VizeFinalNotHesaplama
{
    public partial class Form1 : Form
    {
        private double _vize;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _vize = Convert.ToInt16(textBox1.Text);
            double final = Convert.ToInt16(textBox2.Text);

            double ort = (_vize*0.5)+(final*0.5);
            labelort.Text = ort.ToString();

            if (ort < 60)
                labelSonuc.Text = "Kaldýnýz";
            else
                labelSonuc.Text = "Geçtiniz";

        }

        private void button2_Click(object sender, EventArgs e)
        {
            double butunleme = Convert.ToInt16(textBox3.Text);
            double ortalama = (_vize*0.5)+(butunleme*0.5);
            labelButort.Text = ortalama.ToString();

            if (ortalama < 60)
                labelButSonuc.Text = "Kaldýnýz";
            else
                labelButSonuc.Text = "Geçtiniz";
        }
    }
}