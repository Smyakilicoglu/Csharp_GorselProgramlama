namespace Uygulama2
{
    public partial class Form1 : Form
    {
        string isim;
        int deger;
        public Form1()
        {
            InitializeComponent();
        }

        //Veriyi girdikten sonra veri tipinin ne olduðunu bulup diðer textBoxta yazdýracak.
        private void button1_Click(object sender, EventArgs e)
        {
            isim = textBoxVeri.Text;
            //textBoxTip.Text = isim;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Bunun tek buton ikiye basarak yazmamasýnýn sebebi buton1 e bastýktan sonra yazmasýnýn sebebe?
            //Ýsim deðiþkeninin içeriði buton1E basýnca belli olmuþ oldu ona göre ayarlamýþtýk.
            //Ters þekilde yazmamaya çalýþ
            
            deger = Convert.ToInt32(isim); //int.Parse(isim); ikisi de olur.
            deger++;
            label3.Text = deger.ToString();
        }
    }
}