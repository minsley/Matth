using System.Numerics;
using Matth.SDF;

namespace Matth.Test
{
    public class TransformationTests
    {
        private const float Epsilon = 0.0001f;

        [Test]
        public void Sphere_PositionOffset_Distance()
        {
            // Create a sphere at origin with radius 5
            var sphere = new Sphere(radius: 5f);

            // Move it to position (10, 0, 0)
            sphere.Position = new Vector3(10f, 0f, 0f);

            // Test point at (15, 0, 0) should be 0 distance (on surface)
            var dist = sphere.Distance(new Vector3(15f, 0f, 0f));
            Assert.That(dist, Is.EqualTo(0f).Within(Epsilon));

            // Test point at (20, 0, 0) should be 5 distance (radius away)
            dist = sphere.Distance(new Vector3(20f, 0f, 0f));
            Assert.That(dist, Is.EqualTo(5f).Within(Epsilon));

            // Test point at (10, 0, 0) should be -5 distance (at center)
            dist = sphere.Distance(new Vector3(10f, 0f, 0f));
            Assert.That(dist, Is.EqualTo(-5f).Within(Epsilon));
        }

        [Test]
        public void Sphere_PositionOffset_Raycast()
        {
            // Create a sphere at origin with radius 5
            var sphere = new Sphere(radius: 5f);

            // Move it to position (10, 0, 0)
            sphere.Position = new Vector3(10f, 0f, 0f);

            // Ray from origin pointing along +X axis
            var ray = new Ray(Vector3.Zero, new Vector3(1f, 0f, 0f));

            var hitCount = sphere.Raycast(ray, out var hits);

            Assert.That(hitCount, Is.EqualTo(2));
            Assert.That(hits[0].HitType, Is.EqualTo(SurfaceHitType.Enter));
            Assert.That(hits[1].HitType, Is.EqualTo(SurfaceHitType.Exit));

            // First hit should be at (5, 0, 0) - distance 5
            Assert.That(hits[0].HitPoint.X, Is.EqualTo(5f).Within(Epsilon));
            Assert.That(hits[0].HitPoint.Y, Is.EqualTo(0f).Within(Epsilon));
            Assert.That(hits[0].HitPoint.Z, Is.EqualTo(0f).Within(Epsilon));

            // Second hit should be at (15, 0, 0) - distance 15
            Assert.That(hits[1].HitPoint.X, Is.EqualTo(15f).Within(Epsilon));
            Assert.That(hits[1].HitPoint.Y, Is.EqualTo(0f).Within(Epsilon));
            Assert.That(hits[1].HitPoint.Z, Is.EqualTo(0f).Within(Epsilon));
        }

        [Test]
        public void Sphere_Scale_Distance()
        {
            // Create a sphere at origin with radius 5
            var sphere = new Sphere(radius: 5f);

            // Scale it by 2x
            sphere.Scale = 2f;

            // Effective radius is now 10 (5 * 2)
            // Test point at (10, 0, 0) should be 0 distance (on surface)
            var dist = sphere.Distance(new Vector3(10f, 0f, 0f));
            Assert.That(dist, Is.EqualTo(0f).Within(Epsilon));

            // Test point at (15, 0, 0) should be 5 distance
            dist = sphere.Distance(new Vector3(15f, 0f, 0f));
            Assert.That(dist, Is.EqualTo(5f).Within(Epsilon));
        }

        [Test]
        public void Sphere_Scale_Raycast()
        {
            // Create a sphere at origin with radius 5
            var sphere = new Sphere(radius: 5f);

            // Scale it by 2x
            sphere.Scale = 2f;

            // Ray from (-20, 0, 0) pointing along +X axis
            var ray = new Ray(new Vector3(-20f, 0f, 0f), new Vector3(1f, 0f, 0f));

            var hitCount = sphere.Raycast(ray, out var hits);

            Assert.That(hitCount, Is.EqualTo(2));

            // With scale 2, effective radius is 10
            // First hit should be at (-10, 0, 0)
            Assert.That(hits[0].HitPoint.X, Is.EqualTo(-10f).Within(Epsilon));
            Assert.That(hits[0].HitPoint.Y, Is.EqualTo(0f).Within(Epsilon));
            Assert.That(hits[0].HitPoint.Z, Is.EqualTo(0f).Within(Epsilon));

            // Second hit should be at (10, 0, 0)
            Assert.That(hits[1].HitPoint.X, Is.EqualTo(10f).Within(Epsilon));
            Assert.That(hits[1].HitPoint.Y, Is.EqualTo(0f).Within(Epsilon));
            Assert.That(hits[1].HitPoint.Z, Is.EqualTo(0f).Within(Epsilon));
        }

        [Test]
        public void Sphere_RotationZ_Raycast()
        {
            // Create a sphere at (5, 0, 0) with radius 2
            var sphere = new Sphere(radius: 2f);
            sphere.Position = new Vector3(5f, 0f, 0f);

            // Rotate 90 degrees around Z axis
            sphere.Rotation = Quaternion.CreateFromAxisAngle(new Vector3(0f, 0f, 1f), MathF.PI / 2f);

            // After rotation, the sphere at (5, 0, 0) should now be at (0, 5, 0)
            // Ray from (0, 0, 0) pointing along +Y axis should hit it
            var ray = new Ray(Vector3.Zero, new Vector3(0f, 1f, 0f));

            var hitCount = sphere.Raycast(ray, out var hits);

            Assert.That(hitCount, Is.EqualTo(2));

            // First hit should be at approximately (0, 3, 0)
            Assert.That(hits[0].HitPoint.X, Is.EqualTo(0f).Within(Epsilon));
            Assert.That(hits[0].HitPoint.Y, Is.EqualTo(3f).Within(Epsilon));
            Assert.That(hits[0].HitPoint.Z, Is.EqualTo(0f).Within(Epsilon));

            // Second hit should be at approximately (0, 7, 0)
            Assert.That(hits[1].HitPoint.X, Is.EqualTo(0f).Within(Epsilon));
            Assert.That(hits[1].HitPoint.Y, Is.EqualTo(7f).Within(Epsilon));
            Assert.That(hits[1].HitPoint.Z, Is.EqualTo(0f).Within(Epsilon));
        }

        [Test]
        public void Sphere_CombinedTransform_Distance()
        {
            // Create a sphere with radius 5
            var sphere = new Sphere(radius: 5f);

            // Apply position, rotation, and scale
            sphere.Position = new Vector3(10f, 10f, 0f);
            sphere.Scale = 2f;
            sphere.Rotation = Quaternion.CreateFromAxisAngle(new Vector3(0f, 0f, 1f), MathF.PI / 4f);

            // Test that the sphere is now at (10, 10, 0) with effective radius 10
            var dist = sphere.Distance(new Vector3(10f, 10f, 0f));
            Assert.That(dist, Is.EqualTo(-10f).Within(Epsilon));

            dist = sphere.Distance(new Vector3(20f, 10f, 0f));
            Assert.That(dist, Is.EqualTo(0f).Within(Epsilon));

            dist = sphere.Distance(new Vector3(30f, 10f, 0f));
            Assert.That(dist, Is.EqualTo(10f).Within(Epsilon));
        }

        [Test]
        public void Sphere_CombinedTransform_Raycast()
        {
            // Create a sphere with radius 5
            var sphere = new Sphere(radius: 5f);

            // Apply position and scale
            sphere.Position = new Vector3(10f, 0f, 0f);
            sphere.Scale = 2f;

            // Ray from origin pointing along +X axis
            var ray = new Ray(Vector3.Zero, new Vector3(1f, 0f, 0f));

            var hitCount = sphere.Raycast(ray, out var hits);

            Assert.That(hitCount, Is.EqualTo(2));

            // With position (10, 0, 0) and scale 2, effective radius is 10
            // First hit at x=0, second at x=20
            Assert.That(hits[0].HitPoint.X, Is.EqualTo(0f).Within(Epsilon));
            Assert.That(hits[1].HitPoint.X, Is.EqualTo(20f).Within(Epsilon));
        }

        [Test]
        public void Sphere_Normal_TransformedCorrectly()
        {
            // Create a sphere at origin with radius 5
            var sphere = new Sphere(radius: 5f);

            // Rotate 90 degrees around Z axis
            sphere.Rotation = Quaternion.CreateFromAxisAngle(new Vector3(0f, 0f, 1f), MathF.PI / 2f);

            // Ray from (-10, 0, 0) pointing along +X axis
            var ray = new Ray(new Vector3(-10f, 0f, 0f), new Vector3(1f, 0f, 0f));

            var hitCount = sphere.Raycast(ray, out var hits);

            Assert.That(hitCount, Is.EqualTo(2));

            // First hit normal should point in -X direction
            Assert.That(hits[0].SurfaceNormal.X, Is.EqualTo(-1f).Within(Epsilon));
            Assert.That(hits[0].SurfaceNormal.Y, Is.EqualTo(0f).Within(Epsilon));
            Assert.That(hits[0].SurfaceNormal.Z, Is.EqualTo(0f).Within(Epsilon));

            // Second hit normal should point in +X direction
            Assert.That(hits[1].SurfaceNormal.X, Is.EqualTo(1f).Within(Epsilon));
            Assert.That(hits[1].SurfaceNormal.Y, Is.EqualTo(0f).Within(Epsilon));
            Assert.That(hits[1].SurfaceNormal.Z, Is.EqualTo(0f).Within(Epsilon));
        }

        [Test]
        public void Capsule_PositionOffset_Distance()
        {
            // Create a capsule from (0, -5, 0) to (0, 5, 0) with radius 2
            var capsule = new Capsule(
                new Vector3(0f, -5f, 0f),
                new Vector3(0f, 5f, 0f),
                radius: 2f
            );

            // Move it to position (10, 0, 0)
            capsule.Position = new Vector3(10f, 0f, 0f);

            // Test point at (12, 0, 0) should be 0 distance (on surface)
            var dist = capsule.Distance(new Vector3(12f, 0f, 0f));
            Assert.That(dist, Is.EqualTo(0f).Within(Epsilon));

            // Test point at (14, 0, 0) should be 2 distance
            dist = capsule.Distance(new Vector3(14f, 0f, 0f));
            Assert.That(dist, Is.EqualTo(2f).Within(Epsilon));
        }

        [Test]
        public void Capsule_Scale_Distance()
        {
            // Create a capsule from (0, -5, 0) to (0, 5, 0) with radius 2
            var capsule = new Capsule(
                new Vector3(0f, -5f, 0f),
                new Vector3(0f, 5f, 0f),
                radius: 2f
            );

            // Scale it by 2x
            capsule.Scale = 2f;

            // Effective radius is now 4 (2 * 2), and the capsule extends from (0, -10, 0) to (0, 10, 0)
            // Test point at (4, 0, 0) should be 0 distance (on surface)
            var dist = capsule.Distance(new Vector3(4f, 0f, 0f));
            Assert.That(dist, Is.EqualTo(0f).Within(Epsilon));

            // Test point at (8, 0, 0) should be 4 distance
            dist = capsule.Distance(new Vector3(8f, 0f, 0f));
            Assert.That(dist, Is.EqualTo(4f).Within(Epsilon));
        }

        [Test]
        public void Capsule_Rotation_Distance()
        {
            // Create a vertical capsule from (0, -5, 0) to (0, 5, 0) with radius 2
            var capsule = new Capsule(
                new Vector3(0f, -5f, 0f),
                new Vector3(0f, 5f, 0f),
                radius: 2f
            );

            // Rotate 90 degrees around Z axis to make it horizontal
            capsule.Rotation = Quaternion.CreateFromAxisAngle(new Vector3(0f, 0f, 1f), MathF.PI / 2f);

            // Now the capsule should extend from (-5, 0, 0) to (5, 0, 0)
            // Test point at (0, 2, 0) should be 0 distance (on surface)
            var dist = capsule.Distance(new Vector3(0f, 2f, 0f));
            Assert.That(dist, Is.EqualTo(0f).Within(Epsilon));

            // Test point at (0, 4, 0) should be 2 distance
            dist = capsule.Distance(new Vector3(0f, 4f, 0f));
            Assert.That(dist, Is.EqualTo(2f).Within(Epsilon));
        }

        [Test]
        public void Capsule_CombinedTransform_Distance()
        {
            // Create a vertical capsule from (0, -5, 0) to (0, 5, 0) with radius 2
            var capsule = new Capsule(
                new Vector3(0f, -5f, 0f),
                new Vector3(0f, 5f, 0f),
                radius: 2f
            );

            // Apply transformations
            capsule.Position = new Vector3(10f, 10f, 0f);
            capsule.Scale = 2f;
            capsule.Rotation = Quaternion.CreateFromAxisAngle(new Vector3(0f, 0f, 1f), MathF.PI / 2f);

            // Rotated and scaled capsule should extend from (0, 10, 0) to (20, 10, 0) with radius 4
            // Test point at (10, 14, 0) should be 0 distance (on surface, middle of capsule)
            var dist = capsule.Distance(new Vector3(10f, 14f, 0f));
            Assert.That(dist, Is.EqualTo(0f).Within(Epsilon));
        }
    }
}
