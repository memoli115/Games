using System.Collections.Generic;

namespace Assets.Scripts
{
    public static class KingThreatMethods
    {
        static List<int> vb;
        static int[] LDirs = { -17, -15, -10, -6, 6, 10, 15, 17 };
        static int[] strDirs = { -8, -1, 1, 8 };
        static int[] crossDirs = { -9, -7, 7, 9 };
        public static bool KingThreat(int frkt, List<int> vb_getted)
        {
            vb = vb_getted;
            var en = vb_getted[frkt] > 0 ? -1 : 1;
            foreach (var straight in strDirs)
                if (WayCheckForKingThreat(frkt, straight, 4, 5, en)) return true;
            foreach (var cross in crossDirs)
                if (WayCheckForKingThreat(frkt, cross, 3, 5, en)) return true;
            foreach (var l in LDirs)
                if (KnightCheckForKingThreat(frkt, l, en)) return true;
            if (PawnCheckForKingThreat(frkt, en)) return true;

            return false;
        }

        public static bool KingThreatOnlyTile(int tile, int en, List<int> vb_getted)
        {
            vb = vb_getted;

            foreach (var straight in strDirs)
                if (WayCheckForKingThreat(tile, straight, 4, 5, en)) return true;
            foreach (var cross in crossDirs)
                if (WayCheckForKingThreat(tile, cross, 3, 5, en)) return true;
            foreach (var l in LDirs)
                if (KnightCheckForKingThreat(tile, l, en)) return true;
            if (PawnCheckForKingThreat(tile, en)) return true;

            return false;

        }


        private static bool PawnCheckForKingThreat(int ktIndex, int en)
        {
            var pt1 = ktIndex + (7 * en);
            var pt2 = ktIndex + (9 * en);
            if ((Utilities.TileExists(pt1) && Utilities.TilesAreAdjacent(ktIndex, pt1) && vb[pt1] == en)
                || (Utilities.TileExists(pt2) && Utilities.TilesAreAdjacent(ktIndex, pt2) && vb[pt2] == en))
            {
                return true;
            }
            else return false;
        }

        private static bool KnightCheckForKingThreat(int ktIndex, int inc, int en)
        {
            var enKnight = en * 2;
            var knightIndex = ktIndex + inc;
            if (Utilities.TileExists(knightIndex) && Utilities.TilesAreLForm(ktIndex, knightIndex) && vb[knightIndex] == enKnight)
            {
                return true;
            }
            else return false;
        }

        private static bool WayCheckForKingThreat(int ktIndex, int inc, int type1, int type2, int en)
        {
            var enPiece1 = type1 * en;
            var enPiece2 = type2 * en;
            var ntIndex = ktIndex;
            if (!Utilities.TileExists(ntIndex + inc) || !Utilities.TilesAreAdjacent(ntIndex, ntIndex + inc))
            {
                return false;
            }
            ntIndex = ktIndex + inc;

            while (Utilities.TileExists(ntIndex))
            {
                if (vb[ntIndex] == enPiece1 || vb[ntIndex] == enPiece2)
                {
                    return true;
                }
                else if (vb[ntIndex] == 0)
                {
                    if (Utilities.TileExists(ntIndex + inc) && Utilities.TilesAreAdjacent(ntIndex, ntIndex + inc))
                    {
                        ntIndex = ntIndex + inc;
                        continue;
                    }
                    break;

                }
                break;
            }
            return false;
        }
        public static List<int> NewVB() => new(GameManager.Instance.VB);

    }

}
