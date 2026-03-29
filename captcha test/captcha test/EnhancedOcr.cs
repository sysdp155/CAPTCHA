using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Linq;
using System.Collections.Generic;

public class EnhancedOcr
{
    private Ocr2 baseOcr;
    
    public EnhancedOcr()
    {
        baseOcr = new Ocr2();
    }
    
    public string SolveWithPreprocessing(Bitmap originalImage)
    {
        // Try multiple preprocessing approaches
        var results = new List<(string result, int confidence)>();
        
        // Original image
        string result1 = baseOcr.solve(originalImage);
        if (!string.IsNullOrEmpty(result1))
            results.Add((result1, CalculateConfidence(result1)));
        
        // Enhanced contrast
        using (var enhanced = EnhanceContrast(originalImage))
        {
            string result2 = baseOcr.solve(enhanced);
            if (!string.IsNullOrEmpty(result2))
                results.Add((result2, CalculateConfidence(result2)));
        }
        
        // Noise reduction
        using (var denoised = ReduceNoise(originalImage))
        {
            string result3 = baseOcr.solve(denoised);
            if (!string.IsNullOrEmpty(result3))
                results.Add((result3, CalculateConfidence(result3)));
        }
        
        // Sharpening
        using (var sharpened = SharpenImage(originalImage))
        {
            string result4 = baseOcr.solve(sharpened);
            if (!string.IsNullOrEmpty(result4))
                results.Add((result4, CalculateConfidence(result4)));
        }
        
        // Return result with highest confidence
        if (results.Count > 0)
        {
            var best = results.OrderByDescending(r => r.confidence).First();
            return best.result;
        }
        
        return "";
    }
    
    private Bitmap EnhanceContrast(Bitmap original)
    {
        var result = new Bitmap(original.Width, original.Height);
        
        for (int x = 0; x < original.Width; x++)
        {
            for (int y = 0; y < original.Height; y++)
            {
                Color pixel = original.GetPixel(x, y);
                
                // Enhance contrast
                int r = Math.Min(255, Math.Max(0, (int)((pixel.R - 128) * 1.5 + 128)));
                int g = Math.Min(255, Math.Max(0, (int)((pixel.G - 128) * 1.5 + 128)));
                int b = Math.Min(255, Math.Max(0, (int)((pixel.B - 128) * 1.5 + 128)));
                
                result.SetPixel(x, y, Color.FromArgb(r, g, b));
            }
        }
        
        return result;
    }
    
    private Bitmap ReduceNoise(Bitmap original)
    {
        var result = new Bitmap(original.Width, original.Height);
        
        for (int x = 1; x < original.Width - 1; x++)
        {
            for (int y = 1; y < original.Height - 1; y++)
            {
                // 3x3 median filter
                var pixels = new List<Color>();
                for (int dx = -1; dx <= 1; dx++)
                {
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        pixels.Add(original.GetPixel(x + dx, y + dy));
                    }
                }
                
                // Simple median approximation
                var avgR = (int)pixels.Average(p => p.R);
                var avgG = (int)pixels.Average(p => p.G);
                var avgB = (int)pixels.Average(p => p.B);
                
                result.SetPixel(x, y, Color.FromArgb(avgR, avgG, avgB));
            }
        }
        
        return result;
    }
    
    private Bitmap SharpenImage(Bitmap original)
    {
        var result = new Bitmap(original.Width, original.Height);
        
        // Sharpening kernel
        double[,] kernel = {
            { 0, -1, 0 },
            { -1, 5, -1 },
            { 0, -1, 0 }
        };
        
        for (int x = 1; x < original.Width - 1; x++)
        {
            for (int y = 1; y < original.Height - 1; y++)
            {
                double r = 0, g = 0, b = 0;
                
                for (int dx = -1; dx <= 1; dx++)
                {
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        Color pixel = original.GetPixel(x + dx, y + dy);
                        double weight = kernel[dx + 1, dy + 1];
                        
                        r += pixel.R * weight;
                        g += pixel.G * weight;
                        b += pixel.B * weight;
                    }
                }
                
                r = Math.Min(255, Math.Max(0, r));
                g = Math.Min(255, Math.Max(0, g));
                b = Math.Min(255, Math.Max(0, b));
                
                result.SetPixel(x, y, Color.FromArgb((int)r, (int)g, (int)b));
            }
        }
        
        return result;
    }
    
    private int CalculateConfidence(string result)
    {
        // Simple confidence calculation based on result characteristics
        if (string.IsNullOrEmpty(result)) return 0;
        
        int confidence = 50; // Base confidence
        
        // Prefer results with expected length (4-6 characters)
        if (result.Length >= 4 && result.Length <= 6)
            confidence += 20;
        
        // Prefer alphanumeric results
        if (result.All(c => char.IsLetterOrDigit(c)))
            confidence += 15;
        
        // Penalize very short or very long results
        if (result.Length < 3 || result.Length > 8)
            confidence -= 20;
        
        return Math.Max(0, Math.Min(100, confidence));
    }
}