using ChessCSharp;
using UnityEngine;

public class Tile : MonoBehaviour
{
    private Coordinate _coordinate;
    [SerializeField] private SpriteRenderer pieceSR;


    public void setCoordinate(int i, int j) {
        _coordinate = new Coordinate(i, j);
    }

    public Coordinate getCoordinate() {
        return new Coordinate(_coordinate.getI(), _coordinate.getJ());
    }

    public string serializeCoordinate() {
        return "(" + _coordinate.getI() + ", " + _coordinate.getJ() + ")";
    }

    public Sprite getPieceSprite() {
        return pieceSR.sprite;
    }

    public void setPieceSprite(Sprite pieceSprite) {
        pieceSR.sprite = pieceSprite;
    }

    void OnMouseDown() {
        Debug.Log("Tile (" + _coordinate.getI() + ", " +  _coordinate.getJ() + ") was clicked!");
        GameManager.attemptTileSelection(this);
    }
}
