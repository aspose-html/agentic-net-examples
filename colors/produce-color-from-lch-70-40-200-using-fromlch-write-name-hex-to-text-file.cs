// Produce a Color from Lch (70,40,200) using FromLch, write its name and hex string to a text file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            var color = Aspose.Html.Drawing.Color.FromLch(70f, 40f, 200f);
            string name = color.ToName();
            string hex = color.ToRgbHexString();
            string content = $"Name: {name}{Environment.NewLine}Hex: {hex}";
            string outputPath = "color_info.txt";
            File.WriteAllText(outputPath, content);
            Console.WriteLine($"Color information written to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}