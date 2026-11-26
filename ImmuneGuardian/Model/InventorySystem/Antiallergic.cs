using ImmuneGuardian.Interfaces;
using ImmuneGuardian.Model.States;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImmuneGuardian.Model.InventorySystem
{
    internal class Antiallergic : ICollectibleItem
    {
        public string Name { get; } = "Antiallergic";
        public bool IsSelected { get; set; } = false;

        public void Use(Player player)
        {
            player.SetCellState(new NormalState());
        }
    }
}
