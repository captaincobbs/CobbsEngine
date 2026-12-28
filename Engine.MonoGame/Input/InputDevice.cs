using System;
using System.Collections.Generic;
using System.Text;

namespace Engine.MonoGame.Input
{
    public class InputDevice
    {
        public InputDeviceKind Kind;
        public DeviceIdentity Identity;
        public bool Connected;
        public DeviceCapabilities Capabilities;
    }
}
