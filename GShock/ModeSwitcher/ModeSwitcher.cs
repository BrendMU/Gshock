using GShock.ModeSwitcher.Interfaces;

namespace GShock.ModeSwitcher
{
    public class ModeSwitcher : ModeSwitcherBase
    {
        private IEnumerable<UserControl> _modes;
        private int _currentIndex = 0;

        public ModeSwitcher(IEnumerable<UserControl> modes) : base(null)
        {
            _modes = modes;
            CurrentMode = modes.First();
        }

        public override void SwitchMode()
        {
            _currentIndex++;

            if(_currentIndex >= _modes.Count())
            {
                _currentIndex = 0;
            }

            CurrentMode = _modes.ElementAt(_currentIndex);
        }
    }
}
