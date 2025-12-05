using ChessCSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessCSharp.Pieces
{
    public class Queen : ChessPiece
    {
        public Queen(Coordinate coordinate, Color color, Board board) : base(coordinate, color, board) {}

        public override bool isValidMove(Coordinate targetCoordinate) {
            // valid coordinate?
            if (!targetCoordinate.isValidCoordinate()) return false;

            ChessPiece targetSpace = _board.cloneFromIndex(targetCoordinate);

            // valid move?
            // check if it passes bishop or rook check
            if (!(isValidAxisAlignedMove(targetCoordinate) || isValidDiagonalMove(targetCoordinate))) {
                return false;
            }

            return true;
        }

        public override Coordinate[] getPathToKing(Coordinate kingCoordinate) {
            if (isValidAxisAlignedMove(kingCoordinate)) {
                return axisAlignedPathToKing(kingCoordinate);
            }
            else if (isValidDiagonalMove(kingCoordinate)) {
                return diagonalPathToKing(kingCoordinate);
            }
            else return new Coordinate[0];
        }
    }
}
