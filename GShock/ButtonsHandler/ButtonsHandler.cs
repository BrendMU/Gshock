using GShock.ButtonsHandler.Interfaces;

namespace GShock.ButtonsHandler
{
    public class ButtonsHandler : IButtonsHandler
    {
        private readonly IDictionary<string, Action> _shortClickButtonHandlers;
        private readonly IDictionary<string, Action> _longClickButtonHandlers;

        public ButtonsHandler(IDictionary<string, Action> shortClickButtonHandlers, IDictionary<string, Action> longClickButtonHandlers)
        {
            _shortClickButtonHandlers = shortClickButtonHandlers;
            _longClickButtonHandlers = longClickButtonHandlers;
        }

        public void AddLongClickHandler(string buttonId, Action clickHandler)
        {
            _longClickButtonHandlers.Add(buttonId, clickHandler);
        }

        public void AddShortClickHandler(string buttonId, Action clickHandler)
        {
            _shortClickButtonHandlers.Add(buttonId, clickHandler);
        }

        public void LongClick(string buttonId)
        {
            Action clickHandler;

            _longClickButtonHandlers.TryGetValue(buttonId, out clickHandler);
            clickHandler?.Invoke();
        }
        public void ShortClick(string buttonId)
        {
            Action clickHandler;

            _shortClickButtonHandlers.TryGetValue(buttonId, out clickHandler);
            clickHandler?.Invoke();
        }

        public void RemoveLongClickHandler(string buttonId)
        {
            _longClickButtonHandlers.Remove(buttonId);
        }

        public void RemoveShortClickHandler(string buttonId)
        {
            _shortClickButtonHandlers.Remove(buttonId);
        }

        
    }
}
