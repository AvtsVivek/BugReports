using Microsoft.VisualStudio.Extensibility.UI;

namespace HybridToolWindow.VSixInProc
{
    /// <summary>
    /// A remote user control to use as tool window UI content.
    /// </summary>
    internal class InProcToolWindowContent : RemoteUserControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="InProcToolWindowContent" /> class.
        /// </summary>
        public InProcToolWindowContent()
            : base(dataContext: new InProcToolWindowData())
        {
        }
    }
}
