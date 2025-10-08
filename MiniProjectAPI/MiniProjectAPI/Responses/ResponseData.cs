using System.Diagnostics.CodeAnalysis;

namespace ArtsyHubAPI.Responses
{
    public class ResponseData
    {
        [AllowNull]
        public static dynamic Data { get; set; }
    }
}
