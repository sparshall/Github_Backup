using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace EA.Mulesoft.Extensions
{
    public static class StreamExtensionMethods
    {
        public static T DeserializeJsonFromStream<T>(this Stream stream)
        {
            if (stream == null || !stream.CanRead)
            {
                return default;
            }

            using (var streamReader = new StreamReader(stream))
            using (var jsonReader = new JsonTextReader(streamReader))
            {
                var serializer = new JsonSerializer();

                var result = serializer.Deserialize<T>(jsonReader);
                return result;
            }
        }

        public static async Task SerializeJsonToStream<T>(this Stream stream, T model, CancellationToken cancellationToken = default)
        {
            if (stream == null || !stream.CanWrite)
            {
                throw new InvalidOperationException("Cannot write to a read-only stream.");
            }

            using (var streamWriter = new StreamWriter(stream, new UTF8Encoding(false), 1024, true))
            using (var jsonWriter = new JsonTextWriter(streamWriter) { Formatting = Formatting.None })
            {
                var serializer = new JsonSerializer();

                serializer.Serialize(jsonWriter, model);
                await jsonWriter.FlushAsync(cancellationToken);
            }
        }

        public static async Task<string> ToStringAsync(this Stream stream)
        {
            if (stream == null || !stream.CanRead)
            {
                return null;
            }

            using (var streamReader = new StreamReader(stream))
            {
                var content = await streamReader.ReadToEndAsync();
                return content;
            }
        }
    }
}
