using System.Reflection;
using System.Threading.Tasks;

using Engine.Game;
using Engine.MonoGame;


[assembly: AssemblyMetadata("GameName", "Game Name")]
static class Program
{
    public static async Task Main(string[] args)
    {
        await CobbsEngine.StartAsync(args, typeof(Program).Assembly, host => new MainGame(host));
    }
}