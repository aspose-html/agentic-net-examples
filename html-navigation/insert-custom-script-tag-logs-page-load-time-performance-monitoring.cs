// Insert a custom script tag that logs page load time for performance monitoring.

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
            string htmlContent = "<!DOCTYPE html><html><head><title>Test</title></head><body><h1>Hello</h1></body></html>";
            HTMLDocument document = new HTMLDocument(htmlContent, "about:blank");

            HTMLElement scriptElement = (HTMLElement)document.CreateElement("script");
            scriptElement.InnerHTML = "window.addEventListener('load', function(){ console.log('Page loaded in ' + performance.now() + ' ms'); });";

            HTMLCollection headCollection = document.GetElementsByTagName("head");
            if (headCollection.Length > 0)
            {
                HTMLHeadElement head = (HTMLHeadElement)headCollection[0];
                head.AppendChild(scriptElement);
            }
            else
            {
                // If no <head>, append to <html>
                Node htmlNode = document.DocumentElement;
                htmlNode.AppendChild(scriptElement);
            }

            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "output.html");
            document.Save(outputPath);
            Console.WriteLine("Document saved to: " + outputPath);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}