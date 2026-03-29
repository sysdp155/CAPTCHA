using CaptchaOcr;
using System;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== CaptchaOcr DLL Test ===\n");

        try
        {
            // Initialize the OCR engine
            var ocrEngine = new CaptchaOcrEngine();

            // Read base64 images from file
            string base64Content = File.ReadAllText("../Base64.txt");
            Console.WriteLine("Loaded Base64.txt file");

            // Read original text for comparison
            string[] originalTexts = File.ReadAllLines("../Original.txt")
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(line => line.Trim().TrimEnd(','))
                .ToArray();
            Console.WriteLine("Loaded Original.txt file");

            // Process all images
            Console.WriteLine("\nProcessing CAPTCHA images...\n");
            string[] detectedTexts = ocrEngine.ProcessDelimitedBase64String(base64Content);

            // Display results
            Console.WriteLine("Results:");
            Console.WriteLine("========");
            Console.WriteLine($"{"Index",-5} {"Original",-10} {"Detected",-10} {"Match",-5}");
            Console.WriteLine(new string('-', 35));

            int correctCount = 0;
            for (int i = 0; i < Math.Min(detectedTexts.Length, originalTexts.Length); i++)
            {
                string original = originalTexts[i];
                string detected = detectedTexts[i];
                bool isMatch = string.Equals(original, detected, StringComparison.OrdinalIgnoreCase);
                
                if (isMatch) correctCount++;

                Console.WriteLine($"{i + 1,-5} {original,-10} {detected,-10} {(isMatch ? "✓" : "✗"),-5}");
            }

            // Summary
            Console.WriteLine(new string('-', 35));
            Console.WriteLine($"Accuracy: {correctCount}/{Math.Min(detectedTexts.Length, originalTexts.Length)} ({(double)correctCount / Math.Min(detectedTexts.Length, originalTexts.Length) * 100:F1}%)");

            // Test single image detection
            Console.WriteLine("\n=== Single Image Test ===");
            if (detectedTexts.Length > 0)
            {
                string firstBase64 = base64Content.Split(new[] { "|---|" }, StringSplitOptions.RemoveEmptyEntries)[0];
                string singleResult = ocrEngine.DetectText(firstBase64);
                Console.WriteLine($"First image detected text: {singleResult}");
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}