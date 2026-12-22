using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;
using System.Data.SqlClient;
namespace BookStore.Pages
{
    public class Books3Model : PageModel
    {
        [BindProperty]
        public List<int> SelectedBookIds { get; set; } = new List<int>();
        public List<SelectListItem> BookOptions { get; set; } = new List<SelectListItem>();

        public string Message { get; set; } = "";
        public void OnGet()
        {
            string? connectionString =
    HttpContext.Session.GetString("BookStoreConnectionString");

            if (string.IsNullOrEmpty(connectionString))
            {
                Message = "BookStore Database Connection Not Found!";
                return;
            }

            try
            {
                using (SqlConnection con =
                    new SqlConnection(connectionString))
                {
                    con.Open();

                    string query =
                        "SELECT BookId, BookName FROM Books ORDER BY BookName";

                    using (SqlCommand cmd =
                        new SqlCommand(query, con))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                BookOptions.Add(new SelectListItem
                                {
                                    Value = reader["BookId"].ToString() ?? "",
                                    Text = reader["BookName"].ToString() ?? ""
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Message = "Error loading books: " + ex.Message;
            }
        }
        public IActionResult OnPost()
        {
            if (SelectedBookIds == null || SelectedBookIds.Count == 0)
            {
                Message = "Please select at least one book!";
                LoadBooks();
                return Page();
            }

            // For now, open IssueBook for the first selected book
            return RedirectToPage("/IssueBook",
                new { bookId = SelectedBookIds[0] });
        }
        private void LoadBooks()
        {
            string? cs = HttpContext.Session.GetString(
                "BookStoreConnectionString");

            if (string.IsNullOrEmpty(cs))
            {
                Message = "BookStore Database Connection Not Found!";
                return;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string query =
                    "SELECT BookId, BookName FROM dbo.Books ORDER BY BookName";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        BookOptions.Add(new SelectListItem
                        {
                            Value = reader["BookId"].ToString() ?? "",
                            Text = reader["BookName"].ToString() ?? ""
                        });
                    }
                }
            }
        }
    }
}