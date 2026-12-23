using System;
using System.Collections.Generic;
//These two using lines are written twice at the top of this file: you can remove one copy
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
