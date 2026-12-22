
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
//using Microsoft.Data.SqlClient;
using System.Data.SqlClient;

namespace BookStore.Pages
{
    public class IssueBookModel : PageModel
    {
        [BindProperty]
        public int BookId { get; set; }

        public string BookName { get; set; } = "";

        [BindProperty]
        public string StudentName { get; set; } = "";

        [BindProperty]
        public string ClassName { get; set; } = "";

        [BindProperty]
        public int RollNo { get; set; }

        public string Message { get; set; } = "";

        public void OnGet(int bookId)
        {
            BookId = bookId;

            string? cs = HttpContext.Session.GetString(
                "BookStoreConnectionString");

            if (string.IsNullOrEmpty(cs))
            {
                Message = "Database connection not found!";
                return;
            }

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string query =
                "SELECT BookName FROM dbo.Books WHERE BookId=@BookId";

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@BookId", BookId);

            object? result = cmd.ExecuteScalar();

            if (result != null)
                BookName = result.ToString()!;
            else
                Message = "Book not found!";
        }

        public IActionResult OnPost()
        {
            string? cs = HttpContext.Session.GetString(
                "BookStoreConnectionString");

            if (string.IsNullOrEmpty(cs))
            {
                Message = "Database connection not found!";
                return Page();
            }

            using SqlConnection con = new SqlConnection(cs);
            con.Open();

            string query = @"INSERT INTO dbo.BookIssue
                (BookId, StudentName, ClassName, RollNo, IssueDate)
                VALUES
                (@BookId, @StudentName, @ClassName, @RollNo, GETDATE())";

            using SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@BookId", BookId);
            cmd.Parameters.AddWithValue("@StudentName", StudentName);
            cmd.Parameters.AddWithValue("@ClassName", ClassName);
            cmd.Parameters.AddWithValue("@RollNo", RollNo);

            cmd.ExecuteNonQuery();

            TempData["Message"] = "Book Issued Successfully!";

            return RedirectToPage("/Index");
        }
    }
}
