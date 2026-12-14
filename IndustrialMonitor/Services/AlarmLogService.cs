using IndustrialMonitor.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IndustrialMonitor.Services
{
    public class AlarmLogService : IAlarmLogService
    {
        private readonly string _dbPath;
        private readonly string _connectionString;

        public event Action AlarmAdded;

        public AlarmLogService()
        {
            _dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "alarms.db");
            _connectionString = $"Data Source={_dbPath}";
            InitializeDatabase();
        }
        public void InitializeDatabase()   //初始化创建数据库
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();
            var sql = @"
            CREATE TABLE IF NOT EXISTS AlarmRecords (
                Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                DeviceId  TEXT NOT NULL,
                AlarmType TEXT NOT NULL,
                MaxValue  REAL NOT NULL,
                Threshold REAL NOT NULL,
                StartTime TEXT NOT NULL,
                EndTime   TEXT NOT NULL
            );";

            using var command=new SqliteCommand(sql, connection);
            command.ExecuteNonQuery();  //执行非查询语句
        }

        public async Task InsertAsync(AlarmRecord record)
        {
            using var connection=new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
            INSERT INTO AlarmRecords (DeviceId, AlarmType, MaxValue, Threshold, StartTime, EndTime)
            VALUES ($deviceId, $alarmType, $maxValue, $threshold, $startTime, $endTime);";

            using var command=new SqliteCommand( sql, connection);
            command.Parameters.AddWithValue("$deviceId", record.DeviceId);
            command.Parameters.AddWithValue("$alarmType", record.AlarmType);
            command.Parameters.AddWithValue("$maxValue", record.MaxValue);
            command.Parameters.AddWithValue("$threshold", record.Threshold);
            command.Parameters.AddWithValue("$startTime", record.StartTime.ToString("o"));
            command.Parameters.AddWithValue("$endTime", record.EndTime.ToString("o"));

            await command.ExecuteNonQueryAsync();
            AlarmAdded?.Invoke();
        }

        public async Task<List<AlarmRecord>> GetAllAsync()
        {
           var records=new List<AlarmRecord>();

            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync();

            var sql = @"
            SELECT Id, DeviceId, AlarmType, MaxValue, Threshold, StartTime, EndTime
            FROM AlarmRecords
            ORDER BY StartTime DESC;";

            using var command = new SqliteCommand(sql, connection);
            using var reader= await command.ExecuteReaderAsync();

            while(await reader.ReadAsync())
            {
                records.Add(new AlarmRecord
                {
                    Id = reader.GetInt32(0),
                    DeviceId = reader.GetString(1),
                    AlarmType = reader.GetString(2),
                    MaxValue = reader.GetDouble(3),
                    Threshold = reader.GetDouble(4),
                    StartTime= DateTime.Parse(reader.GetString(5)),
                    EndTime = DateTime.Parse(reader.GetString(6))
                });
            }

            return records;
        }

      
    }
}
