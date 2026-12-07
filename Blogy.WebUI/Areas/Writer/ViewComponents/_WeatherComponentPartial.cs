using Blogy.WebUI.Areas.Writer.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net.Http.Headers;

namespace Blogy.WebUI.Areas.Writer.ViewComponents
{
    public class _WeatherComponentPartial : ViewComponent
    {

        public async Task<IViewComponentResult> InvokeAsync()
        {

            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://weatherapi-com.p.rapidapi.com/forecast.json?q=Istanbul&days=3&lang=TR"),
                Headers =
    {
        { "x-rapidapi-key", "37a7d71a37msh26fee5c4314fa6dp1d1043jsn0c26a3096c90"  },

       { "x-rapidapi-host", "" },
	},
            };
            using (var response = await client.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
                var body = await response.Content.ReadAsStringAsync();
                //return Content(body);
                var values = JsonConvert.DeserializeObject<WeatherViewModel>(body);
                return View(values);
            }
        }
    }
}


