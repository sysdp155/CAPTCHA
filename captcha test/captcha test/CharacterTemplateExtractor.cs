using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;

public class CharacterTemplateExtractor
{
    private ImprovedCharacterSegmenter segmenter;
    
    public CharacterTemplateExtractor()
    {
        segmenter = new ImprovedCharacterSegmenter();
    }
    
    public void ExtractAllCharacterTemplates()
    {
        string sampleFolder = "sample";
        string outputFolder = "character_templates";
        
        // Create output directory
        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }
        
        var characterSamples = new Dictionary<char, List<Bitmap>>();
        int processedCount = 0;
        
        Console.WriteLine("Extracting character templates from CAPTCHA samples...");
        
        // Process each CAPTCHA sample
        foreach (string filePath in Directory.GetFiles(sampleFolder, "*.png"))
        {
            try
            {
                string fileName = Path.GetFileNameWithoutExtension(filePath);
                string correctText = fileName; // Filename is the correct answer
                
                using (var captcha = new Bitmap(filePath))
                {
                    // Segment the CAPTCHA into individual characters
                    var characterImages = segmenter.SegmentCharacters(captcha);
                    
                    // Match segmented characters with correct text
                    if (characterImages.Count == correctText.Length)
                    {
                        for (int i = 0; i < correctText.Length; i++)
                        {
                            char character = correctText[i];
                            var charImage = characterImages[i];
                            
                            // Store character sample
                            if (!characterSamples.ContainsKey(character))
                            {
                                characterSamples[character] = new List<Bitmap>();
                            }
                            
                            // Normalize character to standard size and store
                            var normalizedChar = NormalizeCharacterForTemplate(charImage);
                            characterSamples[character].Add(normalizedChar);
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Segmentation mismatch for {fileName}: {characterImages.Count} segments vs {correctText.Length} characters");
                    }
                    
                    // Dispose character images
                    foreach (var img in characterImages)
                    {
                        img.Dispose();
                    }
                }
                
                processedCount++;
                if (processedCount % 50 == 0)
                {
                    Console.WriteLine($"Processed {processedCount} CAPTCHAs...");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing {filePath}: {ex.Message}");
            }
        }
        
        // Save character templates
        Console.WriteLine("\nSaving character templates...");
        SaveCharacterTemplates(characterSamples, outputFolder);
        
        // Generate statistics
        GenerateTemplateStatistics(characterSamples);
    }
    
    private void SaveCharacterTemplates(Dictionary<char, List<Bitmap>> characterSamples, string outputFolder)
    {
        foreach (var kvp in characterSamples.OrderBy(k => k.Key))
        {
            char character = kvp.Key;
            var samples = kvp.Value;
            
            // Create folder for this character
            string charFolder = Path.Combine(outputFolder, GetSafeCharacterName(character));
            if (!Directory.Exists(charFolder))
            {
                Directory.CreateDirectory(charFolder);
            }
            
            // Save each sample
            for (int i = 0; i < samples.Count; i++)
            {
                string fileName = $"{GetSafeCharacterName(character)}_{i:D3}.png";
                string filePath = Path.Combine(charFolder, fileName);
                
                try
                {
                    samples[i].Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error saving {filePath}: {ex.Message}");
                }
            }
            
            Console.WriteLine($"Saved {samples.Count} templates for '{character}'");
        }
    }
    
    private void GenerateTemplateStatistics(Dictionary<char, List<Bitmap>> characterSamples)
    {
        Console.WriteLine("\n=== CHARACTER TEMPLATE STATISTICS ===");
        
        var stats = characterSamples
            .OrderBy(kvp => kvp.Key)
            .Select(kvp => new { Character = kvp.Key, Count = kvp.Value.Count })
            .ToList();
        
        Console.WriteLine("Character | Count | Status");
        Console.WriteLine("----------|-------|--------");
        
        foreach (var stat in stats)
        {
            string status = stat.Count >= 10 ? "Good" : stat.Count >= 5 ? "OK" : "Low";
            Console.WriteLine($"    {stat.Character}     |  {stat.Count:D3}  | {status}");
        }
        
        // Identify problematic characters
        var lowCountChars = stats.Where(s => s.Count < 5).ToList();
        if (lowCountChars.Any())
        {
            Console.WriteLine("\nCHARACTERS WITH LOW SAMPLE COUNT:");
            foreach (var lowChar in lowCountChars)
            {
                Console.WriteLine($"  '{lowChar.Character}': only {lowChar.Count} samples");
            }
        }
        
        // Save statistics to file
        var statsForFile = stats.Select(s => new { Character = s.Character, Count = s.Count }).Cast<object>().ToList();
        SaveStatisticsToFile(statsForFile);
    }
    
    private void SaveStatisticsToFile(List<object> stats)
    {
        try
        {
            using (var writer = new StreamWriter("character_template_stats.txt"))
            {
                writer.WriteLine("CHARACTER TEMPLATE EXTRACTION STATISTICS");
                writer.WriteLine("========================================");
                writer.WriteLine($"Extraction Date: {DateTime.Now}");
                writer.WriteLine();
                
                writer.WriteLine("Character | Count | Adequacy");
                writer.WriteLine("----------|-------|----------");
                
                foreach (dynamic stat in stats)
                {
                    string adequacy = stat.Count >= 10 ? "Excellent" : 
                                    stat.Count >= 5 ? "Good" : 
                                    stat.Count >= 2 ? "Minimal" : "Insufficient";
                    writer.WriteLine($"    {stat.Character}     |  {stat.Count:D3}  | {adequacy}");
                }
                
                writer.WriteLine();
                writer.WriteLine("RECOMMENDATIONS:");
                writer.WriteLine("- Characters with 10+ samples: Ready for template creation");
                writer.WriteLine("- Characters with 5-9 samples: Usable but could benefit from more");
                writer.WriteLine("- Characters with 2-4 samples: Minimal, may need manual enhancement");
                writer.WriteLine("- Characters with 0-1 samples: Need manual template creation");
            }
            
            Console.WriteLine("\nStatistics saved to character_template_stats.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving statistics: {ex.Message}");
        }
    }
    
    private Bitmap NormalizeCharacterForTemplate(Bitmap original)
    {
        // Standard template size
        const int templateWidth = 16;
        const int templateHeight = 20;
        
        var normalized = new Bitmap(templateWidth, templateHeight);
        
        using (var g = Graphics.FromImage(normalized))
        {
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            g.DrawImage(original, 0, 0, templateWidth, templateHeight);
        }
        
        // Convert to binary for consistent template matching
        for (int x = 0; x < templateWidth; x++)
        {
            for (int y = 0; y < templateHeight; y++)
            {
                var pixel = normalized.GetPixel(x, y);
                var brightness = (pixel.R + pixel.G + pixel.B) / 3;
                var binaryColor = brightness < 128 ? Color.Black : Color.White;
                normalized.SetPixel(x, y, binaryColor);
            }
        }
        
        return normalized;
    }
    
    private string GetSafeCharacterName(char character)
    {
        // Convert special characters to safe file names
        switch (character)
        {
            case '@': return "at";
            case '=': return "equals";
            case '/': return "slash";
            case '\\': return "backslash";
            case ':': return "colon";
            case '*': return "asterisk";
            case '?': return "question";
            case '"': return "quote";
            case '<': return "less";
            case '>': return "greater";
            case '|': return "pipe";
            default: return character.ToString();
        }
    }
    
    // Method to create template arrays from extracted bitmaps
    public void GenerateTemplateCode()
    {
        string templateFolder = "character_templates";
        
        if (!Directory.Exists(templateFolder))
        {
            Console.WriteLine("No character templates found. Run ExtractAllCharacterTemplates() first.");
            return;
        }
        
        using (var writer = new StreamWriter("GeneratedCharacterTemplates.cs"))
        {
            writer.WriteLine("// Auto-generated character templates from CAPTCHA samples");
            writer.WriteLine("// Generated on: " + DateTime.Now);
            writer.WriteLine();
            writer.WriteLine("using System.Collections.Generic;");
            writer.WriteLine();
            writer.WriteLine("public static class GeneratedCharacterTemplates");
            writer.WriteLine("{");
            writer.WriteLine("    public static Dictionary<char, List<bool[,]>> GetTemplates()");
            writer.WriteLine("    {");
            writer.WriteLine("        var templates = new Dictionary<char, List<bool[,]>>();");
            writer.WriteLine();
            
            // Process each character folder
            foreach (string charFolder in Directory.GetDirectories(templateFolder))
            {
                string charName = Path.GetFileName(charFolder);
                char character = GetCharacterFromSafeName(charName);
                
                var templateFiles = Directory.GetFiles(charFolder, "*.png").Take(5).ToArray(); // Use top 5 templates
                
                if (templateFiles.Length > 0)
                {
                    writer.WriteLine($"        // Templates for '{character}'");
                    writer.WriteLine($"        templates['{character}'] = new List<bool[,]>();");
                    
                    for (int i = 0; i < templateFiles.Length; i++)
                    {
                        var templateArray = ConvertImageToTemplate(templateFiles[i]);
                        if (templateArray != null)
                        {
                            writer.WriteLine($"        templates['{character}'].Add(new bool[,] {{");
                            WriteTemplateArray(writer, templateArray);
                            writer.WriteLine("        });");
                        }
                    }
                    writer.WriteLine();
                }
            }
            
            writer.WriteLine("        return templates;");
            writer.WriteLine("    }");
            writer.WriteLine("}");
        }
        
        Console.WriteLine("Generated template code saved to GeneratedCharacterTemplates.cs");
    }
    
    private char GetCharacterFromSafeName(string safeName)
    {
        switch (safeName)
        {
            case "at": return '@';
            case "equals": return '=';
            case "slash": return '/';
            case "backslash": return '\\';
            case "colon": return ':';
            case "asterisk": return '*';
            case "question": return '?';
            case "quote": return '"';
            case "less": return '<';
            case "greater": return '>';
            case "pipe": return '|';
            default: return safeName.Length > 0 ? safeName[0] : '?';
        }
    }
    
    private bool[,]? ConvertImageToTemplate(string imagePath)
    {
        try
        {
            using (var bitmap = new Bitmap(imagePath))
            {
                var template = new bool[bitmap.Height, bitmap.Width];
                
                for (int y = 0; y < bitmap.Height; y++)
                {
                    for (int x = 0; x < bitmap.Width; x++)
                    {
                        var pixel = bitmap.GetPixel(x, y);
                        var brightness = (pixel.R + pixel.G + pixel.B) / 3;
                        template[y, x] = brightness < 128; // True for dark pixels
                    }
                }
                
                return template;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error converting {imagePath}: {ex.Message}");
            return null;
        }
    }
    
    private void WriteTemplateArray(StreamWriter writer, bool[,] template)
    {
        int height = template.GetLength(0);
        int width = template.GetLength(1);
        
        for (int y = 0; y < height; y++)
        {
            writer.Write("            {");
            for (int x = 0; x < width; x++)
            {
                writer.Write(template[y, x] ? "true" : "false");
                if (x < width - 1) writer.Write(",");
            }
            writer.Write("}");
            if (y < height - 1) writer.Write(",");
            writer.WriteLine();
        }
    }
}