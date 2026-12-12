# Purge para AutoCAD

Plug-in em C# para revisar furos representados pelos blocos `PAR1` a `PAR7` no desenho ativo. Ele corrige escalas e rotações, remove duplicatas e seleciona os furos sobrepostos para inspeção. O projeto usa o .NET Framework 4.8 e as bibliotecas do AutoCAD 2022.

## Comandos

| Comando | Efeito no desenho |
| --- | --- |
| `BDEL` | Busca os sete tipos de bloco, aplica as correções e exclui as duplicatas identificadas, com as exceções abaixo. Se encontrar sobreposições entre os blocos restantes, informa a quantidade de blocos envolvidos, seleciona-os e ajusta o zoom. |
| `PU` | Executa `PurgeAll` três vezes no documento ativo para limpar definições sem uso. Em seguida, executa `BDEL`. |

## Regras de processamento

- **Escala.** Converte fatores de escala negativos em positivos nos eixos X, Y e Z.
- **Rotação.** Para `PAR1`, `PAR2`, `PAR3` e `PAR7`, zera rotações com magnitude superior a 0,0001 radiano. Preserva a rotação de `PAR4`, `PAR5` e `PAR6`.
- **Duplicatas.** Compara o nome do bloco e sua posição no plano XY. Mantém a primeira ocorrência reconhecida e exclui as seguintes, exceto para `PAR5` e `PAR6`, que admitem duplicatas. A comparação usa diferença inferior a 0,0001 em cada eixo. Cada ocorrência é comparada com as já preservadas do mesmo nome, na ordem de leitura do desenho.
- **Sobreposição.** Representa cada furo por um círculo no plano XY, com raio igual ao raio-base do tipo multiplicado pelo valor absoluto da escala X. Marca os dois blocos quando a distância entre os centros é menor que a soma dos raios. A tangência exata fica fora dessa condição.

## Compilar e usar

Para compilar no Windows, instale o SDK do .NET e as referências de compilação do .NET Framework 4.8. Copie `accoremgd.dll`, `acdbmgd.dll` e `acmgd.dll` da instalação do AutoCAD 2022 para `lib/AutoCAD2022` na raiz do projeto. Em seguida, execute o comando abaixo.

```powershell
dotnet build Purge.sln -p:Platform=x64
```

A compilação Debug x64 gera `bin/x64/Debug/Purge.dll`.

No AutoCAD 2022, use `NETLOAD` para carregar `Purge.dll`. Para experimentar os comandos, abra uma cópia do desenho e digite `BDEL` ou `PU`. Ambos podem excluir blocos do desenho ativo.

## Testes unitários

```powershell
dotnet test Purge.Tests/Purge.Tests.csproj
```

A suíte usa xUnit e .NET 8 e executa sem abrir o AutoCAD. Os testes exercitam o comparador de duplicatas e o serviço de processamento, incluindo escala, rotação e sobreposição. A execução de `BDEL` e `PU` em um DWG requer validação separada dentro do AutoCAD.
