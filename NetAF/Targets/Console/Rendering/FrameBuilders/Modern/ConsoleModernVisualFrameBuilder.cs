using NetAF.Assets;
using NetAF.Extensions;
using NetAF.Rendering;
using NetAF.Rendering.FrameBuilders;
using NetAF.Targets.Console.Rendering.FrameBuilders.Legacy;
using System;

namespace NetAF.Targets.Console.Rendering.FrameBuilders.Modern
{
    /// <summary>
    /// Provides a builder of visual frames.
    /// </summary>
    /// <param name="gridStringBuilder">A builder to use for the string layout.</param>
    /// <param name="properties">The render properties.</param>
    /// <param name="resizeMode">The mode to use when the design size and the render size differ and the content needs to be resized.</param>
    public sealed class ConsoleModernVisualFrameBuilder(GridStringBuilder gridStringBuilder, ConsoleRenderProperties properties, VisualResizeMode resizeMode = VisualResizeMode.ScaleDown) : ConsoleLegacyFrameBuilder, IVisualFrameBuilder
    {
        #region Properties

        /// <summary>
        /// Get or set the mode to use when the design size and the render size differ and the content needs to be resized.
        /// </summary>
        public VisualResizeMode ResizeMode { get; set; } = resizeMode;

        #endregion

        #region Implementation of IVisualFrameBuilder

        /// <inheritdoc/>
        public IFrame Build(Visual visual, Size size)
        {
            gridStringBuilder.Resize(size);

            var fullDisplay = string.IsNullOrEmpty(visual.Name) && string.IsNullOrEmpty(visual.Description);
            var xMargin = fullDisplay ? 0 : 2;
            var availableWidth = size.Width - (xMargin * 2);
            var constrainedWidth = GetConstrainedWidth(availableWidth, properties.MaximumNarrativeLineWidth);

            var lastY = fullDisplay ? 0 : 2;

            if (!string.IsNullOrEmpty(visual.Name))
            {
                gridStringBuilder.DrawWrapped(visual.Name, xMargin, lastY, constrainedWidth, properties.TitleColor, out _, out lastY);

                lastY += 3;
            }

            if (!string.IsNullOrEmpty(visual.Description))
                gridStringBuilder.DrawWrapped(visual.Description.EnsureFinishedSentence(), xMargin, lastY + 3, constrainedWidth, properties.MainTextColor, out _, out lastY);

            GridVisualBuilder finalBuilder = new(properties.BackgroundColor, properties.TitleColor);
            finalBuilder.Resize(size);

            var availableHeight = fullDisplay ? size.Height : size.Height - lastY - 2;

            // check if resize of the visual is needed
            visual = visual.ResizeIfNeeded(new Size(availableWidth, availableHeight), ResizeMode);

            var xOffset = Math.Max(xMargin, size.Width / 2 - visual.Width / 2);
            var yOffset = Math.Max(lastY, size.Height / 2 - visual.Height / 2);

            finalBuilder.Overlay(0, 0, gridStringBuilder);
            finalBuilder.Overlay(xOffset, yOffset, visual.VisualBuilder);

            return new GridVisualFrame(finalBuilder) { ShowCursor = false };
        }

        #endregion
    }
}
