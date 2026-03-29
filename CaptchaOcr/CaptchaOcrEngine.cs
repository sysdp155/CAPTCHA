using System;
using System.Drawing;
using System.IO;

namespace CaptchaOcr
{
    /// <summary>
    /// Main OCR engine for detecting text from CAPTCHA images
    /// </summary>
    public class CaptchaOcrEngine
    {
        private readonly Ocr2 _ocr;

        /// <summary>
        /// Initializes a new instance of the CaptchaOcrEngine
        /// </summary>
        public CaptchaOcrEngine()
        {
            _ocr = new Ocr2();
        }

        /// <summary>
        /// Detects text from a base64 encoded image string
        /// </summary>
        /// <param name="base64Image">Base64 encoded image string</param>
        /// <returns>Detected text from the CAPTCHA image</returns>
        public string DetectText(string base64Image)
        {
            if (string.IsNullOrEmpty(base64Image))
                throw new ArgumentException("Base64 image string cannot be null or empty", nameof(base64Image));

            try
            {
                // Handle data URL format (data:image/png;base64,...)
                if (base64Image.Contains(","))
                {
                    base64Image = base64Image.Split(',')[1];
                }

                // Convert base64 to image
                byte[] imageBytes = Convert.FromBase64String(base64Image);
                
                using (var memoryStream = new MemoryStream(imageBytes))
                using (var image = Image.FromStream(memoryStream))
                using (var bitmap = new Bitmap(image))
                {
                    // Use the OCR engine to detect text
                    return _ocr.solve(bitmap);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to process image: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Detects text from multiple base64 encoded images
        /// </summary>
        /// <param name="base64Images">Array of base64 encoded image strings</param>
        /// <returns>Array of detected text strings</returns>
        public string[] DetectTextBatch(string[] base64Images)
        {
            if (base64Images == null)
                throw new ArgumentNullException(nameof(base64Images));

            var results = new string[base64Images.Length];
            
            for (int i = 0; i < base64Images.Length; i++)
            {
                try
                {
                    results[i] = DetectText(base64Images[i]);
                }
                catch (Exception ex)
                {
                    results[i] = $"ERROR: {ex.Message}";
                }
            }

            return results;
        }

        /// <summary>
        /// Processes base64 images from a delimited string (like from Base64.txt)
        /// </summary>
        /// <param name="delimitedBase64String">String containing base64 images separated by delimiter</param>
        /// <param name="delimiter">Delimiter used to separate images (default: "|---|")</param>
        /// <returns>Array of detected text strings</returns>
        public string[] ProcessDelimitedBase64String(string delimitedBase64String, string delimiter = "|---|")
        {
            if (string.IsNullOrEmpty(delimitedBase64String))
                throw new ArgumentException("Delimited base64 string cannot be null or empty", nameof(delimitedBase64String));

            var base64Images = delimitedBase64String.Split(new[] { delimiter }, StringSplitOptions.RemoveEmptyEntries);
            return DetectTextBatch(base64Images);
        }
    }
}