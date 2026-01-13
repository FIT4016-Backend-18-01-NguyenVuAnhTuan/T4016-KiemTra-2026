using System;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

public static class StudentApp
{
    public static void Run()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Student Management - choose an option:");
            Console.WriteLine("1) List students");
            Console.WriteLine("2) Create student");
            Console.WriteLine("3) Update student");
            Console.WriteLine("4) Delete student");
            Console.WriteLine("5) Exit");
            Console.Write("Choice: ");
            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1": ListStudents(); break;
                    case "2": CreateStudent(); break;
                    case "3": UpdateStudent(); break;
                    case "4": DeleteStudent(); break;
                    case "5": return;
                    default:
                        Console.WriteLine("Invalid choice, please try again.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    private static void ListStudents()
    {
        const int pageSize = 10;
        using var context = new SchoolDbContext();
        var query = context.Students.Include(s => s.School).OrderBy(s => s.Id);
        var total = query.Count();
        if (total == 0)
        {
            Console.WriteLine("No students found.");
            return;
        }

        int page = 1;
        int totalPages = (int)Math.Ceiling(total / (double)pageSize);

        while (true)
        {
            var students = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            Console.WriteLine($"\nPage {page}/{totalPages} - Total: {total}");
            Console.WriteLine("Idx | Full name | Student ID | Email | Phone | School");
            Console.WriteLine(new string('-', 80));
            int idx = (page - 1) * pageSize + 1;
            foreach (var s in students)
            {
                Console.WriteLine($"{idx,3} | {s.FullName} | {s.StudentCode} | {s.Email} | {s.Phone ?? "-"} | {s.School?.Name}");
                idx++;
            }

            Console.WriteLine("n) Next page, p) Previous page, q) Quit listing");
            var cmd = Console.ReadLine();
            if (cmd == "n" && page < totalPages) page++;
            else if (cmd == "p" && page > 1) page--;
            else if (cmd == "q") break;
            else Console.WriteLine("Invalid command or no more pages.");
        }
    }

    private static void CreateStudent()
    {
        using var context = new SchoolDbContext();

        Console.WriteLine("Create new student");
        Console.Write("Full name: ");
        var fullName = Console.ReadLine()?.Trim();
        if (!ValidateFullName(fullName, out var fullNameErr)) { Console.WriteLine(fullNameErr); return; }

        Console.Write("Student ID: ");
        var studentId = Console.ReadLine()?.Trim();
        if (!ValidateStudentCode(studentId, out var codeErr)) { Console.WriteLine(codeErr); return; }
        if (context.Students.Any(s => s.StudentCode == studentId)) { Console.WriteLine("Student ID already exists."); return; }

        Console.Write("Email: ");
        var email = Console.ReadLine()?.Trim();
        if (!ValidateEmail(email, out var emailErr)) { Console.WriteLine(emailErr); return; }
        if (context.Students.Any(s => s.Email == email)) { Console.WriteLine("Email already exists."); return; }

        Console.Write("Phone (optional): ");
        var phone = Console.ReadLine()?.Trim();
        if (!string.IsNullOrEmpty(phone) && !ValidatePhone(phone, out var phoneErr)) { Console.WriteLine(phoneErr); return; }

        // Choose school
        var schools = context.Schools.OrderBy(s => s.Id).ToList();
        Console.WriteLine("Available schools:");
        foreach (var sch in schools) Console.WriteLine($"{sch.Id}) {sch.Name}");
        Console.Write("Choose school id: ");
        if (!int.TryParse(Console.ReadLine(), out var schoolId) || !schools.Any(s => s.Id == schoolId)) { Console.WriteLine("Invalid school id."); return; }

        var student = new Student
        {
            FullName = fullName,
            StudentCode = studentId,
            Email = email,
            Phone = string.IsNullOrEmpty(phone) ? null : phone,
            SchoolId = schoolId,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };

        try
        {
            context.Students.Add(student);
            context.SaveChanges();
            Console.WriteLine("Student created successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to create student: {ex.Message}");
        }
    }

    private static void UpdateStudent()
    {
        using var context = new SchoolDbContext();
        Console.Write("Enter student code to update: ");
        var code = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(code)) { Console.WriteLine("Student code is required."); return; }

        var student = context.Students.Include(s => s.School).FirstOrDefault(s => s.StudentCode == code);
        if (student == null) { Console.WriteLine("Student not found."); return; }

        Console.WriteLine($"Current full name: {student.FullName}");
        Console.Write("New full name (enter to keep): ");
        var newFull = Console.ReadLine();
        if (!string.IsNullOrEmpty(newFull)) { if (!ValidateFullName(newFull.Trim(), out var err)) { Console.WriteLine(err); return; } student.FullName = newFull.Trim(); }

        Console.WriteLine($"Current email: {student.Email}");
        Console.Write("New email (enter to keep): ");
        var newEmail = Console.ReadLine();
        if (!string.IsNullOrEmpty(newEmail)) { if (!ValidateEmail(newEmail.Trim(), out var err)) { Console.WriteLine(err); return; } if (context.Students.Any(s => s.Email == newEmail.Trim() && s.Id != student.Id)) { Console.WriteLine("Email already in use."); return; } student.Email = newEmail.Trim(); }

        Console.WriteLine($"Current phone: {student.Phone}");
        Console.Write("New phone (enter to keep / blank to clear): ");
        var newPhone = Console.ReadLine();
        if (!string.IsNullOrEmpty(newPhone)) { if (!ValidatePhone(newPhone.Trim(), out var err)) { Console.WriteLine(err); return; } student.Phone = newPhone.Trim(); }

        Console.WriteLine($"Current school: {student.School?.Name} (id={student.SchoolId})");
        Console.Write("New school id (enter to keep): ");
        var schoolInput = Console.ReadLine();
        if (!string.IsNullOrEmpty(schoolInput)) { if (!int.TryParse(schoolInput, out var newSchoolId) || !context.Schools.Any(s => s.Id == newSchoolId)) { Console.WriteLine("Invalid school id."); return; } student.SchoolId = newSchoolId; }

        student.UpdatedAt = DateTime.Now;
        try
        {
            context.SaveChanges();
            Console.WriteLine("Student updated successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to update student: {ex.Message}");
        }
    }

    private static void DeleteStudent()
    {
        using var context = new SchoolDbContext();
        Console.Write("Enter student code to delete: ");
        var code = Console.ReadLine()?.Trim();
        if (string.IsNullOrEmpty(code)) { Console.WriteLine("Student code is required."); return; }

        var student = context.Students.Include(s => s.School).FirstOrDefault(s => s.StudentCode == code);
        if (student == null) { Console.WriteLine("Student not found."); return; }

        Console.WriteLine($"About to delete: {student.FullName} ({student.StudentCode}) - {student.Email} - {student.School?.Name}");
        Console.Write("Are you sure? (y/n): ");
        var ans = Console.ReadLine();
        if (ans?.ToLower() != "y") { Console.WriteLine("Canceled."); return; }

        try
        {
            context.Students.Remove(student);
            context.SaveChanges();
            Console.WriteLine("Student deleted.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to delete student: {ex.Message}");
        }
    }

    // Validation helpers
    private static bool ValidateFullName(string name, out string error)
    {
        error = string.Empty;
        if (string.IsNullOrEmpty(name)) { error = "Full name is required."; return false; }
        if (name.Length < 2 || name.Length > 100) { error = "Full name must be between 2 and 100 characters."; return false; }
        return true;
    }

    private static bool ValidateStudentCode(string code, out string error)
    {
        error = string.Empty;
        if (string.IsNullOrEmpty(code)) { error = "Student ID is required."; return false; }
        if (code.Length < 5 || code.Length > 20) { error = "Student ID must be between 5 and 20 characters."; return false; }
        return true;
    }

    private static bool ValidateEmail(string email, out string error)
    {
        error = string.Empty;
        if (string.IsNullOrEmpty(email)) { error = "Email is required."; return false; }
        var addr = new System.ComponentModel.DataAnnotations.EmailAddressAttribute();
        if (!addr.IsValid(email)) { error = "Email is not valid."; return false; }
        return true;
    }

    private static bool ValidatePhone(string phone, out string error)
    {
        error = string.Empty;
        if (string.IsNullOrEmpty(phone)) return true;
        if (!Regex.IsMatch(phone, "^\\d{10,11}$")) { error = "Phone must be 10 or 11 digits."; return false; }
        return true;
    }
}
