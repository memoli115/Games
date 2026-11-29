using System.Collections.Generic;
using UnityEngine;
using static Assets.Scripts.KingThreatMethods;
using static Assets.Scripts.MoveMethods;

namespace Assets.Scripts
{
    public class King : MonoBehaviour, IPiece
    {
        public GameObject CurrentTile { get; set; }
        public string Name { get; set; }

        int[] allDir = { -9, -8, -7, -1, 1, 7, 8, 9 };
        public List<Option> GetAllLegalOptions()
        {
            var isw = Name.StartsWith("w");
            var currTile = isw ? GameManager.Instance.wKingTileIndex : GameManager.Instance.bKingTileIndex;
            var vb = NewVB();
            var enkt = isw ? GameManager.Instance.bKingTileIndex : GameManager.Instance.wKingTileIndex;
            var en = isw ? -1 : 1;
            var result = new List<Option>();

            var banOpTiles = new List<int> { enkt};
            List<int> opTiles = new();
            if (!Utilities.TileExists(enkt) || !Utilities.TileExists(currTile)) return result;

            foreach (var dir in allDir)
            {
                var enop = enkt + dir;
                if (Utilities.TileExists(enop) && Utilities.TilesAreAdjacent(enkt, enop))
                    banOpTiles.Add(enop);
            }

            foreach (var dir in allDir)
            {
                var curop = currTile + dir;
                if (Utilities.TileExists(curop) && Utilities.TilesAreAdjacent(currTile, curop) && !banOpTiles.Contains(curop))
                    opTiles.Add(curop);

            }

            foreach (var op in opTiles)
            {
                if (CheckTheGame.CanMove(currTile, op, currTile))
                {
                    if (vb[op] == 0)
                    {

                        result.Add(new Option
                        {
                            Piece = Utilities.GetPieceVBValue(Name),
                            CapturedPiece = 0,
                            Tile1 = currTile,
                            Tile2 = op,
                            MoveType = MoveType.None
                        });
                    }
                    else if (vb[op] * en > 0)
                    {
                        result.Add(new Option
                        {
                            Piece = Utilities.GetPieceVBValue(Name),
                            CapturedPiece = vb[op],
                            Tile1 = currTile,
                            Tile2 = op,
                            MoveType = MoveType.Capture
                        });
                    }
                }
            }

            if (isw)
            {
                // Kısa rok (e1 -> g1)
                if (GameManager.Instance.wsRok && vb[61] == 0 && vb[62] == 0 && !KingThreatOnlyTile(60, en, vb) && !KingThreatOnlyTile(61, en, vb) && !KingThreatOnlyTile(62, en, vb))
                {
                    result.Add(new Option
                    {
                        Piece = Utilities.GetPieceVBValue(Name),
                        CapturedPiece = 0,
                        Tile1 = currTile,
                        Tile2 = 62,
                        MoveType = MoveType.wsRok
                    });
                }

                // Uzun rok (e1 -> c1)
                if (GameManager.Instance.wlRok && vb[59] == 0 && vb[58] == 0 && vb[57] == 0 && !KingThreatOnlyTile(60, en, vb) && !KingThreatOnlyTile(59, en, vb) && !KingThreatOnlyTile(58, en, vb))
                {
                    result.Add(new Option
                    {
                        Piece = Utilities.GetPieceVBValue(Name),
                        CapturedPiece = 0,
                        Tile1 = currTile,
                        Tile2 = 58,
                        MoveType = MoveType.wlRok
                    });
                }
            }
            else
            {
                if (GameManager.Instance.bsRok && vb[5] == 0 && vb[6] == 0 && !KingThreatOnlyTile(4, en, vb) && !KingThreatOnlyTile(5, en, vb) && !KingThreatOnlyTile(6, en, vb))
                {
                    result.Add(new Option
                    {
                        Piece = Utilities.GetPieceVBValue(Name),
                        CapturedPiece = 0,
                        Tile1 = currTile,
                        Tile2 = 6,
                        MoveType = MoveType.bsRok
                    });
                }

                if (GameManager.Instance.blRok && vb[1] == 0 && vb[2] == 0 && vb[3] == 0 && !KingThreatOnlyTile(4, en, vb) && !KingThreatOnlyTile(3, en, vb) && !KingThreatOnlyTile(2, en, vb))
                {
                    result.Add(new Option
                    {
                        Piece = Utilities.GetPieceVBValue(Name),
                        CapturedPiece = 0,
                        Tile1 = currTile,
                        Tile2 = 2,
                        MoveType = MoveType.blRok
                    });
                }
            }
            return result;
        }

        public void ShowOptionTiles()
        {
            HideAllTiles();
            var isw = Name.StartsWith("w");
            var currTile = isw ? GameManager.Instance.wKingTileIndex : GameManager.Instance.bKingTileIndex;
            var vb = NewVB();
            var enkt = isw ? GameManager.Instance.bKingTileIndex : GameManager.Instance.wKingTileIndex;
            var en = isw ? -1 : 1;

            var banOpTiles = new List<int> { enkt };
            List<int> opTiles = new();
            if (!Utilities.TileExists(enkt) || !Utilities.TileExists(currTile)) return;

            foreach (var dir in allDir)
            {
                var enop = enkt + dir;
                if (Utilities.TileExists(enop) && Utilities.TilesAreAdjacent(enkt, enop))
                    banOpTiles.Add(enop);
            }

            foreach (var dir in allDir)
            {
                var curop = currTile + dir;
                if (Utilities.TileExists(curop) && Utilities.TilesAreAdjacent(currTile, curop) && !banOpTiles.Contains(curop))
                    opTiles.Add(curop);

            }

            foreach (var op in opTiles)
            {
                if (vb[op] * en > 0) ShowOpIfOK(currTile, op, currTile, Color.red);
                else if (vb[op] == 0) ShowOpIfOK(currTile, op, currTile, Color.green);
            }

            if (isw)
            {
                // Kısa rok (e1 -> g1)
                if (GameManager.Instance.wsRok && vb[61] == 0 && vb[62] == 0 && !KingThreatOnlyTile(60, en, vb) && !KingThreatOnlyTile(61, en, vb) && !KingThreatOnlyTile(62, en, vb))
                    Utilities.GetTile(62).Show(Color.blue);

                // Uzun rok (e1 -> c1)
                if (GameManager.Instance.wlRok && vb[59] == 0 && vb[58] == 0 && vb[57] == 0 && !KingThreatOnlyTile(60, en, vb) && !KingThreatOnlyTile(59, en, vb) && !KingThreatOnlyTile(58, en, vb))
                    Utilities.GetTile(58).Show(Color.blue);
            }
            else
            {
                if (GameManager.Instance.bsRok && vb[5] == 0 && vb[6] == 0 && !KingThreatOnlyTile(4, en, vb) && !KingThreatOnlyTile(5, en, vb) && !KingThreatOnlyTile(6, en, vb))
                    Utilities.GetTile(6).Show(Color.blue);

                if (GameManager.Instance.blRok && vb[1] == 0 && vb[2] == 0 && vb[3] == 0 && !KingThreatOnlyTile(4, en, vb) && !KingThreatOnlyTile(3, en, vb) && !KingThreatOnlyTile(2, en, vb))
                    Utilities.GetTile(2).Show(Color.blue);
            }
        }

    }
}
