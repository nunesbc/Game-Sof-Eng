using ImmuneGuardian.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImmuneGuardian.Model.InventorySystem
{
    internal class Inventory
    {
        List<ICollectibleItem> itens = new List<ICollectibleItem>();

        public void Add(ICollectibleItem item)
        {
            if (item != null)
            {
                itens.Add(item);
            }
        }

        public void Use(Player player)
        {
            foreach(ICollectibleItem item in itens)
            {
                if(item.IsSelected)
                {
                    item.Use(player);
                    this.Delete(item);
                }
            }
        }
        private void Delete(ICollectibleItem item)
        {
            itens.Remove(item);
        }
    }
}
