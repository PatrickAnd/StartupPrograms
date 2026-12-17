namespace Startup_Programs.Helpers;

/// <summary>XAML resource keys for the active/inactive window border brushes.
/// Referenced from the matching x:Key via x:Static in the window XAML, so the two stay in sync.</summary>
internal static class BorderBrushKeys
{
    public const string Active = "ActiveBorderBrush";
    public const string Inactive = "InactiveBorderBrush";
}
