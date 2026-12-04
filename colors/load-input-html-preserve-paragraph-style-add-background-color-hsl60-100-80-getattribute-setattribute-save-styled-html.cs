// Load input.html, preserve existing paragraph style and add background-color hsl(60,100%,80%) via GetAttribute and SetAttribute, save styled.html.

using System;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "input.html";
            string outputPath = "styled.html";

            // Create a minimal sample input file if it does not exist
            if (!System.IO.File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><p style=\"color:red;\">Hello World</p><p>Another paragraph</p></body></html>";
                System.IO.File.WriteAllText(inputPath, sampleHtml);
            }

            // Load the HTML document from file
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(inputPath);

            // Retrieve all <p> elements
            Aspose.Html.Collections.HTMLCollection paragraphs = document.GetElementsByTagName("p");

            for (int i = 0; i < paragraphs.Length; i++)
            {
                Aspose.Html.Dom.Node node = paragraphs[i];
                if (node is Aspose.Html.HTMLElement element)
                {
                    string existingStyle = element.GetAttribute("style");
                    string background = "background-color:hsl(60,100%,80%);";

                    string newStyle;
                    if (string.IsNullOrEmpty(existingStyle))
                    {
                        newStyle = background;
                    }
                    else
                    {
                        // Ensure existing style ends with a semicolon
                        if (!existingStyle.Trim().EndsWith(";"))
                        {
                            existingStyle = existingStyle.Trim() + ";";
                        }
                        newStyle = existingStyle + background;
                    }

                    element.SetAttribute("style", newStyle);
                }
            }

            // Save the modified document
            document.Save(outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}