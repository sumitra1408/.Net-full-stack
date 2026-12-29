
// Selecting HTML elements
const registerForm = document.getElementById("registerForm");

const fullName = document.getElementById("fullName");
const username = document.getElementById("username");
const email = document.getElementById("email");
const password = document.getElementById("password");
const confirmPassword = document.getElementById("confirmPassword");

const message = document.getElementById("message");

// Form event using addEventListener()
registerForm.addEventListener("submit", function(event) {

    event.preventDefault();

    // Reading input values
    const nameValue = fullName.value.trim();
    const usernameValue = username.value.trim();
    const emailValue = email.value.trim();
    const passwordValue = password.value;
    const confirmValue = confirmPassword.value;

    // Checking empty fields
    if (
        nameValue === "" ||
        usernameValue === "" ||
        emailValue === "" ||
        passwordValue === "" ||
        confirmValue === ""
    ) {
        message.textContent = "Please fill all fields.";
        message.className = "error";
        return;
    }

    // Checking email format
    const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

    if (!emailPattern.test(emailValue)) {
        message.textContent = "Enter a valid email address.";
        message.className = "error";
        return;
    }

    // Checking password length
    if (passwordValue.length < 6) {
        message.textContent = "Password must contain at least 6 characters.";
        message.className = "error";
        return;
    }

    // Checking password matching
    if (passwordValue !== confirmValue) {
        message.textContent = "Passwords do not match.";
        message.className = "error";
        return;
    }

    // Checking existing username
    const existingUser = JSON.parse(
        localStorage.getItem("registeredUser")
    );

    if (
        existingUser &&
        existingUser.username.toLowerCase() === usernameValue.toLowerCase()
    ) {
        message.textContent = "Username already exists.";
        message.className = "error";
        return;
    }

    // Creating user object
    const user = {
        fullName: nameValue,
        username: usernameValue,
        email: emailValue,
        password: passwordValue
    };

    // Saving details in Local Storage
    localStorage.setItem(
        "registeredUser",
        JSON.stringify(user)
    );

    message.textContent = "Registration successful!";
    message.className = "success";

    // Redirecting to login page
    setTimeout(function() {
        window.location.href = "login.html";
    }, 1000);

});

// Keyboard event
password.addEventListener("keyup", function() {

    if (password.value.length >= 6) {
        password.style.borderColor = "green";
    } else {
        password.style.borderColor = "red";
    }

});

// Mouse event
document.querySelector(".container").addEventListener("mouseenter", function() {
    this.style.backgroundColor = "#f8f9ff";
});

document.querySelector(".container").addEventListener("mouseleave", function() {
    this.style.backgroundColor = "white";
});
