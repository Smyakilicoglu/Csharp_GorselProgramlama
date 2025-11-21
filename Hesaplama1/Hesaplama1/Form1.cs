namespace Hesaplama1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private char _islem;
        private bool _silmeislemi;
        private int _ilksayi;

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Artýya basýldýðýnda ekran temizlenmiyor bunun nedeni diðer tuþlarýn temizlenip temizlenmemesi gerektiðini bilmemesi.
            if (_silmeislemi) labelEkran.Text = "";
            if(labelEkran.Text == "0")
                labelEkran.Text = "";
            labelEkran.Text += 1.ToString();
            //Ekranda bir iþarete basýldýktan sonra hep true dönderdiði için bütün tuþlar önceki sayýyý siliyordu.
            //False yapmak bunu engeller.
            _silmeislemi = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (_silmeislemi) labelEkran.Text = "";
            if (labelEkran.Text == "0")
                labelEkran.Text = "";
            labelEkran.Text += 2.ToString();
            _silmeislemi = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (_silmeislemi) labelEkran.Text = "";
            if (labelEkran.Text == "0")
                labelEkran.Text = "";
            labelEkran.Text += 3.ToString();
            _silmeislemi = false;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (_silmeislemi) labelEkran.Text = "";
            if (labelEkran.Text == "0")
                labelEkran.Text = "";
            labelEkran.Text += 4.ToString();
            _silmeislemi = false;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (_silmeislemi) labelEkran.Text = "";
            if (labelEkran.Text == "0")
                labelEkran.Text = "";
            labelEkran.Text += 5.ToString();
            _silmeislemi = false;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (_silmeislemi) labelEkran.Text = "";
            if (labelEkran.Text == "0")
                labelEkran.Text = "";
            labelEkran.Text += 6.ToString();
            _silmeislemi = false;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (_silmeislemi) labelEkran.Text = "";
            if (labelEkran.Text == "0")
                labelEkran.Text = "";
            labelEkran.Text += 7.ToString();
            _silmeislemi = false;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (_silmeislemi) labelEkran.Text = "";
            if (labelEkran.Text == "0")
                labelEkran.Text = "";
            labelEkran.Text += 8.ToString();
            _silmeislemi = false;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (_silmeislemi) labelEkran.Text = "";
            if (labelEkran.Text == "0")
                labelEkran.Text = "";
            labelEkran.Text += 9.ToString();
            _silmeislemi = false;
        }

        private void button0_Click(object sender, EventArgs e)
        {
            if (_silmeislemi) labelEkran.Text = "";
            if (labelEkran.Text == "0")
                labelEkran.Text = "";
            labelEkran.Text += 0.ToString();
            _silmeislemi = false;
        }

        private void buttonArti_Click(object sender, EventArgs e)
        {
            _islem = '+';
            _silmeislemi = true;
            _ilksayi = Convert.ToInt16(labelEkran.Text);
            //Silmeden önceki sayýyý bir deðiþkene atadýk. Diðeri zaten ekranda olacak.
        }

        private void buttonEksi_Click(object sender, EventArgs e)
        {
            _islem = '-';
            _silmeislemi = true;
            _ilksayi = Convert.ToInt16(labelEkran.Text);
        }

        private void buttonBolme_Click(object sender, EventArgs e)
        {
            _islem = '/';
            _silmeislemi = true;
            _ilksayi = Convert.ToInt16(labelEkran.Text);
        }

        private void buttonCarpma_Click(object sender, EventArgs e)
        {
            _islem = 'x';
            _silmeislemi = true;
            _ilksayi = Convert.ToInt16(labelEkran.Text);
        }

        private void buttonSil_Click(object sender, EventArgs e)
        {
            labelEkran.Text = "0";
        }

        private void buttonEsit_Click(object sender, EventArgs e)
        {
            switch (_islem) 
            {
                case '+':
                    labelEkran.Text = (_ilksayi + Convert.ToInt16(labelEkran.Text)).ToString();
                    break;
                case '-':
                    labelEkran.Text = (_ilksayi - Convert.ToInt16(labelEkran.Text)).ToString();
                    break;
                case '/':
                    labelEkran.Text = (_ilksayi / Convert.ToInt16(labelEkran.Text)).ToString();
                    break;
                case 'x':
                    labelEkran.Text = (_ilksayi * Convert.ToInt16(labelEkran.Text)).ToString();
                    break;
                default:
                    labelEkran.Text = "Hata";
                    break;

            }
        }

    }
}