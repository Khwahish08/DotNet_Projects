using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MyFirstWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FruitsAPIController : ControllerBase
    {
        public List<string> fruits = new List<string>
        {
            "Apple",
            "Banana",
            "Mango",
            "Cherry",
            "Guvava"
        };

        [HttpGet]
        public List<string> getfruits()
        {
            return fruits;
        }

        [HttpGet("{index}")]
        public string getfruitsByIndex(int index)
        {
            return fruits.ElementAt(index);
        }

    }
}
