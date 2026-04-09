namespace MinskyMachine
{
    public class Instruction
    {
        public string Label { get; }
        public InstructionType Type { get; }
        public int RegisterIndex { get; }
        public string TargetLabel { get; }

        public Instruction(string label, InstructionType type, int registerIndex = -1, string targetLabel = null)
        {
            Label = label;
            Type = type;
            RegisterIndex = registerIndex;
            TargetLabel = targetLabel;
        }

        public override string ToString()
        {
            return Type switch
            {
                InstructionType.Inc => $"{Label}: INC R{RegisterIndex}",
                InstructionType.Dec => $"{Label}: DEC R{RegisterIndex}",
                InstructionType.IfZeroGoto => $"{Label}: IFZ R{RegisterIndex} GOTO {TargetLabel}",
                InstructionType.Goto => $"{Label}: GOTO {TargetLabel}",
                InstructionType.Halt => $"{Label}: HALT",
                _ => base.ToString()
            };
        }
    }
}
