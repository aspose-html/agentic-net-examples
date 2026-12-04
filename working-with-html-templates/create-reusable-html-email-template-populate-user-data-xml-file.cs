// Create a reusable HTML email template and populate it with user data from an XML file.

using System;
using System.IO;

class Program
{
    static void Main()
    {
        try
        {
            // Define file paths
            string templatePath = "email_template.html";
            string dataPath = "user_data.xml";
            string outputPath = "email_output.html";

            // Create a simple HTML email template if it does not exist
            if (!File.Exists(templatePath))
            {
                string templateContent = @"
<!DOCTYPE html>
<html>
<head>
    <meta charset=""UTF-8"">
    <title>Welcome Email</title>
</head>
<body>
    <h1>Hello {{FirstName}} {{LastName}}!</h1>
    <p>We are glad to have you with us.</p>
</body>
</html>";
                File.WriteAllText(templatePath, templateContent);
            }

            // Create a simple XML data file if it does not exist
            if (!File.Exists(dataPath))
            {
                string xmlContent = @"
<User>
    <FirstName>John</FirstName>
    <LastName>Doe</LastName>
</User>";
                File.WriteAllText(dataPath, xmlContent);
            }

            // Load template data from XML
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(dataPath);

            // Load template options (default)
            Aspose.Html.Loading.TemplateLoadOptions options = new Aspose.Html.Loading.TemplateLoadOptions();

            // Load the HTML template document
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(templatePath, new Aspose.Html.Configuration());

            // Perform template conversion
            Aspose.Html.Converters.Converter.ConvertTemplate(document, templateData, options, outputPath);

            // Clean up
            document.Dispose();

            Console.WriteLine("Email template generated successfully at: " + Path.GetFullPath(outputPath));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}