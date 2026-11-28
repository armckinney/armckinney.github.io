using System;

namespace Portfolio.Services
{
    public class LayoutState
    {
        public const string DarkTheme = "dark";
        public const string LightTheme = "light";

        public string Theme { get; private set; } = DarkTheme;
        public bool IsDark => Theme != LightTheme;
        public bool IsCommandPaletteOpen { get; private set; }

        public event Action? OnChange;
        public event Action? OnEscapePressed;

        public void SetTheme(string theme)
        {
            var normalized = theme == LightTheme ? LightTheme : DarkTheme;
            if (Theme != normalized)
            {
                Theme = normalized;
                NotifyStateChanged();
            }
        }

        public void ToggleTheme()
        {
            SetTheme(IsDark ? LightTheme : DarkTheme);
        }

        public void OpenCommandPalette()
        {
            if (!IsCommandPaletteOpen)
            {
                IsCommandPaletteOpen = true;
                NotifyStateChanged();
            }
        }

        public void CloseCommandPalette()
        {
            if (IsCommandPaletteOpen)
            {
                IsCommandPaletteOpen = false;
                NotifyStateChanged();
            }
        }

        public void ToggleCommandPalette()
        {
            IsCommandPaletteOpen = !IsCommandPaletteOpen;
            NotifyStateChanged();
        }

        public void NotifyEscape()
        {
            if (IsCommandPaletteOpen)
            {
                CloseCommandPalette();
                return;
            }

            OnEscapePressed?.Invoke();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
