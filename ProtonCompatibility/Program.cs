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
    private static bool? ShowExcluded = null;
    private static bool? HideExcluded = null;
    private static string? FilterTier = null;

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
        Option<string> TierFlag = new("--filter-tier")
        {
            Description = "Filter the output to only include games with the specified ProtonDB compatibility tier. Valid values are: [\"Incompatible\", \"Bronze\", \"Silver\", \"Gold\", \"Platinum\", \"Compatible\"]. when this flag is provided, it bypasses Wrappers.filterMode."
        };
        Option<bool> showExcludedGames = new("--show-excluded")
        {
            Description = "when this flag is present, the output will bypass the check to view games protondb had no data for and display them immediately."
        };
        Option<bool> hideExcludedGames = new("--hide-excluded")
        {
            Description = "when this flag is present, the output will bypass the check to view games protondb had no data for to exit the program immediately."
        };
        RootCommand rootCommand = new("steam library proton compatibility tool");
        rootCommand.Options.Add(ApiKey);
        rootCommand.Options.Add(UserId);
        rootCommand.Options.Add(TierFlag);
        rootCommand.Options.Add(hideExcludedGames);
        rootCommand.Options.Add(showExcludedGames);
        ParseResult parseResult = rootCommand.Parse(args);
        if (parseResult.Errors.Count == 0)
        {
            // API Key parsing
            if (parseResult.GetValue(ApiKey) is string apiKey && !string.IsNullOrEmpty(apiKey)) SteamApiKey = apiKey;
            else SteamApiKey = Environment.GetEnvironmentVariable("SteamApiKey");
            // Steam Id parsing
            if (parseResult.GetValue(UserId) is string id && !string.IsNullOrEmpty(id)) SteamId = id;
            else SteamId = Environment.GetEnvironmentVariable("SteamId");

            // Extra Flag parsing
            if (parseResult.GetValue(TierFlag) is string filterTier && !string.IsNullOrEmpty(filterTier)) FilterTier = filterTier;
            else FilterTier = null;
            if (parseResult.GetValue(showExcludedGames) is bool showExcluded)
                {
                    if (showExcluded) ShowExcluded = true;
                    else ShowExcluded = false;
                }
            else ShowExcluded = null;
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
            await Wrappers.Main(SteamApiKey, SteamId, ShowExcluded, FilterTier);
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
            return 1;
        }
    }
}
class Help
{
    
}