using liMemo.Services;

namespace liMemo
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                using var appContext = new AppContext();

                Application.Run(appContext);
            }
            finally
            {
                MessageService.Shutdown();
            }
        }
    }
}
