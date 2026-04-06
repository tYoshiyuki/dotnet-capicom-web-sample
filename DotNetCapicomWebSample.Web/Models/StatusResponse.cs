using System.Runtime.Serialization;

namespace DotNetCapicomWebSample.Web.Models
{
    [DataContract]
    public sealed class StatusResponse
    {
        [DataMember]
        public bool Available { get; set; }
    }
}
