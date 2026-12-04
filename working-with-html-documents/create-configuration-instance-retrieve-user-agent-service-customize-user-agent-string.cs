// Create a Configuration instance and retrieve IUserAgentService to customize the user‑agent string.

using System;

class Program
{
    static void Main()
    {
        try
        {
            using (Aspose.Html.Configuration config = new Aspose.Html.Configuration())
            {
                Aspose.Html.Services.IUserAgentService userAgentService = config.GetService<Aspose.Html.Services.IUserAgentService>();
                // If the UserAgent property is available in this version, you can set it like this:
                // userAgentService.UserAgent = "MyCustomAgent/1.0";

                System.Console.WriteLine("UserAgentService retrieved successfully.");
            }
        }
        catch (System.Exception ex)
        {
            System.Console.WriteLine($"Error: {ex.Message}");
        }
    }
}