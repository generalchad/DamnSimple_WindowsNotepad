using System;
using System.IO;
using System.Text;
using Xunit;

namespace DamnSimple_WindowsNotepad.Tests
{
    public class DocumentFileSaverTests
    {
        [Fact]
        public void WriteTextWritesExactUtf8TextAndReportsSaved()
        {
            using var temp = new TempTestDirectory();
            string target = temp.GetPath("saved.txt");
            string content = "first line\r\ncafé 第二行 ✓\nlast line";

            SaveResult result = DocumentFileSaver.WriteText(target, content);

            Assert.Equal(SaveOutcome.Saved, result.Outcome);
            Assert.Equal(target, result.FilePath);
            Assert.Null(result.ErrorMessage);
            Assert.Equal(content, File.ReadAllText(target, Encoding.UTF8));
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void WriteAndSaveAsFailOnLockedTargetThenSucceedAfterRelease(bool useSaveAs)
        {
            using var temp = new TempTestDirectory();
            string target = temp.GetPath("locked.txt");
            const string originalText = "old disk text";
            const string newText = "new unsaved text";
            File.WriteAllText(target, originalText, Encoding.UTF8);

            SaveResult result;
            using (File.Open(target, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                result = useSaveAs
                    ? DocumentFileSaver.SaveAs(newText, () => target)
                    : DocumentFileSaver.WriteText(target, newText);

                Assert.Equal(SaveOutcome.Failed, result.Outcome);
                Assert.False(string.IsNullOrWhiteSpace(result.ErrorMessage));
                Assert.Null(result.FilePath);
                Assert.Equal(originalText, File.ReadAllText(target, Encoding.UTF8));
            }

            SaveResult retry = useSaveAs
                ? DocumentFileSaver.SaveAs(newText, () => target)
                : DocumentFileSaver.WriteText(target, newText);

            Assert.Equal(SaveOutcome.Saved, retry.Outcome);
            Assert.Equal(target, retry.FilePath);
            Assert.Null(retry.ErrorMessage);
            Assert.Equal(newText, File.ReadAllText(target, Encoding.UTF8));
        }

        [Fact]
        public void SaveAsCancelledCreatesNoFile()
        {
            using var temp = new TempTestDirectory();

            SaveResult result = DocumentFileSaver.SaveAs("never written", () => null);

            Assert.Equal(SaveOutcome.Cancelled, result.Outcome);
            Assert.Null(result.FilePath);
            Assert.Null(result.ErrorMessage);
            Assert.Empty(Directory.GetFiles(temp.RootPath));
        }

        [Fact]
        public void SaveWithoutCurrentPathUsesPathSelectorForCancelAndSuccess()
        {
            using var temp = new TempTestDirectory();
            string target = temp.GetPath("chosen.txt");
            int cancelCalls = 0;
            int successCalls = 0;

            SaveResult cancelled = DocumentFileSaver.Save(null, "cancel text", () =>
            {
                cancelCalls++;
                return null;
            });

            Assert.Equal(SaveOutcome.Cancelled, cancelled.Outcome);
            Assert.Equal(1, cancelCalls);
            Assert.Empty(Directory.GetFiles(temp.RootPath));

            SaveResult saved = DocumentFileSaver.Save(null, "chosen text", () =>
            {
                successCalls++;
                return target;
            });

            Assert.Equal(SaveOutcome.Saved, saved.Outcome);
            Assert.Equal(target, saved.FilePath);
            Assert.Equal(1, successCalls);
            Assert.Equal("chosen text", File.ReadAllText(target, Encoding.UTF8));
        }

        [Fact]
        public void SaveWithExistingPathWritesDirectlyWithoutPathSelector()
        {
            using var temp = new TempTestDirectory();
            string target = temp.GetPath("existing.txt");
            bool selectorCalled = false;

            SaveResult result = DocumentFileSaver.Save(target, "updated text", () =>
            {
                selectorCalled = true;
                return temp.GetPath("other.txt");
            });

            Assert.Equal(SaveOutcome.Saved, result.Outcome);
            Assert.Equal(target, result.FilePath);
            Assert.False(selectorCalled);
            Assert.Equal("updated text", File.ReadAllText(target, Encoding.UTF8));
            Assert.False(File.Exists(temp.GetPath("other.txt")));
        }

        [Fact]
        public void ShouldProceedWhenDirtyAllowsCleanDocumentWithoutPromptOrSave()
        {
            bool prompted = false;
            bool saved = false;

            bool proceed = DocumentFileSaver.ShouldProceedWhenDirty(
                false,
                () => { prompted = true; return DirtyPromptChoice.Save; },
                () => { saved = true; return SaveOutcome.Saved; });

            Assert.True(proceed);
            Assert.False(prompted);
            Assert.False(saved);
        }

        [Theory]
        [InlineData((int)SaveOutcome.Saved, true)]
        [InlineData((int)SaveOutcome.Cancelled, false)]
        [InlineData((int)SaveOutcome.Failed, false)]
        public void ShouldProceedWhenDirtyDependsOnSaveOutcomeForSaveChoice(int saveOutcomeValue, bool expected)
        {
            int promptCalls = 0;
            int saveCalls = 0;
            SaveOutcome saveOutcome = (SaveOutcome)saveOutcomeValue;

            bool proceed = DocumentFileSaver.ShouldProceedWhenDirty(
                true,
                () => { promptCalls++; return DirtyPromptChoice.Save; },
                () => { saveCalls++; return saveOutcome; });

            Assert.Equal(expected, proceed);
            Assert.Equal(1, promptCalls);
            Assert.Equal(1, saveCalls);
        }

        [Fact]
        public void ShouldProceedWhenDirtyAllowsDiscardWithoutSaving()
        {
            int promptCalls = 0;
            bool saved = false;

            bool proceed = DocumentFileSaver.ShouldProceedWhenDirty(
                true,
                () => { promptCalls++; return DirtyPromptChoice.Discard; },
                () => { saved = true; return SaveOutcome.Failed; });

            Assert.True(proceed);
            Assert.Equal(1, promptCalls);
            Assert.False(saved);
        }

        [Fact]
        public void ShouldProceedWhenDirtyStopsOnCancelWithoutSaving()
        {
            int promptCalls = 0;
            bool saved = false;

            bool proceed = DocumentFileSaver.ShouldProceedWhenDirty(
                true,
                () => { promptCalls++; return DirtyPromptChoice.Cancel; },
                () => { saved = true; return SaveOutcome.Saved; });

            Assert.False(proceed);
            Assert.Equal(1, promptCalls);
            Assert.False(saved);
        }
    }
}
