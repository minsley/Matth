#!/bin/bash
# Script to create GitHub issues from BACKLOG.md using curl
# Usage:
#   export GITHUB_TOKEN=your_token_here
#   export GITHUB_REPO=owner/repo
#   ./create_issues.sh

set -e

# Check for required environment variables
if [ -z "$GITHUB_TOKEN" ]; then
    echo "Error: GITHUB_TOKEN environment variable not set"
    echo "Usage:"
    echo "  export GITHUB_TOKEN=your_token_here"
    echo "  export GITHUB_REPO=minsley/Matth"
    echo "  ./create_issues.sh"
    exit 1
fi

if [ -z "$GITHUB_REPO" ]; then
    # Try to detect from git remote
    REMOTE_URL=$(git remote get-url origin 2>/dev/null || echo "")
    if [[ $REMOTE_URL =~ github\.com[:/](.+?)(\.git)?$ ]]; then
        GITHUB_REPO="${BASH_REMATCH[1]}"
        echo "Detected repository: $GITHUB_REPO"
    elif [[ $REMOTE_URL =~ /git/(.+?)(\.git)?$ ]]; then
        GITHUB_REPO="${BASH_REMATCH[1]}"
        echo "Detected repository: $GITHUB_REPO"
    else
        echo "Error: GITHUB_REPO environment variable not set and could not detect from git remote"
        echo "Please set it manually: export GITHUB_REPO=owner/repo"
        exit 1
    fi
fi

API_URL="https://api.github.com/repos/$GITHUB_REPO/issues"

# Function to create an issue
create_issue() {
    local title="$1"
    local body="$2"
    local labels="$3"

    # Escape special characters in JSON
    title=$(echo "$title" | jq -Rs .)
    body=$(echo "$body" | jq -Rs .)

    # Build labels array
    local labels_json="[]"
    if [ -n "$labels" ]; then
        labels_json=$(echo "$labels" | jq -Rc 'split(",") | map(gsub("^\\s+|\\s+$";""))')
    fi

    # Create JSON payload
    local json_payload=$(jq -n \
        --argjson title "$title" \
        --argjson body "$body" \
        --argjson labels "$labels_json" \
        '{title: $title, body: $body, labels: $labels}')

    # Make API request
    response=$(curl -s -w "\n%{http_code}" \
        -X POST \
        -H "Authorization: token $GITHUB_TOKEN" \
        -H "Accept: application/vnd.github.v3+json" \
        -H "Content-Type: application/json" \
        -d "$json_payload" \
        "$API_URL")

    http_code=$(echo "$response" | tail -n1)
    response_body=$(echo "$response" | sed '$d')

    if [ "$http_code" -eq 201 ]; then
        issue_url=$(echo "$response_body" | jq -r '.html_url')
        echo "✓ Created: $1"
        echo "  URL: $issue_url"
        return 0
    else
        echo "✗ Failed: $1"
        echo "  Status: $http_code"
        echo "  Error: $response_body"
        return 1
    fi
}

# Check if jq is installed
if ! command -v jq &> /dev/null; then
    echo "Error: jq is required but not installed"
    echo "Install with:"
    echo "  Ubuntu/Debian: sudo apt-get install jq"
    echo "  macOS: brew install jq"
    echo "  or download from: https://stedolan.github.io/jq/"
    exit 1
fi

echo "=================================================="
echo "Creating GitHub Issues for $GITHUB_REPO"
echo "=================================================="
echo ""
echo "This script will create issues from BACKLOG.md"
echo ""
read -p "Continue? (yes/no): " confirm

if [ "$confirm" != "yes" ] && [ "$confirm" != "y" ]; then
    echo "Cancelled"
    exit 0
fi

echo ""
echo "Creating issues..."
echo ""

# Array to store issue data
# Format: "title|body|labels"
declare -a issues

# Phase 1: Critical Bugs & Fixes

issues+=("Complete Capsule Raycast Implementation|## Description

The Capsule raycast implementation is incomplete with several critical issues:

**Problems:**
- Large sections of algorithm code are commented out (Capsule.cs:64-76)
- Surface normals are not calculated (lines 119, 129, 146, 182)
- Implementation is partially complete but untested
- Error message incorrectly says \"Raycast on Sphere\" instead of \"Capsule\" (line 188)
- Algorithm needs to properly handle both cylindrical body hits and hemispherical cap hits

**Tasks:**
- [ ] Uncomment and complete the raycast algorithm
- [ ] Implement surface normal calculations for both body and cap hits
- [ ] Add logic to correctly determine if ray hits cylindrical body vs caps
- [ ] Fix error message to say \"Capsule\" instead of \"Sphere\"
- [ ] Verify algorithm matches Shadertoy reference implementation
- [ ] Add comprehensive tests for capsule-specific scenarios

**Reference:** https://www.shadertoy.com/view/Xt3SzX|bug,high-priority,raycast")

issues+=("Implement Transformation Support (Position/Rotation/Scale)|## Description

The \`SDF\` base class defines \`Position\`, \`Rotation\`, and \`Scale\` fields but they are **never applied** in any distance calculations. This is a critical design flaw.

**Current State:**
\`\`\`csharp
internal Vector3 Position = Vector3.Zero;
internal Quaternion Rotation = Quaternion.Identity;
internal float Scale = 1f;
\`\`\`
These fields exist but are completely ignored in \`Distance()\` and \`Raycast()\` methods.

**Tasks:**
- [ ] Implement inverse transformation in base SDF class
- [ ] Modify all SDF primitives to use transformations in Distance()
- [ ] Modify all raycast methods to transform rays to local space
- [ ] Transform normals back to world space in raycast results
- [ ] Add comprehensive tests for transformations
- [ ] Update documentation with transformation examples|bug,enhancement,high-priority")

issues+=("Fix Float Comparison Issues|## Description

Direct float equality comparisons are used throughout the codebase, which is unreliable due to floating-point precision issues.

**Problematic Code:**
- Sphere.cs:97, 161: \`if (del == 0f)\`
- Capsule.cs:163: \`if (del == 0f)\`

**Tasks:**
- [ ] Create \`MathConstants\` class with epsilon value
- [ ] Implement epsilon-based float comparison utility methods
- [ ] Replace all direct float equality comparisons
- [ ] Add tests for numerical edge cases|bug,numerical-stability")

issues+=("Add Input Validation|## Description

No input validation exists for constructor parameters or method inputs, which can lead to undefined behavior.

**Missing Validations:**
- Negative or zero radius values
- Zero-length direction vectors
- NaN/Infinity inputs
- Degenerate capsules (OriginA == OriginB)

**Tasks:**
- [ ] Add validation to Sphere constructor
- [ ] Add validation to Capsule constructor
- [ ] Add validation to raycast methods
- [ ] Add properties with validation instead of public fields
- [ ] Add tests for invalid inputs|enhancement,robustness")

# Phase 2: Core Primitives

issues+=("Implement Box/Cube SDF|## Description

Add axis-aligned box primitive with both SDF and raycast support.

**Tasks:**
- [ ] Create \`Box.cs\` class implementing \`SDF\` and \`IRayCastable\`
- [ ] Implement SDF distance function
- [ ] Implement raycast method using slab method
- [ ] Add comprehensive unit tests
- [ ] Add performance benchmarks
- [ ] Add documentation and examples

**Reference:** https://iquilezles.org/articles/distfunctions/|enhancement,primitive")

issues+=("Implement Plane SDF|## Description

Add infinite plane primitive. Essential for ground planes, walls, and boolean operations.

**Tasks:**
- [ ] Create \`Plane.cs\` class implementing \`SDF\` and \`IRayCastable\`
- [ ] Implement SDF distance function
- [ ] Implement raycast method
- [ ] Add unit tests
- [ ] Add performance benchmarks
- [ ] Add documentation|enhancement,primitive")

issues+=("Implement Cylinder SDF|## Description

Add cylinder primitive with both infinite and capped variants.

**Tasks:**
- [ ] Create \`Cylinder.cs\` class implementing \`SDF\` and \`IRayCastable\`
- [ ] Implement infinite cylinder distance function
- [ ] Implement capped cylinder distance function
- [ ] Implement raycast methods
- [ ] Add comprehensive tests
- [ ] Add benchmarks

**Reference:** https://iquilezles.org/articles/distfunctions/|enhancement,primitive")

issues+=("Implement Torus SDF|## Description

Add torus (donut shape) primitive, commonly used in 3D graphics.

**Tasks:**
- [ ] Create \`Torus.cs\` class implementing \`SDF\` and \`IRayCastable\`
- [ ] Implement distance function with major and minor radius
- [ ] Implement raycast method (quartic equation solution)
- [ ] Add tests and benchmarks
- [ ] Add documentation|enhancement,primitive")

issues+=("Implement Cone SDF|## Description

Add cone primitive with both infinite and bounded variants.

**Tasks:**
- [ ] Create \`Cone.cs\` class
- [ ] Implement infinite cone distance
- [ ] Implement bounded cone distance
- [ ] Implement raycast
- [ ] Add tests and benchmarks|enhancement,primitive")

issues+=("Add Missing Test Coverage|## Description

Many existing features lack proper test coverage.

**Missing Tests:**
- SdfGroup functionality
- CSG operations (Union, Subtraction, Intersection, XOR)
- Transformation support
- Distance function validation tests
- Edge cases and numerical stability

**Tasks:**
- [ ] Create SdfGroupTests.cs
- [ ] Create CSGOperationsTests.cs
- [ ] Create TransformationTests.cs
- [ ] Expand distance validation tests
- [ ] Add edge case tests
- [ ] Add numerical stability tests|testing,high-priority")

# Phase 3: Advanced Features

issues+=("Implement Smooth Blending Operations|## Description

Add smooth min/max operations for smooth union, subtraction, and intersection. Creates organic, blob-like blends between shapes.

**Tasks:**
- [ ] Implement polynomial smooth minimum
- [ ] Implement exponential smooth minimum
- [ ] Add smooth union, subtraction, intersection operations
- [ ] Add tests comparing smooth vs hard operations
- [ ] Add documentation with visual examples

**Reference:** https://iquilezles.org/articles/smin/|enhancement,csg")

issues+=("Implement SDF Modifiers|## Description

Add SDF modification operations that transform existing SDFs.

**Modifiers:**
1. Onion (Hollow shell)
2. Rounding (Add thickness)
3. Elongation (Stretch along axis)
4. Symmetry operations

**Tasks:**
- [ ] Create \`SdfModifiers\` static class
- [ ] Implement each modifier
- [ ] Create modifier wrapper classes
- [ ] Add tests for each modifier
- [ ] Add documentation|enhancement,modifiers")

issues+=("Implement Sphere Marching/Raymarching|## Description

Implement sphere marching algorithm for rendering arbitrary SDFs.

**Tasks:**
- [ ] Create \`SphereMarch\` static class
- [ ] Implement basic sphere marching algorithm
- [ ] Implement normal calculation via gradient
- [ ] Add optimizations (early termination, adaptive step size)
- [ ] Implement soft shadows
- [ ] Implement ambient occlusion
- [ ] Add tests and benchmarks|enhancement,rendering")

issues+=("Implement Spatial Operations|## Description

Add spatial domain operations for creating patterns and complex shapes.

**Operations:**
1. Infinite Repetition
2. Finite Repetition (with bounds)
3. Twist Deformation
4. Bend Deformation
5. Displacement (noise/texture)

**Tasks:**
- [ ] Create \`SpatialOperations\` static class
- [ ] Implement each operation
- [ ] Create composable wrapper classes
- [ ] Add tests
- [ ] Add visual examples

**Reference:** https://iquilezles.org/articles/distfunctions/|enhancement,spatial")

issues+=("Add Ellipsoid SDF|## Description

Add ellipsoid (stretched sphere) primitive.

**Tasks:**
- [ ] Create \`Ellipsoid.cs\`
- [ ] Implement distance function with three radii
- [ ] Implement raycast
- [ ] Add tests and benchmarks|enhancement,primitive")

issues+=("Add Additional Primitives|## Description

Add remaining common SDF primitives.

**Primitives:**
- [ ] Pyramid (4-sided)
- [ ] Prism (triangular, hexagonal)
- [ ] Octahedron
- [ ] Rounded Box
- [ ] Triangle
- [ ] Link/Chain (chained tori)

Each needs distance function, raycast, tests, benchmarks, and documentation.|enhancement,primitive")

# Phase 4: Polish & Documentation

issues+=("Add XML Documentation Comments|## Description

Add comprehensive XML documentation to all public APIs.

**Tasks:**
- [ ] Document all interfaces (ISDF, IRayCastable)
- [ ] Document all classes (SDF, Sphere, Capsule, SdfGroup, new primitives)
- [ ] Document all structs (Ray, RayHitResult)
- [ ] Document all enums (SurfaceHitType)
- [ ] Document all public methods with parameters, returns, and examples
- [ ] Generate XML documentation file for IntelliSense|documentation")

issues+=("Improve Code Quality and Consistency|## Description

Address code quality issues, inconsistencies, and technical debt.

**Tasks:**
- [ ] Standardize variable naming
- [ ] Replace internal fields with proper encapsulation
- [ ] Extract magic numbers to named constants
- [ ] Review and improve error handling
- [ ] Consider modern C# patterns (records, init accessors)
- [ ] Performance optimizations (stackalloc, Span<T>)|refactoring,code-quality")

issues+=("Add API Documentation and Examples|## Description

Create comprehensive documentation and example projects.

**Tasks:**
- [ ] Update README.md with overview and quick start
- [ ] Create documentation site/wiki
- [ ] Document each primitive with formulas and visuals
- [ ] Create example projects (raytracer, visualizer, CSG modeling)
- [ ] Add code samples and tutorials|documentation,examples")

issues+=("Performance Optimization and Benchmarking|## Description

Improve performance testing infrastructure and optimize critical paths.

**Tasks:**
- [ ] Migrate to BenchmarkDotNet
- [ ] Add memory allocation tests
- [ ] Add comparative benchmarks
- [ ] Add regression tests
- [ ] Profile and optimize hot paths
- [ ] Document performance characteristics|performance,benchmarking")

issues+=("Improve SdfGroup Design|## Description

Address design issues with SdfGroup class.

**Issues:**
- Returns float.NaN for empty groups
- No spatial acceleration
- Limited composability

**Tasks:**
- [ ] Decide on empty group behavior
- [ ] Add spatial acceleration (BVH, octree)
- [ ] Add transformation support
- [ ] Consider immutable builder pattern
- [ ] Add tests|enhancement,design")

issues+=("Add Utility Methods|## Description

Add utility methods for common SDF operations.

**Utilities:**
- [ ] CalculateNormal (gradient-based)
- [ ] ClosestPoint
- [ ] Bounds (GetBounds method)
- [ ] Volume/SurfaceArea
- [ ] Sample (3D grid sampling)
- [ ] AmbientOcclusion

Add tests and documentation for all utilities.|enhancement,utilities")

issues+=("Add Marching Cubes Integration|## Description

Add ability to convert SDFs to triangle meshes using Marching Cubes algorithm.

**Tasks:**
- [ ] Implement Marching Cubes algorithm
- [ ] Create Mesh data structure
- [ ] Add configurable/adaptive resolution
- [ ] Export to common formats (OBJ, STL, PLY)
- [ ] Add tests and examples|enhancement,meshing")

issues+=("Add NuGet Package|## Description

Package library for distribution via NuGet.

**Tasks:**
- [ ] Configure package metadata
- [ ] Add package README
- [ ] Configure symbol packages
- [ ] Set up CI/CD for automated publishing
- [ ] Publish to NuGet.org|distribution,packaging")

issues+=("Set Up CI/CD|## Description

Set up continuous integration and deployment.

**Tasks:**
- [ ] Set up GitHub Actions workflow
- [ ] Run tests on every PR (unit, integration, performance)
- [ ] Multi-platform testing (Windows, Linux, macOS)
- [ ] Code coverage reporting
- [ ] Automated NuGet publishing on release
- [ ] Automated documentation generation|infrastructure,testing")

issues+=("Add License and Contribution Guidelines|## Description

Add proper licensing and contribution documentation.

**Tasks:**
- [ ] Add LICENSE file (MIT, Apache 2.0, or similar)
- [ ] Add CONTRIBUTING.md
- [ ] Add CODE_OF_CONDUCT.md
- [ ] Add CHANGELOG.md
- [ ] Add issue templates
- [ ] Add pull request template|documentation,legal")

# Create issues
success_count=0
failed_count=0

for issue_data in "${issues[@]}"; do
    IFS='|' read -r title body labels <<< "$issue_data"
    if create_issue "$title" "$body" "$labels"; then
        ((success_count++))
    else
        ((failed_count++))
    fi
    echo ""
    sleep 1  # Rate limiting
done

echo "=================================================="
echo "Summary:"
echo "  Created: $success_count"
echo "  Failed:  $failed_count"
echo "  Total:   ${#issues[@]}"
echo "=================================================="
