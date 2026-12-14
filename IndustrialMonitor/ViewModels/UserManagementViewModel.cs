using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using IndustrialMonitor.Models;
using IndustrialMonitor.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IndustrialMonitor.ViewModels
{
    public partial class UserManagementViewModel : ObservableObject
    {
        private AuthService _authService;
        public ObservableCollection<User> Users { get; } = new();
        [ObservableProperty] private string _newUsername;
        [ObservableProperty] private string _newPassword;
        [ObservableProperty] private string _newRole ;
        [ObservableProperty] private string _statusMessage = string.Empty;
        public List<string> Roles { get; } = new() { "Operator", "Viewer" };

        public UserManagementViewModel( AuthService authService)
        {
            _authService = authService;
            LoadUsers();
        }

        private void LoadUsers()
        {
            Users.Clear();
            foreach(var u in _authService.GetAllUsers())
            {
                Users.Add(u);
            }
        }
         [RelayCommand] private void Refresh() => LoadUsers();

        [RelayCommand]
        private void AddUser()
        {
            if (string.IsNullOrWhiteSpace(NewUsername) || string.IsNullOrWhiteSpace(NewPassword))
            {
                StatusMessage = "用户名和密码不能为空";
                return;
            }

            try
            {
                _authService.AddUser(NewUsername, NewPassword, NewRole);
                StatusMessage = $"用户 {NewUsername} 创建成功";

                NewUsername = string.Empty;            //成功后恢复空
                NewPassword = string.Empty;
                LoadUsers();

            }
            catch (Exception)
            {

                throw;
            }

        }
        [RelayCommand]
        private void ToggleUser(User? user)
        {
            if (user is null) return;
            if (user.Role == "Admin")
            {
                StatusMessage= "管理员账户不可被禁用";
                return;
            }
            if (user.Id == _authService.CurrentUser?.Id)
            {
                StatusMessage = "不能禁用当前登录用户";
                return;
            }

            _authService.SetUserActive(user.Id, !user.IsActive);
            StatusMessage = $"用户 {user.Username} 已{(user.IsActive ? "禁用" : "启用")}";
        }

        [RelayCommand]
        private void DeleteUser(User? user)
        {
            if (user is null) return;

            if (user.Id == _authService.CurrentUser?.Id)
            {
                StatusMessage = "不能删除当前登录用户";
                return;
            }

            if (user.Role == "Admin")
            {
                StatusMessage = "管理员账户不可删除";
                return;
            }
            try
            {
                _authService.DeleteUser(user.Id, user.Role);
                StatusMessage = $"用户 {user.Username} 已删除";
                LoadUsers();
            }
            catch (Exception ex)
            {
                StatusMessage = $"删除失败：{ex.Message}";
            }


        }
        }
}
