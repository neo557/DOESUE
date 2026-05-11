using DOESUE.Math;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DOESUE.Core
{
    public class TransFormWorld
    {
        private readonly ObjectRegistry _registry = new();

        private readonly GridMap gridMap = new();
        public GridMap GridMap => gridMap;

        private readonly SpatialGrid spatialGrid = new();

        public GridTransFormNode CreateObject(int id, IntVector3 position)
        {
            if (_registry.Contains(id))
            {
                throw new InvalidOperationException($"Object with id {id} already exists.");
            }

            var node = new GridTransFormNode(id);
            node.SetLocalPosition(position);

            _registry.RegisterObject( node);
            gridMap.AddObject(position, id);

            return node;
        }

        public bool RemoveObject(int id)
        {
            if (!_registry.TryGetObject(id, out var node) || node == null)
            {
                return false;
            }
            var pos = node.GetWorldPosition();

            gridMap.RemoveObject(pos, id);
            return _registry.RemoveObject(id);
        }

        public bool SetPosition(int id, IntVector3 newPos)
        {
            if (!_registry.TryGetObject(id, out var node) || node == null)
            {
                return false;
            }

            var oldPos = node.GetWorldPosition();

            if (!gridMap.MoveObject(oldPos, newPos, id))
                return false;
            node.SetLocalPosition(newPos);
            return true;
        }

        public GridTransFormNode? GetObject(int id)
        {
            if (_registry.TryGetObject(id, out var node))
                return node;

            return null;
        }

        public bool TryCreateObject(int id, IntVector3 position, out GridTransFormNode? node)
        {
            node = null;

            if(_registry.Contains(id))
            {
                return false;
            }

            var newNode = new GridTransFormNode(id);
            newNode.SetLocalPosition(position);

            _registry.RegisterObject( newNode);
            gridMap.AddObject(position, id);

            node = newNode;
            return true;
        }

        public bool IsPositionOccupied(IntVector3 pos)
        {
            var objects = gridMap.GetObjects(pos);

            if(objects == null)
                return false;

            return objects.Count > 0;
        }

        public int CountObjectsInBounds(Bounds3 bounds)
        {
            int count = 0;
            foreach (var cell in spatialGrid.GetCellsInBounds(bounds))
            {
                var objects = gridMap.GetObjects(cell);
                if (objects == null)
                    continue;
                count += objects.Count;
            }
            return count;
        }

        public bool TryMoveObject(int id,IntVector3 newPos)
        {
            if(!_registry.TryGetObject(id, out var node) || node == null)
            {
                return false;
            }
            var oldPos = node.GetWorldPosition();
            if (oldPos == newPos)
                return true;

            if (!gridMap.MoveObject(oldPos, newPos, id))
                return false;

            node.SetLocalPosition(newPos);
            return true;
            
        }



        public IEnumerable<int> GetNeighbourObjects(IntVector3 pos)
        {
            return gridMap.GetNeighbourObjects(pos, spatialGrid);
        }

        public IReadOnlyCollection<int>?  GetObjectsAtPosition(IntVector3 pos)
        {
            return gridMap.GetObjects(pos);
        }

        public IEnumerable<int> GetObjectsInRange(IntVector3 center, int range)
        {
            var bounds = new Bounds3(
                center - new IntVector3(range, range, range),
                center + new IntVector3(range, range, range)
            );

            return GetObjectsInBounds(bounds);
        }

        public IEnumerable<int> GetObjectsInBounds(Bounds3 bounds)
        {
            foreach (var cell in spatialGrid.GetCellsInBounds(bounds))
            {
                var objects = GetObjectsInCell(cell);

                foreach (var id in objects)
                    yield return id;
            }
        }

        public IEnumerable<int> GetObjectsInCell(IntVector3 pos)
        {
            var objects = gridMap.GetObjects(pos);

            if (objects == null)
                yield break;

            foreach (var id in objects)
                yield return id;

        }

        public IEnumerable<IntVector3> GetNeighbourCells(IntVector3 pos)
        {
            return spatialGrid.GetNeighbours(pos);
        }

        public IEnumerable<int> GetObjectsAround(IntVector3 pos)
        {
            var centerObjects = GetObjectsInCell(pos);

            foreach (var id in centerObjects)
                yield return id;

            foreach(var neighbour in GetNeighbourCells(pos))
            {
                var neighbourObjects = GetObjectsInCell(neighbour);
                foreach (var id in neighbourObjects)
                    yield return id;
            }
        }

        public IEnumerable<int> GetAllObjects()
        {
            foreach (var id in _registry.GetAllIds())
            {
                yield return id;
            }
        }

        public int ObjectCount => _registry.Count;

    }
    
}
