namespace QuanLiThietBiPhongMay;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            string databasePath = Data.DatabaseStore.Prepare();
            var service = new Services.LabService(new Data.LabRepository(databasePath));
            Application.Run(new MainForm(service));
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không thể mở cơ sở dữ liệu: " + ex.Message,
                "Lỗi khởi động", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }    
}
