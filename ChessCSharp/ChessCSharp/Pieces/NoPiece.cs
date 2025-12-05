using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessCSharp.Pieces
{
    public class NoPiece : ChessPiece
    {
        public static NoPiece instance = new NoPiece(new Coordinate(-1, -1), Color.noColor, null);

        private NoPiece(Coordinate coordinate, Color color, Board board) : base(coordinate, color, board) {}

        public override bool isValidMove(Coordinate targetCoordinate) {
            throw new NotImplementedException();
        }

        public override Coordinate[] getPathToKing(Coordinate kingCoordinate) {
            throw new NotImplementedException();
        }
    }
}
