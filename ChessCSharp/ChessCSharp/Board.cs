using ChessCSharp;
using ChessCSharp.Pieces;
using System;
using System.Collections.Generic;

// The board is constructed such that it can be printed from top left to bottom right using a nested for loop like:
//= = = = = = = = = = = = = = = = =
// if (int i = 0; ...) {
//     if (int j = 0; ...) {
//         read/print(_board[i,j]);
//     }
// }
//= = = = = = = = = = = = = = = = =
// meaning with [i,j], i goes from 0->7 top to bottom and j goes from 0->7 left to right
//
//======================================================================================+
// To make easy conversion from coordinate formats like a1, g3, d8, etc. I created the  |
// static functions in the board class called stringToCoordinate and coordinateToString |
//======================================================================================+

namespace ChessCSharp{

    public class Board {

        #region PRIVATE VARIABLES
        private ChessPiece[,] _board = new ChessPiece[8,8];
        private ChessPiece _whiteKing;
        private ChessPiece _blackKing;
        private List<ChessPiece> _whitePieces = new List<ChessPiece>();
        private List<ChessPiece> _blackPieces = new List<ChessPiece>();
        private Color _currentPlayer = Color.white;

        private bool gameOver = false;

        #endregion

        #region CONSTRUCTOR
        public Board() {
            for (int j = 0; j < 8; j++) {
                _blackPieces.Add(_board[1, j] = new Pawn(new Coordinate(1, j), Color.black, this));
                _whitePieces.Add(_board[6, j] = new Pawn(new Coordinate(6, j), Color.white, this));
                for (int i = 2; i < 6; i++) {
                    _board[i, j] = NoPiece.instance;
                }
            }

            _blackPieces.Add(_board[0, 0] = new Rook(new Coordinate(0,0), Color.black, this));
            _blackPieces.Add(_board[0, 7] = new Rook(new Coordinate(0,7), Color.black, this));
            _whitePieces.Add(_board[7, 0] = new Rook(new Coordinate(7,0), Color.white, this));
            _whitePieces.Add(_board[7, 7] = new Rook(new Coordinate(7,7), Color.white, this));

            _blackPieces.Add(_board[0, 1] = new Knight(new Coordinate(0,1), Color.black, this));
            _blackPieces.Add(_board[0, 6] = new Knight(new Coordinate(0,6), Color.black, this));
            _whitePieces.Add(_board[7, 1] = new Knight(new Coordinate(7,1), Color.white, this));
            _whitePieces.Add(_board[7, 6] = new Knight(new Coordinate(7,6), Color.white, this));

            _blackPieces.Add(_board[0, 2] = new Bishop(new Coordinate(0,2), Color.black, this));
            _blackPieces.Add(_board[0, 5] = new Bishop(new Coordinate(0,5), Color.black, this));
            _whitePieces.Add(_board[7, 2] = new Bishop(new Coordinate(7,2), Color.white, this));
            _whitePieces.Add(_board[7, 5] = new Bishop(new Coordinate(7,5), Color.white, this));

            _blackPieces.Add(_board[0, 3] = new Queen(new Coordinate(0,3), Color.black, this));
            _blackPieces.Add(_board[0, 4] = _blackKing = new King(new Coordinate(0,4), Color.black, this));
            _whitePieces.Add(_board[7, 3] = new Queen(new Coordinate(7,3), Color.white, this));
            _whitePieces.Add(_board[7, 4] = _whiteKing = new King(new Coordinate(7,4), Color.white, this));
        }
        #endregion

        #region SERIALIZER
        // ==================================================
        // ***TO DO***: write serialize function for board???
        // ==================================================

        #endregion

        #region GETTERS
        // (returns a clone from supplied index)
        public ChessPiece cloneFromIndex(int i, int j) {
            Coordinate c = new Coordinate(i, j);
            return cloneFromIndex(c);
        }
        public ChessPiece cloneFromIndex(Coordinate coordinate) {
            if (coordinate.isValidCoordinate()) return (ChessPiece)_board[coordinate.getI(), coordinate.getJ()].Clone();
            else return NoPiece.instance;
        }
        public bool isWhiteTurn() {
            return _currentPlayer == Color.white;
        }
        private ChessPiece getKing(bool whiteKing) {
            return whiteKing ? _whiteKing : _blackKing;
        }
        private List<ChessPiece> getOpposingPieces(Color currentPieceColor) {
            return currentPieceColor == Color.white ? _blackPieces : _whitePieces;
        }

        public bool isGameOver() {
            return gameOver;
        }

        #endregion

        #region CHECK AND CHECKMATE
        // if king is in check, returns list of checking piece(s), if not in check, returns empty list
        private List<ChessPiece> getCheckingPieces(bool whiteKing) {
            Coordinate kingCoordinate = getKing(whiteKing).getCoordinate();
            List<ChessPiece> opposingPieces = getOpposingPieces(getKing(whiteKing).getColor());
            List<ChessPiece> checkingPieces = new List<ChessPiece>();

            foreach (ChessPiece opposingPiece in opposingPieces) {
                if (opposingPiece.isValidMove(kingCoordinate)) {
                    checkingPieces.Add(opposingPiece);
                }
            }

            return checkingPieces;
        }

        private bool doesKingHaveAnyValidMoves(bool whiteKing) {
            ChessPiece king = getKing(whiteKing);
            Coordinate kingCoordinate = king.getCoordinate();

            for (int i = -1; i < 2; i++) {
                for (int j = -1; j < 2; j++) {
                    if (i != 0 || j != 0) {
                        if (movePieceViaCoordinate(kingCoordinate, new Coordinate (kingCoordinate.getI() + i, kingCoordinate.getJ() + j), true)) {
                            return true;
                        }
                    }
                }
            }
             return false;
        }

        // ignores king as a taking piece
        private bool canGivenPieceBeTaken(ChessPiece piece, Color attackingColor = Color.noColor) {
            Coordinate pieceCoordinate = piece.getCoordinate();
            List<ChessPiece> opposingPieces = getOpposingPieces((attackingColor == Color.noColor) ? piece.getColor() : attackingColor);

            foreach (ChessPiece opposingPiece in opposingPieces) {
                if (opposingPiece is not King && opposingPiece.isValidMove(pieceCoordinate)) {
                    return true;
                }
            }

            return false;
        }
        private bool canCheckingPieceBeBlocked(ChessPiece checkingPiece) {
            // grab opposing pieces and pathToKing of checkingPiece
            List<ChessPiece> opposingPieces = getOpposingPieces(checkingPiece.getColor());
            Color defendingColor = checkingPiece.getColor() == Color.white ? Color.black : Color.white;
            ChessPiece kingInCheck = getKing(defendingColor == Color.white);
            Coordinate[] path = checkingPiece.getPathToKing(kingInCheck.getCoordinate());

            // check and see if anywhere along the path is a valid move for any of the opposing pieces
            foreach (Coordinate coordinateOnPath in path) {
                if (canGivenPieceBeTaken(_board[coordinateOnPath.getI(), coordinateOnPath.getJ()], defendingColor))
                {
                    return true;
                }
            }
            return false;
        }

        // Checks for checkmate
        public bool inCheckmate(bool whiteKing) {

            // 1. Check if king has any valid moves

            // 2. Check if checking peice can be taken

            // 3. Check if checking piece can be blocked

            List<ChessPiece> checkingPieces = getCheckingPieces(whiteKing);
            if (checkingPieces.Count > 0 && !doesKingHaveAnyValidMoves(whiteKing)) {
                if (checkingPieces.Count > 1) {
                    return true;
                }
                if (!canGivenPieceBeTaken(checkingPieces[0]) && !canCheckingPieceBeBlocked(checkingPieces[0])) {
                    return true;
                }
            }

            
            return false;
        }

        public bool inCheck(bool whiteKing) {
            List<ChessPiece> checkingPieces = getCheckingPieces(whiteKing);
            if (checkingPieces.Count > 0) {
                return true;
            }
            return false;
        }

        #endregion

        #region BOARD "SETTER"

        // (returns true if move was valid and went through)
        private bool movePiece(string pieceCoordinateString, string destinationCoordinateString, bool testMove = false) {
            // valid coordinates?
            Coordinate pieceCoordinate = new Coordinate(pieceCoordinateString);
            Coordinate destination = new Coordinate(destinationCoordinateString);
            if (!pieceCoordinate.isValidCoordinate() || !destination.isValidCoordinate()) {
                return false;
            }

            // valid piece?
            ChessPiece piece = _board[pieceCoordinate.getI(), pieceCoordinate.getJ()];
            if (piece == null || piece is NoPiece || piece.getColor() != _currentPlayer) {
                return false;
            }

            // valid desintation?
            ChessPiece displacedPiece;
            if (piece.isValidMove(destination)) {
                // move forward assuming move is valid, but keep reference to displaced piece
                displacedPiece = _board[destination.getI(), destination.getJ()];
                if (displacedPiece is not NoPiece) {
                    getOpposingPieces(_currentPlayer).Remove(displacedPiece);
                }
                _board[destination.getI(), destination.getJ()] = piece;
                piece.setCoordinate(destination);
                _board[pieceCoordinate.getI(), pieceCoordinate.getJ()] = NoPiece.instance;
            }
            else {
                return false;
            }

            List<ChessPiece> checkingPieces = getCheckingPieces(isWhiteTurn());
            // didn't put self in check?
            
            // reset the board if it is a testMove or count > 0
            // don't reset the board if count == 0 and !testMove
            // return true if count == 0

            if (checkingPieces.Count > 0 || testMove) {
                // reset board to before temporary move
                _board[pieceCoordinate.getI(), pieceCoordinate.getJ()] = piece;
                piece.setCoordinate(pieceCoordinate);
                _board[destination.getI(), destination.getJ()] = displacedPiece;
                if (displacedPiece is not NoPiece) {
                    getOpposingPieces(_currentPlayer).Add(displacedPiece);
                }
            }
            else {
                // confirm move
                piece.setCoordinate(destination);
                piece.setMoved();
                _currentPlayer = this.isWhiteTurn() ? Color.black : Color.white;
            }

            if (checkingPieces.Count > 0) return false;
            else return true;
        }

        private bool movePieceViaCoordinate(Coordinate pieceCoordinate, Coordinate destinationCoordinate, bool testMove = false) {
            return movePiece(pieceCoordinate.coordinateToString(), destinationCoordinate.coordinateToString(), testMove);
        }
        #endregion

        #region TURN
        public bool takeTurn(Coordinate pieceCoordinate, Coordinate destinationCoordinate) {
            return takeTurn(pieceCoordinate.coordinateToString(), destinationCoordinate.coordinateToString());
        }
        public bool takeTurn(string pieceCoordinateString, string destinationCoordinateString) {
            bool succesfulMove = movePiece(pieceCoordinateString, destinationCoordinateString);
            
            // check to make sure if the next player is in check
            if (inCheck(_currentPlayer == Color.white)) {
                if (inCheckmate(_currentPlayer == Color.white)) {
                    gameOver = true;
                    return true;
                }
                else {
                    Console.WriteLine("You are in check");
                }
            }

            return succesfulMove;

        }
        #endregion
    }
}
