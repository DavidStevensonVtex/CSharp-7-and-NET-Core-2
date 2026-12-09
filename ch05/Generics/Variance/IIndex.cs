namespace Wrox.ProCSharp.Generics
{
    // covariant
    public interface IIndex<in T>
    {
        T this[int index] { get; }
        int Count { get; }
    }
}

// Invalid variance: The type parameter 'T' must be covariantly valid on 'IIndex<T>.this[int]'. 'T' is contravariant.
// Cannot implicitly convert type 'Wrox.ProCSharp.Generics.IIndex<Wrox.ProCSharp.Generics.Rectangle>' to 'Wrox.ProCSharp.Generics.IIndex<Wrox.ProCSharp.Generics.Shape>'. An explicit conversion exists (are you missing a cast?)