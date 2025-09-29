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
        }

        public override void Init()
        {
            throw new NotImplementedException();
        }
    }
}
