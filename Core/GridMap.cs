using System;
using System.Collections.Generic;
using System.Text;
using DOESUE.Math;

namespace DOESUE.Core
{
    public class GridMap
    {

        private readonly Dictionary<IntVector3, HashSet<int>> _map = new();
        public void AddObject(IntVector3 pos, int objectid)
        {
            if(!_map.TryGetValue(pos, out var list))
            {
                list = new HashSet<int>();
                _map[pos] = list;
            }
            list.Add(objectid);
        }

        public IReadOnlyCollection<int>? GetObjects(IntVector3 pos)
        {
            if (_map.TryGetValue(pos, out var set))
                return set;

            return null;
        }

        public bool RemoveObject(IntVector3 pos, int objectId)
        {
            if (!_map.TryGetValue(pos, out var list))
                return false;

            bool removed = list.Remove(objectId);

            if (list.Count == 0)
                _map.Remove(pos);

            return removed;
        }

        public bool Contains(IntVector3 pos)
        {
            return _map.ContainsKey(pos);
        }

        public bool MoveObject(IntVector3 from, IntVector3 to, int objectId)
        {
            if (!RemoveObject(from, objectId))
                return false;
            
            AddObject(to, objectId);
            
            return true;
        }

        public IEnumerable<int> GetNeighbourObjects(IntVector3 pos,SpatialGrid grid)
        {
            foreach (var n in grid.GetNeighbours(pos))
            {
                var list = GetObjects(n);

                if (list == null)
                    continue;

                foreach (var id in list)
                    yield return id;
            }
        }

        public int Count => _map.Count;

    }
}
