using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace MysteryNumber
{
    public partial class Form1 : Form
    {

        Random genarateRandomValue = new Random();
        // Variables for game parameters
        int ValueStartAt = 0;
        int ValueStopAt = 0;
        int ValueRandom = 0;
        int m_selectIndex = 0;
        int ValueAttempts = 0;
        int wrongattempt = 0;
        int left = 0;
        int maxtrackbar = 0;
        int Valueguess = 0;
        int gamesPlayed = 1;

        // Audio-related variables
        [DllImport("winmm.dll")]
        private static extern int mciSendString(string strCommand, StringBuilder strReturn, int iReturnLength, IntPtr hwndCallback);
        bool audioIsGestopt;


        public Form1()
        {
            InitializeComponent();

        }

        #region code!?

        private void Form1_Load(object sender, EventArgs e)
        {
            // Initialization tasks when the form loads
            startup();
            this.BackColor = Color.LightBlue; // Lightorange is not a selectable colour, I put LightBlue instead.
            tbxNameDjan.BackColor = Color.LightBlue; // ^
            this.Text = "Danny Janssens";
            btnShowGameDJan.Top = pbxStartPictureDJan.Height - 20;
            btnShowGameDJan.Left = pbxStartPictureDJan.Left - 230;

            pbxGoodDjan.Left = gbxSetupDjan.Left;
            pbxBadDjan.Left = gbxSetupDjan.Left;
            pbxStartPictureDJan.Left = gbxSetupDjan.Left;

            lblNameDjan.Left = label6.Right;
            tbxNameDjan.Left = label6.Right;
            cbxTestDjan.Left = label6.Right;

            pbxBadDjan.Visible = false;
            pbxGoodDjan.Visible = false;

            // Initialize games played label
            lblGamesPlayedDjan.Text = "Games Played: 1";
            lblGamesPlayedDjan.AutoSize = true;
        }

        private void txbStartDjan_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow only numeric input for the starting value textbox
            e.Handled = !char.IsNumber(e.KeyChar);

            // Check if game parameters are filled before enabling game controls
            if (string.IsNullOrEmpty(txbStartDjan.Text) || string.IsNullOrEmpty(txbStopDjan.Text) || string.IsNullOrEmpty(cbxNumberOfAttemptsDjan.Text))
            {
                MessageBox.Show("Fill in the values");
                return;
            }
            else
            {
                gbxPlayDjan.Enabled = true;
                lblGamesPlayedDjan.Enabled = true;
                ValueStartAt = Convert.ToInt32(txbStartDjan.Text);
                ValueStopAt = Convert.ToInt32(txbStopDjan.Text);
                

                // Generate a random number within the specified range
                ValueRandom = genarateRandomValue.Next(ValueStartAt, ValueStopAt);
                scroll();
                rtbLoggingDjan.AppendText("Guess the random number" + "\n");
            }
        }

        private void txbStopDjan_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow only numeric input for the stopping value textbox
            e.Handled = !char.IsNumber(e.KeyChar);
        }

        private void txbGuessDjan_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow only numeric input for the guess value textbox
            e.Handled = !char.IsNumber(e.KeyChar);
        }
        private void btnStartDjan_Click(object sender, EventArgs e)
        {
            {

                // Set default values if the test checkbox is checked
                if (cbxTestDjan.Checked)
                {
                    txbStartDjan.Text = "1";
                    txbStopDjan.Text = "10";
                    cbxNumberOfAttemptsDjan.Text = "5";
                }
                // Check if the input values are valid before starting the game
                if (!ValidateStartStopValues() || string.IsNullOrEmpty(cbxNumberOfAttemptsDjan.Text))
                {
                    return;
                }

            }
            if (string.IsNullOrEmpty(txbStartDjan.Text) || string.IsNullOrEmpty(txbStopDjan.Text) || string.IsNullOrEmpty(cbxNumberOfAttemptsDjan.Text))
            {
                MessageBox.Show("fill in the values");
                return;

            }
            // Parse start and stop values
            if (int.TryParse(txbStartDjan.Text, out int startValue) && int.TryParse(txbStopDjan.Text, out int stopValue))
            {
                try
                {
                    // Check if start value is greater than or equal to stop value
                    if (startValue >= stopValue)
                    {
                        MessageBox.Show("Start value should be less than stop value. Swapping the values!");
                        // Swap start and stop values
                        txbStartDjan.Text = stopValue.ToString();
                        txbStopDjan.Text = startValue.ToString();
                    }

                    gbxPlayDjan.Enabled = true;
                    ValueStartAt = startValue;
                    ValueStopAt = stopValue;

                    // Generate a random number within the specified range
                    ValueRandom = genarateRandomValue.Next(ValueStartAt, ValueStopAt);
                    scroll();
                    rtbLoggingDjan.AppendText("Guess the random number" + "\n");
                }
                catch (Exception)
                {
                    MessageBox.Show("Swapped the values!", "Info", MessageBoxButtons.OK );
                }
            }
            else
            {
                MessageBox.Show("Invalid input. Please enter valid numeric values.");
            }

        // Enable game controls
        gbxPlayDjan.Enabled = true;
            lblResultDjan.Enabled = true;
            txbGuessDjan.Enabled = true;
            trbTemperatureDjan.Enabled = true;
            btnGuessDjan.Enabled = true;
            prbAttemptsDjan.Enabled = true;
            label7.Enabled=true;
            label8.Enabled=true;
            lblNumberLeftDjan.Enabled=true;
            label9.Enabled=true;
            lblWrongDjan.Enabled=true;
            label6.Enabled=true;
            label4.Enabled=true;
            label5.Enabled = true;
            prbWrongDjan.Enabled=true;
            scroll();
            rtbLoggingDjan.AppendText("the game strarted" + "\n");
            // Update the label displaying games played
            lblGamesPlayedDjan.Text = "Games Played: " + gamesPlayed.ToString();
        }
        private bool ValidateStartStopValues()
        {
            if (!int.TryParse(txbStartDjan.Text, out int startValue) || startValue < 0)
            {
                MessageBox.Show("Please enter a valid non-negative number for the Start At value.");
                return false;
            }

            if (!int.TryParse(txbStopDjan.Text, out int stopValue) || stopValue < 0)
            {
                MessageBox.Show("Please enter a valid non-negative number for the Stop At value.");
                return false;
            }

            return true;
        }
        // Handles the selected index change event of the attempts combo box
        private void cbxNumberOfAttemptsDjan_SelectedIndexChanged(object sender, EventArgs e)
        {
            attemptsselectindex();
        }

        // Sets the number of attempts based on the selected index
        private void attemptsselectindex()
        {
            m_selectIndex = cbxNumberOfAttemptsDjan.SelectedIndex;

            switch (m_selectIndex)
            {
                case 0:
                    ValueAttempts = 5;
                    left = 5;
                    break;
                case 1:

                    ValueAttempts = 10;
                    left = 10;
                    break;
                case 2:
                    ValueAttempts = 20;
                    left = 20;
                    break;
                case 3:

                    ValueAttempts = 50;
                    left = 50;
                    break;
                case 4:

                    ValueAttempts = 100;
                    left = 100;
                    break;
            }
        }

        // Handles the click event when the guess button is clicked
        private void btnGuessDjan_Click(object sender, EventArgs e)
        {
            {
                // Continue with processing the guess
                wrongattempt++;
                ValueAttempts--;

                // Check if the input is a valid integer
                if (!int.TryParse(txbGuessDjan.Text, out int userValue))
                {
                    MessageBox.Show("Please enter a valid number.");
                    return;
                }

                // Check if the input is a non-negative number
                if (userValue < 0)
                {
                    MessageBox.Show("Please enter a non-negative number.");
                    return;
                }

                // Update progress bars based on the number of attempts
                int maxpgbDjan = 100 / left * (ValueAttempts);
                int procentpgbDjan = maxpgbDjan;
                prbAttemptsDjan.Value = Math.Max(prbAttemptsDjan.Minimum, Math.Min(prbAttemptsDjan.Maximum, procentpgbDjan));

                int maxpgbwrong = 100 / left * (wrongattempt);
                int pgbworngDjan = maxpgbwrong;
                prbWrongDjan.Value = Math.Max(prbWrongDjan.Minimum, Math.Min(prbWrongDjan.Maximum, pgbworngDjan));

                lblNumberLeftDjan.Text = ValueAttempts.ToString();
                lblWrongDjan.Text = wrongattempt.ToString();

                // Set Valueguess based on the valid user input
                Valueguess = userValue;

                // Code related to handling the guess
                maxtrackbar = ValueRandom;
                trbTemperatureDjan.Maximum = ValueRandom;

                // Check if the guess is equal to the maximum value of the trackbar
                if (Valueguess == trbTemperatureDjan.Maximum)
                {
                    // Play Temple audio
                    Temple();
                    trbTemperatureDjan.Value = trbTemperatureDjan.Maximum;
                }
                // Check if the guess is greater than the maximum value of the trackbar
                else if (Valueguess > trbTemperatureDjan.Maximum)
                {
                    // Play Moof audio
                    Moof();
                    int adjustedValue = trbTemperatureDjan.Maximum - Math.Max(0, Valueguess - trbTemperatureDjan.Maximum);
                    trbTemperatureDjan.Value = Math.Max(trbTemperatureDjan.Minimum, adjustedValue);
                    scroll();
                    rtbLoggingDjan.SelectionColor = Color.Red;
                    rtbLoggingDjan.AppendText("Wrong!" + "\n");
                    lblResultDjan.Text = "Wrong!";
                }
                // Default case if the guess is within the valid range
                else
                {
                    // Play Moof audio
                    Moof();
                    trbTemperatureDjan.Value = Valueguess;
                    scroll();
                    rtbLoggingDjan.SelectionColor = Color.Red;
                    rtbLoggingDjan.AppendText("wrong" + "\n");
                    lblResultDjan.Text = "Wrong!";
                }

                // Check if the guess is equal to the random value
                if (Valueguess == ValueRandom)
                {
                    // Display winning message
                    pbxGoodDjan.Visible = true;
                    this.BackColor = Color.Green;
                    lblResultDjan.Text = "Win!";
                    DialogResult d = MessageBox.Show("You won! Good job " + tbxNameDjan.Text + "!", "Win", MessageBoxButtons.OK);
                    if (d == DialogResult.OK)
                    {
                        // Increment games played
                        gamesPlayed++;

                        // Reset relevant variables before resetting the game
                        ValueAttempts = 0;
                        wrongattempt = 0;

                        // Reset the game
                        ResetGame();
                        return; // Exit the method to avoid processing the guess after the game is won
                    }
                }

                // Check if the game is lost before processing the guess
                if (ValueAttempts == 0)
                {
                    // Display losing message
                    pbxBadDjan.Visible = true;
                    this.BackColor = Color.Red;
                    lblResultDjan.Text = "Lost";
                    DialogResult d = MessageBox.Show("You lost! better luck next time " + tbxNameDjan.Text + "!", "Loser", MessageBoxButtons.OK);
                    if (d == DialogResult.OK)
                    {
                        // Increment games played
                        gamesPlayed++;

                        // Reset relevant variables before resetting the game
                        ValueAttempts = 0;
                        wrongattempt = 0;

                        // Reset the game
                        ResetGame();
                        return; // Exit the method to avoid processing the guess after the game is lost
                    }       
                }
            }
        }

            // Handles the click event when the about button is clicked
        private void btnAboutDjan_Click(object sender, EventArgs e)
        {
            scroll();
            rtbLoggingDjan.AppendText("You need to put in the game parameters and guess the number, goodluck!" + "\n");

        }

        // Handles the click event when the locate button is clicked
        private void btnLocateDjan_Click(object sender, EventArgs e)
        {
            scroll();
            rtbLoggingDjan.AppendText(Application.StartupPath + "\n");
        }

        // Handles the click event when the cheat button is clicked
        private void btnCheatDjan_Click(object sender, EventArgs e)
        {
            scroll();
            rtbLoggingDjan.AppendText("random value is" + " " + ValueRandom + "\n");
        }

        // Handles the click event when the clear button is clicked
        private void btnClearDjan_Click(object sender, EventArgs e)
        {
            scroll();
            rtbLoggingDjan.Clear();
            rtbLoggingDjan.AppendText("Logging Cleared" + "\n");
        }

        // Scrolls the rich text box to the caret position
        private void scroll()
        {
            rtbLoggingDjan.ScrollToCaret();
        }

        // Plays the Temple audio if sound is not muted
        private void Temple()
        {
            if (cbxMuteDjan.Checked == false)
            {
                mciSendString("close MediaFile", null, 0, IntPtr.Zero);
                audioIsGestopt = true;
                string m_location;
                m_location = Application.StartupPath;
                m_location = m_location + "\\..\\..\\snd\\Temple.aiff";
                mciSendString("open \"" + m_location + "\" type mpegvideo alias MediaFile", null, 0, IntPtr.Zero);
                mciSendString("play MediaFile", null, 0, IntPtr.Zero);
                audioIsGestopt = false;
            }
        }
        private void startup()
        {
            if (cbxMuteDjan.Checked == false)
            {
                mciSendString("close MediaFile", null, 0, IntPtr.Zero);
                audioIsGestopt = true;
                string m_location;
                m_location = Application.StartupPath;
                m_location = m_location + "\\..\\..\\snd\\windows.mp3";
                mciSendString("open \"" + m_location + "\" type mpegvideo alias MediaFile", null, 0, IntPtr.Zero);
                mciSendString("play MediaFile", null, 0, IntPtr.Zero);
                audioIsGestopt = false;
            }
        }

        // Plays the Moof audio if sound is not muted
        private void Moof()
        {
            if (cbxMuteDjan.Checked == false)
            {
                mciSendString("close MediaFile", null, 0, IntPtr.Zero);
                audioIsGestopt = true;
                string m_location;
                m_location = Application.StartupPath;
                m_location = m_location + "\\..\\..\\snd\\moof.aiff";
                mciSendString("open \"" + m_location + "\" type mpegvideo alias MediaFile", null, 0, IntPtr.Zero);
                mciSendString("play MediaFile", null, 0, IntPtr.Zero);
                audioIsGestopt = false;
            }
        }


        private void btnShowGameDJan_Click(object sender, EventArgs e)
        {
            pbxStartPictureDJan.Visible = false;
            btnShowGameDJan.Visible = false;
            lblNameDjan.Visible = false;
            tbxNameDjan.Visible = false;
            cbxTestDjan.Visible = false;
            lblGamesPlayedDjan.Text = "Games Played: " + gamesPlayed.ToString();
        }

        private void tbxNameDjan_Enter(object sender, EventArgs e)
        {
            if (tbxNameDjan.Text == "Enter your name...")
            {
                tbxNameDjan.Text = string.Empty;
            }
        }
        private void ResetGame()
        {
            // Reset all relevant variables and UI components to their initial state
            txbStartDjan.Text = "";
            txbStopDjan.Text = "";
            lblNumberLeftDjan.Text = ValueAttempts.ToString();
            lblWrongDjan.Text = wrongattempt.ToString();
            cbxNumberOfAttemptsDjan.SelectedIndex = -1;
            pbxBadDjan.Visible = false;
            pbxGoodDjan.Visible = false;
            this.BackColor = Color.LightBlue;
            prbAttemptsDjan.Value = prbAttemptsDjan.Minimum;
            prbWrongDjan.Value = prbWrongDjan.Minimum;

            gbxPlayDjan.Enabled = false;
            lblResultDjan.Enabled = false;
            txbGuessDjan.Enabled = false;
            trbTemperatureDjan.Enabled = false;
            btnGuessDjan.Enabled = false;
            prbAttemptsDjan.Enabled = false;
            label7.Enabled = false;
            label8.Enabled = false;
            lblNumberLeftDjan.Enabled = false;
            label9.Enabled = false;
            lblWrongDjan.Enabled = false;
            label6.Enabled = false;
            label4.Enabled = false;
            label5.Enabled = false;
            prbWrongDjan.Enabled = false;
            lblGamesPlayedDjan.Enabled = false;
        }

        #endregion

    }
}