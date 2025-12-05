using ChessCSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessCSharp.Pieces
{
    public class King : ChessPiece
    {
        public King(Coordinate coordinate, Color color, Board board) : base(coordinate, color, board) {}

        public override bool isValidMove(Coordinate targetCoordinate) {
            // valid coordinate?
            if (!targetCoordinate.isValidCoordinate()) return false;

            ChessPiece targetSpace = _board.cloneFromIndex(targetCoordinate);

            // valid move?
            // is space within +/- 1 space on each axis and not your own piece?
            int verticalDifference = targetCoordinate.getI() - _myCoordinate.getI();
            int horizontalDifference = targetCoordinate.getJ() - _myCoordinate.getJ();
            if (MathF.Abs(verticalDifference) > 1 || MathF.Abs(horizontalDifference) > 1 || 
                (verticalDifference == 0 && horizontalDifference == 0)) {
                return false;
            }

            // don't attack your own pieces goof ball
            if (targetSpace is not NoPiece && targetSpace.getColor() == _color) {
                return false;
            }

            return true;
        }

        public override Coordinate[] getPathToKing(Coordinate kingCoordinate) {
            return new Coordinate[0];
        }
    }
}
