using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;


namespace cardprodqueuetosisbmtable.Models
{
    /// <summary>
    /// Entity model class that represents a CMD arg for executing the DRA with specific instructions.
    /// https://confluence.wustl.edu/display/EnterpriseApplications/Recipe%3A+DRA+Parameters+%28aka+Journal_RunDate%29+-+DRAFT
    /// </summary>
    /// <remarks>
    /// This class is a workaround for not having an args array on the DRA's RunAsync entry point.
    /// </remarks>
    [Table("DRA_Parameters")]
    public class RuntimeParameter
    {
        public const string KEY = "parameter_key";
        public const string VALUE = "parameter_value";

        [Key]
        [JsonRequired]
        [Required]
        [Column(KEY, TypeName = "nvarchar(50)")]
        [JsonProperty(KEY)]
        public string Key { get; set; } = string.Empty;

        [Column(VALUE, TypeName = "nvarchar(255)")]
        [JsonProperty(VALUE, NullValueHandling = NullValueHandling.Include)]
        public string Value { get; set; } = string.Empty;
    }
}