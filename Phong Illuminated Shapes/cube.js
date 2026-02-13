// Zach Dillion
// Graphics Assignment 4

// Total number of positions to go over
var numPositions;

// Arrays to hold the positions and normals vectors
var positions = [];
var normals = [];


// Function that compiles the vertices and normals for the cube
// into the positions and normals arrays
function drawCube() {
    quad(0, 1, 2, 3); // front
    quad(2, 3, 7, 6); // back
    quad(3, 0, 4, 7); // left
    quad(6, 5, 1, 2); // right
    quad(4, 5, 6, 7); // bottom
    quad(5, 4, 0, 1); // top
    
    numPositions = positions.length / 4;
}

// Funtion that takes in four numbers and pushes the vertices and normal
// For a face of a cube onto the positions and normals vectors based on the numbers entered
function quad(a, b, c, d)
{
    // All of the vertices of the cube
    var vertices = [
        [-0.25, -0.25,  -0.25, 1.0],
        [-0.25,  0.25,  -0.25, 1.0],
        [ 0.25,  0.25,  -0.25, 1.0],
        [ 0.25, -0.25,  -0.25, 1.0],
        [-0.25, -0.25,   0.25, 1.0],
        [-0.25,  0.25,   0.25, 1.0],
        [ 0.25,  0.25,   0.25, 1.0],
        [ 0.25, -0.25,   0.25, 1.0],
    ];

    // Holds the vertices of a face of the cube
    var indices = [a, b, c, a, c, d];

    // Defining the vertices of the square
    const v0 = vertices[a].slice(0,3);
    const v1 = vertices[b].slice(0,3);
    const v2 = vertices[c].slice(0,3);
    const v3 = vertices[d].slice(0,3);

    // Finding the normals of the two triangles that make up the square
    const n1 = computeNormal(v0, v1, v2);
    const n2 = computeNormal(v0, v2, v3);

    // Pushing the vertices and normal of one triangle onto the positions
    // And normal arrays
    for ( var i = 0; i < indices.length / 2; ++i ) {
        positions.push(...vertices[indices[i]] );
        normals.push(...n1);
    }
    // Pushing the vertices and normal of the other triangle
    for ( var i = 3; i < indices.length; ++i ) {
        positions.push(...vertices[indices[i]] );
        normals.push(...n2);
    }
}