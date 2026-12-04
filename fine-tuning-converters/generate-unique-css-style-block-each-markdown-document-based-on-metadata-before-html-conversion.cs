// Generate a unique CSS style block for each Markdown document based on its metadata before HTML conversion.

using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        try
        {
            // Sample markdown content with simple metadata (title and author)
            string markdownContent = @"---
title: Sample Document
author: John Doe
---
# Hello World

This is a sample markdown document.";
            
            // Generate a unique CSS style based on metadata (e.g., title length)
            // For demonstration, we set the background color based on title length parity
            string title = "Sample Document";
            string backgroundColor = (title.Length % 2 == 0) ? "lightblue" : "lightgreen";
            string css = $"body {{ background-color: {backgroundColor}; }}";

            // Convert markdown to HTMLDocument using a memory stream
            using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(markdownContent)))
            {
                Aspose.Html.HTMLDocument document = Aspose.Html.Converters.Converter.ConvertMarkdown(stream, "about:blank");

                // Ensure <head> element exists
                Aspose.Html.HTMLHeadElement head = document.QuerySelector("head") as Aspose.Html.HTMLHeadElement;
                if (head == null)
                {
                    head = document.CreateElement("head") as Aspose.Html.HTMLHeadElement;
                    document.DocumentElement.AppendChild(head);
                }

                // Create <style> element with the generated CSS
                Aspose.Html.HTMLStyleElement styleElement = document.CreateElement("style") as Aspose.Html.HTMLStyleElement;
                styleElement.TextContent = css;
                head.AppendChild(styleElement);

                // Save the resulting HTML to a file
                string outputPath = "output.html";
                document.Save(outputPath);

                // Output the final HTML to console
                Console.WriteLine(document.DocumentElement.OuterHTML);
                Console.WriteLine("Conversion completed. HTML saved at " + outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}