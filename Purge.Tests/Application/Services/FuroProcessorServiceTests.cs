using System.Collections.Generic;
using Seltte.Purge.Application.Services;
using Seltte.Purge.Domain.Entities;
using Xunit;

namespace Purge.Tests.Application.Services
{
    public class FuroProcessorServiceTests
    {
        private readonly FuroProcessorService _service = new FuroProcessorService();

        [Theory]
        [InlineData(0.00049, 0, 0.00051, 0, true)]
        [InlineData(0, -0.00049, 0, -0.00051, true)]
        [InlineData(0, 0, 0.0001, 0, false)]
        [InlineData(0, 0, 0, 0.0001, false)]
        public void ProcessarFuros_RespeitaToleranciaEmCadaEixo(
            double xOriginal, double yOriginal, double xSeguinte, double ySeguinte, bool deveDeletar)
        {
            var original = new FuroModel { Nome = "PAR1", Posicao = (xOriginal, yOriginal, 0) };
            var seguinte = new FuroModel { Nome = "PAR1", Posicao = (xSeguinte, ySeguinte, 0) };

            _service.ProcessarFuros(new List<FuroModel> { original, seguinte });

            Assert.False(original.PrecisaDeletar);
            Assert.Equal(deveDeletar, seguinte.PrecisaDeletar);
        }

        [Fact]
        public void ProcessarFuros_ComparaApenasComOcorrenciasPreservadas()
        {
            var primeiro = new FuroModel { Nome = "PAR1", Posicao = (0, 0, 0) };
            var intermediario = new FuroModel { Nome = "PAR1", Posicao = (0.00009, 0, 0) };
            var ultimo = new FuroModel { Nome = "PAR1", Posicao = (0.00018, 0, 0) };

            _service.ProcessarFuros(new List<FuroModel> { primeiro, intermediario, ultimo });

            Assert.False(primeiro.PrecisaDeletar);
            Assert.True(intermediario.PrecisaDeletar);
            Assert.False(ultimo.PrecisaDeletar);
        }

        [Fact]
        public void ProcessarFuros_EscalaNegativa_DeveSerNormalizadaParaPositiva()
        {
            var furo = new FuroModel
            {
                Nome = "PAR1",
                Posicao = (0, 0, 0),
                ScaleX = -1,
                ScaleY = -1,
                ScaleZ = -1
            };
            var furos = new List<FuroModel> { furo };

            _service.ProcessarFuros(furos);

            Assert.True(furo.PrecisaNormalizar);
            Assert.Equal(1, furo.ScaleX);
            Assert.Equal(1, furo.ScaleY);
            Assert.Equal(1, furo.ScaleZ);
        }

        [Fact]
        public void ProcessarFuros_RotacaoInvalida_DeveSerZeradaParaTiposComuns()
        {
            var furo = new FuroModel
            {
                Nome = "PAR1",
                Posicao = (0, 0, 0),
                ScaleX = 1,
                ScaleY = 1,
                ScaleZ = 1,
                Rotacao = 0.5
            };
            var furos = new List<FuroModel> { furo };

            _service.ProcessarFuros(furos);

            Assert.Equal(0.0, furo.Rotacao);
        }

        [Fact]
        public void ProcessarFuros_RotacaoDeveSerPreservada_ParaTiposComRotacaoSignificativa()
        {
            var furo = new FuroModel
            {
                Nome = "PAR4",
                Posicao = (0, 0, 0),
                ScaleX = 1,
                ScaleY = 1,
                ScaleZ = 1,
                Rotacao = 0.5
            };
            var furos = new List<FuroModel> { furo };

            _service.ProcessarFuros(furos);

            Assert.Equal(0.5, furo.Rotacao);
        }

        [Fact]
        public void ProcessarFuros_FuroDuplicado_DeveMarcarSegundoParaDeletar()
        {
            var original = new FuroModel { Nome = "PAR1", Posicao = (0, 0, 0), ScaleX = 1, ScaleY = 1, ScaleZ = 1 };
            var duplicado = new FuroModel { Nome = "PAR1", Posicao = (0, 0, 0), ScaleX = 1, ScaleY = 1, ScaleZ = 1 };
            var furos = new List<FuroModel> { original, duplicado };

            _service.ProcessarFuros(furos);

            Assert.False(original.PrecisaDeletar);
            Assert.True(duplicado.PrecisaDeletar);
        }

        [Theory]
        [InlineData("PAR5")]
        [InlineData("PAR6")]
        public void ProcessarFuros_PreservaDuplicatasDosTiposPermitidos(string nome)
        {
            var original = new FuroModel { Nome = nome, Posicao = (0, 0, 0), ScaleX = 1, ScaleY = 1, ScaleZ = 1 };
            var duplicado = new FuroModel { Nome = nome, Posicao = (0, 0, 0), ScaleX = 1, ScaleY = 1, ScaleZ = 1 };
            var furos = new List<FuroModel> { original, duplicado };

            _service.ProcessarFuros(furos);

            Assert.False(original.PrecisaDeletar);
            Assert.False(duplicado.PrecisaDeletar);
        }

        [Fact]
        public void ProcessarFuros_FurosProximosComRaiosQueSeTocam_DevemSerMarcadosComoSobrepostos()
        {
            var furo1 = new FuroModel { Nome = "PAR1", Posicao = (0, 0, 0), ScaleX = 1, ScaleY = 1, ScaleZ = 1, RaioReal = 10 };
            var furo2 = new FuroModel { Nome = "PAR1", Posicao = (5, 0, 0), ScaleX = 1, ScaleY = 1, ScaleZ = 1, RaioReal = 10 };
            var furos = new List<FuroModel> { furo1, furo2 };

            _service.ProcessarFuros(furos);

            Assert.True(furo1.Sobreposto);
            Assert.True(furo2.Sobreposto);
        }

        [Fact]
        public void ProcessarFuros_FurosDistantes_NaoDevemSerMarcadosComoSobrepostos()
        {
            var furo1 = new FuroModel { Nome = "PAR1", Posicao = (0, 0, 0), ScaleX = 1, ScaleY = 1, ScaleZ = 1, RaioReal = 10 };
            var furo2 = new FuroModel { Nome = "PAR2", Posicao = (1000, 0, 0), ScaleX = 1, ScaleY = 1, ScaleZ = 1, RaioReal = 10 };
            var furos = new List<FuroModel> { furo1, furo2 };

            _service.ProcessarFuros(furos);

            Assert.False(furo1.Sobreposto);
            Assert.False(furo2.Sobreposto);
        }
    }
}