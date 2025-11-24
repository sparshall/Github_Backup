using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EA.Email.Validation;

namespace wdjrnltopmw.Models
{
    public class FormatedError
    {
        public string ID { get; set; }
        public string IdType { get; set; }
        public string Source { get; set; }
        public string OperationalTransaction { get; set; }

        public string ErrorMessage { get; set; }

    }

    public class FormattedErrors 
    {
        private List<FormatedError> formattedErrors = new List<FormatedError>();
        private List<ValidationError> validationErrors = new List<ValidationError>();
    
        public void AddError(string id, string idtype, string errorMessage, string source="", string operationalTransaction = "") 
        {
            var error = new FormatedError() { ID = id, IdType = idtype, ErrorMessage = errorMessage, Source = source, OperationalTransaction = operationalTransaction};
            formattedErrors.Add(error);
        }

        public List<FormatedError> GetFormatedErrors { get { return formattedErrors; } }

        public List<ValidationError> GetValidationErrors() 
        {
            foreach (var error in formattedErrors)
            {
                validationErrors.Add(new ValidationError() { ObjectIdentifier = error.IdType, ClassName = "wdjrnltopmw", Message = error.ID, Severity = ValidationSeverity.Information });
            }
            return validationErrors;
        }
        
    }
}
