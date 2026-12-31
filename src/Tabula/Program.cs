// Licensed under the Apache License 2.0.
// "Tabula [board.json]" opens the window. "Tabula move <number> <column> <board.json> [--link <PR or commit>]" moves a card
// under the board's rule, for agents and scripts, so that nobody has to edit board.json by hand.
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using Roda.Common;
using Tabula.Board;

namespace Tabula
{
    public static class Program
    {
        [STAThread]
        public static int Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "move")
            {
                var (code, answer) = Move(args.Skip(1).ToArray(), DateTime.Now);
                Console.WriteLine(answer);
                return code;
            }
            Words.Norwegian = RodaSettings.Saved("Language") is { } language ? language == "nb_NO" : CultureInfo.CurrentUICulture.TwoLetterISOLanguageName is "nb" or "nn" or "no";
            var app = new Application();
            app.Resources.MergedDictionaries.Add(RodaSettings.Colours(RodaSettings.IsDark));
            app.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri("/Tabula;component/Look/Page.xaml", UriKind.Relative) });
            if (Words.Norwegian) WindowFrame.InNorwegian(app.Resources);
            RodaErrors.Catch(app, "Tabula", Words.Norwegian);
            var window = new BoardWindow(Store.Load(), args.FirstOrDefault());
            WindowPlace.Remember(window, "Tabula");
            app.Run(window);
            return 0;
        }

        /// <summary>Exit code and what to print: 0 moved, 1 refused by the board's rule, 2 nothing could be done.</summary>
        public static (int Code, string Answer) Move(string[] args, DateTime now)
        {
            const string usage = "Usage: Tabula move <number> <column> <board.json> [--link <PR or commit>]";
            string? link = null;
            if (args.Length == 5 && args[3] == "--link") link = args[4];
            else if (args.Length != 3) return (2, usage);
            string number = args[0], column = args[1], path = args[2];
            if (!File.Exists(path)) return (2, "There is no board at " + path);
            try
            {
                Board.Board data = BoardStore.Load(path);
                Card? card = BoardOps.Find(data, number);
                if (card == null) return (2, "There is no card " + number + " on this board.");
                bool linked = !string.IsNullOrWhiteSpace(link) && link != card.Link;
                if (linked)
                {
                    card.Link = link!;
                    BoardOps.Log(card, now, "Link set to " + link);
                }
                string before = card.Column;
                string? refused = BoardOps.Move(card, BoardColumns.All.FirstOrDefault(c => c.Equals(column, StringComparison.OrdinalIgnoreCase)) ?? column, now);
                if (linked || card.Column != before) BoardStore.Save(path, data);
                return refused != null ? (1, "Refused: " + refused) : (0, card.Number + ": " + before + " to " + card.Column);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is JsonException)
            {
                return (2, "The board could not be read or saved: " + ex.Message);
            }
        }
    }
}
