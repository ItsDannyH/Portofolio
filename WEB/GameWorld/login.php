<?php
include "function.php";
login();  // Handle login functionality
?>
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>GameWorld</title>
    <link rel="stylesheet" href="style/index.css">
</head>
<header>
    <nav>
        <?php shownav();  // Display navigation menu ?>
    </nav>
</header>
<body>
    <div class="login-container">
        <h2>Login or</h2>
        <a href="register.php"><h2>Register</h2></a>
        <form action="login.php" method="post">
            <label for="username">Username:</label><br>
            <input type="text" id="username" name="username" required><br>

            <label for="password">Password:</label><br>
            <input type="password" id="password" name="password" required><br>

            <input type="submit" value="Login">
        </form>
        <?php
        // Display logout form if logged in
        if (isset($_SESSION['loggedin']) && $_SESSION['loggedin'] == true) {
            ?>
            <form action="login.php" method="post">
                <input type="submit" name="logout" value="Logout">
            </form>
            <?php
        } else {
            ?>
            <p>You are currently logged out. Log in or register an account.</p>
            <?php
        }
        ?>
    </div>
    <br>
</body>
</html>