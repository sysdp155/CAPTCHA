using System;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;

public class SuperCaptchaSolver
{
    private EnhancedOcr enhancedOcr;
    private Ocr2 originalOcr;
    private Class283 class283;
    private EnhancedCharacterRecognizer characterRecognizer;
    
    public class CaptchaResult
    {
        public string FinalResult { get; set; } = "";
        public double Confidence { get; set; }
        public List<OcrAttempt> Attempts { get; set; } = new List<OcrAttempt>();
        public string Method { get; set; } = "";
        public bool UsedVoting { get; set; }
        public bool UsedCharacterLevel { get; set; }
    }
    
    public class OcrAttempt
    {
        public string Method { get; set; } = "";
        public string Result { get; set; } = "";
        public double Confidence { get; set; }
        public int ProcessingMode { get; set; }
    }
    
    public SuperCaptchaSolver()
    {
        enhancedOcr = new EnhancedOcr();
        originalOcr = new Ocr2();
        class283 = new Class283();
        characterRecognizer = new EnhancedCharacterRecognizer();
    }
    
    public CaptchaResult SolveCaptcha(Bitmap image)
    {
        var result = new CaptchaResult();
        var attempts = new List<OcrAttempt>();
        
        // Method 1: Enhanced Character-Level Recognition (NEW - Highest Priority)
        try
        {
            string charLevelResult = characterRecognizer.RecognizeCaptcha(image);
            attempts.Add(new OcrAttempt
            {
                Method = "Character-Level Recognition",
                Result = charLevelResult,
                Confidence = CalculateConfidence(charLevelResult, image) + 0.2, // Boost confidence
                ProcessingMode = -2
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Character-level recognition failed: {ex.Message}");
        }
        
        // Method 2: Enhanced OCR (multiple preprocessing)
        try
        {
            string enhancedResult = enhancedOcr.SolveWithPreprocessing(image);
            attempts.Add(new OcrAttempt
            {
                Method = "Enhanced OCR",
                Result = enhancedResult,
                Confidence = CalculateConfidence(enhancedResult, image),
                ProcessingMode = 0
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Enhanced OCR failed: {ex.Message}");
        }
        
        // Method 3: Original OCR with different modes (reduced weight)
        try
        {
            var modeOcr = new Ocr2();
            string originalResult = modeOcr.solve(image);
            
            attempts.Add(new OcrAttempt
            {
                Method = "Original OCR",
                Result = originalResult,
                Confidence = CalculateConfidence(originalResult, image) * 0.8, // Reduce confidence
                ProcessingMode = 0
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Original OCR failed: {ex.Message}");
        }
        
        // Method 4: Custom preprocessing variations (reduced priority)
        var preprocessedResults = TryCustomPreprocessing(image);
        foreach (var preprocessed in preprocessedResults)
        {
            preprocessed.Confidence *= 0.7; // Reduce confidence for preprocessing methods
        }
        attempts.AddRange(preprocessedResults);
        
        result.Attempts = attempts;
        
        // Apply improved voting system with character-level intelligence
        var votingResult = ApplyImprovedVoting(attempts);
        result.FinalResult = votingResult.result;
        result.Confidence = votingResult.confidence;
        result.Method = votingResult.method;
        result.UsedVoting = votingResult.usedVoting;
        result.UsedCharacterLevel = attempts.Any(a => a.Method == "Character-Level Recognition");
        
        return result;
    }
    
    private List<OcrAttempt> TryCustomPreprocessing(Bitmap originalImage)
    {
        var attempts = new List<OcrAttempt>();
        
        try
        {
            // High contrast version
            using (var highContrast = ApplyHighContrast(originalImage))
            {
                string result = originalOcr.solve(highContrast);
                attempts.Add(new OcrAttempt
                {
                    Method = "High Contrast",
                    Result = result,
                    Confidence = CalculateConfidence(result, highContrast),
                    ProcessingMode = 100
                });
            }
            
            // Inverted colors
            using (var inverted = InvertColors(originalImage))
            {
                string result = originalOcr.solve(inverted);
                attempts.Add(new OcrAttempt
                {
                    Method = "Inverted Colors",
                    Result = result,
                    Confidence = CalculateConfidence(result, inverted),
                    ProcessingMode = 101
                });
            }
            
            // Grayscale with threshold
            using (var threshold = ApplyThreshold(originalImage))
            {
                string result = originalOcr.solve(threshold);
                attempts.Add(new OcrAttempt
                {
                    Method = "Threshold",
                    Result = result,
                    Confidence = CalculateConfidence(result, threshold),
                    ProcessingMode = 102
                });
            }
            
            // Edge detection
            using (var edges = ApplyEdgeDetection(originalImage))
            {
                string result = originalOcr.solve(edges);
                attempts.Add(new OcrAttempt
                {
                    Method = "Edge Detection",
                    Result = result,
                    Confidence = CalculateConfidence(result, edges),
                    ProcessingMode = 103
                });
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Custom preprocessing failed: {ex.Message}");
        }
        
        return attempts;
    }
    
    private (string result, double confidence, string method, bool usedVoting) ApplyImprovedVoting(List<OcrAttempt> attempts)
    {
        if (attempts.Count == 0)
            return ("", 0.0, "No attempts", false);
        
        // Remove empty results
        var validAttempts = attempts.Where(a => !string.IsNullOrEmpty(a.Result)).ToList();
        
        if (validAttempts.Count == 0)
            return ("", 0.0, "All empty results", false);
        
        // Prioritize character-level recognition if it has good confidence
        var charLevelAttempt = validAttempts.FirstOrDefault(a => a.Method == "Character-Level Recognition");
        if (charLevelAttempt != null && charLevelAttempt.Confidence > 0.7)
        {
            return (charLevelAttempt.Result, charLevelAttempt.Confidence, "Character-Level Priority", false);
        }
        
        // If only one valid result, return it
        if (validAttempts.Count == 1)
        {
            var single = validAttempts[0];
            return (single.Result, single.Confidence, single.Method, false);
        }
        
        // Character-level voting for better accuracy
        var characterVoteResult = ApplyCharacterLevelVoting(validAttempts);
        if (characterVoteResult.confidence > 0.6)
        {
            return (characterVoteResult.result, characterVoteResult.confidence, "Character-Level Voting", true);
        }
        
        // Fallback to original voting
        return ApplyOriginalVoting(validAttempts);
    }
    
    private (string result, double confidence) ApplyCharacterLevelVoting(List<OcrAttempt> attempts)
    {
        if (attempts.Count == 0) return ("", 0.0);
        
        // Find the maximum length to align all results
        int maxLength = attempts.Max(a => a.Result.Length);
        var characterVotes = new List<Dictionary<char, double>>();
        
        // Initialize voting arrays for each character position
        for (int i = 0; i < maxLength; i++)
        {
            characterVotes.Add(new Dictionary<char, double>());
        }
        
        // Collect votes for each character position
        foreach (var attempt in attempts)
        {
            var chars = attempt.Result.ToCharArray();
            
            for (int i = 0; i < maxLength; i++)
            {
                char c = i < chars.Length ? chars[i] : ' '; // Use space for missing characters
                
                if (c != ' ') // Don't vote for missing characters
                {
                    if (!characterVotes[i].ContainsKey(c))
                        characterVotes[i][c] = 0;
                    
                    // Weight vote by attempt confidence
                    characterVotes[i][c] += attempt.Confidence;
                }
            }
        }
        
        // Build result from character votes
        var result = "";
        double totalConfidence = 0;
        int validPositions = 0;
        
        for (int i = 0; i < maxLength; i++)
        {
            if (characterVotes[i].Count > 0)
            {
                var winner = characterVotes[i].OrderByDescending(kvp => kvp.Value).First();
                result += winner.Key;
                totalConfidence += winner.Value;
                validPositions++;
            }
        }
        
        double avgConfidence = validPositions > 0 ? totalConfidence / validPositions / attempts.Count : 0;
        return (result, Math.Min(1.0, avgConfidence));
    }
    
    private (string result, double confidence, string method, bool usedVoting) ApplyOriginalVoting(List<OcrAttempt> attempts)
    {
        // Group by result and count occurrences
        var resultGroups = attempts.GroupBy(a => a.Result).ToList();
        
        // If we have a clear consensus (same result from multiple methods)
        var consensus = resultGroups.Where(g => g.Count() > 1).OrderByDescending(g => g.Count()).FirstOrDefault();
        
        if (consensus != null)
        {
            // Use consensus result with boosted confidence
            double avgConfidence = consensus.Average(a => a.Confidence);
            double consensusBoost = consensus.Count() * 0.15; // Boost confidence for consensus
            double finalConfidence = Math.Min(1.0, avgConfidence + consensusBoost);
            
            return (consensus.Key, finalConfidence, $"Consensus ({consensus.Count()} votes)", true);
        }
        
        // No consensus - use confidence-based selection with smart filtering
        var bestAttempts = attempts.OrderByDescending(a => a.Confidence).ToList();
        
        // Apply smart filtering rules
        var filteredAttempts = ApplySmartFiltering(bestAttempts);
        
        if (filteredAttempts.Count > 0)
        {
            var best = filteredAttempts.First();
            return (best.Result, best.Confidence, $"Best Filtered ({best.Method})", false);
        }
        
        // Fallback to highest confidence
        var fallback = bestAttempts.First();
        return (fallback.Result, fallback.Confidence, $"Highest Confidence ({fallback.Method})", false);
    }
    
    private List<OcrAttempt> ApplySmartFiltering(List<OcrAttempt> attempts)
    {
        var filtered = new List<OcrAttempt>();
        
        foreach (var attempt in attempts)
        {
            // Filter out obviously wrong results
            if (IsValidCaptchaResult(attempt.Result))
            {
                filtered.Add(attempt);
            }
        }
        
        return filtered.Count > 0 ? filtered : attempts; // Return original if all filtered out
    }
    
    private bool IsValidCaptchaResult(string result)
    {
        if (string.IsNullOrEmpty(result))
            return false;
        
        // Length check - most CAPTCHAs are 4-6 characters
        if (result.Length < 3 || result.Length > 8)
            return false;
        
        // Character validity - only alphanumeric and @, =
        if (!result.All(c => char.IsLetterOrDigit(c) || c == '@' || c == '='))
            return false;
        
        // Avoid results with too many repeated characters
        var charGroups = result.GroupBy(c => c);
        if (charGroups.Any(g => g.Count() > result.Length / 2))
            return false;
        
        return true;
    }
    
    private double CalculateConfidence(string result, Bitmap image)
    {
        if (string.IsNullOrEmpty(result))
            return 0.0;
        
        double confidence = 0.5; // Base confidence
        
        // Length-based confidence
        if (result.Length >= 4 && result.Length <= 6)
            confidence += 0.2;
        else if (result.Length < 3 || result.Length > 8)
            confidence -= 0.3;
        
        // Character type diversity
        bool hasLetters = result.Any(char.IsLetter);
        bool hasNumbers = result.Any(char.IsDigit);
        bool hasSpecial = result.Any(c => c == '@' || c == '=');
        
        if (hasLetters && hasNumbers)
            confidence += 0.15;
        if (hasSpecial)
            confidence += 0.1; // Special chars are common in these CAPTCHAs
        
        // Avoid all same case
        if (result.Any(char.IsUpper) && result.Any(char.IsLower))
            confidence += 0.1;
        
        // Penalize suspicious patterns
        if (result.All(c => c == result[0])) // All same character
            confidence -= 0.4;
        
        // Image-based confidence factors
        if (image != null)
        {
            // Prefer results that match expected CAPTCHA characteristics
            double aspectRatio = (double)image.Width / image.Height;
            if (aspectRatio > 2.0 && aspectRatio < 6.0) // Typical CAPTCHA aspect ratio
                confidence += 0.05;
        }
        
        return Math.Max(0.0, Math.Min(1.0, confidence));
    }
    
    private string TryClass283Direct(Bitmap image)
    {
        // This would require accessing Class283 methods directly
        // For now, return empty - would need to implement direct character recognition
        return "";
    }
    
    private Bitmap ApplyHighContrast(Bitmap original)
    {
        var result = new Bitmap(original.Width, original.Height);
        
        for (int x = 0; x < original.Width; x++)
        {
            for (int y = 0; y < original.Height; y++)
            {
                Color pixel = original.GetPixel(x, y);
                
                // Extreme contrast enhancement
                int r = pixel.R > 128 ? 255 : 0;
                int g = pixel.G > 128 ? 255 : 0;
                int b = pixel.B > 128 ? 255 : 0;
                
                result.SetPixel(x, y, Color.FromArgb(r, g, b));
            }
        }
        
        return result;
    }
    
    private Bitmap InvertColors(Bitmap original)
    {
        var result = new Bitmap(original.Width, original.Height);
        
        for (int x = 0; x < original.Width; x++)
        {
            for (int y = 0; y < original.Height; y++)
            {
                Color pixel = original.GetPixel(x, y);
                Color inverted = Color.FromArgb(255 - pixel.R, 255 - pixel.G, 255 - pixel.B);
                result.SetPixel(x, y, inverted);
            }
        }
        
        return result;
    }
    
    private Bitmap ApplyThreshold(Bitmap original)
    {
        var result = new Bitmap(original.Width, original.Height);
        
        for (int x = 0; x < original.Width; x++)
        {
            for (int y = 0; y < original.Height; y++)
            {
                Color pixel = original.GetPixel(x, y);
                int gray = (int)(pixel.R * 0.3 + pixel.G * 0.59 + pixel.B * 0.11);
                
                // Adaptive threshold
                int threshold = 128;
                Color newColor = gray > threshold ? Color.White : Color.Black;
                result.SetPixel(x, y, newColor);
            }
        }
        
        return result;
    }
    
    private Bitmap ApplyEdgeDetection(Bitmap original)
    {
        var result = new Bitmap(original.Width, original.Height);
        
        // Simple edge detection using Sobel operator
        for (int x = 1; x < original.Width - 1; x++)
        {
            for (int y = 1; y < original.Height - 1; y++)
            {
                // Get surrounding pixels
                int[,] gx = { { -1, 0, 1 }, { -2, 0, 2 }, { -1, 0, 1 } };
                int[,] gy = { { -1, -2, -1 }, { 0, 0, 0 }, { 1, 2, 1 } };
                
                int pixelX = 0, pixelY = 0;
                
                for (int i = -1; i <= 1; i++)
                {
                    for (int j = -1; j <= 1; j++)
                    {
                        Color pixel = original.GetPixel(x + i, y + j);
                        int gray = (int)(pixel.R * 0.3 + pixel.G * 0.59 + pixel.B * 0.11);
                        
                        pixelX += gx[i + 1, j + 1] * gray;
                        pixelY += gy[i + 1, j + 1] * gray;
                    }
                }
                
                int magnitude = (int)Math.Sqrt(pixelX * pixelX + pixelY * pixelY);
                magnitude = Math.Min(255, Math.Max(0, magnitude));
                
                result.SetPixel(x, y, Color.FromArgb(magnitude, magnitude, magnitude));
            }
        }
        
        return result;
    }
    
    // Public method for testing individual components
    public List<OcrAttempt> GetAllAttempts(Bitmap image)
    {
        var result = SolveCaptcha(image);
        return result.Attempts;
    }
    
    // Method to get detailed analysis
    public string GetDetailedAnalysis(Bitmap image)
    {
        var result = SolveCaptcha(image);
        var analysis = $"Final Result: '{result.FinalResult}' (Confidence: {result.Confidence:F2})\n";
        analysis += $"Method: {result.Method}\n";
        analysis += $"Used Voting: {result.UsedVoting}\n\n";
        
        analysis += "All Attempts:\n";
        foreach (var attempt in result.Attempts.OrderByDescending(a => a.Confidence))
        {
            analysis += $"  {attempt.Method}: '{attempt.Result}' (Confidence: {attempt.Confidence:F2})\n";
        }
        
        return analysis;
    }
}