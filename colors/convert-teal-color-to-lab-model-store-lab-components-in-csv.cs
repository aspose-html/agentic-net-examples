// Convert a teal Color to Lab model using Convert(ColorModel.Lab) and store Lab components in a CSV file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define the output CSV file path
            string csvPath = "lab_output.csv";

            // Create a teal color using Aspose.Html.Drawing.Color
            Aspose.Html.Drawing.Color tealColor = Aspose.Html.Drawing.Color.FromString("teal");

            // Convert the color to Lab color model
            Aspose.Html.Drawing.IColorComponents labComponents = tealColor.Convert(Aspose.Html.Drawing.ColorModel.Lab);

            // Retrieve the Lab components (L, a, b)
            float[] components = labComponents.Components;

            // Prepare CSV content
            string csvHeader = "L,a,b";
            string csvLine = $"{components[0]},{components[1]},{components[2]}";
            string csvContent = $"{csvHeader}{Environment.NewLine}{csvLine}";

            // Write the CSV file
            File.WriteAllText(csvPath, csvContent);

            Console.WriteLine($"Lab components saved to '{csvPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}