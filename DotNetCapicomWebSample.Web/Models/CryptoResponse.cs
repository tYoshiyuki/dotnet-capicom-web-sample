using System.Runtime.Serialization;

namespace DotNetCapicomWebSample.Web.Models
{
    [DataContract]
    public sealed class CryptoResponse
    {
        [DataMember]
        public bool Success { get; set; }

        [DataMember]
        public string Result { get; set; }

        [DataMember]
        public string Error { get; set; }
    }
}
