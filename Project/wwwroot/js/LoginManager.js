function showError(inputId, message) {
    document.getElementById(inputId + "Error").textContent = message;
}

function clearError(inputId) {
    document.getElementById(inputId + "Error").textContent = "";
}

// ตรวจสอบ username แบบ real-time
document.getElementById("username").addEventListener("input", function () {
    const username = this.value.trim(); // ต้องมีบรรทัดนี้
    if (username === "") {
        showError("username", "Username ไม่สามารถเป็นค่าว่างได้");
    } else if (!/^[A-Za-z0-9]{1,50}$/.test(username)) { // ต้องเป็น {1,50}
        showError("username", "Username ต้องเป็นตัวอักษรอังกฤษหรือตัวเลข 1–50 ตัวอักษร และไม่มีช่องว่าง");
    } else {
        clearError("username");
    }
});

// ตรวจสอบ password แบบ real-time
document.getElementById("password").addEventListener("input", function () {
    const password = this.value.trim();
    // ...
    if (password === "") {
        showError("password", "Password ไม่สามารถเป็นค่าว่างได้");
    } else if (!/^[A-Za-z0-9]{6,20}$/.test(password)) { // ต้องเป็น {6,20}
        showError("password", "Password ต้องเป็นตัวอักษรอังกฤษหรือตัวเลข 6–20 ตัวอักษร และไม่มีช่องว่าง");
    } else {
        clearError("password");
    }
});

// ตรวจสอบเมื่อ submit form
function validateLogin() {
    let isValid = true;

    // 🛑 ต้องมีบรรทัดนี้: ดึงค่าจากฟอร์มก่อนตรวจสอบ
    const username = document.getElementById("username").value.trim();
    const password = document.getElementById("password").value.trim();

    // ตรวจสอบ Username
    if (!/^[A-Za-z0-9]{1,50}$/.test(username)) {
        showError("username", "Username ต้องเป็นตัวอักษรอังกฤษหรือตัวเลข 1–50 ตัวอักษร และไม่มีช่องว่าง");
        isValid = false;
    } else {
        clearError("username");
    }

    // ตรวจสอบ Password
    if (!/^[A-Za-z0-9]{6,20}$/.test(password)) {
        showError("password", "Password ต้องเป็นตัวอักษรอังกฤษหรือตัวเลข 6–20 ตัวอักษร และไม่มีช่องว่าง");
        isValid = false;
    } else {
        clearError("password");
    }

    return isValid;
}