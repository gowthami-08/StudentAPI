using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MyFirstApi.Controllers
{
    [ApiController]                 
                                    //controller route
    [Route("api/[controller]")]  //base address of the TestController 
   

    //the calss where  we start writing the API Methods
    public class TestController : ControllerBase  //: ControllerBase - inherits Web API helpers
        
    {
        //Http Method - this tells the API to handle a GET request 
        [HttpGet("hello")]  //action route - this gives the action route

        //return type and the status code
        public IActionResult Hello()
        {
            return Ok("Hello from TestController");
        }
    }
}// final route = controller route + actioin route 