using MathCore;
using MathCore.Bounding.Collison;
using MathCore.Geometry3D;

namespace GeoLevelEditorCore.Models
{
    public class EditorCollisionResult : CollisionResult
    {
        public EditorCollisionResult(Vector3F contactPoint, float distance, GeoBBNode node) : base(contactPoint, distance, node)
        {

        }
    }
}
