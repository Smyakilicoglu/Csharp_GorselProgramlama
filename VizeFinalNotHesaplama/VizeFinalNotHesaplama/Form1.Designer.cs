namespace VizeFinalNotHesaplama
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
            label1=new Label();
            label2=new Label();
            textBox1=new TextBox();
            textBox2=new TextBox();
            label3=new Label();
            button1=new Button();
            labelort=new Label();
            textBox3=new TextBox();
            label4=new Label();
            label5=new Label();
            button2=new Button();
            label6=new Label();
            labelSonuc=new Label();
            label8=new Label();
            labelButort=new Label();
            labelButSonuc=new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font=new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location=new Point(12, 177);
            label1.Name="label1";
            label1.Size=new Size(140, 54);
            label1.TabIndex=0;
            label1.Text="Final:";
            label1.TextAlign=ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.Font=new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location=new Point(12, 123);
            label2.Name="label2";
            label2.Size=new Size(140, 54);
            label2.TabIndex=1;
            label2.Text="Vize:";
            label2.TextAlign=ContentAlignment.MiddleCenter;
            // 
            // textBox1
            // 
            textBox1.Location=new Point(158, 141);
            textBox1.Name="textBox1";
            textBox1.Size=new Size(125, 27);
            textBox1.TabIndex=2;
            // 
            // textBox2
            // 
            textBox2.Location=new Point(158, 195);
            textBox2.Name="textBox2";
            textBox2.Size=new Size(125, 27);
            textBox2.TabIndex=3;
            // 
            // label3
            // 
            label3.AutoSize=true;
            label3.Font=new Font("Segoe UI", 28.2F, FontStyle.Italic, GraphicsUnit.Point);
            label3.Location=new Point(60, 36);
            label3.Name="label3";
            label3.Size=new Size(580, 62);
            label3.TabIndex=4;
            label3.Text="Not Ortalaması Hesaplama";
            // 
            // button1
            // 
            button1.BackColor=Color.Linen;
            button1.Font=new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            button1.Location=new Point(90, 255);
            button1.Name="button1";
            button1.Size=new Size(134, 48);
            button1.TabIndex=5;
            button1.Text="Hesapla";
            button1.UseVisualStyleBackColor=false;
            button1.Click+=button1_Click;
            // 
            // labelort
            // 
            labelort.AutoSize=true;
            labelort.Font=new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelort.Location=new Point(499, 154);
            labelort.Name="labelort";
            labelort.Size=new Size(32, 38);
            labelort.TabIndex=6;
            labelort.Text="0";
            // 
            // textBox3
            // 
            textBox3.Location=new Point(319, 444);
            textBox3.Name="textBox3";
            textBox3.Size=new Size(125, 27);
            textBox3.TabIndex=8;
            // 
            // label4
            // 
            label4.Font=new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location=new Point(173, 426);
            label4.Name="label4";
            label4.Size=new Size(140, 54);
            label4.TabIndex=7;
            label4.Text="Bütünleme:";
            label4.TextAlign=ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.AutoSize=true;
            label5.Font=new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location=new Point(158, 384);
            label5.Name="label5";
            label5.Size=new Size(340, 28);
            label5.TabIndex=9;
            label5.Text="Kaldıysanız Bütünleme Notunu Giriniz";
            // 
            // button2
            // 
            button2.BackColor=Color.Linen;
            button2.Font=new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            button2.Location=new Point(257, 494);
            button2.Name="button2";
            button2.Size=new Size(129, 52);
            button2.TabIndex=10;
            button2.Text="Hesapla";
            button2.UseVisualStyleBackColor=false;
            button2.Click+=button2_Click;
            // 
            // label6
            // 
            label6.Font=new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location=new Point(347, 154);
            label6.Name="label6";
            label6.Size=new Size(126, 42);
            label6.TabIndex=11;
            label6.Text="Ortalama:";
            label6.TextAlign=ContentAlignment.MiddleCenter;
            // 
            // labelSonuc
            // 
            labelSonuc.AutoSize=true;
            labelSonuc.Font=new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            labelSonuc.Location=new Point(435, 225);
            labelSonuc.Name="labelSonuc";
            labelSonuc.Size=new Size(0, 46);
            labelSonuc.TabIndex=12;
            // 
            // label8
            // 
            label8.Font=new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point);
            label8.Location=new Point(224, 572);
            label8.Name="label8";
            label8.Size=new Size(126, 42);
            label8.TabIndex=14;
            label8.Text="Ortalama:";
            label8.TextAlign=ContentAlignment.MiddleCenter;
            // 
            // labelButort
            // 
            labelButort.AutoSize=true;
            labelButort.Font=new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            labelButort.Location=new Point(376, 572);
            labelButort.Name="labelButort";
            labelButort.Size=new Size(32, 38);
            labelButort.TabIndex=13;
            labelButort.Text="0";
            // 
            // labelButSonuc
            // 
            labelButSonuc.AutoSize=true;
            labelButSonuc.Font=new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point);
            labelButSonuc.Location=new Point(330, 628);
            labelButSonuc.Name="labelButSonuc";
            labelButSonuc.Size=new Size(0, 46);
            labelButSonuc.TabIndex=15;
            // 
            // Form1
            // 
            AutoScaleDimensions=new SizeF(8F, 20F);
            AutoScaleMode=AutoScaleMode.Font;
            BackColor=Color.PaleTurquoise;
            ClientSize=new Size(684, 734);
            Controls.Add(labelButSonuc);
            Controls.Add(label8);
            Controls.Add(labelButort);
            Controls.Add(labelSonuc);
            Controls.Add(label6);
            Controls.Add(button2);
            Controls.Add(label5);
            Controls.Add(textBox3);
            Controls.Add(label4);
            Controls.Add(labelort);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle=FormBorderStyle.FixedSingle;
            Name="Form1";
            Text="Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label label3;
        private Button button1;
        private Label labelort;
        private TextBox textBox3;
        private Label label4;
        private Label label5;
        private Button button2;
        private Label label6;
        private Label labelSonuc;
        private Label label8;
        private Label labelButort;
        private Label labelButSonuc;
    }
}