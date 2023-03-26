using Database.Entities;

namespace SupabaseConnector;

public class SupabaseClient
{
    private readonly string _supabaseUrl;
    private readonly string _supabaseKey;
    private readonly string _username;
    private readonly string _password;
    private readonly Supabase.Client _supabaseClient;

    public SupabaseClient(string supabaseUrl, string supabaseKey, string username, string password)
    {
        _supabaseUrl = supabaseUrl;
        _supabaseKey = supabaseKey;
        _username = username;
        _password = password;

        _supabaseClient = new Supabase.Client(_supabaseUrl, _supabaseKey);
    }

    public async Task Connect()
    {
        await _supabaseClient.InitializeAsync();

        try {
            await _supabaseClient.Auth.SignIn(_username, _password);
        }
        catch (Exception e)
        {
            // Retry. This can throw in C# and it will work as expected.
            await _supabaseClient.Auth.SignIn(_username, _password);
        }
    }

    public async Task<List<KnownEndpointEntity>> GetAllEndpoints()
    {
        var result = await _supabaseClient.From<KnownEndpointEntity>().Select("*").Get();
        return result.Models;
    }

    public async Task<List<KnownEndpointEntity>> GetEndpointBySignature(string signature)
    {
        var result = await _supabaseClient.From<KnownEndpointEntity>().Select("*").Where(x => x.signature == signature).Get();
        return result.Models;
    }
    
    public async Task<KnownEndpointEntity> GetEndpointById(int id)
    {
        var result = await _supabaseClient.From<KnownEndpointEntity>().Select("*").Where(x => x.id == id).Get();
        return result.Models.First();
    }

    public async Task AddEndpoint(KnownEndpointEntity endpoint)
    {
        await _supabaseClient.From<KnownEndpointEntity>().Insert(endpoint);
    }

}
