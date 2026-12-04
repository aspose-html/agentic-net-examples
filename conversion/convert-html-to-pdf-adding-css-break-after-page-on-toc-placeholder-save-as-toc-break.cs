// Convert HTML to PDF adding CSS break-after: page on TOC placeholder and save as toc_break.pdf.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Saving;

class Program
{
    static void Main()
    {
        try
        {
            string sourcePath = "sample.html";
            string savePath = "toc_break.pdf";

            if (!File.Exists(sourcePath))
            {
                string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <meta charset=""utf-8"" />
    <title>Sample Document</title>
    <style>
        .toc { break-after: page; }
    </style>
</head>
<body>
    <div class=""toc"">
        <h1>Table of Contents</h1>
        <ul>
            <li>Section 1</li>
            <li>Section 2</li>
        </ul>
    </div>
    <h2>Section 1</h2>
    <p>Content of section 1.</p>
    <h2>Section 2</h2>
    <p>Content of section 2.</p>
</body>
</html>";
                File.WriteAllText(sourcePath, htmlContent);
            }

            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath);
            Aspose.Html.Saving.PdfSaveOptions options = new Aspose.Html.Saving.PdfSaveOptions();
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, savePath);
            Console.WriteLine("Conversion completed successfully. PDF saved to: " + Path.GetFullPath(savePath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}