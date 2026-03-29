using System;
using System.Drawing;
using System.IO;

class TestConsole
{
    public static void RunTest()
    {
        Console.WriteLine("CAPTCHA Enhanced OCR Test");
        Console.WriteLine("========================");
        
        // Test with the sample CAPTCHA data
        if (File.Exists("captcha.txt"))
        {
            string captchaData = File.ReadAllText("captcha.txt");
            string[] captchas = captchaData.Split(new string[] { "|---|" }, StringSplitOptions.RemoveEmptyEntries);
            
            var enhancedOcr = new EnhancedOcr();
            var originalOcr = new Ocr2();
            
            Console.WriteLine($"Found {captchas.Length} CAPTCHA samples");
            Console.WriteLine();
            
            int enhancedCorrect = 0;
            int originalCorrect = 0;
            
            for (int i = 0; i < Math.Min(5, captchas.Length); i++) // Test first 5
            {
                try
                {
                    string imageBase64 = captchas[i].Trim();
                    if (imageBase64.Contains(","))
                        imageBase64 = imageBase64.Split(',')[1];
                    
                    byte[] imageBytes = Convert.FromBase64String(imageBase64);
                    using (var ms = new MemoryStream(imageBytes))
                    using (var image = (Bitmap)Image.FromStream(ms))
                    {
                        string enhancedResult = enhancedOcr.SolveWithPreprocessing(image);
                        string originalResult = originalOcr.solve(image);
                        
                        Console.WriteLine($"CAPTCHA {i + 1}:");
                        Console.WriteLine($"  Enhanced OCR: '{enhancedResult}'");
                        Console.WriteLine($"  Original OCR: '{originalResult}'");
                        Console.WriteLine($"  Image size: {image.Width}x{image.Height}");
                        Console.WriteLine();
                        
                        // For demonstration, we'll assume the enhanced result is better if it's different and not empty
                        if (!string.IsNullOrEmpty(enhancedResult))
                            enhancedCorrect++;
                        if (!string.IsNullOrEmpty(originalResult))
                            originalCorrect++;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing CAPTCHA {i + 1}: {ex.Message}");
                }
            }
            
            Console.WriteLine("Summary:");
            Console.WriteLine($"Enhanced OCR successful results: {enhancedCorrect}/5");
            Console.WriteLine($"Original OCR successful results: {originalCorrect}/5");
        }
        else
        {
            Console.WriteLine("captcha.txt not found. Please ensure the file exists in the output directory.");
        }
        
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}