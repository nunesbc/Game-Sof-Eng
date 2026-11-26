using ImmuneGuardian.Interfaces;
using ImmuneGuardian.Model.States;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImmuneGuardian.Model
{
    internal class Pollen : ITrap
    {
        private int _demage;
        public int Damage { get; }
        public string Name { get; } = "Pollen";
        public ICellState EffectState { get; set; }
        public Pollen(int demage, ICellState state)
        {
            _demage = demage;
            EffectState = state;
        }
        public void ApplyImpact(Player player)
        {
            player.SetCellState(EffectState);
        }
    }
}
