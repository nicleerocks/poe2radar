using System.Runtime.InteropServices;

namespace POE2Radar.Core.Native;

/// <summary>
/// Detects Wine, which is how the Windows PoE2 client (and this overlay) runs on macOS: CrossOver,
/// Sikarugir and similar wrappers are all Wine. Used only where Wine differs from Windows.
/// </summary>
public static class WineHost
{
    /// <summary>Wine version string (e.g. "9.0"), or null on real Windows.</summary>
    public static string? Version { get; } = ReadVersion();

    public static bool IsWine => Version != null;

    private static unsafe string? ReadVersion()
    {
        // Wine's ntdll exports wine_get_version; the Windows one never has.
        if (!NativeLibrary.TryLoad("ntdll.dll", out var ntdll) ||
            !NativeLibrary.TryGetExport(ntdll, "wine_get_version", out var export))
            return null;
        var version = ((delegate* unmanaged[Cdecl]<nint>)export)();
        return Marshal.PtrToStringUTF8(version) ?? "unknown";
    }
}
