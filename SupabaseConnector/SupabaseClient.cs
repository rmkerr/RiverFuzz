using Database.Entities;
using Postgrest;

namespace SupabaseConnector;

public class SupabaseClient
{
    private readonly string _supabaseUrl;
    private readonly string _supabaseKey;
    private readonly string _username;
    private readonly string _password;

    // The C# client works in terms of one project at a time.
    private readonly string _project;
    private int _projectId;

    private readonly Supabase.Client _supabaseClient;
    private readonly QueryOptions _insertOptions = new QueryOptions { Returning = QueryOptions.ReturnType.Representation };

    public SupabaseClient(string supabaseUrl, string supabaseKey, string project, string username, string password)
    {
        _supabaseUrl = supabaseUrl;
        _supabaseKey = supabaseKey;
        _project = project;
        _username = username;
        _password = password;

        _supabaseClient = new Supabase.Client(_supabaseUrl, _supabaseKey);
    }

    public async Task Connect()
    {
        await _supabaseClient.InitializeAsync();

        try
        {
            await _supabaseClient.Auth.SignIn(_username, _password);
        }
        catch (Exception e)
        {
            // Retry. This can throw in C# and it will work as expected.
            await _supabaseClient.Auth.SignIn(_username, _password);
        }

        var result = await _supabaseClient.From<ProjectEntity>().Select("*").Where(x => x.project_name == _project).Get();
        _projectId = result.Models.First().id ?? throw new Exception("Could not get ID of project");
    }

    /*
     * Endpoints
     */
    public async Task<List<KnownEndpointEntity>> GetAllEndpoints()
    {
        var result = await _supabaseClient.From<KnownEndpointEntity>().Select("*").Get();
        return result.Models;
    }

    public async Task<List<KnownEndpointEntity>> GetEndpointBySignature(string signature)
    {
        var result = await _supabaseClient
            .From<KnownEndpointEntity>()
            .Select("*")
            .Where(x => x.signature == signature)
            .Where(x => x.project_id == _projectId)
            .Get();
        return result.Models;
    }

    public async Task<KnownEndpointEntity> GetEndpointById(int id)
    {
        var result = await _supabaseClient
            .From<KnownEndpointEntity>()
            .Select("*")
            .Where(x => x.id == id)
            .Get();
        return result.Models.First();
    }

    public async Task<int> AddEndpoint(KnownEndpointEntity endpoint)
    {
        endpoint.project_id = _projectId;
        var result = await _supabaseClient.From<KnownEndpointEntity>().Insert(endpoint, _insertOptions);
        return result.Models.First().id ?? throw new Exception("Could not get ID of inserted endpoint");
    }

    /*
     * Projects
     */
    public async Task<List<ProjectEntity>> GetAllProjects()
    {
        var result = await _supabaseClient.From<ProjectEntity>().Select("*").Get();
        return result.Models;
    }

    public async Task<ProjectEntity> GetProjectById(int id)
    {
        var result = await _supabaseClient.From<ProjectEntity>().Select("*").Where(x => x.id == id).Get();
        return result.Models.First();
    }

    public async Task<int> AddProject(ProjectEntity project)
    {
        var result = await _supabaseClient.From<ProjectEntity>().Insert(project, _insertOptions);
        return result.Models.First().id ?? throw new Exception("Could not get ID of inserted project");
    }

    /*
    * Runs
    */
    public async Task<List<RunEntity>> GetAllRuns()
    {
        var result = await _supabaseClient.From<RunEntity>().Select("*").Get();
        return result.Models;
    }

    public async Task<RunEntity> GetRunById(int id)
    {
        var result = await _supabaseClient.From<RunEntity>().Select("*").Where(x => x.id == id).Get();
        return result.Models.First();
    }

    public async Task<int> AddRun(RunEntity run)
    {
        run.project_id = _projectId;
        var result = await _supabaseClient.From<RunEntity>().Insert(run, _insertOptions);
        return result.Models.First().id ?? throw new Exception("Could not get ID of inserted run");
    }
    /*
     * Found Behaviors
     */
    public async Task<List<FoundBehaviorEntity>> GetAllBehaviors()
    {
        var result = await _supabaseClient.From<FoundBehaviorEntity>().Select("*").Get();
        return result.Models;
    }

    public async Task<List<FoundBehaviorEntity>> GetBehaviorsByEndpointId(int endpointId)
    {
        var result = await _supabaseClient
            .From<FoundBehaviorEntity>()
            .Select("*")
            .Where(x => x.endpoint_id == endpointId)
            .Get();
        return result.Models;
    }

    public async Task<List<FoundBehaviorEntity>> GetBehaviorsByRunId(int runId)
    {
        var result = await _supabaseClient
            .From<FoundBehaviorEntity>()
            .Select("*")
            .Where(x => x.run_id == runId)
            .Get();
        return result.Models;
    }

    public async Task<FoundBehaviorEntity> GetBehaviorById(int id)
    {
        var result = await _supabaseClient
            .From<FoundBehaviorEntity>()
            .Select("*")
            .Where(x => x.id == id)
            .Get();
        return result.Models.First();
    }

    public async Task<int> AddBehavior(FoundBehaviorEntity behavior)
    {
        behavior.project_id = _projectId;
        var result = await _supabaseClient.From<FoundBehaviorEntity>().Insert(behavior, _insertOptions);
        return result.Models.First().id ?? throw new Exception("Could not get ID of inserted behavior");
    }

    /*
     * Behavior stages
     */

    public async Task<List<BehaviorStageEntity>> GetAllBehaviorStages()
    {
        var result = await _supabaseClient.From<BehaviorStageEntity>().Select("*").Get();
        return result.Models;
    }

    public async Task<List<BehaviorStageEntity>> GetBehaviorStagesByBehaviorId(int behaviorId)
    {
        var result = await _supabaseClient
            .From<BehaviorStageEntity>()
            .Select("*")
            .Where(x => x.behavior_id == behaviorId)
            .Get();
        return result.Models;
    }

    public async Task<BehaviorStageEntity> GetBehaviorStageById(int id)
    {
        var result = await _supabaseClient
            .From<BehaviorStageEntity>()
            .Select("*")
            .Where(x => x.id == id)
            .Get();
        return result.Models.First();
    }

    public async Task<int> AddBehaviorStage(BehaviorStageEntity behaviorStage)
    {
        behaviorStage.project_id = _projectId;
        var result = await _supabaseClient.From<BehaviorStageEntity>().Insert(behaviorStage, _insertOptions);
        return result.Models.First().id ?? throw new Exception("Could not get ID of inserted behavior stage");
    }

    /*
     * Configurations
     */

    public async Task<List<ConfigurationEntity>> GetAllConfigurations()
    {
        var result = await _supabaseClient.From<ConfigurationEntity>().Select("*").Get();
        return result.Models;
    }

    public async Task<List<ConfigurationEntity>> GetConfigurationsByProjectId(int projectId)
    {
        var result = await _supabaseClient
            .From<ConfigurationEntity>()
            .Select("*")
            .Where(x => x.project_id == projectId)
            .Get();
        return result.Models;
    }

    public async Task<ConfigurationEntity> GetConfigurationById(int id)
    {
        var result = await _supabaseClient
            .From<ConfigurationEntity>()
            .Select("*")
            .Where(x => x.id == id)
            .Where(x => x.project_id == _projectId)
            .Get();
        return result.Models.FirstOrDefault() ?? throw new Exception("Could not get configuration by ID");
    }

    public async Task<ConfigurationEntity> GetConfigurationByName(string name)
    {
        var result = await _supabaseClient
            .From<ConfigurationEntity>()
            .Select("*")
            .Where(x => x.name == name)
            .Where(x => x.project_id == _projectId)
            .Get();
        return result.Models.FirstOrDefault() ?? throw new Exception($"Could not find configuration with name \"{name}\"");
    }

    public async Task<int> AddConfiguration(ConfigurationEntity configuration)
    {
        configuration.project_id = _projectId;
        var result = await _supabaseClient.From<ConfigurationEntity>().Insert(configuration, _insertOptions);
        return result.Models.First().id ?? throw new Exception("Could not get ID of inserted configuration");
    }

    /*
     * InputTokens
     */
    public async Task<List<InputTokenEntity>> GetAllInputTokens()
    {
        var result = await _supabaseClient.From<InputTokenEntity>().Select("*").Get();
        return result.Models;
    }

    public async Task<List<InputTokenEntity>> GetInputTokensByProjectId(int projectId)
    {
        var result = await _supabaseClient
            .From<InputTokenEntity>()
            .Select("*")
            .Where(x => x.project_id == projectId)
            .Get();
        return result.Models;
    }

    public async Task<InputTokenEntity> GetInputTokenById(int id)
    {
        var result = await _supabaseClient
            .From<InputTokenEntity>()
            .Select("*")
            .Where(x => x.id == id)
            .Get();
        return result.Models.FirstOrDefault() ?? throw new Exception("Could not get input token by ID");
    }

    public async Task<List<InputTokenEntity>> GetInputTokensByStageId(int stageId)
    {
        var result = await _supabaseClient
            .From<InputTokenEntity>()
            .Select("*")
            .Where(x => x.stage_id == stageId)
            .Get();
        return result.Models;
    }

    public async Task<int> AddInputToken(InputTokenEntity inputToken)
    {
        inputToken.project_id = _projectId;
        var result = await _supabaseClient.From<InputTokenEntity>().Insert(inputToken, _insertOptions);
        return result.Models.First().id ?? throw new Exception("Could not get ID of inserted input token");
    }

    /*
     * Output tokens
     */
    
    public async Task<List<OutputTokenEntity>> GetAllOutputTokens()
    {
        var result = await _supabaseClient.From<OutputTokenEntity>().Select("*").Get();
        return result.Models;
    }

    public async Task<List<OutputTokenEntity>> GetOutputTokensByProjectId(int projectId)
    {
        var result = await _supabaseClient
            .From<OutputTokenEntity>()
            .Select("*")
            .Where(x => x.project_id == projectId)
            .Get();
        return result.Models;
    }

    public async Task<OutputTokenEntity> GetOutputTokenById(int id)
    {
        var result = await _supabaseClient
            .From<OutputTokenEntity>()
            .Select("*")
            .Where(x => x.id == id)
            .Get();
        return result.Models.FirstOrDefault() ?? throw new Exception("Could not get output token by ID");
    }

    public async Task<List<OutputTokenEntity>> GetOutputTokensByStageId(int stageId)
    {
        var result = await _supabaseClient
            .From<OutputTokenEntity>()
            .Select("*")
            .Where(x => x.stage_id == stageId)
            .Get();
        return result.Models;
    }

    public async Task<int> AddOutputToken(OutputTokenEntity outputToken)
    {
        outputToken.project_id = _projectId;
        var result = await _supabaseClient.From<OutputTokenEntity>().Insert(outputToken, _insertOptions);
        return result.Models.First().id ?? throw new Exception("Could not get ID of inserted output token");
    }

    /*
     * Constants
     */

    public async Task<List<ConstantEntity>> GetAllConstants()
    {
        var result = await _supabaseClient.From<ConstantEntity>().Select("*").Get();
        return result.Models;
    }

    public async Task<List<ConstantEntity>> GetConstantsByProjectId(int projectId)
    {
        var result = await _supabaseClient
            .From<ConstantEntity>()
            .Select("*")
            .Where(x => x.project_id == projectId)
            .Get();
        return result.Models;
    }

    public async Task<ConstantEntity> GetConstantById(int id)
    {
        var result = await _supabaseClient
            .From<ConstantEntity>()
            .Select("*")
            .Where(x => x.id == id)
            .Get();
        return result.Models.FirstOrDefault() ?? throw new Exception("Could not get constant by ID");
    }

    public async Task<int> AddConstant(ConstantEntity constant)
    {
        constant.project_id = _projectId;
        var result = await _supabaseClient.From<ConstantEntity>().Insert(constant, _insertOptions);
        return result.Models.First().id ?? throw new Exception("Could not get ID of inserted constant");
    }

    /*
     * Substitutions
     */
    
    public async Task<List<SubstitutionEntity>> GetAllSubstitutions()
    {
        var result = await _supabaseClient.From<SubstitutionEntity>().Select("*").Get();
        return result.Models;
    }

    public async Task<List<SubstitutionEntity>> GetSubstitutionsByProjectId(int projectId)
    {
        var result = await _supabaseClient
            .From<SubstitutionEntity>()
            .Select("*")
            .Where(x => x.project_id == projectId)
            .Get();
        return result.Models;
    }

    public async Task<SubstitutionEntity> GetSubstitutionById(int id)
    {
        var result = await _supabaseClient
            .From<SubstitutionEntity>()
            .Select("*")
            .Where(x => x.id == id)
            .Get();
        return result.Models.FirstOrDefault() ?? throw new Exception("Could not get substitution by ID");
    }

    public async Task<List<SubstitutionEntity>> GetSubstitutionsByTargetStageId(int stageId)
    {
        var result = await _supabaseClient
            .From<SubstitutionEntity>()
            .Select("*")
            .Where(x => x.target_stage_id == stageId)
            .Get();
        return result.Models;
    }

    public async Task<List<SubstitutionEntity>> GetSubstitutionsBySourceStageId(int stageId)
    {
        var result = await _supabaseClient
            .From<SubstitutionEntity>()
            .Select("*")
            .Where(x => x.source_stage_id == stageId)
            .Get();
        return result.Models;
    }

    public async Task<int> AddSubstitution(SubstitutionEntity substitution)
    {
        substitution.project_id = _projectId;
        var result = await _supabaseClient.From<SubstitutionEntity>().Insert(substitution, _insertOptions);
        return result.Models.First().id ?? throw new Exception("Could not get ID of inserted substitution");
    }
}
