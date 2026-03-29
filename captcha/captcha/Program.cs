class Program
{
    static async Task Main(string[] args)
    {
        string base64Image = "iVBORw0KGgoAAAANSUhEUgAAAMsAAAAyCAYAAADyZi/iAAADk0lEQVR42u2cz4dVURzAR0Zm8cQYI09GPC1bRMsxi9m0mGUkGcmIjGT0DyTJ0KJFiwxpleSRJG+RYYyRWSSSWSWRZMwiQ8YYeRKv7+EM1/G97517O+fdO87nw3dz3znnfbnfz/1x7rl3ZAQAAAAAAAAAAAAAIAw9B3IFiFCA0rztdP8t0SqRwxnbN8uLmLL0/OhKHEhsS3QknkksSpxDbGQpKsuExE9niM0SOWw6Y5gxJ2ogSz92JJYlppAFWXz7X1IK6VaB/ktK/4uxC7AXjj9WmuPIgiw+Y7x0htnPO+I6/Vr2MifLq2Fc2viOJT8ds2fQOSv2qsRfRZotiSayIMugMSYldp2h1jz6rTl9fkmcrJMsOX2nJB4pwnw7vHxEFmTpN868UjwLfdovKu3nh3XTHOggMWsFz/IGWZDFZ6yOcqZo5hyZ9522nSHnGuogMa1cls0hC7KY9ndzbnTN9XxTOdJ2PC6/9jSpIucaUrxlZ7j3yJK4LPLzSs5s0OVMmwWlzZXM79eKXK7FyjWwLCfs2LlQaYnIIptHzSyVUgPmUmrW48yxa2eUtDPPahW5hi5m5QEtsqQmi2xqSKwr+988ODzfZ7bIvSdpK/c0ps2pKnKNIMtVZElYFjsl/EnZ9z8kTg8Y94bHA72bVeUaQZZpZElUFlNgEt9zHr5Neo693qd+NqrMNYIsY8iSoCxmoaCy5svwztzMFhhbe0Lfs9taVeYao5iRJTFZhBk7levy2l3/5Dm+tvZrqepckQVC7OCusu1J7Bm3YeeKLBB0B1vuxJ5xqyJX7lkgdAF+NdOxR0SWQrlGkGUGWTizmBmtsSNyZvHOlecsEKIAN5Rt5h2O0RrKUjpXnuBDiAJsKK/5Gt6WFSaiLKVzDbw2bIK1YQnKYrc1tJWzZkq2TrL8T66BZXngfocAWRKRxW4fl/igFGG7TrKUzTVgTtqN/QVkSUiWTBFuKcXwvE6ylMk14JuSe9oZDVkSk8X+bhYoflaK8GmdZCmaa4B38B8r/2P+exxZEpUlU4RflOJYqZMsRXIt+HWXSfuq8G07eaB93eVjdtEmsiQqi23XtMvdXR7WSRbfXAN+N6xrX18eHTBzVwoq9AjKkinCbWWf3q+TLD65BqhjI+O9vG8HIEvismSu13eKrMuqQpZBuRb42uSB/R7Y4beOr0ucLZorsgAAAAAAAAAAAAAAAAAAAAAAAAAAQOX8A5gOB5dzFp7vAAAAAElFTkSuQmCC";
        try
        {
            string captchaText = await TextCaptchaExample.SolveCaptcha(base64Image);
            Console.WriteLine("Captcha Solved: " + captchaText);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}