namespace GShock.ButtonsHandler.Interfaces
{
    public interface IButtonsHandler
    {
        void ShortClick(string buttonId);
        void LongClick(string buttonId);
        void AddShortClickHandler(string buttonId, Action clickHandler);
        void RemoveShortClickHandler(string buttonId);
        void AddLongClickHandler(string buttonId, Action clickHandler);
        void RemoveLongClickHandler(string buttonId);
    }
}
