namespace Uygulama3
{
    public partial class Form1 : Form
    {
        //Float ve double öðrenme:f: virgülden sonra 7 yazdýrýr. Floatlarýn arkasýna f harfi yazmak zorunludur.
        //D: virgülden sonra 15 yazdýrýr.
        //Tek bir karakteri tutmak için char kullanýlýr.
        //Öðrencilerin not ortalamasýný gösteren bir kod.
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string ali, veli, kadri;
            ali = textBox4.Text;
            veli = textBox3.Text;
            kadri = textBox2.Text;

            //parantez içinde double veya float ifadesini kullanmazsak küsüratý göstermiyor.
            double ortalama = (double)(Convert.ToInt16(veli) + Convert.ToInt16(ali) + Convert.ToInt16(kadri))/3;
            textBox1.Text = ortalama.ToString();
            /*
            //Butona basýnca texte yazdýracak.
            float x = 2.35345f;
            textBox1.Text = x.ToString(); */
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}