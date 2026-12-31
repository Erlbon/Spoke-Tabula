The first release of Tabula 0.1.0: the change board from Roda, as a program of its own.

A project's changes are cards in five columns, from Idea to Released, kept in a `board.json` in the project's folder.
A card needs an approver and a linked PR or commit before it can be Released.
It takes its theme and language from Roda; without Roda it follows Windows' light or dark.

## Install

1. Download `Spoke-Tabula-0.1.0-win-x64.zip`, and unpack it. You need 64-bit Windows 10 or 11.
2. Double-click `Tabula.exe`.

The small file, `-net10`, is for PCs that have the [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0).

## Things to know

- This is an early version. **Dragging cards, the Board menu and the file dialogs have not been tried with a mouse** in the program on its own.
- It does not put itself in the Start menu, and Roda does not offer it on its Spokes page yet.
- The files are not signed, so Windows can show a warning the first time. `SHA256SUMS` holds the checksums.
