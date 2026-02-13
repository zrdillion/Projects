// Zach Dillion
// Graphics Assignment 4

// Total number of vertices to go over
var numPositions;

// Arrays to hold the position and normal vectors
var positions = [];
var  normals = [];

// Function that compiles the vertices and normals for the 
// Dodecahedron into the positions and normals arrays
function drawDodecahedron()
{
    // Creating all faces
    pentagon(0, 1, 2, 3, 4);
    pentagon(4, 5, 6, 7, 0);
    pentagon(9, 1, 0, 7, 8);
    pentagon(11, 5, 4, 3, 10);
    pentagon(12, 13, 14, 15, 16);
    pentagon(16, 17, 18, 19, 12);
    pentagon(10, 13, 12, 19, 11);
    pentagon(8, 17, 16, 15, 9);
    pentagon(5, 11, 19, 18, 6);
    pentagon(6, 18, 17, 8, 7);
    pentagon(1, 9, 15, 14, 2);
    pentagon(2, 14, 13, 10, 3);

    numPositions = positions.length / 4;
}

// Function that takes in five numbers and creates a pentagon based on those numbers
// By pushing the vertices and normals of a face onto the positions and colors arrays
function pentagon(a, b, c, d, e)
{
    // All of the vertices of a dodecahedron
    var vertices = [
        [0.0, -0.25, 0.6545, 1.0],
        [-0.4045, -0.4045, 0.4045, 1.0],
        [-0.6545, 0.0, 0.25, 1.0],
        [-0.4045, 0.4045, 0.4045, 1.0],
        [0, 0.25, 0.6545, 1.0],
        [0.4045, 0.4045, 0.4045, 1.0],
        [0.6545, 0, 0.25, 1.0],
        [0.4045, -0.4045, 0.4045, 1.0],
        [0.25, -0.6545, 0.0, 1.0],
        [-0.25, -0.6545, 0.0, 1.0],
        [-0.25, 0.6545, 0.0, 1.0],
        [0.25, 0.6545, 0.0, 1.0],
        [0.0, 0.25, -0.6545, 1.0],
        [-0.4045, 0.4045, -0.4045, 1.0],
        [-0.6545, 0.0, -0.25, 1.0],
        [-0.4045,-0.4045,-0.4045, 1.0],
        [0.0, -0.25, -0.6545, 1.0],
        [0.4045,-0.4045,-0.4045, 1.0],
        [0.6545, 0.0, -0.25, 1.0],
        [0.4045,0.4045,-0.4045, 1.0]
    ];


    // Holds the vertices and vertex normals of one
    // Pentagonal face of the dodecahedron
    var indices = [a, b, c, a, c, e, c, d, e];

    // Defining the five vertices of the pentagon
    const v0 = vertices[a].slice(0,3);
    const v1 = vertices[b].slice(0,3);
    const v2 = vertices[c].slice(0,3);
    const v3 = vertices[d].slice(0,3);
    const v4 = vertices[e].slice(0,3);

    // Computing the normals of the three
    // Triangles comprising the pentagon
    const n1 = computeNormal(v0, v1, v2);
    const n2 = computeNormal(v0, v2, v4);
    const n3 = computeNormal(v2, v3, v4);



    // Pushing the vertices and normals onto the positions and normals arrays
    // First triangle
    for ( var i = 0; i < indices.length / 3; i++ ) {
        positions.push(...vertices[indices[i]] );
        normals.push(...n1);
    }
    // Second triangle
    for (var i = 3; i < (indices.length / 3) * 2; i++){
        positions.push(...vertices[[indices[i]]]);
        normals.push(...n2);
    }
    // Last triangle
    for (var i = 6; i < indices.length; i++){
        positions.push(...vertices[[indices[i]]]);
        normals.push(...n3);
    }
}