// Apply WithSaturation to a Color created from FromHsl(0.3,0.6,0.4) and save modified hex strings in a CSV file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a color from HSL values
            Aspose.Html.Drawing.Color originalColor = Aspose.Html.Drawing.Color.FromHsl(0.3f, 0.6f, 0.4f);
            // Apply a new saturation value
            Aspose.Html.Drawing.Color modifiedColor = originalColor.WithSaturation(0.8f);

            // Get hex representations
            string originalHex = originalColor.ToRgbHexString();
            string modifiedHex = modifiedColor.ToRgbHexString();

            // Save to CSV
            string csvPath = "colors.csv";
            using (var writer = new System.IO.StreamWriter(csvPath))
            {
                writer.WriteLine("OriginalHex,ModifiedHex");
                writer.WriteLine($"{originalHex},{modifiedHex}");
            }

            Console.WriteLine($"CSV file created at: {csvPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}