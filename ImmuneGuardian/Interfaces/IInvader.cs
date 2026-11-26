using ImmuneGuardian.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImmuneGuardian.Interfaces
{
    internal interface IInvader
    {
        public bool Alive { get; set; }
        public int Damage { get; }
        public string Name { get; }
        public void ApplyImpact(Player player) { }
    }
}
