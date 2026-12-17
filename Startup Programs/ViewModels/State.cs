using System;
using System.Text.Json.Serialization;

namespace Startup_Programs.ViewModels;

internal class State
{
    public DateTime LastStarted
    {
        get;
        set
        {
            if (field == value) return;
            field = value;
            IsFirstStartToday = LastStarted.Date != DateTime.Today;
        }
    } = DateTime.Today;

    [JsonIgnore]
    public bool IsFirstStartToday { get; private set; } = true;

    public void MarkStartedToday()
    {
        var first = IsFirstStartToday;
        LastStarted = DateTime.Today;
        IsFirstStartToday = first;
    }

}
