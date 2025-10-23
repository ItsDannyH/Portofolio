<?php
use Random\Engine\Secure;  // Note: This import seems unused; remove if not needed

// Include necessary functions
include("function.php");

// Connect to the database
db_connect();

// Function to create a new forum post
createPost();  // Custom function to handle post creation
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
    <!-- Navigation Section -->
    <nav class="nav">
        <?php shownav();  // Display navigation menu ?>
    </nav>

    <!-- Main Content Section -->
    <section class="BlogContentCreate">
        <h2>Create a New Forum Post</h2>
        <!-- Form to create a new post -->
        <form action="createBlogPost.php" method="post">
            <label for="title">Title:</label><br>
            <input type="text" id="title" name="title" required><br>

            <label for="author">Author:</label><br>
            <input type="text" id="author" name="author" required><br>

            <label for="date">Date:</label><br>
            <input type="date" id="date" name="date" required><br>

            <label for="category">Category:</label><br>
            <!-- Dropdown menu for selecting category -->
            <select id="category" name="category" required>
                <option value="">Select Category</option>
                <option value="game-review">Game Review</option>
                <option value="console-review">Console Review</option>
                <option value="product-review">Product Review</option>
            </select><br>

            <label for="content">Post:</label><br>
            <!-- Text area for entering post content -->
            <textarea id="content" name="content" rows="4" required></textarea><br>

            <!-- Submit button -->
            <input type="submit" value="Submit">
        </form>
    </section>

    <!-- JavaScript Section -->
    <script src="js/main.js"></script>
</body>
</html>