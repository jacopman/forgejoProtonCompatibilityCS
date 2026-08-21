using System.CommandLine;
using System.CommandLine.Parsing;
using dotenv.net;
// using System.CommandLine;
using ProtonCompatibility.Utilities;

namespace ProtonCompatibility;

public class Program
{
    static int Main(string[] args)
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

        rootCommand.SetAction(parseResult =>
        {
            string? steamApiKey = parseResult.GetValue(ApiKey);
            string? steamId = parseResult.GetValue(UserId);
            string? filterTier = parseResult.GetValue(TierFlag);
            bool? showExcluded = parseResult.GetValue(showExcludedGames);

            if (string.IsNullOrWhiteSpace(steamApiKey))
            {
                steamApiKey = Environment.GetEnvironmentVariable("SteamApiKey");
            }

            if (string.IsNullOrWhiteSpace(steamId))
            {
                steamId = Environment.GetEnvironmentVariable("SteamId");
            }

            try
            {
                Wrappers.Main(steamApiKey, steamId, showExcluded, filterTier).GetAwaiter().GetResult();
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                return 1;
            }
        });

        ParseResult parseResult = rootCommand.Parse(args);
        return parseResult.Invoke();
    }
}
class Help
{
    
}