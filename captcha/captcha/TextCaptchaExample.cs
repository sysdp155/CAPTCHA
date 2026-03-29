using Newtonsoft.Json;
using System;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using Image = System.Drawing.Image;

public class TextCaptchaExample
{
    // HttpClient with BaseAddress
    private static readonly HttpClient client = new HttpClient()
    {
        BaseAddress = new Uri("https://decaptcha.net") // <-- API base URL
    };

    private const string ApiUrl = "/api/captcha"; // relative path
    private const string ApiKey = "W#2q&WWD)5TKq3o(R^sm#JO*z02t5NqF"; // <-- your API key

    // Response models
    public class CaptchaResponse
    {
        public bool isSuccess { get; set; }
        public CaptchaData data { get; set; }
        public string errorMessage { get; set; }
    }

    public class CaptchaData
    {
        public string prediction { get; set; }
    }

    // ✅ SolveCaptcha method
    public static async Task<string> SolveCaptcha(string base64Image, string providerCode = null)
    {
        string result = string.Empty;
        try
        {
            MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(base64Image));
            Image image;
            try
            {
                image = Image.FromStream(memoryStream);
            }
            finally
            {
                ((IDisposable)memoryStream).Dispose();
            }
            Ocr2 ocr = new Ocr2();
            new Bitmap(image);
            result = ocr.solve((Bitmap)image);
        }
        catch (Exception)
        {
        }
        return result;


        client.DefaultRequestHeaders.Remove("x-api-key");
        client.DefaultRequestHeaders.Add("x-api-key", ApiKey);

        // Prepare payload
        var payload = new
        {
            image = base64Image,
            providerCode = providerCode
        };

        var content = new StringContent(
            JsonConvert.SerializeObject(payload),
            Encoding.UTF8,
            "application/json"
        );

        // Send POST request
        var response = await client.PostAsync(ApiUrl, content);

        if (!response.IsSuccessStatusCode)
            throw new Exception("HTTP Error: " + response.StatusCode);

        var responseString = await response.Content.ReadAsStringAsync();
        //var result = JsonConvert.DeserializeObject<CaptchaResponse>(responseString);

        //if (!result.isSuccess)
       //     throw new Exception("API Error: " + result.errorMessage);

      //  return result.data.prediction;
    }

    // ✅ Helper: Convert image file to Base64
    public static string ImageToBase64(string filePath)
    {
        byte[] imageBytes = File.ReadAllBytes(filePath);
        return Convert.ToBase64String(imageBytes);
    }
}