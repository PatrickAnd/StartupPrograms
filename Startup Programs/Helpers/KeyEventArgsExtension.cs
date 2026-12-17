using Avalonia.Input;
using System;

namespace Startup_Programs.Helpers;

internal static class KeyEventArgsExtension
{
    private const Key Escape = Key.Escape;

    extension(KeyEventArgs value)
    {
        public bool OnEscapePressed(Action exp)
        {
            var escapePressed = value.Key == Escape;
            if (escapePressed)
                exp.Invoke();

            return escapePressed;
        }
    }
}
