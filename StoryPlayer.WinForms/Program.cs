namespace StoryPlayer.WinForms
{
    internal static class Program
    {
        
        [STAThread]
        static void Main()
        {
             https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new MainPlayerForm());
        }
    }
}