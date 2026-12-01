using ShoeStoreApp.Data;
using ShoeStoreApp.Models;

namespace ShoeStoreApp.Services
{
    public class AuthService
    {
        private readonly UserRepository _users = new UserRepository();
        public User CurrentUser { get; private set; }
        public bool IsAuthenticated => CurrentUser != null;
        public bool IsAdmin => CurrentUser?.RoleName == "Администратор";
        public bool IsManager => CurrentUser?.RoleName == "Менеджер";

        public bool Login(string login)
        {
            if (string.IsNullOrWhiteSpace(login)) return false;
            CurrentUser = _users.FindByLogin(login.Trim());
            return CurrentUser != null;
        }
    }
}