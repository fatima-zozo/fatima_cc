using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace testbib
{
    class DocumentNonTrouveException : Exception
    {
        public DocumentNonTrouveException(string message) : base(message) { }
    }
}
