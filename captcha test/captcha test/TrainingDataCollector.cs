using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Linq;

public class TrainingDataCollector
{
    public class TrainingExample
    {
        public string ImageBase64 { get; set; }
        public string CorrectText { get; set; }
        public string CaptchaType { get; set; }
        public DateTime Timestamp { get; set; }
    }
    
    private List<TrainingExample> trainingData = new List<TrainingExample>();
    private string dataFilePath = "training_data.json";
    
    public void AddTrainingExample(string imageBase64, string correctText, string captchaType)
    {
        trainingData.Add(new TrainingExample
        {
            ImageBase64 = imageBase64,
            CorrectText = correctText,
            CaptchaType = captchaType,
            Timestamp = DateTime.Now
        });
        
        SaveTrainingData();
    }
    
    public void SaveTrainingData()
    {
        try
        {
            var json = JsonSerializer.Serialize(trainingData, new JsonSerializerOptions 
            { 
                WriteIndented = true 
            });
            File.WriteAllText(dataFilePath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving training data: {ex.Message}");
        }
    }
    
    public void LoadTrainingData()
    {
        try
        {
            if (File.Exists(dataFilePath))
            {
                var json = File.ReadAllText(dataFilePath);
                trainingData = JsonSerializer.Deserialize<List<TrainingExample>>(json) ?? new List<TrainingExample>();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading training data: {ex.Message}");
            trainingData = new List<TrainingExample>();
        }
    }
    
    public List<TrainingExample> GetTrainingData()
    {
        return trainingData;
    }
    
    public void ExportForRetraining(string outputPath)
    {
        try
        {
            Directory.CreateDirectory(outputPath);
            
            for (int i = 0; i < trainingData.Count; i++)
            {
                var example = trainingData[i];
                
                // Save image
                byte[] imageBytes = Convert.FromBase64String(example.ImageBase64.Split(',').Last());
                using (var ms = new MemoryStream(imageBytes))
                {
                    using (var image = Image.FromStream(ms))
                    {
                        string filename = $"{example.CorrectText}_{i:D4}.png";
                        image.Save(Path.Combine(outputPath, filename), System.Drawing.Imaging.ImageFormat.Png);
                    }
                }
            }
            
            // Save labels file
            var labels = trainingData.Select((example, index) => 
                $"{example.CorrectText}_{index:D4}.png\t{example.CorrectText}").ToList();
            File.WriteAllLines(Path.Combine(outputPath, "labels.txt"), labels);
            
            Console.WriteLine($"Exported {trainingData.Count} training examples to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error exporting training data: {ex.Message}");
        }
    }
}