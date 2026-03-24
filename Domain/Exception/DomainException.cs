using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Exception
{
    public class DomainException : System.Exception
    {
        public DomainException() { }

        public DomainException(string message) : base(message) { }
        public DomainException(string message, System.Exception inner) : base(message, inner) { }
        public DomainException(string message, params object[] args) : base(string.Format(message, args)) { }
        public DomainException(string message, System.Exception inner, params object[] args) : base(string.Format(message, args), inner) { }
        public DomainException(System.Exception inner, string message, params object[] args) : base(string.Format(message, args), inner) { }
    }
}
