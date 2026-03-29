using System.Diagnostics.Metrics;
using System.Reflection;

namespace captcha_test
{
    public partial class Form1 : Form
    {
        public int counter;
        public int ok;
        public int wrong;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            counter = 0;
            methode_test(counter);
        }

        private void methode_test(int counter)
        {
            if (File.Exists("captcha.txt"))
            {
                string captcha = File.ReadAllText("captcha.txt");
                string[] array = captcha.Split(new string[] { "|---|" }, StringSplitOptions.None);

                if (array.Length > 0)
                {
                    string imagebase64 = array[counter];
                    textBox1.Text = imagebase64;
                    if (imagebase64.Contains(","))
                        imagebase64 = imagebase64.Split(',')[1];

                    byte[] imageBytes = Convert.FromBase64String(imagebase64);

                    using (MemoryStream ms = new MemoryStream(imageBytes))
                    {
                        pictureBox1.Image = Image.FromStream(ms);
                    }
                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                    MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(imagebase64));
                    Image image;
                    try
                    {
                        image = Image.FromStream(memoryStream);
                    }
                    finally
                    {
                        ((IDisposable)memoryStream).Dispose();
                    }
                    Ocr2 ocr = new Ocr2();
                    new Bitmap(image);
                    textBox2.Text = ocr.solve((Bitmap)image);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ok++;
            counter++;
            label3.Text = ok.ToString();
            label4.Text = wrong.ToString();
            methode_test(counter);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            wrong++;
            counter++;
            label3.Text = ok.ToString();
            label4.Text = wrong.ToString();
            methode_test(counter);

        }
    }
}
