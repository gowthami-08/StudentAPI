
using Microsoft.EntityFrameworkCore;
using MyFirstApi.Data;
using MyFirstApi.Models;

namespace MyFirstApi.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _context;

    public StudentRepository(AppDbContext context)
    {
        _context = context;
    }

    // GET ALL
    public async Task<List<Student>> GetAllAsync()
    {
        return await _context.Students
            .AsNoTracking()
            .ToListAsync();
    }

    // GET BY ID
    public async Task<Student?> GetByIdAsync(int id)
    {
        return await _context.Students
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    // GET BY EMAIL
    public async Task<Student?> GetByEmailAsync(string email)
    {
        return await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Email == email);
    }

    // CHECK EMAIL
    public async Task<bool> EmailExistsAsync(
        string email, int? ignoreId = null)
    {
        return await _context.Students.AnyAsync(s =>
            s.Email == email &&
            (ignoreId == null || s.Id != ignoreId.Value));
    }

    // COUNT
    public async Task<int> CountAsync()
    {
        return await _context.Students.CountAsync();
    }

    // CREATE
    public async Task AddAsync(Student student)
    {
        await _context.Students.AddAsync(student);
        await _context.SaveChangesAsync();
    }

    // UPDATE
    public async Task UpdateAsync(Student student)
    {
        await _context.SaveChangesAsync();
    }

    // DELETE
    public async Task DeleteAsync(Student student)
    {
        _context.Students.Remove(student);
        await _context.SaveChangesAsync();
    }

    // ADD GRADE
    public async Task AddGradeAsync(CourseGrade grade)
    {
        await _context.Coursegrades.AddAsync(grade);
        await _context.SaveChangesAsync();
    }

    // GET STUDENT WITH GRADES
    public async Task<Student?> GetByIdWithGradesAsync(int id)
    {
        return await _context.Students
            .Include(s => s.Grades)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);
    }


    public async Task<(List<Student> Students, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? search,
        string? sortBy,
        string? sortOrder)
    {
        var query = _context.Students.AsNoTracking().AsQueryable();

        // 1. Search
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(s =>
                s.Name.Contains(search) ||
                s.Email.Contains(search) ||
                s.Course.Contains(search));
        }

        // 2. Get total count before pagination
        int totalCount = await query.CountAsync();

        // 3. Sorting
        bool descending = sortOrder?.ToLower() == "desc";

        query = sortBy?.ToLower() switch
        {
            "name" => descending
                ? query.OrderByDescending(s => s.Name)
                : query.OrderBy(s => s.Name),

            "age" => descending
                ? query.OrderByDescending(s => s.Age)
                : query.OrderBy(s => s.Age),

            "email" => descending
                ? query.OrderByDescending(s => s.Email)
                : query.OrderBy(s => s.Email),

            "course" => descending
                ? query.OrderByDescending(s => s.Course)
                : query.OrderBy(s => s.Course),

            _ => query.OrderBy(s => s.Id)
        };

        // 4. Pagination
        var students = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (students, totalCount);
    }

}
