using CaptureParse.Parsers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebView.Models
{
    public class EndpointFileViewModel
    {
        public EndpointFileViewModel()
        {
            Files = new List<IFormFile>();
            FileFormat = "OpenAPI"; // TODO
        }

        public IEnumerable<IFormFile> Files { get; set; }
        public string FileFormat { get; set; }
    }
}
