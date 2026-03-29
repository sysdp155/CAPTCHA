using System;
using System.Drawing;
using System.IO;
using System.Linq;

public class QuickTest
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Testing Improved CAPTCHA Solver");
        Console.WriteLine("===============================");
        
        try
        {
            var solver = new SuperCaptchaSolver();
            
            // Test with a few sample images
            var sampleFiles = Directory.GetFiles("sample", "*.png").Take(5).ToArray();
            
            foreach (var file in sampleFiles)
            {
                var fileName = Path.GetFileNameWithoutExtension(file);
                var correctText = fileName;
                
                using (var bitmap = new Bitmap(file))
                {
                    var result = solver.SolveCaptcha(bitmap);
                    
                    Console.WriteLine($"File: {fileName}");
                    Console.WriteLine($"Expected: '{correctText}'");
                    Console.WriteLine($"Got: '{result.FinalResult}'");
                    Console.WriteLine($"Correct: {result.FinalResult == correctText}");
                    Console.WriteLine($"Method: {result.Method}");
                    Console.WriteLine($"Confidence: {result.Confidence:F3}");
                    Console.WriteLine($"Used Character-Level: {result.UsedCharacterLevel}");
                    Console.WriteLine($"Attempts: {result.Attempts.Count}");
                    Console.WriteLine();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            Console.WriteLine($"Stack: {ex.StackTrace}");
        }
        
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}