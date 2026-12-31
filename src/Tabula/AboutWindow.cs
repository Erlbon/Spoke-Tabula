// Licensed under the Apache License 2.0.
// About as an entry in a dictionary, the template every Roda Spoke shares (Spoke-Sincere docs\SPOKE-TEMPLATE.md).
using System;
using System.Linq;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Roda.Common;

namespace Tabula
{
    internal sealed class AboutWindow : Window
    {
        private const string Project = "https://github.com/Erlbon/Spoke-Tabula", Erlbon = "https://erlbon.github.io/", Roda = "https://github.com/Erlbon/Roda";
        // art\erlbon\erlbon-solid-black.svg, in its 100 x 100 units.
        private const string Mark = "M25 6.7 L75 6.7 96.5 44 91 50 96.5 56 75 93.3 63.5 93.3 63.5 79.3 67 79.3 80 57 63.5 57 63.5 43 80 43 67 20.7 56.5 20.7 56.5 93.3 43.5 93.3 43.5 20.7 33 20.7 20 43 36.5 43 36.5 57 20 57 33 79.3 36.5 79.3 36.5 93.3 25 93.3 0 50 Z";

        private readonly TextBlock _note = new() { TextWrapping = TextWrapping.Wrap };

        public static void ShowFor(Window owner) => new AboutWindow(owner).ShowDialog();

        private AboutWindow(Window owner)
        {
            Owner = owner;
            Title = Words.Text("About Tabula");
            Width = 660;
            SizeToContent = SizeToContent.Height;
            ResizeMode = ResizeMode.NoResize;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ShowInTaskbar = false;
            SetResourceReference(StyleProperty, "RodaWindow");
            SetResourceReference(BackgroundProperty, "SettingsContentBackground");
            SetResourceReference(ForegroundProperty, "RodaBarText");
            WindowIcon.Follow(this);
            FontFamily = RodaFonts.Text;
            KeyDown += (s, e) => { if (e.Key == Key.Escape) Close(); };
            Content = Page(RodaSettings.IsDark);
        }

        private static string Version => typeof(AboutWindow).Assembly.GetName().Version!.ToString(3);

        private static string BuildDate => DateTime.ParseExact(typeof(AboutWindow).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().First(a => a.Key == "BuildDate").Value!,
            "yyyy-MM-dd", CultureInfo.InvariantCulture).ToString("d MMM yyyy", CultureInfo.InvariantCulture);

        private static TextBlock Line(string text, double size, bool georgia = false)
        {
            var block = new TextBlock { Text = text, FontSize = size, TextWrapping = TextWrapping.Wrap };
            if (georgia) block.FontFamily = new FontFamily("Georgia");
            return block;
        }

        private UIElement Page(bool dark)
        {
            var page = new StackPanel { Margin = new Thickness(28, 22, 28, 18) };
            var head = new DockPanel();
            var icon = new Image { Source = WindowIcon.Picture(!dark, 48), Width = 48, Height = 48, VerticalAlignment = VerticalAlignment.Top };
            DockPanel.SetDock(icon, Dock.Right);
            head.Children.Add(icon);
            var word = Line("tab·u·la", 37, georgia: true);
            word.FontWeight = FontWeights.Bold;
            var origin = Line("noun, Latin: a board", 15, georgia: true);
            origin.FontStyle = FontStyles.Italic;
            origin.Opacity = 0.75;
            head.Children.Add(new StackPanel { Children = { word, origin } });
            page.Children.Add(head);

            foreach (var (number, meaning) in new[]
                     {
                         ("1", "a board or a writing tablet."),
                         ("2", "a program that keeps a project's changes as cards in five columns, from Idea to Released. It reads and writes only the board files you add and its own list of them, and it never goes online."),
                     })
            {
                var n = Line(number, 16.5, georgia: true);
                n.FontWeight = FontWeights.Bold;
                n.Width = 30;
                DockPanel.SetDock(n, Dock.Left);
                page.Children.Add(new DockPanel { Margin = new Thickness(0, number == "1" ? 22 : 10, 0, 0), Children = { n, Line(meaning, 16.5, georgia: true) } });
            }

            var send = new Button { Content = "Send feedback...", HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 18, 0, 12) };
            // never the PC's name or any address: the page is public
            send.Click += (s, e) => Open(Project + "/issues/new?body=" + Uri.EscapeDataString($"**What happened, or what would you like?**\n\n\n\n---\nTabula {Version}, built {BuildDate}, Windows {Environment.OSVersion.Version}\n"));
            page.Children.Add(send);
            page.Children.Add(_note);
            page.Children.Add(Quiet(($"Version {Version}, built {BuildDate}   ·   Apache License 2.0   ·   ", null), ("Tabula on GitHub", Project), ("   ·   ", null), ("Roda", Roda)));
            page.Children.Add(Quiet(("Built with ", null), (".NET 10", "https://dotnet.microsoft.com/"), (" and ", null), ("WPF", "https://github.com/dotnet/wpf"),
                (". The ", null), (".NET 10 Desktop Runtime", "https://dotnet.microsoft.com/download/dotnet/10.0"), (" is an extra download.", null)));

            var made = new DockPanel { Margin = new Thickness(24, 10, 24, 10) };
            var mark = new Path
            {
                Data = Geometry.Parse(Mark), Fill = dark ? Brushes.White : Brushes.Black, Stretch = Stretch.Uniform,
                Width = 28, Height = 28, Cursor = Cursors.Hand, ToolTip = Erlbon,
            };
            mark.MouseLeftButtonUp += (s, e) => Open(Erlbon);
            DockPanel.SetDock(mark, Dock.Right);
            made.Children.Add(mark);
            var by = Line("made by erlbon", 13);
            by.Cursor = Cursors.Hand;
            by.VerticalAlignment = VerticalAlignment.Center;
            by.SetResourceReference(TextBlock.ForegroundProperty, "RodaAccent");
            by.MouseLeftButtonUp += (s, e) => Open(Erlbon);
            made.Children.Add(by);
            var line = new Border { BorderThickness = new Thickness(0, 1, 0, 0), Child = made };
            line.SetResourceReference(Border.BorderBrushProperty, "RodaBarLine");
            return new StackPanel { Children = { page, line } };
        }

        private TextBlock Quiet(params (string Text, string? Page)[] parts)
        {
            var block = new TextBlock { FontSize = 13, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 8) };
            foreach (var (text, page) in parts)
            {
                if (page == null) { block.Inlines.Add(new Run(text)); continue; }
                var link = new Hyperlink(new Run(text)) { TextDecorations = null, ToolTip = page };
                link.SetResourceReference(TextElement.ForegroundProperty, "RodaAccent");
                link.Click += (s, e) => Open(page);
                block.Inlines.Add(link);
            }
            return block;
        }

        private void Open(string page)
        {
            try { Process.Start(new ProcessStartInfo(page) { UseShellExecute = true }); }
            catch (System.ComponentModel.Win32Exception ex) { _note.Text = "Could not open the page: " + ex.Message; }
        }
    }
}
