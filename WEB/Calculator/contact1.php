<?php
// Handle form submission
if ($_SERVER['REQUEST_METHOD'] == "POST") {
    // Get POST data directly (safer than extract)
    $gender = $_POST["gender"] ?? '';
    $firstname = $_POST["firstname"] ?? '';
    $lastname = $_POST["lastname"] ?? '';
    $email = $_POST["email"] ?? '';
    $phonenumber = $_POST["phonenumber"] ?? '';
    $message = $_POST["message"] ?? '';
    
    // Validate required fields
    if (empty($email)) {
        $greeting = 'Please fill in all the required fields.';
        $youremail = '';
        $phonenumber = '';
    } else {
        $greeting = "Thank you $firstname $lastname for contacting Rezixt Gaming";
        $youremail = "Your email is: $email";
        $phonenumber = "Your phone number is: $phonenumber";
    }
}
?>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="keywords" content="HTML, CSS, PHP">
    <meta name="author" content="Danny">
    <meta name="description" content="Contact form">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Calculator++</title>
    <link rel="stylesheet" href="style/main.css">
    <link rel="stylesheet" href="style/styleContact.css">
</head>
<body>
    <!-- Navigation bar -->
    <div class="topnav">
        <a href="http://localhost/calculator/about.html">Home</a>
        <a href="http://localhost/calculator/calculator.php">Calculator</a>
        <a class="active" href="http://localhost/calculator/contact1.php">Contact</a>
        <a href="http://localhost/calculator/projects.html">Projects</a>
    </div>

    <!-- Main content -->
    <div class="content">
        <div class="square">
            <h1>Calculator++</h1>
            <div class="flex-content">
                <div class="answer">
                    <div class="row">
                        <?php
                        // Display result or welcome message
                        if (!empty($result)) {
                            echo htmlspecialchars($result);
                        } else {
                            echo "<h3>Please fill in the form to see your answers here:</h3>";
                        }
                        ?>

                        <!-- Display greeting and details -->
                        <p><?php echo htmlspecialchars($greeting); ?></p>
                        <p><?php echo htmlspecialchars($youremail); ?></p>
                        <p><?php echo htmlspecialchars($phonenumber); ?></p>
                    </div>
                </div>
            </div>
        </div>

        <!-- Contact form -->
        <div class="column">
            <form method="post">
                <label for="gender">Select your gender</label>
                <select name="gender" id="gender">
                    <option value="" disabled selected>Select your gender</option>
                    <option value="male">Male</option>
                    <option value="female">Female</option>
                    <option value="other">Other</option>
                </select>

                <label for="firstname">Fill in your first name</label>
                <input type="text" name="firstname" placeholder="Fill in your first name">

                <label for="lastname">Enter your last name</label>
                <input type="text" name="lastname" placeholder="Fill in your last name">

                <label for="email">Fill in your email address</label>
                <input type="email" name="email" placeholder="Fill in your email address" required>

                <label for="phonenumber">Enter your phone number</label>
                <input type="tel" name="phonenumber" placeholder="Enter your phone number">

                <label for="message">Enter a message</label>
                <textarea name="message" placeholder="Enter a message" rows="5"></textarea>

                <button type="submit" class="button" value="Submit">Submit</button>
                <a class="button" href="<?php echo $_SERVER['PHP_SELF']; ?>">Reset</a>
            </form>
        </div>
    </div>
</body>
</html>