using ImmuneGuardian.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImmuneGuardian.Model.States
{
    internal class AllergicState : ICellState
    {
        private TimeSpan _duration = System.TimeSpan.FromSeconds(30);
        public string Name { get; } = "Allergic State";

        public async Task Run(Player player, ITrap trap)
        {
            TimeSpan interval = TimeSpan.FromSeconds(1);
            while ( _duration > TimeSpan.Zero && player.State == this && player.Live > 0)
            {
                await Task.Delay(interval);

                player.TakeDamage(trap.Damage);
                _duration = _duration.Subtract(interval);
            }
        }
    }
}
