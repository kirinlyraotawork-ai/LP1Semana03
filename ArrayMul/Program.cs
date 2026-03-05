using System;
using System.Globalization;
using System.Numerics;

namespace ArrayMul
{
    public class Program
    {
        private static void Main(string[] args)
        {
            float[,] matrix_a = new float [ 2 , 2 ];
            float[] matrix_b = new float [ 2 ];
            float[] matrix_c = new float [ 2 ];
            /*Matrix_c[ matrix_a*matrix_b];
            for (matrix_c[0])
            {
            
            }
            //float a11 = matrix_a[0] * matrix_b[0] + matrix_a[1] * matrix_b[1];
            //float a12 = matrix_a[2] * matrix_b [0] + matrix_a[3] * matrix_b[1];
            for (matrix_c[1])
            {
                
            }*/
             
            matrix_a[0,0] = Convert.ToSingle(args[0]);
            matrix_a[0,1] = Convert.ToSingle(args[1]);
            matrix_a[1,0] = Convert.ToSingle(args[2]);
            matrix_a[1,1] = Convert.ToSingle(args[3]);

            matrix_b[0] = Convert.ToSingle(args[4]);
            matrix_b[1] = Convert.ToSingle(args[5]);

            for ( int i=0; i < matrix_a.GetLength(0);i++ ){
                matrix_c[i] = 0;            
                for (int j= 0 ; j< matrix_b.GetLength(0) ; j++){ 
                    matrix_c[i] += matrix_a[i,j]*matrix_b[j];

                }
            
            }
            Console.Write($"| {matrix_c[0],7:f2} | \n| {matrix_c[1],7:f2} |");
            //foreach (float i in matrix_c){
            //Console.WriteLine($"[|{i,6:f2}|]");
            
            }
        }
    }

