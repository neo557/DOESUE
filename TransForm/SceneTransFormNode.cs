using DOESUE.Math;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace DOESUE.TransForm
{
    public class SceneTransFormNode
    {
        public int Id { get; }
        public SceneTransFormNode? Parent { get; private set; }
        public readonly List<SceneTransFormNode> _children
            = new List<SceneTransFormNode>();

        public IReadOnlyList<SceneTransFormNode> Children => _children;

        // LocalPositionの参照
        public DoubleVector3 LocalPosition;

        public Quaternion LocalRotation;

        public DoubleVector3 LocalScale;

        // WorldPositionの参照
        public DoubleVector3 _worldPosition;

        public Quaternion _worldRotation;

        public DoubleVector3 _worldScale;

        //Dirty Scale
        public bool _dirty = true;


        public SceneTransFormNode(int id)
        {
            Id = id;
            LocalPosition = DoubleVector3.Zero;
            LocalRotation = Quaternion.Identity;
            LocalScale = new DoubleVector3(1, 1, 1);
        }

        public void SetParent(SceneTransFormNode? parent)
        {
            Parent?._children.Remove(this);
            Parent = parent;
            Parent?._children.Add(this);

            MarkDirty();
        }

        public DoubleVector3 GetWorldPosition()
        {
            UpdateWorldTransForm();
            return _worldPosition;
        }

        private void MarkDirty()
        {
            if (_dirty) return;

            _dirty = true;
            foreach (var child in _children)
            {
                child.MarkDirty();
            }

        }

        public void SetLocalPosition(DoubleVector3 position)
        {
            LocalPosition = position;
            MarkDirty();
        }

        public void UpdateWorldTransForm()
        {
            if(! _dirty) return;

            if (Parent == null)
            {
                _worldPosition = LocalPosition;
                _worldRotation = LocalRotation;
                _worldScale = LocalScale;
            }
            else
            {
                Parent.UpdateWorldTransForm();
                _worldPosition = Parent._worldPosition + LocalPosition;
                _worldRotation = Parent._worldRotation * LocalRotation;
                _worldScale = new DoubleVector3(
                    Parent._worldScale.X * LocalScale.X,
                    Parent._worldScale.Y * LocalScale.Y,
                    Parent._worldScale.Z * LocalScale.Z
                    );
            }

               _dirty = false;

        }

    }
}
