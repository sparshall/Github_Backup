namespace wdstuinforpttopfinthub.Models
{
    public class CustomPropertyTransform
    {
        public string SourceName { get; set; } = string.Empty;
        public string DestinationName { get; set; } = string.Empty;
        public Type SourceType { get; set; } = typeof(object);
        public Type DestinationType { get; set; } = typeof(object);

    }
}