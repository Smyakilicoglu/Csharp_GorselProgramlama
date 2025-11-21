using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    class kart : PictureBox
    {
        private string arkayuz;
        Boolean acikMi = false;
        public kart(int resimNo)
        {
            arkayuz = resimNo.ToString();
            this.ImageLocation ="soru.jpg";
        }

        public void cevir()
        {
            if (acikMi == false)
            {
                this.ImageLocation = arkayuz + ".jpg";
                acikMi = true;
            }
            else
            {
                this.ImageLocation = "soru.jpg";
                acikMi = false;
            }
        }
        public string Arkayuz
        {
            get
            {
                return arkayuz;
            }
            set
            {
                arkayuz = value;
            }
        }
    }
}
