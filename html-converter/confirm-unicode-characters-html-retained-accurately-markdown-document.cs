// Confirm that Unicode characters in HTML are retained accurately in the resulting Markdown document.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><body><p>Unicode test: 測試, тест, اختبار, 😊</p></body></html>";
            string baseUri = "about:blank";
            Aspose.Html.Saving.MarkdownSaveOptions options = new Aspose.Html.Saving.MarkdownSaveOptions();
            string tempPath = System.IO.Path.GetTempFileName();

            Aspose.Html.Converters.Converter.ConvertHTML(htmlContent, baseUri, options, tempPath);

            string markdown = System.IO.File.ReadAllText(tempPath);
            System.IO.File.Delete(tempPath);

            bool allUnicodePresent = markdown.Contains("測試") && markdown.Contains("тест") && markdown.Contains("اختبار") && markdown.Contains("😊");
            System.Console.WriteLine("Unicode characters retained in Markdown: " + allUnicodePresent);
        }
        catch (Exception ex)
        {
            System.Console.WriteLine("Error: " + ex.Message);
        }
    }
}