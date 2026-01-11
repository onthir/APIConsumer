using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;
using Testing.Helpers;
using Testing.Models;
using Testing.Services;
using static System.Net.WebRequestMethods;

namespace Testing.Controllers
{
    
    public class APIReaderController: Controller
    {
        private readonly IAPIReader _apiReader;
        public APIReaderController(IAPIReader apiReader) { 
            _apiReader = apiReader;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new JsonTableViewModel());
        }

        // method to read the data
        [HttpPost("retrieve")]
        public async Task<IActionResult> RetrieveData(string? apiEndpoint)
        {

            if(apiEndpoint == null)
            {
                return View("Index", new JsonTableViewModel { Error = "Please Enter a valid Endpoint"});
            }

            var fetch = await _apiReader.FetchJsonAsync(apiEndpoint);


            if (!fetch.Ok || fetch.json == null)
            {
                return View("Index", new JsonTableViewModel
                {
                    Error = fetch.error,
                    Endpoint = apiEndpoint
                });
            }

            var model = JsonTableFormatter.Build(
                fetch.json.RootElement,
                apiEndpoint
            );

            return View("Index", model);

        }


    }
}
