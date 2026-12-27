using Engine.Core.Services;
using Engine.Core.Services.Attributes;

namespace Engine.Core
{
    [RegisterService(typeof(ITestService))]
    public sealed class TestService : Service<ITestService>, ITestService
    {
    }

    public interface ITestService : IService
    {
    }
}
