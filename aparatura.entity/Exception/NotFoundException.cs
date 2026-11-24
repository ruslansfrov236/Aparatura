using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace aparatura.entity.Validator
{
    public sealed class NotFoundException : Exception
    {
     

        public NotFoundException(string? message) : base(message)
        {
        }

        public NotFoundException(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }

        public NotFoundException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
