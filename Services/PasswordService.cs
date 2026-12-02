using System;
using System.Collections.Generic;
//These two usings are already written above: you can remove the duplicates
using System;
using System.Collections.Generic;
using System.Text;
using Zxcvbn;

namespace Services
{
    public class PasswordService : IPasswordService
    {
        public int GetStrength(string password)
        {
            return Zxcvbn.Core.EvaluatePassword(password).Score;
        }
    }
}
