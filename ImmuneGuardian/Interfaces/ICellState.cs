using ImmuneGuardian.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImmuneGuardian.Interfaces
{
    internal interface ICellState
    {
        public static string Name { get; }
        public void Run(Player player) { }

    }
}
