
// Selecting HTML elements
const loginForm = document.getElementById("loginForm");

const loginUsername = document.getElementById("username");
const loginPassword = document.getElementById("password");

const message = document.getElementById("message");

// Check if user is already logged in
if (sessionStorage.getItem("loggedInUser")) {
    window.location.replace("home.html");
}

// Form event
loginForm.addEventListener("submit", function(event) {

    event.preventDefault();

    const enteredUsername = loginUsername.value.trim();
    const enteredPassword = loginPassword.value;

    if (enteredUsername === "" || enteredPassword === "") {
        message.textContent = "Please enter username and password.";
        message.className = "error";
        return;
    }

    // Retrieving registered user
    const storedUser = localStorage.getItem("registeredUser");

    if (storedUser === null) {
        message.textContent = "No account found. Please register first.";
        message.className = "error";
        return;
    }

    const user = JSON.parse(storedUser);

    // Checking login credentials
    if (
        enteredUsername.toLowerCase() === user.username.toLowerCase() &&
        enteredPassword === user.password
    ) {

        // Creating login session
        sessionStorage.setItem("loggedInUser", user.username);

        message.textContent = "Login successful!";
        message.className = "success";

        // Redirecting to home page
        window.location.href = "home.html";

    } else {

        message.textContent = "Invalid username or password.";
        message.className = "error";

    }

});

// Property-way event handling
loginPassword.onchange = function() {
    loginPassword.style.backgroundColor = "#f0f4ff";
};

// Attribute-way event handling
document.querySelector("h1").setAttribute(
    "onclick",
    "this.style.color='blue'"
);
