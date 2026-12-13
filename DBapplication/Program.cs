namespace DBapplication;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.ThreadException += (_, e) => MessageBox.Show(e.Exception.Message, "Galab");
        try
        {
            DBManager.Initialize();
            Session.Fetch();
            Application.Run(new Login());
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Galab startup • check SQL Server"); }
        finally
        {
            Task.Run(PhoneSharing.StopSharing).GetAwaiter().GetResult();
        }
    }
}
