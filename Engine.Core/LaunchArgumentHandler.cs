using Engine.Core.Settings;

namespace Engine.Core
{
    public abstract class LaunchArgumentHandler
    {
        // Something that wants to consumes LaunchArguments is expected to make a handler, with LaunchArgumentHandlerResults returning a Settings file
        public abstract LaunchArgumentHandlerResults Handle(UnclaimedLaunchArguments arguments);

        protected static bool ArgumentIs(LaunchCommand command, string argument, int index = 0)
        {
            if (command is null)
            {
                return false;
            }

            return command.Arguments.Length >= index + 1 && command.Arguments[0] == argument;
        }

        protected static bool ArgumentsContain(string argument, LaunchCommand command) => command?.Arguments.Contains(argument) ?? false;

        protected static bool ArgumentsContain(IEnumerable<string> arguments, LaunchCommand command)
        {
            if (command is null)
            {
                return false;
            }

            foreach (string argument in arguments)
            {
                if (!command.Arguments.Contains(argument))
                {
                    return false;
                }
            }

            return true;
        }
    }

    public record LaunchArgumentHandlerResults(Settings.Settings? Overrides = null, UnclaimedLaunchArguments? Remaining = null);
    public record LaunchCommand(string Command, string[] Arguments);
    public record UnclaimedLaunchArguments(List<LaunchCommand> Commands, List<string> Fragments)
    {
        // Links commands to their arguments
        internal static UnclaimedLaunchArguments Parse(string[] args)
        {
            List<LaunchCommand> commands = [];
            List<string> unclaimed = [];

            string? currentCommand = null;
            List<string> currentArguments = [];

            foreach (string arg in args)
            {
                if (arg.StartsWith('-') || arg.StartsWith('+'))
                {
                    if (currentCommand != null)
                    {
                        commands.Add(new(currentCommand, [.. currentArguments]));
                        currentArguments.Clear();
                    }

                    currentCommand = arg;
                }
                else if (currentCommand != null)
                {
                    currentArguments.Add(arg);
                }
                else
                {
                    unclaimed.Add(arg);
                }
            }

            if (currentCommand != null)
            {
                commands.Add(new(currentCommand, [.. currentArguments]));
            }

            return new([.. commands], [.. unclaimed]);
        }
    }

    public sealed class EngineLaunchArgumentHandler : LaunchArgumentHandler
    {
        // Example of an implementation that claims and consumes launch arguments with first priority (the output from this directly overrides the raw settings file)
        public override LaunchArgumentHandlerResults Handle(UnclaimedLaunchArguments arguments)
        {
            DynamicSettings settings = new();
            settings.Define("Server", false);
            settings.Define("Portable", false);

            List<LaunchCommand> remaining = [];
            foreach (LaunchCommand command in arguments.Commands)
            {
                switch (command.Command)
                {
                    case "--server":
                    {
                        settings["Server"] = true;
                        break;
                    }
                    case "--portable":
                    {
                        settings["Portable"] = true;
                        break;
                    }
                    default:
                    {
                        remaining.Add(command);
                        break;
                    }
                }
            }

            return new(settings, arguments with { Commands = remaining });
        }
    }
}
