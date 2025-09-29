using GShock.Modes.Interfaces;
using GShock.ModeSwitcher.Interfaces;

namespace GShock.ModeSwitcher
{
    public class ModeSwitcher : IModeSwitcher
    {
        private IEnumerable<ModeBase> _modes;
        private int _currentIndex = 0;
        public ModeBase CurrentMode { get; private set; }

        public ModeSwitcher(IEnumerable<ModeBase> modes)
        {
            _modes = modes;
            CurrentMode = modes.First();
        }

        public void SwitchMode()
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
