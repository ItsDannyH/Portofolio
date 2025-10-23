<?php
session_start();

// Initialize shopping cart if not set
if (!isset($_SESSION['shopping-cart'])) {
    $_SESSION['shopping-cart'] = [];
}

// Handle POST request for adding/updating cart
if ($_SERVER["REQUEST_METHOD"] == "POST") {
    if ($_POST["numItem"] < 1) {
        // Remove product from cart if quantity is less than 1
        unset($_SESSION['shopping-cart'][$_POST["productId"]]);
    } else {
        // Add or update product quantity in cart
        $_SESSION['shopping-cart'][$_POST["productId"]] = $_POST["numItem"];
    }
}

// Redirect to cart page
header("Location: cart.php");
exit;
?>