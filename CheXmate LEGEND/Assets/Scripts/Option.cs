using System.Collections.Generic;

namespace Assets.Scripts
{
    public struct Option
    {
        public int Tile1 { get; set; }
        public int Tile2 { get; set; }
        public int Piece { get; set; }
        public int CapturedPiece { get; set; }
        public MoveType MoveType { get; set; }
        public int Score { get; set; }
    }
    public struct Board
    {
        public List<int> VB { get; set; }
        public bool WhiteToMove { get; set; }
        public bool wsRok { get; set; }
        public bool wlRok { get; set; }
        public bool bsRok { get; set; }
        public bool blRok { get; set; }
        public int wKingTileIndex { get; set; }
        public int bKingTileIndex { get; set; }
    }
    public struct UndoInfo
    {
        public bool enPassant { get; set; }
        public int move50counter { get; set; }
        public int CapturedPiece { get; set; }
        public bool wsRok { get; set; }
        public bool wlRok { get; set; }
        public bool bsRok { get; set; }
        public bool blRok { get; set; }
        public int wKingTileIndex { get; set; }
        public int bKingTileIndex { get; set; }
    }
}
