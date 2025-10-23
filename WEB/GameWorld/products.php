<?php
// Include necessary functions
include("function.php");

// Connect to the database
db_connect();
?>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>GameWorld</title>
    <link rel="stylesheet" href="style/index.css">
</head>
<body>
    <!-- Header Section -->
    <header>
        <nav>
            <?php shownav();  // Display navigation menu ?>
        </nav>
    </header>

    <!-- Sidebar Section -->
    <aside>
        <!-- Dropdown menu for filtering games by platform -->
        <select class="category" name="Platform" id="Platform" onchange="filterPlatform()">
            <option>Select...</option>
            <option value="products.php?platform=pc">PC</option>
            <option value="products.php?platform=ps4">PS4</option>
            <option value="products.php?platform=nintendo">Nintendo</option>
            <option value="products.php?platform=xbox">Xbox</option>
            <option value="products.php">Show all</option>
        </select>
    </aside>

    <!-- Main Content Section -->
    <main>
        <?php
        // Check if a game ID is set in the URL
        if (isset($_GET['id'])) {
            ?>
            <!-- Display single game -->
            <div id="game-container">
                <?php showGame($_GET['id']);  // Show detailed game info ?>
            </div>
            <?php
        } else {
            ?>
            <!-- Display multiple games -->
            <div id="games-container">
                <?php showGames();  // Show list of games ?>
            </div>
            <?php
        }
        ?>
    </main>

    <!-- Footer Section -->
    <footer>
        <!-- Button to scroll to the top of the page -->
        <button onclick="topFunction()" id="myBtn" class="Top" title="Go to top">^</button>
        <!-- Include JavaScript file -->
        <script src="js/main.js"></script>
    </footer>
</body>
</html>