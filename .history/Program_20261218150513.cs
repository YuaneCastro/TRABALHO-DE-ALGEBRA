public class Program
{
    public static void Main(string[] args)
    {
        void error()
        {
            Console.Clear();
            Console.WriteLine(
                "\n===================================\n          OPÇÃO INVÁLIDA\n===================================\n\n"
            );
        }

        //funcoes auxiliares
        void Matrix_Print(double[,] Matriz)
        {
            // preenche a matriz com os valores digitados pelo usuario
            Console.Write("\n");
            for (int i = 0; i < Matriz.GetLength(0); i++)
            {
                Console.Write("| ");
                for (int j = 0; j < Matriz.GetLength(1); j++)
                {
                    Console.Write($"{Matriz[i, j], 8}");
                }
                Console.Write("   |\n");
            }
            Console.Write("\n");
        }

        double[,] Matrix_Read(int Num_mat, int tamanho)
        {
            Console.Clear();
            int N_linha = tamanho;
            int N_coluna = tamanho;
            // para matriz onde o tamanho e definido pelo usuario
            // feito por yuane ;)
            if (tamanho == 0)
            {
                bool verif_retor_lin;
                do
                {
                    if (Num_mat == 1 || Num_mat == 2)
                    {
                        Console.WriteLine(
                            $"\n===================================\n          MATRIZ {Num_mat}\n===================================\n\n"
                        );
                        Console.Write($"DIGITE O NUMERO DE LINHAS DA MATRIZ {Num_mat}: ");
                    }
                    else
                    {
                        Console.Write("DIGITE O NUMERO DE LINHAS DA MATRIZ: ");
                    }
                    verif_retor_lin = int.TryParse(Console.ReadLine(), out N_linha);
                    Console.Clear();
                    if (N_linha <= 0 || verif_retor_lin == false)
                    {
                        error();
                    }
                } while (N_linha <= 0 || verif_retor_lin == false);

                Console.Clear();
                bool verif_retor_col;
                do
                {
                    if (Num_mat == 1 || Num_mat == 2)
                    {
                        Console.WriteLine(
                            $"\n===================================\n          MATRIZ {Num_mat}\n===================================\n\n"
                        );
                        Console.Write($"DIGITE O NUMERO DE COLUNAS DA MATRIZ {Num_mat}: ");
                    }
                    else
                    {
                        Console.Write("DIGITE O NUMERO DE COLUNAS DA MATRIZ: ");
                    }
                    verif_retor_col = int.TryParse(Console.ReadLine(), out N_coluna);
                    Console.Clear();
                    if (N_coluna <= 0 || verif_retor_col == false)
                    {
                        error();
                    }
                } while (N_coluna <= 0 || verif_retor_col == false);
            }
            // cria a matriz com o numero de linhas e colunas digitado pelo usuario
            // para funcoes de tamnaho especifico ja foi definido muito antes
            // independente da situacao encontram-se para preencher a matriz
            //acreditamos nao fazer sentido pedir o tamnaho para uma funcao de tamanho exato
            double[,] Matriz = new double[N_linha, N_coluna];
            // preenche a matriz com os valores digitados pelo usuario
            for (int i = 0; i < Matriz.GetLength(0); i++)
            {
                for (int j = 0; j < Matriz.GetLength(1); j++)
                {
                    Console.Clear();
                    bool verif_retor;
                    do
                    {
                        if (Num_mat == 1 || Num_mat == 2)
                            Console.WriteLine(
                                $"\n===================================\n          MATRIZ {Num_mat}\n===================================\n\n"
                            );
                        Console.Write($"DIGITE O VALOR DA POSICAO [{i + 1},{j + 1}]: ");
                        verif_retor = double.TryParse(Console.ReadLine(), out Matriz[i, j]);
                        if (verif_retor == false)
                        {
                            error();
                        }
                    } while (verif_retor == false);
                }
            }
            return Matriz;
        }

        double Matrix_Determinant_2x2(double[,] Matriz)
        {
            return (Matriz[0, 0] * Matriz[1, 1]) - (Matriz[0, 1] * Matriz[1, 0]);
        }

        //funcoes principais
        void Matrix_Scalar_Mult()
        {
            //1 - Multiplicação por um escalar
            int Num_mat = 0;
            double[,] Matriz_result_scalar = Matrix_Read(Num_mat, 0);
            Console.WriteLine(
                "\n\n===================================\n         ESTA É A MATRIZ ORIGINAL\n==================================="
            );
            Matrix_Print(Matriz_result_scalar);
            double escalar;
            bool verif_retor;
            do
            {
                Console.Write("\n\nDIGITE O ESCALAR: ");
                verif_retor = double.TryParse(Console.ReadLine(), out escalar);
                Console.Clear();
                if (verif_retor == false)
                {
                    error();
                }
            } while (verif_retor == false);
            for (int i = 0; i < Matriz_result_scalar.GetLength(0); i++)
            {
                for (int j = 0; j < Matriz_result_scalar.GetLength(1); j++)
                {
                    Matriz_result_scalar[i, j] *= escalar;
                }
            }

            Console.Clear();
            Console.WriteLine(
                "\n\n====================================================\n ESTE É O RESULTADO DA MULTIPLICAÇÃO POR UM ESCALAR\n===================================================="
            );
            Matrix_Print(Matriz_result_scalar);
        }

        void Matrix_Add()
        {
            //2 - Soma de matrizes
            int Num_mat = 1;
            double[,] Matriz1 = Matrix_Read(Num_mat, 0);
            Num_mat = 2;
            double[,] Matriz2 = Matrix_Read(Num_mat, 0);
            if (
                Matriz1.GetLength(0) != Matriz2.GetLength(0)
                || Matriz1.GetLength(1) != Matriz2.GetLength(1)
            )
            {
                Console.WriteLine("AS MATRIZES NAO TEM O MESMO TAMANHO, NAO E POSSIVEL SOMA-LAS");
                return;
            }
            double[,] Matriz_result_soma = new double[Matriz1.GetLength(0), Matriz1.GetLength(1)];
            for (int i = 0; i < Matriz_result_soma.GetLength(0); i++)
            {
                for (int j = 0; j < Matriz_result_soma.GetLength(1); j++)
                {
                    Matriz_result_soma[i, j] = Matriz1[i, j] + Matriz2[i, j];
                }
            }
            Console.Clear();
            Console.WriteLine(
                "\n\n====================================================\n ESTE É O RESULTADO DA SOMA DE MATRIZES\n===================================================="
            );
            Matrix_Print(Matriz_result_soma);
        }

        void Matrix_Mult()
        {
            //3 - Multiplicação de matrizes
            int Num_mat = 1;
            double[,] MatrizM1 = Matrix_Read(Num_mat, 0);
            Num_mat = 2;
            double[,] MatrizM2 = Matrix_Read(Num_mat, 0);
            if (MatrizM1.GetLength(1) != MatrizM2.GetLength(0))
            {
                Console.WriteLine(
                    "AS MATRIZES NAO TEM O TAMANHO COMPATIVEL, NAO E POSSIVEL MULTIPLICA-LAS"
                );
                return;
            }
            double[,] Matriz_result_mult = new double[MatrizM1.GetLength(0), MatrizM2.GetLength(1)];
            for (int i = 0; i < Matriz_result_mult.GetLength(0); i++)
            {
                for (int j = 0; j < Matriz_result_mult.GetLength(1); j++)
                {
                    for (int k = 0; k < MatrizM1.GetLength(1); k++)
                    {
                        Matriz_result_mult[i, j] += MatrizM1[i, k] * MatrizM2[k, j];
                    }
                }
            }
            Console.Clear();
            Console.WriteLine(
                "\n\n====================================================\n ESTE É O RESULTADO DA MULTIPLICAÇÃO DE MATRIZES\n===================================================="
            );
            Matrix_Print(Matriz_result_mult);
        }

        void Matrix_Transpose()
        {
            //4 - Transposta de uma matriz
            int Num_mat = 0;
            double[,] Matriz = Matrix_Read(Num_mat, 0);
            Console.Clear();
            Console.WriteLine(
                "\n\n===================================\n     ESTA É A MATRIZ ORIGINAL\n==================================="
            );
            Matrix_Print(Matriz);
            Console.WriteLine(
                "\n\n===================================\n    ESTA É A MATRIZ TRANSPOSTA\n==================================="
            );
            double[,] Matriz_transposta = new double[Matriz.GetLength(1), Matriz.GetLength(0)];
            for (int i = 0; i < Matriz.GetLength(0); i++)
            {
                for (int j = 0; j < Matriz.GetLength(1); j++)
                {
                    Matriz_transposta[j, i] = Matriz[i, j];
                }
            }
            Matrix_Print(Matriz_transposta);
        }

        void Matrix_IsDiagonal()
        {
            // 5 - Verificar se uma matriz é diagonal
            int Num_mat = 0;
            double[,] MatrizDiag = Matrix_Read(Num_mat, 0);
            Console.Clear();
            Console.WriteLine(
                "\n\n===================================\n     ESTA É A MATRIZ ORIGINAL\n==================================="
            );
            Matrix_Print(MatrizDiag);
            if (MatrizDiag.GetLength(0) != MatrizDiag.GetLength(1))
            {
                Console.WriteLine("A MATRIZ NÃO É DIAGONAL.");
                return;
            }
            for (int i = 0; i < MatrizDiag.GetLength(0); i++)
            {
                for (int j = 0; j < MatrizDiag.GetLength(1); j++)
                {
                    if (i != j && MatrizDiag[i, j] != 0)
                    {
                        Console.WriteLine("A MATRIZ NÃO É DIAGONAL.");
                        return;
                    }
                }
            }
            Console.WriteLine("A MATRIZ É DIAGONAL.");
        }

        void Matrix_IsUpperTriangular()
        {
            // 6 - Verificar se uma matriz é triangular superior
            int Num_mat = 0;
            double[,] MatrizTri = Matrix_Read(Num_mat, 0);
            Console.Clear();
            Console.WriteLine(
                "\n\n===================================\n     ESTA É A MATRIZ ORIGINAL\n==================================="
            );
            Matrix_Print(MatrizTri);
            if (MatrizTri.GetLength(0) != MatrizTri.GetLength(1))
            {
                Console.WriteLine("A MATRIZ NÃO É TRIANGULAR SUPERIOR.");
                return;
            }
            for (int i = 0; i < MatrizTri.GetLength(0); i++)
            {
                for (int j = 0; j < i; j++)
                {
                    if (MatrizTri[i, j] != 0)
                    {
                        Console.WriteLine("A MATRIZ NÃO É TRIANGULAR SUPERIOR.");
                        return;
                    }
                }
            }
            Console.WriteLine("A MATRIZ É TRIANGULAR SUPERIOR.");
        }

        void Matrix_Inverse_2x2()
        {
            // 7 - Inversa de uma matriz 2×2
            int Num_mat = 0;
            double[,] MatrizInv = Matrix_Read(Num_mat, 2);
            Console.Clear();
            if (MatrizInv.GetLength(0) != 2 || MatrizInv.GetLength(1) != 2)
            {
                Console.WriteLine("A MATRIZ TEM DE SER 2x2 PARA CALCULAR A INVERSA.");
                return;
            }
            double det_matriz = Matrix_Determinant_2x2(MatrizInv);
            if (det_matriz == 0)
            {
                Console.WriteLine("O DETERMINANTE É 0, LOGO A MATRIZ NÃO É INVERSÍVEL.");
                return;
            }
            Console.WriteLine(
                "\n\n===================================\n     ESTA É A MATRIZ ORIGINAL\n==================================="
            );
            Matrix_Print(MatrizInv);
            Console.WriteLine(
                "\n\n===================================\n     ESTA É A MATRIZ INVERSA\n==================================="
            );
            double[,] Matriz_result_inv = new double[2, 2];

            Matriz_result_inv[0, 0] = MatrizInv[1, 1] / det_matriz;
            Matriz_result_inv[0, 1] = -MatrizInv[0, 1] / det_matriz;
            Matriz_result_inv[1, 0] = -MatrizInv[1, 0] / det_matriz;
            Matriz_result_inv[1, 1] = MatrizInv[0, 0] / det_matriz;
            Matrix_Print(Matriz_result_inv);
        }

        void Matrix_Determinant_3x3()
        {
            // 8 - Determinante de uma matriz 3×3 por Laplace
            int Num_mat = 0;
            double[,] MatrizDet3 = Matrix_Read(Num_mat, 3);
            Console.Clear();
            if (MatrizDet3.GetLength(0) != 3 || MatrizDet3.GetLength(1) != 3)
            {
                Console.WriteLine("A MATRIZ TEM DE SER 3x3 PARA CALCULAR ESTE DETERMINANTE.");
                return;
            }
            Console.WriteLine(
                "\n\n===================================\n     ESTA É A MATRIZ ORIGINAL\n==================================="
            );
            Matrix_Print(MatrizDet3);
            double det3x3 = 0;
            for (int j = 0; j < 3; j++)
            {
                int col1 = (j + 1) % 3;
                int col2 = (j + 2) % 3;

                double[,] subMatriz = new double[2, 2];
                subMatriz[0, 0] = MatrizDet3[1, col1];
                subMatriz[0, 1] = MatrizDet3[1, col2];
                subMatriz[1, 0] = MatrizDet3[2, col1];
                subMatriz[1, 1] = MatrizDet3[2, col2];

                det3x3 += MatrizDet3[0, j] * Matrix_Determinant_2x2(subMatriz);
            }
            Console.WriteLine(
                $"\n===================================================\n O DETERMINANTE DA MATRIZ 3x3 É: {det3x3}\n==================================================="
            );
        }

        //funcoes adicionais
        void Matrix_Trace()
        {
            int Num_mat = 0;
            double[,] MatrizTraco = Matrix_Read(Num_mat, 0);
            Console.Clear();
            if (MatrizTraco.GetLength(0) != MatrizTraco.GetLength(1))
            {
                Console.WriteLine("A MATRIZ TEM DE SER QUADRADA PARA CALCULAR O TRAÇO.");
                return;
            }
            Console.WriteLine(
                "\n\n===================================\n     ESTA É A MATRIZ ORIGINAL\n==================================="
            );
            Matrix_Print(MatrizTraco);
            double traco = 0;
            for (int i = 0; i < MatrizTraco.GetLength(0); i++)
            {
                traco += MatrizTraco[i, i];
            }
            Console.WriteLine(
                $"\n===================================================\n O TRAÇO DA MATRIZ É: {traco}\n==================================================="
            );
        }

        void Matrix_IsSymmetric()
        {
            int Num_mat = 0;
            double[,] MatrizSim = Matrix_Read(Num_mat, 0);
            Console.Clear();
            Console.WriteLine(
                "\n\n===================================\n     ESTA É A MATRIZ ORIGINAL\n==================================="
            );
            Matrix_Print(MatrizSim);
            if (MatrizSim.GetLength(0) != MatrizSim.GetLength(1))
            {
                Console.WriteLine("A MATRIZ NÃO É SIMÉTRICA.");
                return;
            }
            for (int i = 0; i < MatrizSim.GetLength(0); i++)
            {
                for (int j = 0; j < MatrizSim.GetLength(1); j++)
                {
                    if (MatrizSim[i, j] != MatrizSim[j, i])
                    {
                        Console.WriteLine("A MATRIZ NÃO É SIMÉTRICA.");
                        return;
                    }
                }
            }
            Console.WriteLine("A MATRIZ É SIMÉTRICA.");
        }

        void Matrix_Power()
        {
            // 11 - Potência de uma matriz M^n (Extra)
            int Num_mat = 0;
            double[,] MatrizPot = Matrix_Read(Num_mat, 0);
            Console.Clear();
            if (MatrizPot.GetLength(0) != MatrizPot.GetLength(1))
            {
                Console.WriteLine("A MATRIZ TEM DE SER QUADRADA PARA CALCULAR A POTÊNCIA.");
                return;
            }
            int expoente;
            bool verif_exp;
            do
            {
                Console.Write("\n\nDIGITE O EXPOENTE (INTEIRO >= 0): ");
                verif_exp = int.TryParse(Console.ReadLine(), out expoente);
                Console.Clear();
                if (verif_exp == false || expoente < 0)
                {
                    error();
                }
            } while (verif_exp == false || expoente < 0);

            Console.WriteLine(
                "\n\n===================================\n     ESTA É A MATRIZ ORIGINAL\n==================================="
            );
            Matrix_Print(MatrizPot);
            Console.WriteLine(
                $"\n\n====================================================\n ESTE É O RESULTADO DA POTÊNCIA (M^{expoente})\n===================================================="
            );
            int n = MatrizPot.GetLength(0);
            double[,] Matriz_result_pot = new double[n, n];

            for (int i = 0; i < n; i++)
            {
                Matriz_result_pot[i, i] = 1;
            }

            for (int p = 0; p < expoente; p++)
            {
                double[,] Matriz_resultante = new double[n, n];
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < n; j++)
                    {
                        for (int k = 0; k < n; k++)
                        {
                            Matriz_resultante[i, j] += Matriz_result_pot[i, k] * MatrizPot[k, j];
                        }
                    }
                }
                Matriz_result_pot = Matriz_resultante;
            }
            Matrix_Print(Matriz_result_pot);
        }

        bool a = true;
        while (a == true)
        {
            Console.Write(
                "\n===================================\n   BEM VINDO AO ALGEBRA SOLUTION\n   Operações com matrizes\n===================================\n\n"
            );

            // verifica se o usuario digitou uuma das opcoes validas, caso contrario pede para digitar novamente
            // Verifica se o número digitado esta no intervalo de solucoes
            // verifica se nao e uma leetra digitada
            int op;
            bool verif_retor_op;
            do
            {
                Console.Write("QUE OPERACAO PRETENDE EXECUTAR NA MATRIZ?\n1 - Multiplicação por um escalar\n2 - Soma de matrizes\n3 - Multiplicação de matrizes\n4 - Transposta de uma matriz\n5 - Verificar se uma matriz é diagonal\n6 - Verificar se uma matriz é triangular superior \n7 - Inversa de uma matriz 2×2 \n8 - Determinante de uma matriz 3×3 por Laplace\n\n");
                Console.Write("OPERAÇÕES ADICIONAIS\n\n9 - Traço de uma matriz (Extra)\n10 - Verificar se uma matriz é simétrica (Extra)\n11 - Potência de uma matriz M^n (Extra)\n\n");
                Console.WriteLine("-------------------\n0 - Sair\n-------------------");
                Console.Write("DIGITE O NUMERO DA OPCAO: ");
                verif_retor_op = int.TryParse(Console.ReadLine(), out op);
                Console.Clear();
                if (verif_retor_op == false || op < 0 || op > 11)
                {
                    error();
                }
            } while (verif_retor_op == false || op < 0 || op > 11);
            Console.Clear();
            switch (op)
            {
                case 0:
                    return;
                case 1:
                    Matrix_Scalar_Mult();
                    break;
                case 2:
                    Matrix_Add();
                    break;
                case 3:
                    Matrix_Mult();
                    break;
                case 4:
                    Matrix_Transpose();
                    break;
                case 5:
                    Matrix_IsDiagonal();
                    break;
                case 6:
                    Matrix_IsUpperTriangular();
                    break;
                case 7:
                    Matrix_Inverse_2x2();
                    break;
                case 8:
                    Matrix_Determinant_3x3();
                    break;
                case 9:
                    Matrix_Trace();
                    break;
                case 10:
                    Matrix_IsSymmetric();
                    break;
                case 11:
                    Matrix_Power();
                    break;
            }

            int opcao_continuar = 0;
            do
            {
                Console.Write("\n\nPRETENDE CONTINUAR? (S/N): ");
                string? resposta = Console.ReadLine();
                Console.Clear();
                if (resposta == "N" || resposta == "n")
                {
                    return;
                }
                else if (resposta == "S" || resposta == "s")
                {
                    opcao_continuar = 1;
                    continue;
                }
                else
                {
                    Console.WriteLine("RESPOSTA INVALIDA, DIGITE NOVAMENTE");
                    continue;
                }
            } while (opcao_continuar == 0);
            Console.Clear();
        }
    }
}