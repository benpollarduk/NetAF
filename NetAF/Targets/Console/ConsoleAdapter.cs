using NetAF.Assets;
using NetAF.Logic;
using NetAF.Rendering;
using NetAF.Targets.Console.Rendering;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace NetAF.Targets.Console
{
    /// <summary>
    /// Provides an adapter for the System.Console.
    /// </summary>
    public sealed class ConsoleAdapter : IIOAdapter
    {
        #region Fields

        private readonly ConsoleWriterPresenter presenter = new();

        #endregion

        #region Methods

        private void HandleFrameRender(IFrame frame)
        {
            var content = frame.ToPresentableString();

            presenter.Present(content);

            if (frame is IConsoleFrame consoleFrame)
            {
                System.Console.CursorVisible = consoleFrame.ShowCursor;
                System.Console.SetCursorPosition(consoleFrame.CursorLeft, consoleFrame.CursorTop);

                if (consoleFrame.ShowCursor && !ConsoleWriterPresenter.IsColorSuppressed())
                    System.Console.Write(Ansi.GetAnsiForegroundEscapeSequence(consoleFrame.InputColor));
            }
        }           

        #endregion

        #region Implementation of IIOAdapter

        /// <inheritdoc/>
        public Size CurrentOutputSize => presenter.GetPresentableSize();

        /// <inheritdoc/>
        public void Setup(Game game)
        {
            System.Console.Title = game.Info.Name;

            if (game.Configuration.DisplaySize == Size.Dynamic)
                return;

            try
            {
                Size actualDisplaySize = new(game.Configuration.DisplaySize.Width + 1, game.Configuration.DisplaySize.Height);

                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    System.Console.SetWindowSize(actualDisplaySize.Width, actualDisplaySize.Height);
                    System.Console.SetBufferSize(actualDisplaySize.Width, actualDisplaySize.Height);
                }
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.Message);
            }
        }

        /// <inheritdoc/>
        public void RenderFrame(IFrame frame)
        {
            System.Console.Clear();

            UpdatableFrameManager.ManageFrameTransition(frame, HandleFrameRender);
            HandleFrameRender(frame);
        }

        #endregion
    }
}
