using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Purge.Domain.Entities;

namespace Purge.Application.Interfaces
{
    public interface IFuroProcessorService
    {
        void ProcessarFuros(List<FuroModel> furos);
    }
}
