//this infocontroller is used to demonstarte the diff ways to reading the config values 
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options; //allows to use the IOptions<T> to access the configuration settings 
using MyFirstApi.Settings; //allows to use the SchoolSetting properties 

namespace MyFirstApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InfoController : ControllerBase
{
    //reading the values in 3 ways 
    private readonly IConfiguration _config;  
    private readonly SchoolSettings _settings; 
    private readonly IWebHostEnvironment _env;


    //Constructor - Dependency Injection - we are injecting the 3 services into the controller using DIO
    public InfoController(
        IConfiguration config, 
        IOptions<SchoolSettings> options,  
        IWebHostEnvironment env)  
    {
        _config = config; 
        _settings = options.Value; //accessing the actual values of the SchoolSettings (the properties)
        _env = env; //telling which env it is running Development or Staging or Production 
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            //the 3 wasy to read the config values
            environment = _env.EnvironmentName, //1. through env
            viaIndexer = _config["SchoolSettings:SchoolName"],  //2. through indexer - this reads the values as a string
            viaGetValue = _config.GetValue<int>("SchoolSettings:MaxStudents"), //3. through GetValue - Reads and converts the value into the specified data type.
            viaOptions = new
            {
                _settings.SchoolName,
                _settings.SupportEmail,
                _settings.MaxStudents,
                _settings.AllowedCourses
            },
            missingKeyDefault = _config.GetValue<int>("SchoolSettings:DoesNotExist", -1) 
        });
    }
}