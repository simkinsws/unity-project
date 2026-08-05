using System;
using System.Text;
using Xunit;
using ProjectEclipse.ClientFramework.Console;
using ProjectEclipse.ClientFramework.Save;
using ProjectEclipse.ClientFramework.Console.Commands;

namespace ProjectEclipse.ClientFramework.Tests
{
    public class CommandParserTests
    {
        [Fact]
        public void Parse_SimpleAndQuotedArgs()
        {
            var (cmd, args) = CommandParser.Parse("config set greeting \"hello world\"");
            Assert.Equal("config", cmd);
            Assert.Equal(2, args.Length);
            Assert.Equal("set", args[0]);
            Assert.Equal("hello world", args[1]);
        }

        [Fact]
        public void Parse_Empty_ReturnsEmpty()
        {
            var (cmd, args) = CommandParser.Parse("   ");
            Assert.Equal(string.Empty, cmd);
            Assert.Empty(args);
        }
    }

    public class ConsoleHistoryTests
    {
        [Fact]
        public void History_PersistAndLoad()
        {
            var temp = System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid().ToString());
            System.IO.Directory.CreateDirectory(temp);
            var save = new LocalFileSaveService(temp);
            var svc = new ConsoleHistoryService(save, capacity: 5);

            svc.Add("one");
            svc.Add("two");
            svc.Add("three");

            var list = svc.GetHistory();
            Assert.Contains("one", list);
            Assert.Contains("two", list);
            Assert.Contains("three", list);

            // recreate service to force load
            var svc2 = new ConsoleHistoryService(save, capacity: 5);
            var list2 = svc2.GetHistory();
            Assert.Contains("one", list2);
            Assert.Contains("two", list2);
            Assert.Contains("three", list2);

            // cleanup
            save.Delete(Save.SaveKeys.ConsoleHistory);
            System.IO.Directory.Delete(temp, true);
        }
    }
}
