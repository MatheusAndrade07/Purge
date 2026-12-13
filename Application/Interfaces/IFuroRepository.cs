using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autodesk.AutoCAD.DatabaseServices;
using Purge.Domain.Entities;

namespace Purge.Application.Interfaces
{
    public interface IFuroRepository
    {
        List<FuroModel> ObterTodosFuros();
        void AplicarAlteracoesLote(List<FuroModel> furos, out List<ObjectId> furosSobrepostosIds);
        void ExecutarPurge(int repeticoes);
    }
}
