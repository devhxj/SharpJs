using System.Windows.Input;
using SharpJs.Web;

[Chunk("command-dispatch.js")]
public static class CommandDispatch
{
    private sealed class Implicit : ICommand
    {
        public event EventHandler? CanExecuteChanged;
        public bool CanExecute(object? parameter) => parameter is string;
        public void Execute(object? parameter) => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }

    private sealed class Explicit : ICommand
    {
        private EventHandler? listeners;
        event EventHandler? ICommand.CanExecuteChanged
        {
            add => listeners += value;
            remove => listeners -= value;
        }

        bool ICommand.CanExecute(object? parameter) => parameter is null;
        void ICommand.Execute(object? parameter) => listeners?.Invoke(this, EventArgs.Empty);
        public bool CanExecute(object? parameter) => throw new FormatException();
    }

    private static int Invoke(ICommand? command, object? argument)
    {
        int count = 0;
        EventHandler listener = (sender, _) => count += ReferenceEquals(sender, command) ? 1 : 100;
        if (command == null) return -1;
        command.CanExecuteChanged += listener;
        if (command.CanExecute(argument)) command.Execute(argument);
        command.CanExecuteChanged -= listener;
        command.Execute(argument);
        return count;
    }

    public static int Test(int mode) =>
        Invoke(mode == 4 ? null : mode < 2 ? new Implicit() : new Explicit(), (mode & 1) == 0 ? "text" : null);
}
