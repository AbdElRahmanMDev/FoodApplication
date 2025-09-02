
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class RoleFeature : BaseEntity
    {

        public int RoleId { get; set; }
        public Role Role { get; set; }

        

        public int FeatureId { get; set; }
        public Feature Feature { get; set; }
    }
}
