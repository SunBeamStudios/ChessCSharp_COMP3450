using ChessCSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessCSharp.Pieces
{
    public class Knight : ChessPiece
    {
        public Knight(Coordinate coordinate, Color color, Board board) : base(coordinate, color, board) {}

        public override bool isValidMove(Coordinate targetCoordinate) {
            // valid coordinate?
            if (!targetCoordinate.isValidCoordinate()) return false;

            ChessPiece targetSpace = _board.cloneFromIndex(targetCoordinate);

            // valid move?
            // lowkey, there's only eight possibilities... (i +/- 1, j +/- 2) or (i +/- 2, j +/- 1)
            // check the magnitude of the difference of one and check that the other is the other number (1 or 2)
            int verticalDifference = targetCoordinate.getI() - _myCoordinate.getI();
            int horizontalDifference = targetCoordinate.getJ() - _myCoordinate.getJ();
            if ((MathF.Abs(verticalDifference) == 1 && MathF.Abs(horizontalDifference) == 2) || (MathF.Abs(horizontalDifference) == 1 && MathF.Abs(verticalDifference) == 2)) {
                if (targetSpace is not NoPiece && targetSpace.getColor() == _color) {
                    return false;
                }
            }
            else {
                return false;
            }

            return true;
        }

        public override Coordinate[] getPathToKing(Coordinate kingCoordinate) {
            return new Coordinate[0];
        }
    }
}
