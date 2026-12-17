using Xunit;

namespace DamnSimple_WindowsNotepad.Tests
{
    public class AppSettingsDataTests
    {
        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void TogglingDarkModePreservesWordWrapAndNeighbors(bool neighborsEnabled)
        {
            var settings = CreateSettings(neighborsEnabled);
            bool initialWordWrap = settings.WordWrap;

            settings.DarkMode = true;
            Assert.True(settings.DarkMode);
            Assert.Equal(initialWordWrap, settings.WordWrap);
            AssertNeighbors(settings, neighborsEnabled);

            settings.DarkMode = false;
            Assert.False(settings.DarkMode);
            Assert.Equal(initialWordWrap, settings.WordWrap);
            AssertNeighbors(settings, neighborsEnabled);

            settings.WordWrap = !initialWordWrap;
            Assert.Equal(!initialWordWrap, settings.WordWrap);
            Assert.False(settings.DarkMode);
            AssertNeighbors(settings, neighborsEnabled);

            settings.WordWrap = initialWordWrap;
            Assert.Equal(initialWordWrap, settings.WordWrap);
            Assert.False(settings.DarkMode);
            AssertNeighbors(settings, neighborsEnabled);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void TogglingWordWrapPreservesDarkModeAndNeighbors(bool neighborsEnabled)
        {
            var settings = CreateSettings(neighborsEnabled);
            settings.DarkMode = true;

            settings.WordWrap = !settings.WordWrap;
            Assert.True(settings.DarkMode);
            AssertNeighbors(settings, neighborsEnabled);

            settings.WordWrap = !settings.WordWrap;
            Assert.True(settings.DarkMode);
            AssertNeighbors(settings, neighborsEnabled);

            settings.DarkMode = false;
            Assert.False(settings.DarkMode);
            AssertNeighbors(settings, neighborsEnabled);

            settings.DarkMode = true;
            Assert.True(settings.DarkMode);
            AssertNeighbors(settings, neighborsEnabled);
        }

        private static AppSettingsData CreateSettings(bool neighborsEnabled)
        {
            return new AppSettingsData
            {
                IsMaximized = neighborsEnabled,
                WordWrap = true,
                StatusBarVisible = neighborsEnabled,
                SmoothScrolling = neighborsEnabled,
                DarkMode = false,
                SyntaxHighlighting = neighborsEnabled
            };
        }

        private static void AssertNeighbors(AppSettingsData settings, bool neighborsEnabled)
        {
            Assert.Equal(neighborsEnabled, settings.IsMaximized);
            Assert.Equal(neighborsEnabled, settings.StatusBarVisible);
            Assert.Equal(neighborsEnabled, settings.SmoothScrolling);
            Assert.Equal(neighborsEnabled, settings.SyntaxHighlighting);
        }
    }
}
