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
    <title>GameWorld</title>
    <link rel="stylesheet" href="style/index.css">
</head>
<body>
    <header>
        <nav>
            <?php shownav();  // Display navigation menu ?>
        </nav>
    </header>

    <aside>
        <!-- Dropdown for filtering blogs by category -->
        <select class="category" name="category" id="category" onchange="filterBlog()">
            <option>Select...</option>
            <option value="blog.php?category=game-review">Game Review</option>
            <option value="blog.php?category=console-review">Console Review</option>
            <option value="blog.php?category=product-review">Product Review</option>
            <option value="blog.php">Show all</option>
        </select>
    </aside>

    <main>
        <section class="BlogContent">
            <h1>Blogs</h1>
            <?php
            // Show "Create Post" link if user is logged in
            if (isset($_SESSION['loggedin']) && $_SESSION['loggedin'] == true) {
                echo '<a href="createBlogPost.php"><h2>Create Post</h2></a>';
            } else {
                echo '<p>Log in or register to create a post.</p>';
            }
            ?>
            <br>
            <?php
            // Display blog posts or a single post based on ID
            if (isset($_GET['id'])) {
                showBlog($_GET['id']);  // Show individual blog post
            } else {
                showBlogs();  // Show all blog posts
            }
            ?>
        </section>
    </main>

    <footer>
        <script src="js/main.js"></script>
    </footer>
</body>
</html>