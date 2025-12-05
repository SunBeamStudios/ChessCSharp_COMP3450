using ChessCSharp.Pieces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ChessCSharp{
    public abstract class ChessPiece : ICloneable{

        // PRIVATE VARIABLES
        protected Coordinate _myCoordinate;
        protected Color _color;
        protected Board _board;
        protected bool hasMoved = false;

        #region CONSTRUCTOR
        public ChessPiece(Coordinate coordinate, Color color, Board board) { _myCoordinate = coordinate;  _color = color; _board = board; }
        #endregion

        #region CLONEABLE
        public object Clone()
        {
            return this.MemberwiseClone();
        }
        #endregion

        #region VALID MOVE
        // (pure virtual)
        public abstract bool isValidMove(Coordinate targetCoordinate);
        


        protected bool isValidAxisAlignedMove(Coordinate targetCoordinate) {
            // valid coordinate?
            if (!targetCoordinate.isValidCoordinate()) return false;

            ChessPiece targetSpace = _board.cloneFromIndex(targetCoordinate);

            // is horizontally aligned?
            if (targetCoordinate.getI() == _myCoordinate.getI()) {
                // nothing in the way?
                int i = _myCoordinate.getI();
                int directionalModifier = (_myCoordinate.getJ() < targetCoordinate.getJ()) ? 1 : -1;
                int j;
                for (j = _myCoordinate.getJ() + directionalModifier; j != targetCoordinate.getJ(); j += directionalModifier) {
                    // make sure not to attack yourself you goober
                    if (_board.cloneFromIndex(i, j) is not NoPiece) {
                        return false;
                    }
                }
                if (_board.cloneFromIndex(i, j).getColor() == _color) {
                    return false;
                }
            }
            // is vertically aligned?
            else if (targetCoordinate.getJ() == _myCoordinate.getJ()) {
                // nothing in the way?
                int j = _myCoordinate.getJ();
                int directionalModifier = (_myCoordinate.getI() < targetCoordinate.getI()) ? 1 : -1;
                int i;
                for (i = _myCoordinate.getI() + directionalModifier; i != targetCoordinate.getI(); i += directionalModifier) {
                    // make sure not to attack yourself you goober
                    if (_board.cloneFromIndex(i, j) is not NoPiece && _board.cloneFromIndex(i, j).getColor() == _color) {
                        return false;
                    }
                }
                if (_board.cloneFromIndex(i, j).getColor() == _color) {
                    return false;
                }
            }
            else return false;


            return true;
        }
        protected bool isValidDiagonalMove(Coordinate targetCoordinate) {
            // valid coordinate?
            if (!targetCoordinate.isValidCoordinate()) return false;

            ChessPiece targetSpace = _board.cloneFromIndex(targetCoordinate);

            // valid move?

            // find vertical and horizontal difference, ensuring both are equal in magnitude
            int verticalDifference = targetCoordinate.getI() - _myCoordinate.getI();
            int horizontalDifference = targetCoordinate.getJ() - _myCoordinate.getJ();

            if (verticalDifference == 0 || MathF.Abs(verticalDifference) != MathF.Abs(horizontalDifference)) {
                return false;
            }

            // if so, narrow down which direction to go to check and check along path
            int verticalDirection = MathF.Sign(verticalDifference);
            int horizontalDirection = MathF.Sign(horizontalDifference);
            int i = _myCoordinate.getI() + verticalDirection;
            int j = _myCoordinate.getJ() + horizontalDirection;
            while ((i, j) != (targetCoordinate.getI(), targetCoordinate.getJ())) {
                ChessPiece pathSpace = _board.cloneFromIndex(i, j);
                if (pathSpace is not NoPiece) {
                    return false;
                }
                i += verticalDirection;
                j += horizontalDirection;
            }
            if (_board.cloneFromIndex(i, j).getColor() == _color) {
                return false;
            }


            return true;
        }
        protected Coordinate[] axisAlignedPathToKing(Coordinate kingCoordinate) {
            Coordinate[] path;
            
            // is horizontally aligned?
            if (kingCoordinate.getI() == _myCoordinate.getI()) {
                int difference = kingCoordinate.getJ() - _myCoordinate.getJ(); 
                int pathSize = (difference > 0) ? difference : difference * -1;
                path = new Coordinate[pathSize];
                int pathIndex = 0;

                // build path
                int i = _myCoordinate.getI();
                int directionalModifier = MathF.Sign(difference);
                for (int j = _myCoordinate.getJ() + directionalModifier; j != kingCoordinate.getJ(); j += directionalModifier) {
                    path[pathIndex] = new Coordinate(i, j);
                    pathIndex++;
                }
            }
            // is vertically aligned?
            else if (kingCoordinate.getJ() == _myCoordinate.getJ()) {
                int difference = kingCoordinate.getI() - _myCoordinate.getI();
                int pathSize = (difference > 0) ? difference : difference * -1;
                path = new Coordinate[pathSize];
                int pathIndex = 0;

                // build the path
                int j = _myCoordinate.getJ();
                int directionalModifier = (_myCoordinate.getI() < kingCoordinate.getI()) ? 1 : -1;
                for (int i = _myCoordinate.getI() + directionalModifier; i != kingCoordinate.getI() + directionalModifier; i += directionalModifier) {
                    path[pathIndex] = new Coordinate(i, j);
                    pathIndex++;
                }
            }
            else path = new Coordinate[0];

            return path;
        }

        protected Coordinate[] diagonalPathToKing(Coordinate kingCoordinate) {
            
            // find vertical and horizontal difference, ensuring both are equal in magnitude
            int verticalDifference = kingCoordinate.getI() - _myCoordinate.getI();
            int horizontalDifference = kingCoordinate.getJ() - _myCoordinate.getJ();

            int pathSize = ((verticalDifference > 0) ? verticalDifference : verticalDifference * -1) - 1;
            Coordinate[] path = new Coordinate[pathSize];
            int pathIndex = 0;

            // if so, narrow down which direction to go to check and check along path
            int verticalDirection = MathF.Sign(verticalDifference);
            int horizontalDirection = MathF.Sign(horizontalDifference);
            int i = _myCoordinate.getI() + verticalDirection;
            int j = _myCoordinate.getJ() + horizontalDirection;

            // construct path to king
            while ((i, j) != (kingCoordinate.getI(), kingCoordinate.getJ())) {
                path[pathIndex] = new Coordinate(i, j);
                pathIndex++;
                i += verticalDirection;
                j += horizontalDirection;
            }

            return path;
        }


        #endregion

        #region GETTERS
        public Color getColor() {
            return _color;
        }
        public Coordinate getCoordinate() {
            return _myCoordinate;
        }
        public abstract Coordinate[] getPathToKing(Coordinate kingCoordinate);

        // SETTERS
        public void setCoordinate(Coordinate coordinate) {
            if (coordinate.isValidCoordinate()) {
                _myCoordinate = coordinate;
            }
        }
        public void setMoved() {
            if (!hasMoved) hasMoved = true;
        }
        #endregion
    }
}
