using System;
using System.Collections.Generic;

namespace MinskyMachine
{
    public static class ProgramParser
    {
        // Формат строк:
        // LABEL: INC R0
        // LABEL: DEC R1
        // LABEL: IFZ R0 GOTO END
        // LABEL: GOTO LOOP
        // LABEL: HALT
        // Метка может быть пустой: "INC R0"

        public static MinskyProgram Parse(IEnumerable<string> lines)
        {
            var program = new MinskyProgram();

            foreach (var rawLine in lines)
            {
                var line = rawLine.Trim();
                if (string.IsNullOrWhiteSpace(line)) continue;
                if (line.StartsWith("#")) continue;

                string label = null;
                string rest = line;

                int colonIndex = line.IndexOf(':');
                if (colonIndex >= 0)
                {
                    label = line[..colonIndex].Trim();
                    rest = line[(colonIndex + 1)..].Trim();
                }

                var tokens = rest.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (tokens.Length == 0) continue;

                Instruction instruction = tokens[0].ToUpper() switch
                {
                    "INC" => ParseInc(label, tokens),
                    "DEC" => ParseDec(label, tokens),
                    "IFZ" => ParseIfz(label, tokens),
                    "GOTO" => ParseGoto(label, tokens),
                    "HALT" => new Instruction(label, InstructionType.Halt),
                    _ => throw new InvalidOperationException($"Неизвестная команда: {tokens[0]}")
                };

                program.AddInstruction(instruction);
            }

            return program;
        }

        private static Instruction ParseInc(string label, string[] tokens)
        {
            if (tokens.Length != 2)
                throw new InvalidOperationException("Ожидалось: INC Rn");

            int reg = ParseRegister(tokens[1]);
            return new Instruction(label, InstructionType.Inc, reg);
        }

        private static Instruction ParseDec(string label, string[] tokens)
        {
            if (tokens.Length != 2)
                throw new InvalidOperationException("Ожидалось: DEC Rn");

            int reg = ParseRegister(tokens[1]);
            return new Instruction(label, InstructionType.Dec, reg);
        }

        private static Instruction ParseIfz(string label, string[] tokens)
        {
            // IFZ R0 GOTO END
            if (tokens.Length != 4 || tokens[2].ToUpper() != "GOTO")
                throw new InvalidOperationException("Ожидалось: IFZ Rn GOTO LABEL");

            int reg = ParseRegister(tokens[1]);
            string targetLabel = tokens[3];
            return new Instruction(label, InstructionType.IfZeroGoto, reg, targetLabel);
        }

        private static Instruction ParseGoto(string label, string[] tokens)
        {
            if (tokens.Length != 2)
                throw new InvalidOperationException("Ожидалось: GOTO LABEL");

            string targetLabel = tokens[1];
            return new Instruction(label, InstructionType.Goto, -1, targetLabel);
        }

        private static int ParseRegister(string token)
        {
            token = token.Trim().ToUpper();
            if (!token.StartsWith("R"))
                throw new InvalidOperationException("Регистр должен быть в формате Rn, например R0.");

            if (!int.TryParse(token[1..], out int index) || index < 0)
                throw new InvalidOperationException($"Некорректный индекс регистра: {token}");

            return index;
        }
    }
}
