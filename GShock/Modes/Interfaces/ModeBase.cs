using GShock.ButtonsHandler.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GShock.Modes.Interfaces
{
    public abstract class ModeBase
    {
        protected IButtonsHandler _buttonsHandler;

        public UserControl Control { get; init; }

        public ModeBase(IButtonsHandler buttonsHandler, UserControl control)
        {
            _buttonsHandler = buttonsHandler;
            Control = control;
        }

        public abstract void Init();
    }
}
