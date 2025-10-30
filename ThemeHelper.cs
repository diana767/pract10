using System;
using System.Linq;
using System.Windows;

namespace _7
{
    public static class ThemeHelper
    {
        private static readonly string[] _themePaths = {
            "/Styles/Colors/DefaultColors.xaml",
            "/Styles/Colors/DarkTheme.xaml"
        };

        public static string Current
        {
            get
            {
                var savedPath = Properties.Settings.Default.ThemePath;
                return string.IsNullOrEmpty(savedPath) ? _themePaths[0] : savedPath;
            }
            set
            {
                Properties.Settings.Default.ThemePath = value;
                Properties.Settings.Default.Save();
            }
        }

        public static void Apply(string themePath)
        {
            try
            {
                var app = Application.Current;

               
                var colorDict = app.Resources.MergedDictionaries
                    .FirstOrDefault(d => d.Source != null &&
                                       d.Source.OriginalString.Contains("/Colors/"));

                if (colorDict != null)
                {
                   
                    int index = app.Resources.MergedDictionaries.IndexOf(colorDict);
                    app.Resources.MergedDictionaries[index] = new ResourceDictionary
                    {
                        Source = new Uri(themePath, UriKind.Relative)
                    };
                }
                else
                {
                    app.Resources.MergedDictionaries.Insert(0, new ResourceDictionary
                    {
                        Source = new Uri(themePath, UriKind.Relative)
                    });
                }

                Current = themePath;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при смене темы: {ex.Message}",
                              "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public static void ApplySaved()
        {
            if (!string.IsNullOrEmpty(Current))
            {
                Apply(Current);
            }
        }

        public static void Toggle()
        {
            var newTheme = Current == _themePaths[0] ? _themePaths[1] : _themePaths[0];
            Apply(newTheme);
        }
    }
}