using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.IO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using WebView.Models;
using WebView.Models.Results;
using CaptureParse.Parsers;

using Database;
using Database.Entities;
using Database.Repositories;
using HttpTokenize;

namespace FuzzController.Controllers;

[ApiController]
[Route("[controller]")]
public class EndpointsController : ControllerBase
{
    private readonly ILogger<EndpointsController> _logger;
    private readonly IFuzzerRepository _endpointRepository;
    private readonly IConfiguration _configuration;


    public EndpointsController(ILogger<EndpointsController> logger, IFuzzerRepository endpointRepo, IConfiguration configuration)
    {
        _logger = logger;
        _endpointRepository = endpointRepo;
        _configuration = configuration;
    }

    [HttpGet]
    [Route("API/ById/{id}")]
    public async Task<ActionResult<KnownEndpointEntity>> GetByID(int id)
    {
        return await _endpointRepository.GetEndpointById(id);
    }

    [HttpGet]
    [Route("API/All")]
    public async Task<ActionResult<List<KnownEndpointEntity>>> GetAll()
    {
        return await _endpointRepository.GetAllEndpoints();
    }

    [HttpPost]
    [Route("API/Add")]
    public IActionResult APIAddEndpoint(RequestViewModel request)
    {
        KnownEndpointEntity entity = new KnownEndpointEntity();

        entity.content = request.content;
        entity.headers = request.headers;
        entity.method = request.method;
        entity.url = request.url;
        _endpointRepository.AddEndpoint(entity);

        return Ok();
    }

    [HttpPost]
    [Route("API/AddFromFile")]
    public IActionResult APIAddEndpointFromFile(EndpointFileViewModel model)
    {
        ICaptureParse parser;
        switch (model.FileFormat)
        {
            case "Burp":
                parser = new BurpCaptureParse();
                break;
            case "Text":
            default:
                parser = new TextCaptureParse();
                break;
        }

        foreach (IFormFile file in model.Files)
        {
            StreamReader sr = new StreamReader(file.OpenReadStream());
            string content = sr.ReadToEnd();

            // TODO: Replace the hardcoded URL here.
            List<KnownEndpoint> requests = parser.ParseRequestFile(content, "http://localhost");
            foreach (KnownEndpoint endpoint in requests)
            {
                KnownEndpointEntity entity = KnownEndpointEntity.FromKnownEndpoint(endpoint);

                // Default friendly name is url.
                entity.friendly_name = endpoint.Request.Url.PathAndQuery;

                _endpointRepository.AddEndpoint(entity);
            }
        }
        return Ok();
    }
    
}
