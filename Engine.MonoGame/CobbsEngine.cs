using System;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

using Engine.Core;
using Engine.MonoGame.Types;

using Semver;

namespace Engine.MonoGame
{
    public static class CobbsEngine
    {
        public static async Task StartAsync(string[] args, Assembly gameAssembly, Func<EngineHost, EngineGame> createGame)
        {
            AppDomain.CurrentDomain.ProcessExit += Engine_ProcessExit;
            AppDomain.CurrentDomain.UnhandledException += Engine_UnhandledException;

            CancellationTokenSource tokenSource = new();
            ProgramExitReason exitReason = ProgramExitReason.Unknown;

            string gameName = gameAssembly
                .GetCustomAttributes<AssemblyMetadataAttribute>()
                .FirstOrDefault(attribute => attribute.Key == "GameName")?.Value;
            SemVersion version = SemVersion.Parse(
                gameAssembly.GetCustomAttributes<AssemblyMetadataAttribute>()
                .FirstOrDefault(attribute => attribute.Key == "SemVersion")?.Value, SemVersionStyles.Strict);
            try
            {
                Diagnostics.Message($"Initializing game host...");
                using (EngineHost host = Core.Engine.CreateHost(args, Platform.GetPlatformInfo()))
                {
                    await host.InitializeAsync(gameName, version, tokenSource.Token);
                    using (EngineGame game = createGame(host))
                    {
                        game.Run();
                        exitReason = ProgramExitReason.ClosedNormally;
                    }
                }
            }
            catch (Exception ex)
            {
                Diagnostics.Exception(ex, "Uncaught exception");
                exitReason = ProgramExitReason.UnhandledException;
                throw;
            }
            finally
            {
                tokenSource.Dispose();
                Diagnostics.Message($"Program exited with reason: {Enum.GetName(exitReason)}");
                Diagnostics.Shutdown();
            }
        }

        static void Engine_ProcessExit(object sender, EventArgs e)
        {
            AppDomain.CurrentDomain.ProcessExit -= Engine_ProcessExit;
            AppDomain.CurrentDomain.UnhandledException -= Engine_UnhandledException;
        }

        static void Engine_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Diagnostics.Exception(
                e.ExceptionObject as Exception ?? new Exception("Failed to capture the unhandled exception."), "Unhandled Exception");
        }
    }
}
