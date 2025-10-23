<?php
include("function.php");
db_connect();  // Connect to the database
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
    <header>
        <nav>
            <?php shownav();  // Display navigation menu ?>
        </nav>
    </header>
    <main>
        <section class="banner">
            <h1>Korting op 2e hands producten</h1>  <!-- Banner heading -->
        </section>
        <section id="game-container">
            <!-- Display the table of games -->
            <?php showGames();  // Custom function to display games ?>
            <!-- Button to scroll to the top of the page -->
            <button onclick="topFunction()" id="myBtn" class="Top" title="Go to top">^</button>
        </section>
    </main>
    <script src="js/main.js"></script>
</body>
</html>