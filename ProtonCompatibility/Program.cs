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
    private static string? FilterTier = null;
    private static string? OutputFilePath = null;

    static Task<int> Main(string[] args)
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
        Option<bool?> showExcludedGames = new("--show-excluded")
        {
            Description = "when this flag is present, the output will bypass the check to view games protondb had no data for and either display them immediately or immediately exit the program.",
            Arity = ArgumentArity.ExactlyOne,
        };
        Option<string> outputFile = new("--output")
        {
            Description = "Write the final results to a file at the provided path. Example: --output ./compatibility.txt"
        };
        // Option<bool> hideExcludedGames = new("--hide-excluded")
        // {
        //     Description = "when this flag is present, the output will bypass the check to view games protondb had no data for to exit the program immediately."
        // };
        RootCommand rootCommand = new("steam library proton compatibility tool") {
            ApiKey,
            UserId,
            TierFlag,
            showExcludedGames,
            outputFile
        };

        rootCommand.SetAction((ParseResult parseResult, CancellationToken cancellationToken) =>
        {
            // API Key parsing
            if (parseResult.GetValue(ApiKey) is string apiKey && !string.IsNullOrEmpty(apiKey)) SteamApiKey = apiKey;
            else SteamApiKey = Environment.GetEnvironmentVariable("SteamApiKey");
            // Steam Id parsing
            if (parseResult.GetValue(UserId) is string id && !string.IsNullOrEmpty(id)) SteamId = id;
            else SteamId = Environment.GetEnvironmentVariable("SteamId");

            // Filter Tier parsing
            if (parseResult.GetValue(TierFlag) is string filterTier && !string.IsNullOrEmpty(filterTier)) FilterTier = filterTier;
            else FilterTier = null;

            // Excluded Games visualization parsing
            bool? ExcludedGamesValue = parseResult.GetValue(showExcludedGames);
            if (ExcludedGamesValue == null) ShowExcluded = null;
            else ShowExcluded = ExcludedGamesValue;

            if (parseResult.GetValue(outputFile) is string outputPath && !string.IsNullOrWhiteSpace(outputPath)) OutputFilePath = outputPath;
            else OutputFilePath = null;

            return RunMainMethod(SteamApiKey, SteamId, FilterTier, ShowExcluded, OutputFilePath, cancellationToken);
        });

        return rootCommand.Parse(args).InvokeAsync();
    }
    public static async Task<int> RunMainMethod(string? keyValue, string? idValue, string? filterTierValue, bool? showExcludedValue, string? outputFilePath, CancellationToken cancellationToken)
    {
        try
        {
            await Wrappers.Main(keyValue, idValue, showExcludedValue, filterTierValue, outputFilePath, cancellationToken);
            return 0;
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Operation was canceled.");
            return 1;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
            return 1;
        }
    }
}