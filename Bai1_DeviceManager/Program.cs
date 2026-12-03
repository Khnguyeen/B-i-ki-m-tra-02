namespace Bai1_DeviceManager;
internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new frmDeviceManager());
    }
}
