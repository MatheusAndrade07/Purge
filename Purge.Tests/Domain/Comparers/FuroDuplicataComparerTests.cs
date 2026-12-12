using Seltte.Purge.Domain.Comparers;
using Seltte.Purge.Domain.Entities;
using Xunit;

namespace Purge.Tests.Domain.Comparers
{
    public class FuroDuplicataComparerTests
    {
        private readonly FuroDuplicataComparer _comparer = new FuroDuplicataComparer();

        [Fact]
        public void Equals_MesmoNomeEMesmaPosicao_DeveSerTrue()
        {
            var furo1 = new FuroModel { Nome = "PAR1", Posicao = (10, 20, 0) };
            var furo2 = new FuroModel { Nome = "PAR1", Posicao = (10, 20, 0) };

            Assert.True(_comparer.Equals(furo1, furo2));
        }

        [Fact]
        public void Equals_NomesDiferentes_DeveSerFalse()
        {
            var furo1 = new FuroModel { Nome = "PAR1", Posicao = (10, 20, 0) };
            var furo2 = new FuroModel { Nome = "PAR2", Posicao = (10, 20, 0) };

            Assert.False(_comparer.Equals(furo1, furo2));
        }

        [Fact]
        public void Equals_PosicaoDentroDaTolerancia_DeveSerTrue()
        {
            var furo1 = new FuroModel { Nome = "PAR1", Posicao = (10.00001, 20, 0) };
            var furo2 = new FuroModel { Nome = "PAR1", Posicao = (10.00002, 20, 0) };

            Assert.True(_comparer.Equals(furo1, furo2));
        }

        [Fact]
        public void Equals_PosicaoForaDaTolerancia_DeveSerFalse()
        {
            var furo1 = new FuroModel { Nome = "PAR1", Posicao = (10.0, 20, 0) };
            var furo2 = new FuroModel { Nome = "PAR1", Posicao = (10.5, 20, 0) };

            Assert.False(_comparer.Equals(furo1, furo2));
        }

        [Fact]
        public void GetHashCode_ObjetosIguais_DevemGerarMesmoHash()
        {
            var furo1 = new FuroModel { Nome = "PAR3", Posicao = (0.00049, 5, 0) };
            var furo2 = new FuroModel { Nome = "PAR3", Posicao = (0.00051, 5, 0) };

            Assert.Equal(_comparer.GetHashCode(furo1), _comparer.GetHashCode(furo2));
        }
    }
}