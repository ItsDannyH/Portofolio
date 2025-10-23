<?php
// Handle form submission
if ($_SERVER['REQUEST_METHOD'] == "POST") {
    // Extract POST data (note: extract() can be risky; consider using $_POST directly)
    extract($_POST);
    
    // Check if required fields are empty (fixed: was assignment '=' instead of comparison '==')
    if ($firstname == "" || $lastname == "" || $gender == "" || $email == "" || $website == "" || $day == "" || $month == "" || $year == "") {
        $errorMessage = "Please fill in all required fields.";
    } else {
        // Build result string with submitted data
        $result = "<li><strong>First Name: </strong>" . htmlspecialchars($firstname) . "</li>";
        $result .= "<li><strong>Last Name: </strong>" . htmlspecialchars($lastname) . "</li>";
        $result .= "<li><strong>Gender: </strong>" . htmlspecialchars($gender) . "</li>";
        $result .= "<li><strong>Email: </strong>" . htmlspecialchars($email) . "</li>";
        $result .= "<li><strong>Favorite Website: </strong>" . htmlspecialchars($website) . "</li>";
        $result .= "<li><strong>Birthday (Day): </strong>" . htmlspecialchars($day) . "</li>";
        $result .= "<li><strong>Birthday (Month): </strong>" . htmlspecialchars($month) . "</li>";
        $result .= "<li><strong>Birthday (Year): </strong>" . htmlspecialchars($year) . "</li>";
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
        <a class="active" href="http://localhost/calculator/contact.php">Contact</a>
        <a href="http://localhost/calculator/projects.html">Projects</a>
    </div>

    <!-- Main content -->
    <div class="container">
        <div style="text-align: center;">
            <h2>Contact Us</h2>
            <div class="square">
                <div class="answer">
                    <?php
                    // Display result or welcome message
                    if (!empty($result)) {
                        echo $result;
                    } else {
                        echo "<h3>Please fill in the form to see your answers here:</h3>";
                    }
                    ?>
                </div>
            </div>

            <!-- Error message display -->
            <div class="error-message">
                <?php
                if (isset($errorMessage)) {
                    echo "<p>" . htmlspecialchars($errorMessage) . "</p>";
                }
                ?>
            </div>
        </div>

        <!-- Contact form -->
        <div class="row">
            <div class="column">
                <form action="<?php echo $_SERVER['PHP_SELF']; ?>" method="post">
                    <label for="gender">Gender</label>
                    <select id="Gender" name="gender" required>
                        <option value="">Select...</option>
                        <option value="male">Male</option>
                        <option value="female">Female</option>
                        <option value="other">Other</option>
                    </select>

                    <label for="firstname">First Name</label>
                    <input type="text" name="firstname" placeholder="Your name.." required>

                    <label for="lastname">Last Name</label>
                    <input type="text" name="lastname" placeholder="Your last name.." required>

                    <label for="email">Email</label>
                    <input type="email" name="email" placeholder="Your email" required>

                    <label for="website">Favorite Website</label>
                    <input type="url" name="website" placeholder="website.." required>

                    <label for="bday">Your birthday..</label>
                    <input type="number" name="day" placeholder="Day" required>
                    <input type="number" name="month" placeholder="Month" required>
                    <input type="number" name="year" placeholder="Year" required>

                    <div class="buttons">
                        <button type="submit" class="button" value="Submit">Submit</button>
                        <a class="button" href="<?php echo $_SERVER['PHP_SELF']; ?>">Reset</a>
                    </div>
                </form>
            </div>
        </div>
    </div>
</body>
</html>