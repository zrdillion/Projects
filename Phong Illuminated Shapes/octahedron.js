// Zach Dillion
// Graphics Assignment 4

// Total number of positions to go over
var numPositions;

// Arrays to hold the position and normal vectors
var positions = [];
var normals = [];

// Function that compiles the vertices and normals for the 
// Octahedron into the positions and normals arrays
function drawOctahedron()
{
    // Top
    octaTri(0, 4, 2);
    octaTri(2, 4, 1);
    octaTri(1, 4, 3);
    octaTri(3, 4, 0);

    // Bottom
    octaTri(0, 2, 5);
    octaTri(2, 1, 5);
    octaTri(1, 3, 5);
    octaTri(3, 0, 5);

    numPositions = positions.length / 4;
}

// Function takes in three numbers and pushes the vertices and normal
// Of a triangular face onto the positions and normals arrays based on the numbers entered
function octaTri(a, b, c)
{
    // All vertices of the octahedron
    var vertices = [
        [0.5, 0.0, 0.0, 1.0],
        [-0.5, 0.0, 0.0, 1.0],
        [0.0, 0.5, 0.0, 1.0],
        [0.0, -0.5, 0.0, 1.0],
        [0.0, 0.0, 0.5, 1.0],
        [0.0, 0.0, -0.5, 1.0]
    ];

    // Holds the vertices and vertex colors of one face of the octahedron
    var indices = [a, b, c];

    // Defining the vertices of the triangle
    const v0 = vertices[a].slice(0,3);
    const v1 = vertices[b].slice(0,3);
    const v2 = vertices[c].slice(0,3);

    // Finding the normal of the triangle
    const normal = computeNormal(v0, v1, v2);

    // Pushing the vertices and normal of one face onto the positions and normals arrays
    for ( var i = 0; i < indices.length; ++i ) {
        positions.push(...vertices[indices[i]] );
        normals.push(...normal);
    }
}