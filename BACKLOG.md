# Matth SDF Library - Development Backlog

This document contains the organized backlog of issues and enhancements for the Matth SDF library.

---

## Phase 1: Critical Bugs & Fixes

### Issue 1: Complete Capsule Raycast Implementation
**Labels:** bug, high-priority, raycast
**Description:**
The Capsule raycast implementation is incomplete with several critical issues:

**Problems:**
- Large sections of algorithm code are commented out (Capsule.cs:64-76)
- Surface normals are not calculated (lines 119, 129, 146, 182)
- Implementation is partially complete but untested
- Error message incorrectly says "Raycast on Sphere" instead of "Capsule" (line 188)
- Algorithm needs to properly handle both cylindrical body hits and hemispherical cap hits

**Tasks:**
- [ ] Uncomment and complete the raycast algorithm
- [ ] Implement surface normal calculations for both body and cap hits
- [ ] Add logic to correctly determine if ray hits cylindrical body vs caps
- [ ] Fix error message to say "Capsule" instead of "Sphere"
- [ ] Verify algorithm matches Shadertoy reference implementation
- [ ] Add comprehensive tests for capsule-specific scenarios
  - [ ] Rays hitting cylindrical body
  - [ ] Rays hitting top hemisphere
  - [ ] Rays hitting bottom hemisphere
  - [ ] Edge cases at body/cap boundaries

**Reference:** https://www.shadertoy.com/view/Xt3SzX

---

### Issue 2: Implement Transformation Support (Position/Rotation/Scale)
**Labels:** bug, enhancement, high-priority
**Description:**
The `SDF` base class defines `Position`, `Rotation`, and `Scale` fields but they are **never applied** in any distance calculations. This is a critical design flaw.

**Current State:**
```csharp
internal Vector3 Position = Vector3.Zero;
internal Quaternion Rotation = Quaternion.Identity;
internal float Scale = 1f;
```
These fields exist but are completely ignored in `Distance()` and `Raycast()` methods.

**Tasks:**
- [ ] Implement inverse transformation in base SDF class
  - [ ] Apply inverse translation
  - [ ] Apply inverse rotation (quaternion conjugate)
  - [ ] Apply inverse scale
- [ ] Modify all SDF primitives to use transformations in Distance()
  - [ ] Sphere.Distance
  - [ ] Capsule.Distance
- [ ] Modify all raycast methods to transform rays to local space
  - [ ] Sphere.Raycast
  - [ ] Capsule.Raycast (once completed)
- [ ] Transform normals back to world space in raycast results
- [ ] Add tests for transformations
  - [ ] Position offset
  - [ ] Rotation (all axes)
  - [ ] Scale (uniform and non-uniform)
  - [ ] Combined transformations
- [ ] Update documentation with transformation examples

**Implementation Note:**
```csharp
public override float Distance(Vector3 point)
{
    // Transform point to local space
    var localPoint = ApplyInverseTransform(point, Position, Rotation, Scale);
    return Distance(localPoint, Vector3.Zero, Radius);
}
```

---

### Issue 3: Fix Float Comparison Issues
**Labels:** bug, numerical-stability
**Description:**
Direct float equality comparisons are used throughout the codebase, which is unreliable due to floating-point precision issues.

**Problematic Code:**
- Sphere.cs:97, 161: `if (del == 0f)`
- Capsule.cs:163: `if (del == 0f)`

**Tasks:**
- [ ] Create `MathConstants` class with epsilon value
- [ ] Implement epsilon-based float comparison utility methods
  - [ ] `ApproximatelyZero(float value, float epsilon = 1e-6f)`
  - [ ] `ApproximatelyEqual(float a, float b, float epsilon = 1e-6f)`
- [ ] Replace all direct float equality comparisons
  - [ ] Sphere raycast discriminant checks
  - [ ] Capsule raycast discriminant checks
- [ ] Add tests for numerical edge cases
  - [ ] Very small positive discriminants
  - [ ] Very small negative discriminants
  - [ ] Values near zero

**Example Implementation:**
```csharp
public static class MathConstants
{
    public const float Epsilon = 1e-6f;
    public const float Tau = MathF.PI * 2f;
}

public static bool ApproximatelyZero(float value, float epsilon = MathConstants.Epsilon)
{
    return Math.Abs(value) < epsilon;
}
```

---

### Issue 4: Add Input Validation
**Labels:** enhancement, robustness
**Description:**
No input validation exists for constructor parameters or method inputs, which can lead to undefined behavior.

**Missing Validations:**
- Negative or zero radius values
- Zero-length direction vectors
- NaN/Infinity inputs
- Degenerate capsules (OriginA == OriginB)

**Tasks:**
- [ ] Add validation to Sphere constructor
  - [ ] Reject radius <= 0
- [ ] Add validation to Capsule constructor
  - [ ] Reject radius <= 0
  - [ ] Warn or handle degenerate case (OriginA == OriginB)
- [ ] Add validation to raycast methods
  - [ ] Check for zero-length direction vectors
  - [ ] Check for NaN/Infinity in inputs
- [ ] Add properties with validation instead of public fields
- [ ] Add tests for invalid inputs
  - [ ] Test exception throwing for invalid values
  - [ ] Test edge case handling

**Example:**
```csharp
public Sphere(float radius)
{
    if (radius <= 0)
        throw new ArgumentException("Radius must be positive", nameof(radius));
    if (float.IsNaN(radius) || float.IsInfinity(radius))
        throw new ArgumentException("Radius must be a valid number", nameof(radius));
    Radius = radius;
}
```

---

## Phase 2: Core Primitives & Testing

### Issue 5: Implement Box/Cube SDF
**Labels:** enhancement, primitive
**Description:**
Add axis-aligned box primitive with both SDF and raycast support.

**Tasks:**
- [ ] Create `Box.cs` class implementing `SDF` and `IRayCastable`
- [ ] Implement SDF distance function
  - Use iquilezles.org formula
  - Support both solid and hollow boxes
- [ ] Implement raycast method
  - Use slab method for AABB intersection
- [ ] Add comprehensive unit tests
  - [ ] Distance calculations (inside, outside, on surface)
  - [ ] All raycast cases
  - [ ] Corner and edge cases
- [ ] Add performance benchmarks
- [ ] Add documentation and examples

**Reference:** https://iquilezles.org/articles/distfunctions/

**SDF Formula:**
```csharp
Vector3 q = Abs(p) - size;
return Max(q, 0.0f).Length() + Min(Max(q.X, Max(q.Y, q.Z)), 0.0f);
```

---

### Issue 6: Implement Plane SDF
**Labels:** enhancement, primitive
**Description:**
Add infinite plane primitive. Essential for ground planes, walls, and boolean operations.

**Tasks:**
- [ ] Create `Plane.cs` class implementing `SDF` and `IRayCastable`
- [ ] Implement SDF distance function
  - Define by normal and distance from origin
  - Alternative: define by point and normal
- [ ] Implement raycast method
  - Simple ray-plane intersection
  - Handle parallel ray case
- [ ] Add unit tests
  - [ ] Distance calculations
  - [ ] Raycast (hit, miss, parallel, on plane)
- [ ] Add performance benchmarks
- [ ] Add documentation

**SDF Formula:**
```csharp
// Plane defined by normal n and distance d from origin
float Distance(Vector3 p, Vector3 n, float d)
{
    return Dot(p, n) + d;
}
```

---

### Issue 7: Implement Cylinder SDF
**Labels:** enhancement, primitive
**Description:**
Add cylinder primitive with both infinite and capped variants.

**Tasks:**
- [ ] Create `Cylinder.cs` class implementing `SDF` and `IRayCastable`
- [ ] Implement infinite cylinder distance function
- [ ] Implement capped cylinder distance function
- [ ] Implement raycast for infinite cylinder
- [ ] Implement raycast for capped cylinder
  - Handle cylindrical body hits
  - Handle top/bottom cap hits
- [ ] Add comprehensive tests
- [ ] Add benchmarks
- [ ] Add documentation

**Reference:** https://iquilezles.org/articles/distfunctions/

---

### Issue 8: Implement Torus SDF
**Labels:** enhancement, primitive
**Description:**
Add torus (donut shape) primitive, commonly used in 3D graphics.

**Tasks:**
- [ ] Create `Torus.cs` class implementing `SDF` and `IRayCastable`
- [ ] Implement distance function
  - Major radius (distance from center to tube center)
  - Minor radius (tube radius)
- [ ] Implement raycast method (quartic equation solution)
- [ ] Add tests and benchmarks
- [ ] Add documentation

**SDF Formula:**
```csharp
Vector2 q = new Vector2(new Vector2(p.X, p.Z).Length() - majorRadius, p.Y);
return q.Length() - minorRadius;
```

---

### Issue 9: Implement Cone SDF
**Labels:** enhancement, primitive
**Description:**
Add cone primitive with both infinite and bounded variants.

**Tasks:**
- [ ] Create `Cone.cs` class
- [ ] Implement infinite cone distance
- [ ] Implement bounded cone distance
- [ ] Implement raycast
- [ ] Add tests and benchmarks

---

### Issue 10: Add Missing Test Coverage
**Labels:** testing, high-priority
**Description:**
Many existing features lack proper test coverage.

**Missing Tests:**
- SdfGroup functionality
- CSG operations (Union, Subtraction, Intersection, XOR)
- Transformation support (once implemented)
- Distance function validation tests
- Edge cases and numerical stability

**Tasks:**
- [ ] Create `SdfGroupTests.cs`
  - [ ] Test adding/removing shapes
  - [ ] Test distance calculation with multiple shapes
  - [ ] Test empty group behavior (NaN handling)
  - [ ] Test nested groups
- [ ] Create `CSGOperationsTests.cs`
  - [ ] Test UnionDistance with various inputs
  - [ ] Test SubtractionDistance
  - [ ] Test IntersectionDistance
  - [ ] Test XorDistance
  - [ ] Test combined operations
- [ ] Create `TransformationTests.cs` (after Issue #2)
  - [ ] Test position offset
  - [ ] Test rotation (X, Y, Z axes)
  - [ ] Test scale (uniform and non-uniform)
  - [ ] Test combined transformations
  - [ ] Test nested transformations in SdfGroup
- [ ] Expand distance validation tests
  - [ ] Verify signed distance property
  - [ ] Test negative inside, positive outside
  - [ ] Test distance accuracy
- [ ] Add edge case tests
  - [ ] Ray origin exactly on surface
  - [ ] Grazing angles
  - [ ] Parallel rays
  - [ ] Non-normalized ray directions
- [ ] Add numerical stability tests
  - [ ] Very large coordinates
  - [ ] Very small values
  - [ ] Near-zero discriminants

---

## Phase 3: Advanced Features

### Issue 11: Implement Smooth Blending Operations
**Labels:** enhancement, csg
**Description:**
Add smooth min/max operations for smooth union, subtraction, and intersection. Creates organic, blob-like blends between shapes.

**Tasks:**
- [ ] Implement smooth minimum (polynomial)
  ```csharp
  float SmoothMin(float a, float b, float k)
  {
      float h = Math.Max(k - Math.Abs(a - b), 0.0f) / k;
      return Math.Min(a, b) - h * h * k * 0.25f;
  }
  ```
- [ ] Implement smooth minimum (exponential)
  ```csharp
  float SmoothMinExp(float a, float b, float k)
  {
      return -Math.Log(Math.Exp(-k * a) + Math.Exp(-k * b)) / k;
  }
  ```
- [ ] Add smooth union operation to SDF class
- [ ] Add smooth subtraction operation
- [ ] Add smooth intersection operation
- [ ] Add smoothing factor parameter
- [ ] Add tests comparing smooth vs hard operations
- [ ] Add visual examples in documentation
- [ ] Add performance benchmarks

**Reference:** https://iquilezles.org/articles/smin/

---

### Issue 12: Implement SDF Modifiers
**Labels:** enhancement, modifiers
**Description:**
Add SDF modification operations that transform existing SDFs.

**Modifiers to Implement:**
1. **Onion** (Hollow shell)
   ```csharp
   float Onion(float d, float thickness) => Math.Abs(d) - thickness;
   ```

2. **Rounding** (Add thickness)
   ```csharp
   float Rounding(float d, float radius) => d - radius;
   ```

3. **Elongation** (Stretch along axis)

4. **Symmetry** (Mirror operations)
   - X-axis symmetry
   - Y-axis symmetry
   - Z-axis symmetry
   - Radial symmetry

**Tasks:**
- [ ] Create `SdfModifiers` static class
- [ ] Implement Onion modifier
- [ ] Implement Rounding modifier
- [ ] Implement Elongation modifier
- [ ] Implement symmetry operations
- [ ] Create modifier wrapper classes
- [ ] Add tests for each modifier
- [ ] Add documentation with visual examples

---

### Issue 13: Implement Sphere Marching/Raymarching
**Labels:** enhancement, rendering
**Description:**
Implement sphere marching algorithm for rendering arbitrary SDFs. This is one of the primary use cases for SDFs.

**Tasks:**
- [ ] Create `SphereMarch` static class
- [ ] Implement basic sphere marching algorithm
  ```csharp
  public static RayHitResult? SphereMarch(
      ISDF sdf,
      Vector3 origin,
      Vector3 direction,
      float maxDistance = 100f,
      int maxSteps = 100,
      float epsilon = 0.001f)
  ```
- [ ] Implement normal calculation via gradient
  ```csharp
  public static Vector3 CalculateNormal(ISDF sdf, Vector3 point, float epsilon)
  ```
- [ ] Add early termination optimizations
- [ ] Add distance-based step size optimization
- [ ] Implement soft shadows
- [ ] Implement ambient occlusion
- [ ] Add tests
  - [ ] Test against analytical raycast results
  - [ ] Test convergence
  - [ ] Test normal accuracy
- [ ] Add benchmarks comparing to analytical raycast
- [ ] Add usage examples

---

### Issue 14: Implement Spatial Operations
**Labels:** enhancement, spatial
**Description:**
Add spatial domain operations for creating patterns and complex shapes.

**Operations to Implement:**

1. **Infinite Repetition**
   ```csharp
   Vector3 InfiniteRepetition(Vector3 p, Vector3 spacing)
   {
       return Mod(p + spacing * 0.5f, spacing) - spacing * 0.5f;
   }
   ```

2. **Finite Repetition** (with bounds)

3. **Twist Deformation**
   ```csharp
   Vector3 Twist(Vector3 p, float amount)
   {
       float c = Math.Cos(amount * p.Y);
       float s = Math.Sin(amount * p.Y);
       return new Vector3(c * p.X - s * p.Z, p.Y, s * p.X + c * p.Z);
   }
   ```

4. **Bend Deformation**

5. **Displacement** (add noise/texture)

**Tasks:**
- [ ] Create `SpatialOperations` static class
- [ ] Implement infinite repetition
- [ ] Implement finite repetition with bounds checking
- [ ] Implement twist deformation
- [ ] Implement bend deformation
- [ ] Implement displacement with function delegate
- [ ] Create wrapper classes for composable operations
- [ ] Add tests for each operation
- [ ] Add visual examples

**Reference:** https://iquilezles.org/articles/distfunctions/

---

### Issue 15: Add Ellipsoid SDF
**Labels:** enhancement, primitive
**Description:**
Add ellipsoid (stretched sphere) primitive.

**Tasks:**
- [ ] Create `Ellipsoid.cs`
- [ ] Implement distance function with three radii
- [ ] Implement raycast
- [ ] Add tests and benchmarks

---

### Issue 16: Add Additional Primitives
**Labels:** enhancement, primitive
**Description:**
Add remaining common SDF primitives.

**Primitives:**
- [ ] Pyramid (4-sided)
- [ ] Prism (triangular, hexagonal)
- [ ] Octahedron
- [ ] Rounded Box
- [ ] Triangle
- [ ] Link/Chain (chained tori)

Each primitive needs:
- Distance function implementation
- Raycast implementation (where practical)
- Unit tests
- Benchmarks
- Documentation

---

## Phase 4: Polish & Documentation

### Issue 17: Add XML Documentation Comments
**Labels:** documentation
**Description:**
Add comprehensive XML documentation to all public APIs.

**Tasks:**
- [ ] Document all interfaces
  - [ ] ISDF
  - [ ] IRayCastable
- [ ] Document all classes
  - [ ] SDF base class
  - [ ] Sphere
  - [ ] Capsule
  - [ ] SdfGroup
  - [ ] All new primitives
- [ ] Document all structs
  - [ ] Ray
  - [ ] RayHitResult
- [ ] Document all enums
  - [ ] SurfaceHitType
- [ ] Document all public methods
  - Include parameter descriptions
  - Include return value descriptions
  - Include example usage where helpful
- [ ] Document all public properties/fields
- [ ] Add `<example>` sections for complex APIs
- [ ] Generate XML documentation file for IntelliSense

**Example:**
```csharp
/// <summary>
/// Computes the signed distance from a point to the sphere surface.
/// </summary>
/// <param name="point">Point in world space to test</param>
/// <returns>
/// Signed distance where negative values indicate the point is inside
/// the sphere and positive values indicate outside.
/// </returns>
/// <example>
/// <code>
/// var sphere = new Sphere(radius: 5f);
/// float dist = sphere.Distance(new Vector3(0, 0, 10));
/// // dist will be 5.0 (10 - 5)
/// </code>
/// </example>
public override float Distance(Vector3 point)
```

---

### Issue 18: Improve Code Quality and Consistency
**Labels:** refactoring, code-quality
**Description:**
Address code quality issues, inconsistencies, and technical debt.

**Tasks:**

**Naming Consistency:**
- [ ] Standardize variable naming
  - [ ] Choose: full names (discriminant) vs abbreviations (del)
  - [ ] Apply consistently across codebase
- [ ] Review and improve method names
- [ ] Review and improve parameter names

**Access Modifiers:**
- [ ] Replace `internal` fields with proper encapsulation
- [ ] Add public properties with private backing fields
- [ ] Add property validation where needed

**Constants and Magic Numbers:**
- [ ] Extract magic numbers to named constants
  - [ ] Mathematical constants (2f, 4f, etc.)
  - [ ] Epsilon values
  - [ ] Default parameters
- [ ] Create `MathConstants` class for shared constants

**Error Handling:**
- [ ] Review all exception messages
- [ ] Add more context to exceptions
- [ ] Ensure consistent exception types
- [ ] Document exceptions in XML comments

**Code Organization:**
- [ ] Group related methods
- [ ] Consistent ordering (fields, properties, constructors, methods)
- [ ] Consider splitting large files if needed

**Modern C# Patterns:**
- [ ] Replace `out` parameters with return tuples or result objects
  ```csharp
  // Instead of: int Raycast(Ray ray, out RayHitResult[] hits)
  // Use: RaycastResult Raycast(Ray ray)
  public struct RaycastResult
  {
      public int HitCount { get; init; }
      public ReadOnlySpan<RayHitResult> Hits { get; init; }
  }
  ```
- [ ] Consider `readonly struct` for value types
- [ ] Use `init` accessors where appropriate
- [ ] Consider record types for data structures

**Performance Optimizations:**
- [ ] Profile hot paths
- [ ] Consider `stackalloc` for small arrays
- [ ] Consider `Span<T>` and `Memory<T>` for zero-allocation paths
- [ ] Review array allocations in raycast methods

---

### Issue 19: Add API Documentation and Examples
**Labels:** documentation, examples
**Description:**
Create comprehensive documentation and example projects.

**Tasks:**

**README.md:**
- [ ] Add project overview
- [ ] Add quick start guide
- [ ] Add installation instructions
- [ ] Add basic usage examples
- [ ] Add links to detailed docs
- [ ] Add performance characteristics
- [ ] Add comparison to other libraries
- [ ] Add license information

**Documentation Site/Wiki:**
- [ ] Create getting started guide
- [ ] Document each SDF primitive with:
  - [ ] Mathematical formula
  - [ ] Visual representation
  - [ ] Code example
  - [ ] Performance notes
- [ ] Document CSG operations with examples
- [ ] Document modifiers with before/after examples
- [ ] Document sphere marching usage
- [ ] Add tutorials:
  - [ ] Basic ray tracing
  - [ ] Creating complex shapes with CSG
  - [ ] Using modifiers and spatial operations
  - [ ] Performance optimization tips

**Example Projects:**
- [ ] Create Examples solution/project
- [ ] Example: Basic raytracing renderer
- [ ] Example: SDF visualizer
- [ ] Example: CSG modeling
- [ ] Example: Animated deformations
- [ ] Example: Performance comparison benchmark suite
- [ ] Add rendered images/videos to documentation

**Code Samples:**
- [ ] Add inline code examples in XML docs
- [ ] Create snippet library for common patterns
- [ ] Add unit test examples as documentation

---

### Issue 20: Performance Optimization and Benchmarking
**Labels:** performance, benchmarking
**Description:**
Improve performance testing infrastructure and optimize critical paths.

**Tasks:**

**Benchmark Infrastructure:**
- [ ] Migrate to BenchmarkDotNet
  - More accurate than Stopwatch
  - Statistical analysis
  - Memory allocation tracking
- [ ] Add memory allocation tests
  - [ ] Use `[MemoryDiagnoser]` attribute
  - [ ] Identify and eliminate allocations in hot paths
  - [ ] Target zero-allocation for distance calculations
- [ ] Add comparative benchmarks
  - [ ] Compare different algorithm approaches
  - [ ] Compare instance vs static methods
  - [ ] Compare different primitives
  - [ ] Compare analytical raycast vs sphere marching
- [ ] Add regression tests
  - [ ] Set performance baselines
  - [ ] Fail CI if performance regresses significantly

**Optimization Opportunities:**
- [ ] Profile distance calculations
- [ ] Profile raycast methods
- [ ] Optimize vector math operations
  - [ ] Consider SIMD with `Vector<T>`
  - [ ] Minimize intermediate allocations
  - [ ] Cache computed values
- [ ] Optimize SdfGroup operations
  - [ ] Consider spatial acceleration structures
  - [ ] Early exit optimizations
- [ ] Normalize ray direction once in constructor
- [ ] Use `stackalloc` for small result arrays
- [ ] Consider object pooling for large arrays

**Documentation:**
- [ ] Document performance characteristics of each primitive
- [ ] Add performance comparison table
- [ ] Document optimization best practices
- [ ] Add performance tuning guide

---

### Issue 21: Improve SdfGroup Design
**Labels:** enhancement, design
**Description:**
Address design issues with SdfGroup class.

**Current Issues:**
- Returns `float.NaN` for empty groups (questionable design)
- No spatial acceleration (linear search through all shapes)
- Limited composability

**Tasks:**
- [ ] Decide on empty group behavior
  - [ ] Option: Throw exception
  - [ ] Option: Return `float.PositiveInfinity`
  - [ ] Document decision and rationale
- [ ] Add spatial acceleration structures
  - [ ] Bounding volume hierarchy (BVH)
  - [ ] Octree
  - [ ] Configurable strategy
- [ ] Add transformation support for groups
- [ ] Consider immutable builder pattern
- [ ] Add LINQ-style query methods
- [ ] Add tests for optimized vs unoptimized paths

---

### Issue 22: Add Utility Methods
**Labels:** enhancement, utilities
**Description:**
Add utility methods for common SDF operations.

**Utilities to Add:**

**Normal Calculation:**
```csharp
/// <summary>
/// Calculates surface normal at a point using gradient approximation
/// </summary>
public static Vector3 CalculateNormal(ISDF sdf, Vector3 point, float epsilon = 0.0001f)
{
    float d = sdf.Distance(point);
    return Vector3.Normalize(new Vector3(
        sdf.Distance(point + new Vector3(epsilon, 0, 0)) - d,
        sdf.Distance(point + new Vector3(0, epsilon, 0)) - d,
        sdf.Distance(point + new Vector3(0, 0, epsilon)) - d
    ));
}
```

**Closest Point:**
```csharp
public Vector3 ClosestPoint(Vector3 point)
{
    var normal = CalculateNormal(this, point);
    var distance = Distance(point);
    return point - normal * distance;
}
```

**Bounding Volume:**
```csharp
public struct Bounds
{
    public Vector3 Min;
    public Vector3 Max;
    public Vector3 Center => (Min + Max) * 0.5f;
    public Vector3 Size => Max - Min;
}

public abstract Bounds GetBounds();
```

**Volume/Surface Area:**
- [ ] Add analytical calculations where possible
- [ ] Add numerical approximation for arbitrary SDFs

**Sampling:**
```csharp
public float[,,] Sample(Vector3 min, Vector3 max, int resolution)
{
    // Sample SDF into 3D grid for visualization/meshing
}
```

**Ambient Occlusion:**
```csharp
public static float AmbientOcclusion(ISDF sdf, Vector3 point, Vector3 normal, int samples = 5)
{
    // Calculate AO from SDF
}
```

**Tasks:**
- [ ] Implement CalculateNormal
- [ ] Implement ClosestPoint
- [ ] Implement Bounds struct and GetBounds()
- [ ] Implement Volume/SurfaceArea where applicable
- [ ] Implement Sample method
- [ ] Implement AmbientOcclusion
- [ ] Add tests for all utilities
- [ ] Add documentation

---

### Issue 23: Add Marching Cubes Integration
**Labels:** enhancement, meshing
**Description:**
Add ability to convert SDFs to triangle meshes using Marching Cubes algorithm.

**Tasks:**
- [ ] Implement Marching Cubes algorithm
- [ ] Create Mesh data structure
  - [ ] Vertices
  - [ ] Triangles/indices
  - [ ] Normals
  - [ ] Optional: UVs
- [ ] Add configurable resolution
- [ ] Add adaptive resolution (higher detail near surface)
- [ ] Export to common mesh formats
  - [ ] OBJ
  - [ ] STL
  - [ ] PLY
- [ ] Add tests
- [ ] Add examples
- [ ] Add documentation

---

## Additional Considerations

### Issue 24: Add NuGet Package
**Labels:** distribution, packaging
**Description:**
Package library for distribution via NuGet.

**Tasks:**
- [ ] Configure package metadata
  - [ ] Package ID
  - [ ] Version
  - [ ] Authors
  - [ ] Description
  - [ ] Tags
  - [ ] License
  - [ ] Project URL
  - [ ] Icon
- [ ] Add package README
- [ ] Configure symbol packages for debugging
- [ ] Set up CI/CD for automated publishing
- [ ] Create release notes template
- [ ] Add package to NuGet.org

---

### Issue 25: Set Up CI/CD
**Labels:** infrastructure, testing
**Description:**
Set up continuous integration and deployment.

**Tasks:**
- [ ] Set up GitHub Actions workflow
- [ ] Run tests on every PR
  - [ ] Unit tests
  - [ ] Integration tests
  - [ ] Performance regression tests
- [ ] Run on multiple platforms
  - [ ] Windows
  - [ ] Linux
  - [ ] macOS
- [ ] Code coverage reporting
  - [ ] Integrate with Codecov or Coveralls
  - [ ] Require minimum coverage percentage
- [ ] Automated NuGet publishing on release
- [ ] Automated documentation generation/deployment

---

### Issue 26: Add License and Contribution Guidelines
**Labels:** documentation, legal
**Description:**
Add proper licensing and contribution documentation.

**Tasks:**
- [ ] Choose and add LICENSE file
  - [ ] Consider MIT, Apache 2.0, or similar
- [ ] Add CONTRIBUTING.md
  - [ ] Code style guidelines
  - [ ] How to submit PRs
  - [ ] How to report issues
  - [ ] Development setup instructions
- [ ] Add CODE_OF_CONDUCT.md
- [ ] Add CHANGELOG.md
- [ ] Add issue templates
  - [ ] Bug report template
  - [ ] Feature request template
- [ ] Add pull request template

---

## Summary Statistics

**Total Issues:** 26
- **Phase 1 (Critical):** 4 issues
- **Phase 2 (Core):** 6 issues
- **Phase 3 (Advanced):** 12 issues
- **Phase 4 (Polish):** 4 issues

**By Label:**
- bug: 3
- enhancement: 18
- documentation: 4
- testing: 2
- infrastructure: 2
- performance: 1
- refactoring: 1

**Priority:**
- High: 6
- Medium: 14
- Low: 6
