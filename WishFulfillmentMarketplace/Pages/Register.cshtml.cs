using Microsoft.AspNetCore.Mvc;
using WishFulfillmentMarketplace;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Security.Cryptography;
using System.Text;

public class RegisterModel : PageModel
{
    private readonly AppDbContext _context;
    public RegisterModel(AppDbContext context) => _context = context;

    [BindProperty] public string Username { get; set; }
    [BindProperty] public string Password { get; set; }
    public string Message { get; set; }

    public async Task<IActionResult> OnPostAsync()
    {
        var hash = ComputeSha256Hash(Password);

        var exists = _context.Users.Any(u => u.Username == Username);
        if (exists)
        {
            Message = "U¿ytkownik ju¿ istnieje.";
            return Page();
        }

        _context.Users.Add(new User { Username = Username, PasswordHash = hash });
        await _context.SaveChangesAsync();

        Message = "Rejestracja zakoñczona!";
        return Page();
    }

    private string ComputeSha256Hash(string rawData)
    {
        using var sha256 = SHA256.Create();
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
        return Convert.ToBase64String(bytes);
    }
}
