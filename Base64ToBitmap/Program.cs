using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Base64 to Bitmap Converter ===\n");

        try
        {
            // Read the Base64.txt file
            string base64Content = File.ReadAllText("../Base64.txt");
            Console.WriteLine("Loaded Base64.txt file");

            // Split by delimiter
            string[] base64Images = base64Content.Split(new[] { "|---|" }, StringSplitOptions.RemoveEmptyEntries);
            Console.WriteLine($"Found {base64Images.Length} base64 images");

            // Create output directory
            string outputDir = "CaptchaImages";
            if (Directory.Exists(outputDir))
            {
                Directory.Delete(outputDir, true);
            }
            Directory.CreateDirectory(outputDir);
            Console.WriteLine($"Created output directory: {outputDir}");

            // Convert each base64 image to bitmap
            int successCount = 0;
            int errorCount = 0;

            for (int i = 0; i < base64Images.Length; i++)
            {
                try
                {
                    string base64Image = base64Images[i].Trim();
                    
                    // Handle data URL format if present
                    if (base64Image.Contains(","))
                    {
                        base64Image = base64Image.Split(',')[1];
                    }

                    // Convert base64 to image
                    byte[] imageBytes = Convert.FromBase64String(base64Image);
                    
                    using (var memoryStream = new MemoryStream(imageBytes))
                    using (var image = Image.FromStream(memoryStream))
                    {
                        // Save as PNG file
                        string fileName = $"captcha_{i + 1:D3}.png";
                        string filePath = Path.Combine(outputDir, fileName);
                        
                        image.Save(filePath, ImageFormat.Png);
                        successCount++;
                        
                        if ((i + 1) % 50 == 0 || i == base64Images.Length - 1)
                        {
                            Console.WriteLine($"Processed {i + 1}/{base64Images.Length} images...");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing image {i + 1}: {ex.Message}");
                    errorCount++;
                }
            }

            // Summary
            Console.WriteLine("\n=== Conversion Complete ===");
            Console.WriteLine($"Successfully converted: {successCount} images");
            Console.WriteLine($"Errors: {errorCount} images");
            Console.WriteLine($"Output directory: {Path.GetFullPath(outputDir)}");

            // Also read Original.txt for reference
            if (File.Exists("../Original.txt"))
            {
                string[] originalTexts = File.ReadAllLines("../Original.txt")
                    .Where(line => !string.IsNullOrWhiteSpace(line))
                    .Select(line => line.Trim().TrimEnd(','))
                    .ToArray();

                Console.WriteLine($"Original.txt contains: {originalTexts.Length} labels");

                // Create a mapping file
                string mappingFile = Path.Combine(outputDir, "image_labels.txt");
                using (var writer = new StreamWriter(mappingFile))
                {
                    writer.WriteLine("# Image to Label Mapping");
                    writer.WriteLine("# Format: filename,label");
                    
                    int maxCount = Math.Min(successCount, originalTexts.Length);
                    for (int i = 0; i < maxCount; i++)
                    {
                        string fileName = $"captcha_{i + 1:D3}.png";
                        string label = i < originalTexts.Length ? originalTexts[i] : "UNKNOWN";
                        writer.WriteLine($"{fileName},{label}");
                    }
                }
                Console.WriteLine($"Created mapping file: {mappingFile}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Fatal error: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}