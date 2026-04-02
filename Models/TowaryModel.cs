using Soneta.Towary;
using System.Runtime.Serialization;

namespace ERI.Models
{
    [DataContract(Name = "towary")]
    public class TowaryModel
    {
        [DataMember]
        public string Kod { get; set; }
        [DataMember]
        public string Nazwa { get; set; }
        [DataMember]
        public IEnumerable<TowaryModel> towary { get; set; }

        public TowaryModel(Towar towar)
        {
            Kod = towar.Kod;
            Nazwa = towar.Nazwa;
        }
    }
}
