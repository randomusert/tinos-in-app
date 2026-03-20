using System.Runtime.InteropServices;

namespace tinos_in_app.core.windows
{
    public class Test
    {
        [DllImport("user32.dll")]
        public static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);
    }
}
