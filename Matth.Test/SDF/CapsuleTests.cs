using System.Numerics;
using Matth.SDF;

namespace Matth.Test
{
    public class CapsuleTests
    {
        private const float CapsuleRadius = 5f;
        private const float CapsuleBodyHeight = 20f;

        private readonly Capsule _capsule = new Capsule(
            originA: new Vector3(0f, -CapsuleBodyHeight / 2f, 0f),
            originB: new Vector3(0f, CapsuleBodyHeight / 2f, 0f),
            radius: CapsuleRadius);

        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Test1A() // 1a. del>0, t0>0, t1>0: ray origin outside sphere, facing toward, 2 intersects (enter and exit)
        {
            var ray = new Ray
            {
                Origin = new Vector3(0f, 0f, -CapsuleRadius*2f),
                Direction = new Vector3(0f, 0f, 1f)
            };

            var hitEnter = new RayHitResult
            {
                HitType = SurfaceHitType.Enter,
                Ray = ray,
                DistanceAlongRay = CapsuleRadius,
                HitPoint = new Vector3(0f, 0f, -CapsuleRadius),
                SurfaceNormal = -ray.Direction
            };

            var hitExit = new RayHitResult
            {
                HitType = SurfaceHitType.Exit,
                Ray = ray,
                DistanceAlongRay = CapsuleRadius*3f,
                HitPoint = new Vector3(0f, 0f, CapsuleRadius),
                SurfaceNormal = ray.Direction
            };

            var dist = _capsule.Distance(ray.Origin);
            Assert.That(dist, Is.EqualTo(CapsuleRadius));

            var nHits = _capsule.Raycast(ray, out var hits);
            Assert.That(nHits, Is.EqualTo(2));
            Assert.That(hits, Has.Length.EqualTo(nHits));

            Assert.That(hits[0], Is.EqualTo(hitEnter));
            Assert.That(hits[1], Is.EqualTo(hitExit));
        }

        [Test]
        public void Test1B() // 1b. del>0, t0<0, t1>0: ray origin inside sphere, 1 intersect (exit only)
        {
            var ray = new Ray
            {
                Origin = Vector3.Zero,
                Direction = new Vector3(0f, 0f, 1f)
            };

            var hitExit = new RayHitResult
            {
                HitType = SurfaceHitType.Exit,
                Ray = ray,
                DistanceAlongRay = CapsuleRadius,
                HitPoint = new Vector3(0f, 0f, CapsuleRadius),
                SurfaceNormal = ray.Direction
            };

            var dist = _capsule.Distance(ray.Origin);
            Assert.That(dist, Is.EqualTo(-CapsuleRadius));

            var nHits = _capsule.Raycast(ray, out var hits);
            Assert.That(nHits, Is.EqualTo(1));
            Assert.That(hits, Has.Length.EqualTo(nHits));

            Assert.That(hits[0], Is.EqualTo(hitExit));
        }

        [Test]
        public void Test1C() // 1c. del>0, t0<0, t1<0: ray origin outside sphere, facing away, 0 intersects
        {
            var ray = new Ray
            {
                Origin = new Vector3(0f, 0f, -CapsuleRadius*2f),
                Direction = new Vector3(0f, 0f, -1f)
            };

            var dist = _capsule.Distance(ray.Origin);
            Assert.That(dist, Is.EqualTo(CapsuleRadius));

            var nHits = _capsule.Raycast(ray, out var hits);
            Assert.That(nHits, Is.EqualTo(0));
            Assert.That(hits, Has.Length.EqualTo(nHits));
        }

        [Test]
        public void Test2A() // 2a. del=0, t0=t1, t0>=0: ray origin on sphere, or outside facing toward, 1 intersect (tangent)
        {
            var ray = new Ray
            {
                Origin = new Vector3(-CapsuleRadius, 0f, -CapsuleRadius),
                Direction = new Vector3(0f, 0f, 1f)
            };

            var hitTangent = new RayHitResult
            {
                HitType = SurfaceHitType.Tangent,
                Ray = ray,
                DistanceAlongRay = CapsuleRadius,
                HitPoint = new Vector3(-CapsuleRadius, 0f, 0f),
                SurfaceNormal = new Vector3(-1f, 0f, 0f)
            };

            var nHits = _capsule.Raycast(ray, out var hits);
            Assert.That(nHits, Is.EqualTo(1));
            Assert.That(hits, Has.Length.EqualTo(nHits));

            Assert.That(hits[0], Is.EqualTo(hitTangent));
        }

        [Test]
        public void Test2B() // 2b. del=0, t0=t1, t0<0: ray origin outside sphere, facing away, 0 intersects
        {
            var ray = new Ray
            {
                Origin = new Vector3(-CapsuleRadius, 0f, -CapsuleRadius),
                Direction = new Vector3(0f, 0f, -1f)
            };

            var nHits = _capsule.Raycast(ray, out var hits);
            Assert.That(nHits, Is.EqualTo(0));
            Assert.That(hits, Has.Length.EqualTo(nHits));
        }

        [Test]
        public void Test3() // 3. del<0: line and sphere never intersect, so ray can't either
        {
            var ray = new Ray
            {
                Origin = new Vector3(-CapsuleRadius*2f, 0f, -CapsuleRadius*2f),
                Direction = new Vector3(0f, 0f, 1f)
            };

            var nHits = _capsule.Raycast(ray, out var hits);
            Assert.That(nHits, Is.EqualTo(0));
            Assert.That(hits, Has.Length.EqualTo(nHits));
        }

        // ========== Capsule-Specific Tests ==========

        [Test]
        public void TestRayHitsCylindricalBody_Perpendicular()
        {
            // Ray hitting the cylindrical body from the side, perpendicular to capsule axis
            var ray = new Ray
            {
                Origin = new Vector3(-CapsuleRadius * 2f, 0f, 0f), // Outside, at middle height
                Direction = new Vector3(1f, 0f, 0f) // Shooting toward +X
            };

            var nHits = _capsule.Raycast(ray, out var hits);

            Assert.That(nHits, Is.EqualTo(1), "Should hit the cylindrical body once");
            Assert.That(hits[0].HitType, Is.EqualTo(SurfaceHitType.Enter));
            Assert.That(hits[0].DistanceAlongRay, Is.EqualTo(CapsuleRadius).Within(0.001f));

            // Hit point should be on the surface at the left side
            var expectedHitPoint = new Vector3(-CapsuleRadius, 0f, 0f);
            Assert.That(hits[0].HitPoint.X, Is.EqualTo(expectedHitPoint.X).Within(0.001f));
            Assert.That(hits[0].HitPoint.Y, Is.EqualTo(expectedHitPoint.Y).Within(0.001f));
            Assert.That(hits[0].HitPoint.Z, Is.EqualTo(expectedHitPoint.Z).Within(0.001f));

            // Normal should point outward perpendicular to the axis (toward -X)
            var expectedNormal = new Vector3(-1f, 0f, 0f);
            Assert.That(hits[0].SurfaceNormal.X, Is.EqualTo(expectedNormal.X).Within(0.001f));
            Assert.That(hits[0].SurfaceNormal.Y, Is.EqualTo(expectedNormal.Y).Within(0.001f));
            Assert.That(hits[0].SurfaceNormal.Z, Is.EqualTo(expectedNormal.Z).Within(0.001f));
        }

        [Test]
        public void TestRayHitsCylindricalBody_Angled()
        {
            // Ray hitting the cylindrical body at an angle
            var ray = new Ray
            {
                Origin = new Vector3(-CapsuleRadius * 2f, 5f, 0f), // Outside, upper-middle
                Direction = Vector3.Normalize(new Vector3(1f, 0f, 0f)) // Shooting toward +X
            };

            var nHits = _capsule.Raycast(ray, out var hits);

            Assert.That(nHits, Is.EqualTo(1), "Should hit the cylindrical body once");
            Assert.That(hits[0].HitType, Is.EqualTo(SurfaceHitType.Enter));

            // Hit point should be on the cylindrical surface
            var hitPoint = hits[0].HitPoint;
            var distanceFromAxis = new Vector2(hitPoint.X, hitPoint.Z).Length();
            Assert.That(distanceFromAxis, Is.EqualTo(CapsuleRadius).Within(0.001f));

            // Y coordinate should be unchanged (5f)
            Assert.That(hitPoint.Y, Is.EqualTo(5f).Within(0.001f));

            // Normal should be perpendicular to Y axis
            Assert.That(hits[0].SurfaceNormal.Y, Is.EqualTo(0f).Within(0.001f));
        }

        [Test]
        public void TestRayHitsTopHemisphere()
        {
            // Ray hitting the top hemisphere (above originB)
            var ray = new Ray
            {
                Origin = new Vector3(0f, CapsuleBodyHeight / 2f + CapsuleRadius * 2f, 0f), // Above top cap
                Direction = new Vector3(0f, -1f, 0f) // Shooting downward
            };

            var nHits = _capsule.Raycast(ray, out var hits);

            Assert.That(nHits, Is.EqualTo(1), "Should hit the top hemisphere");
            Assert.That(hits[0].HitType, Is.EqualTo(SurfaceHitType.Enter));

            // Hit point should be at the very top of the capsule
            var expectedHitPoint = new Vector3(0f, CapsuleBodyHeight / 2f + CapsuleRadius, 0f);
            Assert.That(hits[0].HitPoint.X, Is.EqualTo(expectedHitPoint.X).Within(0.001f));
            Assert.That(hits[0].HitPoint.Y, Is.EqualTo(expectedHitPoint.Y).Within(0.001f));
            Assert.That(hits[0].HitPoint.Z, Is.EqualTo(expectedHitPoint.Z).Within(0.001f));

            // Normal should point straight up
            var expectedNormal = new Vector3(0f, 1f, 0f);
            Assert.That(hits[0].SurfaceNormal.X, Is.EqualTo(expectedNormal.X).Within(0.001f));
            Assert.That(hits[0].SurfaceNormal.Y, Is.EqualTo(expectedNormal.Y).Within(0.001f));
            Assert.That(hits[0].SurfaceNormal.Z, Is.EqualTo(expectedNormal.Z).Within(0.001f));
        }

        [Test]
        public void TestRayHitsTopHemisphere_Angled()
        {
            // Ray hitting the top hemisphere at an angle
            var ray = new Ray
            {
                Origin = new Vector3(-CapsuleRadius * 2f, CapsuleBodyHeight / 2f + CapsuleRadius, 0f),
                Direction = Vector3.Normalize(new Vector3(1f, 0f, 0f))
            };

            var nHits = _capsule.Raycast(ray, out var hits);

            Assert.That(nHits, Is.EqualTo(1), "Should hit the top hemisphere");

            // Verify the hit point is on the surface
            var topCapCenter = new Vector3(0f, CapsuleBodyHeight / 2f, 0f);
            var distanceFromTopCenter = (hits[0].HitPoint - topCapCenter).Length();
            Assert.That(distanceFromTopCenter, Is.EqualTo(CapsuleRadius).Within(0.001f));

            // Verify normal points away from top cap center
            var expectedNormal = Vector3.Normalize(hits[0].HitPoint - topCapCenter);
            Assert.That(hits[0].SurfaceNormal.X, Is.EqualTo(expectedNormal.X).Within(0.001f));
            Assert.That(hits[0].SurfaceNormal.Y, Is.EqualTo(expectedNormal.Y).Within(0.001f));
            Assert.That(hits[0].SurfaceNormal.Z, Is.EqualTo(expectedNormal.Z).Within(0.001f));
        }

        [Test]
        public void TestRayHitsBottomHemisphere()
        {
            // Ray hitting the bottom hemisphere (below originA)
            var ray = new Ray
            {
                Origin = new Vector3(0f, -CapsuleBodyHeight / 2f - CapsuleRadius * 2f, 0f), // Below bottom cap
                Direction = new Vector3(0f, 1f, 0f) // Shooting upward
            };

            var nHits = _capsule.Raycast(ray, out var hits);

            Assert.That(nHits, Is.EqualTo(1), "Should hit the bottom hemisphere");
            Assert.That(hits[0].HitType, Is.EqualTo(SurfaceHitType.Enter));

            // Hit point should be at the very bottom of the capsule
            var expectedHitPoint = new Vector3(0f, -CapsuleBodyHeight / 2f - CapsuleRadius, 0f);
            Assert.That(hits[0].HitPoint.X, Is.EqualTo(expectedHitPoint.X).Within(0.001f));
            Assert.That(hits[0].HitPoint.Y, Is.EqualTo(expectedHitPoint.Y).Within(0.001f));
            Assert.That(hits[0].HitPoint.Z, Is.EqualTo(expectedHitPoint.Z).Within(0.001f));

            // Normal should point straight down
            var expectedNormal = new Vector3(0f, -1f, 0f);
            Assert.That(hits[0].SurfaceNormal.X, Is.EqualTo(expectedNormal.X).Within(0.001f));
            Assert.That(hits[0].SurfaceNormal.Y, Is.EqualTo(expectedNormal.Y).Within(0.001f));
            Assert.That(hits[0].SurfaceNormal.Z, Is.EqualTo(expectedNormal.Z).Within(0.001f));
        }

        [Test]
        public void TestRayHitsBottomHemisphere_Angled()
        {
            // Ray hitting the bottom hemisphere at an angle
            var ray = new Ray
            {
                Origin = new Vector3(CapsuleRadius * 2f, -CapsuleBodyHeight / 2f - CapsuleRadius, 0f),
                Direction = Vector3.Normalize(new Vector3(-1f, 0f, 0f))
            };

            var nHits = _capsule.Raycast(ray, out var hits);

            Assert.That(nHits, Is.EqualTo(1), "Should hit the bottom hemisphere");

            // Verify the hit point is on the surface
            var bottomCapCenter = new Vector3(0f, -CapsuleBodyHeight / 2f, 0f);
            var distanceFromBottomCenter = (hits[0].HitPoint - bottomCapCenter).Length();
            Assert.That(distanceFromBottomCenter, Is.EqualTo(CapsuleRadius).Within(0.001f));

            // Verify normal points away from bottom cap center
            var expectedNormal = Vector3.Normalize(hits[0].HitPoint - bottomCapCenter);
            Assert.That(hits[0].SurfaceNormal.X, Is.EqualTo(expectedNormal.X).Within(0.001f));
            Assert.That(hits[0].SurfaceNormal.Y, Is.EqualTo(expectedNormal.Y).Within(0.001f));
            Assert.That(hits[0].SurfaceNormal.Z, Is.EqualTo(expectedNormal.Z).Within(0.001f));
        }

        [Test]
        public void TestRayAtBodyCapBoundary_NearTop()
        {
            // Ray hitting near the boundary between body and top cap
            // This is at Y = CapsuleBodyHeight/2 = 10
            var ray = new Ray
            {
                Origin = new Vector3(-CapsuleRadius * 2f, CapsuleBodyHeight / 2f, 0f),
                Direction = new Vector3(1f, 0f, 0f)
            };

            var nHits = _capsule.Raycast(ray, out var hits);

            Assert.That(nHits, Is.EqualTo(1), "Should hit at boundary");

            // Verify hit point is approximately at the boundary height
            Assert.That(hits[0].HitPoint.Y, Is.EqualTo(CapsuleBodyHeight / 2f).Within(0.01f));

            // Verify distance from axis is correct
            var distanceFromAxis = new Vector2(hits[0].HitPoint.X, hits[0].HitPoint.Z).Length();
            Assert.That(distanceFromAxis, Is.EqualTo(CapsuleRadius).Within(0.001f));
        }

        [Test]
        public void TestRayAtBodyCapBoundary_NearBottom()
        {
            // Ray hitting near the boundary between body and bottom cap
            // This is at Y = -CapsuleBodyHeight/2 = -10
            var ray = new Ray
            {
                Origin = new Vector3(CapsuleRadius * 2f, -CapsuleBodyHeight / 2f, 0f),
                Direction = new Vector3(-1f, 0f, 0f)
            };

            var nHits = _capsule.Raycast(ray, out var hits);

            Assert.That(nHits, Is.EqualTo(1), "Should hit at boundary");

            // Verify hit point is approximately at the boundary height
            Assert.That(hits[0].HitPoint.Y, Is.EqualTo(-CapsuleBodyHeight / 2f).Within(0.01f));

            // Verify distance from axis is correct
            var distanceFromAxis = new Vector2(hits[0].HitPoint.X, hits[0].HitPoint.Z).Length();
            Assert.That(distanceFromAxis, Is.EqualTo(CapsuleRadius).Within(0.001f));
        }

        [Test]
        public void TestRayMissesCapsule_PassesAbove()
        {
            // Ray that passes above the entire capsule
            var ray = new Ray
            {
                Origin = new Vector3(-CapsuleRadius * 2f, CapsuleBodyHeight / 2f + CapsuleRadius + 1f, 0f),
                Direction = new Vector3(1f, 0f, 0f)
            };

            var nHits = _capsule.Raycast(ray, out var hits);
            Assert.That(nHits, Is.EqualTo(0), "Should miss the capsule entirely");
        }

        [Test]
        public void TestRayMissesCapsule_PassesBelow()
        {
            // Ray that passes below the entire capsule
            var ray = new Ray
            {
                Origin = new Vector3(-CapsuleRadius * 2f, -CapsuleBodyHeight / 2f - CapsuleRadius - 1f, 0f),
                Direction = new Vector3(1f, 0f, 0f)
            };

            var nHits = _capsule.Raycast(ray, out var hits);
            Assert.That(nHits, Is.EqualTo(0), "Should miss the capsule entirely");
        }
    }
}
