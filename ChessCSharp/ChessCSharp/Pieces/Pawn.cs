using ChessCSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessCSharp.Pieces {
    public class Pawn : ChessPiece {
        public Pawn(Coordinate coordinate, Color color, Board board) : base(coordinate, color, board) { }

        public override bool isValidMove(Coordinate targetCoordinate) {
            // valid coordinate?
            if (!targetCoordinate.isValidCoordinate()) return false;

            int directionalModifier = (_color == Color.white) ? 1 : -1; 
            ChessPiece targetSpace = _board.cloneFromIndex(targetCoordinate);

            // empty space?
            if (targetSpace is NoPiece) {
                if (targetCoordinate.getJ() != _myCoordinate.getJ() ||
                    targetCoordinate.getI() != _myCoordinate.getI() - directionalModifier &&
                   (targetCoordinate.getI() != _myCoordinate.getI() - 2 * directionalModifier && !hasMoved))
                    return false;
            }

            // not empty space?
            else {
                Coordinate validCoordinate1 = new Coordinate(_myCoordinate.getI() - directionalModifier, _myCoordinate.getJ() + 1);
                Coordinate validCoordinate2 = new Coordinate(_myCoordinate.getI() - directionalModifier, _myCoordinate.getJ() - 1);
                if (!(targetCoordinate.isEqualTo(validCoordinate1) || targetCoordinate.isEqualTo(validCoordinate2))) {
                    return false;
                }
                // make sure you don't attack yourself silly
                if (targetSpace is not NoPiece && targetSpace.getColor() == _color) {
                    return false;
                }
            }

            return true;
        }

        public override Coordinate[] getPathToKing(Coordinate kingCoordinate) {
            return new Coordinate[0];
        }
    }
}
