
using MyFirstApi.Models;
using MyFirstApi.DTOs;
namespace MyFirstApi.Repositories;


public interface IStudentRepository
{
    Task<List<Student>> GetAllAsync();

    Task<Student?> GetByIdAsync(int id);

    Task<Student?> GetByEmailAsync(string email);

    Task<bool> EmailExistsAsync(string email, int? ignoreId = null);

    Task<int> CountAsync();

    Task AddAsync(Student student);

    Task UpdateAsync(Student student);

    Task DeleteAsync(Student student);

    Task AddGradeAsync(CourseGrade grade);

    Task<Student?> GetByIdWithGradesAsync(int id);

    Task<(List<Student> Students, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? serach,
        string? sortBy,
        string? sortOrder
        );
}
 