# Algebra Solution

## 1. Identificação do grupo
- Unidade Curricular: Álgebra Linear
- Curso: Licenciatura em Engenharia Informática
- Ano letivo: 2026/2027
- Turma: D01

### Elementos do grupo
| Nome completo | Número de estudante |
|---|---|
| Júnior Nkula Augusto Geraldo | 20260545 |
| Ruben Filipe Cardoso Jaime Pinto | 20261954 |
| Yuane Lucas Ferreira De Almeida Castro | 20260883 |

## 2. Listado das funções obrigatórias implementadas
| Função | Descrição |
|---|---|
| `Matrix_Read` | Leitura de uma matriz através do teclado. |
| `Matrix_Scalar_Mult` | Multiplicação de uma matriz por um escalar. |
| `Matrix_Add` | Soma de duas matrizes. |
| `Matrix_Mult` | Multiplicação de duas matrizes. |
| `Matrix_Inverse_2x2` | Cálculo da inversa de uma matriz 2×2. |
| `Matrix_Determinant_3x3` | Cálculo do determinante de uma matriz 3×3 pelo método de Laplace. |
| `Matrix_Transpose` | Determinação da transposta de uma matriz. |
| `Matrix_IsDiagonal` | Verificação se uma matriz é diagonal. |
| `Matrix_IsUpperTriangular` | Verificação se uma matriz é triangular superior. |

### Funções auxiliares
| Função | Descrição |
|---|---|
| `Matrix_Print` | Apresentação de uma matriz na consola. |
| `Matrix_Determinant_2x2` | Cálculo do determinante de uma matriz 2×2. |

## 3. Listado das funções adicionais
| Função | Descrição |
|---|---|
| `Matrix_Trace` | Cálculo da soma dos elementos da diagonal principal de uma matriz quadrada. |
| `Matrix_IsSymmetric` | Verificação se uma matriz é simétrica. |
| `Matrix_Power` | Cálculo da potência de uma matriz quadrada com expoente inteiro não negativo. |

## 4. Observações

O programa Algebra Solution apresenta um menu interativo
que permite ao utilizador selecionar a operação matricial
que pretende realizar.

O programa apresenta as seguintes características:

- Menu interativo de operações matriciais.
- Validação dos dados introduzidos pelo utilizador.
- Verificação da compatibilidade das dimensões das matrizes.
- Definição automática das dimensões para operações de tamanho fixo.
- Apresentação organizada dos resultados na consola.
- Possibilidade de realizar várias operações sem reiniciar o programa.
- Organização de todas as funções num único ficheiro C#.
- A função `Matrix_Read` contém uma assinatura do Tester.