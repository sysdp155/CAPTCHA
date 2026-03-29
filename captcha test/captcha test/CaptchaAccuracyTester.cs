using System;
using System.Drawing;
using System.IO;
using System.Collections.Generic;
using System.Linq;

public class CaptchaAccuracyTester
{
    private EnhancedOcr enhancedOcr;
    private Ocr2 originalOcr;
    private List<TestResult> testResults;
    
    public class TestResult
    {
        public string FileName { get; set; } = "";
        public string CorrectText { get; set; } = "";
        public string EnhancedResult { get; set; } = "";
        public string OriginalResult { get; set; } = "";
        public bool EnhancedCorrect { get; set; }
        public bool OriginalCorrect { get; set; }
        public int ImageWidth { get; set; }
        public int ImageHeight { get; set; }
    }
    
    public CaptchaAccuracyTester()
    {
        enhancedOcr = new EnhancedOcr();
        originalOcr = new Ocr2();
        testResults = new List<TestResult>();
    }
    
    public void TestAllSamples(string sampleFolderPath = "sample")
    {
        Console.WriteLine("CAPTCHA Accuracy Tester");
        Console.WriteLine("=======================");
        
        if (!Directory.Exists(sampleFolderPath))
        {
            Console.WriteLine($"Error: Sample folder '{sampleFolderPath}' not found!");
            return;
        }
        
        var pngFiles = Directory.GetFiles(sampleFolderPath, "*.png");
        Console.WriteLine($"Found {pngFiles.Length} test images");
        Console.WriteLine();
        
        int processed = 0;
        foreach (string filePath in pngFiles)
        {
            processed++;
            string fileName = Path.GetFileNameWithoutExtension(filePath);
            string correctText = fileName; // Filename is the correct answer
            
            try
            {
                using (var bitmap = new Bitmap(filePath))
                {
                    var result = new TestResult
                    {
                        FileName = fileName,
                        CorrectText = correctText,
                        ImageWidth = bitmap.Width,
                        ImageHeight = bitmap.Height
                    };
                    
                    // Test Enhanced OCR
                    result.EnhancedResult = enhancedOcr.SolveWithPreprocessing(bitmap);
                    result.EnhancedCorrect = result.EnhancedResult == correctText;
                    
                    // Test Original OCR
                    result.OriginalResult = originalOcr.solve(bitmap);
                    result.OriginalCorrect = result.OriginalResult == correctText;
                    
                    testResults.Add(result);
                    
                    // Progress indicator
                    if (processed % 50 == 0 || processed == pngFiles.Length)
                    {
                        Console.WriteLine($"Processed {processed}/{pngFiles.Length} images...");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error processing {fileName}: {ex.Message}");
            }
        }
        
        // Display results
        DisplayResults();
        SaveDetailedReport();
        AnalyzeFailurePatterns();
    }
    
    private void DisplayResults()
    {
        Console.WriteLine();
        Console.WriteLine("=== ACCURACY RESULTS ===");
        
        int totalTests = testResults.Count;
        int enhancedCorrect = testResults.Count(r => r.EnhancedCorrect);
        int originalCorrect = testResults.Count(r => r.OriginalCorrect);
        
        double enhancedAccuracy = (double)enhancedCorrect / totalTests * 100;
        double originalAccuracy = (double)originalCorrect / totalTests * 100;
        
        Console.WriteLine($"Total Tests: {totalTests}");
        Console.WriteLine($"Enhanced OCR: {enhancedCorrect}/{totalTests} = {enhancedAccuracy:F2}%");
        Console.WriteLine($"Original OCR: {originalCorrect}/{totalTests} = {originalAccuracy:F2}%");
        Console.WriteLine();
        
        // Show improvement
        int improvement = enhancedCorrect - originalCorrect;
        Console.WriteLine($"Enhancement Improvement: +{improvement} correct answers ({(double)improvement/totalTests*100:F2}% better)");
        
        // Show cases where each method works better
        int enhancedBetter = testResults.Count(r => r.EnhancedCorrect && !r.OriginalCorrect);
        int originalBetter = testResults.Count(r => !r.EnhancedCorrect && r.OriginalCorrect);
        int bothCorrect = testResults.Count(r => r.EnhancedCorrect && r.OriginalCorrect);
        int bothWrong = testResults.Count(r => !r.EnhancedCorrect && !r.OriginalCorrect);
        
        Console.WriteLine($"Enhanced better: {enhancedBetter}");
        Console.WriteLine($"Original better: {originalBetter}");
        Console.WriteLine($"Both correct: {bothCorrect}");
        Console.WriteLine($"Both wrong: {bothWrong}");
    }
    
    private void SaveDetailedReport()
    {
        string reportPath = "accuracy_report.csv";
        using (var writer = new StreamWriter(reportPath))
        {
            writer.WriteLine("FileName,CorrectText,EnhancedResult,OriginalResult,EnhancedCorrect,OriginalCorrect,Width,Height");
            
            foreach (var result in testResults)
            {
                writer.WriteLine($"{result.FileName},{result.CorrectText},{result.EnhancedResult},{result.OriginalResult},{result.EnhancedCorrect},{result.OriginalCorrect},{result.ImageWidth},{result.ImageHeight}");
            }
        }
        
        Console.WriteLine($"Detailed report saved to: {reportPath}");
    }
    
    private void AnalyzeFailurePatterns()
    {
        Console.WriteLine();
        Console.WriteLine("=== FAILURE PATTERN ANALYSIS ===");
        
        var failures = testResults.Where(r => !r.EnhancedCorrect).ToList();
        
        Console.WriteLine($"Total failures: {failures.Count}");
        
        // Analyze by text length
        var lengthGroups = failures.GroupBy(f => f.CorrectText.Length);
        Console.WriteLine("\nFailures by text length:");
        foreach (var group in lengthGroups.OrderBy(g => g.Key))
        {
            Console.WriteLine($"  Length {group.Key}: {group.Count()} failures");
        }
        
        // Analyze by character types
        Console.WriteLine("\nFailures by character types:");
        var hasNumbers = failures.Where(f => f.CorrectText.Any(char.IsDigit)).Count();
        var hasLetters = failures.Where(f => f.CorrectText.Any(char.IsLetter)).Count();
        var hasSpecial = failures.Where(f => f.CorrectText.Any(c => !char.IsLetterOrDigit(c))).Count();
        
        Console.WriteLine($"  Contains numbers: {hasNumbers}");
        Console.WriteLine($"  Contains letters: {hasLetters}");
        Console.WriteLine($"  Contains special chars (@, =): {hasSpecial}");
        
        // Show worst failures (completely wrong)
        var worstFailures = failures.Where(f => string.IsNullOrEmpty(f.EnhancedResult) || 
                                               f.EnhancedResult.Length < f.CorrectText.Length / 2)
                                   .Take(10).ToList();
        
        Console.WriteLine($"\nWorst failures (top 10):");
        foreach (var failure in worstFailures)
        {
            Console.WriteLine($"  {failure.CorrectText} -> '{failure.EnhancedResult}' (Original: '{failure.OriginalResult}')");
        }
        
        // Character-level analysis
        AnalyzeCharacterAccuracy();
    }
    
    private void AnalyzeCharacterAccuracy()
    {
        Console.WriteLine("\n=== CHARACTER-LEVEL ACCURACY ===");
        
        var charStats = new Dictionary<char, (int total, int correct)>();
        
        foreach (var result in testResults.Where(r => r.EnhancedCorrect))
        {
            foreach (char c in result.CorrectText)
            {
                if (!charStats.ContainsKey(c))
                    charStats[c] = (0, 0);
                charStats[c] = (charStats[c].total + 1, charStats[c].correct + 1);
            }
        }
        
        foreach (var result in testResults.Where(r => !r.EnhancedCorrect))
        {
            foreach (char c in result.CorrectText)
            {
                if (!charStats.ContainsKey(c))
                    charStats[c] = (0, 0);
                charStats[c] = (charStats[c].total + 1, charStats[c].correct);
            }
        }
        
        Console.WriteLine("Character accuracy (sorted by worst first):");
        var sortedChars = charStats.OrderBy(kvp => (double)kvp.Value.correct / kvp.Value.total);
        
        foreach (var kvp in sortedChars)
        {
            char c = kvp.Key;
            int total = kvp.Value.total;
            int correct = kvp.Value.correct;
            double accuracy = (double)correct / total * 100;
            
            Console.WriteLine($"  '{c}': {correct}/{total} = {accuracy:F1}%");
        }
    }
    
    public List<string> GetImprovementSuggestions()
    {
        var suggestions = new List<string>();
        
        var failures = testResults.Where(r => !r.EnhancedCorrect).ToList();
        
        // Check if special characters are problematic
        var specialCharFailures = failures.Where(f => f.CorrectText.Any(c => c == '@' || c == '=')).Count();
        if (specialCharFailures > failures.Count * 0.3)
        {
            suggestions.Add("Special characters (@, =) have high failure rate - need better templates");
        }
        
        // Check if length affects accuracy
        var longTextFailures = failures.Where(f => f.CorrectText.Length > 5).Count();
        if (longTextFailures > failures.Count * 0.4)
        {
            suggestions.Add("Longer CAPTCHAs have higher failure rate - improve character segmentation");
        }
        
        // Check if empty results are common
        var emptyResults = failures.Where(f => string.IsNullOrEmpty(f.EnhancedResult)).Count();
        if (emptyResults > failures.Count * 0.2)
        {
            suggestions.Add("Many CAPTCHAs return empty results - improve image preprocessing");
        }
        
        return suggestions;
    }
    
    public static void Main(string[] args)
    {
        var tester = new CaptchaAccuracyTester();
        tester.TestAllSamples();
        
        Console.WriteLine("\n=== IMPROVEMENT SUGGESTIONS ===");
        var suggestions = tester.GetImprovementSuggestions();
        foreach (var suggestion in suggestions)
        {
            Console.WriteLine($"• {suggestion}");
        }
        
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}