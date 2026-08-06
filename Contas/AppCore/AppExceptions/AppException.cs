using System;
using System.Collections.Generic;
using System.Text;

namespace Contas.AppCore.AppExceptions
{
    public class AppException : Exception
    {
        public AppException(string? message) : base(message)
        {
        }
    }
}
