using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace aparatura.business.Validator
{
    public sealed class UnauthorizedException : Exception
    {
       

        public UnauthorizedException(string? message) : base(message)
        {
        }

        public UnauthorizedException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }

        public UnauthorizedException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
