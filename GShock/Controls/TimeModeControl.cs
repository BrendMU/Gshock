using GShock.Modes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GShock.Controls
{
    public partial class TimeModeControl : UserControl
    {
        private TimeMode _timeMode;

        public TimeModeControl(TimeMode timeMode)
        {
            _timeMode = timeMode;
            InitializeComponent();
            timer.Enabled = true;
        }
        private void timer_Tick(object sender, EventArgs e)
        {
            timeLabel.Text = $"{_timeMode.DisplayedHours}:${_timeMode.DisplayedMinutes}:${_timeMode.DisplayedSeconds}";
            _timeMode.IncreaseSeconds();
        }
    }
}
