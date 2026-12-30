using System;
using System.IO;
using Tabula.Board;
using Xunit;

namespace Tabula.Board.Tests
{
    public class MoveTests
    {
        [Fact]
        public void The_move_command_keeps_the_release_rule_and_the_link()
        {
            string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".json");
            var board = new Board();
            BoardOps.Add(board, "1A", "A card", DateTime.Now, out _);
            BoardStore.Save(path, board);
            try
            {
                Assert.Equal(1, Program.Move(new[] { "1A", "released", path, "--link", "PR 7" }, DateTime.Now).Code);
                var card = BoardStore.Load(path).Cards[0];
                Assert.Equal(("Idea", "PR 7"), (card.Column, card.Link));
                Assert.Equal(0, Program.Move(new[] { "1A", "built", path }, DateTime.Now).Code);
                Assert.Equal("Built", BoardStore.Load(path).Cards[0].Column);
                Assert.Equal(2, Program.Move(new[] { "2B", "built", path }, DateTime.Now).Code);
            }
            finally { File.Delete(path); }
        }
    }
}
