using System;
using System.IO;

namespace DamnSimple_WindowsNotepad.Tests
{
    public sealed class TempTestDirectory : IDisposable
    {
        public string RootPath { get; }

        public TempTestDirectory()
        {
            RootPath = Path.Combine(Path.GetTempPath(), "dsn-tests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(RootPath);
        }

        public string GetPath(string relativeName)
        {
            return Path.Combine(RootPath, relativeName);
        }

        public void Dispose()
        {
            try
            {
                if (Directory.Exists(RootPath))
                {
                    Directory.Delete(RootPath, recursive: true);
                }
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}
