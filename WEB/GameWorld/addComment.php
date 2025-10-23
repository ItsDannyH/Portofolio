<?php
include("function.php");

// Check if the request is a POST (form submission)
if ($_SERVER["REQUEST_METHOD"] == "POST") {
    $blogId = $_POST['blog_id'];
    $name = $_POST['name'];
    $comment = $_POST['comment'];

    // Attempt to add the comment to the database
    // Note: This uses a custom function; ensure it sanitizes inputs to prevent SQL injection
    if (addComment($blogId, $name, $comment)) {
        // Redirect back to the blog post page on success
        header("Location: blog.php?id=$blogId");
        exit;
    } else {
        // Display error if comment addition fails
        echo "Error adding comment.";
    }
}
?>