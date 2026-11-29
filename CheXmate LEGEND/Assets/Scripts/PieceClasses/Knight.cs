using System.Collections.Generic;
using UnityEngine;
using static Assets.Scripts.MoveMethods;

namespace Assets.Scripts
{
    public class Knight : MonoBehaviour, IPiece
    {
        public GameObject CurrentTile { get; set; }
        public string Name { get; set; }
        static int[] LDirs = { -17, -15, -10, -6, 6, 10, 15, 17 };
        public List<Option> GetAllLegalOptions()
        {
            var result = new List<Option>();
            foreach (var l in LDirs)
            {
                var point = GetPointOp(l);
                if (point.Piece != 0) result.Add(point);//null kontrolü yapamayınca condition böyle oldu :)
            }
            return result;
        }


        public void ShowOptionTiles()
        {
            HideAllTiles();
            var currTile = Utilities.GetTileIndexVBValue(CurrentTile.name);
            foreach (var l in LDirs)
            {
                ShowLOp(currTile, l);
            }
        }

        private Option GetPointOp(int inc)
        {
            int currT = Utilities.GetTileIndexVBValue(CurrentTile.name);
            var vbCopy = KingThreatMethods.NewVB();
            
            var isw = Name.StartsWith("w");
            var frkt = isw ? GameManager.Instance.wKingTileIndex : GameManager.Instance.bKingTileIndex;
            var en = isw ? -1 : 1;
            
            var nt = currT + inc;
            if (Utilities.TileExists(nt) && Utilities.TilesAreLForm(currT,nt))
            {
                if (CheckTheGame.CanMove(currT, nt, frkt))
                {
                    if (vbCopy[nt] == 0)
                    {
                        return new Option
                        {
                            Piece = Utilities.GetPieceVBValue(Name),
                            CapturedPiece = 0,
                            MoveType = MoveType.None,
                            Tile1 = currT,
                            Tile2 = nt
                        };
                    }
                    else if (vbCopy[nt] * en > 0)
                    {
                        return new Option
                        {
                            Piece = Utilities.GetPieceVBValue(Name),
                            CapturedPiece = vbCopy[nt],
                            MoveType = MoveType.Capture,
                            Tile1 = currT,
                            Tile2 = nt
                        };
                    }
                }
            }
            return new Option();
        }
    }
}
