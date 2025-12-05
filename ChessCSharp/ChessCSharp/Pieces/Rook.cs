using ChessCSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessCSharp.Pieces
{
    public class Rook : ChessPiece
    {
        public Rook(Coordinate coordinate, Color color, Board board) : base(coordinate, color, board) { }

        public override bool isValidMove(Coordinate targetCoordinate) {
            return isValidAxisAlignedMove(targetCoordinate);
        }

        public override Coordinate[] getPathToKing(Coordinate kingCoordinate) {
            return axisAlignedPathToKing(kingCoordinate);
        }
    }
}
