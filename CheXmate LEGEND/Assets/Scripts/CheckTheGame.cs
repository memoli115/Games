using System;
using System.Collections.Generic;
using System.Linq;
using static Assets.Scripts.KingThreatMethods;

namespace Assets.Scripts
{
    public static class CheckTheGame
    {
        static int[] LDirs = { -17, -15, -10, -6, 6, 10, 15, 17 };
        static int[] strDirs = { -8, -1, 1, 8 };
        static int[] crossDirs = { -9, -7, 7, 9 };
        static int[] allDirs = { -9, -7, 7, 9, -8, -1, 1, 8 };
        public static bool AmIMate(int frkt, GameState gameState)
        {
            var vb = NewVB();
            if (gameState == GameState.WinCheckmate && !KingThreat(frkt, vb)) return false;
            if (gameState == GameState.DrawStalemate && KingThreat(frkt, vb)) return false;

            var pieceOnKingTile = vb[frkt];
            if (pieceOnKingTile == 0) return false;

            var fr = pieceOnKingTile > 0 ? 1 : -1;

            var frTiles = vb.Select((value, index) => new { value, index }).Where(x => x.value * fr > 0).Select(x => x.index).ToList();
            foreach (var frTile in frTiles)
            {
                foreach (var opTile in GetAnyOps(frTile, vb))
                {
                    if (CanMove(frTile, opTile, frkt))
                    {
                        return false;
                    }
                }
                //En Passant kontrolu
                if (vb[frTile] == fr)
                {
                    foreach (var opTile in GetEnPassantOps(frTile, vb))
                    {
                        if (CanMoveEnPassant(frTile, opTile, frkt))
                        {
                            return false;
                        }
                    }
                }
            }

            return true;
        }

        public static bool CanMove(int st, int tt, int frkt)
        {
            var vb_copy = NewVB();
            int movingPiece = vb_copy[st];
            vb_copy[tt] = movingPiece;
            vb_copy[st] = 0;
            int kingTileAfterMove = (st == frkt) ? tt : frkt;
            return !KingThreat(kingTileAfterMove, vb_copy);
        }


        public static bool CanMoveEnPassant(int st, int tt, int frkt)
        {
            var vb_copy = NewVB();
            var dir = vb_copy[st];
            vb_copy[tt] = vb_copy[st];
            vb_copy[st] = 0;
            vb_copy[tt - 8 * dir] = 0;
            return !KingThreat(frkt, vb_copy);
        }

        private static List<int> GetAnyOps(int t, List<int> vb)
        {
            var piece = vb[t];
            if (Math.Abs(piece) == 1) return GetPawnOps(t, vb);
            if (Math.Abs(piece) == 4) return GetSlidingOps(t, vb, strDirs);
            if (Math.Abs(piece) == 3) return GetSlidingOps(t, vb, crossDirs);
            if (Math.Abs(piece) == 5) return GetSlidingOps(t, vb, allDirs);
            if (Math.Abs(piece) == 6) return GetKingOps(t, vb);
            if (Math.Abs(piece) == 2) return GetKnightOps(t, vb);

            return new List<int>();
        }

        private static List<int> GetKingOps(int kt, List<int> vb)
        {
            var result = new List<int>();
            int enkt = vb[kt] > 0 ? GameManager.Instance.bKingTileIndex : GameManager.Instance.wKingTileIndex;
            int enemyKing = vb[enkt];
            var en = enemyKing / 6;

            int[] nearList = { -9, -8, -7, -1, 1, 7, 8, 9 };

            var banOpTiles = new List<int> { enkt };
            if (!Utilities.TileExists(enkt) || !Utilities.TileExists(kt)) return result;

            foreach (var dir in nearList)
            {
                var enop = enkt + dir;
                if (Utilities.TileExists(enop) && Utilities.TilesAreAdjacent(enkt, enop))
                    banOpTiles.Add(enop);
            }

            foreach (var dir in nearList)
            {
                var curop = kt + dir;
                if (Utilities.TileExists(curop) && Utilities.TilesAreAdjacent(kt, curop) && !banOpTiles.Contains(curop) && (vb[curop] * en > 0 || vb[curop] == 0))
                    result.Add(curop);

            }

            if (en < 0)
            {
                if (GameManager.Instance.wsRok && vb[61] == 0 && vb[62] == 0 && !KingThreatOnlyTile(60, en, vb) && !KingThreatOnlyTile(61, en, vb) && !KingThreatOnlyTile(62, en, vb))
                    result.Add(62);
                if (GameManager.Instance.wlRok && vb[59] == 0 && vb[58] == 0 && vb[57] == 0 && !KingThreatOnlyTile(60, en, vb) && !KingThreatOnlyTile(59, en, vb) && !KingThreatOnlyTile(58, en, vb))
                    result.Add(58);
            }
            else
            {
                if (GameManager.Instance.bsRok && vb[5] == 0 && vb[6] == 0 && !KingThreatOnlyTile(4, en, vb) && !KingThreatOnlyTile(5, en, vb) && !KingThreatOnlyTile(6, en, vb))
                    result.Add(6);
                if (GameManager.Instance.blRok && vb[1] == 0 && vb[2] == 0 && vb[3] == 0 && !KingThreatOnlyTile(4, en, vb) && !KingThreatOnlyTile(3, en, vb) && !KingThreatOnlyTile(2, en, vb))
                    result.Add(2);
            }
            return result;
        }

        private static List<int> GetEnPassantOps(int pt, List<int> vb)
        {
            var result = new List<int>();
            var isw = vb[pt] > 0;
            var dir = isw ? -1 : 1;
            var en = dir;

            if ((isw && Utilities.IsInRow(pt, 5)) || (!isw && Utilities.IsInRow(pt, 4)))
            {
                var ept1 = pt + (9 * dir);
                var ept2 = pt + (7 * dir);
                var epPawnTile1 = ept1 - 8 * dir;
                var epPawnTile2 = ept2 - 8 * dir;
                if (Utilities.TileExists(ept1) && vb[ept1] == 0 && Utilities.TilesAreAdjacent(pt, ept1) && vb[epPawnTile1] == en &&
    Utilities.GetTile(epPawnTile1).CurrentPiece != null && Utilities.GetTile(epPawnTile1).CurrentPiece.GetComponent<Pawn>().EnPassable)
                {
                    result.Add(ept1);
                }
                if (Utilities.TileExists(ept2) && vb[ept2] == 0 && Utilities.TilesAreAdjacent(pt, ept2) && vb[epPawnTile2] == en &&
    Utilities.GetTile(epPawnTile2).CurrentPiece != null && Utilities.GetTile(epPawnTile2).CurrentPiece.GetComponent<Pawn>().EnPassable)
                {
                    result.Add(ept2);
                }
            }
            return result;
        }

        private static List<int> GetPawnOps(int pt, List<int> vb)
        {
            var result = new List<int>();
            var isw = vb[pt] > 0;
            var dir = isw ? -1 : 1;
            var en = dir;
            var nt1 = pt + (8 * dir);
            var nt2 = pt + (2 * 8 * dir);
            var ct1 = pt + (7 * dir);
            var ct2 = pt + (9 * dir);

            if (Utilities.TileExists(nt1) && vb[nt1] == 0)
            {
                result.Add(nt1);

                if ((Utilities.TileExists(nt2) && vb[nt2] == 0 && isw && Utilities.IsInRow(pt, 2))
                || (Utilities.TileExists(nt2) && vb[nt2] == 0 && !isw && Utilities.IsInRow(pt, 7)))
                    result.Add(nt2);
            }
            if (Utilities.TileExists(ct1) && Utilities.TilesAreAdjacent(pt, ct1) && vb[ct1] * en > 0)
            {
                result.Add(ct1);
            }
            if (Utilities.TileExists(ct2) && Utilities.TilesAreAdjacent(pt, ct2) && vb[ct2] * en > 0)
            {
                result.Add(ct2);
            }
            return result;
        }

        private static List<int> GetKnightOps(int kt, List<int> vb)
        {
            var en = vb[kt] > 0 ? -1 : 1;
            var result = new List<int>();
            foreach (var l in LDirs)
            {
                var nt = kt + l;
                if (Utilities.TileExists(nt) && Utilities.TilesAreLForm(kt, nt) && (vb[nt] == 0 || vb[nt] * en > 0))
                    result.Add(nt);
            }
            return result;
        }

        private static List<int> GetSlidingOps(int tileIndex, List<int> board, int[] dirs)
        {
            var result = new List<int>();
            var en = board[tileIndex] > 0 ? -1 : 1;
            foreach (var dir in dirs)
            {
                var nt = tileIndex;
                if (!Utilities.TileExists(nt + dir) || !Utilities.TilesAreAdjacent(nt, nt + dir))
                {
                    continue;
                }
                nt = tileIndex + dir;
                while (Utilities.TileExists(nt))
                {
                    if (board[nt] == 0)
                    {
                        result.Add(nt);
                        if (Utilities.TileExists(nt + dir) && Utilities.TilesAreAdjacent(nt, nt + dir))
                        {
                            nt = nt + dir;
                            continue;
                        }
                        break;
                    }
                    else if (board[nt] * en > 0)
                    {
                        result.Add(nt);
                        break;
                    }
                    else
                    {
                        break;
                    }
                }
            }
            return result;
        }
    }
}