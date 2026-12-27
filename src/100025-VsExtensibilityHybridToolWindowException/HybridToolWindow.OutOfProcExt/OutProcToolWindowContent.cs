using Microsoft.VisualStudio.Extensibility.UI;

namespace HybridToolWindow.OutOfProcExt
{
    /// <summary>
    /// A remote user control to use as tool window UI content.
    /// </summary>
    internal class OutProcToolWindowContent : RemoteUserControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="OutProcToolWindowContent" /> class.
        /// </summary>
        public OutProcToolWindowContent()
            : base(dataContext: new OutProcToolWindowData())
        {
        }
    }
}
