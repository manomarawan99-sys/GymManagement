using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYM01.Entities
{
    public class Member : GymUser   // Already Inherited
    {
        public string? Photo  { get; set; } // Modification

        public ICollection<MemberShip> MemberSubscription { get; set; } = default!;
    }
}
