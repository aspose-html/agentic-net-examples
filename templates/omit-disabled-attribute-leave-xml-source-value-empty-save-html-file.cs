// Omit the disabled attribute by leaving its XML source value empty and save the HTML file.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string htmlContent = "<!DOCTYPE html><html><body><input type=\"text\" disabled=\"disabled\" value=\"test\"/></body></html>";
            var document = new Aspose.Html.HTMLDocument(htmlContent, string.Empty);

            var inputs = document.GetElementsByTagName("input");
            for (int i = 0; i < inputs.Length; i++)
            {
                var input = (Aspose.Html.HTMLInputElement)inputs[i];
                if (input.HasAttribute("disabled"))
                {
                    input.SetAttribute("disabled", string.Empty);
                }
            }

            string outputPath = "output.html";
            document.Save(outputPath);
            Console.WriteLine("HTML saved to " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}