using ERI.Providers;
using Microsoft.AspNetCore.Mvc;
using ERI.Models;

namespace ERI.Controllers
{
    [ApiController]
    [Route("/eri/towary")]
    public class TowaryController : ControllerBase
    {

        [HttpGet(Name =  "GetTowary")]
        public IEnumerable<TowaryModel> Get()
        {
            Console.WriteLine("GET TOWARY");
            var s = EnovaLoader.Instance.Session;

            return new EnovaProvider().GetTowary().Select(towar => new TowaryModel(towar));
        }
    }
}