using GShock.ButtonsHandler.Interfaces;
using GShock.Modes.Interfaces;

namespace GShock.Modes
{
    public class TimeMode : ModeBase
    {
        public int DisplayedHours { get; set; }
        public int DisplayedMinutes { get; set; }
        public int DisplayedSeconds { get; set; }

        public TimeMode(IButtonsHandler buttonsHandler, UserControl timeControl) : base(buttonsHandler, timeControl)
        {
            Control.Visible = false;

            DisplayedHours = 0;
            DisplayedMinutes = 0;
            DisplayedSeconds = 0;
        }

        public override void Init()
        {
            Control.Visible = true;
            throw new NotImplementedException();
        }

        public void IncreaseSeconds()
        {
            DisplayedSeconds++;

            if(DisplayedSeconds >= 60)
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

            if(DisplayedHours >= 24)
            {
                DisplayedHours = 0;
            }
        }
    }
}
