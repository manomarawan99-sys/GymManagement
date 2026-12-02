using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYM01.Entities
{
    public class MemberShip : BaseEntity
    {
        public int MemberId { get; set; }
        public Member Member { get; set; }
        public int PlanId { get; set; }
        public Plan plan { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Column Status [Not A Column in The Database]

        [NotMapped]
        public string Status => StartDate > DateTime.Now ? "UpComing"
                                : EndDate > DateTime.Now ? "Active"
                                : "Expired";
    }
}
