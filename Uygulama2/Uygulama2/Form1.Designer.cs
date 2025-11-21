namespace Uygulama2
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
            button1=new Button();
            textBoxTip=new TextBox();
            textBoxVeri=new TextBox();
            label1=new Label();
            label2=new Label();
            label3=new Label();
            button2=new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location=new Point(316, 163);
            button1.Name="button1";
            button1.Size=new Size(95, 38);
            button1.TabIndex=0;
            button1.Text="button1";
            button1.UseVisualStyleBackColor=true;
            button1.Click+=button1_Click;
            // 
            // textBoxTip
            // 
            textBoxTip.Location=new Point(455, 175);
            textBoxTip.Name="textBoxTip";
            textBoxTip.Size=new Size(162, 27);
            textBoxTip.TabIndex=1;
            // 
            // textBoxVeri
            // 
            textBoxVeri.Location=new Point(119, 169);
            textBoxVeri.Name="textBoxVeri";
            textBoxVeri.Size=new Size(151, 27);
            textBoxVeri.TabIndex=2;
            // 
            // label1
            // 
            label1.AutoSize=true;
            label1.Location=new Point(119, 130);
            label1.Name="label1";
            label1.Size=new Size(37, 20);
            label1.TabIndex=3;
            label1.Text="Veri:";
            // 
            // label2
            // 
            label2.AutoSize=true;
            label2.Location=new Point(455, 130);
            label2.Name="label2";
            label2.Size=new Size(37, 20);
            label2.TabIndex=4;
            label2.Text="Tipi:";
            label2.Click+=label2_Click;
            // 
            // label3
            // 
            label3.AutoSize=true;
            label3.Location=new Point(206, 314);
            label3.Name="label3";
            label3.Size=new Size(50, 20);
            label3.TabIndex=5;
            label3.Text="label3";
            // 
            // button2
            // 
            button2.Location=new Point(316, 310);
            button2.Name="button2";
            button2.Size=new Size(94, 29);
            button2.TabIndex=6;
            button2.Text="button2";
            button2.UseVisualStyleBackColor=true;
            button2.Click+=button2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions=new SizeF(8F, 20F);
            AutoScaleMode=AutoScaleMode.Font;
            ClientSize=new Size(800, 450);
            Controls.Add(button2);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBoxVeri);
            Controls.Add(textBoxTip);
            Controls.Add(button1);
            Name="Form1";
            Text="Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox textBoxTip;
        private TextBox textBoxVeri;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button button2;
    }
}