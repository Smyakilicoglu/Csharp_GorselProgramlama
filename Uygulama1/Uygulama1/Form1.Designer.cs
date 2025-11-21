namespace Uygulama1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            textBoxMesaj=new TextBox();
            button1=new Button();
            button2=new Button();
            comboBox1=new ComboBox();
            button3=new Button();
            label1=new Label();
            buttonisimyazdirma=new Button();
            listBox1=new ListBox();
            richTextBoxyazi=new RichTextBox();
            Richyazdirma=new Button();
            pictureBox1=new PictureBox();
            dateTimePicker1=new DateTimePicker();
            trackBar1=new TrackBar();
            checkBox1=new CheckBox();
            checkBox2=new CheckBox();
            checkBox3=new CheckBox();
            groupBox1=new GroupBox();
            panel1=new Panel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            groupBox1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // textBoxMesaj
            // 
            textBoxMesaj.Location=new Point(240, 41);
            textBoxMesaj.Name="textBoxMesaj";
            textBoxMesaj.Size=new Size(467, 27);
            textBoxMesaj.TabIndex=0;
            // 
            // button1
            // 
            button1.Location=new Point(369, 91);
            button1.Name="button1";
            button1.Size=new Size(94, 29);
            button1.TabIndex=1;
            button1.Text="Arttır";
            button1.UseVisualStyleBackColor=true;
            button1.Click+=button1_Click;
            // 
            // button2
            // 
            button2.Location=new Point(480, 91);
            button2.Name="button2";
            button2.Size=new Size(94, 29);
            button2.TabIndex=2;
            button2.Text="Azalt";
            button2.UseVisualStyleBackColor=true;
            button2.Click+=button2_Click;
            // 
            // comboBox1
            // 
            comboBox1.Items.AddRange(new object[] { "Ali", "Veli", "Selim", "Kadir", "Beyza", "Berfin" });
            comboBox1.Location=new Point(64, 277);
            comboBox1.Name="comboBox1";
            comboBox1.Size=new Size(205, 28);
            comboBox1.TabIndex=7;
            // 
            // button3
            // 
            button3.Location=new Point(80, 328);
            button3.Name="button3";
            button3.Size=new Size(170, 29);
            button3.TabIndex=4;
            button3.Text="isimleri ekleme";
            button3.UseVisualStyleBackColor=true;
            button3.Click+=button3_Click;
            // 
            // label1
            // 
            label1.AutoSize=true;
            label1.BackColor=SystemColors.InactiveCaption;
            label1.Font=new Font("Segoe UI", 12F, FontStyle.Italic, GraphicsUnit.Point);
            label1.ForeColor=SystemColors.Highlight;
            label1.Location=new Point(94, 597);
            label1.Name="label1";
            label1.Size=new Size(138, 28);
            label1.TabIndex=5;
            label1.Text="Yazılan İsimler";
            // 
            // buttonisimyazdirma
            // 
            buttonisimyazdirma.Location=new Point(94, 661);
            buttonisimyazdirma.Name="buttonisimyazdirma";
            buttonisimyazdirma.Size=new Size(132, 29);
            buttonisimyazdirma.TabIndex=6;
            buttonisimyazdirma.Text="İsimleri Yazdır";
            buttonisimyazdirma.UseVisualStyleBackColor=true;
            buttonisimyazdirma.Click+=buttonisimyazdirma_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled=true;
            listBox1.ItemHeight=20;
            listBox1.Items.AddRange(new object[] { "İsim Listesi:", "Kamüran Gürcü", "Selin Ağca", "Ali Koç", "Zeki Karabıyık" });
            listBox1.Location=new Point(82, 391);
            listBox1.Name="listBox1";
            listBox1.Size=new Size(150, 164);
            listBox1.TabIndex=8;
            // 
            // richTextBoxyazi
            // 
            richTextBoxyazi.Location=new Point(104, 156);
            richTextBoxyazi.Name="richTextBoxyazi";
            richTextBoxyazi.Size=new Size(205, 144);
            richTextBoxyazi.TabIndex=9;
            richTextBoxyazi.Text="İsim:\nTarih:\nVolüm:";
            richTextBoxyazi.TextChanged+=richTextBox1_TextChanged;
            // 
            // Richyazdirma
            // 
            Richyazdirma.Location=new Point(440, 267);
            Richyazdirma.Name="Richyazdirma";
            Richyazdirma.Size=new Size(86, 33);
            Richyazdirma.TabIndex=10;
            Richyazdirma.Text="Merhaba";
            Richyazdirma.UseVisualStyleBackColor=true;
            Richyazdirma.Click+=Richyazdirma_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image=(Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location=new Point(60, 20);
            pictureBox1.Name="pictureBox1";
            pictureBox1.Size=new Size(209, 238);
            pictureBox1.SizeMode=PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex=11;
            pictureBox1.TabStop=false;
            pictureBox1.Click+=pictureBox1_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location=new Point(369, 167);
            dateTimePicker1.Name="dateTimePicker1";
            dateTimePicker1.Size=new Size(250, 27);
            dateTimePicker1.TabIndex=12;
            // 
            // trackBar1
            // 
            trackBar1.Location=new Point(387, 202);
            trackBar1.Maximum=100;
            trackBar1.Name="trackBar1";
            trackBar1.Size=new Size(205, 56);
            trackBar1.TabIndex=13;
            trackBar1.Scroll+=trackBar1_Scroll;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize=true;
            checkBox1.Location=new Point(45, 39);
            checkBox1.Name="checkBox1";
            checkBox1.Size=new Size(64, 24);
            checkBox1.TabIndex=14;
            checkBox1.Text="Sosis";
            checkBox1.UseVisualStyleBackColor=true;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize=true;
            checkBox2.Location=new Point(45, 81);
            checkBox2.Name="checkBox2";
            checkBox2.Size=new Size(63, 24);
            checkBox2.TabIndex=15;
            checkBox2.Text="Mısır";
            checkBox2.UseVisualStyleBackColor=true;
            // 
            // checkBox3
            // 
            checkBox3.AutoSize=true;
            checkBox3.Location=new Point(45, 125);
            checkBox3.Name="checkBox3";
            checkBox3.Size=new Size(109, 24);
            checkBox3.TabIndex=16;
            checkBox3.Text="Rus Salatası";
            checkBox3.UseVisualStyleBackColor=true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(checkBox2);
            groupBox1.Controls.Add(checkBox3);
            groupBox1.Controls.Add(checkBox1);
            groupBox1.Location=new Point(104, 342);
            groupBox1.Name="groupBox1";
            groupBox1.Size=new Size(205, 181);
            groupBox1.TabIndex=17;
            groupBox1.TabStop=false;
            groupBox1.Text="Kumpir Malzemeleri";
            // 
            // panel1
            // 
            panel1.BackColor=SystemColors.ActiveCaption;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(comboBox1);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(buttonisimyazdirma);
            panel1.Controls.Add(listBox1);
            panel1.Location=new Point(782, 0);
            panel1.Name="panel1";
            panel1.Size=new Size(318, 722);
            panel1.TabIndex=18;
            // 
            // Form1
            // 
            AutoScaleDimensions=new SizeF(8F, 20F);
            AutoScaleMode=AutoScaleMode.Font;
            ClientSize=new Size(1098, 719);
            Controls.Add(panel1);
            Controls.Add(groupBox1);
            Controls.Add(trackBar1);
            Controls.Add(dateTimePicker1);
            Controls.Add(Richyazdirma);
            Controls.Add(richTextBoxyazi);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBoxMesaj);
            Name="Form1";
            Text="Form1";
            Load+=Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxMesaj;
        private Button button1;
        private Button button2;
        private ComboBox comboBox1;
        private Button button3;
        private Label label1;
        private Button buttonisimyazdirma;
        private ListBox listBox1;
        private RichTextBox richTextBoxyazi;
        private Button Richyazdirma;
        private PictureBox pictureBox1;
        private DateTimePicker dateTimePicker1;
        private TrackBar trackBar1;
        private CheckBox checkBox1;
        private CheckBox checkBox2;
        private CheckBox checkBox3;
        private GroupBox groupBox1;
        private Panel panel1;
    }
}