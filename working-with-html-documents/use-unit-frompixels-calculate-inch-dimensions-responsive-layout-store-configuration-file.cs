// Use Unit.FromPixels to calculate inch dimensions for a responsive layout and store them in a configuration file.

using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // ✔ Use predefined pixel values
            double widthPixels = 800;
            double heightPixels = 600;

            const double ppi = 96.0;

            // Convert to inches using Unit.FromPixels
            var widthLength = Aspose.Html.Drawing.Unit.FromPixels(widthPixels);
            var heightLength = Aspose.Html.Drawing.Unit.FromPixels(heightPixels);
            double widthInches = widthLength.GetValue(Aspose.Html.Drawing.UnitType.In);
            double heightInches = heightLength.GetValue(Aspose.Html.Drawing.UnitType.In);

            // Output results
            Console.WriteLine($"Width in inches: {widthInches}");
            Console.WriteLine($"Height in inches: {heightInches}");

            // Store dimensions in a simple configuration file
            string configPath = "layoutConfig.txt";
            var configLines = new List<string>
            {
                $"WidthPixels={widthPixels}",
                $"HeightPixels={heightPixels}",
                $"PPI={ppi}",
                $"WidthInches={widthInches}",
                $"HeightInches={heightInches}"
            };
            File.WriteAllLines(configPath, configLines);
            Console.WriteLine($"Configuration saved to {configPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}