using System.Collections.Generic;
using UnityEngine;
using static Assets.Scripts.MoveMethods;
using static Assets.Scripts.Utilities;
using static Assets.Scripts.CheckTheGame;


namespace Assets.Scripts
{
    public class Pawn : MonoBehaviour, IPiece
    {
        public GameObject CurrentTile { get; set; }
        public string Name { get; set; }
        public int Index { get; set; }

        public bool EnPassable { get; set; }

        public List<Option> GetAllLegalOptions()
        {
            var isw = Name.StartsWith("w");
            var currTile = GetTileIndexVBValue(CurrentTile.name);
            var vb = KingThreatMethods.NewVB();
            var frkt = isw ? GameManager.Instance.wKingTileIndex : GameManager.Instance.bKingTileIndex;
            var dir = isw ? -1 : 1;
            var en = dir;
            var nt1 = currTile + (8 * dir);
            var nt2 = currTile + 2 * (8 * dir);
            var ct1 = currTile + (7 * dir);
            var ct2 = currTile + (9 * dir);
            var result = new List<Option>();

            if (TileExists(nt1) && vb[nt1] == 0)
            {
                if (CanMove(currTile, nt1, frkt))
                {
                    result.Add(new Option
                    {
                        Tile1 = currTile,
                        Tile2 = nt1,
                        Piece = GetPieceVBValue(Name),
                        CapturedPiece = 0,
                        MoveType = IsInRow(nt1, 1) || IsInRow(nt1, 8) ? MoveType.PEGo : MoveType.None
                    });

                    if ((TileExists(nt2) && vb[nt2] == 0 && isw && IsInRow(nt2, 2)) || (TileExists(nt2) && vb[nt2] == 0 && isw && IsInRow(nt2, 7)))
                    {
                        if (CanMove(currTile, nt2, frkt))
                        {
                            result.Add(new Option
                            {
                                Tile1 = currTile,
                                Tile2 = nt2,
                                Piece = GetPieceVBValue(Name),
                                CapturedPiece = 0,
                                MoveType = MoveType.None
                            });
                        }
                    }
                }

            }
            if (TileExists(ct1) && vb[ct1] * en > 0)
            {
                if (CanMove(currTile, ct1, frkt))
                {
                    result.Add(new Option
                    {
                        Tile1 = currTile,
                        Tile2 = ct1,
                        Piece = GetPieceVBValue(Name),
                        CapturedPiece = vb[ct1],
                        MoveType = IsInRow(nt1, 1) || IsInRow(nt1, 8) ? MoveType.PECapture : MoveType.Capture
                    });
                }
            }

            if (TileExists(ct2) && vb[ct2] * en > 0)
            {
                if (CanMove(currTile, ct2, frkt))
                {
                    result.Add(new Option
                    {
                        Tile1 = currTile,
                        Tile2 = ct2,
                        Piece = GetPieceVBValue(Name),
                        CapturedPiece = vb[ct2],
                        MoveType = IsInRow(nt1, 1) || IsInRow(nt1, 8) ? MoveType.PECapture : MoveType.Capture
                    });
                }
            }
            if ((isw && IsInRow(currTile, 5)) || (!isw && IsInRow(currTile, 4)))
            {
                var ept1 = currTile + (9 * dir);
                var ept2 = currTile + (7 * dir);
                var epPawnTile1 = ept1 - 8 * dir;
                var epPawnTile2 = ept2 - 8 * dir;
                if (TileExists(ept1) && vb[ept1] == 0 && TilesAreAdjacent(currTile, ept1) && vb[epPawnTile1] == en && GetTile(epPawnTile1).CurrentPiece.GetComponent<Pawn>().EnPassable)
                {
                    if(CanMoveEnPassant(currTile, ept1, frkt))
                    {
                        result.Add(new Option
                        {
                            Tile1 = currTile,
                            Tile2 = ept1,
                            Piece = GetPieceVBValue(Name),
                            CapturedPiece = vb[epPawnTile1],
                            MoveType = MoveType.enPassant
                        });
                    }
                }
                if (TileExists(ept2) && vb[ept2] == 0 && TilesAreAdjacent(currTile, ept2) && vb[epPawnTile2] == en && GetTile(epPawnTile2).CurrentPiece.GetComponent<Pawn>().EnPassable)
                {
                    if (CanMoveEnPassant(currTile, ept2, frkt))
                    {
                        result.Add(new Option
                        {
                            Tile1 = currTile,
                            Tile2 = ept2,
                            Piece = GetPieceVBValue(Name),
                            CapturedPiece = vb[epPawnTile2],
                            MoveType = MoveType.enPassant
                        });
                    }
                }
            }
            return result;
        }

        public void ShowOptionTiles()
        {
            HideAllTiles();
            var isw = Name.StartsWith("w");
            var currTile = GetTileIndexVBValue(CurrentTile.name);
            var vb = KingThreatMethods.NewVB();
            var frkt = isw ? GameManager.Instance.wKingTileIndex : GameManager.Instance.bKingTileIndex;
            var dir = isw ? -1 : 1;
            var en = dir;
            var nt1 = currTile + (8 * dir);
            var nt2 = currTile + (2 * 8 * dir);
            var ct1 = currTile + (7 * dir);
            var ct2 = currTile + (9 * dir);

            if (TileExists(nt1) && vb[nt1] == 0)
            {
                Color color = Color.green;
                if (IsInRow(nt1, 1) || IsInRow(nt1, 8)) color = Color.yellow;
                ShowOpIfOK(currTile, nt1, frkt, color);

                if ((TileExists(nt2) && vb[nt2] == 0 && isw && IsInRow(currTile, 2))
                || (TileExists(nt2) && vb[nt2] == 0 && !isw && IsInRow(currTile, 7)))
                    ShowOpIfOK(currTile, nt2, frkt, color);
            }
            if (TileExists(ct1) && TilesAreAdjacent(currTile, ct1) && vb[ct1] * en > 0)
            {
                Color color = Color.red;
                if (IsInRow(ct1, 1) || IsInRow(ct1, 8)) color = Color.yellow;
                ShowOpIfOK(currTile, ct1, frkt, color);
            }
            if (TileExists(ct2) && TilesAreAdjacent(currTile, ct2) && vb[ct2] * en > 0)
            {
                Color color = Color.red;
                if (IsInRow(ct2, 1) || IsInRow(ct2, 8)) color = Color.yellow;
                ShowOpIfOK(currTile, ct2, frkt, color);
            }
            if ((isw && IsInRow(currTile, 5)) || (!isw && IsInRow(currTile, 4)))
            {
                var ept1 = currTile + (9 * dir);
                var ept2 = currTile + (7 * dir);
                var epPawnTile1 = ept1 - 8 * dir;
                var epPawnTile2 = ept2 - 8 * dir;
                if (TileExists(ept1) && vb[ept1] == 0 && TilesAreAdjacent(currTile, ept1) && vb[epPawnTile1] == en && GetTile(epPawnTile1).CurrentPiece.GetComponent<Pawn>().EnPassable)
                {
                    ShowOpIfOKEnPassant(currTile, ept1, frkt, Color.cyan);
                }
                if (TileExists(ept2) && vb[ept2] == 0 && TilesAreAdjacent(currTile, ept2) && vb[epPawnTile2] == en && GetTile(epPawnTile2).CurrentPiece.GetComponent<Pawn>().EnPassable)
                {
                    ShowOpIfOKEnPassant(currTile, ept2, frkt, Color.cyan);
                }
            }
        }
    }
}
