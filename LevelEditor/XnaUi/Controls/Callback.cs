using System;

namespace LevelEditor.XnaUi.Controls
{
    /// <summary>
    /// A callback for storing a delegate and its parameters.
    /// </summary>
    class Callback
    {
        public Callback(Delegate d, object[] args)
        {
            this.d = d;
            arguments = args;
        }

        Delegate d;

        object[] arguments;

        public void Invoke()
        {
            //Logger.Log("Executing callback " + d.Method.Name);
            d.DynamicInvoke(arguments);
        }
    }
}
