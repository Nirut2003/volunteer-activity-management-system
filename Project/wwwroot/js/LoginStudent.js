function showError(inputId, message) {
    // ต้องแน่ใจว่าองค์ประกอบที่มี id เป็น 'inputId + "Error"' มีอยู่จริง
    const errorElement = document.getElementById(inputId + "Error");
    if (errorElement) {
        errorElement.textContent = message;
    }
}

function clearError(inputId) {
    const errorElement = document.getElementById(inputId + "Error");
    if (errorElement) {
        errorElement.textContent = "";
    }
}

// ตรวจสอบ username แบบ real-time
document.getElementById("username").addEventListener("input", function () {
    const username = this.value.trim();
    if (username === "") {
        showError("username", "Username ไม่สามารถเป็นค่าว่างได้");
    } else if (!/^[A-Za-z0-9]{8,50}$/.test(username)) {
        showError("username", "Username ต้องเป็นตัวอักษรอังกฤษหรือตัวเลข 8–50 ตัวอักษร และไม่มีช่องว่าง");
    } else {
        clearError("username");
    }
});

// ตรวจสอบ password แบบ real-time
document.getElementById("password").addEventListener("input", function () {
    const password = this.value.trim();
    // อนุญาตตัวอักษร A-Z, a-z, 0-9 และตัวอักษรพิเศษ @ $ ! % * ? &
    const passwordRegex = /^[A-Za-z0-9@$!%*?&]{8,20}$/;

    if (password === "") {
        showError("password", "Password ไม่สามารถเป็นค่าว่างได้");
    } else if (!passwordRegex.test(password)) {
        showError("password", "Password ต้องมีความยาว 8–20 ตัวอักษร และสามารถใช้ตัวอักษรพิเศษ @ $ ! % * ? & ได้");
    } else {
        clearError("password");
    }
});

// ตรวจสอบเมื่อ submit form
function validateLogin() {
    let isValid = true;

    const username = document.getElementById("username").value.trim();
    const password = document.getElementById("password").value.trim();

    // Password Regex (ต้องตรงกับที่ใช้ในการตรวจสอบ real-time)
    const passwordRegex = /^[A-Za-z0-9@$!%*?&]{8,20}$/;

    // Username
    if (!/^[A-Za-z0-9]{8,50}$/.test(username)) {
        showError("username", "Username ต้องเป็นตัวอักษรอังกฤษหรือตัวเลข 8–50 ตัวอักษร และไม่มีช่องว่าง");
        isValid = false;
    } else {
        clearError("username");
    }

    // Password
    if (!passwordRegex.test(password)) {
        showError("password", "Password ต้องมีความยาว 8–20 ตัวอักษร และสามารถใช้ตัวอักษรพิเศษ @ $ ! % * ? & ได้");
        isValid = false;
    } else {
        clearError("password");
    }

    // ตรวจสอบค่าว่าง (เนื่องจาก required ถูกกำหนดไว้ใน HTML ด้วย แต่อันนี้ช่วยแสดงข้อความ error)
    if (username === "") {
        showError("username", "Username ไม่สามารถเป็นค่าว่างได้");
        isValid = false;
    }
    if (password === "") {
        showError("password", "Password ไม่สามารถเป็นค่าว่างได้");
        isValid = false;
    }


    return isValid;
}