using System;
using Xunit;
using ProjectEclipse.ClientFramework.Save;
using System.Text;
using System.IO;

namespace ProjectEclipse.ClientFramework.Tests
{
    public class SaveTests
    {
        [Fact]
        public void LocalFileSaveRoundtrip()
        {
            var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            var svc = new LocalFileSaveService(tempDir);
            var key = "test-save";
            if (svc.HasSave(key)) svc.Delete(key);

            var data = Encoding.UTF8.GetBytes("hello");
            svc.Save(key, data);
            Assert.True(svc.HasSave(key));

            var loaded = svc.Load(key);
            Assert.NotNull(loaded);
            Assert.Equal("hello", Encoding.UTF8.GetString(loaded!));

            svc.Delete(key);
            Assert.False(svc.HasSave(key));
        }
    }
}
