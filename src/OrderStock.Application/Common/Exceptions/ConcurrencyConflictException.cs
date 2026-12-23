using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Application.Common.Exceptions
{
    public class ConcurrencyConflictException:ConflictException
    {
        public ConcurrencyConflictException(string message) : base(message) { }

    }
}
