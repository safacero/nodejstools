// Copyright (c) Microsoft.  All Rights Reserved.  Licensed under the Apache License, Version 2.0.  See License.txt in the project root for license information.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.NodejsTools.TestAdapter.TestFrameworks;
using Microsoft.VisualStudio.TestPlatform.ObjectModel.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace TestAdapter.Tests
{
    [TestClass]
    public class TestFrameworkTests
    {
        [TestMethod]
        public void FindTests_JestWithoutPackages_ReportsActionableDiagnostics()
        {
            var logger = new RecordingMessageLogger();
            var projectRoot = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            var framework = new TestFramework(Path.Combine("TestFrameworks", "Jest", "Jest.js"));

            var tests = framework.FindTests(
                Array.Empty<string>(),
                "missing-node.exe",
                logger,
                projectRoot).ToArray();

            Assert.AreEqual(0, tests.Length);
            Assert.AreEqual(2, logger.Messages.Count);
            AssertDiagnostic(logger.Messages[0], "jest");
            AssertDiagnostic(logger.Messages[1], "jest-editor-support");
        }

        private static void AssertDiagnostic(Tuple<TestMessageLevel, string> message, string packageName)
        {
            Assert.AreEqual(TestMessageLevel.Warning, message.Item1);
            StringAssert.Contains(message.Item2, $"\"{packageName}\"");
            StringAssert.Contains(message.Item2, "Solution Explorer");
            StringAssert.Contains(message.Item2, $"npm install {packageName} --save-dev");
        }

        private sealed class RecordingMessageLogger : IMessageLogger
        {
            public List<Tuple<TestMessageLevel, string>> Messages { get; } = new List<Tuple<TestMessageLevel, string>>();

            public void SendMessage(TestMessageLevel testMessageLevel, string message)
            {
                this.Messages.Add(Tuple.Create(testMessageLevel, message));
            }
        }
    }
}
