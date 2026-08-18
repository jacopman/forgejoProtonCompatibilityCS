using System.CommandLine;
using System.CommandLine.Parsing;
using dotenv.net;
// using System.CommandLine;
using ProtonCompatibility.Utilities;

namespace ProtonCompatibility;

public class Program
{
    // ___ CONFIGURATION ___
    private static string? SteamApiKey;
    private static string? SteamId;

    static async Task<int> Main(string[] args)
    {
        DotEnv.Load(options: new DotEnvOptions(probeForEnv: true));
        Option<string> ApiKey = new("--key")
        {
            Description = "Steam API key for accessing user libraries, this flag overrides the corresponding .env variable if it exists"
        };
        Option<string> UserId = new("--id")
        {
            Description = "user ID found in the steam commutity user url. generated at https://steamcommunity.com/login/home/?goto=%2Fdev%2Fapikey. this flag overrides the corresponding .env variable if it exists"
        };
        RootCommand rootCommand = new("steam library proton compatibility tool");
        rootCommand.Options.Add(ApiKey);
        rootCommand.Options.Add(UserId);

        ParseResult parseResult = rootCommand.Parse(args);
        if (parseResult.Errors.Count == 0)
        {    
        if (parseResult.GetValue(ApiKey) is string apiKey && !string.IsNullOrEmpty(apiKey)) SteamApiKey = apiKey;
        else SteamApiKey = Environment.GetEnvironmentVariable("SteamApiKey");
        
        if (parseResult.GetValue(UserId) is string id && !string.IsNullOrEmpty(id)) SteamId = id;
        else SteamId = Environment.GetEnvironmentVariable("SteamId");
        }
        else
        {
            Console.WriteLine("Error parsing command line arguments:");
            foreach (var error in parseResult.Errors)
            {
                Console.WriteLine($"- {error.Message}");
            }
            return 1;
        }

        try
        {
            await Wrappers.Main(SteamApiKey, SteamId);
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
            return 1;
        }
    }
}