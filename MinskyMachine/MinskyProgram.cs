using System;
using System.Collections.Generic;

namespace MinskyMachine
{
    public class MinskyProgram
    {
        public List<Instruction> Instructions { get; } = new();
        private readonly Dictionary<string, int> _labelToIndex = new();

        public void AddInstruction(Instruction instruction)
        {
            if (!string.IsNullOrWhiteSpace(instruction.Label))
            {
                if (_labelToIndex.ContainsKey(instruction.Label))
                    throw new InvalidOperationException($"Дублирующаяся метка: {instruction.Label}");

                _labelToIndex[instruction.Label] = Instructions.Count;
            }

            Instructions.Add(instruction);
        }

        public int GetInstructionIndexByLabel(string label)
        {
            if (!_labelToIndex.TryGetValue(label, out var index))
                throw new InvalidOperationException($"Метка не найдена: {label}");

            return index;
        }
    }
}
