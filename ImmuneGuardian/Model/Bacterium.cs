using ImmuneGuardian.Interfaces;
using ImmuneGuardian.Model.States;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.Automation;

namespace ImmuneGuardian.Model
{
    internal class Bacterium : IInvader
    {
        private int _demage;
        public bool Alive { get; set; } = true;
        public int Damage { get; }
        public string Name { get; } = "Bacterium";
        public Bacterium(int demage)
        {
            _demage = demage;
        }
        public void ApplyImpact(Player player) {
            if (player.Power < _demage)
                player.TakeDamage(player.Live);
            else
                Alive = false;
        }
    }
}
