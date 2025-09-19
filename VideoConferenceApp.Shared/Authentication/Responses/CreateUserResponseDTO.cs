using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VideoConferenceApp.Shared.Authentication.Responses
{
    public record CreateUserResponseDTO : ServiceResponse<string>;
    public record LoginUserResponseDTO(string JwtToken) : ServiceResponse<string>;
    
}
