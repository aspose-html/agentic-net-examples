// Open page.html, set disabled='true' on all button elements, and save buttons_disabled.html.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Collections;
using Aspose.Html.Dom;

class Program
{
    static void Main()
    {
        try
        {
            string inputPath = "page.html";
            string outputPath = "buttons_disabled.html";

            if (!File.Exists(inputPath))
            {
                string sampleHtml = "<!DOCTYPE html><html><head><title>Sample</title></head><body><button>Click me</button><button>Another</button></body></html>";
                File.WriteAllText(inputPath, sampleHtml);
            }

            using (HTMLDocument document = new HTMLDocument(inputPath))
            {
                HTMLCollection buttons = document.GetElementsByTagName("button");
                for (int i = 0; i < buttons.Length; i++)
                {
                    HTMLElement button = buttons[i] as HTMLElement;
                    if (button != null)
                    {
                        button.SetAttribute("disabled", "true");
                    }
                }

                document.Save(outputPath);
            }

            Console.WriteLine("Buttons disabled and saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}