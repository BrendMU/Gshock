using GShock.ButtonsHandler.Interfaces;

namespace GShock.Controls
{
    public partial class TimeModeControl : UserControl
    {
        public int DisplayedHours { get; set; }
        public int DisplayedMinutes { get; set; }
        public int DisplayedSeconds { get; set; }

        public TimeModeControl() : base()
        {
            InitializeComponent();
            timer.Enabled = true;
            this.Visible = true;
        }
        private void timer_Tick(object sender, EventArgs e)
        {
            timeLabel.Text = $"{DisplayedHours}:${DisplayedMinutes}:${DisplayedSeconds}";
            IncreaseSeconds();
        }

        public void IncreaseSeconds()
        {
            DisplayedSeconds++;

            if (DisplayedSeconds >= 60)
            {
                increaseMinutes();
            }
        }

        private void increaseMinutes()
        {
            DisplayedMinutes++;

            if (DisplayedMinutes >= 60)
            {
                DisplayedMinutes = 0;
                increaseHours();
            }
        }

        private void increaseHours()
        {
            DisplayedHours++;

            if (DisplayedHours >= 24)
            {
                DisplayedHours = 0;
            }
        }

        private void timeLabel_Click(object sender, EventArgs e)
        {

        }
    }
}
