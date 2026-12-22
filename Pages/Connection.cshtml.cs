
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
//using Microsoft.Data.SqlClient;
using System.Data.SqlClient;

namespace BookStore.Pages
{
    public class ConnectionModel : PageModel
    {
        [BindProperty]
        public string ServerName { get; set; } = "";

        [BindProperty]
        public string DatabaseName { get; set; } = "";

        public string Message { get; set; } = "";

        private string CreateConnectionString()
        {
            SqlConnectionStringBuilder builder =
                new SqlConnectionStringBuilder();

            builder.DataSource = ServerName;
            builder.InitialCatalog = DatabaseName;
            builder.IntegratedSecurity = true;
            builder.TrustServerCertificate = true;
            builder.ConnectTimeout = 5;

            return builder.ConnectionString;
        }

        public void OnGet()
        {
            ServerName =
                HttpContext.Session.GetString(
                    "BookStoreServer") ?? "";

            DatabaseName =
                HttpContext.Session.GetString(
                    "BookStoreDatabase") ?? "";
        }

        // TEST CONNECTION
        public void OnPostTest()
        {
            try
            {
                string cs = CreateConnectionString();

                using (SqlConnection con =
                    new SqlConnection(cs))
                {
                    con.Open();

                    Message =
                        "BookStore Database Connected Successfully!";
                }
            }
            catch (Exception ex)
            {
                Message = "Connection Failed: " + ex.Message;
            }
        }

        // SAVE CONNECTION
        public IActionResult OnPostSave()
        {
            try
            {
                string cs = CreateConnectionString();

                using (SqlConnection con =
                    new SqlConnection(cs))
                {
                    con.Open();
                }

                HttpContext.Session.SetString(
                    "BookStoreConnectionString", cs);

                HttpContext.Session.SetString(
                    "BookStoreServer", ServerName);

                HttpContext.Session.SetString(
                    "BookStoreDatabase", DatabaseName);

                TempData["Message"] =
                    "BookStore Connection Saved Successfully!";

                return RedirectToPage("/Index");
            }
            catch (Exception ex)
            {
                Message = "Connection Failed: " + ex.Message;
                return Page();
            }
        }
    }
}
