using Microsoft.VisualStudio.TestTools.UnitTesting;
using NetAF.Targets.Console.Rendering;
using System;

namespace NetAF.Tests.Targets.Console.Rendering
{
    [TestClass]
    public class ConsoleWriterPresenter_Tests
    {
        [TestMethod]
        public void GivenNoColorEnvironmentVariableSetToEmptyString_WhenIsColorSuppressed_ThenReturnFalse()
        {
            Environment.SetEnvironmentVariable(ConsoleWriterPresenter.NO_COLOR, "");

            var result = ConsoleWriterPresenter.IsColorSuppressed();

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void GivenNoColorEnvironmentVariableSetTo0_WhenIsColorSuppressed_ThenReturnTrue()
        {
            Environment.SetEnvironmentVariable(ConsoleWriterPresenter.NO_COLOR, "0");

            var result = ConsoleWriterPresenter.IsColorSuppressed();

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void GivenNoColorEnvironmentVariableSetToFalse_WhenIsColorSuppressed_ThenReturnTrue()
        {
            Environment.SetEnvironmentVariable(ConsoleWriterPresenter.NO_COLOR, "False");

            var result = ConsoleWriterPresenter.IsColorSuppressed();

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void GivenNoColorEnvironmentVariableSetTo1_WhenIsColorSuppressed_ThenReturnTrue()
        {
            Environment.SetEnvironmentVariable(ConsoleWriterPresenter.NO_COLOR, "1");

            var result = ConsoleWriterPresenter.IsColorSuppressed();

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void GivenNoColorEnvironmentVariableSetToTrue_WhenIsColorSuppressed_ThenReturnTrue()
        {
            Environment.SetEnvironmentVariable(ConsoleWriterPresenter.NO_COLOR, "True");

            var result = ConsoleWriterPresenter.IsColorSuppressed();

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void GivenForegroundAndBackgroundAnsiColorEscapeSequences_WhenRemoveColorEscapeSequences_ThenRemoveSequences()
        {
            var value = $"{Ansi.GetAnsiForegroundEscapeSequence(1, 2, 3)}a{Ansi.GetAnsiBackgroundEscapeSequence(4, 5, 6)}b";

            var result = ConsoleWriterPresenter.RemoveColorEscapeSequences(value);

            Assert.AreEqual("ab", result);
        }

        [TestMethod]
        public void GivenNoAnsiColorEscapeSequences_WhenRemoveColorEscapeSequences_ThenReturnInputUnchanged()
        {
            var value = "plain-text";

            var result = ConsoleWriterPresenter.RemoveColorEscapeSequences(value);

            Assert.AreEqual(value, result);
        }
    }
}
