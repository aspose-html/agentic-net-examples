// Convert pixel dimensions to centimeters and store the results in a JSON configuration file.

using System;
using System.IO;
using System.Text.Json;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Predefined pixel values
            double widthPixels = 800;
            double heightPixels = 600;
            const double ppi = 96.0;

            // Convert to inches
            double widthInches = widthPixels / ppi;
            double heightInches = heightPixels / ppi;

            // Convert to centimeters
            double widthCentimeters = widthInches * 2.54;
            double heightCentimeters = heightInches * 2.54;

            // Convert to millimeters
            double widthMillimeters = widthCentimeters * 10.0;
            double heightMillimeters = heightCentimeters * 10.0;

            // Convert to points
            double widthPoints = widthInches * 72.0;
            double heightPoints = heightInches * 72.0;

            // Convert to picas
            double widthPicas = widthInches * 6.0;
            double heightPicas = heightInches * 6.0;

            // Prepare result object
            var result = new
            {
                widthPixels,
                heightPixels,
                widthInches = Math.Round(widthInches, 4),
                heightInches = Math.Round(heightInches, 4),
                widthCentimeters = Math.Round(widthCentimeters, 4),
                heightCentimeters = Math.Round(heightCentimeters, 4),
                widthMillimeters = Math.Round(widthMillimeters, 4),
                heightMillimeters = Math.Round(heightMillimeters, 4),
                widthPoints = Math.Round(widthPoints, 4),
                heightPoints = Math.Round(heightPoints, 4),
                widthPicas = Math.Round(widthPicas, 4),
                heightPicas = Math.Round(heightPicas, 4)
            };

            // Serialize to JSON
            string json = JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true });
            Console.WriteLine(json);

            // Store JSON configuration file
            string outputPath = "config.json";
            File.WriteAllText(outputPath, json);
            Console.WriteLine($"Configuration saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}