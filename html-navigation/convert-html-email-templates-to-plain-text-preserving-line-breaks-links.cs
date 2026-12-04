// Convert HTML email templates to plain text while preserving line breaks and links.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><head><meta charset=\"UTF-8\"><title>Email</title></head><body><h1>Welcome</h1><p>Hello, this is an <a href=\"https://example.com\">example link</a> in the email.</p><p>Best regards,<br/>Team</p></body></html>";
            string baseUri = "about:blank";
            string outputPath = "email.txt";

            Aspose.Html.Saving.TextSaveOptions options = new Aspose.Html.Saving.TextSaveOptions();

            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, baseUri, options, outputPath);

            System.Console.WriteLine("Conversion completed. Output saved to " + outputPath);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}