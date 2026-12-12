using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autodesk.AutoCAD.DatabaseServices;

namespace Seltte.Purge.Infrastructure.Extensions
{
    public static class AutoCadTransactionExtensions
    {
        public static T ObterEntidadeLeitura<T>(this Transaction tr, ObjectId id) where T : DBObject
        {
            return (T)tr.GetObject(id, OpenMode.ForRead);
        }

        public static T ObterEntidadeEscrita<T>(this Transaction tr, ObjectId id) where T : DBObject
        {
            return (T)tr.GetObject(id, OpenMode.ForWrite);
        }
    }
}
