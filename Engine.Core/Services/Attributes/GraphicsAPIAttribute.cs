using Engine.Core.Platform;

namespace Engine.Core.Services.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public class GraphicsAPIAttribute : Attribute
    {
        public GraphicsAPI GraphicsAPI { get; }

        public GraphicsAPIAttribute(GraphicsAPI graphicsAPI)
        {
            GraphicsAPI = graphicsAPI;
        }
    }
}
