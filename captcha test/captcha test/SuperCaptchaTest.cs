using System;
using System.Drawing;
using System.IO;
using System.Collections.Generic;
using System.Linq;

public class SuperCaptchaTest
{
    private SuperCaptchaSolver superSolver;
    private List<TestResult> testResults;
    
    public class TestResult
    {
        public string FileName { get; set; } = "";
        public string CorrectText { get; set; } = "";
        public string SuperResult { get; set; } = "";
        public bool SuperCorrect { get; set; }
        public double Confidence { get; set; }
        public string Method { get; set; } = "";
        public bool UsedVoting { get; set; }
        public bool UsedCharacterLevel { get; set; }
        public int AttemptCount { get; set; }
    }
    
    public SuperCaptchaTest()
    {
        superSolver = new SuperCaptchaSolver();
        testResults = new List<TestResult>();
    }
    
    public void TestAllSamples(string sampleFolderPath = "sample")
    {
        Console.WriteLine("SuperCaptchaSolver Accuracy Test");
        Console.WriteLine("================================");
        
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
                    var captchaResult = superSolver.SolveCaptcha(bitmap);
                    
                    var result = new TestResult
                    {
                        FileName = fileName,
                        CorrectText = correctText,
                        SuperResult = captchaResult.FinalResult,
                        SuperCorrect = captchaResult.FinalResult == correctText,
                        Confidence = captchaResult.Confidence,
                        Method = captchaResult.Method,
                        UsedVoting = captchaResult.UsedVoting,
                        UsedCharacterLevel = captchaResult.UsedCharacterLevel,
                        AttemptCount = captchaResult.Attempts.Count
                    };
                    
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
        ShowBestWorstCases();
    }
    
    private void DisplayResults()
    {
        Console.WriteLine();
        Console.WriteLine("=== SUPERCAPTCHASOLVER RESULTS ===");
        
        int totalTests = testResults.Count;
        int superCorrect = testResults.Count(r => r.SuperCorrect);
        
        double superAccuracy = (double)superCorrect / totalTests * 100;
        
        Console.WriteLine($"Total Tests: {totalTests}");
        Console.WriteLine($"SuperCaptchaSolver: {superCorrect}/{totalTests} = {superAccuracy:F2}%");
        Console.WriteLine();
        
        // Method breakdown
        var methodGroups = testResults.Where(r => r.SuperCorrect).GroupBy(r => r.Method);
        Console.WriteLine("Success by method:");
        foreach (var group in methodGroups.OrderByDescending(g => g.Count()))
        {
            Console.WriteLine($"  {group.Key}: {group.Count()} successes");
        }
        
        // Voting analysis
        int votingUsed = testResults.Count(r => r.UsedVoting);
        int votingCorrect = testResults.Count(r => r.UsedVoting && r.SuperCorrect);
        Console.WriteLine($"\nVoting system used: {votingUsed} times");
        Console.WriteLine($"Voting system correct: {votingCorrect}/{votingUsed} = {(votingUsed > 0 ? (double)votingCorrect/votingUsed*100 : 0):F1}%");
        
        // Confidence analysis
        var avgConfidence = testResults.Where(r => r.SuperCorrect).Average(r => r.Confidence);
        var avgConfidenceWrong = testResults.Where(r => !r.SuperCorrect).Average(r => r.Confidence);
        Console.WriteLine($"\nAverage confidence (correct): {avgConfidence:F3}");
        Console.WriteLine($"Average confidence (wrong): {avgConfidenceWrong:F3}");
    }
    
    private void SaveDetailedReport()
    {
        string reportPath = "super_captcha_report.csv";
        using (var writer = new StreamWriter(reportPath))
        {
            writer.WriteLine("FileName,CorrectText,SuperResult,SuperCorrect,Confidence,Method,UsedVoting,UsedCharacterLevel,AttemptCount");
            
            foreach (var result in testResults)
            {
                writer.WriteLine($"{result.FileName},{result.CorrectText},{result.SuperResult},{result.SuperCorrect},{result.Confidence:F3},{result.Method},{result.UsedVoting},{result.UsedCharacterLevel},{result.AttemptCount}");
            }
        }
        
        Console.WriteLine($"\nDetailed report saved to: {reportPath}");
    }
    
    private void AnalyzeFailurePatterns()
    {
        Console.WriteLine();
        Console.WriteLine("=== FAILURE PATTERN ANALYSIS ===");
        
        var failures = testResults.Where(r => !r.SuperCorrect).ToList();
        
        Console.WriteLine($"Total failures: {failures.Count}");
        
        if (failures.Count == 0)
        {
            Console.WriteLine("No failures to analyze!");
            return;
        }
        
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
        var worstFailures = failures.Where(f => string.IsNullOrEmpty(f.SuperResult) || 
                                               f.SuperResult.Length < f.CorrectText.Length / 2)
                                   .Take(10).ToList();
        
        Console.WriteLine($"\nWorst failures (top 10):");
        foreach (var failure in worstFailures)
        {
            Console.WriteLine($"  {failure.CorrectText} -> '{failure.SuperResult}' (Method: {failure.Method}, Conf: {failure.Confidence:F2})");
        }
    }
    
    private void ShowBestWorstCases()
    {
        Console.WriteLine();
        Console.WriteLine("=== BEST AND WORST CASES ===");
        
        // Best cases (highest confidence correct answers)
        var bestCases = testResults.Where(r => r.SuperCorrect)
                                  .OrderByDescending(r => r.Confidence)
                                  .Take(5).ToList();
        
        Console.WriteLine("Best cases (highest confidence):");
        foreach (var best in bestCases)
        {
            Console.WriteLine($"  {best.CorrectText} -> '{best.SuperResult}' (Conf: {best.Confidence:F3}, Method: {best.Method})");
        }
        
        // Worst cases (lowest confidence wrong answers)
        var worstCases = testResults.Where(r => !r.SuperCorrect)
                                   .OrderBy(r => r.Confidence)
                                   .Take(5).ToList();
        
        Console.WriteLine("\nWorst cases (lowest confidence failures):");
        foreach (var worst in worstCases)
        {
            Console.WriteLine($"  {worst.CorrectText} -> '{worst.SuperResult}' (Conf: {worst.Confidence:F3}, Method: {worst.Method})");
        }
    }
    
    public static void Main(string[] args)
    {
        var tester = new SuperCaptchaTest();
        tester.TestAllSamples();
        
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}