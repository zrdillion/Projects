// Zach Dillion
// Graphics Assignment 4

let mat4 = glMatrix.mat4;
let vec3 = glMatrix.vec3;

// Initializing the canvas
const canvas = document.getElementById('webglCanvas');
const gl = canvas.getContext('webgl');

// Vertex Shader Code
// I used AI with help implementing this
const vsSource = `
    attribute vec4 a_position;
    attribute vec3 a_normal;

    uniform mat4 model;
    uniform mat4 view;
    uniform mat4 projection;

    varying vec3 vNormal;
    varying vec3 vFragPos;

    void main() {
        vec4 worldPosition = model * a_position;
        vFragPos = worldPosition.xyz;
        vNormal = mat3(model) * a_normal;

        gl_Position = projection * view * worldPosition;
    }
`;

// Fragment Shader Code
// The brass material properties are hard coded, so everything 
// Appears as brass, I used ChatGPT for help implementing this
const fsSource = `
    precision mediump float;

    varying vec3 vNormal;
    varying vec3 vFragPos;

    uniform vec3 uLightPos;
    uniform vec3 uViewPos;
    uniform vec3 uLightColor;

    void main() {
        // ===== Brass material properties =====
        vec3 ambientColor  = vec3(0.329412, 0.223529, 0.027451);
        vec3 diffuseColor  = vec3(0.780392, 0.568627, 0.113725);
        vec3 specularColor = vec3(0.992157, 0.941176, 0.807843);
        float shininess    = 27.8;

        // Ambient
        vec3 ambient = ambientColor * uLightColor;

        // Diffuse
        vec3 norm = normalize(vNormal);
        vec3 lightDir = normalize(uLightPos - vFragPos);
        float diff = max(dot(norm, lightDir), 0.0);
        vec3 diffuse = diff * diffuseColor * uLightColor;

        // Specular
        float specularStrength = 0.5;
        vec3 viewDir = normalize(uViewPos - vFragPos);
        vec3 reflectDir = reflect(-lightDir, norm);
        float spec = pow(max(dot(viewDir, reflectDir), 0.0), shininess);
        vec3 specular = spec * specularColor * uLightColor;

        vec3 result = ambient + diffuse + specular;
        gl_FragColor = vec4(result, 1.0);
    }
`;

// Creating the program
const program = createProgram(vsSource, fsSource);

gl.useProgram(program);
gl.enable(gl.DEPTH_TEST);

// Setting the light position, view position, and light color position locations
const lightPosLoc   = gl.getUniformLocation(program, "uLightPos");
const viewPosLoc    = gl.getUniformLocation(program, "uViewPos");
const lightColorLoc = gl.getUniformLocation(program, "uLightColor");

gl.uniform3fv(lightPosLoc, [2.0, 2.0, 2.0]);
gl.uniform3fv(viewPosLoc,  [0.0, 0.0, 2.0]);
gl.uniform3fv(lightColorLoc, [1.0, 1.0, 1.0]);

// Setting the model, view and projection matrix locations
const modelMatrix = gl.getUniformLocation(program, "model");
const viewMatrixLoc = gl.getUniformLocation(program, "view");
const projMatrixLoc = gl.getUniformLocation(program, "projection");

// Defining the view matrix
const view = mat4.create();
mat4.lookAt(view, [0,0,2], [0,0,0], [0,1,0]);

// Defining the projection matrix
const projection = mat4.create();
mat4.perspective(projection, Math.PI/4, canvas.width/canvas.height, 0.1, 10.0);

// Sending the view and projection matrices to the shader
gl.uniformMatrix4fv(viewMatrixLoc, false, view);
gl.uniformMatrix4fv(projMatrixLoc, false, projection);
var model = mat4.create();

// Unbinds the previous buffer and creates a new buffer when changing the displayed shape
function updateGeometry()
{
    // Unbinding the buffer
    gl.bindBuffer(gl.ARRAY_BUFFER, null);
    // Setting the buffers
    setBuffer(program, positions, "a_position", 4);
    setBuffer(program, normals, "a_normal", 3);
}

// Function that clears the canvas and renders the shape
function render() {
    model = mat4.create();
    gl.clearColor(1.0, 1.0, 1.0, 1.0);
    gl.enable(gl.DEPTH_TEST);
    gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
    
    gl.uniformMatrix4fv(modelMatrix, false, model);
    gl.drawArrays(gl.TRIANGLES, 0, numPositions);
}

// Function that rotates the shape in the z direction and rerenders the scene
function rotateZ() {
    gl.clearColor(1.0, 1.0, 1.0, 1.0);
    gl.enable(gl.DEPTH_TEST);
    gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
    mat4.rotateZ(model, model, (45*(Math.PI/180)));

    gl.uniformMatrix4fv(modelMatrix, false, model);
    gl.drawArrays(gl.TRIANGLES, 0, numPositions);
}

// Function that rotates the shape in the y direction and rerenders the scene
function rotateY() {
    gl.clearColor(1.0, 1.0, 1.0, 1.0);
    gl.enable(gl.DEPTH_TEST);
    gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
    mat4.rotateY(model, model, (45*(Math.PI/180)));

    gl.uniformMatrix4fv(modelMatrix, false, model);
    gl.drawArrays(gl.TRIANGLES, 0, numPositions);
}

// Function that rotates the shape in the x direction and rerenders the scene
function rotateX() {
    gl.clearColor(1.0, 1.0, 1.0, 1.0);
    gl.enable(gl.DEPTH_TEST);
    gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
    mat4.rotateX(model, model, (45*(Math.PI/180)));

    gl.uniformMatrix4fv(modelMatrix, false, model);
    gl.drawArrays(gl.TRIANGLES, 0, numPositions);
}

// Function that rotates the shape in the negative z direction and rerenders the scene
function rotateNegZ() {
    gl.clearColor(1.0, 1.0, 1.0, 1.0);
    gl.enable(gl.DEPTH_TEST);
    gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
    mat4.rotateZ(model, model, (-45*(Math.PI/180)));

    gl.uniformMatrix4fv(modelMatrix, false, model);
    gl.drawArrays(gl.TRIANGLES, 0, numPositions);
}

// Function that rotates the shape in the negative y direction and rerenders the scene
function rotateNegY() {
    gl.clearColor(1.0, 1.0, 1.0, 1.0);
    gl.enable(gl.DEPTH_TEST);
    gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
    mat4.rotateY(model, model, (-45*(Math.PI/180)));

    gl.uniformMatrix4fv(modelMatrix, false, model);
    gl.drawArrays(gl.TRIANGLES, 0, numPositions);
}

// Function that rotates the shape in the negative x direction and rerenders the scene
function rotateNegX() {
    gl.clearColor(1.0, 1.0, 1.0, 1.0);
    gl.enable(gl.DEPTH_TEST);
    gl.clear(gl.COLOR_BUFFER_BIT | gl.DEPTH_BUFFER_BIT);
    mat4.rotateX(model, model, (-45*(Math.PI/180)));

    gl.uniformMatrix4fv(modelMatrix, false, model);
    gl.drawArrays(gl.TRIANGLES, 0, numPositions);
}

// Function to load the cube onto the canvas
function loadCube() {
    positions = [];
    normals = [];
    drawCube();
    updateGeometry();
    render();
}

// Funciton to load the tetrahedron onto the canvas
function loadTetrahedron() {
    positions = [];
    normals = [];
    drawTetrahedron();
    updateGeometry();
    render();
}

// Function to load the octahedron onto the canvas
function loadOctahedron() {
    positions = [];
    normals = [];
    drawOctahedron();
    updateGeometry();
    render();
}

// Function to load the dodecahedron onto the canvas
function loadDodecahedron() {
    positions = [];
    normals = [];
    drawDodecahedron();
    updateGeometry();
    render();
}

// Function to load the icosahedron onto the canvas
function loadIcosahedron() {
    positions = [];
    normals = [];
    drawIcosahedron();
    updateGeometry();
    render();
}

// Event listeners for the buttons
document.getElementById("btnRotZ").addEventListener("click", rotateZ);
document.getElementById("btnRotY").addEventListener("click", rotateY);
document.getElementById("btnRotX").addEventListener("click", rotateX);
document.getElementById("btnRotNegZ").addEventListener("click", rotateNegZ);
document.getElementById("btnRotNegY").addEventListener("click", rotateNegY);
document.getElementById("btnRotNegX").addEventListener("click", rotateNegX);
document.getElementById("btnCube").addEventListener("click", loadCube);
document.getElementById("btnTetra").addEventListener("click", loadTetrahedron);
document.getElementById("btnOcta").addEventListener("click", loadOctahedron);
document.getElementById("btnDodeca").addEventListener("click", loadDodecahedron);
document.getElementById("btnIcosa").addEventListener("click", loadIcosahedron);