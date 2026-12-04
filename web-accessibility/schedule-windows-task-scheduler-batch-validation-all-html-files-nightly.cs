// Schedule a Windows Task Scheduler job that runs batch validation on all HTML files nightly.

using System;
using System.IO;
using Aspose.Html;
using Aspose.Html.Accessibility;
using Aspose.Html.Accessibility.Results;
using Aspose.Html.Net;

class Program
{
    static void Main()
    {
        try
        {
            string inputFolder = "InputHtml";
            string outputFolder = "ValidationReports";

            Directory.CreateDirectory(inputFolder);
            Directory.CreateDirectory(outputFolder);

            foreach (string htmlPath in Directory.GetFiles(inputFolder, "*.html"))
            {
                using (Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(htmlPath))
                {
                    // Optional: add network logging
                    Aspose.Html.Configuration configuration = new Aspose.Html.Configuration();
                    Aspose.Html.Services.INetworkService network = configuration.GetService<Aspose.Html.Services.INetworkService>();
                    network.MessageHandlers.Add(new LogHandler());

                    // Load document with configuration to enable logging
                    using (Aspose.Html.HTMLDocument docWithConfig = new Aspose.Html.HTMLDocument(htmlPath, configuration))
                    {
                        WebAccessibility webAcc = new WebAccessibility();
                        ValidationBuilder builder = ValidationBuilder.All;
                        AccessibilityValidator validator = webAcc.CreateValidator(builder);
                        ValidationResult result = validator.Validate(docWithConfig);

                        string reportPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(htmlPath) + "_report.txt");
                        using (StreamWriter writer = new StreamWriter(reportPath))
                        {
                            result.SaveTo(writer);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}

class LogHandler : Aspose.Html.Net.MessageHandler
{
    public override void Invoke(Aspose.Html.Net.INetworkOperationContext context)
    {
        Next(context);
        Console.WriteLine(context.Request.RequestUri + " | " + context.Response.StatusCode);
    }
}