using System.Collections.Generic;
using UnityEngine;
using static Assets.Scripts.MoveMethods;

namespace Assets.Scripts
{
    public class Rook : MonoBehaviour, IPiece
    {
        public GameObject CurrentTile { get; set; }
        public string Name { get; set; }

        static int[] strDirs = { -8, -1, 1, 8 };
       

        public void ShowOptionTiles()
        {
            HideAllTiles();
            var currTile = Utilities.GetTileIndexVBValue(CurrentTile.name);

            foreach (var d in strDirs)
            {
                ShowWayOps(currTile, d);
            }
        }


        public List<Option> GetAllLegalOptions()
        {
            var result = new List<Option>();
            foreach (var d in strDirs)
            {
                var ops = Utilities.GetWayOps(Name, CurrentTile.name, d);
                if (ops.Count > 0)
                    result.AddRange(ops);
            }
            return result;
        }

    }
}
