using System.Windows;

namespace Pos.UI;

public static class App
{
    [STAThread]
    public static void Main()
    {
        var application = new Application();
        application.Run(new Window());
    }
}
