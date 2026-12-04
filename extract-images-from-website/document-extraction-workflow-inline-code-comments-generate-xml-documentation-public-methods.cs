// Document the extraction workflow with inline code comments and generate XML documentation for public methods.

using System;
using System.IO;
using System.Text;

/// <summary>
/// Demonstrates an extraction workflow using Aspose.HTML:
/// - Loads HTML content.
/// - Extracts image source URLs via XPath and logs them.
/// - Performs accessibility validation and saves the report as XML.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the console application.
    /// </summary>
    static void Main()
    {
        try
        {
            // Define sample HTML content and a base URL.
            string htmlContent = @"<!DOCTYPE html>
<html>
<head><title>Sample</title></head>
<body>
    <h1>Demo</h1>
    <img src=""https://example.com/image1.png"" alt=""Image 1"" />
    <img src=""images/image2.jpg"" alt=""Image 2"" />
</body>
</html>";
            string baseUrl = "about:blank";

            // Path for the log file.
            string logPath = "extraction_log.txt";

            // Ensure previous log is cleared.
            if (File.Exists(logPath))
                File.Delete(logPath);

            // Create the HTML document from the inline content.
            using (Aspose.Html.HTMLDocument document = CreateDocument(htmlContent, baseUrl))
            {
                // Extract image sources and log them.
                ExtractImageSources(document, logPath);

                // Validate accessibility and log the XML report.
                ValidateAccessibility(document, logPath);
            }

            Console.WriteLine("Extraction and validation completed successfully.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    /// <summary>
    /// Creates an <see cref="Aspose.Html.HTMLDocument"/> from HTML markup.
    /// </summary>
    /// <param name="htmlContent">The HTML markup to load.</param>
    /// <param name="baseUrl">The base URL used for resolving relative resources.</param>
    /// <returns>A new instance of <see cref="Aspose.Html.HTMLDocument"/>.</returns>
    static Aspose.Html.HTMLDocument CreateDocument(string htmlContent, string baseUrl)
    {
        // Use the two‑argument constructor to load inline HTML.
        return new Aspose.Html.HTMLDocument(htmlContent, baseUrl);
    }

    /// <summary>
    /// Extracts all image source URLs from the document using XPath and appends them to a log file.
    /// </summary>
    /// <param name="document">The HTML document to process.</param>
    /// <param name="logPath">The file path where extracted URLs are logged.</param>
    static void ExtractImageSources(Aspose.Html.HTMLDocument document, string logPath)
    {
        // XPath expression to select all <img> elements.
        const string xpath = "//img";

        // Evaluate the XPath expression.
        Aspose.Html.Dom.XPath.IXPathResult result = document.Evaluate(
            xpath,
            document,
            document.CreateNSResolver(document),
            Aspose.Html.Dom.XPath.XPathResultType.Any,
            null);

        // Iterate over the resulting nodes.
        Aspose.Html.Dom.Node node;
        while ((node = result.IterateNext()) != null)
        {
            // Cast the node to an image element.
            Aspose.Html.HTMLImageElement img = (Aspose.Html.HTMLImageElement)node;
            // Log the src attribute.
            File.AppendAllText(logPath, img.Src + Environment.NewLine);
        }
    }

    /// <summary>
    /// Performs accessibility validation on the document and appends the XML report to the log file.
    /// </summary>
    /// <param name="document">The HTML document to validate.</param>
    /// <param name="logPath">The file path where the validation report is appended.</param>
    static void ValidateAccessibility(Aspose.Html.HTMLDocument document, string logPath)
    {
        // Create an accessibility validator using the default rule set.
        Aspose.Html.Accessibility.AccessibilityValidator validator = new Aspose.Html.Accessibility.WebAccessibility().CreateValidator();

        // Run validation.
        Aspose.Html.Accessibility.Results.ValidationResult validationResult = validator.Validate(document);

        // Serialize the result to XML using a StringWriter.
        using (StringWriter sw = new StringWriter(new StringBuilder()))
        {
            validationResult.SaveTo(sw, Aspose.Html.Accessibility.Saving.ValidationResultSaveFormat.XML);
            // Append the XML report to the log.
            File.AppendAllText(logPath, sw.ToString() + Environment.NewLine);
        }
    }
}