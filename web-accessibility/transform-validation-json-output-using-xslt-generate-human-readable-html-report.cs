// Transform validation JSON output using XSLT to generate a human‑readable HTML report.

using System;

class Program
{
    static void Main()
    {
        try
        {
            // Create a sample JSON file with validation results
            string jsonPath = "validation.json";
            System.IO.File.WriteAllText(jsonPath, "{\"result\":\"pass\"}");

            // Create a simple XSLT template that transforms the JSON to HTML
            string xsltPath = "template.xslt";
            string xsltContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<xsl:stylesheet version=""1.0"" xmlns:xsl=""http://www.w3.org/1999/XSL/Transform"">
  <xsl:output method=""html"" encoding=""UTF-8""/>
  <xsl:template match=""/"">
    <html><body>
      <h1>Validation Report</h1>
      <p>Result: <xsl:value-of select=""result""/></p>
    </body></html>
  </xsl:template>
</xsl:stylesheet>";
            System.IO.File.WriteAllText(xsltPath, xsltContent);

            // Load the XSLT template content
            string templateContent = System.IO.File.ReadAllText(xsltPath);

            // Configure template load options (default settings)
            Aspose.Html.Loading.TemplateLoadOptions loadOptions = new Aspose.Html.Loading.TemplateLoadOptions();

            // Prepare template data from the JSON file
            Aspose.Html.Converters.TemplateData templateData = new Aspose.Html.Converters.TemplateData(jsonPath);

            // Convert the template with JSON data to an HTMLDocument
            Aspose.Html.HTMLDocument htmlDoc = Aspose.Html.Converters.Converter.ConvertTemplate(templateContent, templateData, loadOptions);

            // Save the generated HTML report
            string outputPath = "report.html";
            htmlDoc.Save(outputPath);

            Console.WriteLine("HTML report generated at: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}