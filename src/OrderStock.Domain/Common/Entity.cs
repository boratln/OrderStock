using System;
using System.Collections.Generic;
using System.Text;

namespace OrderStock.Domain.Common
{
    public abstract class Entity
    {
        public Guid Id { get; protected set; } = Guid.NewGuid();
    }
}
