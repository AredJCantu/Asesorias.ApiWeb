using System;
using System.Collections.Generic;
using System.Text;

namespace Asesorias.Maui.Helpers
{
    public class AsesoriasException : Exception
    {
        public IReadOnlyList<string> Messages { get; }

        public AsesoriasException(IReadOnlyList<string> messages)
            : base(string.Join(" ", messages))
        {
            Messages = messages;
        }

        public AsesoriasException(string message)
            : base(message)
        {
            Messages = new[] { message };
        }
    }
}
