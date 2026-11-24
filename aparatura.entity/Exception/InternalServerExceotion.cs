using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace aparatura.entity.Validator
{
    public sealed class InternalServerException : Exception
    {
       

        public InternalServerException(string? message) : base(message)
        {
        }

        public InternalServerException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }

        public InternalServerException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
