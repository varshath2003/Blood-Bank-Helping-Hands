using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace YourNamespace.Controllers
{
    public class CarouselController : ApiController
    {
        [HttpGet]
        [Route("api/carousel/images")]
        public IHttpActionResult GetCarouselImages()
        {
            var images = new List<string>
            {
                "https://wallpapercave.com/wp/wp7897996.jpg",
                "https://wallpapercave.com/wp/wp7898008.jpg",
                "https://wallpapercave.com/wp/wp4323458.jpg",
                "https://wallpapercave.com/wp/wp4323461.png"
            };

            return Ok(images);
        }
    }
}
