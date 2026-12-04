// Create a reusable configuration file that stores default PdfSaveOptions values for all MHTML conversions.

using System;
using System.IO;
using System.Collections.Generic;
using System.Drawing;

class Program
{
    static void Main()
    {
        try
        {
            // Paths
            string configPath = "pdfOptions.config";
            string mhtmlPath = "sample.mhtml";
            string outputPdfPath = "output.pdf";

            // Ensure sample MHTML file exists
            if (!File.Exists(mhtmlPath))
            {
                string sampleMhtml = @"From: <http://example.com>
Subject: Sample MHTML
Date: Thu, 1 Jan 1970 00:00:00 GMT
MIME-Version: 1.0
Content-Type: multipart/related; boundary=""----=_NextPart_000_0000""; type=""text/html""

------=_NextPart_000_0000
Content-Type: text/html; charset=""utf-8""
Content-Transfer-Encoding: quoted-printable

<html><body><h1>Hello, MHTML!</h1></body></html>

------=_NextPart_000_0000--";
                File.WriteAllText(mhtmlPath, sampleMhtml);
            }

            // Load default PDF save options from configuration file
            Aspose.Html.Saving.PdfSaveOptions pdfOptions = LoadPdfSaveOptions(configPath);

            // Convert MHTML to PDF using the loaded options
            using (FileStream mhtmlStream = File.OpenRead(mhtmlPath))
            {
                Aspose.Html.Converters.Converter.ConvertMHTML(mhtmlStream, pdfOptions, outputPdfPath);
            }

            Console.WriteLine($"Conversion completed. PDF saved to '{outputPdfPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    static Aspose.Html.Saving.PdfSaveOptions LoadPdfSaveOptions(string configFilePath)
    {
        var options = new Aspose.Html.Saving.PdfSaveOptions();

        // Set some sensible defaults
        options.BackgroundColor = Color.White;
        options.JpegQuality = 90;
        options.HorizontalResolution = 300;
        options.VerticalResolution = 300;

        if (!File.Exists(configFilePath))
        {
            // Create a default config file for future runs
            var defaultLines = new List<string>
            {
                "BackgroundColor=White",
                "JpegQuality=90",
                "HorizontalResolution=300",
                "VerticalResolution=300"
            };
            File.WriteAllLines(configFilePath, defaultLines);
            return options;
        }

        foreach (var line in File.ReadAllLines(configFilePath))
        {
            if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith("#"))
                continue;

            var parts = line.Split(new[] { '=' }, 2);
            if (parts.Length != 2)
                continue;

            string key = parts[0].Trim();
            string value = parts[1].Trim();

            switch (key)
            {
                case "BackgroundColor":
                    // Try to parse known color name
                    Color bg = Color.FromName(value);
                    if (bg.IsKnownColor)
                        options.BackgroundColor = bg;
                    break;
                case "JpegQuality":
                    if (int.TryParse(value, out int jpegQuality))
                        options.JpegQuality = jpegQuality;
                    break;
                case "HorizontalResolution":
                    if (int.TryParse(value, out int hRes))
                        options.HorizontalResolution = hRes;
                    break;
                case "VerticalResolution":
                    if (int.TryParse(value, out int vRes))
                        options.VerticalResolution = vRes;
                    break;
                // Add more option parsing as needed
            }
        }

        return options;
    }
}