using GShock.Controls;

namespace GShock
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            ButtonsHandler.ButtonsHandler buttonsHandler = new ButtonsHandler.ButtonsHandler(new Dictionary<string, Action>(), new Dictionary<string, Action>());
            TimeModeControl timeModeControl = new TimeModeControl();
            UserControl[] modeBases = new UserControl[1] { timeModeControl };
            ModeSwitcher.ModeSwitcher modeSwitcher = new ModeSwitcher.ModeSwitcher(modeBases);

            Application.Run(new GShock(modeSwitcher));
        }
    }
}