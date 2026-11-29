using System;
using UnityEngine;

namespace Assets.Scripts
{
    public static class MoveMethods
    {

        public static string GetNextTile(char x, char y, int nx, int ny)
        {
            char newX = (char)(x + nx);
            char newY = (char)(y + ny);
            if (newX < 'a' || newX > 'h' || newY < '1' || newY > '8')
                return "";
            return $"{newX}{newY}";
        }
        public static void ShowOpIfOK(int currT, int nextT, int frkt, Color color)
        {
            if (CheckTheGame.CanMove(currT, nextT, frkt))
                Utilities.GetTile(nextT).Show(color);
        }
        public static void ShowOpIfOKEnPassant(int currT, int nextT, int frkt, Color color)
        {
            if (CheckTheGame.CanMoveEnPassant(currT, nextT, frkt))
                Utilities.GetTile(nextT).Show(color);
        }
        public static void ShowLOp(int currT, int inc)//for only knight!!!
        {
            var vbCopy = KingThreatMethods.NewVB();
            var nt = currT + inc;
            var piece = vbCopy[currT];
            var frkt = piece > 0 ? GameManager.Instance.wKingTileIndex : GameManager.Instance.bKingTileIndex;
            var en = piece > 0 ? -1 : 1;
            if (Utilities.TileExists(nt) && Utilities.TilesAreLForm(currT, nt))
            {
                if (vbCopy[nt] == 0) ShowOpIfOK(currT, nt, frkt, Color.green);
                else if (vbCopy[nt] * en > 0) ShowOpIfOK(currT, nt, frkt, Color.red);
            }
        }
        public static void ShowWayOps(int currT, int inc)
        {
            var vbCopy = KingThreatMethods.NewVB();
            
            var piece = vbCopy[currT];
            var frkt = piece > 0 ? GameManager.Instance.wKingTileIndex : GameManager.Instance.bKingTileIndex;
            var en = piece > 0 ? -1 : 1;
            var nt = currT;
            if (!Utilities.TileExists(nt + inc) || !Utilities.TilesAreAdjacent(nt, nt + inc))
            {
                return;
            }
            nt = currT + inc;
            while (Utilities.TileExists(nt))
            {
                if (vbCopy[nt] == 0)
                {
                    ShowOpIfOK(currT, nt, frkt, Color.green);
                    if (Utilities.TileExists(nt + inc) && Utilities.TilesAreAdjacent(nt, nt + inc))
                    {
                        nt = nt + inc;
                        continue;
                    }

                    break;
                }
                else if (vbCopy[nt] * en > 0)
                {
                    ShowOpIfOK(currT, nt, frkt, Color.red);

                    break;
                }
                break;
            }
        }


        public static void HideAllTiles()
        {
            foreach (var tile in GameManager.Instance.TilesDic)
            {
                tile.GetComponent<Tile>().Hide();
            }
        }
    }
}
