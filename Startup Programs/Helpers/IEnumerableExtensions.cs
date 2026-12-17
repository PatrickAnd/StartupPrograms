using System;
using System.Collections.Generic;

namespace Startup_Programs.Helpers;

internal static class EnumerableExtensions
{
    extension<T>(IEnumerable<T> enumeration)
    {
        public void ForEach(Action<T> action)
        {
            foreach (var item in enumeration)
                action(item);
        }
    }
}
