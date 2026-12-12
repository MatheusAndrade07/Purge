using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Seltte.Purge.Domain.Entities;

namespace Seltte.Purge.Domain.Comparers
{
    public class FuroDuplicataComparer : IEqualityComparer<FuroModel>
    {
        private const double Tolerancia = 0.0001;

        public bool Equals(FuroModel x, FuroModel y)
        {
            if (x == null || y == null) return false;

            return x.Nome == y.Nome &&
                   Math.Abs(x.Posicao.X - y.Posicao.X) < Tolerancia &&
                   Math.Abs(x.Posicao.Y - y.Posicao.Y) < Tolerancia;
        }

        public int GetHashCode(FuroModel obj)
        {
            return obj.Nome.GetHashCode();
        }
    }
}
