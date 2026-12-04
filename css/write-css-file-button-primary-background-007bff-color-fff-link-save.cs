// Write CSS file containing .button-primary { background: #007bff; color: #fff; }, link, save.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            string cssContent = ".button-primary { background: #007bff; color: #fff; }";
            string outputPath = "button-primary.css";

            File.WriteAllText(outputPath, cssContent);
            Console.WriteLine($"CSS file saved to: {Path.GetFullPath(outputPath)}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}