using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

class CaptchaExtractor
{
    static void Main(string[] args)
    {
        Console.WriteLine("CAPTCHA Image Extractor");
        Console.WriteLine("=======================");
        
        if (!File.Exists("captcha.txt"))
        {
            Console.WriteLine("Error: captcha.txt file not found!");
            Console.WriteLine("Please ensure the file exists in the current directory.");
            Console.ReadKey();
            return;
        }
        
        try
        {
            // Create output directory
            string outputDir = "extracted_captchas";
            if (Directory.Exists(outputDir))
            {
                Directory.Delete(outputDir, true);
            }
            Directory.CreateDirectory(outputDir);
            
            // Read and process captcha data
            string captchaData = File.ReadAllText("captcha.txt");
            string[] captchas = captchaData.Split(new string[] { "|---|" }, StringSplitOptions.RemoveEmptyEntries);
            
            Console.WriteLine($"Found {captchas.Length} CAPTCHA images");
            Console.WriteLine($"Extracting to '{outputDir}' directory...");
            Console.WriteLine();
            
            for (int i = 0; i < captchas.Length; i++)
            {
                try
                {
                    string imageBase64 = captchas[i].Trim();
                    
                    // Remove data URL prefix if present
                    if (imageBase64.Contains(","))
                    {
                        imageBase64 = imageBase64.Split(',')[1];
                    }
                    
                    // Convert base64 to image
                    byte[] imageBytes = Convert.FromBase64String(imageBase64);
                    using (var ms = new MemoryStream(imageBytes))
                    using (var image = Image.FromStream(ms))
                    {
                        // Save as PNG with index
                        string filename = Path.Combine(outputDir, $"captcha_{i + 1:D3}.png");
                        image.Save(filename, ImageFormat.Png);
                        
                        Console.WriteLine($"Extracted: captcha_{i + 1:D3}.png ({image.Width}x{image.Height})");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing CAPTCHA {i + 1}: {ex.Message}");
                }
            }
            
            Console.WriteLine();
            Console.WriteLine($"Extraction complete! {captchas.Length} images saved to '{outputDir}' directory.");
            Console.WriteLine();
            Console.WriteLine("You can now:");
            Console.WriteLine("1. View the images to see the CAPTCHA types");
            Console.WriteLine("2. Manually identify the correct text for each image");
            Console.WriteLine("3. Create a labels.txt file with the format: filename.png<TAB>correct_text");
            Console.WriteLine();
            Console.WriteLine("Example labels.txt content:");
            Console.WriteLine("captcha_001.png\thm9e6m");
            Console.WriteLine("captcha_002.png\tabc123");
            Console.WriteLine("captcha_003.png\txyz789");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        
        Console.WriteLine();
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}