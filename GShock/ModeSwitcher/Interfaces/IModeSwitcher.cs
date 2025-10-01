namespace GShock.ModeSwitcher.Interfaces
{
    public abstract class ModeSwitcherBase
    {
        public UserControl CurrentMode { get; protected set;} 
        public abstract void SwitchMode();

        public ModeSwitcherBase(UserControl currentMode)
        {
            CurrentMode = currentMode;
        }
    }
}
