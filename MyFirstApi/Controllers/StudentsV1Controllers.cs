using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyFirstApi.Constants;
using MyFirstApi.DTOs;
using MyFirstApi.Services;
namespace MyFirstApi.Controllers;

//V1 Basic response - only the id, name,email 

[ApiController]
[ApiVersion("1.0")]  //It tells the ASP.CORE belongs to API version 1.0
[Route("api/v{version:apiVersion}/students")] // GET /api/v1/students
[Authorize]

public class StudentsV1Controllers : ControllerBase
{
    private readonly IStudentService _studentService;
    public StudentsV1Controllers(IStudentService studentService)
    {
        _studentService = studentService;
    }

    //GET ALL STUDNETS - VERSION 1

    [HttpGet] 
    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.User)]
    public async Task<ActionResult<IEnumerable<StudentV1ResponseDto>>> GetAll()
    {
        var students = await _studentService.GetAll();
        return Ok(students);
    }

}
