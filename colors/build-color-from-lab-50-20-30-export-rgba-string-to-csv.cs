// Build a Color from Lab values (50,20,30) using FromLab and export its RGBA string to a CSV file.

using System;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Create a color from Lab values (L=50, a=20, b=30)
            Aspose.Html.Drawing.Color color = Aspose.Html.Drawing.Color.FromLab(50f, 20f, 30f);
            string rgbaString = color.ToRgbaString();

            // Prepare output folder and CSV file path
            string outputFolder = "Output";
            if (!System.IO.Directory.Exists(outputFolder))
                System.IO.Directory.CreateDirectory(outputFolder);
            string csvPath = System.IO.Path.Combine(outputFolder, "color.csv");

            // Write RGBA string to CSV
            string csvContent = "RGBA\n" + rgbaString;
            System.IO.File.WriteAllText(csvPath, csvContent);

            System.Console.WriteLine($"RGBA string saved to: {csvPath}");
        }
        catch (Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}