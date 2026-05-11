using System;
using System.Collections.Generic;
using System.Text;

namespace DOESUE.Core
{
    public class ObjectRegistry
    {
        private readonly Dictionary<int, GridTransFormNode>_objects = new();

        public void RegisterObject(GridTransFormNode node)
        {
            _objects[node.Id] = node;
        }

        public bool TryGetObject(int id, out GridTransFormNode? node)
        {
            return _objects.TryGetValue(id, out node);
        }

        public bool RemoveObject(int id)
        {
            return _objects.Remove(id);
        }

        public bool Contains(int id)
        {
            return _objects.ContainsKey(id);
        }

        public IEnumerable<GridTransFormNode> GetAllObjects()
        {
            return _objects.Values;
        }

        public IEnumerable<int> GetAllIds()
        {
            return _objects.Keys;
        }

        public int Count => _objects.Count;
    }
}
