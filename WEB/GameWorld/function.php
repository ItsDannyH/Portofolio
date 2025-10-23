<?php
session_start();  // Start session for user authentication and cart management

// Function to establish a database connection
// Returns: mysqli connection object or dies on failure
function db_connect() {
    $servername = "localhost";
    $username = "root";
    $password = "";
    $dbname = "GameWorld";

    // Create connection
    $conn = new mysqli($servername, $username, $password, $dbname);

    // Check connection
    if ($conn->connect_error) {
        die("Connection failed: " . $conn->connect_error);
    }
    return $conn;  // Return the connection for reuse
}

// Function to retrieve navigation items from the database
// Returns: Array of navigation items or empty array if none found
function getNavigation() {
    $conn = db_connect();
    $sql = "SELECT * FROM nav";  // Query to get all nav items
    $resource = $conn->query($sql) or die($conn->error);
    if ($resource->num_rows > 0) {
        $navigation = $resource->fetch_all(MYSQLI_ASSOC);
    } else {
        $navigation = array();  // Initialize as empty array if no results
    }
    $conn->close();  // Close connection to free resources
    return $navigation;
}

// Function to retrieve games from the database, optionally filtered by platform
// Parameters: $platform (string, optional) - Platform to filter by (e.g., 'pc', 'ps4')
// Returns: Array of games or empty array if none found
function getGames($platform = false) {
    $conn = db_connect();
    if ($platform === false) {
        $sql = "SELECT * FROM games";  // Get all games
    } else {
        // Use prepared statement for security
        $sql = "SELECT * FROM games WHERE platform = ?";
        $stmt = $conn->prepare($sql);
        $stmt->bind_param("s", $platform);
        $stmt->execute();
        $result = $stmt->get_result();
        if ($result->num_rows > 0) {
            $games = $result->fetch_all(MYSQLI_ASSOC);
        } else {
            $games = array();
        }
        $stmt->close();
        $conn->close();
        return $games;
    }
    $resource = $conn->query($sql) or die($conn->error);
    if ($resource->num_rows > 0) {
        $games = $resource->fetch_all(MYSQLI_ASSOC);
    } else {
        $games = array();  // Initialize as empty array if no results
    }
    $conn->close();
    return $games;
}

// Function to display navigation items
// Outputs: HTML for navigation links
function shownav() {
    $navigationItems = getNavigation();
    if (empty($navigationItems)) {
        echo "No navigation items found.";
        return;
    }
    foreach ($navigationItems as $item) {
        if (isset($item['nav']) && isset($item['label'])) {
            echo '<a href="' . htmlspecialchars($item['nav']) . '">' . htmlspecialchars($item['label']) . '</a>';
        } else {
            echo "Missing 'nav' or 'label' key for a navigation item.";
        }
    }
}

// Function to display games, optionally filtered by platform
// Outputs: HTML for game items
function showGames() {
    $platform = isset($_GET['platform']) ? $_GET['platform'] : false;
    if ($platform) {
        $gameItems = getGames($platform);  // Get games for selected platform
    } else {
        $gameItems = getGames();  // Get all games
    }
    if (empty($gameItems)) {
        echo "No games found.";
        return;
    }
    foreach ($gameItems as $item) {
        if (isset($item['id'], $item['title-game'], $item['price'], $item['link'])) {
            ?>
            <div class="game-item">
                <a href="products.php?id=<?php echo htmlspecialchars($item['id']); ?>">
                    <img src="<?php echo htmlspecialchars($item['link']); ?>" alt="<?php echo htmlspecialchars($item['title-game']); ?>">
                    <p class="title"><?php echo htmlspecialchars($item['title-game']); ?></p>
                    <p class="price"><?php echo htmlspecialchars($item['price']); ?></p>
                </a>
            </div>
            <?php
        } else {
            echo "Missing required keys for a game item.";
        }
    }
}

// Function to display games filtered by platform (basic implementation; assumes $platform is passed or set)
// Note: Original was incomplete; added basic logic assuming a global or passed $platform
// Outputs: HTML for platform-filtered games
function showPlatformGames() {
    global $platform;  // Assuming $platform is set elsewhere; adjust as needed
    $platformGames = getGames($platform);
    if (empty($platformGames)) {
        echo "No games found for this platform.";
        return;
    }
    foreach ($platformGames as $item) {
        if (isset($item['link']) && isset($item['title-game'])) {
            echo '<a href="' . htmlspecialchars($item['link']) . '">' . htmlspecialchars($item['title-game']) . '</a>';
        } else {
            echo "Missing 'link' or 'title-game' key for a game item.";
        }
    }
}

// Function to retrieve a single game by ID
// Parameters: $gameId (int) - ID of the game
// Returns: Array of game data or empty array if not found
function getGame($gameId) {
    $conn = db_connect();
    $sql = "SELECT * FROM games WHERE id = ?";
    $stmt = $conn->prepare($sql);
    $stmt->bind_param("i", $gameId);
    $stmt->execute();
    $result = $stmt->get_result();
    if ($result->num_rows > 0) {
        $game = $result->fetch_assoc();
    } else {
        $game = array();
    }
    $stmt->close();
    $conn->close();
    return $game;
}

// Function to display a single game's details
// Parameters: $gameId (int) - ID of the game
// Outputs: HTML for the game details and order form
function showGame($gameId) {
    $game = getGame($gameId);
    if (empty($game)) {
        echo "Game not found.";
        return;
    }
    ?>
    <div class="product">
        <h3><?php echo htmlspecialchars($game['title-game']); ?></h3>
        <img class="item_img" src="<?php echo htmlspecialchars($game['link']); ?>" alt="<?php echo htmlspecialchars($game['title-game']); ?>">
        <p class="description_item"><?php echo htmlspecialchars($game['description']); ?></p>
    </div>
    <div class="checkout">
        <h3><?php echo htmlspecialchars($game['price']); ?></h3>
        <h4>Free Delivery</h4>
        <h4>Order before 20:00,<br>delivery the next day!</h4>
        <h4>Stock: <?php echo htmlspecialchars($game['stock']); ?></h4>
        <form class="order_item" action="addtocart.php" method="POST">
            <input type="number" name="numItem" min="1" required>
            <input type="hidden" name="productId" value="<?php echo htmlspecialchars($game['id']); ?>">
            <input type="submit" value="Order">
        </form>
    </div>
    <?php
}

// Function to display a game in the cart
// Parameters: $gameId (int) - ID of the game, $amount (int) - Quantity in cart
// Outputs: HTML for cart item
function cart($gameId, $amount) {
    $game = getGame($gameId);
    if (empty($game)) {
        echo "Game not found.";
        return;
    }
    ?>
    <div class="product">
        <h3><?php echo htmlspecialchars($game['title-game']); ?></h3>
        <img class="item_img" src="<?php echo htmlspecialchars($game['link']); ?>" alt="<?php echo htmlspecialchars($game['title-game']); ?>">
        <p class="description_item"><?php echo htmlspecialchars($game['description']); ?></p>
        <h3><?php echo htmlspecialchars($game['price']); ?></h3>
    </div>
    <div class="checkout">
        <h4>Free Delivery</h4>
        <h4>Order before 20:00,<br>delivery the next day!</h4>
        <form action="addtocart.php" method="post">
            <input type="number" name="numItem" value="<?php echo htmlspecialchars($amount); ?>" min="0">
            <input type="hidden" name="productId" value="<?php echo htmlspecialchars($gameId); ?>">
            <input type="submit" value="Update">
        </form>
    </div>
    <?php
}

// Function to handle user login
// Processes POST data and sets session variables
function login() {
    if ($_SERVER["REQUEST_METHOD"] == "POST") {
        if (isset($_POST['username']) && isset($_POST['password']) && !empty($_POST['username']) && !empty($_POST['password'])) {
            $conn = db_connect();
            $username = $_POST['username'];
            $password = $_POST['password'];

            // Use prepared statement for security (note: password should be hashed in production)
            $sql = "SELECT * FROM user WHERE username = ? AND password = ?";
            $stmt = $conn->prepare($sql);
            $stmt->bind_param("ss", $username, $password);
            $stmt->execute();
            $result = $stmt->get_result();

            if ($result->num_rows == 1) {
                $user = $result->fetch_assoc();
                $_SESSION['loggedin'] = true;
                $_SESSION['user'] = $user;
                header("Location: index.php");  // Redirect to home on success
                exit;
            } else {
                echo "Invalid username or password.";
            }
            $stmt->close();
            $conn->close();
        } else {
            echo "Username and password are required.";
        }

        // Handle logout
        if (isset($_POST['logout']) && isset($_SESSION['loggedin']) && $_SESSION['loggedin'] == true) {  // Fixed: Added isset check
            session_destroy();
            header("Location: login.php");
            exit;
        }
    }
}

// Function to handle user registration
// Processes POST data and inserts new user
function register() {
    if ($_SERVER["REQUEST_METHOD"] == "POST") {
        if (isset($_POST['usernameR']) && isset($_POST['passwordR']) && !empty($_POST['usernameR']) && !empty($_POST['passwordR'])) {
            $conn = db_connect();
            $username = $_POST['usernameR'];
            $password = $_POST['passwordR'];  // Note: Hash password in production (e.g., password_hash)

            // Check if username exists (using prepared statement)
            $sql = "SELECT * FROM user WHERE username = ?";
            $stmt = $conn->prepare($sql);
            $stmt->bind_param("s", $username);
            $stmt->execute();
            $result = $stmt->get_result();

            if ($result->num_rows > 0) {
                echo "Username already exists.";
            } else {
                // Insert new user (using prepared statement)
                $sql = "INSERT INTO user (username, password) VALUES (?, ?)";
                $stmt = $conn->prepare($sql);
                $stmt->bind_param("ss", $username, $password);
                if ($stmt->execute()) {
                    header("Location: login.php");  // Redirect on success
                    exit;
                } else {
                    echo "Error registering user.";
                }
            }
            $stmt->close();
            $conn->close();
        } else {
            echo "Username and password are required.";
        }
    }
}

// Debug function to dump variables (for development only)
// Parameters: $var (mixed) - Variable to dump
function dd($var) {
    echo "<pre>";
    var_dump($var);
    echo "</pre>";
}

// Function to reload the page or redirect to a specific address
// Parameters: $address (string, optional) - URL to redirect to; defaults to cart.php
function reload($address = false) {
    if ($address !== false) {
        header("Location: " . $address);
    } else {
        header("Location: cart.php");
    }
    exit;
}

// Function to initialize the shopping cart session
function init() {
    if (!isset($_SESSION['shopping-cart'])) {
        $_SESSION['shopping-cart'] = [];
    }
}

// Function to create a new blog post
// Processes POST data and inserts into database
function createPost() {
    if ($_SERVER["REQUEST_METHOD"] == "POST") {
        $title = $_POST['title'];
        $author = $_POST['author'];
        $date = $_POST['date'];
        $category = $_POST['category'];
        $content = $_POST['content'];

        $conn = db_connect();
        // Using prepared statement for security
        $sql = "INSERT INTO blog (title, author, date, category, content) VALUES (?, ?, ?, ?, ?)";
        $stmt = $conn->prepare($sql);
        $stmt->bind_param("sssss", $title, $author, $date, $category, $content);

        if ($stmt->execute()) {
            header("Location: blog.php");  // Redirect on success
            exit;
        } else {
            echo "Error: " . $conn->error;
        }
        $stmt->close();
        $conn->close();
    }
}

// Function to retrieve blogs from the database, optionally filtered by category
// Parameters: $category (string, optional) - Category to filter by
// Returns: Array of blogs or empty array if none found
function getBlogs($category = false) {
    $conn = db_connect();
    $sql = "SELECT * FROM blog";
    if ($category) {
        $sql .= " WHERE category = ?";
        $stmt = $conn->prepare($sql);
        $stmt->bind_param("s", $category);
        $stmt->execute();
        $result = $stmt->get_result();
        if ($result->num_rows > 0) {
            $blogs = $result->fetch_all(MYSQLI_ASSOC);
        } else {
            $blogs = array();
        }
        $stmt->close();
        $conn->close();
        return $blogs;
    }
    $sql .= " ORDER BY date DESC";
    $resource = $conn->query($sql) or die($conn->error);
    if ($resource->num_rows > 0) {
        $blogs = $resource->fetch_all(MYSQLI_ASSOC);
    } else {
        $blogs = array();
    }
    $conn->close();
    return $blogs;
}

// Function to retrieve a single blog post by ID
// Parameters: $blogId (int) - ID of the blog
// Returns: Array of blog data or false if not found
function getBlog($blogId) {
    $conn = db_connect();
    $sql = "SELECT * FROM blog WHERE id = ?";
    $stmt = $conn->prepare($sql);
    $stmt->bind_param("i", $blogId);
    $stmt->execute();
    $result = $stmt->get_result();
    if ($result->num_rows > 0) {
        $blog = $result->fetch_assoc();
    } else {
        $blog = false;
    }
    $stmt->close();
    $conn->close();
    return $blog;
}

// Function to display blogs, optionally filtered by category
// Outputs: HTML for blog items
function showBlogs() {
    $category = isset($_GET['category']) ? $_GET['category'] : false;
    if ($category) {
        $blogItems = getBlogs($category);
    } else {
        $blogItems = getBlogs();
    }
    if (empty($blogItems)) {
        echo "No blogs found.";
        return;
    }
    foreach ($blogItems as $bItem) {
        if (isset($bItem['id'], $bItem['title'], $bItem['author'], $bItem['date'], $bItem['category'], $bItem['content'])) {
            ?>
            <div class="blog-item">
                <h1 class="titleb"><?php echo htmlspecialchars($bItem['title']); ?></h1>
                <p class="author"><?php echo htmlspecialchars($bItem['author']); ?></p>
                <p class="date"><?php echo htmlspecialchars($bItem['date']); ?></p>
                <p class="categoryb"><?php echo htmlspecialchars($bItem['category']); ?></p>
                <p class="content"><?php echo htmlspecialchars(substr($bItem['content'], 0, 100)) . '...'; ?></p>
                <a href="blog.php?id=<?php echo htmlspecialchars($bItem['id']); ?>">Read more</a>
            </div>
            <?php
        } else {
            echo "Missing data for this blog item.";
        }
    }
}

// Function to display blog categories (basic implementation; assumes $blogCategory is set)
// Outputs: HTML for blog category links
function showBlogCategory() {
    global $blogCategory;  // Assuming $blogCategory is set elsewhere; adjust as needed
    if (empty($blogCategory)) {
        echo "No blog categories found.";
        return;
    }
    foreach ($blogCategory as $bItem) {
        if (isset($bItem['title']) && isset($bItem['author'])) {
            echo '<a href="' . htmlspecialchars($bItem['title']) . '">' . htmlspecialchars($bItem['author']) . ' - ' . htmlspecialchars($bItem['date']) . '</a>';
        } else {
            echo "Missing 'title' or 'author' key for a blog category item.";
        }
    }
}

// Function to display a single blog post and its comments
// Parameters: $blogId (int) - ID of the blog
// Outputs: HTML for the blog post and comment section
function showBlog($blogId) {
    $blogPost = getBlog($blogId);
    if (!$blogPost) {
        echo "Blog post not found.";
        return;
    }
    ?>
    <a href="blog.php"><h1>Go Back</h1></a>
    <div class="blog-item">
        <h1 class="titleb"><?php echo htmlspecialchars($blogPost['title']); ?></h1>
        <p class="author"><?php echo htmlspecialchars($blogPost['author']); ?></p>
        <p class="date"><?php echo htmlspecialchars($blogPost['date']); ?></p>
        <p class="categoryb"><?php echo htmlspecialchars($blogPost['category']); ?></p>
        <p class="content"><?php echo htmlspecialchars($blogPost['content']); ?></p>
    </div>

    <!-- Comment Section -->
    <div class="comment-section">
        <h2>Comments</h2>
        <!-- Display existing comments -->
        <?php
        $comments = getComments($blogId);
        if (!empty($comments)) {
            foreach ($comments as $comment) {
                ?>
                <div class="comment">
                    <h3><?php echo htmlspecialchars($comment['name']); ?> says:</h3>
                    <p><?php echo htmlspecialchars($comment['comment']); ?></p>
                    <!-- Display date and time of the comment -->
                    <h5 class="comment-time"><?php echo htmlspecialchars($comment['created_at']); ?></h5>
                </div>
                <?php
            }
        } else {
            echo "<p>No comments yet.</p>";
        }
        ?>
        <!-- Comment Form -->
        <form action="addComment.php" method="post">
            <input type="hidden" name="blog_id" value="<?php echo htmlspecialchars($blogId); ?>">
            <label for="author">Name:</label><br>
            <input type="text" id="author" name="name" value="<?php echo isset($_SESSION['user']) ? htmlspecialchars($_SESSION['user']['username']) : ''; ?>" required readonly><br>
            <label for="content">Comment:</label><br>
            <textarea id="content" name="comment" rows="4" required></textarea><br>
            <input type="submit" value="Post Comment">
        </form>
    </div>
    <?php
}

// Function to retrieve comments for a blog post
// Parameters: $blogId (int) - ID of the blog
// Returns: Array of comments or empty array if none found
function getComments($blogId) {
    $conn = db_connect();
    $sql = "SELECT * FROM comments WHERE blog_id = ?";
    $stmt = $conn->prepare($sql);
    $stmt->bind_param("i", $blogId);
    $stmt->execute();
    $result = $stmt->get_result();
    $comments = [];
    while ($row = $result->fetch_assoc()) {
        $comments[] = $row;
    }
    $stmt->close();
    $conn->close();
    return $comments;
}

// Function to add a comment to a blog post
// Parameters: $blogId (int) - Blog ID, $name (string) - Commenter's name, $comment (string) - Comment text
// Returns: True on success, false on failure
function addComment($blogId, $name, $comment) {
    $conn = db_connect();
    $sql = "INSERT INTO comments (blog_id, name, comment) VALUES (?, ?, ?)";
    $stmt = $conn->prepare($sql);
    $stmt->bind_param("iss", $blogId, $name, $comment);
    $success = $stmt->execute();
    $stmt->close();
    $conn->close();
    return $success;
}
?>