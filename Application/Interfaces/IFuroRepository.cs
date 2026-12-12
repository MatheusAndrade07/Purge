using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autodesk.AutoCAD.DatabaseServices;
using Seltte.Purge.Domain.Entities;

namespace Seltte.Purge.Application.Interfaces
{
    public interface IFuroRepository
    {
        List<FuroModel> ObterTodosFuros();
        void AplicarAlteracoesLote(List<FuroModel> furos, out List<ObjectId> furosSobrepostosIds);
        void ExecutarPurge(int repeticoes);
    }
}
