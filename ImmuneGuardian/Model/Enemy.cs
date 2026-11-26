using ImmuneGuardian.Interfaces;
using ImmuneGuardian.Model.States;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImmuneGuardian.Model
{
    internal class Enemy
    {
        private ICellState _state;
        public IInvader invader;
        public void Attack(Player player)
        {
            invader.ApplyImpact(player);
        }
        public bool IsDead()
        {
            return !invader.Alive;
        }
    }
}
