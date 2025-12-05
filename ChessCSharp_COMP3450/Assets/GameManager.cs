using ChessCSharp;
using ChessCSharp.Pieces;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    #region SPRITES
    [SerializeField] private Sprite[] pawnSprites = new Sprite[2];
    [SerializeField] private Sprite[] knightSprites = new Sprite[2];
    [SerializeField] private Sprite[] bishopSprites = new Sprite[2];
    [SerializeField] private Sprite[] rookSprites = new Sprite[2];
    [SerializeField] private Sprite[] queenSprites = new Sprite[2];
    [SerializeField] private Sprite[] kingSprites = new Sprite[2];
    #endregion
    #region TILES
    [SerializeField] private GameObject _whiteTile, _blackTile;
    private bool _isWhiteTileNext = true;
    #endregion

    const int SIDE_LENGTH = 8;
    private static Tile[,] _worldSpaceBoard;
    private static Board _board;
    private static bool pieceIsSelected = false, destinationIsSelected = false;
    private static Tile selectedPiece = null;
    private static Tile destination = null;

    #region "CONSTRUCTORS"
    private void Start() {
        setupPieces();
        Physics2D.queriesHitTriggers = true;
    }
    private void destroyOldBoard() {
        if (_worldSpaceBoard != null) {
            for (int i = 0; i < SIDE_LENGTH;  i++) {
                for (int j = 0; j < SIDE_LENGTH; j++) {
                    Destroy(_worldSpaceBoard[i, j].gameObject);
                }
            }
        }
    }
    private void newBoard() {
        _board = new Board();
        destroyOldBoard();
        _worldSpaceBoard = new Tile[SIDE_LENGTH, SIDE_LENGTH];
        pieceIsSelected = false;
        destinationIsSelected = false;
        for (int i = 0; i < SIDE_LENGTH; i++) {
            for (int j = 0; j < SIDE_LENGTH; j++) {
                GameObject tileObj = Instantiate(nextTileObject(), new Vector2(-3.5f + j, 3.5f - i), Quaternion.identity, null);
                Tile tile = tileObj.GetComponent<Tile>();
                tile.setCoordinate(i, j);
                _worldSpaceBoard[i, j] = tile;
            }
            nextTileObject(true);
        }
    }
    private void setupPieces() {
        newBoard();
        for (int j = 0; j < 8; j++) {
            _worldSpaceBoard[1, j].setPieceSprite(pawnSprites[1]);
            _worldSpaceBoard[6, j].setPieceSprite(pawnSprites[0]);
        }

        _worldSpaceBoard[0, 0].setPieceSprite(rookSprites[1]);
        _worldSpaceBoard[0, 7].setPieceSprite(rookSprites[1]);
        _worldSpaceBoard[7, 0].setPieceSprite(rookSprites[0]);
        _worldSpaceBoard[7, 7].setPieceSprite(rookSprites[0]);

        _worldSpaceBoard[0, 1].setPieceSprite(knightSprites[1]);
        _worldSpaceBoard[0, 6].setPieceSprite(knightSprites[1]);
        _worldSpaceBoard[7, 1].setPieceSprite(knightSprites[0]);
        _worldSpaceBoard[7, 6].setPieceSprite(knightSprites[0]);

        _worldSpaceBoard[0, 2].setPieceSprite(bishopSprites[1]);
        _worldSpaceBoard[0, 5].setPieceSprite(bishopSprites[1]);
        _worldSpaceBoard[7, 2].setPieceSprite(bishopSprites[0]);
        _worldSpaceBoard[7, 5].setPieceSprite(bishopSprites[0]);

        _worldSpaceBoard[0, 3].setPieceSprite(queenSprites[1]);
        _worldSpaceBoard[0, 4].setPieceSprite(kingSprites[1]);
        _worldSpaceBoard[7, 3].setPieceSprite(queenSprites[0]);
        _worldSpaceBoard[7, 4].setPieceSprite(kingSprites[0]);
    }
    private GameObject nextTileObject(bool skip = false) {
        GameObject tileObj;
        if (!skip) {
            tileObj = _isWhiteTileNext ? _whiteTile : _blackTile;
        }
        else tileObj = null;
        _isWhiteTileNext = !_isWhiteTileNext;
        return tileObj;
    }

    private void OnMouseDown() {
        setupPieces();
    }
    #endregion

    public static void attemptTileSelection(Tile tile) {
        if (!_board.isGameOver()) {
            if (!pieceIsSelected && _board.cloneFromIndex(tile.getCoordinate()) is not NoPiece) {
                selectedPiece = tile;
                pieceIsSelected = true;
            }
            else if (!destinationIsSelected) {
                destination = tile;
                destinationIsSelected = true;
            }

            if (pieceIsSelected && destinationIsSelected) {
                Debug.Log("selectedPiece is " + selectedPiece.serializeCoordinate() + " and the destination is " + destination.serializeCoordinate());
                if (_board.takeTurn(selectedPiece.getCoordinate(), destination.getCoordinate())) {
                    Debug.Log("Whoopee! That worked!");
                    destination.setPieceSprite(selectedPiece.getPieceSprite());
                    selectedPiece.setPieceSprite(null);
                }
                else {
                    Debug.Log("But that didn't work...");
                }
                pieceIsSelected = false;
                destinationIsSelected = false;
            }
        }
    }


}
