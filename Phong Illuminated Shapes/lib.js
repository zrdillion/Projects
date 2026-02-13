// Compile Shader
function compileShader(source, type) {
    const shader = gl.createShader(type);
    gl.shaderSource(shader, source);
    gl.compileShader(shader);
    if (!gl.getShaderParameter(shader, gl.COMPILE_STATUS)) {
        console.error("Shader compile failed: " + gl.getShaderInfoLog(shader));
        gl.deleteShader(shader);
        return null;
    }
    return shader;
}

// Create Program
function createProgram(vsSource, fsSource) {
    const vertexShader = compileShader(vsSource, gl.VERTEX_SHADER);
    const fragmentShader = compileShader(fsSource, gl.FRAGMENT_SHADER);

    const program = gl.createProgram();
    gl.attachShader(program, vertexShader);
    gl.attachShader(program, fragmentShader);
    gl.linkProgram(program);

    if (!gl.getProgramParameter(program, gl.LINK_STATUS)) {
        console.error("Program linking failed: " + gl.getProgramInfoLog(program));
        return null;
    }

    gl.useProgram(program);
    return program;
}

//Set buffer
function setBuffer(prog, attribute_data, attribute_name, size) {
    const vertexBuffer = gl.createBuffer();
    gl.bindBuffer(gl.ARRAY_BUFFER, vertexBuffer);
    gl.bufferData(gl.ARRAY_BUFFER, new Float32Array(attribute_data), gl.STATIC_DRAW);

    const loc = gl.getAttribLocation(prog, attribute_name);
    gl.vertexAttribPointer(loc, size, gl.FLOAT, false, 0, 0);
    gl.enableVertexAttribArray(loc);

    // Safety unbind
    gl.bindBuffer(gl.ARRAY_BUFFER, null);
}

// Function that finds the normal of a triangle using the three vertices it takes in
// I used AI to help with the math for this function
function computeNormal(v0, v1, v2) {
    // v0, v1, v2 are [x, y, z] arrays

    // Defining U vector
    const u = [
        v1[0] - v0[0],
        v1[1] - v0[1],
        v1[2] - v0[2]
    ];

    // Defining V vector
    const v = [
        v2[0] - v0[0],
        v2[1] - v0[1],
        v2[2] - v0[2]
    ];

    // Cross product u × v
    let normal = [
        u[1]*v[2] - u[2]*v[1],
        u[2]*v[0] - u[0]*v[2],
        u[0]*v[1] - u[1]*v[0]
    ];

    // Normalize the vector
    const length = Math.hypot(normal[0], normal[1], normal[2]) || 1.0;
    normal[0] /= length;
    normal[1] /= length;
    normal[2] /= length;

    return normal; // [nx, ny, nz]
}