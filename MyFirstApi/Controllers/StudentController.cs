using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MyFirstApi.DTO_s;
using MyFirstApi.DTOs;
using MyFirstApi.Models;
using MyFirstApi.Services;
using MyFirstApi.Settings;
using MyFirstApi.Constants;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Authorization;

namespace MyFirstApi.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _studentService;
    private readonly SchoolSettings _settings;
    private readonly ILogger<StudentsController> _logger;  
    public StudentsController(
        IStudentService service,
        IOptions<SchoolSettings> options,
        ILogger<StudentsController> logger)
    {
        _studentService = service;
        _settings = options.Value;
        _logger = logger;
    }


    // GET ALL STUDENTS

    //[HttpGet] 
    //public async Task<IActionResult> GetAll(
    //[FromQuery] int pageNumber = 1,
    //[FromQuery] int pageSize = 10,
    //[FromQuery] string? search = null,
    //[FromQuery] string? sortBy = "id",
    //[FromQuery] string? sortOrder = "asc")
    //{
    //    var result = await _studentService.GetAll(
    //        pageNumber,
    //        pageSize,
    //        search,
    //        sortBy,
    //        sortOrder
    //    );

    //    return Ok(result);
    //}

    //GetMethod - using the Db 

    /// <summary>
    /// Retrives all students from the DataBase
    /// Suports pagination, searching and sorting
    /// </summary>
    /// <response code = "200">
    /// Students retrives successfully
    /// </response>
    /// <response code = "401">
    /// Authenticatin is required. A valid JWT token must be provided.
    /// </response>
    /// <response code = "403">
    /// The logged in user does not have permission to access this resource
    /// </response> 
    /// <returns></returns>
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [Authorize(Roles = UserRoles.Admin + "," + UserRoles.User)]  //allows only admin adn User can acess this endpoint 
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StudentResponseDto>>> GetAll()
    {
        var students = await _studentService.GetAll();
        return Ok(students);
    }

    //HttpGet by exception Handling-    
    /// <summary>
    /// Retrieves a student using the student ID.
    /// </summary>
    /// <response code="200">Student found successfully.</response>
    /// <response code="404">Student with the given ID was not found.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">User does not have permission.</response>
    /// <returns></returns>
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentResponseDto>> GetById(int id)
    {
        if (id <= 0)
        {
            return Problem(
                title: "Invalid id",
                detail: "Id must be greater than zero.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var student = await _studentService.GetById(id);

        if (student == null)
        {
            return NotFound();
        }

        return Ok(student);
    }

    // GET STUDENT BY EMAIL
    /// <summary>
    /// Retrieves a student using their email address.
    /// </summary>
    /// <response code="200">Student found successfully.</response>
    /// <response code="400">Invalid or missing email address.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="404">Student with the given email was not found.</response>
    [ProducesResponseType(typeof(StudentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpGet("by-email")]
    public async Task<ActionResult<StudentResponseDto>> GetByEmail(
        [FromQuery] string? email)
    {
        if (string.IsNullOrWhiteSpace(email) ||
            !new EmailAddressAttribute().IsValid(email))
        {
            return Problem(
                title: "Invalid email",
                detail: "Send a valid email.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var student = await _studentService.GetByEmail(email);

        if (student == null)
        {
            return NotFound();
        }

        return Ok(student);
    }

    // CREATE STUDENT
    /// <summary>
    /// Creates a new student.
    /// </summary>
    /// <response code="201">Student created successfully.</response>
    /// <response code="400">Invalid student details.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">User does not have permission to create a student.</response>
    /// <response code="409">Student limit reached or a duplicate record exists.</response>  
    /// <param name="dto"></param>
    /// <returns></returns>
    [ProducesResponseType(typeof(StudentResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [Authorize(Roles = UserRoles.Admin)]
    [HttpPost]
    public async Task<ActionResult<StudentResponseDto>> Create(
        CreateStudentDto dto)
    {
        if (await _studentService.Count() >= _settings.MaxStudents)
        {
            return Problem(
                title: "Student limit reached",
                detail: $"This school allows at most {_settings.MaxStudents} students.",
                statusCode: StatusCodes.Status409Conflict);
        }

        if (await _studentService.EmailExists(dto.Email))
        {
            return Problem(
                title: "Duplicate email",
                detail: $"A student with email {dto.Email} already exists.",
                statusCode: StatusCodes.Status409Conflict);
        }

        var created = await _studentService.Create(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            created);
    }

    // UPDATE STUDENT
    /// <summary>
    /// Updates the details of an existing student.
    /// </summary>
    /// <response code="204">Student updated successfully.</response>
    /// <response code="400">Invalid student ID or student details.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">User does not have permission to update a student.</response>
    /// <response code="404">Student with the given ID was not found.</response>
    /// <response code="409">Another student already uses this email.</response>
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [HttpPut("{id}")]
    [Authorize(Roles = UserRoles.Admin)]
    public async Task<IActionResult> Update(
        int id, UpdateStudentDto dto)
    {
        if (id <= 0)
        {
            return BadRequest("Invalid student ID.");
        }

        var existingStudent = await _studentService.GetById(id);

        if (existingStudent == null)
        {
            return NotFound();
        }

        if (await _studentService.EmailExists(dto.Email, id))
        {
            return Problem(
                title: "Duplicate email",
                detail: $"Another student already uses {dto.Email}.",
                statusCode: StatusCodes.Status409Conflict);
        }

        await _studentService.Update(id, dto);

        return NoContent();
    }

    // DELETE STUDENT
    /// <summary>
    /// Deletes an existing student using the student ID.
    /// </summary>
    /// <response code="204">Student deleted successfully.</response>
    /// <response code="400">Student ID must be greater than zero.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Only Admin users can delete students.</response>
    /// <response code="404">Student with the given ID was not found.</response>
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [HttpDelete("{id:int}")]
    
    [Authorize(Roles =UserRoles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0)
        {
            return BadRequest("Invalid student ID.");
        }

        bool deleted = await _studentService.Delete(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    // ADD COURSE GRADE
    [HttpPost("{id:int}/grades")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AddGrade(
        int id, AddGradeDto dto)
    {
        bool added = await _studentService.AddGrade(id, dto);

        if (!added)
        {
            return NotFound();
        }

        return CreatedAtAction(
            nameof(GetGpa),
            new { id },
            dto);
    }

    // CALCULATE GPA
    [HttpGet("{id:int}/gpa")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<GpaResponseDto>> GetGpa(int id)
    {
        var result = await _studentService.CalculateGpa(id);

        if (result == null)
        {
            return NotFound();
        }

        return Ok(result);
    }


    //this is when we have no DB (in-memery <List>)
    //[HttpGet]
    //public ActionResult<IEnumerable<StudentResponseDto>> GetAll()
    //{
    //    return Ok(_studentService.GetAll());
    //}

    ////GetById
    //[HttpGet("{id:int}")]
    //public ActionResult<IEnumerable<StudentResponseDto>> GetById(int id)
    //{
    //    if (id <= 0)
    //    {
    //        return Problem(title: "Invalid id",
    //            detail: "Id must be greater than zero.",
    //            statusCode: StatusCodes.Status400BadRequest);
    //    }

    //    var student = _studentService.GetById(id);
    //    if (student == null)
    //    {
    //        return NotFound();
    //    }

    //    return Ok(student);
    //}

    //[HttpGet("by-email")]
    //public ActionResult<StudentResponseDto> GetByEmail(string? email)
    //{
    //    if (string.IsNullOrWhiteSpace(email) || !new EmailAddressAttribute().IsValid(email))
    //    {
    //        return Problem(title: "Invalid email",
    //            detail: "Send a valid email, for example ?email=a@b.com",
    //            statusCode: StatusCodes.Status400BadRequest);
    //    }

    //    var student = _studentService.GetByEmail(email);
    //    if (student == null)
    //    {
    //        return NotFound();
    //    }

    //    return Ok(student);
    //}
    //[HttpPost]
    //public ActionResult<StudentResponseDto> Create(CreateStudentDto dto)
    //{
    //    if (_studentService.Count() >= _settings.MaxStudents)
    //    {
    //        return Problem(title: "Student limit reached",
    //            detail: $"This school allows at most {_settings.MaxStudents} students.",
    //            statusCode: StatusCodes.Status409Conflict);
    //    }

    //    if (_studentService.EmailExists(dto.Email)) 
    //    {
    //        return Problem(title: "Duplicate email",
    //            detail: $"A student with email {dto.Email} already exists.",
    //            statusCode: StatusCodes.Status409Conflict);
    //    }


    //    var created = _studentService.Create(dto);
    //    return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    //}


    //[HttpPut("{id:int}")]
    //public IActionResult Update(int id, UpdateStudentDto dto)
    //{
    //    if (_studentService.GetById(id) == null)
    //    {
    //        return NotFound();
    //    }

    //    if (_studentService.EmailExists(dto.Email, id))
    //    {
    //        return Problem(title: "Duplicate email",
    //            detail: $"Another student already uses {dto.Email}.",
    //            statusCode: StatusCodes.Status409Conflict);
    //    }

    //    _studentService.Update(id, dto);
    //    return NoContent();
    //}

    //[HttpDelete("{id:int}")]
    //public IActionResult Delete(int id)
    //{
    //    bool deleted = _studentService.Delete(id);
    //    if (!deleted)
    //    {
    //        return NotFound();
    //    }

    //    return NoContent();
    //}

    //[HttpPost("{id:int}/grades")]
    //[ProducesResponseType(StatusCodes.Status201Created)]
    //[ProducesResponseType(StatusCodes.Status404NotFound)]
    //public IActionResult AddGrade(int id, AddGradeDto dto)
    //{
    //    if(!_studentService.AddGrade(id, dto))
    //    {
    //        return NotFound();
    //    }
    //    return CreatedAtAction(nameof(GetGpa), new { id }, dto);
    //}

    //[HttpGet("{id:int}/gpa")]
    //[ProducesResponseType(StatusCodes.Status200OK)]
    //[ProducesResponseType(StatusCodes.Status404NotFound)]
    //public ActionResult<GpaResponseDto> GetGpa(int id)
    //{
    //    var result = _studentService.CalculateGpa(id);
    //    if (result == null)
    //    {
    //        return NotFound();
    //    }

    //    return Ok(result);
    //}
}
    