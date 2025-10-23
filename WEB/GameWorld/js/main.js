console.log("Script loaded");  // Debug log

// Function to filter platform in products page
function filterPlatform() {
    let platform = document.getElementById("Platform").value;
    window.location.href = platform;  // Redirect to filtered URL
}

// Function to filter blog category
function filterBlog() {
    let category = document.getElementById("category").value;
    window.location.href = category;  // Redirect to filtered URL
}

// Get the scroll-to-top button
let mybutton = document.getElementById("myBtn");

// When the user scrolls down 20px from the top, show the button
window.onscroll = function() {
    scrollFunction();
};

function scrollFunction() {
    let mybutton = document.getElementById("myBtn");
    if (document.body.scrollTop > 20 || document.documentElement.scrollTop > 20) {
        mybutton.style.display = "block";
    } else {
        mybutton.style.display = "none";
    }
    console.log("Button visibility updated");
}

// When the user clicks the button, scroll to the top
function topFunction() {
    document.body.scrollTop = 0;  // For Safari
    document.documentElement.scrollTop = 0;  // For Chrome, Firefox, IE, Opera
}