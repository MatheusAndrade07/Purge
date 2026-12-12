using Seltte.Purge.Application.Interfaces;
using Seltte.Purge.Domain.Comparers;
using Seltte.Purge.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Seltte.Purge.Application.Services
{
    public class FuroProcessorService : IFuroProcessorService
    {
        public void ProcessarFuros(List<FuroModel> furos)
        {
            NormalizarDados(furos);
            RemoverDuplicatas(furos);
            DetectarSobreposicoes(furos);
        }

        private void NormalizarDados(List<FuroModel> furos)
        {
            foreach (var furo in furos)
            {
                bool alterado = false;

                if (furo.ScaleX < 0 || furo.ScaleY < 0 || furo.ScaleZ < 0)
                {
                    furo.ScaleX = Math.Abs(furo.ScaleX);
                    furo.ScaleY = Math.Abs(furo.ScaleY);
                    furo.ScaleZ = Math.Abs(furo.ScaleZ);
                    alterado = true;
                }

                if (furo.Nome != "PAR4" && furo.Nome != "PAR5" && furo.Nome != "PAR6")
                {
                    if (Math.Abs(furo.Rotacao) > 0.0001)
                    {
                        furo.Rotacao = 0.0;
                        alterado = true;
                    }
                }

                furo.PrecisaNormalizar = alterado;
            }
        }

        private void RemoverDuplicatas(List<FuroModel> furos)
        {
            var comparador = new FuroDuplicataComparer();
            var gruposPorNome = furos.GroupBy(furo => furo.Nome);

            foreach (var grupo in gruposPorNome)
            {
                if (grupo.Key == "PAR5" || grupo.Key == "PAR6") continue;

                var preservados = new List<FuroModel>();

                foreach (var furo in grupo)
                {
                    if (preservados.Any(preservado => comparador.Equals(preservado, furo)))
                    {
                        furo.PrecisaDeletar = true;
                        continue;
                    }

                    preservados.Add(furo);
                }
            }
        }

        private void DetectarSobreposicoes(List<FuroModel> furos)
        {
            var furosAtivos = furos.Where(f => !f.PrecisaDeletar).ToList();
            int count = furosAtivos.Count;

            for (int i = 0; i < count; i++)
            {
                var fBase = furosAtivos[i];

                for (int j = i + 1; j < count; j++)
                {
                    var fAlvo = furosAtivos[j];

                    double dx = fBase.Posicao.X - fAlvo.Posicao.X;
                    double dy = fBase.Posicao.Y - fAlvo.Posicao.Y;
                    double distQuadrada = (dx * dx) + (dy * dy);

                    double somaRaios = fBase.RaioReal + fAlvo.RaioReal;
                    double somaRaiosQuadrada = somaRaios * somaRaios;

                    if (distQuadrada < somaRaiosQuadrada)
                    {
                        fBase.Sobreposto = true;
                        fAlvo.Sobreposto = true;
                    }
                }
            }
        }
    }
}