using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BTL_Nhom7_CNPM
{
    public partial class Form_HienThiQR : Form
    {
        public Form_HienThiQR()
        {
            InitializeComponent();
        }

        public void SetQrImage(byte[] imageBytes)
        {
            if (imageBytes != null && imageBytes.Length > 0)
            {
                using (var ms = new MemoryStream(imageBytes))
                {
                    picQR.Image = Image.FromStream(ms);
                }
            }
        }

        private void Form_HienThiQR_Load(object sender, EventArgs e)
        {
            // Không cần code ở đây
        }
    }
}