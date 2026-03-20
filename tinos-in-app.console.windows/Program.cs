using static tinos_in_app.core.windows.Test;

namespace tinos_in_app.console.windows
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            MessageBox(IntPtr.Zero, "Hello, World!", "Tinos In-App Console Windows", 0);
        }
    }
}
