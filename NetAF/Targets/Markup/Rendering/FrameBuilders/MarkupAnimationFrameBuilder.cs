using NetAF.Assets;
using NetAF.Rendering;
using NetAF.Rendering.FrameBuilders;
using System;
using System.Collections.Generic;

namespace NetAF.Targets.Markup.Rendering.FrameBuilders
{
    /// <summary>
    /// Provides a builder of animation frames.
    /// </summary>
    /// <param name="builder">A builder to use for the text layout.</param>
    /// <param name="resizeMode">The mode to use when the design size and the render size differ and the content needs to be resized.</param>
    public sealed class MarkupAnimationFrameBuilder(MarkupBuilder builder, VisualResizeMode resizeMode = VisualResizeMode.ScaleDown) : IAnimationFrameBuilder
    {
        #region Properties

        /// <summary>
        /// Get or set the mode to use when the design size and the render size differ and the content needs to be resized.
        /// </summary>
        public VisualResizeMode ResizeMode { get; set; } = resizeMode;

        #endregion

        #region Implementation of IAnimationFrameBuilder

        /// <inheritdoc/>
        public IUpdatableFrame Build(Animation animation, Size size)
        {
            List<string> frames = [];

            int renderNonAnimationContent()
            {
                builder.Clear();

                var usedLines = 0;

                if (!string.IsNullOrEmpty(animation.Name))
                {
                    builder.Heading(animation.Name, HeadingLevel.H1);
                    builder.Newline();

                    usedLines += 2;
                }

                if (!string.IsNullOrEmpty(animation.Description))
                {
                    builder.WriteLine(animation.Description);
                    builder.Newline();

                    usedLines += 2;
                }

                return usedLines;
            }

            if (animation.VisualBuilders?.Length > 0)
            {
                // render to determine the used lines
                var usedLines = renderNonAnimationContent();

                // determine the render size
                var renderSize = new Size(size.Width, size.Height - usedLines);

                // clear, restart
                builder.Clear();

                // check if resize of the animation is needed
                animation = animation.ResizeIfNeeded(renderSize, ResizeMode);

                foreach (var visualBuilder in animation.VisualBuilders)
                {
                    renderNonAnimationContent();
                    builder.Raw(MarkupAdapter.ConvertGridVisualBuilderToMarkupString(visualBuilder));
                    frames.Add(builder.ToString());
                }
            }
            else
            {
                renderNonAnimationContent();
                frames.Add(builder.ToString());
            }

            return new FixedRateUpdatableFrame([.. frames], size, (int)TimeSpan.FromSeconds(1d / animation.Options.FramesPerSecond).TotalMilliseconds, animation.Options.Cycles);
        }

        #endregion
    }
}
