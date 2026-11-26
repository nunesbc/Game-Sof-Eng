using ImmuneGuardian.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImmuneGuardian.Interfaces
{
    internal interface ITrap
    {
        public int Damage { get; }
        public string Name { get; }
        public ICellState EffectState { get; set;  }

        public void ApplyImpact(Player player) { }
    }
}
