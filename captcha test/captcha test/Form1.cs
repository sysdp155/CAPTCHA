using System.Diagnostics.Metrics;
using System.Reflection;

namespace captcha_test
{
    public partial class Form1 : Form
    {
        public int counter;
        public int ok;
        public int wrong;
        private TrainingDataCollector trainingCollector;
        private string currentImageBase64;

        public Form1()
        {
            InitializeComponent();
            trainingCollector = new TrainingDataCollector();
            trainingCollector.LoadTrainingData();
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
                    currentImageBase64 = imagebase64; // Store for training data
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
                    EnhancedOcr enhancedOcr = new EnhancedOcr();
                    new Bitmap(image);
                    textBox2.Text = enhancedOcr.SolveWithPreprocessing((Bitmap)image);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Correct answer - add to training data
            if (!string.IsNullOrEmpty(currentImageBase64) && !string.IsNullOrEmpty(textBox2.Text))
            {
                trainingCollector.AddTrainingExample(currentImageBase64, textBox2.Text, "auto_detected");
            }
            
            ok++;
            counter++;
            label3.Text = ok.ToString();
            label4.Text = wrong.ToString();
            methode_test(counter);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Wrong answer - could prompt for correct answer
            string correctAnswer = Microsoft.VisualBasic.Interaction.InputBox(
                "What is the correct CAPTCHA text?", 
                "Training Data", 
                "");
            
            if (!string.IsNullOrEmpty(correctAnswer) && !string.IsNullOrEmpty(currentImageBase64))
            {
                trainingCollector.AddTrainingExample(currentImageBase64, correctAnswer, "user_corrected");
            }
            
            wrong++;
            counter++;
            label3.Text = ok.ToString();
            label4.Text = wrong.ToString();
            methode_test(counter);
        }
    }
}
