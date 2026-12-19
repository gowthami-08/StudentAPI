using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyFirstApi.Constants;
using MyFirstApi.DTOs;
using MyFirstApi.Services;

namespace MyFirstApi.Controllers;

[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/students")]
[Authorize]
public class StudentsV2Controller : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentsV2Controller(IStudentService studentService)
    {
        _studentService = studentService;
    }

    /// <summary>
    /// Retrieves all students with enhanced details.
    /// API Version 2.0
    /// </summary>
    [HttpGet]
    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.User)]
    [ProducesResponseType(
        typeof(IEnumerable<StudentV2ResponseDto>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<IEnumerable<StudentV2ResponseDto>>> GetAll()
    {
        // Get student records using the existing service
        var students = await _studentService.GetAll();

        // Convert existing student data into the V2 response format
        var response = students.Select(student =>
            new StudentV2ResponseDto
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email,
                Age = student.Age,
                Course = student.Course,
                Phone = student.Phone,
                GradePoints = student.GradePoints,
                GPA = student.GPA,
            });

        return Ok(response);
    }
}
