using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace aparatura.entity.Validator
{
    public sealed class BadRequestException : Exception
    {
       

        public BadRequestException(string? message) : base(message)
        {
        }

        public BadRequestException(SerializationInfo  info, StreamingContext context) : base(info , context) 
        {
        }

        public BadRequestException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
