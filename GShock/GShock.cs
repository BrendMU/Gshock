using GShock.ModeSwitcher.Interfaces;

namespace GShock
{
    public partial class GShock : Form
    {
        public GShock(ModeSwitcherBase modeSwitcher)
        {
            InitializeComponent();

            clockLayout.Controls.Add(modeSwitcher.CurrentMode, 1, 1);
            modeSwitcher.CurrentMode.Dock = DockStyle.Fill;
            this.PerformLayout();
        }

        private void clockLayout_Paint(object sender, PaintEventArgs e)
        {

        }

        private void timeModeControl1_Load(object sender, EventArgs e)
        {

        }
    }
}
