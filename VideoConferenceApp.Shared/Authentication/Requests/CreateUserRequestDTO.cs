using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VideoConferenceApp.Shared.Authentication.Requests
{
    public class CreateUserRequestDTO
    {
        public string Name { get; set; } =string.Empty;
        public string Email = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassWord = string.Empty;
    }
}
