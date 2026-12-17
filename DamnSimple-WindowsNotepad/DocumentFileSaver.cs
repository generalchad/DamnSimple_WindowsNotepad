#nullable enable
using System;
using System.IO;
using System.Text;

namespace DamnSimple_WindowsNotepad
{
    internal enum SaveOutcome
    {
        Saved,
        Cancelled,
        Failed
    }

    internal enum DirtyPromptChoice
    {
        Save,
        Discard,
        Cancel
    }

    internal readonly record struct SaveResult(SaveOutcome Outcome, string? FilePath, string? ErrorMessage);

    internal static class DocumentFileSaver
    {
        public static SaveResult WriteText(string path, string content)
        {
            try
            {
                File.WriteAllText(path, content, Encoding.UTF8);
                return new SaveResult(SaveOutcome.Saved, path, null);
            }
            catch (Exception ex)
            {
                return new SaveResult(SaveOutcome.Failed, null, ex.Message);
            }
        }

        public static SaveResult SaveAs(string content, Func<string?> selectSavePath)
        {
            string? candidatePath = selectSavePath();
            if (string.IsNullOrEmpty(candidatePath))
            {
                return new SaveResult(SaveOutcome.Cancelled, null, null);
            }

            return WriteText(candidatePath, content);
        }

        public static SaveResult Save(string? currentPath, string content, Func<string?> selectSavePath)
        {
            if (currentPath == null)
            {
                return SaveAs(content, selectSavePath);
            }

            return WriteText(currentPath, content);
        }

        public static bool ShouldProceedWhenDirty(bool isDirty, Func<DirtyPromptChoice> promptUser, Func<SaveOutcome> saveDocument)
        {
            if (!isDirty)
            {
                return true;
            }

            switch (promptUser())
            {
                case DirtyPromptChoice.Save:
                    return saveDocument() == SaveOutcome.Saved;
                case DirtyPromptChoice.Discard:
                    return true;
                case DirtyPromptChoice.Cancel:
                    return false;
                default:
                    return false;
            }
        }
    }
}
