<?php
session_start();
include("function.php");
db_connect();  // Connect to database
?>
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <link rel="stylesheet" href="style/index.css">
    <title>GameWorld</title>
</head>
<header>
    <nav>
        <?php shownav();  // Display navigation menu ?>
    </nav>
</header>
<body>
    <h1>
        <?php
        // Display products in cart or empty message
        if (isset($_SESSION['shopping-cart']) && count($_SESSION['shopping-cart']) > 0) {
            // Loop through cart items and display them
            foreach ($_SESSION['shopping-cart'] as $productId => $numItem) {
                ?>
                <div id="game-container">
                    <?php cart($productId, $numItem);  // Custom function to display cart item ?>
                </div>
                <?php
            }
        } elseif (count($_SESSION['shopping-cart']) == 0) {
            echo "Your shopping cart is empty.";
        }

        // Handle clear cart action
        if (isset($_POST['clear'])) {
            unset($_SESSION['shopping-cart']);  // Clear cart
            init();  // Reinitialize cart (custom function)
            reload();  // Reload page (custom function)
        }
        ?>
    </h1>
    <!-- Cart action buttons -->
    <form method="POST">
        <button name="clear">Clear cart</button>
        <button name="checkout">Checkout</button>
    </form>
</body>
</html>