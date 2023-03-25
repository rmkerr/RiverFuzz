using Database.Entities;

namespace SupabaseConnector;

public class SupabaseClient
{
    private readonly string _supabaseUrl;
    private readonly string _supabaseKey;
    private readonly Supabase.Client _supabaseClient;

    public SupabaseClient(string supabaseUrl, string supabaseKey)
    {
        _supabaseUrl = supabaseUrl;
        _supabaseKey = supabaseKey;

        _supabaseClient = new Supabase.Client(_supabaseUrl, _supabaseKey);
    }

    public async Task Connect(string username, string password)
    {
        await _supabaseClient.InitializeAsync();
        await _supabaseClient.Auth.SignIn(username, password);
        Console.WriteLine(_supabaseClient.Auth.CurrentUser.Id);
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

    public async Task AddEndpoint(KnownEndpointEntity endpoint)
    {
        await _supabaseClient.From<KnownEndpointEntity>().Insert(endpoint);
    }

}
