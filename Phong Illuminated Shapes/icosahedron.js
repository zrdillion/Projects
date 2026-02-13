// Zach Dillion
// Graphics Assignment 4

// Total numner of vertices to go over
var numPositions;

// Arrays to hold the position and normal vectors
var positions = [];
var normals = [];

// Function that compiles the vertices and normals for the 
// Icosahedron into the positions and normals arrays
function drawIcosahedron()
{
    // Creating each face
    tri(0, 1, 2);
    tri(2, 0, 3);
    tri(3, 2, 7);
    tri(7, 3, 6);
    tri(6, 5, 3);
    tri(5, 0, 3);
    tri(4, 0, 5);
    tri(0, 1, 4);

    tri(8, 9, 10);
    tri(9, 7, 10);
    tri(10, 7, 6);
    tri(11, 10, 6);
    tri(10, 8, 11);
    tri(4, 8, 11);
    tri(1, 8, 4);
    tri(9, 1, 8);
    tri(2, 9, 7);
    tri(1, 9, 2);
    tri(6, 11, 5);
    tri(5, 4, 11);

    numPositions = positions.length / 4;
}

// Function takes in three numbers and pushes the vertices and normal
// Of a triangular face onto the positions and colors arrays based on the numbers entered
function tri(a, b, c)
{
    // All vertices of the icosahedron
    var vertices = [
        [0.0, 0.25, 0.4045, 1.0],
        [0.25, 0.4045, 0.0, 1.0],
        [0.4045, 0.0, 0.25, 1.0],
        [0.0, -0.25, 0.4045, 1.0],
        [-0.25, 0.4045, 0.0, 1.0],
        [-0.4045, 0.0, 0.25, 1.0],
        [-0.25, -0.4045, 0.0, 1.0],
        [0.25, -0.4045, 0.0, 1.0],
        [0.0, 0.25, -0.4045, 1.0],
        [0.4045, 0.0, -0.25, 1.0],
        [0.0, -0.25, -0.4045, 1.0],
        [-0.4045, 0.0, -0.25, 1.0]
    ];

    // Holds the vertices of one face of the icosahedron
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