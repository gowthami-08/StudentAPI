using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore;
using MyFirstApi.Data;
using MyFirstApi.DTO_s;
using MyFirstApi.DTOs;
using MyFirstApi.Models;
using MyFirstApi.Repositories;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;

namespace MyFirstApi.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repository;
    private readonly ILogger<StudentService> _logger;

    public StudentService(
        IStudentRepository repository,
        ILogger<StudentService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    // GET ALL STUDENTS
//    public async Task<PageResponseDto<StudentResponseDto>> GetAll(
//    int pageNumber,
//    int pageSize,
//    string? search,
//    string? sortBy,
//    string? sortOrder)
//{
//    // Validate pagination values
//    pageNumber = Math.Max(1, pageNumber);
//    pageSize = Math.Clamp(pageSize, 1, 100);

//    var result = await _repository.GetPagedAsync(
//        pageNumber,
//        pageSize,
//        search,
//        sortBy,
//        sortOrder
//    );

//    var students = result.Students.Select(ToResponse).ToList();

//    return new PageResponseDto<StudentResponseDto>
//    {
//        Items = students,
//        pageNumber = pageNumber,
//        PageSize = pageSize,
//        TotalCount = result.TotalCount,
//        TotalPages = (int)Math.Ceiling(
//            (double)result.TotalCount / pageSize
//        )
//    };
//}
    public async Task<List<StudentResponseDto>> GetAll()
    {
        var students = await _repository.GetAllAsync();

        _logger.LogDebug(
            "Returning {Count} students", students.Count);

        return students.Select(ToResponse).ToList();
    }

    // GET STUDENT BY ID
    public async Task<StudentResponseDto?> GetById(int id)
    {
        var student = await _repository.GetByIdAsync(id);

        return student == null ? null : ToResponse(student);
    }

    // GET STUDENT BY EMAIL
    public async Task<StudentResponseDto?> GetByEmail(string email)
    {
        var student = await _repository.GetByEmailAsync(email);

        return student == null ? null : ToResponse(student);
    }

    // CHECK DUPLICATE EMAIL
    public async Task<bool> EmailExists(
        string email, int? ignoreId = null)
    {
        return await _repository.EmailExistsAsync(email, ignoreId);
    }

    // COUNT STUDENTS
    public async Task<int> Count()
    {
        return await _repository.CountAsync();
    }

    // CREATE STUDENT
    public async Task<StudentResponseDto> Create(CreateStudentDto dto)
    {
        var student = new Student
        {
            Name = dto.Name,
            Email = dto.Email,
            Age = dto.Age,
            Course = dto.Course,
            Phone = dto.Phone,
            CreatedAt = DateTime.UtcNow
        };


        await _repository.AddAsync(student);

        _logger.LogInformation(
            "Student {StudentId} created", student.Id);

        return ToResponse(student);
    }

    // UPDATE STUDENT
    public async Task<bool> Update(int id, UpdateStudentDto dto)
    {
        var student = await _repository.GetByIdAsync(id);

        if (student == null)
        {
            return false;
        }

        student.Name = dto.Name;
        student.Email = dto.Email;
        student.Age = dto.Age;
        student.Course = dto.Course;
        student.Phone = dto.Phone;

        await _repository.UpdateAsync(student);

        _logger.LogInformation(
            "Student {StudentId} updated", student.Id);

        return true;
    }

    // DELETE STUDENT
    public async Task<bool> Delete(int id)
    {
        var student = await _repository.GetByIdAsync(id);

        if (student == null)
        {
            _logger.LogWarning(
                "Delete failed: student {StudentId} does not exist", id);

            return false;
        }

        await _repository.DeleteAsync(student);

        _logger.LogInformation(
            "Student {StudentId} deleted", id);

        return true;
    }

    // CONVERT MODEL TO RESPONSE DTO
    private static StudentResponseDto ToResponse(Student s)
    {
        return new StudentResponseDto
        {
            Id = s.Id,
            Name = s.Name,
            Email = s.Email,
            Age = s.Age,
            Course = s.Course,
            Phone = s.Phone
        };
    }

    // ADD COURSE GRADE
    public async Task<bool> AddGrade(
        int studentId, AddGradeDto dto)
    {
        var student = await _repository.GetByIdAsync(studentId);

        if (student == null)
        {
            return false;
        }

        var grade = new CourseGrade
        {
            Subject = dto.Subject,
            Credits = dto.Credits,
            GradePoint = dto.GradePoint,
            StudentId = studentId
        };

        await _repository.AddGradeAsync(grade);

        return true;
    }

    // CALCULATE GPA
    public async Task<GpaResponseDto?> CalculateGpa(int studentId)
    {
        var student = await _repository.GetByIdWithGradesAsync(studentId);

        if (student == null)
        {
            return null;
        }

        int totalCredits = student.Grades.Sum(g => g.Credits);

        decimal? gpa = null;

        if (totalCredits > 0)
        {
            decimal totalPoints = student.Grades.Sum(
                g => g.GradePoint * g.Credits);

            gpa = Math.Round(totalPoints / totalCredits, 2);
        }

        return new GpaResponseDto
        {
            StudentId = student.Id,
            Name = student.Name,
            GradeCount = student.Grades.Count,
            TotalCredits = totalCredits,
            Gpa = gpa
        };
    }
}
//public class StudentService : IStudentService
//{
//    // In-Memory List<> method 
//    //private readonly List<Student> _students = new()
//    //{
//    //    new Student { Id = 1, Name = "Anita Rao", Email = "anita@example.com",
//    //          Age = 20, Course = "Computer Science", CreatedAt = DateTime.UtcNow,
//    //          Grades = new()
//    //          {
//    //              new CourseGrade { Subject = "Maths", Credits = 4, GradePoint = 3.7m },
//    //              new CourseGrade { Subject = "Programming", Credits = 3, GradePoint = 4.0m },
//    //              new CourseGrade { Subject = "Physics", Credits = 3, GradePoint = 3.0m }
//    //          } },
//    //     new Student { Id = 2, Name = "Ravi Kumar", Email = "ravi@example.com",
//    //          Age = 22, Course = "Electronics", CreatedAt = DateTime.UtcNow }
//    //};
//    //private int _nextId = 3;
//    // private readonly object _lock = new();

//    //when no Repo is defined
//    // private readonly AppDbContext _context; 
//    //private readonly ILogger<StudentService> _logger;  //injected the logging for create, update and delete 

//    // public StudentService(AppDbContext context, ILogger<StudentService> logger) //injecting the DBcontext
//    // {
//    //     _context = context;
//    //     _logger = logger;
//    // }
         //when repo is defined
//    private readonly IStudentRepository _repository;
//    private readonly ILogger<StudentService> _logger;

//    public StudentService(
//        IStudentRepository repository,
//        ILogger<StudentService> logger)
//    {
//        _repository = repository;
//        _logger = logger;
//    }
//    //In-Memory method
//    //public List<StudentResponseDto> GetAll()
//    //{
//    //    lock (_lock)
//    //    {
//    //        _logger.LogDebug("Returning {Count} students", _students.Count);

//    //        return _students.Select(ToResponse).ToList();
//    //    }
//    //}

//    // code for the DBConnection
//    public async Task<List<StudentResponseDto>> GetAll() {
//        var students = await _context.Students //Access the Students table through EF core
//            .AsNoTracking() // Only for retriving
//            .ToListAsync(); // this is like a Select * from Students; aselect statement
//        _logger.LogDebug("returning {Count} students", students.Count);
//        return students.Select(ToResponse).ToList();
//    }

//    // In-Memeory Method
//    //public StudentResponseDto? GetById(int id)
//    //{
//    //    lock (_lock)
//    //    {
//    //        var student = _students.FirstOrDefault(s => s.Id == id);
//    //        return student == null ? null : ToResponse(student);
//    //    }
//    //}

//    //GetByID DB Method
//    public async Task<StudentResponseDto?> GetById(int id)
//    {
//        var student = await _context.Students
//            .AsNoTracking()
//            .FirstOrDefaultAsync(s => s.Id == id);

//        return student == null ? null : ToResponse(student);
//    }


//    //public StudentResponseDto? GetByEmail(string email)
//    //{
//    //    lock (_lock)
//    //    {
//    //        var student = _students.FirstOrDefault(
//    //            s => s.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
//    //        return student == null ? null : ToResponse(student);
//    //    }
//    //}

//    //GetByEmail
//    public async Task<StudentResponseDto?> GetByEmail(string email)
//    {
//        var student = await _context.Students
//            .AsNoTracking()
//            .FirstOrDefaultAsync(s => s.Email == email);

//        return student == null ? null : ToResponse(student);
//    }

//    //Checking Duplicate Email by In-Memory method
//    //public bool EmailExists(string email, int? ignoreId = null)
//    //{
//    //    lock (_lock)
//    //    {
//    //        return _students.Any(s =>
//    //            s.Email.Equals(email, StringComparison.OrdinalIgnoreCase)
//    //            && s.Id != ignoreId);
//    //    }
//    //}

//    //CHECKING DUPLICATE EMAIL by DB method
//    public async Task<bool> EmailExists(string email, int? ignoreId = null)
//    {
//        return await _context.Students.AnyAsync(s =>
//            s.Email == email &&
//            s.Id != (ignoreId ?? 0));
//    }


//    //public StudentResponseDto Create(CreateStudentDto dto)
//    //{
//    //    lock (_lock)
//    //    {
//    //        var student = new Student
//    //        {
//    //            Id = _nextId++,
//    //            Name = dto.Name,
//    //            Email = dto.Email,
//    //            Age = dto.Age,
//    //            Course = dto.Course,
//    //            Phone = dto.Phone,
//    //            CreatedAt = DateTime.UtcNow
//    //        };
//    //        _students.Add(student);
//    //        _logger.LogInformation("Student {StudentId} created", student.Id);
//    //        return ToResponse(student);
//    //    }
//    //}


//    // CREATE STUDENT DB method
//    public async Task<StudentResponseDto> Create(CreateStudentDto dto)
//    {
//        var student = new Student
//        {
//            Name = dto.Name,
//            Email = dto.Email,
//            Age = dto.Age,
//            Course = dto.Course,
//            Phone = dto.Phone,
//            CreatedAt = DateTime.UtcNow
//        };

//        await _context.Students.AddAsync(student);

//        await _context.SaveChangesAsync();

//        _logger.LogInformation(
//            "Student {StudentId} created", student.Id);

//        return ToResponse(student);
//    }

//    //public bool Update(int id, UpdateStudentDto dto)
//    //{
//    //    lock (_lock)
//    //    {
//    //        var student = _students.FirstOrDefault(s => s.Id == id);
//    //        if (student == null)
//    //        {
//    //            return false;
//    //        }

//    //        student.Name = dto.Name;
//    //        student.Email = dto.Email;
//    //        student.Age = dto.Age;
//    //        student.Course = dto.Course;
//    //        student.Phone = dto.Phone;
//    //        return true;
//    //    }
//    //}


//    // UPDATE STUDENT
//    public async Task<bool> Update(int id, UpdateStudentDto dto)
//    {
//        var student = await _context.Students
//            .FirstOrDefaultAsync(s => s.Id == id);

//        if (student == null)
//        {
//            return false;
//        }

//        student.Name = dto.Name;
//        student.Email = dto.Email;
//        student.Age = dto.Age;
//        student.Course = dto.Course;
//        student.Phone = dto.Phone;

//        await _context.SaveChangesAsync();

//        _logger.LogInformation(
//            "Student {StudentId} updated", student.Id);

//        return true;
//    }

//    //public bool Delete(int id)
//    //{
//    //    lock (_lock)
//    //    {
//    //        var student = _students.FirstOrDefault(s => s.Id == id);
//    //        if (student == null)
//    //        {
//    //            _logger.LogWarning("Delete failed: student {StudentId} does not exist", id);

//    //            return false;
//    //        }

//    //        _students.Remove(student);
//    //        return true;
//    //    }
//    //}

//    // DELETE STUDENT
//    public async Task<bool> Delete(int id)
//    {
//        var student = await _context.Students
//            .FirstOrDefaultAsync(s => s.Id == id);

//        if (student == null)
//        {
//            _logger.LogWarning(
//                "Delete failed: student {StudentId} does not exist", id);

//            return false;
//        }

//        _context.Students.Remove(student);

//        await _context.SaveChangesAsync();

//        _logger.LogInformation(
//            "Student {StudentId} deleted", id);

//        return true;
//    }


//    //private static StudentResponseDto ToResponse(Student s)
//    //{
//    //    return new StudentResponseDto
//    //    {
//    //        Id = s.Id,
//    //        Name = s.Name,
//    //        Email = s.Email,
//    //        Age = s.Age,
//    //        Course = s.Course,
//    //        Phone = s.Phone
//    //    };
//    //}

//    // CONVERT MODEL TO RESPONSE DTO
//    private static StudentResponseDto ToResponse(Student s)
//    {
//        return new StudentResponseDto
//        {
//            Id = s.Id,
//            Name = s.Name,
//            Email = s.Email,
//            Age = s.Age,
//            Course = s.Course,
//            Phone = s.Phone
//        };
//    }

//    //public bool AddGrade(int studentId, AddGradeDto dto)
//    //{
//    //    lock (_lock)
//    //    {
//    //        var student = _students.FirstOrDefault(s => s.Id == studentId);
//    //        if (student == null)
//    //        {
//    //            return false;
//    //        }

//    //        student.Grades.Add(new CourseGrade
//    //        {
//    //            Subject = dto.Subject,
//    //            Credits = dto.Credits,
//    //            GradePoint = dto.GradePoint
//    //        });
//    //        return true;
//    //    }
//    //}

//    // ADD COURSE GRADE
//    public async Task<bool> AddGrade(int studentId, AddGradeDto dto)
//    {
//        var studentExists = await _context.Students
//            .AnyAsync(s => s.Id == studentId);

//        if (!studentExists)
//        {
//            return false;
//        }

//        var grade = new CourseGrade
//        {
//            Subject = dto.Subject,
//            Credits = dto.Credits,
//            GradePoint = dto.GradePoint,
//            StudentId = studentId
//        };

//        await _context.Coursegrades.AddAsync(grade);

//        await _context.SaveChangesAsync();

//        return true;
//    }

//    //public GpaResponseDto? CalculateGpa(int studentId)
//    //{
//    //    lock (_lock)
//    //    {
//    //        var student = _students.FirstOrDefault(s => s.Id == studentId);
//    //        if (student == null)
//    //        {
//    //            return null;
//    //        }

//    //        int totalCredits = student.Grades.Sum(g => g.Credits);
//    //        decimal? gpa = null;

//    //        if (totalCredits > 0)
//    //        {
//    //            decimal totalPoints = student.Grades.Sum(g => g.GradePoint * g.Credits);
//    //            gpa = Math.Round(totalPoints / totalCredits, 2);
//    //        }

//    //        return new GpaResponseDto
//    //        {
//    //            StudentId = student.Id,
//    //            Name = student.Name,
//    //            GradeCount = student.Grades.Count,
//    //            TotalCredits = totalCredits,
//    //            Gpa = gpa
//    //        };
//    //    }
//    //}

//    // CALCULATE GPA
//    public async Task<GpaResponseDto?> CalculateGpa(int studentId)
//    {
//        var student = await _context.Students
//            .Include(s => s.Grades)
//            .AsNoTracking()
//            .FirstOrDefaultAsync(s => s.Id == studentId);

//        if (student == null)
//        {
//            return null;
//        }

//        int totalCredits = student.Grades.Sum(g => g.Credits);

//        decimal? gpa = null;

//        if (totalCredits > 0)
//        {
//            decimal totalPoints = student.Grades.Sum(
//                g => g.GradePoint * g.Credits);

//            gpa = Math.Round(totalPoints / totalCredits, 2);
//        }

//        return new GpaResponseDto
//        {
//            StudentId = student.Id,
//            Name = student.Name,
//            GradeCount = student.Grades.Count,
//            TotalCredits = totalCredits,
//            Gpa = gpa
//        };
//    }

//    // COUNT STUDENTS
//    public async Task<int> Count()
//    {
//        return await _context.Students.CountAsync();

//    }
//}

////    public int Count()
////    {
////        lock (_lock)
////        {
////            return _students.Count;
////        }
////    }
////}

