namespace Uygulama1
{
    public partial class Form1 : Form
    {
        int sayi = 1;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBoxMesaj.Text = sayi.ToString();
            sayi++;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            sayi--;
            textBoxMesaj.Text = sayi.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //Yazýlan hem comboboxa hem de listeye eklenecek
            comboBox1.Items.Add(textBoxMesaj.Text);
            listBox1.Items.Add(textBoxMesaj.Text);

        }

        private void buttonisimyazdirma_Click(object sender, EventArgs e)
        {
            label1.Text = textBoxMesaj.Text;
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Richyazdirma_Click(object sender, EventArgs e)
        {
            richTextBoxyazi.Text = "Merhaba C# Ben " + textBoxMesaj.Text + "\n" + dateTimePicker1.Text + "\n" + trackBar1.Value;
            //Texte yazýlan ismi + girilen tarihi + volüm deðerini yazdýrýr.
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}