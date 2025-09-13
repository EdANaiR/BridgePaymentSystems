using BridgePay.Entities.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BridgePay.Entities.DTOs.Auth
{
    public class AuthDtoResponse
    {
        public string Token { get; set; }
        public DateTime ExpireDate { get; set; }
        public UserDto User { get; set; }

    }
}
