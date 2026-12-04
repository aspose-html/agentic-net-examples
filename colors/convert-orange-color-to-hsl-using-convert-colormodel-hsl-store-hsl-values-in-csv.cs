// Convert an orange Color to HSL using Convert(ColorModel.Hsl) and store H, S, L values in a CSV file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create orange color
            Aspose.Html.Drawing.Color orange = Aspose.Html.Drawing.Color.FromString("orange");
            // Convert to HSL
            Aspose.Html.Drawing.IColorComponents hslComponents = orange.Convert(Aspose.Html.Drawing.ColorModel.Hsl);
            float[] components = hslComponents.Components;

            // Prepare CSV content
            string csvContent = "Hue,Saturation,Lightness" + System.Environment.NewLine +
                                components[0] + "," + components[1] + "," + components[2];

            // Save to file
            string outputPath = "color_hsl.csv";
            System.IO.File.WriteAllText(outputPath, csvContent);

            Console.WriteLine("HSL values saved to " + outputPath);
        }
        catch (System.Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}