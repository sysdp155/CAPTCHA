using System;

public class ExtractTemplates
{
    public static void Main(string[] args)
    {
        Console.WriteLine("CAPTCHA Character Template Extractor");
        Console.WriteLine("====================================");
        
        var extractor = new CharacterTemplateExtractor();
        
        try
        {
            // Extract character templates from all CAPTCHA samples
            extractor.ExtractAllCharacterTemplates();
            
            Console.WriteLine("\nTemplate extraction completed!");
            Console.WriteLine("\nNext steps:");
            Console.WriteLine("1. Review the character_templates folder");
            Console.WriteLine("2. Check character_template_stats.txt for coverage");
            Console.WriteLine("3. Run GenerateTemplateCode() to create template arrays");
            
            // Generate template code
            Console.WriteLine("\nGenerating template code...");
            extractor.GenerateTemplateCode();
            
            Console.WriteLine("\nDone! Check GeneratedCharacterTemplates.cs");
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