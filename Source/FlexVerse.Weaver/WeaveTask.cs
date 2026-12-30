// parents: @.frostline/graph/m-property-weaver.xml

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Build.Framework;

namespace FlexVerse.Weaver
{
    /// <summary>MSBuild task that runs the property weaver in-process.</summary>
    public sealed class WeaveTask : ITask
    {
        /// <summary>Gets or sets the MSBuild engine.</summary>
        public IBuildEngine BuildEngine { get; set; } = null!;

        /// <summary>Gets or sets the host object.</summary>
        public ITaskHost HostObject { get; set; } = null!;

        /// <summary>Gets or sets the assembly to weave.</summary>
        [Required]
        public string AssemblyPath { get; set; } = string.Empty;

        /// <summary>Gets or sets the compile reference paths for resolution.</summary>
        public ITaskItem[] References { get; set; } = Array.Empty<ITaskItem>();

        /// <summary>Runs the in-process weaver.</summary>
        public bool Execute()
        {
            var references = (References ?? Array.Empty<ITaskItem>())
                .Select(item => item.GetMetadata("FullPath"))
                .Where(path => !string.IsNullOrWhiteSpace(path))
                .ToList();

            var warnings = 0;
            var errors = 0;
            var succeeded = AssemblyWeaver.Weave(
                AssemblyPath,
                references,
                message => LogMessage(message),
                message =>
                {
                    warnings++;
                    LogWarning(message);
                },
                message =>
                {
                    errors++;
                    LogError(message);
                }
            );

            return succeeded && errors == 0;
        }

        private void LogMessage(string message)
        {
            BuildEngine?.LogMessageEvent(
                new BuildMessageEventArgs(
                    message,
                    "FlexVerse.Weaver",
                    "FlexVerse.Weaver",
                    MessageImportance.Low
                )
            );
        }

        private void LogWarning(string message)
        {
            BuildEngine?.LogWarningEvent(
                new BuildWarningEventArgs(
                    null!,
                    null!,
                    AssemblyPath,
                    0,
                    0,
                    0,
                    0,
                    message,
                    null!,
                    "FlexVerse.Weaver"
                )
            );
        }

        private void LogError(string message)
        {
            BuildEngine?.LogErrorEvent(
                new BuildErrorEventArgs(
                    null!,
                    null!,
                    AssemblyPath,
                    0,
                    0,
                    0,
                    0,
                    message,
                    null!,
                    "FlexVerse.Weaver"
                )
            );
        }
    }
}
