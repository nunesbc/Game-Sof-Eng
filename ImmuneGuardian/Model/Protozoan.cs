using ImmuneGuardian.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImmuneGuardian.Model
{
    internal class Protozoan : IInvader
    {
        private int _demage;
        public bool Alive { get; set; } = true;
        public int Damage
        { 
            get { return _demage; }
        }
        public string Name { get; } = "Bacterium";
        public void ApplyImpact(Player player)
        {
            if (player.Power < _demage)
                player.TakeDamage(player.Live);
            else
                Alive = false;
        }
        public void Attack(Player player, Enemy enemy)
        {

        }
    }
}
