# Spoke-Tabula

A change board for a project: cards in five columns, from Idea to Released. It is made for
[Roda](https://github.com/Erlbon/Roda), a desktop for Windows, and also works alone.

*Tabula* is Latin for "a board".

## What it does

- Keeps one `board.json` for each project, in the project's own folder. **Board > Add board...** picks or creates it.
- Cards are dragged between columns, or moved with **Move**. A card needs an approver and a linked PR or commit before it can be Released.
- Finds cards, and exports and imports CSV.
- Follows Roda's theme (Metal Light or Dark) and language (English or Norwegian).

## For agents and scripts

```
Tabula move <number> <column> <board.json> [--link <PR or commit>]
```

It moves a card under the same rule, so nobody has to edit `board.json` by hand. It exits with 0 when the card moved,
1 when the rule refused it and 2 when nothing could be done.

## Install

Download the zip from [Releases](https://github.com/Erlbon/Spoke-Tabula/releases), unpack it and start `Tabula.exe`.

## What you need

64-bit Windows. The small `-net10` zip also needs the [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0) (x64).

## Build

```
git submodule update --init   # Roda-Look, the box Roda and its Spokes share
dotnet test tests/Tabula.Tests
dotnet publish src/Tabula/Tabula.csproj -c Release -r win-x64 --self-contained false -o publish
```

`art/make-icons.ps1` draws the icons.
