
// Retrieving login session
const loggedInUser = sessionStorage.getItem("loggedInUser");

// Preventing direct access
if (!loggedInUser) {

    window.location.replace("login.html");

} else {

    // Retrieving user details
    const storedUser = localStorage.getItem("registeredUser");

    if (!storedUser) {
        sessionStorage.removeItem("loggedInUser");
        window.location.replace("login.html");
    } else {

        const user = JSON.parse(storedUser);

        if (user.username !== loggedInUser) {
            sessionStorage.removeItem("loggedInUser");
            window.location.replace("login.html");
        } else {

            // Displaying user information
            document.getElementById("welcome").innerHTML =
                "Welcome, " + escapeHTML(user.fullName) + "!";

            document.getElementById("homeName").textContent = user.fullName;

            document.getElementById("homeUsername").textContent = user.username;

            document.getElementById("homeEmail").textContent = user.email;

        }
    }
}

// Safe display of user-provided text in innerHTML
function escapeHTML(value) {
    return String(value).replace(/[&<>"']/g, function(character) {
        return {
            "&": "&amp;",
            "<": "&lt;",
            ">": "&gt;",
            '"': "&quot;",
            "'": "&#39;"
        }[character];
    });
}

// Logout functionality
const logoutButton = document.getElementById("logoutBtn");

logoutButton.addEventListener("click", function() {

    // Removing login session
    sessionStorage.removeItem("loggedInUser");

    // Redirecting to login page
    window.location.replace("login.html");

});

// DOM manipulation
const changeButton = document.getElementById("changeBtn");

changeButton.onclick = function() {

    // Changing content using textContent
    const demoText = document.getElementById("demoText");

    demoText.textContent = "Message changed successfully!";

    // Changing CSS dynamically
    demoText.style.color = "green";
    demoText.style.fontWeight = "bold";

    // Creating a new HTML element
    const newParagraph = document.createElement("p");

    newParagraph.textContent = "This element was created using JavaScript DOM.";

    newParagraph.id = "createdParagraph";

    document.getElementById("newElement").appendChild(newParagraph);

};

// Removing created element on double click
document.getElementById("newElement").addEventListener("dblclick", function() {

    const createdParagraph = document.getElementById("createdParagraph");

    if (createdParagraph) {
        createdParagraph.remove();
    }

});

// Mouse event
document.getElementById("demoText").addEventListener("mouseover", function() {

    this.style.backgroundColor = "#eeeeff";

});

document.getElementById("demoText").addEventListener("mouseout", function() {

    this.style.backgroundColor = "white";

});

// Storage method demonstrations:
// sessionStorage.clear(); // Clears all session storage for this tab.
// localStorage.removeItem("registeredUser"); // Removes the registered account.
// localStorage.clear(); // Clears all local storage for this website.
