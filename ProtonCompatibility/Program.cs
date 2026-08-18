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
            Description = "Steam API key for accessing user libraries, overrides .env if it exists"
        };
        Option<string> UserId = new("--id")
        {
            Description = "user ID found in the steam commutity user url. e.g. [fill out dude]. overrides .env if it exists"
        };
        RootCommand rootCommand = new("steam library proton compatibility tool");
        rootCommand.Options.Add(ApiKey);
        rootCommand.Options.Add(UserId);

        ParseResult parseResult = rootCommand.Parse(args);

        try
        {
            if (!string.IsNullOrEmpty(args[0])) SteamApiKey = args[0]; else SteamApiKey = Environment.GetEnvironmentVariable("SteamApiKey");
            if (!string.IsNullOrEmpty(args[1])) SteamId = args[1]; else SteamId = Environment.GetEnvironmentVariable("SteamId");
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