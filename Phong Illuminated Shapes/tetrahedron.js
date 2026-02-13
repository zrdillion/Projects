// Zach Dillion
// Graphics Assignment 4

// Total numner of positions to go over
var numPositions;

// Arrays to hold the position and normal vectors
var positions = [];
var normals = [];

// Function that compiles the vertices and normals for the
// Tetrahedron into the positions and normal arrays
function drawTetrahedron()
{
    tetraTri(0, 1, 2);
    tetraTri(1, 2, 3);
    tetraTri(2, 3, 0);
    tetraTri(3, 0, 1);

    numPositions = positions.length / 4;
}

// Function takes in three numbers and pushes the vertices and normal
// Of a triangular face onto the positions and normals arrays based on the numbers entered
function tetraTri(a, b, c) 
{
    // All of the vertices of a tetrahedron
    var vertices = [
        [ 0.25,  0.25,  0.25, 1.0],
        [-0.25, -0.25,  0.25, 1.0],
        [-0.25,  0.25, -0.25, 1.0],
        [ 0.25, -0.25, -0.25, 1.0]
    ];

    // Holds the vertices of a triangular face
    const indices = [a, b, c];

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