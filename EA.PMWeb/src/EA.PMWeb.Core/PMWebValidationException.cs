using System;

namespace EA.PMWeb.Core
{
    public class PMWebValidationException : Exception
    {
        public PMWebValidationException(string message) : base(message)
        {
        }
    }
}