using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using aspnetWebApp.Models;
using aspnetWebApp.Data;
using System.Security.Claims;

namespace aspnetWebApp.Pages;

[Authorize]
public class EditResumeModel : PageModel
{
    private readonly ApplicationDbContext _context;
    public EditResumeModel(ApplicationDbContext context)
    {
        _context = context;
    }
    [BindProperty]
    public Student Resume { get; set; } = new();
    [BindProperty]
    public string TechnologiesText { get; set; } = "";

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);
        if (student == null)
        {
            return NotFound();
        }
        Resume = new Student
        {
            Id = student.Id,
            Name = student.Name,
            Phone = student.Phone,
            Email = student.Email,
            Speciality = student.Speciality,
            Course = student.Course,
            BirthDate = student.BirthDate,
            City = student.City,
            Gender = student.Gender,
            ForeignLanguages = student.ForeignLanguages,
            Technologies = student.Technologies.ToArray()
        };
        TechnologiesText = string.Join(" ", student.Technologies);
        return Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.Id == Resume.Id && s.UserId == userId);
        if (student == null)
        {
            return NotFound();
        }
        student.Name = Resume.Name;
        student.Phone = Resume.Phone;
        student.Email = Resume.Email;
        student.Speciality = Resume.Speciality;
        student.Course = Resume.Course;
        student.BirthDate = Resume.BirthDate;
        student.City = Resume.City;
        student.Gender = Resume.Gender;
        student.ForeignLanguages = Resume.ForeignLanguages;
        student.Technologies = TechnologiesText
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(technology => technology.Trim())
            .Where(technology => technology.Length > 0)
            .ToArray();
        await _context.SaveChangesAsync();
        return RedirectToPage("/Resume", new { id = student.Id });
    }
}