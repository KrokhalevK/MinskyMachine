using System;

namespace MinskyMachine
{
    public class MinskyMachine
    {
        private readonly MinskyProgram _program;
        private readonly int[] _registers;
        private int _pc;
        private bool _halted;

        public int[] Registers => _registers;
        public int ProgramCounter => _pc;
        public bool IsHalted => _halted;

        public MinskyMachine(MinskyProgram program, int registerCount)
        {
            _program = program ?? throw new ArgumentNullException(nameof(program));
            _registers = new int[registerCount];
            _pc = 0;
            _halted = false;
        }

        public void SetRegister(int index, int value)
        {
            if (index < 0 || index >= _registers.Length)
                throw new ArgumentOutOfRangeException(nameof(index));

            if (value < 0)
                throw new ArgumentException("Значение регистра не может быть отрицательным.");

            _registers[index] = value;
        }

        public void Reset()
        {
            Array.Clear(_registers, 0, _registers.Length);
            _pc = 0;
            _halted = false;
        }

        public bool Step()
        {
            if (_halted) return false;
            if (_pc < 0 || _pc >= _program.Instructions.Count)
                throw new InvalidOperationException("Выход за пределы программы.");

            var instr = _program.Instructions[_pc];

            switch (instr.Type)
            {
                case InstructionType.Inc:
                    _registers[instr.RegisterIndex]++;
                    _pc++;
                    break;

                case InstructionType.Dec:
                    if (_registers[instr.RegisterIndex] > 0)
                        _registers[instr.RegisterIndex]--;
                    _pc++;
                    break;

                case InstructionType.IfZeroGoto:
                    if (_registers[instr.RegisterIndex] == 0)
                        _pc = _program.GetInstructionIndexByLabel(instr.TargetLabel);
                    else
                        _pc++;
                    break;

                case InstructionType.Goto:
                    _pc = _program.GetInstructionIndexByLabel(instr.TargetLabel);
                    break;

                case InstructionType.Halt:
                    _halted = true;
                    break;

                default:
                    throw new InvalidOperationException("Неизвестный тип инструкции.");
            }

            return !_halted;
        }

        public void Run(int maxSteps = 10000)
        {
            int steps = 0;
            while (!_halted && steps < maxSteps)
            {
                Step();
                steps++;
            }

            if (steps >= maxSteps)
                throw new InvalidOperationException("Превышен лимит шагов. Возможно, программа зациклилась.");
        }
    }
}
