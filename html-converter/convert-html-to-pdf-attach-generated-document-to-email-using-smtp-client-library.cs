// Convert HTML to PDF and attach the generated document to an email using SMTP client library.

using System;
using System.IO;
using System.Net.Mail;

class Program
{
    static void Main()
    {
        try
        {
            // Prepare HTML content
            string html = "<html><body><h1>Hello, PDF!</h1><p>This PDF was generated from HTML.</p></body></html>";
            string baseUri = "about:blank";

            // Define output PDF path
            string outputPdfPath = Path.Combine(Path.GetTempPath(), "sample.pdf");

            // Create HTML document from inline content
            Aspose.Html.HTMLDocument document = new Aspose.Html.HTMLDocument(html, baseUri);

            // Set PDF save options
            Aspose.Html.Saving.PdfSaveOptions pdfOptions = new Aspose.Html.Saving.PdfSaveOptions();

            // Convert HTML to PDF and save to file
            Aspose.Html.Converters.Converter.ConvertHTML(document, pdfOptions, outputPdfPath);

            // Prepare email
            MailMessage message = new MailMessage();
            message.From = new MailAddress("sender@example.com");
            message.To.Add(new MailAddress("recipient@example.com"));
            message.Subject = "HTML to PDF Conversion Result";
            message.Body = "Please find the attached PDF generated from HTML.";

            // Attach the generated PDF
            Attachment pdfAttachment = new Attachment(outputPdfPath);
            message.Attachments.Add(pdfAttachment);

            // Configure SMTP client (adjust host/port as needed)
            SmtpClient smtpClient = new SmtpClient("localhost", 25);
            // Uncomment and set credentials if required
            // smtpClient.Credentials = new System.Net.NetworkCredential("username", "password");

            // Send email
            smtpClient.Send(message);

            Console.WriteLine("PDF generated and email sent successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}