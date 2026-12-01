using NetAF.Logic;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NetAF.Assets.Characters;
using NetAF.Assets.Locations;
using NetAF.Utilities;
using NetAF.Logic.Modes;
using NetAF.Targets.Console.Rendering;
using NetAF.Assets;
using NetAF.Rendering;
using System.Threading;

namespace NetAF.Tests.Logic.Modes
{
    [TestClass]
    public class AnimationMode_Tests
    {
        [TestMethod]
        public void GivenNew_WhenRender_ThenNoExceptionThrown()
        {
            Assertions.NoExceptionThrown(() =>
            {
                RegionMaker regionMaker = new(string.Empty, string.Empty);
                Room room = new(string.Empty, string.Empty);
                regionMaker[0, 0, 0] = room;
                OverworldMaker overworldMaker = new(string.Empty, string.Empty, regionMaker);
                var game = Game.Create(new(string.Empty, string.Empty, string.Empty), string.Empty, AssetGenerator.Retained(overworldMaker.Make(), new PlayableCharacter(string.Empty, string.Empty)), GameEndConditions.NoEnd, TestGameConfiguration.Default).Invoke();
                var builder = new GridVisualBuilder(AnsiColor.Black, AnsiColor.Yellow);
                builder.Resize(new Size(80, 50));
                var animation = new Animation("Test", "Test", [builder], AnimationOptions.Single);

                var mode = new AnimationMode(animation);

                mode.Render(game);
            });
        }

        [TestMethod]
        public void GivenNewWithCallback_WhenRender_ThenCallbackInvoked()
        {
            RegionMaker regionMaker = new(string.Empty, string.Empty);
            Room room = new(string.Empty, string.Empty);
            regionMaker[0, 0, 0] = room;
            OverworldMaker overworldMaker = new(string.Empty, string.Empty, regionMaker);
            var game = Game.Create(new(string.Empty, string.Empty, string.Empty), string.Empty, AssetGenerator.Retained(overworldMaker.Make(), new PlayableCharacter(string.Empty, string.Empty)), GameEndConditions.NoEnd, TestGameConfiguration.Default).Invoke();
            var builder = new GridVisualBuilder(AnsiColor.Black, AnsiColor.Yellow);
            builder.Resize(new Size(80, 50));
            var animation = new Animation("Test", "Test", [builder], new AnimationOptions(1, 1000));
            var invoked = false;
            void callback(Game game) => invoked = true;
            var mode = new AnimationMode(animation, callback);

            mode.Render(game);

            Thread.Sleep(50);

            Assert.IsTrue(invoked);
        }
    }
}
