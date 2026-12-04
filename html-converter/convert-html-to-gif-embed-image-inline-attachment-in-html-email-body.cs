// Convert HTML to GIF and embed the resulting image as an inline attachment in an HTML email body.

using System;
using System.IO;
using System.Net.Mail;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare sample HTML file
            string htmlPath = "sample.html";
            if (!File.Exists(htmlPath))
            {
                File.WriteAllText(htmlPath, "<html><body><h1>Sample HTML</h1></body></html>");
            }

            // Convert HTML to GIF
            string gifPath = "output.gif";
            var document = new Aspose.Html.HTMLDocument(htmlPath);
            var options = new Aspose.Html.Saving.ImageSaveOptions(Aspose.Html.Rendering.Image.ImageFormat.Gif);
            Aspose.Html.Converters.Converter.ConvertHTML(document, options, gifPath);

            // Create email with inline GIF
            string htmlBody = "<html><body><h1>Hello</h1><img src=\"cid:myImage\" /></body></html>";
            var message = new MailMessage();
            message.From = new MailAddress("sender@example.com");
            message.To.Add("recipient@example.com");
            message.Subject = "HTML Email with Inline GIF";

            var alternateView = AlternateView.CreateAlternateViewFromString(htmlBody, null, "text/html");
            var linkedResource = new LinkedResource(gifPath);
            linkedResource.ContentId = "myImage";
            linkedResource.ContentType.MediaType = "image/gif";
            alternateView.LinkedResources.Add(linkedResource);
            message.AlternateViews.Add(alternateView);

            // For demonstration, output email details (no actual sending)
            Console.WriteLine("Email prepared successfully.");
            Console.WriteLine("Subject: " + message.Subject);
            Console.WriteLine("From: " + message.From);
            Console.WriteLine("To: " + string.Join(", ", message.To));
            Console.WriteLine("Body contains inline image with Content-ID: myImage");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}