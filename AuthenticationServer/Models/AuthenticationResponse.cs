using System;
using System.Collections.Generic;
using System.Text;

namespace AuthenticationServer.Models
{
    public enum AuthenticationResponse
    {
        SystemError = 1,
        InvalidPassword = 2,
        InvalidPassword2 = 3,
        LoadAcctInfoFailed = 4,
        LoadSSNInfoFailed = 5,
        NoWorldServerRegistered = 6,
        AlreadyConnected = 7,
        ServerDown = 8,
        NoInfoAvailable = 10,
        Disconnected = 11,
        AgeLimit = 12,
        DoubleLoginHack = 13,
        ServerFull = 15,
        GMOnly = 16,
        RequirePasswordChange = 17,
        TimeExpired = 18,
        TimeExpired2 = 19,
        SystemError2 = 20,
        IPAlreadyConnected = 21,
        IPBanned = 22
    }
}
