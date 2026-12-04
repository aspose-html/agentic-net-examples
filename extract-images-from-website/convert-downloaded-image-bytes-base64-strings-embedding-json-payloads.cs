// Convert downloaded image bytes to Base64 strings for embedding into JSON payloads.

using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            // Sample image URL (replace with actual URL as needed)
            string imageUrl = "https://example.com/sample.png";

            using var httpClient = new HttpClient();
            byte[] imageBytes = await httpClient.GetByteArrayAsync(imageUrl);

            string base64String = Convert.ToBase64String(imageBytes);

            var jsonPayload = new { imageBase64 = base64String };
            string json = JsonSerializer.Serialize(jsonPayload);

            Console.WriteLine(json);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}