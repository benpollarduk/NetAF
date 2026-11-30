using NetAF.Assets;
using NetAF.Rendering;
using System;
using System.Text.RegularExpressions;

namespace NetAF.Targets.Console.Rendering
{
    /// <summary>
    /// Represents a presenter for the System.Console.
    /// </summary>
    public sealed class ConsoleWriterPresenter : IFramePresenter
    {
        #region Constants

        /// <summary>
        /// Get the value for the NO_COLOR environment variable.
        /// </summary>
        internal const string NO_COLOR = "NO_COLOR";

        #endregion

        #region StaticMethods

        /// <summary>
        /// Determine if color is suppressed. If the NO_COLOR environment variable is present and set to anything other than '0' or 'false' this will return true.
        /// </summary>
        /// <returns>True if the NO_COLOR environment variable is present and set to anything other than an empty string, else false.</returns>
        public static bool IsColorSuppressed()
        {
            var value = Environment.GetEnvironmentVariable(NO_COLOR)?.ToLower() ?? string.Empty;

            return value switch
            {   
                "" => false,
                _ => true,
            };
        }

        /// <summary>
        /// Removes ANSI foreground and background RGB color escape sequences from the specified string.
        /// </summary>
        /// <param name="value">The input text to process.</param>
        /// <returns>A string with matching ANSI color escape sequences removed.</returns>
        public static string RemoveColorEscapeSequences(string value)
        {
            var foregroundPattern = $"{Regex.Escape(Ansi.ANSI_SET_FOREGROUND)}\\d{{1,3}};\\d{{1,3}};\\d{{1,3}}m";
            var backgroundPattern = $"{Regex.Escape(Ansi.ANSI_SET_BACKGROUND)}\\d{{1,3}};\\d{{1,3}};\\d{{1,3}}m";

            return Regex.Replace(
                value,
                $"{foregroundPattern}|{backgroundPattern}",
                string.Empty,
                RegexOptions.None,
                TimeSpan.FromMilliseconds(100));
        }

        #endregion

        #region Overrides of Object

        /// <inheritdoc/>
        public override string ToString()
        {
            return System.Console.Out.ToString();
        }

        #endregion

        #region Implementation of IFramePresenter

        /// <inheritdoc/>
        public void Present(string frame)
        {
            if (IsColorSuppressed())
                frame = RemoveColorEscapeSequences(frame);

            System.Console.Out.Write(frame);
        }

        /// <inheritdoc/>
        public Size GetPresentableSize()
        {
            return new Size(System.Console.WindowWidth, System.Console.WindowHeight);
        }

        #endregion
    }
}
