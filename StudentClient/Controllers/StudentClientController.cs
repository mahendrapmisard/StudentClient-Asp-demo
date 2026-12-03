using Microsoft.AspNetCore.Mvc;

namespace StudentClient.Controllers
{


    [ApiController]
    [Route("api/[Controller]")]
    public class StudentClientController :ControllerBase
    {
        [HttpGet]
        [Route("getheaders")]
        public async Task<IActionResult> getheaders()
        {
            //var data = new List<string>() { "mahendra", "misard" };
            var request = HttpContext.Request;
            return Ok(request.Headers);
        }


        [HttpGet]
        [Route("getstudents")]
        public async Task<IActionResult> getstudents()
        {
            //var data = new List<string>() { "mahendra", "misard" };
            //var request = HttpContext.Request;

           // HttpClient client = new HttpClient();
           //var result = await client.GetAsync("https://localhost:7083/api/students/GetAllStudents");
            
           // var httpcontent = result.Content;

           // string result2 = await httpcontent.ReadAsStringAsync();
            //return Content(result2,"application/json");

            List<string> data = new List<string>
            {
                "mahendra",
                "madan",
                "pujitha"
            };

            return Ok(data);
        }
    }
}
