using DotNetEnv;
using Serilog;

public class Program
{
    #region Env
    private static string? FindEnvFile(string startPath)
    {
        try
        {
            var directory = new DirectoryInfo(startPath);
            string? lastCheckedPath = null;

            while (directory != null)
            {
                var envFile = Path.Combine(directory.FullName, ".env");
                lastCheckedPath = directory.FullName;

                // Check for .env file
                if (File.Exists(envFile))
                {
                    return envFile;
                }

                // Move to parent directory
                directory = directory.Parent;

                // Stop if we've reached the root
                if (directory == null)
                {
                    break;
                }

                // Stop if we haven't moved (shouldn't happen, but safety check)
                if (lastCheckedPath == directory.FullName)
                {
                    break;
                }

                // Stop if we've reached the filesystem root
                if (directory.Parent == null)
                {
                    break;
                }
            }

            return null;
        }
        catch (Exception e)
        {
            Log.Logger.Warning(e, "Failed to recusively look for a .env file.");
            return null;
        }
    }

    private static void TryLoadEnvFile()
    {
        var currentDirectory = Directory.GetCurrentDirectory();
        var envPath = FindEnvFile(currentDirectory);

        if (envPath != null)
        {
            Env.Load(envPath);
            Log.Information("Loaded configuration from: {EnvPath}", envPath);
        }
        else
        {
            Log.Warning(".env file not found. Using system environment variables");
        }
    }
    #endregion

    public static async Task<int> Main(string[] args)
    {
        // Configure Serilog
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
            .CreateLogger();

        try
        {
            // Support CTRL-C
            using var cancellationTokenSource = new CancellationTokenSource();
            Console.CancelKeyPress += (sender, arguments) =>
            {
                arguments.Cancel = true;

                // ReSharper disable once AccessToDisposedClosure | endless loop follows.
                cancellationTokenSource.Cancel();
            };

            TryLoadEnvFile();

            for (int i = 1; i <= 5; i++)
            {
                Log.Information("Processing message {MessageNumber} of 5", i);
                await Task.Delay(1000, cancellationTokenSource.Token);
            }

            Log.Information("All messages processed successfully");

            return 0;
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Application terminated unexpectedly");
            return 1;
        }
        finally
        {
            await Log.CloseAndFlushAsync();
        }
    }
}
