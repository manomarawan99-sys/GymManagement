using GYM01.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GYM01.Entities
{
    public class Trainer : GymUser
    {
        public Specialities Speciality { get; set; }

        public ICollection<Sessions> Sessions { get; set; } = default!;
    }
}
