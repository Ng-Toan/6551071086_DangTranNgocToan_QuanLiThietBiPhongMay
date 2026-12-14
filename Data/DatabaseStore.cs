using Microsoft.Data.Sqlite;

namespace QuanLiThietBiPhongMay.Data;

public static class DatabaseStore
{
    public static string Prepare()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "QuanLiThietBiPhongMay");
        Directory.CreateDirectory(folder);
        string destination = Path.Combine(folder, "lab_manager.db");

        if (!File.Exists(destination))
        {
            string sample = Path.Combine(AppContext.BaseDirectory, "database", "lab_manager.db");
            if (!File.Exists(sample))
                throw new FileNotFoundException("Không tìm thấy cơ sở dữ liệu mẫu đi kèm ứng dụng.", sample);
            File.Copy(sample, destination);
        }

        using var connection = Open(destination);
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'rooms';";
        if (Convert.ToInt32(command.ExecuteScalar()) != 1)
            throw new InvalidDataException("File SQLite không có cấu trúc dữ liệu phòng máy.");
        return destination;
    }

    public static SqliteConnection Open(string path)
    {
        var connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = path,
            Mode = SqliteOpenMode.ReadWrite,
            ForeignKeys = true,
            Pooling = false
        }.ToString();
        var connection = new SqliteConnection(connectionString);
        connection.Open();
        return connection;
    }
}
