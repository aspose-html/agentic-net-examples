// Apply a custom HTML template to wrap converted content for a consistent page layout.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Converters;
using Aspose.Html.Loading;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string sourcePath = "source.html";
            string templatePath = "template.html";
            string resultPath = "result.html";

            // Create minimal source HTML if it does not exist
            if (!File.Exists(sourcePath))
            {
                File.WriteAllText(sourcePath, "<div>Hello, World!</div>");
            }

            // Create minimal template HTML if it does not exist
            if (!File.Exists(templatePath))
            {
                // The template can contain a placeholder where the source content will be inserted.
                // For demonstration, we place a comment <!--CONTENT--> that Aspose.Html will replace.
                string templateContent = @"
<!DOCTYPE html>
<html>
<head>
    <title>Wrapped Page</title>
</head>
<body>
    <header><h1>My Site Header</h1></header>
    <!--CONTENT-->
    <footer><p>Footer information</p></footer>
</body>
</html>";
                File.WriteAllText(templatePath, templateContent);
            }

            // Load the source HTML document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(sourcePath, new Aspose.Html.Configuration());

            // Prepare template data
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(templatePath);

            // Load template options (default options are sufficient)
            Aspose.Html.Loading.TemplateLoadOptions options = new Aspose.Html.Loading.TemplateLoadOptions();

            // Apply the template to the source document
            Aspose.Html.HTMLDocument resultDocument = Aspose.Html.Converters.Converter.ConvertTemplate(document, templateData, options);

            // Save the resulting document
            resultDocument.Save(resultPath);

            Console.WriteLine($"Template applied successfully. Result saved to '{resultPath}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("An error occurred: " + ex.Message);
        }
    }
}