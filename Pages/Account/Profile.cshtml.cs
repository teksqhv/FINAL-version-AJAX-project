using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using aspnetWebApp.Data;
using aspnetWebApp.Models;

namespace aspnetWebApp.Pages.Account;

[Authorize]
public class ProfileModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ApplicationDbContext _context;

    public ProfileModel(
        UserManager<ApplicationUser> userManager,
        ApplicationDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    [BindProperty]
    public ProfileInput Input { get; set; } = new();

    public string? Message { get; set; }

    public class ProfileInput
    {
        [Required]
        public string FullName { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        public string PhoneNumber { get; set; } = "";

        [Required]
        public string BirthDate { get; set; } = "";

        public string Bio { get; set; } = "";
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToPage("/Account/Login");
        }

        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.UserId == user.Id);

        Input = new ProfileInput
        {
            FullName = user.FullName,
            Email = user.Email ?? "",
            PhoneNumber = user.PhoneNumber ?? "",
            BirthDate = student?.BirthDate ?? "",
            Bio = user.Bio
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return RedirectToPage("/Account/Login");
        }

        user.FullName = Input.FullName;
        user.Bio = Input.Bio;
        user.PhoneNumber = Input.PhoneNumber;

        if (user.Email != Input.Email)
        {
            user.Email = Input.Email;
            user.UserName = Input.Email;
        }

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            foreach (var error in updateResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return Page();
        }

        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.UserId == user.Id);

        if (student == null)
        {
            student = new Student
            {
                UserId = user.Id,
                BirthDate = Input.BirthDate
            };
            _context.Students.Add(student);
        }
        else
        {
            student.BirthDate = Input.BirthDate;
        }

        await _context.SaveChangesAsync();

        Message = "Профиль успешно обновлён";
        return Page();
    }
}