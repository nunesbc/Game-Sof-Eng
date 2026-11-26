using ImmuneGuardian.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImmuneGuardian.Model
{
    internal class InfectedCell : IInvader
    {
        private int _demage;
        public bool Alive { get; set; } = true;
        public int Damage { get; }
        public string Name { get; } = "Infected Cell";
        public InfectedCell(int demage)
        {
            _demage = demage;
        }
        public void ApplyImpact(Player player)
        {
            if (player.Power < _demage)
                player.TakeDamage(player.Live);
            else
                Alive = false;
        }
    }
}
