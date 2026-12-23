#if SHARPJS_RUNTIME
namespace SharpJs.Runtime;
#else
namespace SharpJs.Compiler.Ir;
#endif

/// <summary>Stable metadata IDs for operations required by CIL lowering. Never reuse an ID.</summary>
#if SHARPJS_RUNTIME
internal
#else
public
#endif
enum RuntimeOp
{
    TaskCompleted = 100,
    TaskFromResult = 101,
    TaskDelay = 102,
    TaskYield = 103,
    AsyncBuilderCreate = 104,
    AsyncBuilderStart = 105,
    AsyncBuilderTask = 106,
    AsyncBuilderSetResult = 107,
    AsyncBuilderSetException = 108,
    AsyncBuilderAwait = 109,
    TaskGetAwaiter = 110,
    AwaiterIsCompleted = 111,
    AwaiterGetResult = 112,
    TaskWhenAll = 113,
    TaskConfigureAwait = 114,
    ValueTaskWrap = 115,

    NewException = 200,
    ExceptionMessage = 201,
    ExceptionInner = 202,
    NullCheck = 203,


    DelegateCreate = 400,
    DelegateCombine = 401,
    DelegateRemove = 402,

    HandlerEnter = 500,
    HandlerLeave = 501,
    UnwindSearch = 502,
    UnwindResume = 503,
    HandlerMatch = 504,

    DivI4 = 600,
    RemI4 = 601,
    DivU4 = 602,
    RemU4 = 603,
    DivI8 = 604,
    RemI8 = 605,
    DivU8 = 606,
    RemU8 = 607,
    AddOvfI4 = 608,
    AddOvfU4 = 609,
    SubOvfI4 = 610,
    SubOvfU4 = 611,
    MulOvfI4 = 612,
    MulOvfU4 = 613,
    AddOvfI8 = 614,
    AddOvfU8 = 615,
    SubOvfI8 = 616,
    SubOvfU8 = 617,
    MulOvfI8 = 618,
    MulOvfU8 = 619,
    ConvFloatI8 = 620,
    ConvFloatU8 = 621,
    ConvFloatI4 = 622,
    ConvOvf = 623,

    Box = 700,
    UnboxAny = 701,
    IsInst = 702,
    CastClass = 703,
    CopyValue = 704,
    ManagedReference = 705,
    NewArr = 706,
    LdLen = 707,
    LdElem = 708,
    StElem = 709,
    LdElemA = 710,

    InlineArrayCreate = 800,
    InlineArrayElementRef = 801,
    InlineArrayReadOnlySpan = 802,
    SpanEmpty = 803,
    SpanFromArray = 804,
    SpanFromSlice = 805,
    SpanLength = 806,
    SpanIsEmpty = 807,
    SpanSliceFrom = 808,
    SpanSlice = 809,
    SpanItemRef = 810,
    SpanToArray = 811,
    StringAsSpan = 812,
    StringAsSpanFrom = 813,
    StringAsSpanSlice = 814,
    SpanToString = 815,

    IndexDefault = 900,
    IndexEnd = 901,
    IndexFromStart = 902,
    IndexCreate = 903,
    IndexValue = 904,
    IndexIsFromEnd = 905,
    IndexOffset = 906,
    RangeDefault = 907,
    RangeAll = 908,
    RangeCreate = 909,
    RangeStart = 910,
    RangeEnd = 911,
    ArraySlice = 912,
}
