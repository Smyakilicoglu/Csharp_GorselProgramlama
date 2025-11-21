namespace X0Oyunu
{
    public partial class Form1 : Form
    {
        private bool _XSira;
        private bool _OSira;

        private int _islemSayisi = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void O_kazandi()
        {
            //Dikeyde kazanma þartlarý:
            if (button1.Text == "O" && button2.Text == "O" && button3.Text == "O")
            {
                Temizle();
                MessageBox.Show("O kazandý , Tebrikler!"); //Mesaj bildirimi vermek için yazýlýr.
            }
                
             if (button4.Text == "O" && button5.Text == "O" && button6.Text == "O")
            {
                Temizle();
                MessageBox.Show("O kazandý , Tebrikler!");
            }
             if (button7.Text == "O" && button8.Text == "O" && button9.Text == "O")
            {
                Temizle();
                MessageBox.Show("O kazandý , Tebrikler!");
            }
            //Bundan sonrasý Yataylar için:
             if(button1.Text == "O" && button4.Text == "O" && button7.Text == "O")
            {
                Temizle();
                MessageBox.Show("O kazandý , Tebrikler!");
            }

             if(button2.Text == "O" && button5.Text == "O" && button8.Text == "O")
            {
                Temizle();
                MessageBox.Show("O kazandý , Tebrikler!");
            }

             if (button3.Text == "O" && button6.Text == "O" && button9.Text == "O")
            {
                Temizle();
                MessageBox.Show("O kazandý , Tebrikler!");
            }

            //Çaprazlar için:
             if (button1.Text == "O" && button5.Text == "O" && button9.Text == "O")
            {
                Temizle();
                MessageBox.Show("O kazandý , Tebrikler!");
            }

             if (button3.Text == "O" && button5.Text == "O" && button7.Text == "O")
            {
                Temizle();
                MessageBox.Show("O kazandý , Tebrikler!");
            }


        }

        private void X_kazandi()
        {
            //Dikeyde kazanma þartlarý:
            if (button1.Text == "X" && button2.Text == "X" && button3.Text == "X")
            {
                Temizle();
                MessageBox.Show("X kazandý , Tebrikler!");
            }

            if (button4.Text == "X" && button5.Text == "X" && button6.Text == "X")
            {
                Temizle();
                MessageBox.Show("X kazandý , Tebrikler!");
            }

            if (button7.Text == "X" && button8.Text == "X" && button9.Text == "X")
            {
                Temizle();
                MessageBox.Show("X kazandý , Tebrikler!");
            }

            //Bundan sonrasý Yataylar için:
            if (button1.Text == "X" && button4.Text == "X" && button7.Text == "X")
            {
                Temizle();
                MessageBox.Show("X kazandý , Tebrikler!");
            }

            if (button2.Text == "X" && button5.Text == "X" && button8.Text == "X")
            {
                Temizle();
                MessageBox.Show("X kazandý , Tebrikler!");
            }

            if (button3.Text == "X" && button6.Text == "X" && button9.Text == "X")
            {
                Temizle();
                MessageBox.Show("X kazandý , Tebrikler!");
            }

            //Çaprazlar için:
            if (button1.Text == "X" && button5.Text == "X" && button9.Text == "X")
            {
                Temizle();
                MessageBox.Show("X kazandý , Tebrikler!");
            }

            if (button3.Text == "X" && button5.Text == "X" && button7.Text == "X")
            {
                Temizle();
                MessageBox.Show("X kazandý , Tebrikler!");
            }

        }

        private void Temizle()
        {
            //Kod kazanýlýp veya berabere kalýnýp bittiðinde temizle çalýþacak ve diðer oyuna geçilecek.
            button1.Text = "";
            button2.Text = "";
            button3.Text = "";
            button4.Text = "";
            button5.Text = "";
            button6.Text = "";
            button7.Text = "";
            button8.Text = "";
            button9.Text = "";

            //Butonlarý diðer oyun için tekrar aktif yapýyorum.
            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;
            button4.Enabled = true;
            button5.Enabled = true;
            button6.Enabled = true;
            button7.Enabled = true;
            button8.Enabled = true;
            button9.Enabled = true;
        }
        private void Berabere()
        {
            if(_islemSayisi == 9)
            {
                Temizle();
                MessageBox.Show("Berabere Kalýndý.");
            }
        }

        private void Toplu_Tik(object sender, EventArgs e)
        {
            //Olaylar kýsmýnýn eylem alanýndan toplu þekilde bütün butonlarý seçtikten sonra bu alanda hepsi için kod yazabiliriz.
            Button b = (Button)sender; //Hangi butona basarsak bu aktif olacak
            if (_XSira)
            {
                _XSira = false;
                _OSira = true;

                b.Text = "X";
                b.Enabled = false; //Butana basýldýktan sonra tekrar basýlmasýný engeller.

                X_kazandi();
            }
            else
            {
                _XSira = true;
                _OSira = false;

                b.Text = "O";
                b.Enabled = false;

                O_kazandi();
            }
            _islemSayisi++;
            Berabere();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //Oyunun X ile baþlamasýný istiyorum.
            _XSira = true;
        }
    }
}