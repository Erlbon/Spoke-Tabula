// Licensed under the Apache License 2.0.
// The window's words. English is the key; the Norwegian is Roda's own for the board.
using System.Collections.Generic;

namespace Tabula
{
    public static class Words
    {
        public static bool Norwegian { get; set; }

        public static string Text(string english, params object[] values)
        {
            string shown = Norwegian && Nb.TryGetValue(english, out string? nb) ? nb : english;
            return values.Length == 0 ? shown : string.Format(shown, values);
        }

        private static readonly Dictionary<string, string> Nb = new()
        {
            ["Pick a project's board.json, or name a new one"] = "Velg et prosjekts board.json, eller navngi en ny",
            ["(suggested)"] = "(foreslått)",
            ["+ Add card"] = "+ Legg til kort",
            ["A card needs a number."] = "Et kort må ha et nummer.",
            ["A card needs a title."] = "Et kort må ha en tittel.",
            ["A card needs an approver and a linked PR or commit before it moves to Released."] = "Et kort må ha en godkjenner og en koblet PR eller commit før det flyttes til Utgitt.",
            ["About Tabula"] = "Om Tabula",
            ["Add a board first."] = "Legg til en tavle først.",
            ["Add board..."] = "Legg til tavle...",
            ["Add card"] = "Legg til kort",
            ["Add link"] = "Legg til lenke",
            ["Approver"] = "Godkjenner",
            ["Board"] = "Tavle",
            ["Board removed from the list. Its file is untouched."] = "Tavlen er fjernet fra listen. Filen er urørt.",
            ["Building"] = "Under bygging",
            ["Built"] = "Bygget",
            ["Change board"] = "Endringstavle",
            ["Close the card"] = "Lukk kortet",
            ["Decided"] = "Besluttet",
            ["Effort"] = "Omfang",
            ["Export CSV..."] = "Eksporter CSV...",
            ["Exported to {0}"] = "Eksportert til {0}",
            ["Find a card"] = "Finn et kort",
            ["History"] = "Logg",
            ["Idea"] = "Idé",
            ["Import CSV..."] = "Importer CSV...",
            ["Imported: {0} added, {1} updated, {2} skipped (no number)"] = "Importert: {0} lagt til, {1} oppdatert, {2} hoppet over (uten nummer)",
            ["Linked PR or commit"] = "Koblet PR eller commit",
            ["Move"] = "Flytt",
            ["Name approver"] = "Oppgi godkjenner",
            ["Needs PR or commit"] = "Mangler PR eller commit",
            ["Needs approver"] = "Mangler godkjenner",
            ["Needs approver and PR or commit"] = "Mangler godkjenner og PR eller commit",
            ["No board yet. Add board... points Tabula at a project's board.json (or names a new one)."] = "Ingen tavle ennå. Legg til tavle... peker Tabula til et prosjekts board.json (eller navngir en ny).",
            ["Notes"] = "Notater",
            ["Number"] = "Nummer",
            ["Owner"] = "Eier",
            ["Refused: {0}"] = "Avvist: {0}",
            ["Released"] = "Utgitt",
            ["Remove board"] = "Fjern tavle",
            ["Risk"] = "Risiko",
            ["The CSV could not be read: {0}"] = "CSV-filen kunne ikke leses: {0}",
            ["The CSV could not be written: {0}"] = "CSV-filen kunne ikke skrives: {0}",
            ["The board could not be created: {0}"] = "Tavlen kunne ikke opprettes: {0}",
            ["The board could not be saved: {0}"] = "Tavlen kunne ikke lagres: {0}",
            ["The board's file was changed by someone else and has been read again. Make your change once more."] = "Filen til tavlen ble endret av noen andre og er lest inn på nytt. Gjør endringen en gang til.",
            ["The list of boards could not be saved: {0}"] = "Listen over tavler kunne ikke lagres: {0}",
            ["There is a card with this number already."] = "Det finnes allerede et kort med dette nummeret.",
            ["There is no such column."] = "Den kolonnen finnes ikke.",
            ["This board could not be read: {0}"] = "Tavlen kunne ikke leses: {0}",
            ["Title"] = "Tittel",
            ["risk"] = "risiko",
        };
    }
}
