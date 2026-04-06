using System.Runtime.Serialization;

namespace DotNetCapicomWebSample.Web.Models
{
    [DataContract]
    public sealed class CryptoRequest
    {
        [DataMember]
        public string Key { get; set; }

        [DataMember]
        public string Text { get; set; }
    }
}
