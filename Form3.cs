using System;
using System.Windows.Forms;

namespace TruongMinhTri_2123110137
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        // Sự kiện khi Form được tải
        private void Form3_Load(object sender, EventArgs e)
        {
            // Lấy chiều rộng và chiều cao của Form
            int width = this.Size.Width;
            int height = this.Size.Height;

            // Hiển thị chiều rộng và chiều cao trong Label
            labelDimensions.Text = $"Width: {width} - Height: {height}";
        }

        // Sự kiện khi thay đổi kích thước Form
        private void Form3_Resize(object sender, EventArgs e)
        {
            // Lấy chiều rộng và chiều cao của Form
            int width = this.Size.Width;
            int height = this.Size.Height;

            // Hiển thị chiều rộng và chiều cao trong Label
            labelDimensions.Text = $"Width: {width} - Height: {height}";
        }
    }
}
