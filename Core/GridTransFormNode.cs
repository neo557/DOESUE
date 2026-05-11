using System;
using System.Collections.Generic;
using System.Text;
using DOESUE.Math;

namespace DOESUE.Core
{
    public class GridTransFormNode
    {
        public int Id { get; }
        public GridTransFormNode? Parent { get; private set; }
        public List<GridTransFormNode> Children { get; } = new();

        public IntVector3 LocalPosition { get; private set; }

        public GridTransFormNode(int id)
        {
            Id = id;
            LocalPosition = IntVector3.Zero;
        }

        public void SetParent(GridTransFormNode? parent)
        {
            if(parent == this)
            {
                throw new InvalidOperationException("Cannot set self as parent");
            }

            if (parent != null && IsDescendant(parent))
                throw new InvalidOperationException("Cycle detected");
            Parent?.Children.Remove(this);
            Parent = parent;
            Parent?.Children.Add(this);
        }

        public void SetLocalPosition(IntVector3 position)
        {
            LocalPosition = position;
        }

        public IntVector3 GetWorldPosition()
        {
            if (Parent == null)
            {
                return LocalPosition;
            }

            return Parent.GetWorldPosition() + LocalPosition;
        }

        private bool IsDescendant(GridTransFormNode node)
        {
            var current = node;

            while(current != null)
            {
                if(current == this)
                    return true;

                current = current.Parent;
            }

            return false;
        }
    }
}
