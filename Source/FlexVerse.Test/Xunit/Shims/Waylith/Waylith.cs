// parents: @.frostline/graph/m-test-runtime-shims.xml
namespace Waylith.Logging
{
    /// <summary>
    /// Runtime-only shim of the Waylith file-log switch the FlexVerse logging
    /// seam flips (engine stack traces off). The real FileLog lives in the
    /// game's Waylith runtime; the offline suite only needs the property to
    /// exist so FlexVerse.dll binds and executes under .NET 10.
    /// </summary>
    public static class FileLog
    {
        public static bool CaptureStackTraces { get; set; } = true;
    }
}
