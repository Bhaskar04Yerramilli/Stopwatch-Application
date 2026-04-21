namespace stopwatch_app
{
    public partial class Form1 : Form
    {
        int hours = 0, minutes = 0, seconds = 0, milliseconds = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            timer1.Stop();

            hours = 0;
            minutes = 0;
            seconds = 0;
            milliseconds = 0;

            lblTime.Text = "00:00:00:00";
            btnStartStop.Text = "Start";

            lstLaps.Items.Clear();
        }

        private void lblTime_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            milliseconds += 10;

            if (milliseconds == 1000)
            {
                milliseconds = 0;
                seconds++;
            }

            if (seconds == 60)
            {
                seconds = 0;
                minutes++;
            }

            if (minutes == 60)
            {
                minutes = 0;
                hours++;
            }

            lblTime.Text = $"{hours:D2}:{minutes:D2}:{seconds:D2}:{milliseconds / 10:D2}";
        }

        private void btnStartStop_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled)
            {
                timer1.Stop();
                btnStartStop.Text = "Start";
            }
            else
            {
                timer1.Start();
                btnStartStop.Text = "Stop";
            }
        }

        private void btnLap_Click(object sender, EventArgs e)
        {
            lstLaps.Items.Add(lblTime.Text);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            System.IO.File.WriteAllLines("laps.txt",
                    lstLaps.Items.Cast<string>());
        }
    }
}
