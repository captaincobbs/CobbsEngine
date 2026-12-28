namespace Engine.MonoGame.Input.State
{
    public class ActionState
    {
        public InputValue Current;
        public InputValue Previous;

        public ActionPhase Phase;
        public DeviceIdentity SourceDevice;
        public BindingState[] Bindings;
    }
}
