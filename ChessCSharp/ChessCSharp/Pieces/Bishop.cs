using ChessCSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessCSharp.Pieces
{
    public class Bishop : ChessPiece
    {
        public Bishop(Coordinate coordinate, Color color, Board board) : base(coordinate, color, board) {}

        public override bool isValidMove(Coordinate targetCoordinate) {
            return isValidDiagonalMove(targetCoordinate);
        }

        public override Coordinate[] getPathToKing(Coordinate kingCoordinate) {
            return diagonalPathToKing(kingCoordinate);
        }
    }
}
