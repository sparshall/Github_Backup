using System;

namespace EA.Mulesoft.Models.CustomExceptions
{
    public class MulesoftValidationException : Exception
    {
        public MulesoftValidationException(string message)
            : base(message)
        {
        }
    }
}
