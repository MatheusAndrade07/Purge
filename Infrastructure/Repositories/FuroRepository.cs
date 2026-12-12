using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Seltte.Purge.Application.Interfaces;
using Seltte.Purge.Domain.Constants;
using Seltte.Purge.Domain.Entities;
using Seltte.Purge.Infrastructure.Extensions;
using System;
using System.Collections.Generic;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Application;

namespace Seltte.Purge.Infrastructure.Repositories
{
    public class FuroRepository : IFuroRepository
    {
        private readonly Database _database;
        private readonly Editor _editor;

        public FuroRepository()
        {
            var doc = AcApp.DocumentManager.MdiActiveDocument;
            _database = doc.Database;
            _editor = doc.Editor;
        }

        public List<FuroModel> ObterTodosFuros()
        {
            var furos = new List<FuroModel>();

            var tvs = new TypedValue[]
            {
                new TypedValue((int)DxfCode.Start, "INSERT"),
                new TypedValue((int)DxfCode.BlockName, string.Join(",", FuroConstants.FurosValidos))
            };

            var filter = new SelectionFilter(tvs);
            var selRes = _editor.SelectAll(filter);

            if (selRes.Status != PromptStatus.OK)
            {
                return furos;
            }

            using (var tr = _database.TransactionManager.StartTransaction())
            {
                foreach (SelectedObject sObj in selRes.Value)
                {
                    var blk = tr.ObterEntidadeLeitura<BlockReference>(sObj.ObjectId);
                    double raioBase = FuroConstants.ObterRaioBase(blk.Name);

                    furos.Add(new FuroModel
                    {
                        Handle = blk.Handle.Value,
                        Nome = blk.Name,
                        Posicao = (blk.Position.X, blk.Position.Y, blk.Position.Z),
                        ScaleX = blk.ScaleFactors.X,
                        ScaleY = blk.ScaleFactors.Y,
                        ScaleZ = blk.ScaleFactors.Z,
                        Rotacao = blk.Rotation,
                        RaioReal = raioBase * Math.Abs(blk.ScaleFactors.X)
                    });
                }
                tr.Commit();
            }

            return furos;
        }

        public void AplicarAlteracoesLote(List<FuroModel> furos, out List<ObjectId> furosSobrepostosIds)
        {
            furosSobrepostosIds = new List<ObjectId>();

            using (var tr = _database.TransactionManager.StartTransaction())
            {
                foreach (var furo in furos)
                {
                    if (!furo.PrecisaDeletar && !furo.PrecisaNormalizar && !furo.Sobreposto) continue;

                    var id = _database.GetObjectId(false, new Handle(furo.Handle), 0);
                    if (furo.PrecisaDeletar)
                    {
                        var blk = tr.ObterEntidadeEscrita<BlockReference>(id);
                        blk.Erase();
                        continue;
                    }

                    if (furo.PrecisaNormalizar)
                    {
                        var blk = tr.ObterEntidadeEscrita<BlockReference>(id);
                        blk.ScaleFactors = new Autodesk.AutoCAD.Geometry.Scale3d(furo.ScaleX, furo.ScaleY, furo.ScaleZ);
                        blk.Rotation = furo.Rotacao;
                    }

                    if (furo.Sobreposto)
                    {
                        furosSobrepostosIds.Add(id);
                    }
                }
                tr.Commit();
            }
        }

        public void ExecutarPurge(int repeticoes)
        {
            dynamic acadApp = AcApp.AcadApplication;
            dynamic acadDoc = acadApp.ActiveDocument;

            for (int i = 0; i < repeticoes; i++)
            {
                acadDoc.PurgeAll();
            }
        }
    }
}