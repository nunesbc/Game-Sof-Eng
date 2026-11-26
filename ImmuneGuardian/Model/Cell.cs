using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImmuneGuardian.Model
{
    internal abstract class Cell
    {
        public abstract void Attack(Player player, Enemy enemy);

    }
}
