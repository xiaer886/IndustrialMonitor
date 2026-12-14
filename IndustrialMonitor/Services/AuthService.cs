using IndustrialMonitor.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace IndustrialMonitor.Services
{
    public class AuthService
    {
        private readonly string _connectionString;
        public User? CurrentUser {  get;private set; }

        public AuthService()
        {
            var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "user.db");
            _connectionString = $"Data Source={dbPath}";
            InitializeDatabase();

        }

        private void InitializeDatabase()
        {
            using var conn=new SqliteConnection(_connectionString);
            conn.Open();

            var sql= @"
            CREATE TABLE IF NOT EXISTS Users (
                Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                Username     TEXT NOT NULL UNIQUE,
                PasswordHash TEXT NOT NULL,
                Role         TEXT NOT NULL DEFAULT 'Viewer',
                IsActive     INTEGER DEFAULT 1
            );";

            using var cmd=new SqliteCommand(sql, conn);
            cmd.ExecuteNonQuery();


            using var checkCmd=new SqliteCommand("SELECT COUNT(*) FROM Users", conn);
            if ((long)checkCmd.ExecuteScalar()! > 0) return;

            Seed(conn, "admin", "admin123", "Admin");
            Seed(conn, "operator", "operator123", "Operator");
            Seed(conn, "viewer", "viewer123", "Viewer");


        }

        private void Seed(SqliteConnection conn, string username, string password, string role)
        {
         using  var  cmd=new SqliteCommand("INSERT INTO Users(Username,PasswordHash,Role) VALUES($u, $h, $r)",conn);
            cmd.Parameters.AddWithValue("$u", username);
            cmd.Parameters.AddWithValue("$h", Hash(password));
            cmd.Parameters.AddWithValue("$r", role);
            cmd.ExecuteNonQuery();
        }

        private static string Hash(string password)
        {
            var bytes=SHA256.HashData(Encoding.UTF8.GetBytes(password)); //把密码字符串，按 UTF-8 编码转成字节数组-->用 SHA256 算法算出哈希摘要-->将哈希字节数组转为十六进制字符串-->全部转小写，保证输出固定格式，
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }

        public bool Login(string username, string password)
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();

            var  sql = "SELECT Id, Username, Role, IsActive FROM Users WHERE Username = $u AND PasswordHash = $h";
        using var cmd=new  SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("$u", username);
            cmd.Parameters.AddWithValue("$h", Hash(password));

            using  var reader=cmd.ExecuteReader();
            if(reader.Read()&&reader.GetInt32(3)==1)
            {
                CurrentUser = new User()
                {
                    Id = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    Role = reader.GetString(2),
                    IsActive = true
                };
               return true;
            }
            else
            {
                return false;
            }
         
        }
        public void Logout() => CurrentUser = null;  //退出登陆

        public bool CanAccessPage(string pageKey) => CurrentUser?.Role switch
        {
            "Admin" => true,
            "Operator" =>pageKey  is not ("Devices" or "Settings"), // or "Users"
            "Viewer" => pageKey is "Dashboard" or "Monitoring" or "Alarms" or "History",
            _ => false      
        };

        //
        public void AddUser(string username, string password, string role)
        {
            if (role == "Admin")
            {
                throw new InvalidOperationException("管理员账户有且仅有一个，不能创建第二个管理员");

            }
            using var conn=new SqliteConnection(_connectionString);
            conn.Open();

         var sql = "INSERT INTO Users(Username,PasswordHash,Role) VALUES($u, $h, $r)";
         using var cmd=new SqliteCommand(sql, conn);
            cmd.Parameters.AddWithValue("$u", username);
            cmd.Parameters.AddWithValue("$h", Hash(password));
            cmd.Parameters.AddWithValue("$r", role);
          
            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (SqliteException ex) when(ex.SqliteErrorCode==19)    //19 是 SQLite 的“约束冲突”错误码。
            {

                throw new InvalidOperationException($"用户名「{username}」已存在，请换一个");
            }
        }
        public List<User> GetAllUsers()
        {
            var users = new List<User>();

            using var conn = new SqliteConnection(_connectionString);
            conn.Open();

            using var cmd = new SqliteCommand("SELECT Id, Username, Role, IsActive FROM Users", conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                users.Add(new User
                {
                    Id = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    Role = reader.GetString(2),
                    IsActive = reader.GetInt32(3) == 1
                });
            }

            return users;
        }

        public void SetUserActive(int  userId, bool isActive)
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();

            using var cmd = new SqliteCommand("UPDATE Users SET IsActive = $a WHERE Id = $id", conn);
            cmd.Parameters.AddWithValue("$a", isActive ? 1 : 0);
            cmd.Parameters.AddWithValue("$id", userId);
            cmd.ExecuteNonQuery();
        }

        public void DeleteUser(int userId, string role)
        {
            if (role == "Admin")
                throw new InvalidOperationException("管理员账户不可删除");

            using var conn = new SqliteConnection(_connectionString);
            conn.Open();

            using var cmd = new SqliteCommand("DELETE FROM Users WHERE Id = $id", conn);
            cmd.Parameters.AddWithValue("$id", userId);
            cmd.ExecuteNonQuery();
        }

        public void ChangePassword(int userId, string newPassword)
        {
            using var conn = new SqliteConnection(_connectionString);
            conn.Open();

            using var cmd = new SqliteCommand("UPDATE Users SET PasswordHash = $h WHERE Id = $id", conn);
            cmd.Parameters.AddWithValue("$h", Hash(newPassword));
            cmd.Parameters.AddWithValue("$id", userId);
            cmd.ExecuteNonQuery();
        }
    }
}
