//THE INTERFACE CLASS - THE CONTRACT : WHICH METHOD EXISTS
using MyFirstApi.DTO_s;
using MyFirstApi.DTOs;
namespace MyFirstApi.Services;

public interface IStudentService
{

    //Task means means the method performs an asynchronous operation and returns its result when the operation completes.
    //we use it when we create the DB 

    //List<StudentResponsedto> GetAll()  -- this is used when we create a In-memory <List> without DB
    Task<List<StudentResponseDto>> GetAll(); //this is the synatx we add when we  create the DB and connect

   //Task<PageResponseDto<StudentResponseDto>> GetAll(
   // int pageNumber,
   // int pageSize,
   // string? search,
   // string? sortBy,
   // string? sortOrder
   //   );
    Task<StudentResponseDto?> GetById(int id);  //? means it may return null if not found
    Task<StudentResponseDto?> GetByEmail(string email);
    Task<bool> EmailExists(string email, int? ignoreId = null);
    Task<StudentResponseDto> Create(CreateStudentDto dto);
    Task<bool> Update(int id, UpdateStudentDto dto);
    Task<bool> Delete(int id);

    Task<bool> AddGrade(int studentId, AddGradeDto dto);
    Task<GpaResponseDto?> CalculateGpa(int studentId);

    Task<int> Count();

}

//We use Task because the method communicates with SQL Server asynchronously.
