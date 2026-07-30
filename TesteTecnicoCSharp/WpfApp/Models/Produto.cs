using System.Runtime.Serialization;

namespace WpfApp.Models
{
    [DataContract]
    public class Produto
    {
        [DataMember(Order = 1)]
        public int Id { get; set; }

        [DataMember(Order = 2)]
        public string Nome { get; set; }

        [DataMember(Order = 3)]
        public string Codigo { get; set; }

        [DataMember(Order = 4)]
        public decimal Valor { get; set; }
    }
}
