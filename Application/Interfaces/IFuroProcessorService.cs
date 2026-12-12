using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Seltte.Purge.Domain.Entities;

namespace Seltte.Purge.Application.Interfaces
{
    public interface IFuroProcessorService
    {
        void ProcessarFuros(List<FuroModel> furos);
    }
}
