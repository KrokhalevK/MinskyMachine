using System;
using System.IO;
using System.Linq;

namespace MinskyMachine
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Эмулятор машины Минского");
            Console.WriteLine("------------------------");

            MinskyProgram program;

            if (args.Length > 0 && File.Exists(args[0]))
            {
                Console.WriteLine($"Загрузка программы из файла: {args[0]}");
                var lines = File.ReadAllLines(args[0]);
                program = ProgramParser.Parse(lines);
            }
            else
            {
                Console.WriteLine("Файл не указан, используется встроенный пример (удвоение числа в R0).");
                program = LoadSampleProgram();
            }

            int registerCount = 2;
            var machine = new MinskyMachine(program, registerCount);

            Console.Write("Введите начальное значение R0: ");
            if (!int.TryParse(Console.ReadLine(), out int initial))
                initial = 3;

            machine.SetRegister(0, initial);

            Console.WriteLine("\nКоманды программы:");
            for (int i = 0; i < program.Instructions.Count; i++)
            {
                Console.WriteLine($"{i}: {program.Instructions[i]}");
            }

            Console.WriteLine("\nРежим работы:");
            Console.WriteLine("S - шаг");
            Console.WriteLine("R - выполнить до HALT");
            Console.WriteLine("Q - выход");

            while (true)
            {
                Console.WriteLine($"\nPC = {machine.ProgramCounter}, HALT = {machine.IsHalted}");
                Console.WriteLine("Регистры: " + string.Join(", ", machine.Registers.Select((v, i) => $"R{i}={v}")));

                if (machine.IsHalted)
                {
                    Console.WriteLine("Программа завершена (HALT).");
                    break;
                }

                Console.Write("Команда (S/R/Q): ");
                var key = Console.ReadKey();
                Console.WriteLine();

                if (key.Key == ConsoleKey.Q)
                    break;

                if (key.Key == ConsoleKey.S)
                {
                    machine.Step();
                }
                else if (key.Key == ConsoleKey.R)
                {
                    try
                    {
                        machine.Run();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Ошибка при выполнении: " + ex.Message);
                        break;
                    }
                }
            }

            Console.WriteLine("\nИтоговые значения регистров:");
            Console.WriteLine(string.Join(", ", machine.Registers.Select((v, i) => $"R{i}={v}")));
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        private static MinskyProgram LoadSampleProgram()
        {
            // Пример: удвоение числа в R0, результат в R0
            // Идея: переносим R0 в R1 дважды.
            string[] lines =
            {
                "START: IFZ R0 GOTO END",
                "LOOP1: DEC R0",
                "       INC R1",
                "       GOTO START",
                "END:   IFZ R1 GOTO HALT_LABEL",
                "LOOP2: DEC R1",
                "       INC R0",
                "       INC R0",
                "       GOTO END",
                "HALT_LABEL: HALT"
            };

            return ProgramParser.Parse(lines);
        }
    }
}
