using DragRacerPrep;
using System;
//FileHandling
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Xml.Serialization;

//libs 2023

namespace APPR_TheRace_23SD_BPRJ_S2
{
    public partial class Form1 : Form
    {
        //objects
        csRacerBase obRacerOne = new csRacerBase();
        csRacerBase obRacerTwo = new csRacerBase();
        csRacerBase obRacerThree = new csRacerBase();
        csRacerBase obRacerFour = new csRacerBase();

        //globals average position calculation, modify to class properties
        double racerOneTotalPositions = 0;//store total of all races
        double racerTwoTotalPositions = 0;
        double racerThreeTotalPositions = 0;
        double racerFourTotalPositions = 0;
        double thisRacerAveragerRacePosition = 0; //used for all racers once finished
        int nrOfRaces = 0;//start with the first race, this is not zero

        //globals race
        int laneLength = 0;
        int finishedPosition = 0;
        bool positionsReset = false;
        int raceTime = 0;
        int raceNumber = 0;
        int minSpeed = 0;
        int maxSpeed = 0;

        //globals fileHandling
        string relativeFileDirectory = "";
        string storedFileName = "";

        //graph init
        System.Drawing.Pen DrawingPen = new System.Drawing.Pen(System.Drawing.Color.Black, 0.1f);
        System.Drawing.Graphics formGraphics;

        //graph variables
        int xStartPosRacerOne;
        int yStartPosRacerOne;
        int xStartPosRacerTwo;
        int yStartPosRacerTwo;
        int xStartPosRacerThree;
        int yStartPosRacerThree;
        int xStartPosRacerFour;
        int yStartPosRacerFour;
        int xEndPos;
        int yEndPos;

        private bool setupRacers = false;


        public Form1()
        {
            InitializeComponent();

            tbcMainDkal.SelectedIndexChanged += tbcMainDkal_SelectedIndexChanged;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitApplication();

            InitGraph();
            InitDrawingGlobals();

            InitializeTrackBars();

            rtbAbout.AppendText("Thanks to Dick van Kalsbeek for making this application.");

            // Get the current date
            string currentDate = DateTime.Now.ToString("MMMM dd, yyyy");

            // Display the MessageBox
            MessageBox.Show($"Welcome! Today's date is {currentDate}.\nCreated by: Dick van Kalsbeek & Danny Janssens", "Welcome");
        }
        private void InitializeTrackBars()
        {
            // Initialize track bars for setting speed limits
            // Minimum speed track bar settings
            trbMinSpeedDjan.Minimum = 500;
            trbMinSpeedDjan.Maximum = 750;
            trbMinSpeedDjan.Value = 500;

            trbMaxSpeedDjan.Minimum = 750; 
            trbMaxSpeedDjan.Maximum = 800;
            trbMaxSpeedDjan.Value = 750;

            // Subscribe to the Scroll event of the track bars
            trbMinSpeedDjan.Scroll += TrbMinSpeedDjan_Scroll;
            trbMaxSpeedDjan.Scroll += TrbMaxSpeedDjan_Scroll;

            // Update the text boxes with the initial values of the track bars
            txbMinSpeed.Text = trbMinSpeedDjan.Value.ToString();
            txbMaxSpeed.Text = trbMaxSpeedDjan.Value.ToString();
        }
        private void TrbMinSpeedDjan_Scroll(object sender, EventArgs e)
        {
            // Update the corresponding text box with the current value of the track bar
            txbMinSpeed.Text = trbMinSpeedDjan.Value.ToString();
        }

        private void TrbMaxSpeedDjan_Scroll(object sender, EventArgs e)
        {
            // Update the corresponding text box with the current value of the track bar
            txbMaxSpeed.Text = trbMaxSpeedDjan.Value.ToString();
        }


        // Initializes the application settings.
        private void InitApplication()
        {
            this.Text = "The Race - BPRJ - by Danny Janssens" + " - " + obRacerOne.version + " - " + Application.ProductVersion;

            //setup the tabcontrol that the tabs will not show, dirty trick but..
            tbcMainDkal.Appearance = TabAppearance.FlatButtons;
            tbcMainDkal.ItemSize = new Size(0, 1);
            tbcMainDkal.SizeMode = TabSizeMode.Fixed;
            tbcMainDkal.SelectedIndex = 0;


            //first get the location of the .doc directory
            relativeFileDirectory = Application.StartupPath + "\\..\\..\\doc\\";

            pbxRacerOneTrace.Visible = false;
            pbxRacerTwoTrace.Visible = false;
            pbxRacerThreeTrace.Visible = false;
            pbxRacerFourTrace.Visible = false;  

            ResetPositions();
        }


        private void mspMainViewTheRaceDkal_Click(object sender, EventArgs e)
        {
            // Methods to switch between different tabs
            tbcMainDkal.SelectedTab = tbpTheRaceDkal;
        }

        private void mspMainViewStatsDkal_Click(object sender, EventArgs e)
        {
            tbcMainDkal.SelectedTab = tbpSetupAndStatisticsDkal;
        }

        private void mspMainViewLoggingDkal_Click(object sender, EventArgs e)
        {
            tbcMainDkal.SelectedTab = tbpLoggingDkal;
        }

        private void btnSetUpRacers_Click(object sender, EventArgs e)
        {
            try
            {
                laneLength = pnlStartPositionsDkal.Left + pnlStartPositionsDkal.Width + pnlFinishLineDkal.Left + pnlFinishLineDkal.Width;

                tmrMain.Interval = Convert.ToInt32(txbTrackSpeed.Text);

                minSpeed = Convert.ToInt32(txbMinSpeed.Text);
                maxSpeed = Convert.ToInt32(txbMaxSpeed.Text);

                SetUpRacersDkal();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers for track speed, min speed, and max speed.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Optionally, you can log or handle the exception further if needed
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }


        // Sets up the racers with the specified track speed, minimum speed, and maximum speed.
        private void SetUpRacersDkal()
        {
            obRacerOne.setSpeed(minSpeed, maxSpeed);
            obRacerTwo.setSpeed(minSpeed, maxSpeed);
            obRacerThree.setSpeed(minSpeed, maxSpeed);
            obRacerFour.setSpeed(minSpeed, maxSpeed);

            obRacerOne.calculateStepSize(laneLength);
            obRacerTwo.calculateStepSize(laneLength);
            obRacerThree.calculateStepSize(laneLength);
            obRacerFour.calculateStepSize(laneLength);

            lblRacerOneSpeed.Text = obRacerOne.GetTunedRacerSpeed.ToString();
            lblRacerTwoSpeed.Text = obRacerOne.GetTunedRacerSpeed.ToString(); // Corrected, set to racer one
            lblRacerThreeSpeed.Text = obRacerThree.GetTunedRacerSpeed.ToString();
            lblRacerFourSpeed.Text = obRacerFour.GetTunedRacerSpeed.ToString();

            lblRacerOneStep.Text = obRacerOne.GetStepSizePerTick.ToString();
            lblRacerTwoStep.Text = obRacerTwo.GetStepSizePerTick.ToString();
            lblRacerThreeStep.Text = obRacerThree.GetStepSizePerTick.ToString();
            lblRacerFourStep.Text = obRacerFour.GetStepSizePerTick.ToString();

            obRacerOne.racerName = "Jockey1";
            obRacerTwo.racerName = "Jockey2";
            obRacerThree.racerName = "Jockey3";
            obRacerFour.racerName = "Jockey4";

            UpdateSettings();
        }

        private void mspMainViewSetupDkal_Click(object sender, EventArgs e)
        {
            tbcMainDkal.SelectedTab = tbpSetupAndStatisticsDkal;

            this.Height = Convert.ToInt32(455 * 0.75) + 21;
            this.Width = Convert.ToInt32(1191 * 0.75) + 10;
        }

        private void tmrMain_Tick(object sender, EventArgs e)
        {
            raceTime++;

            if (raceTime > 666)
            {
                raceTime = 0;
            }
            else
            {
                lblRaceTime.Text = raceTime.ToString();
            }
            // Update positions of racers during the race
            UpdatePositionsDkal();
            // Modify racer speeds dynamically
            ModifySpeedDynamically();
            // Draw horizontal graph of the race progress
            DrawGraphHorizontally();
            // Update trace positions of racers
            UpdateTracePosition(pbxRacerOneDkal, pbxRacerOneTrace);
            UpdateTracePosition(pbxRacerTwoDkal, pbxRacerTwoTrace);
            UpdateTracePosition(pbxRacerThreeDkal, pbxRacerThreeTrace);
            UpdateTracePosition(pbxRacerFourDkal, pbxRacerFourTrace);
        }

        // Updates the positions of all racers during the race.
        private void UpdatePositionsDkal()
        {
            // Update positions of racers
            UpdatePosAndFinishRacerOne();
            UpdatePosAndFinishRacerTwo();
            UpdatePosAndFinishRacerThree();
            UpdatePosAndFinishRacerFour();

            // Finalize the race if all racers finished
            FinalizeRace();

            LogActivity("Updating racer positions.");
        }

        // Finalizes the race and displays the race results.
        private void FinalizeRace()
        {
            if (obRacerOne.racerFinished &&
                obRacerTwo.racerFinished &&
                obRacerThree.racerFinished &&
                obRacerFour.racerFinished)
            {
                tmrMain.Enabled = false; // Stop the timer
                positionsReset = false; // Reset the positions flag
                rtbRaceResults.AppendText("Race Results:\n");

                // Append race results for each racer
                rtbRaceResults.AppendText($"Racer 1 finished at position {lblRacerOneFinishedPosition.Text}\n");
                rtbRaceResults.AppendText($"Racer 2 finished at position {lblRacerTwoFinishedPosition.Text}\n");
                rtbRaceResults.AppendText($"Racer 3 finished at position {lblRacerThreeFinishedPosition.Text}\n");
                rtbRaceResults.AppendText($"Racer 4 finished at position {lblRacerFourFinishedPosition.Text}\n");

                // Increment race count
                nrOfRaces++;
                lblNrOfRaces.Text = nrOfRaces.ToString();

                LogActivity("Race finalized.");

            }
        }

        // TODO: Handle the case when the real-time position behaves unexpectedly. Add problem reporting.
        private void UpdatePosAndFinishRacerFour()
        {
            // Variables for calculating average position change
            double m_prevRacerAveragePosition = 0;

            if (pbxRacerFourDkal.Left > pnlFinishLineDkal.Left + 10)
            {
                if (obRacerFour.racerFinished == false)
                {
                    obRacerFour.racerFinished = true; // Mark the racer as finished
                  
                    // Increment finished position
                    finishedPosition++;
                    lblRacerFourFinishedPosition.Text = finishedPosition.ToString();

                    // Calculate total positions and average position
                    racerFourTotalPositions = racerFourTotalPositions + finishedPosition;
                    m_prevRacerAveragePosition = thisRacerAveragerRacePosition; // Save prev result and compare later
                    thisRacerAveragerRacePosition = Math.Round(racerFourTotalPositions / nrOfRaces, 1);
                    lblRacerFourAverage.Text = thisRacerAveragerRacePosition.ToString();

                    // Check for position change and update accordingly
                    if (thisRacerAveragerRacePosition > m_prevRacerAveragePosition)
                    {
                        lblRacerFourRankUpDown.Text = "up";
                        lblRacerFourRankUpDown.ForeColor = Color.Lime;
                    }
                    else if (thisRacerAveragerRacePosition < m_prevRacerAveragePosition)
                    {
                        lblRacerFourRankUpDown.Text = "down";
                        lblRacerFourRankUpDown.ForeColor = Color.Red;
                    }
                    else
                    {
                        lblRacerFourRankUpDown.Text = "same";
                        lblRacerFourRankUpDown.ForeColor = Color.Blue;
                    }

                    rtbRaceResults.AppendText("Race: " + raceNumber.ToString() + " > position: " + finishedPosition.ToString() + " > racer 4 " + " > race time: " + raceTime.ToString() + "\n");
                }
            }
            else
            {
                // Execute until finished
                obRacerFour.calculateCurrentPosition();
                pbxRacerFourDkal.Left = obRacerFour.GetActualPositionInLaneRounded;

                lblRacerFourStepActual.Text = obRacerFour.GetTunedRacerSpeed.ToString();
            }
        }
        // Similar methods for updating positions and finishing status of other racers
        // UpdatePosAndFinishRacerThree(), UpdatePosAndFinishRacerTwo(), UpdatePosAndFinishRacerOne()
        // Have similar structure, updating positions, finishing status, and calculating average position
        private void UpdatePosAndFinishRacerThree()
        {
            double m_prevRacerAveragePosition = 0;

            if (pbxRacerThreeDkal.Left > pnlFinishLineDkal.Left + 10)
            {
                if (obRacerThree.racerFinished == false)
                {
                    obRacerThree.racerFinished = true;
                    finishedPosition++;
                    lblRacerThreeFinishedPosition.Text = finishedPosition.ToString();

                    racerThreeTotalPositions = racerThreeTotalPositions + finishedPosition;
                    m_prevRacerAveragePosition = thisRacerAveragerRacePosition; //save prev result and compare later
                    thisRacerAveragerRacePosition = Math.Round(racerThreeTotalPositions / nrOfRaces, 1);
                    lblRacerThreeAverage.Text = thisRacerAveragerRacePosition.ToString();

                    if (thisRacerAveragerRacePosition > m_prevRacerAveragePosition)
                    {
                        lblRacerThreeRankUpDown.Text = "up";
                        lblRacerThreeRankUpDown.ForeColor = Color.Lime;
                    }
                    else if (thisRacerAveragerRacePosition < m_prevRacerAveragePosition)
                    {
                        lblRacerThreeRankUpDown.Text = "down";
                        lblRacerThreeRankUpDown.ForeColor = Color.Red;
                    }
                    else
                    {
                        lblRacerThreeRankUpDown.Text = "same";
                        lblRacerThreeRankUpDown.ForeColor = Color.Blue;
                    }

                    rtbRaceResults.AppendText("Race: " + raceNumber.ToString() + " > position: " + finishedPosition.ToString() + " > racer 3 " + " > race time: " + raceTime.ToString() + "\n");
                }
            }
            else
            {
                obRacerThree.calculateCurrentPosition();
                pbxRacerThreeDkal.Left = obRacerThree.GetActualPositionInLaneRounded;

                lblRacerThreeStepActual.Text = obRacerThree.GetTunedRacerSpeed.ToString();
            }
        }

        private void UpdatePosAndFinishRacerTwo()
        {
            double m_prevRacerAveragePosition = 0;

            if (pbxRacerTwoDkal.Left > pnlFinishLineDkal.Left + 10)
            {
                if (obRacerTwo.racerFinished == false)
                {
                    obRacerTwo.racerFinished = true; // Mark the racer as finished

                    finishedPosition++;
                    lblRacerTwoFinishedPosition.Text = finishedPosition.ToString();

                    racerTwoTotalPositions = racerTwoTotalPositions + finishedPosition;
                    m_prevRacerAveragePosition = thisRacerAveragerRacePosition; // Save prev result and compare later
                    thisRacerAveragerRacePosition = Math.Round(racerTwoTotalPositions / nrOfRaces, 1);
                    lblRacerTwoAverage.Text = thisRacerAveragerRacePosition.ToString();

                    // Check for position change and update accordingly
                    if (thisRacerAveragerRacePosition > m_prevRacerAveragePosition)
                    {
                        lblRacerTwoRankUpDown.Text = "up";
                        lblRacerTwoRankUpDown.ForeColor = Color.Lime;
                    }
                    else if (thisRacerAveragerRacePosition < m_prevRacerAveragePosition)
                    {
                        lblRacerTwoRankUpDown.Text = "down";
                        lblRacerTwoRankUpDown.ForeColor = Color.Red;
                    }
                    else
                    {
                        lblRacerTwoRankUpDown.Text = "same";
                        lblRacerTwoRankUpDown.ForeColor = Color.Blue;
                    }

                    rtbRaceResults.AppendText("Race: " + raceNumber.ToString() + " > position: " + finishedPosition.ToString() + " > racer 2 " + " > race time: " + raceTime.ToString() + "\n");
                }
            }
            else
            {
                // Execute until finished
                obRacerTwo.calculateCurrentPosition();
                pbxRacerTwoDkal.Left = obRacerTwo.GetActualPositionInLaneRounded;

                lblRacerTwoStepActual.Text = obRacerTwo.GetTunedRacerSpeed.ToString();
            }
        }

        private void UpdatePosAndFinishRacerOne()
        {
            double m_prevRacerAveragePosition = 0;

            if (pbxRacerOneDkal.Left > pnlFinishLineDkal.Left + 10)
            {
                if (obRacerOne.racerFinished == false)
                {
                    obRacerOne.racerFinished = true;
                    finishedPosition++;
                    lblRacerOneFinishedPosition.Text = finishedPosition.ToString();

                    racerOneTotalPositions = racerOneTotalPositions + finishedPosition;
                    m_prevRacerAveragePosition = thisRacerAveragerRacePosition;//save prev result and compare later
                    thisRacerAveragerRacePosition = Math.Round(racerOneTotalPositions / nrOfRaces, 1);
                    lblRacerOneAverage.Text = thisRacerAveragerRacePosition.ToString();

                    if (thisRacerAveragerRacePosition > m_prevRacerAveragePosition)
                    {
                        lblRacerOneRankUpDown.Text = "up";
                        lblRacerOneRankUpDown.ForeColor = Color.Lime;
                    }
                    else if (thisRacerAveragerRacePosition < m_prevRacerAveragePosition)
                    {
                        lblRacerOneRankUpDown.Text = "down";
                        lblRacerOneRankUpDown.ForeColor = Color.Red;
                    }
                    else
                    {
                        lblRacerOneRankUpDown.Text = "same";
                        lblRacerOneRankUpDown.ForeColor = Color.Blue;
                    }


                    rtbRaceResults.AppendText("Race: " + raceNumber.ToString() + " > position: " + finishedPosition.ToString() + " > racer 1 " + " > race time: " + raceTime.ToString() + "\n");
                }
            }
            else
            {
                obRacerOne.calculateCurrentPosition();
                pbxRacerOneDkal.Left = obRacerOne.GetActualPositionInLaneRounded;

                lblRacerOneStepActual.Text = obRacerOne.GetTunedRacerSpeed.ToString();
            }
        }

        // Modifies the speed dynamically during the race.
        private void ModifySpeedDynamically()
        {
            //when selected, the dynamic speed mode is active
            if (cbxDynamicSpeed.Checked == true)
            {
                //change the speed on the checked racetime
                if (raceTime == 220 || raceTime == 422 || raceTime == 622 )
                {
                    //re-initialize the racer settings, just like reset
                    SetUpRacersDkal();
                }
            }
            LogActivity("Modifying speed dynamically.");
        }

        private void btnStartDkal_Click(object sender, EventArgs e)
        {
            //when the racers finished the timer was disabled,
            //the finish position was on the last finished ranking
            //the next race is started so this is the Xth race
            //a new drawing will appear so the drawing must be reset
            try
            {
                if (positionsReset == true)
                {
                    tmrMain.Enabled = true;

                    finishedPosition = 0;

                    raceNumber++;

                    InitDrawingGlobals();//lesson week 16
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("An error occurred while starting the race. Please check your inputs and try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Optionally, you can log or handle the exception further if needed
            }
            LogActivity("Game Starting..");
        }

        private void btnResetPositions_Click(object sender, EventArgs e)
        {
            //not only the picturbox must be on the start line
            //also the racer object values must be reset
            ResetPositions();

            //the trail the racer leaves behind must be reset as well
            ResetTrace();

            //this will force the screen to redraw everything,
            //if only is available in the screen buffer it will be cleared
            Refresh();

            LogActivity("Resetting positions.");
        }

        // Resets the positions of all racers to the starting position.
        private void ResetPositions()
        {
            //when finished the racer bools are true and must be reset
            obRacerOne.racerFinished = false;
            obRacerTwo.racerFinished = false;
            obRacerThree.racerFinished = false;
            obRacerFour.racerFinished = false;

            //no ranking value shall appear in the ranking labels
            lblRacerOneFinishedPosition.Text = "---";
            lblRacerTwoFinishedPosition.Text = "---";
            lblRacerThreeFinishedPosition.Text = "---";
            lblRacerFourFinishedPosition.Text = "---";

            //reset the values in the racer objects, pnlGetSet is the starting plate
            obRacerOne.resetPosition(pnlGetSet.Left);
            obRacerTwo.resetPosition(pnlGetSet.Left);
            obRacerThree.resetPosition(pnlGetSet.Left);
            obRacerFour.resetPosition(pnlGetSet.Left);

            pbxRacerOneDkal.Left = pnlGetSet.Left;
            pbxRacerTwoDkal.Left = pnlGetSet.Left;
            pbxRacerThreeDkal.Left = pnlGetSet.Left;
            pbxRacerFourDkal.Left = pnlGetSet.Left;

            //if reset is executed it must prohibited to reset again
            positionsReset = true;
            raceTime = 0;
        }

        // Resets the trail left by the racers.
        private void ResetTrace()
        {
            pbxRacerOneTrace.Width = 20;
            pbxRacerTwoTrace.Width = 20;
            pbxRacerThreeTrace.Width = 20;
            pbxRacerFourTrace.Width = 20;
        }

        private void btnClearRaceResults_Click(object sender, EventArgs e)
        {
            rtbRaceResults.Clear();
        }

        private void btnDefaultSetup_Click(object sender, EventArgs e)
        {
            txbTrackSpeed.Text = "1";
            txbMinSpeed.Text = "500";
            txbMaxSpeed.Text = "800";
            cbxDynamicSpeed.Checked = true;
        }

        private void mspFileSaveAsDkal_Click(object sender, EventArgs e)
        {
            diaFileSave.FileName = "TheRace - Racervalues.txt"; //default file name in the dialogbox
            diaFileSave.Filter = "Text file|*.txt"; //show the file format preferences
            diaFileSave.ShowDialog();
            relativeFileDirectory = diaFileSave.FileName; //save for later use
            rtbLoggingDkal.AppendText("Location and filename: " + relativeFileDirectory + "\n" + "\n");

            storedFileName = Path.GetFileName(relativeFileDirectory); //only file name
            rtbLoggingDkal.AppendText("Filename only: " + storedFileName + "\n");

            //append adds text to the existing file contents
            WriteTheRaceSettingsFile();
        }


        // Writes the race settings to a file.
        private void WriteTheRaceSettingsFile()//workshop week 15
        {
            StreamWriter SettingsRecorder = new StreamWriter(relativeFileDirectory, false);

            //write the lines, only the number of written lines can be read
            SettingsRecorder.WriteLine(obRacerOne.racerName);
            SettingsRecorder.WriteLine(obRacerTwo.racerName);
            SettingsRecorder.WriteLine(obRacerThree.racerName);
            SettingsRecorder.WriteLine(obRacerFour.racerName);

            SettingsRecorder.Close();
        }

        private void mspFileOpenDkal_Click(object sender, EventArgs e)//workshop week 15
        {
            string m_filenameAndLocation;

            diaFileOpen.Filter = "Text file|*.txt|All files(*.*)|*.*";
            diaFileOpen.ShowDialog();
            m_filenameAndLocation = diaFileOpen.FileName;

            ReadTheRaceSettingsFile(m_filenameAndLocation);

            //send read values to the GUI
            UpdateSettings();
        }

        // Reads the race settings from a file.
        private void ReadTheRaceSettingsFile(string m_filenameAndLocation)
        {
            StreamReader SettingsLoader = new StreamReader(m_filenameAndLocation);

            //read only the lines which were written
            obRacerOne.racerName = SettingsLoader.ReadLine();
            obRacerTwo.racerName = SettingsLoader.ReadLine();
            obRacerThree.racerName = SettingsLoader.ReadLine();
            obRacerFour.racerName = SettingsLoader.ReadLine();

            SettingsLoader.Close();
        }


        // Updates the GUI with the current race settings.
        private void UpdateSettings()//workshop week 15
        {
            txbRacerOneName.Text = obRacerOne.racerName;
            txbRacerTwoName.Text = obRacerTwo.racerName;
            txbRacerThreeName.Text = obRacerThree.racerName;
            txbRacerFourName.Text = obRacerFour.racerName;

            lblRacerOneName.Text = obRacerOne.racerName;
            lblRacerTwoName.Text = obRacerTwo.racerName;
            lblRacerThreeName.Text = obRacerThree.racerName;
            lblRacerFourName.Text = obRacerFour.racerName;
        }

        private void mspHelpUserManualDkal_Click(object sender, EventArgs e)//workshop week 15
        {
            APPRManualPDF();
        }

        private void APPRManualPDF()
        {
            try
            {
                string pdfFilePath = Path.Combine(relativeFileDirectory, "APPRManual.pdf");

                if (File.Exists(pdfFilePath))
                {
                    Process.Start(pdfFilePath);
                }
                else
                {
                    MessageBox.Show("The Manual PDF file is missing or not found.", "File Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while opening the rules PDF file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //IPC4
        private void btnUpdateNames_Click(object sender, EventArgs e)//workshop week 15
        {
            obRacerOne.racerName = txbRacerOneName.Text;
            obRacerTwo.racerName = txbRacerTwoName.Text;
            obRacerThree.racerName = txbRacerThreeName.Text;
            obRacerFour.racerName = txbRacerFourName.Text;
        }

        // Initializes the graph for drawing.
        private void InitGraph()//lesson week 16
        {
            formGraphics = pnlGraphDkal.CreateGraphics();
            DrawingPen.Width = 1;
        }

        // Initializes the drawing globals for the graph.
        private void InitDrawingGlobals()//workshop week 16
        {
            //xStartPos = 0;//pbxRacerOneDkal.Left - pbxRacerOneDkal.Width;// 0;// pnlGraphDkal.Left; // + pnlGraphDkal.Width;
            yStartPosRacerOne = pnlGraphDkal.Height;
            yStartPosRacerTwo = pnlGraphDkal.Height;
            yStartPosRacerThree = pnlGraphDkal.Height;
            yStartPosRacerFour = pnlGraphDkal.Height;
            xStartPosRacerOne = 0;
            xStartPosRacerTwo = 0;
            xStartPosRacerThree = 0;
            xStartPosRacerFour = 0;

            xEndPos = 0;// pnlGraphDkal.Left;//pbxRacerOneDkal.Left - pbxRacerOneDkal.Width;//0;// pnlGraphDkal.Left;//pnlGraphDkal.Left + 
            yEndPos = pnlGraphDkal.Top + pnlGraphDkal.Height;
        }
        private void DrawGraphHorizontally()
        {
            DrawRacerOneSpeedSettings();

            DrawRacerTwoSpeedSettings();

            DrawRacerThreeSpeedSettings();

            DrawRacerFourSpeedSettings();
        }

        private void DrawRacerOneSpeedSettings()//workshop week 16
        {
            int m_offset;

            DrawingPen.Color = System.Drawing.Color.Red;

            m_offset = pnlGraphDkal.Height + (pnlGraphDkal.Height / 2) - (obRacerOne.GetTunedRacerSpeed / 5); //since the result is an integer, it is automatically rounded

            xEndPos = pbxRacerOneDkal.Left;
            yEndPos = Convert.ToInt32(m_offset);

            formGraphics.DrawLine(DrawingPen, xStartPosRacerOne, yStartPosRacerOne, xEndPos, yEndPos);

            xStartPosRacerOne = pbxRacerOneDkal.Left;
            yStartPosRacerOne = Convert.ToInt32(m_offset);
        }

        private void DrawRacerTwoSpeedSettings()
        {
            int m_offset;

            DrawingPen.Color = System.Drawing.Color.Orange;

            m_offset = pnlGraphDkal.Height + (pnlGraphDkal.Height / 2) - (obRacerTwo.GetTunedRacerSpeed / 5);

            xEndPos = pbxRacerTwoDkal.Left;
            yEndPos = Convert.ToInt32(m_offset);

            formGraphics.DrawLine(DrawingPen, xStartPosRacerTwo, yStartPosRacerTwo, xEndPos, yEndPos);

            xStartPosRacerTwo = pbxRacerTwoDkal.Left;
            yStartPosRacerTwo = Convert.ToInt32(m_offset);
        }

        private void DrawRacerThreeSpeedSettings()
        {
            int m_offset;

            DrawingPen.Color = System.Drawing.Color.Green;

            m_offset = pnlGraphDkal.Height + (pnlGraphDkal.Height / 2) - (obRacerThree.GetTunedRacerSpeed / 5);

            xEndPos = pbxRacerThreeDkal.Left;
            yEndPos = Convert.ToInt32(m_offset);

            formGraphics.DrawLine(DrawingPen, xStartPosRacerThree, yStartPosRacerThree, xEndPos, yEndPos);

            xStartPosRacerThree = pbxRacerThreeDkal.Left;
            yStartPosRacerThree = Convert.ToInt32(m_offset);
        }

        private void DrawRacerFourSpeedSettings()
        {
            int m_offset;

            DrawingPen.Color = System.Drawing.Color.Yellow;

            m_offset = pnlGraphDkal.Height + (pnlGraphDkal.Height / 2) - (obRacerFour.GetTunedRacerSpeed / 5);

            xEndPos = pbxRacerFourDkal.Left;
            yEndPos = Convert.ToInt32(m_offset);

            formGraphics.DrawLine(DrawingPen, xStartPosRacerFour, yStartPosRacerFour, xEndPos, yEndPos);

            xStartPosRacerFour = pbxRacerFourDkal.Left;
            yStartPosRacerFour = Convert.ToInt32(m_offset);

        }


        // Event handler for the "About" option in the main menu.
        private void mspMainAboutDkal_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Created by: Dick van Kalsbeek 18oct2022", "About");
        }

        private void msiTheRaceLocate_Click(object sender, EventArgs e)
        {
            MessageBox.Show(Application.StartupPath, "Location of application", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Menu item click event to quit the application
        private void mspMainQuitDjan_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("do you want to close the application", "Quit?", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation))
            {
                Application.Exit();
            }
            else
            {
                MessageBox.Show("moving on..", "second thoughts", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        // Event handler for the tab control index changed event.
        private void tbcMainDkal_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Adjust the form size based on the selected tab
            if (tbcMainDkal.SelectedTab == tbpTheRaceDkal)
            {
                this.ClientSize = new Size(Width, 455); // Adjust width and height as needed
            }
            else if (tbcMainDkal.SelectedTab == tbpSetupAndStatisticsDkal)
            {
                this.ClientSize = new Size(Width, 600); // Adjust width and height as needed
            }
            else if (tbcMainDkal.SelectedTab == tbpLoggingDkal)
            {
                this.ClientSize = new Size(Width, 300); // Adjust width and height as needed
            }
        }

        private void UpdateTracePosition(PictureBox racerPictureBox, PictureBox tracePictureBox)
        {
            if (tmrMain.Enabled && racerPictureBox.Left > pnlStartPositionsDkal.Right && racerPictureBox.Left < pnlFinishLineDkal.Left)
            {
                tracePictureBox.Visible = true;
                tracePictureBox.Left = racerPictureBox.Left - tracePictureBox.Width; // Set trace position behind the racer
            }
            else
            {
                tracePictureBox.Visible = false;
            }
        }

        private void LogActivity(string message)
        {
            rtbLoggingDkal.AppendText(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " - " + message + "\n");
        }
        
        // Event handler for the "Quit" button click.
        private void btnResetDjan_Click(object sender, EventArgs e)
        {
            rtbLoggingDkal.Clear();

            rtbLoggingDkal.AppendText("Logging cleared.");

            rtbLoggingDkal.SelectionStart = rtbLoggingDkal.TextLength;
            rtbLoggingDkal.SelectionLength = 0;
        }
    }

}
