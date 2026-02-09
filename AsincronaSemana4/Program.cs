using System;

namespace Asincrona4
{
	class program
	{
		static void Main(String[] args)
		{
			int estudiantes = 5;
			int notasEstudiantes = 3;

			// Filas = Estudiantes, Columnas = Notas.
			double[,] notas = new double[estudiantes, notasEstudiantes];

			// Promedios.
			double[] promedios = new double[estudiantes];

			// Aqui se ingresan las notas.
			for (int i = 0; i < estudiantes; i++)
			{
				Console.WriteLine($"\nIngrese las notas del estudiante #{i + 1}: ");

				for (int j = 0; j < notasEstudiantes; j++)
				{
					Console.WriteLine($"Nota {j + 1}: ");
					notas[i, j] = double.Parse(Console.ReadLine());
				}
			}
			// Calcularemos el resultado de los Promedios.
			for (int i = 0; i < estudiantes; i++)
			{
				double suma = 0;

				for (int j = 0; j < notasEstudiantes; j++)
				{
					suma += notas[i, j];
				}

				promedios[i] = suma / notasEstudiantes;
			}

			// Mostraremos los resultados.

			Console.WriteLine("\n======= Resultados Finales =======");

			for (int i = 0; i < estudiantes; i++)
			{
				Console.WriteLine($"\nEstudiante #{i + 1}");

				Console.WriteLine("Notas: ");
				for (int j = 0; j < notasEstudiantes; j++)
				{
					Console.WriteLine(notas[i, j] +  " ");
				}

				Console.WriteLine($"\nPromedio: {promedios[i]: 0.00}");

			}

			Console.WriteLine("\nPresione cualquier tecla para salir...");
			Console.ReadKey();
		}
	}
}