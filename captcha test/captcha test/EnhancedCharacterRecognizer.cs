using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

public class EnhancedCharacterRecognizer
{
    private Dictionary<char, List<bool[,]>> characterTemplates;
    private ImprovedCharacterSegmenter segmenter;
    
    public class RecognitionResult
    {
        public char Character { get; set; }
        public double Confidence { get; set; }
        public string Method { get; set; } = "";
    }
    
    public EnhancedCharacterRecognizer()
    {
        segmenter = new ImprovedCharacterSegmenter();
        InitializeEnhancedTemplates();
    }
    
    public string RecognizeCaptcha(Bitmap captcha)
    {
        try
        {
            // Segment into individual characters
            var characterImages = segmenter.SegmentCharacters(captcha);
            var result = "";
            
            foreach (var charImage in characterImages)
            {
                var recognition = RecognizeCharacter(charImage);
                result += recognition.Character;
                charImage.Dispose();
            }
            
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Enhanced recognition failed: {ex.Message}");
            return "";
        }
    }
    
    public RecognitionResult RecognizeCharacter(Bitmap charImage)
    {
        var bestMatch = new RecognitionResult { Character = '?', Confidence = 0.0 };
        
        // Normalize character image
        var normalized = NormalizeCharacter(charImage);
        
        // Try template matching for each character
        foreach (var kvp in characterTemplates)
        {
            char character = kvp.Key;
            var templates = kvp.Value;
            
            foreach (var template in templates)
            {
                var confidence = CalculateTemplateMatch(normalized, template);
                
                if (confidence > bestMatch.Confidence)
                {
                    bestMatch.Character = character;
                    bestMatch.Confidence = confidence;
                    bestMatch.Method = "Enhanced Template";
                }
            }
        }
        
        // If confidence is too low, try fallback methods
        if (bestMatch.Confidence < 0.6)
        {
            var fallback = TryFallbackRecognition(normalized);
            if (fallback.Confidence > bestMatch.Confidence)
            {
                bestMatch = fallback;
            }
        }
        
        normalized.Dispose();
        return bestMatch;
    }
    
    private Bitmap NormalizeCharacter(Bitmap original)
    {
        // Standard size for template matching
        const int targetWidth = 16;
        const int targetHeight = 20;
        
        var normalized = new Bitmap(targetWidth, targetHeight);
        
        using (var g = Graphics.FromImage(normalized))
        {
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.DrawImage(original, 0, 0, targetWidth, targetHeight);
        }
        
        // Convert to binary (black/white)
        for (int x = 0; x < targetWidth; x++)
        {
            for (int y = 0; y < targetHeight; y++)
            {
                var pixel = normalized.GetPixel(x, y);
                var brightness = (pixel.R + pixel.G + pixel.B) / 3;
                var binaryColor = brightness < 128 ? Color.Black : Color.White;
                normalized.SetPixel(x, y, binaryColor);
            }
        }
        
        return normalized;
    }
    
    private double CalculateTemplateMatch(Bitmap image, bool[,] template)
    {
        int matches = 0;
        int total = 0;
        
        int templateHeight = template.GetLength(0);
        int templateWidth = template.GetLength(1);
        
        for (int y = 0; y < Math.Min(image.Height, templateHeight); y++)
        {
            for (int x = 0; x < Math.Min(image.Width, templateWidth); x++)
            {
                var pixel = image.GetPixel(x, y);
                bool isBlack = (pixel.R + pixel.G + pixel.B) / 3 < 128;
                
                if (isBlack == template[y, x])
                {
                    matches++;
                }
                total++;
            }
        }
        
        return total > 0 ? (double)matches / total : 0.0;
    }
    
    private RecognitionResult TryFallbackRecognition(Bitmap charImage)
    {
        // Analyze basic character features
        var features = ExtractCharacterFeatures(charImage);
        
        // Use feature-based recognition for problematic characters
        var result = new RecognitionResult { Character = '?', Confidence = 0.0, Method = "Feature-based" };
        
        // Specific rules for commonly missed characters
        if (features.HasVerticalLine && features.HasHorizontalLine && features.Width < features.Height)
        {
            if (features.HorizontalLinePosition < 0.3) // Line at top
            {
                result.Character = 'f';
                result.Confidence = 0.7;
            }
            else if (features.HorizontalLinePosition > 0.7) // Line at bottom
            {
                result.Character = 'q';
                result.Confidence = 0.7;
            }
        }
        
        if (features.HasCircle && features.HasVerticalLine)
        {
            if (features.CirclePosition < 0.5) // Circle on left
            {
                result.Character = 'e';
                result.Confidence = 0.65;
            }
            else // Circle on right
            {
                result.Character = 'a';
                result.Confidence = 0.65;
            }
        }
        
        return result;
    }
    
    private CharacterFeatures ExtractCharacterFeatures(Bitmap image)
    {
        var features = new CharacterFeatures();
        
        // Analyze image to extract basic features
        int blackPixels = 0;
        int totalPixels = image.Width * image.Height;
        
        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < image.Width; x++)
            {
                var pixel = image.GetPixel(x, y);
                if ((pixel.R + pixel.G + pixel.B) / 3 < 128)
                {
                    blackPixels++;
                }
            }
        }
        
        features.Density = (double)blackPixels / totalPixels;
        features.Width = image.Width;
        features.Height = image.Height;
        
        // Simple feature detection (can be enhanced)
        features.HasVerticalLine = HasVerticalLine(image);
        features.HasHorizontalLine = HasHorizontalLine(image);
        features.HasCircle = HasCircularShape(image);
        
        return features;
    }
    
    private bool HasVerticalLine(Bitmap image)
    {
        // Check for vertical lines by looking at column density
        for (int x = 0; x < image.Width; x++)
        {
            int blackCount = 0;
            for (int y = 0; y < image.Height; y++)
            {
                var pixel = image.GetPixel(x, y);
                if ((pixel.R + pixel.G + pixel.B) / 3 < 128)
                    blackCount++;
            }
            
            if (blackCount > image.Height * 0.6) // 60% of column is black
                return true;
        }
        return false;
    }
    
    private bool HasHorizontalLine(Bitmap image)
    {
        // Check for horizontal lines by looking at row density
        for (int y = 0; y < image.Height; y++)
        {
            int blackCount = 0;
            for (int x = 0; x < image.Width; x++)
            {
                var pixel = image.GetPixel(x, y);
                if ((pixel.R + pixel.G + pixel.B) / 3 < 128)
                    blackCount++;
            }
            
            if (blackCount > image.Width * 0.6) // 60% of row is black
                return true;
        }
        return false;
    }
    
    private bool HasCircularShape(Bitmap image)
    {
        // Simple circular shape detection
        // Look for enclosed areas (very basic implementation)
        int centerX = image.Width / 2;
        int centerY = image.Height / 2;
        int radius = Math.Min(image.Width, image.Height) / 3;
        
        int circlePixels = 0;
        int totalCirclePixels = 0;
        
        for (int y = 0; y < image.Height; y++)
        {
            for (int x = 0; x < image.Width; x++)
            {
                double distance = Math.Sqrt((x - centerX) * (x - centerX) + (y - centerY) * (y - centerY));
                
                if (distance <= radius)
                {
                    totalCirclePixels++;
                    var pixel = image.GetPixel(x, y);
                    if ((pixel.R + pixel.G + pixel.B) / 3 < 128)
                        circlePixels++;
                }
            }
        }
        
        return totalCirclePixels > 0 && (double)circlePixels / totalCirclePixels > 0.3;
    }
    
    private void InitializeEnhancedTemplates()
    {
        characterTemplates = new Dictionary<char, List<bool[,]>>();
        
        // Add templates for the most problematic characters
        // These are simplified templates - in practice, you'd extract these from actual CAPTCHA samples
        
        // Lowercase 'f' templates
        AddCharacterTemplate('f', new bool[,] {
            {false,false,true,true,false},
            {false,true,false,false,false},
            {false,true,false,false,false},
            {true,true,true,true,false},
            {false,true,false,false,false},
            {false,true,false,false,false},
            {false,true,false,false,false},
            {false,true,false,false,false}
        });
        
        // Lowercase 'q' templates
        AddCharacterTemplate('q', new bool[,] {
            {false,true,true,true,false},
            {true,false,false,false,true},
            {true,false,false,false,true},
            {false,true,true,true,true},
            {false,false,false,false,true},
            {false,false,false,false,true},
            {false,false,false,false,true}
        });
        
        // Lowercase 'e' templates
        AddCharacterTemplate('e', new bool[,] {
            {false,true,true,true,false},
            {true,false,false,false,true},
            {true,true,true,true,true},
            {true,false,false,false,false},
            {false,true,true,true,false}
        });
        
        // Lowercase 'a' templates
        AddCharacterTemplate('a', new bool[,] {
            {false,true,true,true,false},
            {true,false,false,false,true},
            {false,true,true,true,true},
            {true,false,false,false,true},
            {false,true,true,true,true}
        });
        
        // Add more templates for other problematic characters...
        // This is where you'd add comprehensive templates based on actual CAPTCHA analysis
    }
    
    private void AddCharacterTemplate(char character, bool[,] template)
    {
        if (!characterTemplates.ContainsKey(character))
        {
            characterTemplates[character] = new List<bool[,]>();
        }
        characterTemplates[character].Add(template);
    }
    
    private class CharacterFeatures
    {
        public double Density { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public bool HasVerticalLine { get; set; }
        public bool HasHorizontalLine { get; set; }
        public bool HasCircle { get; set; }
        public double HorizontalLinePosition { get; set; }
        public double CirclePosition { get; set; }
    }
}