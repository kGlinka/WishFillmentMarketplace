using Microsoft.AspNetCore.Mvc;
using WishFulfillmentMarketplace;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Security.Cryptography;
using System.Text;

public class LoginModel : PageModel
{
    private readonly AppDbContext _context;
    private readonly IHttpContextAccessor _accessor;

    public LoginModel(AppDbContext context, IHttpContextAccessor accessor)
    {
        _context = context;
        _accessor = accessor;
    }

    [BindProperty] public string Username { get; set; }
    [BindProperty] public string Password { get; set; }
    public string Message { get; set; }

    public IActionResult OnPost()
    {
        var hash = ComputeSha256Hash(Password);
        var user = _context.Users.FirstOrDefault(u => u.Username == Username && u.PasswordHash == hash);

        if (user != null)
        {
            _accessor.HttpContext.Session.SetString("Username", user.Username);
            return RedirectToPage("/Index");
        }

        Message = "Nieprawid³owy login lub has³o.";
        return Page();
    }

    private string ComputeSha256Hash(string rawData)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
        return Convert.ToBase64String(bytes);
    }
}
