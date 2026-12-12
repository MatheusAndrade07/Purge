using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Runtime;
using Seltte.Purge.Application.Services;
using Seltte.Purge.Infrastructure.Repositories;
using System.Collections.Generic;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Application;

namespace Seltte.Purge.Presentation.Commands
{
    public class PurgeCommands
    {
        [CommandMethod("BDEL")]
        public void ComandoBDEL()
        {
            var doc = AcApp.DocumentManager.MdiActiveDocument;
            var ed = doc.Editor;

            ed.WriteMessage("\nIniciando verificação BDEL...");

            var repositorio = new FuroRepository();
            var furos = repositorio.ObterTodosFuros();

            if (furos.Count == 0)
            {
                ed.WriteMessage("\nNenhum bloco encontrado.");
                return;
            }

            ed.WriteMessage($"\nEncontrados {furos.Count} blocos. Processando...");

            var processor = new FuroProcessorService();
            processor.ProcessarFuros(furos);

            repositorio.AplicarAlteracoesLote(furos, out List<ObjectId> furosSobrepostosIds);

            if (furosSobrepostosIds.Count > 0)
            {
                ed.WriteMessage($"\nATENÇÃO: Encontrados {furosSobrepostosIds.Count} blocos com sobreposição.");

                using (var tr = doc.Database.TransactionManager.StartTransaction())
                {
                    var extents = new Extents3d();
                    bool primeiro = true;

                    foreach (var id in furosSobrepostosIds)
                    {
                        var ent = (Entity)tr.GetObject(id, OpenMode.ForRead);
                        if (primeiro)
                        {
                            extents = ent.GeometricExtents;
                            primeiro = false;
                        }
                        else
                        {
                            extents.AddExtents(ent.GeometricExtents);
                        }
                    }

                    double padX = (extents.MaxPoint.X - extents.MinPoint.X) * 0.2;
                    double padY = (extents.MaxPoint.Y - extents.MinPoint.Y) * 0.2;

                    if (padX < 1.0) padX = 50.0;
                    if (padY < 1.0) padY = 50.0;

                    dynamic acadApp = AcApp.AcadApplication;
                    double[] min = { extents.MinPoint.X - padX, extents.MinPoint.Y - padY, 0 };
                    double[] max = { extents.MaxPoint.X + padX, extents.MaxPoint.Y + padY, 0 };

                    acadApp.ZoomWindow(min, max);
                    tr.Commit();
                }

                ed.SetImpliedSelection(furosSobrepostosIds.ToArray());
            }

            ed.WriteMessage("\nRotina BDEL completada com sucesso.");
        }

        [CommandMethod("PU")]
        public void ComandoPU()
        {
            var ed = AcApp.DocumentManager.MdiActiveDocument.Editor;

            var repositorio = new FuroRepository();
            repositorio.ExecutarPurge(3);

            ed.WriteMessage("\nPurge concluído.");

            ComandoBDEL();
        }
    }
}