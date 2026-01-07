using System;
using System.Numerics;

namespace Matth.SDF
{
    public class Capsule : SDF, IRayCastable
    {
        internal Vector3 OriginA;
        internal Vector3 OriginB;
        internal float Radius;

        public Capsule(Vector3 originA, Vector3 originB, float radius)
        {
            OriginA = originA;
            OriginB = originB;
            Radius = radius;
        }

        public override float Distance(Vector3 point)
        {
            return Distance(point, OriginA, OriginB, Radius);
        }

        public static float Distance(Vector3 point, Vector3 capsuleOriginA, Vector3 capsuleOriginB, float capsuleRadius)
        {
            var pa = point - capsuleOriginA;
            var ba = capsuleOriginB - capsuleOriginA;
            var h = Math.Clamp(Vector3.Dot(pa, ba) / Vector3.Dot(ba, ba), 0f, 1f);
            return (pa - ba * h).Length() - capsuleRadius;
        }

        public int Raycast(Ray ray, out RayHitResult[] hits) => Raycast(ray.Origin, ray.Direction, out hits);

        public int Raycast(Vector3 rayOrigin, Vector3 rayDirection, out RayHitResult[] hits) => Raycast(rayOrigin, rayDirection, OriginA, OriginB, Radius, out hits);

        public static int Raycast(Vector3 rayOrigin, Vector3 rayDirection, Vector3 capsuleOriginA, Vector3 capsuleOriginB, float capsuleRadius, out RayHitResult[] hits)
        {
            // https://www.shadertoy.com/view/Xt3SzX
            // Capsule ray intersection algorithm
            // A capsule is a cylinder with hemispherical caps at each end

            var ro = rayOrigin;
            var rd = Vector3.Normalize(rayDirection);
            var pa = capsuleOriginA;
            var pb = capsuleOriginB;
            var r = Math.Abs(capsuleRadius);

            var ba = pb - pa;
            var oa = ro - pa;

            var baba = Vector3.Dot(ba, ba);
            var bard = Vector3.Dot(ba, rd);
            var baoa = Vector3.Dot(ba, oa);
            var rdoa = Vector3.Dot(rd, oa);
            var oaoa = Vector3.Dot(oa, oa);

            // Solve for intersection with infinite cylinder
            var a = baba - bard * bard;
            var b = baba * rdoa - baoa * bard;
            var c = baba * oaoa - baoa * baoa - r * r * baba;
            var del = b * b - a * c;

            // discriminant < 0 means line never hits cylinder
            if (del < 0f)
            {
                hits = Array.Empty<RayHitResult>();
                return 0;
            }

            // Calculate the nearest intersection with the infinite cylinder
            var delRoot = (float)Math.Sqrt(del);
            var t = (-b - delRoot) / a;

            // Check if this intersection point is on the cylindrical body (between the two caps)
            var y = baoa + t * bard;

            // If y is between 0 and baba, the hit is on the cylindrical body
            if (y > 0f && y < baba && t > 0f)
            {
                var hitPoint = ro + rd * t;

                // Calculate normal for cylindrical body
                // Project hit point onto capsule axis to find closest point on axis
                var axisPoint = pa + ba * (y / baba);
                var normal = Vector3.Normalize(hitPoint - axisPoint);

                var hit = new RayHitResult
                {
                    Ray = new Ray(ro, rd),
                    DistanceAlongRay = t,
                    HitType = SurfaceHitType.Enter,
                    HitPoint = hitPoint,
                    SurfaceNormal = normal
                };

                hits = new[] { hit };
                return 1;
            }

            // If not on body, check the hemispherical caps
            // Determine which cap to test (A if y<=0, B if y>=baba)
            Vector3 capCenter = y <= 0f ? pa : pb;
            var oc = ro - capCenter;

            // Solve ray-sphere intersection for the appropriate cap
            var bCap = Vector3.Dot(rd, oc);
            var cCap = Vector3.Dot(oc, oc) - r * r;
            var delCap = bCap * bCap - cCap;

            if (delCap < 0f)
            {
                hits = Array.Empty<RayHitResult>();
                return 0;
            }

            var delCapRoot = (float)Math.Sqrt(delCap);
            var tCap = -bCap - delCapRoot;

            if (tCap < 0f)
            {
                hits = Array.Empty<RayHitResult>();
                return 0;
            }

            var capHitPoint = ro + rd * tCap;

            // Calculate normal for hemispherical cap (from cap center to hit point)
            var capNormal = Vector3.Normalize(capHitPoint - capCenter);

            var capHit = new RayHitResult
            {
                Ray = new Ray(ro, rd),
                DistanceAlongRay = tCap,
                HitType = SurfaceHitType.Enter,
                HitPoint = capHitPoint,
                SurfaceNormal = capNormal
            };

            hits = new[] { capHit };
            return 1;
        }
    }
}
