using CommunityToolkit.Mvvm.ComponentModel;
using IndustrialMonitor.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IndustrialMonitor.ViewModels
{
    public partial  class LoginViewModel : ObservableObject
    {

        private readonly AuthService _authService;
        public LoginViewModel(AuthService authService)
        {
            _authService= authService;
        }

        [ObservableProperty] private string _username = string.Empty;
        [ObservableProperty] private string _errorMessage = string.Empty;
        partial void OnErrorMessageChanged(string value)
        => OnPropertyChanged(nameof(HasError));

        public bool HasError =>!string.IsNullOrEmpty(_errorMessage);

        public bool TryLogin(string password)
        {
            ErrorMessage = string.Empty;

            if(string.IsNullOrEmpty(Username))
            {
                ErrorMessage = "请输入用户名"; 
                return false;
            }
            if(string.IsNullOrEmpty(password))
            {
                ErrorMessage = "请输入密码";
                return false;
            }
            if(_authService.Login(Username,password))
            {
                return true;
            }
            else
            {
                ErrorMessage = "用户名或密码错误，或账户已被禁用";
                return false;
            }
            
        }
    }
}
