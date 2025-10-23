<?php
// Handle form submission and perform calculations
if (isset($_POST['Submit'])) {
    // Extract POST data (note: extract() can be risky; consider using $_POST directly for security)
    extract($_POST);
    
    // Default num1 to 0 if empty
    if (empty($_POST['num1'])) {
        $num1 = 0;
    }
    
    // Default num2 to 0 if not root or convert (these operations don't need num2)
    if ($_POST['operator'] != "root" && empty($_POST['num2'])) {
        $num2 = 0;
    }
    if ($_POST['operator'] != "convert" && empty($_POST['num2'])) {
        $num2 = 0;
    }
    
    // Perform calculation based on selected operator
    switch ($operator) {
        case "addition":
            $rounded = $num1 + $num2;
            $result = round($rounded, 2);
            break;
        case "subtract":
            $rounded = $num1 - $num2;
            $result = round($rounded, 2);
            break;
        case "multiply":
            $rounded = $num1 * $num2;
            $result = round($rounded, 2);
            break;
        case "divide":  // Fixed typo: was "devide"
            if ($num2 != 0) {
                $rounded = $num1 / $num2;
                $result = round($rounded, 2);
            } else {
                $result = "ERROR! Unable to divide by zero!";
            }
            break;
        case "convert":
            // Assuming conversion from EUR to KR (Kroner?); adjust rate if needed
            $rounded = $num1 * 1.47;
            $result = round($rounded, 2);
            break;
        case "power":
            $rounded = pow($num1, $num2);
            $result = round($rounded, 2);
            break;
        case "root":
            // Handle negative numbers (square root of negative is imaginary)
            if ($num1 >= 0) {
                $rounded = sqrt($num1);
                $result = round($rounded, 2);
            } else {
                $result = "ERROR! Cannot be negative!";
            }
            break;
    }
}
?>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="keywords" content="HTML, CSS, PHP">
    <meta name="author" content="Danny Janssens">
    <meta name="description" content="Calculator page">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Calculator++</title>
    <link rel="stylesheet" href="style/styleCalculator.css">
</head>
<body>
    <!-- Navigation bar -->
    <div class="topnav">
        <a href="http://localhost/calculator/about.html">Home</a>
        <a class="active" href="http://localhost/calculator/calculator.php">Calculator</a>
        <a href="http://localhost/calculator/contact1.php">Contact</a>
        <a href="http://localhost/calculator/projects.html">Projects</a>
    </div>

    <!-- Main content container -->
    <div class="flex-container">
        <div class="square">
            <div class="content">
                <h1>Calculator++</h1>
                <div class="flex-content">
                    <div class="answer">
                        <?php
                        // Display result or default to 0 if no calculation done
                        if (empty($result)) {
                            echo 0;
                        } else {
                            echo $result;
                        }
                        ?>
                    </div>
                </div>

                <!-- Calculator form -->
                <form method="post" action="calculator.php">
                    <div class="num1">
                        <input type="number" step="any" name="num1" placeholder="First Number" required>
                    </div>
                    <div class="dropdown">
                        <select name="operator" id="operator">
                            <option value="addition">+</option>
                            <option value="subtract">-</option>
                            <option value="multiply">*</option>
                            <option value="divide">/</option>  <!-- Fixed typo: was "devide" -->
                            <option value="power">^</option>
                            <option value="root">√</option>
                            <option value="convert">€ to kr.</option>
                        </select>
                    </div>
                    <div class="num2">
                        <input type="number" step="any" id="num2" name="num2" placeholder="Second Number">
                    </div>
                    <button name="Submit" class="button" id="Submit" type="submit">Calculate</button>
                    <a class="button" href="<?php echo $_SERVER['PHP_SELF']; ?>">Reset</a>
                </form>
            </div>
        </div>
    </div>

    <!-- JavaScript to disable num2 input for operations that don't need it -->
    <script>
        // Get elements
        const operatorSelect = document.getElementById('operator');
        const num2Input = document.getElementById('num2');

        // Listen for changes to the operator dropdown
        operatorSelect.addEventListener('input', function() {
            console.log("Selected option is " + operatorSelect.value);

            // Disable num2 for root or convert operations
            if (operatorSelect.value === "root" || operatorSelect.value === "convert") {
                num2Input.disabled = true;
                num2Input.placeholder = "Field disabled!";
            } else {
                num2Input.disabled = false;
                num2Input.placeholder = "Second Number";
            }
        });
    </script>
</body>
</html>