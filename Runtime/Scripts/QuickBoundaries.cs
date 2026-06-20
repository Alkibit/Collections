using System;
using UnityEngine;
#if ODIN_INSPECTOR
using Sirenix.OdinInspector;
#endif

namespace Alkibit.Collections
{
    /// <summary>
    /// A useful class to determine quicjkly the boundaries and look into if a point is inside it.
    /// </summary>
    public static class QuickBoundaries
    {
        [Serializable]
        public struct BoxBoundary
        {
            public Vector3 size;
        }

        [Serializable]
        public struct SphereBoundary
        {
            public float radius;
        }
#if ODIN_INSPECTOR
        [HideLabel]
        [BoxGroup("Boundary")]
#endif

        [Serializable]
        public struct Boundary
        {
            /// <summary>
            /// The type of the boundary, either box, sphere or none.
            /// </summary>
            public enum BoundaryType
            {
                None,
                Box,
                Sphere,
            }
#if ODIN_INSPECTOR
            [ShowIf("type", BoundaryType.Box)]
            [HideLabel]
#endif
            public BoxBoundary box;
#if ODIN_INSPECTOR
            [ShowIf("type", BoundaryType.Sphere)]
            [HideLabel]
#endif
            public SphereBoundary sphere;
            public BoundaryType type;
        }

        /// <summary>
        /// Gets a boundary and a point position and checks if the point is inside the boundary.
        /// </summary>
        /// <param name="position">The position of the boundary</param>
        /// <param name="point">The point to check</param>
        /// <param name="boundary">The boundary to check against</param>
        /// <returns>true if the point is inside the boundary; otherwise, false</returns>
        public static bool IsInsideBoundary(Vector3 position, Vector3 point, Boundary boundary)
        {
            switch (boundary.type)
            {
                case Boundary.BoundaryType.Box:
                    return IsInsideBox(position, point, boundary.box);
                case Boundary.BoundaryType.Sphere:
                    return IsInsideSphere(position, point, boundary.sphere);
                case Boundary.BoundaryType.None:
                    return false;
                default:
                    break;
            }
            return false;
        }

        private static bool IsInsideBox(Vector3 boxPosition, Vector3 point, BoxBoundary box)
        {
            float halfX = box.size.x * 0.5f;
            float halfY = box.size.y * 0.5f;
            float halfZ = box.size.z * 0.5f;

            return point.x >= boxPosition.x - halfX && point.x <= boxPosition.x + halfX &&
                   point.y >= boxPosition.y - halfY && point.y <= boxPosition.y + halfY &&
                   point.z >= boxPosition.z - halfZ && point.z <= boxPosition.z + halfZ;
        }


        private static bool IsInsideSphere(Vector3 spherePosition, Vector3 point, SphereBoundary circle)
        {
            return (spherePosition - point).sqrMagnitude <= circle.radius * circle.radius;
        }

        private static void DrawBoxGizmos(BoxBoundary box, Vector3 position) =>
            Gizmos.DrawWireCube(position, box.size);

        private static void DrawSphereGizmos(SphereBoundary sphere, Vector3 position) =>
            Gizmos.DrawWireSphere(position, sphere.radius);

        /// <summary>
        /// Draws gizmos for the boundary, useful for debugging purposes.
        /// </summary>
        /// <param name="boundary">The boundary for which to draw gizmos</param>
        /// <param name="position">The position of the boundary</param>
        public static void DrawGizmos(Boundary boundary, Vector3 position)
        {
            switch (boundary.type)
            {
                case Boundary.BoundaryType.Box:
                    DrawBoxGizmos(boundary.box, position); break;
                case Boundary.BoundaryType.Sphere:
                    DrawSphereGizmos(boundary.sphere, position); break;
            }
        }
    }
}
