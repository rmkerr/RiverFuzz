using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.IO;
using Database.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using WebView.Models;

namespace FuzzController.Controllers;

[ApiController]
[Route("[controller]")]
public class DictionaryController : ControllerBase
{
    private readonly ILogger<DictionaryController> _logger;
    private readonly IFuzzerRepository _endpointRepository;

    public DictionaryController(ILogger<DictionaryController> logger, IFuzzerRepository endpointRepo)
    {
        _logger = logger;
        _endpointRepository = endpointRepo;
    }

    [HttpPost]
    [Route("AddFromFile")]
    public IActionResult APIAddEndpointFromFile(DictionaryUploadViewModel model)
    {
        foreach (IFormFile file in model.Files)
        {
            StreamReader sr = new StreamReader(file.OpenReadStream());

            List<string> entries = new List<string>();
            string? content = sr.ReadLine();
            while (content != null)
            {
                entries.Add(content);
                content = sr.ReadLine();
            }

            _endpointRepository.AddDictionary(model.Name ?? "", entries);
        }
        return RedirectToAction("AddFromFile");
    }
}
