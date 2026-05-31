using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static DotNet.ApplicationCore.Utils.Enums.GlobalEnum;
namespace DotNet.ApplicationCore.Entities
{
    [Table("PIMSToken", Schema = "dbo")]
    public class PIMSToken
    {
        public int Id { get; set; }
        public string Access_Token { get; set; }
        public string Token_Type { get; set; }

        public int Expires_In { get; set; }
        public DateTime Created_At { get; set; }
        public string Remarks { get; set; }

    }
}