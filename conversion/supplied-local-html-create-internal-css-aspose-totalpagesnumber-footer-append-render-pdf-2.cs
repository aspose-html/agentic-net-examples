// Using supplied local HTML, create internal CSS with -aspose- totalPagesNumber() in footer, append, render PDF.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Saving;
using Aspose.Html.Drawing;
using Aspose.Html.Dom;
using Aspose.Html.Collections;
using Aspose.Html.Converters;

class Program
{
    static void Main()
    {
        try
        {
            // Define input and output paths
            string inputPath = "sample.html";
            string outputPath = "result.pdf";

            // Create a minimal HTML file if it does not exist
            if (!File.Exists(inputPath))
            {
                string minimalHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p>Hello World</p></body></html>";
                File.WriteAllText(inputPath, minimalHtml);
            }

            // Load the HTML document from the local file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Locate the <head> element
            HTMLCollection headCollection = document.GetElementsByTagName("head");
            if (headCollection.Length == 0)
            {
                throw new InvalidOperationException("The HTML document does not contain a <head> element.");
            }
            Element headElement = headCollection[0] as Element;
            if (headElement == null)
            {
                throw new InvalidOperationException("Unable to cast the <head> node to Element.");
            }

            // Create a <style> element with internal CSS using -aspose- totalPagesNumber()
            Element styleElement = document.CreateElement("style") as Element;
            if (styleElement == null)
            {
                throw new InvalidOperationException("Failed to create <style> element.");
            }
            // Cast to HTMLElement to set InnerHTML
            HTMLElement styleHtmlElement = styleElement as HTMLElement;
            if (styleHtmlElement == null)
            {
                throw new InvalidOperationException("Failed to cast <style> element to HTMLElement.");
            }
            string cssContent = @"
footer {
    position: fixed;
    bottom: 0;
    width: 100%;
    text-align: center;
    content: '-aspose- totalPagesNumber()';
}";
            styleHtmlElement.InnerHTML = cssContent;

            // Append the <style> element to the <head>
            headElement.AppendChild(styleHtmlElement);

            // Prepare PDF save options (optional page setup)
            Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();
            // Example page size: A4 (8.27 x 11.69 inches)
            Size pageSize = new Size(Length.FromInches(8.27f), Length.FromInches(11.69f));
            Margin pageMargin = new Margin(Length.FromInches(0.5f));
            Page page = new Page(pageSize, pageMargin);
            pdfOptions.PageSetup.AnyPage = page;
            pdfOptions.BackgroundColor = System.Drawing.Color.White;

            // Convert the modified HTML document to PDF
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPath);

            Console.WriteLine("PDF successfully created at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}