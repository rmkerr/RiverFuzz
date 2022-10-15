using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.IO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using WebView.Models;
using WebView.Models.Results;
using Database;
using Database.Entities;
using Database.Repositories;

namespace FuzzController.Controllers;

[ApiController]
[Route("[controller]")]
public class ResultsController : ControllerBase
{
    private readonly ILogger<ResultsController> _logger;
    private readonly IFuzzerRepository _endpointRepository;
    private readonly IConfiguration _configuration;


    public ResultsController(ILogger<ResultsController> logger, IFuzzerRepository endpointRepo, IConfiguration configuration)
    {
        _logger = logger;
        _endpointRepository = endpointRepo;
        _configuration = configuration;
    }


    [HttpGet]
    [Route("API/Requests/ById/{id}")]
    public async Task<ActionResult<RequestEntity>> GetExecutedRequestById(int id)
    {
        return await _endpointRepository.GetExecutedRequestById(id);
    }

    [HttpGet]
    [Route("API/Requests/BySequence/{id}")]
    public async Task<ActionResult<List<RequestEntity>>> GetExecutedRequestsBySequence(int id)
    {
        return await _endpointRepository.GetExecutedRequestsBySequence(id);
    }

    [HttpGet]
    [Route("API/Requests/All")]
    public async Task<ActionResult<List<RequestEntity>>> GetAllRequests()
    {
        return await _endpointRepository.GetAllExecutedRequests();
    }

    [HttpGet]
    [Route("API/Substitutions/ById/{id}")]
    public async Task<ActionResult<SubstitutionEntity>> GetSubstitutionsById(int id)
    {
        return await _endpointRepository.GetSubstitutionById(id);
    }

    [HttpGet]
    [Route("API/Substitutions/BySequence/{id}")]
    public async Task<ActionResult<List<SubstitutionEntity>>> GetSubstitutionsBySequence(int id)
    {
        return await _endpointRepository.GetSubstitutionsBySequence(id);
    }

    [HttpGet]
    [Route("API/Substitutions/All")]
    public async Task<ActionResult<List<SubstitutionEntity>>> GetAllSubstitutions()
    {
        return await _endpointRepository.GetAllSubstitutions();
    }

    [HttpGet]
    [Route("API/Sequences/All")]
    public async Task<ActionResult<List<RequestSequenceEntity>>> GetAllRequestSequences()
    {
        return await _endpointRepository.GetAllRequestSequences();
    }

    [HttpGet]
    [Route("API/Sequences/ById/{id}")]
    public async Task<ActionResult<RequestSequenceEntity>> GetRequestSequenceById(int id)
    {
        return await _endpointRepository.GetRequestSequenceById(id);
    }

    [HttpGet]
    [Route("API/Statistics")]
    public async Task<List<FuzzerRunViewModel>> APIStatistics()
    {
        return await GetRunSummaries();
    }

    private async Task<List<FuzzerRunViewModel>> GetRunSummaries()
    {
        List<FuzzerRunViewModel> runModels = new List<FuzzerRunViewModel>();
        List<FuzzerRunEntity> runEntities = await _endpointRepository.GetAllFuzzerRuns();

        foreach (FuzzerRunEntity runEntity in runEntities)
        {
            List<FuzzerGenerationEntity> generationEntities = await _endpointRepository.GetFuzzerGenerationByRun(runEntity.id.Value);

            FuzzerRunViewModel runModel = new FuzzerRunViewModel(runEntity);
            foreach (FuzzerGenerationEntity generationEntity in generationEntities)
            {
                runModel.Generations.Add(new FuzzerGenerationViewModel(generationEntity));
            }

            runModels.Add(runModel);
        }

        return runModels;
    }

    private async Task<RequestSequenceViewModel> GetFullSequence(int id)
    {
        RequestSequenceEntity sequence = await _endpointRepository.GetRequestSequenceById(id);
        List<RequestEntity> requests = await _endpointRepository.GetExecutedRequestsBySequence(id);
        List<ResponseEntity> responses = await _endpointRepository.GetResponsesBySequence(id);
        List<SubstitutionEntity> substitutions = await _endpointRepository.GetSubstitutionsBySequence(id);
        List<RequestSequenceLabelEntity> labels = await _endpointRepository.GetRequestSequenceLabelsBySequence(id);

        requests.Sort(delegate (RequestEntity left, RequestEntity right)
        {
            return left.sequence_position - right.sequence_position ?? 0;
        });

        responses.Sort(delegate (ResponseEntity left, ResponseEntity right)
        {
            return left.sequence_position - right.sequence_position ?? 0;
        });

        RequestSequenceViewModel sequenceViewModel = new RequestSequenceViewModel(sequence);

        foreach (RequestEntity entity in requests)
        {
            var model = new RequestViewModel(entity);
            model.Sequence = sequenceViewModel;
            sequenceViewModel.Requests.Add(model);
        }

        foreach (ResponseEntity entity in responses)
        {
            var model = new ResponseViewModel(entity);
            model.Sequence = sequenceViewModel;
            sequenceViewModel.Responses.Add(model);
        }

        // Add labels
        foreach (RequestSequenceLabelEntity label in labels)
        {
            sequenceViewModel.Labels.Add(new RequestSequenceLabelViewModel(label));
        }

        // Split substitutions.
        List<List<SubstitutionViewModel>> substitutionsGrouped = new List<List<SubstitutionViewModel>>();
        for (int i = 0; i < sequence.request_count; ++i)
        {
            List<SubstitutionViewModel> stage = new List<SubstitutionViewModel>();
            foreach (SubstitutionEntity entity in substitutions)
            {
                if (entity.sequence_position == i)
                {
                    var model = new SubstitutionViewModel(entity);
                    model.Sequence = sequenceViewModel;
                    stage.Add(model);
                }
            }
            sequenceViewModel.Substitutions.Add(stage);
        }

        if (_configuration.GetValue<bool>("ShowDebugMetadata", false))
        {
            List<SequenceMetadataEntity> metadataEntities = await _endpointRepository.GetSequenceMetadata(id);
            foreach (SequenceMetadataEntity entity in metadataEntities)
            {
                sequenceViewModel.Metadata.Add(new SequenceMetadataViewModel(entity));
            }
            sequenceViewModel.ShowMetadata = true;
        }

        return sequenceViewModel;
    }
}
