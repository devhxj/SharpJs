namespace SharpJs.Compiler.Ir;

/// <summary>二元运算的 CIL 语义。除法、移位、比较和溢出检查必须保留有符号性。</summary>
public enum IrBinaryOp
{
    Add,
    Sub,
    Mul,
    Div,
    DivUn,
    Rem,
    RemUn,
    AddOvf,
    AddOvfUn,
    SubOvf,
    SubOvfUn,
    MulOvf,
    MulOvfUn,
    And,
    Or,
    Xor,
    Shl,
    Shr,
    ShrUn,
    Ceq,
    Cgt,
    CgtUn,
    Clt,
    CltUn,
}
